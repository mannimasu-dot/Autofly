"""Erzeugt aus einem Flugtest-Ordner (flugdaten.csv + phasen.json) Protokoll, Kennzahlen und Diagramm.

Aufruf: python Bericht.py <Protokollordner>
"""
import csv
import json
import math
import os
import statistics
import sys

PHASEN_DE = {'start': 'Start', 'manoever': 'Manöver', 'fuenfeck': 'Fünfeck-Route', 'gelaende': 'Gelände-Höhe', 'landung': 'Landung'}
AGL_SOLL_FT = 1000.0  # TerrainFollow.FileHeightAboveGroundFeet


def lade(pfad):
    rows = []
    with open(pfad, encoding='utf-8') as f:
        for r in csv.DictReader(f):
            try:
                rows.append({k: (v if k == 'title' else float(v)) for k, v in r.items()})
            except (ValueError, TypeError):
                continue
    return rows


def seg(rows, t0, t1):
    return [r for r in rows if t0 <= r['t'] <= t1]


def angdiff(a, b):
    return (a - b + 540.0) % 360.0 - 180.0


def dist_m(r1, r2):
    dn = (r2['lat'] - r1['lat']) * 111320.0
    de = (r2['lon'] - r1['lon']) * 111320.0 * math.cos(math.radians((r1['lat'] + r2['lat']) / 2))
    return math.hypot(dn, de)


def dist_pt(r, lat, lon):
    return dist_m(r, {'lat': lat, 'lon': lon})


def kreuz_abstand(r, a, b):
    """Seitlicher Abstand (m) der Position r von der Linie a->b (a, b als dict lat/lon)."""
    la = math.cos(math.radians(a['lat']))
    bn, be = (b['lat'] - a['lat']) * 111320.0, (b['lon'] - a['lon']) * 111320.0 * la
    pn, pe = (r['lat'] - a['lat']) * 111320.0, (r['lon'] - a['lon']) * 111320.0 * la
    n = math.hypot(bn, be)
    if n < 1:
        return 0.0
    return (pe * bn - pn * be) / n


def stat(werte):
    if not werte:
        return None
    return {'mean': statistics.fmean(werte), 'std': statistics.pstdev(werte), 'min': min(werte), 'max': max(werte)}


def rnd(x, n=1):
    return None if x is None else round(x, n)


class Bericht:
    def __init__(self):
        self.zeilen = []   # (phase, kennzahl, wert, einheit, richtwert, bewertung)
        self.kz = {}

    def add(self, phase, schluessel, name, wert, einheit='', richt='', ok=None):
        wert = rnd(wert, 2) if isinstance(wert, float) else wert
        bew = '' if ok is None else ('OK' if ok else 'ABWEICHUNG')
        self.zeilen.append((phase, name, wert, einheit, richt, bew))
        pk = (phase.replace('ö', 'oe').replace('ä', 'ae').replace('ü', 'ue').replace('ß', 'ss')
              .replace(' ', '').replace('-', '_').lower())
        if isinstance(wert, (int, float)):
            self.kz[f'{pk}.{schluessel}'] = wert
        if ok is not None:
            self.kz[f'{pk}.{schluessel}.ok'] = 1 if ok else 0


