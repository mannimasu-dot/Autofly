"""Erzeugt aus einem Flugtest-Ordner (flugdaten.csv + phasen.json) Protokoll, Kennzahlen und Diagramm.

Aufruf: python Bericht.py <Protokollordner>
"""
import csv
import json
import math
import os
import re
import statistics
import sys

PHASEN_DE = {'start': 'Start', 'manoever': 'Manöver', 'fuenfeck': 'Wegpunktfolge', 'gelaende': 'Gelände-Höhe', 'landung': 'Landung'}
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


def glatt(zeiten, werte, breite=1.0):
    """Gleitender Mittelwert ueber +-breite/2 Sekunden (zeitbasiert)."""
    out, lo, hi, summe = [], 0, 0, 0.0
    n = len(zeiten)
    for i in range(n):
        while hi < n and zeiten[hi] <= zeiten[i] + breite / 2:
            summe += werte[hi]
            hi += 1
        while zeiten[lo] < zeiten[i] - breite / 2:
            summe -= werte[lo]
            lo += 1
        out.append(summe / (hi - lo))
    return out


def autostart_pruefmasse(b, name, s, rollstart, abheb):
    """Prüfmaße des Autostart-Sollablaufs (Testvorschrift A): Fenster 200-1000 ft über Grund nach dem Abheben.

    Höhe über die angezeigte Höhe (MSL) ausgewertet, damit Geländewellen die Gerade nicht verfälschen;
    Steigrate, Nicklage und IAS über 1 s geglättet."""
    if not abheb:
        return
    nach = [r for r in s if r['t'] >= abheb['t']]
    i200 = next((i for i, r in enumerate(nach) if r['agl'] >= 200), None)
    i1000 = next((i for i, r in enumerate(nach) if r['agl'] >= 1000), None)
    if i200 is None or i1000 is None or i1000 - i200 < 10:
        b.add(name, 'pm_fenster', 'Prüfmaße Autostart: Fenster 200–1000 ft erreicht', 0, '', 'ja', False)
        return
    fenster = nach[i200:i1000 + 1]
    zeit = [r['t'] for r in fenster]
    tm = statistics.fmean(zeit)
    hoehe = [r['alt'] for r in fenster]
    hm = statistics.fmean(hoehe)
    steigung = sum((t - tm) * (h - hm) for t, h in zip(zeit, hoehe)) / sum((t - tm) ** 2 for t in zeit)
    gerade = max(abs(h - (hm + steigung * (t - tm))) for t, h in zip(zeit, hoehe))
    b.add(name, 'pm_gerade', 'Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft)', gerade, 'ft', '≤ 25 ft', gerade <= 25)
    vs = glatt(zeit, [r['vs'] for r in fenster])
    vs_mittel = statistics.fmean(vs)
    vs_rel = statistics.pstdev(vs) / vs_mittel * 100.0 if vs_mittel > 0 else float('inf')
    b.add(name, 'pm_vs_streuung', 'Prüfmaß: Steigrate, Streuung vom Mittelwert', vs_rel, '%', '≤ 5 %', vs_rel <= 5)
    nick = statistics.pstdev(glatt(zeit, [r['pitch'] for r in fenster]))
    b.add(name, 'pm_nick_streuung', 'Prüfmaß: Nicklage, Streuung', nick, '°', '≤ 0,5°', nick <= 0.5)
    ias = glatt(zeit, [r['ias'] for r in fenster])
    ias_pp = max(ias) - min(ias)
    b.add(name, 'pm_ias_pp', 'Prüfmaß: IAS, Spitze-Spitze', ias_pp, 'kt', '≤ 5 kt', ias_pp <= 5)
    if rollstart:
        bis = fenster[-1]['t']
        kurs = max(abs(angdiff(r['hdgTrue'], rollstart['hdgTrue'])) for r in s if rollstart['t'] <= r['t'] <= bis)
        b.add(name, 'pm_kurs', 'Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft)', kurs, '°', '≤ 1,5°', kurs <= 1.5)
    # Fahrwerk und Startklappen: Beginn der Einfahrbewegung relativ zur bestaetigten positiven Steigrate (VS > 0 fuer 1 s).
    pos = next((r for r in nach if r['vs'] > 0 and all(x['vs'] > 0 for x in nach if r['t'] <= x['t'] <= r['t'] + 1.0)), None)
    bestaetigt = pos['t'] + 1.0 if pos else None
    gear = [r.get('gearCenter') for r in nach]
    if pos and gear and all(g is not None for g in gear) and min(gear) < 0.98:
        r_gear = next(r for r in nach if r['gearCenter'] < 0.98)
        dt = r_gear['t'] - bestaetigt
        b.add(name, 'pm_fahrwerk', 'Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate', dt, 's', '≤ 3 s', dt <= 3)
    else:
        b.add(name, 'pm_fahrwerk_na', 'Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet)', 0, '')
    klappen0 = nach[0].get('flaps')
    if pos and klappen0 is not None and klappen0 > 0:
        r_klappen = next((r for r in nach if r['t'] >= bestaetigt - 1.0 and r['flaps'] < klappen0), None)
        if r_klappen:
            dt = r_klappen['t'] - bestaetigt
            b.add(name, 'pm_klappen', 'Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate', dt, 's', '5 s ≤ t ≤ 8 s', 5.0 <= dt <= 8.0)
        else:
            b.add(name, 'pm_klappen', 'Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate', 999.0, 's', '5 s ≤ t ≤ 8 s', False)
    else:
        b.add(name, 'pm_klappen_na', 'Prüfmaß: Startklappen (am Boden nicht ausgefahren, nicht bewertet)', 0, '')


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
            b.add(name, 'mittellinie_max', 'Max. Abweichung von der Mittellinie', max(abs(c) for c in cross), 'm')
            b.add(name, 'rollkurs_max', 'Max. Kursabweichung beim Rollen', max(abs(h) for h in hdev), '°')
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
        b.add(name, 'absacken', 'Größtes Absacken im Steigflug', absacken, 'ft')
        b.add(name, 'vs_min', 'Min. VS im Steigflug', min(r['vs'] for r in luft), 'ft/min')
        b.add(name, 'vs_max', 'Max. VS im Steigflug', max(r['vs'] for r in luft), 'ft/min')
        b.add(name, 'pitch_max', 'Max. Nicklage', max(r['pitch'] for r in luft), '°')
        b.add(name, 'pitch_min', 'Min. Nicklage', min(r['pitch'] for r in luft), '°')
        b.add(name, 'ias_min', 'Min. IAS in der Luft', min(r['ias'] for r in luft), 'kt')
        b.add(name, 'ias_max', 'Max. IAS in der Luft', max(r['ias'] for r in luft), 'kt')
        b.add(name, 'bank_max', 'Max. Querneigung', max(abs(r['bank']) for r in luft), '°', '≤ 35°', max(abs(r['bank']) for r in luft) <= 35)
    ziel = ph.get('ziel_alt', 1500)
    ende = [r for r in s if r['agl'] >= 250]
    if ende:
        ueber = max(r['alt'] for r in ende) - ziel
        b.add(name, 'ueberschwingen', f'Überschwingen über {ziel:g} ft', max(0.0, ueber), 'ft')
    erreicht = next((r for r in s if r['agl'] >= 250 and abs(r['alt'] - ziel) <= 50), None)
    if erreicht:
        b.add(name, f'zeit_{ziel:g}', f'Zeit bis {ziel:g} ft (±50 ft)', erreicht['t'] - ph['t0'], 's')
    b.add(name, 'eingeschwungen', f'{ziel:g} ft stabil erreicht', 1 if ph.get('t_settled') else 0, '', 'ja', bool(ph.get('t_settled')))
    autostart_pruefmasse(b, name, s, rollstart, abheb)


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
    hold = seg(rows, max(ph['t0'], ph['t1'] - ph.get('halte_s', 20)), ph['t1'])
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
        b.add(name, 'halt_trim_std', 'Haltephase: Trimmwinkel-Streuung', statistics.pstdev([r['elevTrim'] for r in hold]), '°')
        b.add(name, 'halt_pitch_std', 'Haltephase: Nickwinkel-Streuung', statistics.pstdev([r['pitch'] for r in hold]), '°')


# ---------------------------------------------------------------- Abnahmeflug B (Autopilot)
G_MS2 = 9.80665
B_PHASEN = ('ap_segment', 'ap_engkurve', 'ap_ias', 'ap_zielwechsel')
VS1_KT = {'172': 48.0, '152': 43.0}  # Überziehgeschwindigkeit sauber (KIAS), Teilstring der Typnummer


def typ_b(titel):
    """Typwerte für die Auswertung (aircraft-speeds.json, Abschnitt autopilot, und Geschwindigkeitsgrenzen)."""
    pfad = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'aircraft-speeds.json')
    tw = {'large': False, 'maxBankDegrees': 28.0, 'pitchMinDegrees': -8.0, 'pitchMaxDegrees': 12.0, 'climbVerticalSpeedFpm': 700.0,
          'maxClimbVerticalSpeedFpm': 1000.0, 'maxDescentVerticalSpeedFpm': 1000.0, 'maximumRpm': 0.0,
          'loadFactorMinimum': 0.8, 'loadFactorMaximum': 1.25, 'vne': 163.0, 'vno': 129.0, 'vs1': 0.0, 'maxAlphaDegrees': 10.0, 'cruiseSpeedKnots': 0.0}
    try:
        with open(pfad, encoding='utf-8') as f:
            tabelle = json.load(f)['aircraftSpeeds']
    except (OSError, ValueError, KeyError):
        return tw
    low = titel.lower()
    treffer = None
    for e in tabelle:
        worte = [w for w in re.split(r'[^a-z0-9]+', e['column'].lower()) if w]
        if worte and all(w in low for w in worte):
            treffer = e
            break
    if treffer is None:
        for e in tabelle:
            zw = [w for w in re.split(r'[^a-z0-9]+', e['column'].lower()) if len(w) >= 3 and any(c.isdigit() for c in w)]
            if zw and all(w in low for w in zw):
                treffer = e
                break
    if treffer:
        tw.update(treffer.get('autopilot') or {})
        tw['vne'] = treffer.get('vneKnots') or tw['vne']
        tw['vno'] = treffer.get('vnoKnots') or tw['vno']
        tw['vs1'] = next((v for k, v in VS1_KT.items() if k in treffer['column']), 0.0)
    return tw


def tas_kt(r):
    """Wahre Fluggeschwindigkeit aus IAS und Höhe (ISA, Dichteverhältnis)."""
    sigma = max(0.3, (1.0 - 6.8756e-6 * max(0.0, r['alt'])) ** 4.2559)
    return r['ias'] / math.sqrt(sigma)


def klemme(x, lo, hi):
    return max(lo, min(hi, x))


def letzte_verletzung(s, t_ab, fehler, tol):
    """Letzter Zeitpunkt ab t_ab, zu dem fehler(r) > tol war; None, wenn nie."""
    letzte = None
    for r in s:
        if r['t'] >= t_ab and abs(fehler(r)) > tol:
            letzte = r['t']
    return letzte


def richtungswechsel(werte, schwelle):
    """Zählt Richtungswechsel mit mindestens `schwelle` Hub (Zickzack-Zählung)."""
    n, extrem, richtung = 0, None, 0
    for v in werte:
        if extrem is None:
            extrem = v
            continue
        if richtung == 0:
            if abs(v - extrem) >= schwelle:
                richtung = 1 if v > extrem else -1
                extrem = v
            continue
        if richtung == 1:
            if v > extrem:
                extrem = v
            elif extrem - v >= schwelle:
                n += 1
                richtung = -1
                extrem = v
        else:
            if v < extrem:
                extrem = v
            elif v - extrem >= schwelle:
                n += 1
                richtung = 1
                extrem = v
    return n


def reaktion_s(s, t_set, kanaele=(('elev', 2.0), ('ail', 4.0))):
    """Zeit bis zur ersten Stellbewegung (Stellgröße weicht um die Schwelle vom Mittel der Sekunde vor dem Zielwechsel ab)."""
    vor = [r for r in s if t_set - 1.0 <= r['t'] < t_set]
    if not vor:
        return None
    basis = {k: statistics.fmean(r[k] for r in vor) for k, _ in kanaele}
    for r in s:
        if r['t'] >= t_set and any(abs(r[k] - basis[k]) >= schwelle for k, schwelle in kanaele):
            return max(0.0, r['t'] - t_set)
    return None