def start_kennzahlen(b, name, rows, ph):
    s = seg(rows, ph['t0'], ph['t1'])
    if not s:
        return
    fahr = [r for r in s if r['ias'] > 5]
    rollstart = fahr[0] if fahr else None
    abheb = next((r for r in s if r['onGround'] == 0 and r['ias'] > 40), None)
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    if rollstart:
        b.add(name, 'rollbeginn', 'Rollbeginn nach Klick', rollstart['t'] - ph['t0'], 's')
    if abheb and rollstart:
        b.add(name, 'abheben_ias', 'IAS beim Abheben', abheb['ias'], 'kt')
        b.add(name, 'abheben_t', 'Rollzeit bis Abheben', abheb['t'] - rollstart['t'], 's')
        b.add(name, 'rollstrecke', 'Rollstrecke bis Abheben', dist_m(rollstart, abheb), 'm')
        b.add(name, 'abheben_pitch', 'Nicklage beim Abheben', abheb['pitch'], '°')
        h0 = math.radians(rollstart['hdgTrue'])
        roll = [r for r in s if rollstart['t'] <= r['t'] <= abheb['t'] and r['ias'] > 10]
        cross = []
        hdev = []
        for r in roll:
            dn = (r['lat'] - rollstart['lat']) * 111320.0
            de = (r['lon'] - rollstart['lon']) * 111320.0 * math.cos(math.radians(r['lat']))
            cross.append(de * math.cos(h0) - dn * math.sin(h0))
            hdev.append(angdiff(r['hdgTrue'], rollstart['hdgTrue']))
        if cross:
            b.add(name, 'mittellinie_max', 'Max. Abweichung von der Mittellinie', max(abs(c) for c in cross), 'm', '≤ 5 m', max(abs(c) for c in cross) <= 5)
            b.add(name, 'rollkurs_max', 'Max. Kursabweichung beim Rollen', max(abs(h) for h in hdev), '°', '≤ 5°', max(abs(h) for h in hdev) <= 5)
    uebergabe = next((r for r in s if r['agl'] >= 200), None)
    if uebergabe and abheb:
        b.add(name, 'abheben_bis_200ft', 'Zeit Abheben bis 200 ft AGL', uebergabe['t'] - abheb['t'], 's')
    luft = [r for r in s if r['agl'] > 100]
    if luft:
        hoechst = -1e9
        absacken = 0.0
        for r in luft:
            hoechst = max(hoechst, r['alt'])
            absacken = max(absacken, hoechst - r['alt'])
        b.add(name, 'absacken', 'Größtes Absacken im Steigflug', absacken, 'ft', '≤ 50 ft', absacken <= 50)
        b.add(name, 'vs_min', 'Min. VS im Steigflug', min(r['vs'] for r in luft), 'ft/min')
        b.add(name, 'vs_max', 'Max. VS im Steigflug', max(r['vs'] for r in luft), 'ft/min')
        b.add(name, 'pitch_max', 'Max. Nicklage', max(r['pitch'] for r in luft), '°')
        b.add(name, 'pitch_min', 'Min. Nicklage', min(r['pitch'] for r in luft), '°')
        b.add(name, 'ias_min', 'Min. IAS in der Luft', min(r['ias'] for r in luft), 'kt')
        b.add(name, 'ias_max', 'Max. IAS in der Luft', max(r['ias'] for r in luft), 'kt')
        b.add(name, 'bank_max', 'Max. Querneigung', max(abs(r['bank']) for r in luft), '°', '≤ 35°', max(abs(r['bank']) for r in luft) <= 35)
    ziel = 1500.0
    ende = [r for r in s if r['agl'] >= 250]
    if ende:
        ueber = max(r['alt'] for r in ende) - ziel
        b.add(name, 'ueberschwingen', 'Überschwingen über 1500 ft', max(0.0, ueber), 'ft', '≤ 75 ft', ueber <= 75)
    erreicht = next((r for r in s if r['agl'] >= 250 and abs(r['alt'] - ziel) <= 50), None)
    if erreicht:
        b.add(name, 'zeit_1500', 'Zeit bis 1500 ft (±50 ft)', erreicht['t'] - ph['t0'], 's')
    b.add(name, 'eingeschwungen', '1500 ft stabil erreicht', 1 if ph.get('t_settled') else 0, '', 'ja', bool(ph.get('t_settled')))


def manoever_kennzahlen(b, name, rows, ph):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 5:
        return
    ziel = ph['ziel_alt']
    alt0 = s[0]['alt']
    delta = ziel - alt0
    hs = ph.get('hdg_soll')
    b.add(name, 'ziel_alt', 'Zielhöhe', float(ziel), 'ft')
    b.add(name, 'alt_start', 'Starthöhe', alt0, 'ft')
    if ph.get('ziel_hdg') is not None:
        b.add(name, 'ziel_hdg', 'Zielkurs', float(ph['ziel_hdg']), '°')
        b.add(name, 'hdg_start', 'Kurs zu Beginn', s[0]['hdgMag'], '°')
    t90 = None
    if abs(delta) >= 50:
        t90 = next((r['t'] for r in s if (r['alt'] - alt0) / delta >= 0.9), None)
        if t90 is not None:
            b.add(name, 't90', 'Zeit bis 90 % der Höhenänderung', t90 - ph['t0'], 's')
        ueber = (max(r['alt'] for r in s) - ziel) if delta > 0 else (ziel - min(r['alt'] for r in s))
        lim = max(20.0, 0.05 * abs(delta))
        b.add(name, 'ueberschwingen', 'Höhen-Überschwingen', max(0.0, ueber), 'ft', f'≤ {lim:.0f} ft', ueber <= lim)
    eing = ph.get('t_settled')
    b.add(name, 'einschwingzeit', 'Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°)', (eing - ph['t0']) if eing else None, 's',
          'erreicht', eing is not None)
    b.add(name, 'vs_max', 'Max. VS (Betrag)', max(abs(r['vs']) for r in s), 'ft/min')
    if t90 is not None:
        nach = [r['vs'] for r in s if r['t'] >= t90]
        if len(nach) > 10:
            # Schwingung nach 90 % der Höhenänderung: Streuung der VS und Vorzeichenwechsel mit 100 ft/min Hysterese.
            b.add(name, 'vs_std_nach_t90', 'VS-Streuung nach 90 % der Höhenänderung', statistics.pstdev(nach), 'ft/min')
            zustand, wechsel = 0, 0
            for v in nach:
                neu = 1 if v > 100 else (-1 if v < -100 else 0)
                if neu != 0 and zustand != 0 and neu != zustand:
                    wechsel += 1
                if neu != 0:
                    zustand = neu
            b.add(name, 'vs_wechsel_nach_t90', 'VS-Vorzeichenwechsel nach 90 % (±100 ft/min)', float(wechsel), '')
    b.add(name, 'ias_min', 'Min. IAS', min(r['ias'] for r in s), 'kt')
    b.add(name, 'ias_max', 'Max. IAS', max(r['ias'] for r in s), 'kt')
    b.add(name, 'pitch_max', 'Max. Nicklage', max(r['pitch'] for r in s), '°')
    b.add(name, 'pitch_min', 'Min. Nicklage', min(r['pitch'] for r in s), '°')
    bank = max(abs(r['bank']) for r in s)
    b.add(name, 'bank_max', 'Max. Querneigung', bank, '°', '≤ 35°', bank <= 35)
    if ph.get('ziel_hdg') is not None:
        dh = angdiff(ph['ziel_hdg'], s[0]['hdgMag'])
        if abs(dh) >= 5:
            t_h = next((r['t'] for r in s if abs(angdiff(r['hdgMag'], ph['ziel_hdg'])) <= 3), None)
            if t_h is not None:
                b.add(name, 't_hdg', 'Zeit bis Kurs ±3°', t_h - ph['t0'], 's')
            sign = 1.0 if dh > 0 else -1.0
            ue = max((sign * angdiff(r['hdgMag'], ph['ziel_hdg']) for r in s if t_h is not None and r['t'] >= t_h), default=0.0)
            b.add(name, 'hdg_ueberschwingen', 'Kurs-Überschwingen', max(0.0, ue), '°', '≤ 10°', ue <= 10)
    hold = seg(rows, ph['t1'] - 20, ph['t1'])
    if hold:
        ea = [r['alt'] - ziel for r in hold]
        b.add(name, 'halt_alt_max', 'Haltephase: max. Höhenabweichung', max(abs(e) for e in ea), 'ft', '≤ 30 ft', max(abs(e) for e in ea) <= 30)
        b.add(name, 'halt_alt_std', 'Haltephase: Höhe Streuung', statistics.pstdev(ea), 'ft')
        b.add(name, 'halt_vs_max', 'Haltephase: max. VS (Betrag)', max(abs(r['vs']) for r in hold), 'ft/min')
        b.add(name, 'halt_vs_std', 'Haltephase: VS Streuung', statistics.pstdev([r['vs'] for r in hold]), 'ft/min')
        if hs is not None:
            eh = [angdiff(r['hdgMag'], hs) for r in hold]
            b.add(name, 'halt_hdg_max', 'Haltephase: max. Kursabweichung', max(abs(e) for e in eh), '°', '≤ 3°', max(abs(e) for e in eh) <= 3)
        b.add(name, 'halt_ias_std', 'Haltephase: IAS Streuung', statistics.pstdev([r['ias'] for r in hold]), 'kt')