def grenzen_b(b, name, s, tw, gross):
    """Grenzen (nie verletzt, auch nicht kurzzeitig) über den Ausschnitt s."""
    bank = max(abs(r['bank']) for r in s)
    b.add(name, 'g_bank', 'Querneigung (Maximum)', bank, '°', '≤ 30°', bank <= 30.0)
    nick_hoch = [-r['pitch'] for r in s]
    b.add(name, 'g_nick_max', 'Nicklage Nase hoch (Maximum)', max(nick_hoch), '°', f"≤ {tw['pitchMaxDegrees']:g}°", max(nick_hoch) <= tw['pitchMaxDegrees'])
    b.add(name, 'g_nick_min', 'Nicklage Nase tief (Minimum)', min(nick_hoch), '°', f"≥ {tw['pitchMinDegrees']:g}°", min(nick_hoch) >= tw['pitchMinDegrees'])
    lo = (0.85 if gross else tw['loadFactorMinimum'])
    hi = (1.15 if gross else tw['loadFactorMaximum'])
    g = [r['gforce'] for r in s]
    b.add(name, 'g_last', 'Lastvielfaches (Min … Max)', f'{min(g):.2f} … {max(g):.2f}', 'g', f'{lo:g} … {hi:g}', min(g) >= lo and max(g) <= hi)
    vmax = max(abs(r['vs']) for r in s)
    vz_lim = max(tw['maxClimbVerticalSpeedFpm'], tw['maxDescentVerticalSpeedFpm'])
    b.add(name, 'g_vz', 'Vz (Maximum, Betrag)', vmax, 'ft/min', f'≤ {vz_lim:g}', vmax <= vz_lim)
    if tw['vs1'] > 0:
        imin = min(r['ias'] for r in s)
        b.add(name, 'g_ias_min', 'IAS (Minimum)', imin, 'kt', f"≥ {1.3 * tw['vs1']:.1f}", imin >= 1.3 * tw['vs1'])
    imax = max(r['ias'] for r in s)
    b.add(name, 'g_ias_max', 'IAS (Maximum)', imax, 'kt', f"≤ {tw['vne'] - 5:g}", imax <= tw['vne'] - 5)
    if tw['maximumRpm'] > 0:
        rmax = max(r['rpm'] for r in s)
        b.add(name, 'g_rpm', 'Drehzahl (Maximum)', rmax, '1/min', f"≤ {tw['maximumRpm']:g}", rmax <= tw['maximumRpm'])
    amax = max(r['aoa'] for r in s)
    b.add(name, 'g_aoa', 'Anstellwinkel (Maximum)', amax, '°', f"≤ {tw['maxAlphaDegrees']:g}°", amax <= tw['maxAlphaDegrees'])


def luftunruhe(s):
    """Streuung der Vertikalluft in ft/min (Vz über Grund minus Vz relativ zur Luft aus Nick, Anstellwinkel und Geschwindigkeit, 1 s geglättet, nur Geradeausflug); nur Information."""
    s = [r for r in s if abs(r['bank']) < 3.0]
    if len(s) < 50:
        return None
    d = [r['vs'] - r['gs'] * 1.68781 * math.sin(math.radians(-r['pitch'] - r['aoa'])) * 60.0 for r in s]
    return statistics.pstdev(glatt([r['t'] for r in s], d, 1.0))


def schub_b(b, name, s, hold, t_fang):
    """Schub ohne Pumpen: Richtungswechsel größer 5 Punkte nach dem Abfangen (bewertet); Spanne in der Haltephase nur zur Information."""
    if hold:
        z = [r['t'] for r in hold]
        thr = glatt(z, [r['thr'] for r in hold], 1.0)
        spanne = max(thr) - min(thr)
        b.add(name, 'schub_spanne', 'Schub: Spanne in der Haltephase (1 s geglättet)', spanne, 'Punkte', 'nur Information (unter Vorbehalt aus den Kriterien genommen)')
    if t_fang is not None:
        nach = [r for r in s if r['t'] >= t_fang]
        if len(nach) > 10:
            thr = glatt([r['t'] for r in nach], [r['thr'] for r in nach], 1.0)
            n = richtungswechsel(thr, 5.0)
            b.add(name, 'schub_wechsel', 'Schub: Richtungswechsel > 5 Punkte nach dem Abfangen', float(n), '', '≤ 2', n <= 2)