def fuenfeck_kennzahlen(b, name, rows, ph):
    wps = ph.get('waypoints') or []
    s = seg(rows, ph['t0'], ph['t1'])
    if not wps or len(s) < 5:
        return
    idx, mn, mnr, passes = 0, 1e12, None, []
    prev_pos = {'lat': s[0]['lat'], 'lon': s[0]['lon']}
    leg_start = s[0]['t']
    for r in s:
        if idx >= len(wps):
            break
        d = dist_pt(r, wps[idx]['lat'], wps[idx]['lon'])
        if d < mn:
            mn, mnr = d, r
        if mn < 1500 and d > mn + 300:
            passes.append((idx, mnr, mn, leg_start, prev_pos))
            leg_start = mnr['t']
            prev_pos = {'lat': wps[idx]['lat'], 'lon': wps[idx]['lon']}
            idx += 1
            mn, mnr = 1e12, None
    if idx < len(wps) and mnr is not None and mn < 1500 and s[-1]['t'] - mnr['t'] < 3:
        passes.append((idx, mnr, mn, leg_start, prev_pos))
    alle = len(passes) == len(wps) and all(p[2] <= 500 for p in passes)
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    b.add(name, 'passiert', 'Wegpunkte passiert (≤ 500 m)', sum(1 for p in passes if p[2] <= 500), f'von {len(wps)}', f'{len(wps)}', alle)
    cross_all, alt_all = [], []
    for i, r, d, ls, a in passes:
        wp = wps[i]
        b.add(name, f'wp{i + 1}_abstand', f'WP{i + 1}: kleinster Abstand', d, 'm', '≤ 500 m', d <= 500)
        b.add(name, f'wp{i + 1}_hoehe', f'WP{i + 1}: Höhenfehler beim Passieren (Soll {wp["alt"]} ft)', r['alt'] - wp['alt'], 'ft')
        b.add(name, f'wp{i + 1}_ias', f'WP{i + 1}: IAS beim Passieren', r['ias'], 'kt')
        leg = seg(rows, ls, r['t'])
        cs = [kreuz_abstand(x, a, {'lat': wp['lat'], 'lon': wp['lon']}) for x in leg]
        if cs and i > 0:
            b.add(name, f'leg{i + 1}_cross_max', f'Strecke {i}→{i + 1}: max. Seitenabweichung', max(abs(c) for c in cs), 'm')
            cross_all.extend(cs)
        elif cs:
            cross_all.extend(cs)
        alt_all.extend(x['alt'] - wp['alt'] for x in leg)
    if cross_all:
        b.add(name, 'cross_rms', 'Seitenabweichung RMS (alle Strecken)', math.sqrt(sum(c * c for c in cross_all) / len(cross_all)), 'm')
    if alt_all:
        b.add(name, 'alt_rms', 'Höhenabweichung zur Wegpunkthöhe RMS', math.sqrt(sum(a * a for a in alt_all) / len(alt_all)), 'ft')
    bank = max(abs(r['bank']) for r in s)
    b.add(name, 'bank_max', 'Max. Querneigung', bank, '°', '≤ 35°', bank <= 35)
    b.add(name, 'ias_min', 'Min. IAS', min(r['ias'] for r in s), 'kt')
    b.add(name, 'ias_max', 'Max. IAS', max(r['ias'] for r in s), 'kt')
    b.add(name, 'vs_max', 'Max. VS (Betrag)', max(abs(r['vs']) for r in s), 'ft/min')