def ap_segment_kennzahlen(b, name, rows, ph, tw):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 50:
        return
    gross = bool(ph.get('gross'))
    ziel, dest, ias_soll = ph['ziel_alt'], ph['ziel_hdg'], ph['ias_soll']
    t_set = ph['t_set']
    alt0 = ph['alt_start']
    dh = ziel - alt0
    dpsi = ph['d_hdg']
    tol_alt = 50.0 if gross else 20.0
    tol_ias = 5.0 if gross else 3.0
    hold_s = ph.get('halte_s', 30)
    hold = seg(rows, max(ph['t0'], ph['t1'] - hold_s), ph['t1'])
    b.add(name, 'ziel', 'Ziel', f"{ziel:g} ft, {dpsi:+g}° (Kurs {dest:g}°)", '')
    lu = luftunruhe(s)
    if lu is not None:
        b.add(name, 'luftunruhe', 'Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min)', lu, 'ft/min')
    b.add(name, 'eingeschwungen', 'Zielwerte stabil erreicht', 1 if ph.get('t_settled') else 0, '', 'ja', bool(ph.get('t_settled')))
    # Reaktion
    reak = reaktion_s(rows, t_set)
    b.add(name, 'reaktion', 'Reaktion auf Zielwechsel (erste Stellbewegung)', reak, 's', '≤ 2 s', reak is not None and reak <= 2.0)
    # Höhe
    z = [r['t'] for r in s]
    vs1s = glatt(z, [r['vs'] for r in s], 1.0)
    t_fang = None
    if abs(dh) >= 50:
        sign = 1.0 if dh > 0 else -1.0
        ue = max(sign * (r['alt'] - ziel) for r in s if r['t'] >= t_set)
        lim = klemme(0.01 * abs(dh), 25.0 if gross else 10.0, 50.0 if gross else 20.0)
        b.add(name, 'h_ueber', 'Höhen-Überschwingen', max(0.0, ue), 'ft', f'≤ {lim:.0f} ft', ue <= lim)
        vz_soll = tw['climbVerticalSpeedFpm']
        lv = letzte_verletzung(s, t_set, lambda r: r['alt'] - ziel, tol_alt)
        dauer = (lv - t_set) if lv else 0.0
        lim_t = abs(dh) / (vz_soll / 60.0) + 60.0
        b.add(name, 'h_dauer', 'Höhenänderung bis stabil (±Toleranz)', dauer, 's', f'≤ {lim_t:.0f} s', dauer <= lim_t and (lv is None or lv < ph['t1']))
        # Steigrate konstant: mittlere 50 % der Änderung
        mitte = [(v, r) for v, r in zip(vs1s, s) if r['t'] >= t_set and 0.25 <= (r['alt'] - alt0) / dh <= 0.75]
        if len(mitte) > 20:
            vals = [v for v, _ in mitte]
            mw = statistics.fmean(vals)
            streu = statistics.pstdev(vals) / abs(mw) * 100.0 if abs(mw) > 1 else 999.0
            b.add(name, 'vz_mittel', 'Steigrate im mittleren Teil (Mittelwert)', mw, 'ft/min')
            b.add(name, 'vz_streuung', 'Steigrate konstant (Streuung, mittlere 50 %)', streu, '%', 'nur Information (unter Vorbehalt aus den Kriterien genommen)')
            # Zur Information: Streuung um den linearen Trend (die Steigrate nimmt mit der Höhe naturgemäß ab); ohne Bewertung.
            ts = [r['t'] for _, r in mitte]
            tm = statistics.fmean(ts)
            den = sum((t - tm) ** 2 for t in ts)
            slope = sum((t - tm) * (v - mw) for t, v in zip(ts, vals)) / den if den > 0 else 0.0
            rest = [v - (mw + slope * (t - tm)) for t, v in zip(ts, vals)]
            b.add(name, 'vz_streuung_trend', 'Steigrate: Streuung um den linearen Trend (nur Information)',
                  statistics.pstdev(rest) / abs(mw) * 100.0 if abs(mw) > 1 else 999.0, '%')
        tf = next((r['t'] for r in s if r['t'] >= t_set and abs(r['alt'] - ziel) <= tol_alt), None)
        t_fang = tf
    else:
        t_fang = t_set
    # Kurs
    if abs(dpsi) >= 5:
        sign = 1.0 if dpsi > 0 else -1.0
        err = lambda r: angdiff(r['hdgMag'], dest)
        ue = max(sign * err(r) for r in s if r['t'] >= ph.get('t_set_hdg', t_set))
        lim = klemme(0.01 * abs(dpsi), 1.0, 1.5)
        b.add(name, 'k_ueber', 'Kurs-Überschwingen', max(0.0, ue), '°', f'≤ {lim:.1f}°', ue <= lim)
        # Nulldurchgänge des Kursfehlers (Hysterese 0,5°)
        zust, wechsel = 0, 0
        for r in s:
            if r['t'] < ph.get('t_set_hdg', t_set):
                continue
            e = err(r)
            neu = 1 if e > 0.5 else (-1 if e < -0.5 else 0)
            if neu != 0 and zust != 0 and neu != zust:
                wechsel += 1
            if neu != 0:
                zust = neu
        b.add(name, 'k_nulldurchgang', 'Kurs: Nulldurchgänge', float(wechsel), '', '≤ 1', wechsel <= 1)
        omega = math.degrees(G_MS2 * math.tan(math.radians(tw['maxBankDegrees'])) / (tas_kt(s[0]) * 0.514444))
        lim_k = abs(dpsi) / omega + 20.0
        lv = letzte_verletzung(s, ph.get('t_set_hdg', t_set), err, 1.5)
        dauer = (lv - ph.get('t_set_hdg', t_set)) if lv else 0.0
        b.add(name, 'k_dauer', 'Kursänderung bis stabil (±1,5°)', dauer, 's', f'≤ {lim_k:.0f} s (ωmax {omega:.1f}°/s)', dauer <= lim_k and (lv is None or lv < ph['t1']))
    # Kopplung in der Kurve
    kurve = [r for r in s if abs(r['bank']) > 5.0 and r['t'] >= t_set]
    if kurve:
        ia = max(abs(r['ias'] - ias_soll) for r in kurve)
        lim_i = 10.0 if gross else 5.0
        b.add(name, 'kopp_ias', 'IAS in der Kurve (max. Abweichung)', ia, 'kt', f'≤ {lim_i:g} kt', ia <= lim_i)
        if t_fang is not None:
            nach = [r for r in kurve if r['t'] >= t_fang]
            if nach:
                ha = max(abs(r['alt'] - ziel) for r in nach)
                b.add(name, 'kopp_hoehe', 'Höhe in der Kurve nach dem Abfangen (max. Abweichung)', ha, 'ft', f'≤ {tol_alt:g} ft', ha <= tol_alt)
    # Genauigkeit stationär (Haltephase)
    if hold:
        ha = max(abs(r['alt'] - ziel) for r in hold)
        ka = max(abs(angdiff(r['hdgMag'], dest)) for r in hold)
        ia = max(abs(r['ias'] - ias_soll) for r in hold)
        ba = max(abs(r['bank']) for r in hold)
        vz = max(abs(r['vs']) for r in hold)
        b.add(name, 'halt_hoehe', 'Haltephase: Höhe (max. Abweichung)', ha, 'ft', f'≤ {tol_alt:g} ft', ha <= tol_alt)
        b.add(name, 'halt_kurs', 'Haltephase: Kurs (max. Abweichung)', ka, '°', '≤ 1,5°', ka <= 1.5)
        b.add(name, 'halt_ias', 'Haltephase: IAS (max. Abweichung)', ia, 'kt', f'≤ {tol_ias:g} kt', ia <= tol_ias)
        b.add(name, 'halt_bank', 'Haltephase: Querneigung (max.)', ba, '°', '≤ 2°', ba <= 2.0)
        b.add(name, 'halt_vz', 'Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s)', vz, 'ft/min')
    schub_b(b, name, s, hold, t_fang)
    grenzen_b(b, name, s, tw, gross)