def gelaende_kennzahlen(b, name, rows, ph):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return
    # Die Geländeregelung hält 1000 ft über dem Geländehöhenmaximum der GTT-Datei (TerrainFollow.FileHeightAboveGroundFeet);
    # Absenkungen erfolgen verzögert (30 s warten, 60 s linear), sicherheitsrelevant ist nur die Unterschreitung.
    ziel = AGL_SOLL_FT
    nutz = [r for r in s if r['t'] >= ph['t0'] + 10]
    err = [r['agl'] - ziel for r in nutz]
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    b.add(name, 'agl_soll', 'AGL-Sollwert (Datei-Gelände + Abstand)', ziel, 'ft')
    b.add(name, 'agl_err_mean', 'AGL-Abweichung Mittel', statistics.fmean(err), 'ft')
    b.add(name, 'agl_err_std', 'AGL-Abweichung Streuung', statistics.pstdev(err), 'ft')
    unter = max(0.0, -min(err))
    b.add(name, 'agl_unterschreitung', 'Max. Unterschreitung des Sollwerts', unter, 'ft', '≤ 200 ft', unter <= 200)
    b.add(name, 'agl_ueberschreitung', 'Max. Überschreitung des Sollwerts', max(0.0, max(err)), 'ft')
    b.add(name, 'agl_min', 'Min. AGL', min(r['agl'] for r in nutz), 'ft')
    b.add(name, 'agl_max', 'Max. AGL', max(r['agl'] for r in nutz), 'ft')
    inn = sum(1 for e in err if abs(e) <= 200) / len(err) * 100
    b.add(name, 'anteil_200ft', 'Zeitanteil innerhalb ±200 ft', inn, '%')
    g = [r['gndalt'] for r in nutz]
    b.add(name, 'gelaende_min', 'Geländehöhe min', min(g), 'ft')
    b.add(name, 'gelaende_max', 'Geländehöhe max', max(g), 'ft')
    b.add(name, 'vs_max', 'Max. VS (Betrag)', max(abs(r['vs']) for r in nutz), 'ft/min')
    b.add(name, 'ias_min', 'Min. IAS', min(r['ias'] for r in nutz), 'kt')
    b.add(name, 'ias_max', 'Max. IAS', max(r['ias'] for r in nutz), 'kt')
    b.add(name, 'bank_max', 'Max. Querneigung', max(abs(r['bank']) for r in nutz), '°')
    h0 = nutz[0]['hdgMag']
    b.add(name, 'kurs_abw_max', 'Max. Kursabweichung zum Beginn', max(abs(angdiff(r['hdgMag'], h0)) for r in nutz), '°')