def ap_engkurve_kennzahlen(b, name, rows, ph, tw):
    s = seg(rows, ph['t0'], ph.get('t_kreis_ende') or ph['t1'])
    if len(s) < 50:
        return
    gross = bool(ph.get('gross'))
    alt0, ias_soll = ph['alt_start'], ph['ias_soll']
    tol_alt = 50.0 if gross else 20.0
    # Aufgerollter Kurs
    rot, aufg = 0.0, [(s[0]['t'], 0.0)]
    for a, c in zip(s, s[1:]):
        rot += angdiff(c['hdgTrue'], a['hdgTrue'])
        aufg.append((c['t'], rot))
    gesamt = aufg[-1][1]
    b.add(name, 'drehung', 'Gedrehter Winkel', gesamt, '°', '≈ 360°', gesamt >= 340.0)
    t10 = next((t for t, w in aufg if w >= 0.1 * gesamt), None)
    t90 = next((t for t, w in aufg if w >= 0.9 * gesamt), None)
    if t10 is not None and t90 is not None and t90 > t10:
        rate = (0.8 * gesamt) / (t90 - t10)
        mitte = [r for r in s if t10 <= r['t'] <= t90]
        tas = statistics.fmean(tas_kt(r) for r in mitte) * 0.514444
        bank_soll = tw['maxBankDegrees']
        soll = math.degrees(G_MS2 * math.tan(math.radians(bank_soll)) / tas)
        b.add(name, 'drehrate', 'Drehrate (10 % bis 90 % der Drehung)', rate, '°/s', f'≥ {0.9 * soll:.2f} °/s (90 % von {soll:.2f})', rate >= 0.9 * soll)
        b.add(name, 'bank_mittel', 'Querneigung (Mittel zwischen 10 % und 90 %)', statistics.fmean(abs(r['bank']) for r in mitte), '°')
        ha = max(abs(r['alt'] - alt0) for r in mitte)
        lim_i = 10.0 if gross else 5.0
        ia = max(abs(r['ias'] - ias_soll) for r in mitte)
        b.add(name, 'kopp_hoehe', 'Höhe in der Kurve (max. Abweichung)', ha, 'ft', f'≤ {tol_alt:g} ft', ha <= tol_alt)
        b.add(name, 'kopp_ias', 'IAS in der Kurve (max. Abweichung)', ia, 'kt', f'≤ {lim_i:g} kt', ia <= lim_i)
        schub_b(b, name, mitte, None, None)
        thr = glatt([r['t'] for r in mitte], [r['thr'] for r in mitte], 1.0)
        b.add(name, 'schub_spanne_kurve', 'Schub: Spanne in der Kurve (1 s geglättet)', max(thr) - min(thr), 'Punkte')
    else:
        b.add(name, 'drehrate', 'Drehrate', None, '°/s', 'messbar', False)
    ges = seg(rows, ph['t0'], ph['t1'])
    hold = seg(rows, max(ph['t0'], ph['t1'] - ph.get('halte_s', 20)), ph['t1'])
    b.add(name, 'eingeschwungen', 'Nach dem Kreis stabil auf Ausgangshöhe und -kurs', 1 if ph.get('t_settled') else 0, '', 'ja', bool(ph.get('t_settled')))
    if hold:
        ha = max(abs(r['alt'] - alt0) for r in hold)
        b.add(name, 'halt_hoehe', 'Haltephase: Höhe (max. Abweichung)', ha, 'ft', f'≤ {tol_alt:g} ft', ha <= tol_alt)
    grenzen_b(b, name, ges, tw, gross)


def ap_ias_kennzahlen(b, name, rows, ph, tw):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 50:
        return
    gross = bool(ph.get('gross'))
    ias_soll, alt0, delta = ph['ias_soll'], ph['alt_start'], ph['delta']
    t_set = ph['t_set']
    tol_ias = 5.0 if gross else 3.0
    tol_alt = 50.0 if gross else 20.0
    reak = reaktion_s(rows, t_set, (('thr', 4.0),))
    b.add(name, 'reaktion', 'Reaktion auf Zielwechsel (erste Stellbewegung)', reak, 's', '≤ 2 s', reak is not None and reak <= 2.0)
    lv = letzte_verletzung(s, t_set, lambda r: r['ias'] - ias_soll, tol_ias)
    dauer = (lv - t_set) if lv else 0.0
    lim = (60.0 if gross else 30.0) * abs(delta) / (20.0 if gross else 10.0)
    b.add(name, 'ias_dauer', f'IAS-Änderung {delta:+g} kt bis ±{tol_ias:g} kt', dauer, 's', f'≤ {lim:.0f} s', dauer <= lim and (lv is None or lv < ph['t1']))
    ha = max(abs(r['alt'] - alt0) for r in s if r['t'] >= t_set)
    lim_h = 60.0 if gross else 30.0
    b.add(name, 'ias_hoehe', 'Höhe bei IAS-Änderung (max. Abweichung)', ha, 'ft', f'≤ {lim_h:g} ft', ha <= lim_h)
    hold = seg(rows, max(ph['t0'], ph['t1'] - ph.get('halte_s', 30)), ph['t1'])
    if hold:
        ia = max(abs(r['ias'] - ias_soll) for r in hold)
        ha2 = max(abs(r['alt'] - alt0) for r in hold)
        b.add(name, 'halt_ias', 'Haltephase: IAS (max. Abweichung)', ia, 'kt', f'≤ {tol_ias:g} kt', ia <= tol_ias)
        b.add(name, 'halt_hoehe', 'Haltephase: Höhe (max. Abweichung)', ha2, 'ft', f'≤ {tol_alt:g} ft', ha2 <= tol_alt)
    schub_b(b, name, s, hold, ph['t0'] + dauer)
    grenzen_b(b, name, s, tw, gross)


def ap_zielwechsel_kennzahlen(b, name, rows, ph, tw):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 50:
        return
    gross = bool(ph.get('gross'))
    ziel, dest, ias_soll = ph['ziel_alt'], ph['ziel_hdg'], ph['ias_soll']
    alt0, hdg0 = ph['alt0'], ph['hdg_start']
    t_set, t_set2 = ph['t_set'], ph['t_set2']
    tol_alt = 50.0 if gross else 20.0
    tol_ias = 5.0 if gross else 3.0
    b.add(name, 'eingeschwungen', 'Ziele erreicht und stabil', 1 if ph.get('t_settled') else 0, '', 'ja', bool(ph.get('t_settled')))
    reak = reaktion_s(rows, t_set)
    b.add(name, 'reaktion', 'Reaktion auf Zielwechsel (erste Stellbewegung)', reak, 's', '≤ 2 s', reak is not None and reak <= 2.0)
    # Vz wechselt im Manöver nicht das Vorzeichen (Hysterese 100 ft/min) bis zum Erreichen der Zielhöhe.
    z = [r['t'] for r in s]
    vs = glatt(z, [r['vs'] for r in s], 1.0)
    zust, wechsel = 0, 0
    for v, r in zip(vs, s):
        if r['t'] < t_set:
            continue
        if abs(r['alt'] - ziel) <= 100.0:
            break
        neu = 1 if v > 100 else (-1 if v < -100 else 0)
        if neu != 0 and zust != 0 and neu != zust:
            wechsel += 1
        if neu != 0:
            zust = neu
    b.add(name, 'vz_vorzeichen', 'Vz: Vorzeichenwechsel im Manöver', float(wechsel), '', '0', wechsel == 0)
    dh = ziel - alt0
    ue = max((r['alt'] - ziel for r in s if r['t'] >= t_set), default=0.0)
    lim = klemme(0.01 * abs(dh), 25.0 if gross else 10.0, 50.0 if gross else 20.0)
    b.add(name, 'h_ueber', 'Höhen-Überschwingen', max(0.0, ue), 'ft', f'≤ {lim:.0f} ft', ue <= lim)
    dpsi = angdiff(dest, hdg0)
    sign = 1.0 if dpsi > 0 else -1.0
    ke = max((sign * angdiff(r['hdgMag'], dest) for r in s if r['t'] >= t_set), default=0.0)
    limk = klemme(0.01 * abs(dpsi), 1.0, 1.5)
    b.add(name, 'k_ueber', 'Kurs-Überschwingen', max(0.0, ke), '°', f'≤ {limk:.1f}°', ke <= limk)
    kurve = [r for r in s if abs(r['bank']) > 5.0 and r['t'] >= t_set]
    if kurve:
        lim_i = 10.0 if gross else 5.0
        ia = max(abs(r['ias'] - ias_soll) for r in kurve)
        b.add(name, 'kopp_ias', 'IAS in der Kurve (max. Abweichung)', ia, 'kt', f'≤ {lim_i:g} kt', ia <= lim_i)
    hold = seg(rows, max(ph['t0'], ph['t1'] - ph.get('halte_s', 20)), ph['t1'])
    t_fang = next((r['t'] for r in s if r['t'] >= t_set2 and abs(r['alt'] - ziel) <= tol_alt), None)
    if hold:
        ha = max(abs(r['alt'] - ziel) for r in hold)
        ka = max(abs(angdiff(r['hdgMag'], dest)) for r in hold)
        ia = max(abs(r['ias'] - ias_soll) for r in hold)
        b.add(name, 'halt_hoehe', 'Haltephase: Höhe (max. Abweichung)', ha, 'ft', f'≤ {tol_alt:g} ft', ha <= tol_alt)
        b.add(name, 'halt_kurs', 'Haltephase: Kurs (max. Abweichung)', ka, '°', '≤ 1,5°', ka <= 1.5)
        b.add(name, 'halt_ias', 'Haltephase: IAS (max. Abweichung)', ia, 'kt', f'≤ {tol_ias:g} kt', ia <= tol_ias)
    schub_b(b, name, s, hold, t_fang)
    grenzen_b(b, name, s, tw, gross)


def wegpunktfolge_kennzahlen(b, name, rows, ph):
    """Wegpunktfolge nach Testvorschrift C): nur Beobachtung (Dauer, passierte Wegpunkte, Abstand und Höhe beim Passieren), ohne Bewertung."""
    wps = ph.get('waypoints') or []
    s = seg(rows, ph['t0'], ph['t1'])
    if ph.get('ergebnis', '').startswith('nicht geflogen'):
        b.add(name, 'geflogen', 'Route geflogen (nein: Geländehöhen fehlten)', 0, '')
        return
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
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    b.add(name, 'passiert', 'Wegpunkte passiert', len(passes), f'von {len(wps)}')
    for i, r, d, ls, a in passes:
        wp = wps[i]
        b.add(name, f'wp{i + 1}_abstand', f'WP{i + 1}: kleinster Abstand', d, 'm')
        b.add(name, f'wp{i + 1}_hoehe', f'WP{i + 1}: Höhenfehler beim Passieren (Soll {wp["alt"]} ft)', r['alt'] - wp['alt'], 'ft')


def gelaende_kennzahlen(b, name, rows, ph):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return
    # Die Geländeregelung hält 1000 ft über dem Boden unter dem Flugzeug (Simulator) und hebt den Sollwert vor höherem Gelände der
    # GTT-Datei mit einer Rampe an (TerrainFollow.FileHeightAboveGroundFeet); Absenken höchstens 500 ft/min. Vor höherem Gelände
    # liegt die Höhe über Grund daher über dem Sollwert, sicherheitsrelevant ist nur die Unterschreitung.
    ziel = ph.get('agl_soll_ft', AGL_SOLL_FT)
    nutz = [r for r in s if r['t'] >= ph['t0'] + 10]
    err = [r['agl'] - ziel for r in nutz]
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    if 'dauer_sim_s' in ph:
        b.add(name, 'dauer_sim', 'Dauer nach Simulatoruhr', ph['dauer_sim_s'], 's')
    b.add(name, 'agl_soll', 'AGL-Sollwert (Boden unter dem Flugzeug + Abstand)', ziel, 'ft')
    b.add(name, 'agl_err_mean', 'AGL-Abweichung Mittel', statistics.fmean(err), 'ft')
    b.add(name, 'agl_err_std', 'AGL-Abweichung Streuung', statistics.pstdev(err), 'ft')
    unter = max(0.0, -min(err))
    b.add(name, 'agl_unterschreitung', 'Max. Unterschreitung des Sollwerts', unter, 'ft')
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