def landung_kennzahlen(b, name, rows, ph):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    if ph.get('icao'):
        b.add(name, 'icao', 'Flugplatz', ph['icao'])
        if ph.get('bahn_m') is not None:
            b.add(name, 'bahn_m', 'Längste Landebahn', float(ph['bahn_m']), 'm', '≥ 1000 m', ph['bahn_m'] >= 1000)
    for g in (1000, 500, 200, 100, 50, 20):
        r = next((x for x in s if x['onGround'] == 0 and x['agl'] <= g and x['vs'] < 0 and x['t'] > ph['t0'] + 30), None)
        if r:
            b.add(name, f'agl{g}_ias', f'IAS bei {g} ft AGL', r['ias'], 'kt')
            b.add(name, f'agl{g}_vs', f'VS bei {g} ft AGL', r['vs'], 'ft/min')
            if g in (500, 200, 50):
                b.add(name, f'agl{g}_bank', f'Querneigung bei {g} ft AGL', abs(r['bank']), '°')
    flug = [r for r in s if r['agl'] > 20]
    td_i = None
    for i, r in enumerate(s):
        if r['onGround'] == 1 and r['t'] > ph['t0'] + 5 and any(x['agl'] > 20 for x in s[:i]):
            td_i = i
            break
    b.add(name, 'aufgesetzt', 'Aufgesetzt', 1 if td_i is not None else 0, '', 'ja', td_i is not None)
    if td_i is None:
        return
    td = s[td_i]
    vor = [r for r in s[max(0, td_i - 40):td_i]] or [td]
    sink = min(r['vs'] for r in vor)
    b.add(name, 'aufsetzen_t', 'Aufsetzzeit nach Start der Phase', td['t'] - ph['t0'], 's')
    b.add(name, 'aufsetzen_ias', 'IAS beim Aufsetzen', td['ias'], 'kt')
    b.add(name, 'aufsetzen_gs', 'GS beim Aufsetzen', td['gs'], 'kt')
    b.add(name, 'aufsetzen_vs', 'Sinkrate beim Aufsetzen', sink, 'ft/min', '≥ -300', sink >= -300)
    b.add(name, 'aufsetzen_pitch', 'Nicklage beim Aufsetzen', td['pitch'], '°')
    b.add(name, 'aufsetzen_bank', 'Querneigung beim Aufsetzen', abs(td['bank']), '°')
    gmax = max(r['gforce'] for r in s[td_i:td_i + 40])
    b.add(name, 'aufsetzen_g', 'Max. G beim Aufsetzen', gmax, 'g')
    b.add(name, 'aufsetzen_pos_agl_flaps', 'Klappen beim Aufsetzen', td['flaps'], '%')
    nach = s[td_i:]
    sprung = 0
    ofl = True
    for r in nach:
        if ofl and r['onGround'] == 0 and r['agl'] > 3:
            sprung += 1
            ofl = False
        elif r['onGround'] == 1:
            ofl = True
    b.add(name, 'prellen', 'Prellen (Wiederabheben nach Aufsetzen)', float(sprung), '×', '0', sprung == 0)
    stop = next((r for r in nach if r['gs'] < 2 and r['onGround'] == 1), None)
    b.add(name, 'stillstand', 'Stillstand erreicht', 1 if stop else 0, '', 'ja', stop is not None)
    if stop:
        b.add(name, 'ausrollen_t', 'Ausrollzeit', stop['t'] - td['t'], 's')
        b.add(name, 'ausrollen_strecke', 'Ausrollstrecke', dist_m(td, stop), 'm')
    b.add(name, 'brems_max', 'Max. Bremse (links)', max(r['brkL'] for r in nach), '%')
    b.add(name, 'rud_max', 'Max. Seitenruder (Betrag) im Ausrollen', max(abs(r['rud']) for r in nach), '%')
    kl = []
    last = None
    for r in s:
        if last is None or abs(r['flaps'] - last) > 0.5:
            kl.append(f"{r['t'] - ph['t0']:.0f}s:{r['flaps']:.0f}")
            last = r['flaps']
    b.add(name, 'klappen_verlauf', 'Klappenverlauf (Zeit seit Phasenstart : Stellung)', ' → '.join(kl))