def lade_bahn(ordner, icao):
    pfad = os.path.join(ordner, 'app-debug.log')
    if not icao or not os.path.isfile(pfad):
        return None
    with open(pfad, encoding='utf-8-sig', errors='replace') as f:
        text = f.read()
    plaene = re.split(r'\[AutoLand\] Airport=(\w+)[^\n]*', text)
    for i in range(len(plaene) - 2, 0, -2):
        if plaene[i] != icao:
            continue
        plan = plaene[i + 1]
        p4 = re.search(r'\[AutoLand\] P4: lat=(-?[\d.]+), lon=(-?[\d.]+);', plan)
        bahn = re.search(r'\[AutoLand\] Bahnmitte=[^;]+; [^=]+=(\d+\.\d+)m; [^=]+=(\d+\.\d+)m;[^\n]*Gegenkurs=([\d.]+)', plan)
        if p4 and bahn:
            lat, lon = map(float, p4.groups())
            laenge, breite, gegenkurs = map(float, bahn.groups())
            return {'lat': lat, 'lon': lon}, laenge, breite, (gegenkurs + 180) % 360
    return None


def bahn_position(row, p4, kurs):
    nord = (row['lat'] - p4['lat']) * 111320.0
    ost = (row['lon'] - p4['lon']) * 111320.0 * math.cos(math.radians(p4['lat']))
    winkel = math.radians(kurs)
    return nord * math.cos(winkel) + ost * math.sin(winkel), ost * math.cos(winkel) - nord * math.sin(winkel)


def landung_kennzahlen(b, name, rows, ph, bahn=None):
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    if ph.get('icao'):
        b.add(name, 'icao', 'Flugplatz', ph['icao'])
        if ph.get('bahn_m') is not None:
            minimum = ph.get('min_bahn_m')
            b.add(name, 'bahn_m', 'Längste Landebahn', float(ph['bahn_m']), 'm',
                  '≥ 1000 m' if minimum is None else f'> {minimum:g} m',
                  ph['bahn_m'] >= 1000 if minimum is None else ph['bahn_m'] > minimum)
    if bahn:
        minimum = ph.get('min_bahn_m')
        b.add(name, 'gewaehlte_bahn_m', 'Länge der tatsächlich gewählten Bahn', bahn[1], 'm',
              '' if minimum is None else f'> {minimum:g} m', None if minimum is None else bahn[1] > minimum)
    for g in (1000, 500, 200, 100, 50, 20):
        r = next((x for x in s if x['onGround'] == 0 and x['agl'] <= g and x['vs'] < 0 and x['t'] > ph['t0'] + 30), None)
        if r:
            b.add(name, f'agl{g}_ias', f'IAS bei {g} ft AGL', r['ias'], 'kt')
            b.add(name, f'agl{g}_vs', f'VS bei {g} ft AGL', r['vs'], 'ft/min')
            if g in (500, 200, 50):
                b.add(name, f'agl{g}_bank', f'Querneigung bei {g} ft AGL', abs(r['bank']), '°')
    td_i = None
    airborne = False
    for i, r in enumerate(s):
        if airborne and r['onGround'] == 1 and r['t'] > ph['t0'] + 5:
            td_i = i
            break
        airborne |= r['onGround'] == 0 and r['agl'] > 20
    b.add(name, 'aufgesetzt', 'Aufgesetzt', 1 if td_i is not None else 0, '', 'ja', td_i is not None)
    if td_i is None:
        return
    td = s[td_i]
    if bahn:
        p4, laenge, breite, kurs = bahn
        laengs, quer = bahn_position(td, p4, kurs)
        innerhalb = 0 <= laengs <= laenge and abs(quer) <= breite / 2
        b.add(name, 'aufsetzen_p4_m', 'Aufsetzposition relativ zu P4 (vorwärts positiv)', laengs, 'm', '30–70 m', 30 <= laengs <= 70)
        b.add(name, 'aufsetzen_p4_fehler_m', 'Abstand zum Soll-Aufsetzpunkt längs der Bahn', abs(laengs - 50), 'm')
        b.add(name, 'aufsetzen_quer_m', 'Seitliche Abweichung beim Aufsetzen', abs(quer), 'm')
        b.add(name, 'aufsetzen_auf_bahn', 'Erster Bodenkontakt innerhalb der gewählten Bahn', int(innerhalb), '', 'ja', innerhalb)
    else:
        b.add(name, 'aufsetzen_p4_m', 'Aufsetzposition relativ zu P4', 'nicht messbar: Bahnplan fehlt', '', '30–70 m', False)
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
    b.add(name, 'aufsetzen_pos_agl_flaps', 'Klappenstufe beim Aufsetzen', td['flaps'], '')
    for key, label in (('gearCenter', 'Bugfahrwerk'), ('gearLeft', 'Hauptfahrwerk links'), ('gearRight', 'Hauptfahrwerk rechts'), ('spoilers', 'Bremsklappen')):
        if key in td:
            b.add(name, f'aufsetzen_{key}', f'{label} beim Aufsetzen', td[key] * 100, '%')
    nach = s[td_i:]
    stop = next((r for r in nach if r['gs'] < 2 and r['onGround'] == 1), None)
    spruenge = []
    luftbeginn = None
    gipfel = 0.0
    for r in nach:
        if r['onGround'] == 0:
            if luftbeginn is None:
                luftbeginn = r['t']
            gipfel = max(gipfel, r['agl'])
        else:
            if luftbeginn is not None and gipfel > 3:
                spruenge.append((gipfel, r['t'] - luftbeginn, r['t'] - td['t']))
            luftbeginn, gipfel = None, 0.0
        if r is stop:
            break
    luft_offen = luftbeginn is not None and gipfel > 3
    sprung = len(spruenge) + int(luft_offen)
    b.add(name, 'prellen', 'Prellen (Wiederabheben nach Aufsetzen)', float(sprung), '×', '0', sprung == 0)
    b.add(name, 'prellen_agl_max', 'Größte Höhe beim Wiederabheben', max([gipfel if luft_offen else 0.0] + [x[0] for x in spruenge]), 'ft AGL')
    if spruenge:
        b.add(name, 'prellen_luftzeit_max', 'Längste gemessene Luftphase bis zum erneuten Aufsetzen', max(x[1] for x in spruenge), 's')
        b.add(name, 'prellen_zweitkontakt', 'Zweiter Bodenkontakt nach dem ersten Aufsetzen', spruenge[0][2], 's')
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
            if last is not None and r['t'] < td['t']:
                fenster = [x for x in seg(s, r['t'] - 1, min(r['t'] + 5, td['t'])) if x['onGround'] == 0]
                if fenster:
                    k = len(kl)
                    b.add(name, f'klappen_{k}_vs_max', f'Klappenwechsel {last:g}→{r["flaps"]:g}: höchste VS (−1/+5 s)', max(x['vs'] for x in fenster), 'ft/min')
            last = r['flaps']
    b.add(name, 'klappen_verlauf', 'Klappenverlauf (Zeit seit Phasenstart : Stellung)', ' → '.join(kl))