def diagramm(rows, phasen, pfad, kopf=''):
    if len(rows) < 2:
        return
    W, H, M = 1400, 900, 60
    t0, t1 = rows[0]['t'], rows[-1]['t']
    panels = [('Höhe MSL (ft)', 'alt', 0), ('IAS (kt)', 'ias', 1), ('Vertikalgeschwindigkeit (ft/min)', 'vs', 2)]
    # Kolbenmotor (ENGINE TYPE 0): Drehzahl statt Schubhebel. Alte Protokolle ohne Spalte 'rpm' zeigen den Schubhebel.
    if 'rpm' in rows[0] and rows[0].get('engType') == 0:
        panels.append(('Drehzahl (U/min)', 'rpm', 3))
    elif 'thr' in rows[0]:
        panels.append(('Schub (%)', 'thr', 3))
    ph_h = (H - 2 * M) / len(panels)
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" font-family="Segoe UI" font-size="12">',
           f'<rect width="{W}" height="{H}" fill="white"/>',
           f'<text x="{W / 2}" y="20" text-anchor="middle" font-size="15" font-weight="bold">{kopf}</text>']
    step = max(1, len(rows) // 3000)
    pts = rows[::step]
    for titel, key, i in panels:
        y0 = M + i * ph_h
        vals = [r[key] for r in pts]
        lo, hi = min(vals), max(vals)
        if hi - lo < 1:
            hi = lo + 1
        out.append(f'<rect x="{M}" y="{y0}" width="{W - 2 * M}" height="{ph_h - 20}" fill="none" stroke="#999"/>')
        out.append(f'<text x="{M}" y="{y0 - 4}" font-weight="bold">{titel}  [{lo:.0f} … {hi:.0f}]</text>')
        d = ' '.join(f'{M + (r["t"] - t0) / (t1 - t0) * (W - 2 * M):.1f},{y0 + (ph_h - 20) * (1 - (r[key] - lo) / (hi - lo)):.1f}' for r in pts)
        out.append(f'<polyline fill="none" stroke="#1f77b4" stroke-width="1" points="{d}"/>')
        for ph in phasen:
            if ph.get('t0') is None:
                continue
            x = M + (ph['t0'] - t0) / (t1 - t0) * (W - 2 * M)
            out.append(f'<line x1="{x:.1f}" y1="{y0}" x2="{x:.1f}" y2="{y0 + ph_h - 20}" stroke="#d62728" stroke-dasharray="3,3"/>')
            if i == 0:
                out.append(f'<text x="{x + 2:.1f}" y="{y0 + 12}" fill="#d62728">{ph["name"]}</text>')
    out.append(f'<text x="{M}" y="{H - 8}">Zeit 0 … {t1 - t0:.0f} s</text></svg>')
    with open(pfad, 'w', encoding='utf-8') as f:
        f.write('\n'.join(out))


def schreibe_md(pfad, meta, b, phasen):
    L = [f"# Flugtest-Protokoll {meta.get('stamp', '')}", '']
    L.append(f"- Flugzeug: **{meta.get('flugzeug', '')}**")
    L.append(f"- Status: **{meta.get('status', '')}**")
    L.append(f"- Start ab: {meta.get('ab', 'Start')}" + (f" (Referenz: `{meta.get('referenz')}`)" if meta.get('referenz') else ''))
    L.append(f"- Commit: `{meta.get('commit', '')}` (geänderte Dateien: {meta.get('geaendert', '?')})")
    L.append(f"- Parameter: `{json.dumps(meta.get('parameter', {}), ensure_ascii=False)}`")
    L.append('')
    L.append('## Phasenübersicht')
    L.append('')
    L.append('| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |')
    L.append('|----:|-------|-----------:|---------:|----------:|----------|')
    for i, ph in enumerate(phasen, 1):
        t0, t1 = ph.get('t0'), ph.get('t1')
        L.append(f"| {i} | {ph['name']} | {t0:.1f} | {'' if t1 is None else f'{t1:.1f}'} | {'' if t1 is None else f'{t1 - t0:.1f}'} | {ph.get('ergebnis', '')} |")
    L.append('')
    abw = [z for z in b.zeilen if z[5] == 'ABWEICHUNG']
    ok = [z for z in b.zeilen if z[5] == 'OK']
    L.append(f'## Gesamtergebnis: {len(ok)} Richtwerte erfüllt, {len(abw)} Abweichungen')
    L.append('')
    for z in abw:
        L.append(f'- **{z[0]}**: {z[1]} = {z[2]} {z[3]} (Richtwert {z[4]})')
    L.append('')
    aktuell = None
    for z in b.zeilen:
        if z[0] != aktuell:
            aktuell = z[0]
            L.append('')
            L.append(f'## {aktuell}')
            L.append('')
            L.append('| Kennzahl | Wert | Einheit | Richtwert | Bewertung |')
            L.append('|----------|-----:|---------|-----------|-----------|')
        wert = '–' if z[2] is None else z[2]
        L.append(f'| {z[1]} | {wert} | {z[3]} | {z[4]} | {z[5]} |')
    L.append('')
    L.append('Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.')
    with open(pfad, 'w', encoding='utf-8') as f:
        f.write('\n'.join(L) + '\n')


def main():
    ordner = sys.argv[1]
    csv_pfad = os.path.join(ordner, 'flugdaten.csv')
    meta_pfad = os.path.join(ordner, 'phasen.json')
    if not os.path.exists(csv_pfad) or not os.path.exists(meta_pfad):
        print('flugdaten.csv oder phasen.json fehlt')
        return 1
    rows = lade(csv_pfad)
    with open(meta_pfad, encoding='utf-8-sig') as f:
        meta = json.load(f)
    phasen = [p for p in meta.get('phasen', []) if p.get('t0') is not None]
    for p in phasen:
        if p.get('t1') is None and rows:
            p['t1'] = rows[-1]['t']
    b = Bericht()
    os.makedirs(os.path.join(ordner, 'phasen'), exist_ok=True)
    for i, ph in enumerate(phasen, 1):
        sl = seg(rows, ph['t0'], ph['t1'])
        if sl:
            with open(os.path.join(ordner, 'phasen', f"{i:02d}_{ph['name'].replace(' ', '_')}.csv"), 'w', encoding='utf-8', newline='') as f:
                w = csv.DictWriter(f, fieldnames=list(sl[0].keys()))
                w.writeheader()
                w.writerows(sl)
        try:
            {'start': start_kennzahlen, 'manoever': manoever_kennzahlen, 'fuenfeck': fuenfeck_kennzahlen,
             'gelaende': gelaende_kennzahlen, 'landung': landung_kennzahlen}[ph['typ']](b, anzeigename(ph), rows, ph)
        except Exception as ex:  # eine fehlerhafte Phase darf das übrige Protokoll nicht verhindern
            b.add(anzeigename(ph), 'fehler', 'Auswertefehler', str(ex))
    with open(os.path.join(ordner, 'kennzahlen.json'), 'w', encoding='utf-8') as f:
        json.dump({'stamp': meta.get('stamp'), 'flugzeug': meta.get('flugzeug'), 'ab': meta.get('ab'), 'status': meta.get('status'),
                   'kennzahlen': b.kz}, f, ensure_ascii=False, indent=1)
    schreibe_md(os.path.join(ordner, 'protokoll.md'), meta, b, phasen)
    zeit = str(meta.get('stamp') or '')
    if len(zeit) == 19:
        zeit = zeit[:10] + ' ' + zeit[11:].replace('-', ':')
    kopf = '  -  '.join(x for x in (str(meta.get('flugzeug') or ''), zeit) if x).replace('&', '&amp;').replace('<', '&lt;')
    diagramm(rows, phasen, os.path.join(ordner, 'diagramm.svg'), kopf)
    print(f'Protokoll: {os.path.join(ordner, "protokoll.md")}')
    return 0


def anzeigename(ph):
    n = {'start': 'Start', 'manoever': f"Manöver {ph.get('nr', '')}", 'fuenfeck': 'Fünfeck-Route', 'gelaende': 'Gelände-Höhe', 'landung': 'Landung'}
    return n.get(ph['typ'], ph['name'])


if __name__ == '__main__':
    sys.exit(main())