def diagramm(rows, phasen, pfad, kopf=''):
    if len(rows) < 2:
        return
    W, H, M = 1400, 900, 60
    t0, t1 = rows[0]['t'], rows[-1]['t']
    panels = [('Höhe MSL (ft)', 'alt', 0, None), ('IAS (kt)', 'ias', 1, None), ('Vertikalgeschwindigkeit (ft/min)', 'vs', 2, None)]
    # Ab zwei Triebwerken (Spalte 'nEng', neuere Protokolle) zeichnet das Diagramm Triebwerk 2 als zweite Linie.
    zwei = max(r.get('nEng', 0) for r in rows) >= 2
    # Kolbenmotor (ENGINE TYPE 0): Drehzahl statt Schubhebel. Alte Protokolle ohne Spalte 'rpm' zeigen den Schubhebel.
    if 'rpm' in rows[0] and rows[0].get('engType') == 0:
        panels.append(('Drehzahl (U/min)' + (' – Triebwerk 1 blau, 2 lila gestrichelt' if zwei else ''), 'rpm', 3, 'rpm2' if zwei else None))
    elif 'thr' in rows[0]:
        panels.append(('Schub (%)' + (' – Triebwerk 1 blau, 2 lila gestrichelt' if zwei else ''), 'thr', 3, 'thr2' if zwei else None))
    ph_h = (H - 2 * M) / len(panels)
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" font-family="Segoe UI" font-size="12">',
           f'<rect width="{W}" height="{H}" fill="white"/>',
           f'<text x="{W / 2}" y="20" text-anchor="middle" font-size="15" font-weight="bold">{kopf}</text>']
    step = max(1, len(rows) // 3000)
    pts = rows[::step]
    for titel, key, i, key2 in panels:
        y0 = M + i * ph_h
        vals = [r[key] for r in pts] + ([r[key2] for r in pts] if key2 else [])
        lo, hi = min(vals), max(vals)
        if hi - lo < 1:
            hi = lo + 1
        out.append(f'<rect x="{M}" y="{y0}" width="{W - 2 * M}" height="{ph_h - 20}" fill="none" stroke="#999"/>')
        out.append(f'<text x="{M}" y="{y0 - 4}" font-weight="bold">{titel}  [{lo:.0f} … {hi:.0f}]</text>')
        d = ' '.join(f'{M + (r["t"] - t0) / (t1 - t0) * (W - 2 * M):.1f},{y0 + (ph_h - 20) * (1 - (r[key] - lo) / (hi - lo)):.1f}' for r in pts)
        color = 'red' if key == 'ias' else '#1f77b4'
        out.append(f'<polyline fill="none" stroke="{color}" stroke-width="1" points="{d}"/>')
        if key2:
            d2 = ' '.join(f'{M + (r["t"] - t0) / (t1 - t0) * (W - 2 * M):.1f},{y0 + (ph_h - 20) * (1 - (r[key2] - lo) / (hi - lo)):.1f}' for r in pts)
            out.append(f'<polyline fill="none" stroke="#9a009a" stroke-width="1" stroke-dasharray="6,3" points="{d2}"/>')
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
    b_typen = [p['typ'] for p in phasen if p['typ'] in B_PHASEN]
    if b_typen:
        # Abnahmeflug B: Segmente (Klein 3, Groß 4), Engkurve, zwei IAS-Sprünge, Zielwechsel; Autostart und Landung gehören nicht dazu.
        gross = any(p.get('gross') for p in phasen if p['typ'] == 'ap_segment')
        voll = (b_typen.count('ap_segment') == (4 if gross else 3) and b_typen.count('ap_engkurve') == 1 and
                b_typen.count('ap_ias') == 2 and b_typen.count('ap_zielwechsel') == 1)
    else:
        voll = {p['typ'] for p in phasen} >= set(PHASEN_DE) and sum(p['typ'] == 'manoever' for p in phasen) == 6
    L.append('')
    if abw or not voll or meta.get('status') != 'ok':
        L.append('**Es ist noch was zu verbessern.**')
    else:
        L.append('**Es ist nichts zu verbessern** nach den aufgezeichneten Richtwerten.')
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
            dateiname = re.sub(r'[\s<>:"/\\|?*\x00-\x1f]+', '_', ph['name']).strip('._')
            with open(os.path.join(ordner, 'phasen', f'{i:02d}_{dateiname}.csv'), 'w', encoding='utf-8', newline='') as f:
                w = csv.DictWriter(f, fieldnames=list(sl[0].keys()))
                w.writeheader()
                w.writerows(sl)
        try:
            if ph['typ'] == 'landung':
                landung_kennzahlen(b, anzeigename(ph), rows, ph, lade_bahn(ordner, ph.get('icao')))
            elif ph['typ'] == 'vorversatz':
                b.add(anzeigename(ph), 'beobachtung_s', 'Beobachtungsdauer', round(ph['t1'] - ph['t0'], 2), 's')
            elif ph['typ'] in B_PHASEN:
                tw_b = typ_b(str(meta.get('flugzeug') or ''))
                {'ap_segment': ap_segment_kennzahlen, 'ap_engkurve': ap_engkurve_kennzahlen, 'ap_ias': ap_ias_kennzahlen,
                 'ap_zielwechsel': ap_zielwechsel_kennzahlen}[ph['typ']](b, anzeigename(ph), rows, ph, tw_b)
            elif ph['typ'] == 'fuenfeck':
                wegpunktfolge_kennzahlen(b, anzeigename(ph), rows, ph)
            else:
                {'start': start_kennzahlen, 'manoever': manoever_kennzahlen,
                 'gelaende': gelaende_kennzahlen}[ph['typ']](b, anzeigename(ph), rows, ph)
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
    n = {'start': 'Start', 'manoever': f"Manöver {ph.get('nr', '')}", 'fuenfeck': 'Wegpunktfolge', 'gelaende': 'Gelände-Höhe', 'landung': 'Landung'}
    return n.get(ph['typ'], ph['name'])


if __name__ == '__main__':
    sys.exit(main())
