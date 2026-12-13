"""Erzeugt aus einem Flugtest-Ordner (flugdaten.csv + phasen.json) Protokoll, Kennzahlen und Diagramm.

Aufruf: python Bericht.py <Protokollordner>

Auto-Landung (Phasentyp 'landung') wird nach den Abnahmekriterien E1-E19, das Durchstarten (Phasentyp 'durchstarten', eigener Teiltest)
nach F1-F4 der Testvorschrift bewertet; die Schlüssel der Kennzahlen heißen e<N>_<teil> bzw. f<N>_<teil> (Abschnitt "Auto-Landung" unten).
"""
import bisect
import csv
import datetime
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
        self.zeilen = []   # (phase, kennzahl, wert, einheit, richtwert, bewertung, schluessel)
        self.kz = {}

    def add(self, phase, schluessel, name, wert, einheit='', richt='', ok=None, hinweis=''):
        """hinweis steht hinter der Bewertung (z. B. 'Spitzenausnahme'); ein Wert 'nicht messbar: <Grund>' wird als NICHT MESSBAR bewertet."""
        wert = rnd(wert, 2) if isinstance(wert, float) else wert
        bew = '' if ok is None else ('OK' if ok else 'ABWEICHUNG')
        if isinstance(wert, str) and wert.startswith('nicht messbar'):
            bew = 'NICHT MESSBAR'
        if hinweis and bew:
            bew += f' ({hinweis})'
        self.zeilen.append((phase, name, wert, einheit, richt, bew, schluessel))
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


def finde_typ(titel):
    """Eintrag des Flugzeugs in aircraft-speeds.json (Spalte 'column' passend zum Flugzeugtitel) oder None."""
    pfad = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'aircraft-speeds.json')
    try:
        with open(pfad, encoding='utf-8') as f:
            tabelle = json.load(f)['aircraftSpeeds']
    except (OSError, ValueError, KeyError):
        return None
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
    return treffer


def typ_b(titel):
    """Typwerte für die Auswertung (aircraft-speeds.json, Abschnitt autopilot, und Geschwindigkeitsgrenzen)."""
    tw = {'large': False, 'maxBankDegrees': 28.0, 'pitchMinDegrees': -8.0, 'pitchMaxDegrees': 12.0, 'climbVerticalSpeedFpm': 700.0,
          'maxClimbVerticalSpeedFpm': 1000.0, 'maxDescentVerticalSpeedFpm': 1000.0, 'maximumRpm': 0.0,
          'loadFactorMinimum': 0.8, 'loadFactorMaximum': 1.25, 'vne': 163.0, 'vno': 129.0, 'vs1': 0.0, 'maxAlphaDegrees': 10.0, 'cruiseSpeedKnots': 0.0}
    treffer = finde_typ(titel)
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


# ---------------------------------------------------------------- Auto-Landung (Testvorschrift E) und Durchstarten (F)
# Bewertet wird nach den Abnahmekriterien E1-E19 und F1-F4 (doc\Testvorgaben.txt, Flugtest\Testvorschrift.md), Klein/Groß je Kriterium.
# Phasentypen in phasen.json: 'landung' (Teil E) und 'durchstarten' (Teil F, eigener Teiltest: t0 = Klick auf Auto-Landung,
# t1 = Ende der Haltephase auf Zielhöhe; optional 'halte_s', Standard 30 s).
# Der Bahnplan (Planpunkte, Bahnlänge, Soll-Aufsetzpunkt, Lichter, Durchstarten) steht im app-debug.log des Laufordners; Klappen und
# Fahrwerk werden aus der Telemetrie gelesen. Fehlt eine Datenquelle, steht "nicht messbar: <Grund>" statt eines geratenen Werts.
E_ICAO = 'EDDV'
FT_M = 0.3048
KT_MS = 0.514444
SPITZE_FAKTOR, SPITZE_S = 1.25, 3.0   # Allgemeine Regeln: Genauigkeitsspitze bis 1,25 x Grenze, insgesamt höchstens 3 s
LUFT_KORRELATION = 0.5                # Abzug der Vertikalluft nur, wenn sie die Abweichung messbar erklärt (|r| >= 0,5)
KLAPPEN_VOLL = {'ATR 72-600': 2}      # letzte Klappenstufe je Typ (AircraftProfile.LandingFinalFlapStage, sonst 3)
# Grenzen (Klein, Groß) nach E1-E19; ein Typ darf in aircraft-speeds.json unter "landingLimits" mit denselben Schlüsseln abweichen.
E_GRENZEN = {
    'bank_eindrehen': (30.0, 30.0), 'quer_pa': (100.0, 200.0), 'kurs_pa': (5.0, 5.0), 'hoehe_pa': (100.0, 100.0),
    'hoehe_p1p3': (50.0, 75.0), 'hoehe_p3abf': (30.0, 50.0), 'quer_p1': (30.0, 50.0), 'quer_p3': (10.0, 20.0), 'kurs_grund': (3.0, 3.0),
    'vs_steigen': (100.0, 100.0), 'g_min': (0.9, 0.9), 'g_max': (1.1, 1.15), 'vs_abw': (150.0, 250.0), 'vs_wechsel': (200.0, 300.0),
    'ias_abw': (5.0, 8.0), 'nick_pp': (2.5, 2.5), 'td_abw': (100.0, 200.0), 'td_anteil': (0.4, 0.4), 'td_quer': (5.0, 8.0),
    'td_kurs': (3.0, 3.0), 'td_bank': (3.0, 3.0), 'td_vs': (300.0, 360.0), 'td_g': (1.3, 1.5), 'td_nick_min': (1.0, 1.0),
    'td_nick_max': (10.0, 8.0), 'rollen_quer': (5.0, 10.0), 'rollen_kurs': (3.0, 3.0), 'bremse_s': (3.0, 3.0), 'spoiler_s': (2.0, 2.0),
    'spoiler_anteil': (0.8, 0.8), 'stillstand_anteil': (0.6, 0.6)}
# Durchstarten F (Klein, Groß)
F_GRENZEN = {'ziel_ueber_bahn': (2000.0, 3000.0), 'ueberschwingen': (100.0, 150.0), 'halten': (50.0, 50.0), 'kurs': (5.0, 5.0),
             'schub_s': (3.0, 3.0), 'steigen_s': (5.0, 5.0)}
LOG_ZEIT = re.compile(r'(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2})(?:\.\d+)? - ')


def typ_landung(titel):
    """Typwerte für Teil E/F: typ_b plus Geschwindigkeits-/Bahngrenzen und optionale Landewerte (fehlt etwas: Standard bzw. None)."""
    tw = typ_b(titel)
    e = finde_typ(titel)
    tw.update({'bekannt': e is not None, 'spalte': e['column'] if e else None, 'vno_typ': 0.0, 'vne_typ': 0.0, 'flap1': 0.0, 'flap_last': 0.0,
               'gear_aus': 0.0, 'gear_ein': 0.0, 'min_bahn': None, 'speedbrake': False, 'idle': 0.0, 'start_schub': 95.0, 'voll': 3,
               'approach': None, 'final': None, 'cut_agl': 5.0, 'grenzen': {}})
    if e:
        ap = e.get('autopilot') or {}
        tw.update(vno_typ=float(e.get('vnoKnots') or 0), vne_typ=float(e.get('vneKnots') or 0), flap1=float(e.get('flapLimitFirstKnots') or 0),
                  flap_last=float(e.get('flapLimitLastKnots') or 0), gear_aus=float(e.get('gearExtendMaxKnots') or 0),
                  gear_ein=float(e.get('gearRetractMaxKnots') or 0), min_bahn=e.get('landingMinimumRunwayMeters'),
                  speedbrake=bool(ap.get('hasSpeedbrake')), idle=float(ap.get('idleThrottlePercent') or 0),
                  voll=KLAPPEN_VOLL.get(e['column'], 3), grenzen=e.get('landingLimits') or {})
        # Startleistung: Dauerleistung bzw. Steigleistung des Typs (Hebelwert), je nachdem was größer ist; abzüglich 5 Punkte Toleranz
        leistung = max(float(ap.get('continuousThrottlePercent') or 0), float(ap.get('climbThrottlePercent') or 0))
        if leistung > 0:
            tw['start_schub'] = leistung - 5.0
        for schluessel, key in (('vs1', 'vs1Knots'), ('approach', 'approachSpeedKnots'), ('final', 'finalApproachSpeedKnots'),
                                ('cut_agl', 'landingThrottleCutAglFeet')):
            wert = e.get(key, ap.get(key))
            if wert:
                tw[schluessel] = float(wert)
    return tw


def ist_gross(titel, meta, ph, tw):
    """Großflugzeug: autopilot.large (aircraft-speeds.json), Phasen-/Testparameter Grossflugzeug oder Titel (wie Flugtest.ps1)."""
    return bool(tw.get('large') or ph.get('gross') or (meta.get('parameter') or {}).get('Grossflugzeug') or
                re.search(r'Airbus|Boeing|A3[2-8]\d|B7[3-8]\d', titel))


def landegrenzen(gross, tw):
    """Grenzen aus E_GRENZEN (Klein/Groß), überschrieben durch "landingLimits" des Typs."""
    g = {k: v[1 if gross else 0] for k, v in E_GRENZEN.items()}
    for k, v in (tw.get('grenzen') or {}).items():
        if k in g and isinstance(v, (int, float)):
            g[k] = float(v)
    return g


def flaps_grenze(tw, stufe):
    """Höchste IAS (kt) für die Klappenstufe: Stufe 1 = flapLimitFirst, ab Stufe 2 flapLimitLast (wie AircraftSpeedTable.FlapLimitKnots)."""
    if stufe <= 0:
        return 0.0
    return tw['flap1'] if stufe == 1 else (tw['flap_last'] if tw['flap_last'] > 0 else tw['flap1'])


def lade_landeplan(ordner):
    """Landeplan des letzten Auto-Landungs-Laufs aus app-debug.log (Umlaute werden ohne Rücksicht auf die Kodierung gelesen).

    Ergebnis: Dict mit Flughafen, Bahn (Länge, Breite, Kurs), Planpunkten PA-P5 (lat, lon, absolute Höhe in ft), Soll-Aufsetzpunkt, Soll-IAS,
    Klappen-/Fahrwerkszeilen, Durchstart-Zeilen und Lichtzuständen; None ohne Protokoll oder ohne Planpunkte."""
    pfad = os.path.join(ordner, 'app-debug.log')
    if not os.path.isfile(pfad):
        return None
    with open(pfad, 'rb') as f:
        daten = f.read()
    try:
        text = daten.decode('utf-8-sig')
    except UnicodeDecodeError:
        text = daten.decode('cp1252', errors='replace')
    zeilen = []
    for z in text.splitlines():
        m = LOG_ZEIT.search(z)
        zeilen.append((datetime.datetime.strptime(m.group(1), '%Y-%m-%d %H:%M:%S') if m else None, z))
    start = next((i for i in range(len(zeilen) - 1, -1, -1) if '[AutoLand] Suche Flugh' in zeilen[i][1]), None)
    if start is None:
        start = next((i for i in range(len(zeilen) - 1, -1, -1) if '[AutoLand] Airport=' in zeilen[i][1]), None)
    if start is None:
        return None
    plan = {'icao': None, 'bahn': None, 'gewaehlt': None, 'kurs': None, 'laenge': None, 'breite': None, 'hoehe_m': None, 'punkte': {},
            'soll_td_m': None, 'soll_ias_final': None, 'td_p4_m': None, 'stillstand_p4_m': None, 'stillstand_anteil': None,
            'durchstarten': [], 'lichter': [], 'passiert': {}, 't_start': zeilen[start][0], 't_aufsetzen': None, 't_ende': None}
    for zeit, z in zeilen[start:]:
        if (m := re.search(r'\[AutoLand\] Airport=(\w+)', z)):
            plan['icao'] = m.group(1)
        elif (m := re.search(r'\[AutoLand\] Runway=(\S+)', z)):
            plan['bahn'] = m.group(1)
        elif (m := re.search(r'\[AutoLand\] Bahnmitte=[^;]+; [^=]+=([\d.]+)m; [^=]+=([\d.]+)m; [^=]+=([\d.]+)m', z)):
            plan['laenge'], plan['breite'], plan['hoehe_m'] = map(float, m.groups())
        elif (m := re.search(r'\[AutoLand\] gew.{1,3}hlt=(\S+); Kurs=([\d.]+)', z)):
            plan['gewaehlt'], plan['kurs'] = m.group(1), float(m.group(2))
        elif (m := re.search(r'\[AutoLand\] (PA|P[1-5]): lat=(-?[\d.]+), lon=(-?[\d.]+); absolute=(-?[\d.]+)ft', z)):
            plan['punkte'][m.group(1)] = (float(m.group(2)), float(m.group(3)), float(m.group(4)))
        elif (m := re.search(r'\[AutoLand\] P4 .{1,3}berflogen: .*?Soll-IAS=([\d.]+)kt; Soll-Aufsetzpunkt=([\d.]+)m', z)):
            plan['soll_ias_final'], plan['soll_td_m'] = float(m.group(1)), float(m.group(2))
        elif (m := re.search(r'\[AutoLand\] Aufsetzposition: P4=(-?[\d.]+)m.*?Soll=([\d.]+)m', z)):
            plan['td_p4_m'], plan['soll_td_m'], plan['t_aufsetzen'] = float(m.group(1)), float(m.group(2)), zeit
        elif (m := re.search(r'\[AutoLand\] Landung beendet: Stillstand bei (-?[\d.]+)m hinter P4 \(([\d.]+)%', z)):
            plan['stillstand_p4_m'], plan['stillstand_anteil'], plan['t_ende'] = float(m.group(1)), float(m.group(2)), zeit
        elif (m := re.search(r'\[AutoLand\] (Durchstart.*)', z)):
            plan['durchstarten'].append((zeit, m.group(1)))
        elif (m := re.search(r'\[AutoLand\] (P[1-4]) passiert:', z)):
            plan['passiert'][m.group(1)] = zeit
    if not all(k in plan['punkte'] for k in ('P4', 'P5')):
        return None
    ab = plan['t_start'] - datetime.timedelta(seconds=3) if plan['t_start'] else None
    for zeit, z in zeilen:
        m = re.search(r'\[Lichter\] Position=(\w+) Beacon=(\w+) Strobe=(\w+) Landelicht=(\w+) Instrumente=(\w+)', z)
        if m and zeit and ab and zeit >= ab:
            plan['lichter'].append((zeit, dict(zip(('Position', 'Beacon', 'Strobe', 'Landelicht', 'Instrumente'), (x == 'True' for x in m.groups())))))
    return plan


def log_zu_t(rows, zeit, toleranz_s=5.0):
    """Telemetriezeit t zu einer Uhrzeit des Debugprotokolls (Ortszeit, Telemetriespalte utcMs); None ohne Zuordnung."""
    paare = [(r['utcMs'], r['t']) for r in rows if r.get('utcMs')]
    if zeit is None or not paare:
        return None
    ms = zeit.timestamp() * 1000.0
    i = bisect.bisect_left([p[0] for p in paare], ms)
    i = min(i, len(paare) - 1)
    return paare[i][1] if abs(paare[i][0] - ms) <= toleranz_s * 1000.0 else None


class Bahn:
    """Bahnkoordinaten aus dem Landeplan: s = Längsabstand von P4 (Richtung P4-P5, vorwärts positiv), q = Querablage zur Planlinie
    PA-P1-P2-P3-P4-P5 (rechts positiv).

    Die Planpunkte liegen auf der verlängerten Bahnachse als Großkreis; in der örtlichen Karte (Meridiane parallel) ist sie ein
    Streckenzug mit leicht wechselndem Kurs (Meridiankonvergenz, bei PA der Großflugzeuge ca. 0,3° und fast 100 m gegenüber der Geraden
    P4-P5). Die Querablage entspricht damit dem "Horizontal=" der App (Abgleich mit dem Protokoll auf 0,5 m)."""

    def __init__(self, plan):
        pts = plan['punkte']
        self.lat0, self.lon0 = pts['P4'][0], pts['P4'][1]
        phi = math.radians(self.lat0)
        # Meter je Grad (WGS84, Reihenentwicklung)
        self.ky = 111132.92 - 559.82 * math.cos(2 * phi) + 1.175 * math.cos(4 * phi)
        self.kx = 111412.84 * math.cos(phi) - 93.5 * math.cos(3 * phi) + 0.118 * math.cos(5 * phi)
        dx, dy = self.xy(pts['P5'][0], pts['P5'][1])
        self.laenge = math.hypot(dx, dy)
        self.ux, self.uy = dx / self.laenge, dy / self.laenge
        self.kurs = plan['kurs'] if plan.get('kurs') is not None else math.degrees(math.atan2(self.ux, self.uy)) % 360.0
        self.breite = plan.get('breite') or 45.0
        stuetz = []
        for k in ('PA', 'P1', 'P2', 'P3', 'P4', 'P5'):
            if k in pts:
                x, y = self.xy(pts[k][0], pts[k][1])
                stuetz.append((x * self.ux + y * self.uy, x, y))
        stuetz.sort()
        self.s_stuetz = [p[0] for p in stuetz]
        self.strecken = []    # (x0, y0, ex, ey, Kurs in ° wahr) je Teilstrecke
        for a, c in zip(stuetz, stuetz[1:]):
            ddx, ddy = c[1] - a[1], c[2] - a[2]
            n = math.hypot(ddx, ddy)
            self.strecken.append((a[1], a[2], ddx / n, ddy / n, math.degrees(math.atan2(ddx, ddy)) % 360.0))

    def xy(self, lat, lon):
        return (lon - self.lon0) * self.kx, (lat - self.lat0) * self.ky

    def strecke(self, s):
        return self.strecken[min(max(bisect.bisect_right(self.s_stuetz, s) - 1, 0), len(self.strecken) - 1)]

    def sq(self, lat, lon):
        x, y = self.xy(lat, lon)
        s = x * self.ux + y * self.uy
        x0, y0, ex, ey, _ = self.strecke(s)
        return s, (x - x0) * ey - (y - y0) * ex

    def kurs_bei(self, s):
        """Kurs der Planlinie (° wahr) bei Längsabstand s."""
        return self.strecke(s)[4]

    def s_punkt(self, plan, name):
        return self.sq(plan['punkte'][name][0], plan['punkte'][name][1])[0]


class Sollkurve:
    """Port von AutoLandDescentCurve.Evaluate (AutoLand.cs): Soll-Höhe über der Bahn (ft) und Steigung (ft/m) je Längsabstand s von P4.

    Waagerecht bis P1, verrundeter Knick bei P1 und P3, Gerade P1-P3, Endanflug zum Bodenpunkt, danach exponentielles Abfangen
    mit Aufsetzen bei `aufsetzen` (m hinter P4); `abfangen` ist der Abfangbeginn (m)."""

    def __init__(self, p1, p3, h1, h3, h4, v_final_kt, aufsetzen):
        self.p1, self.p3, self.h1, self.h3 = p1, p3, h1, h3
        self.aufsetzen = aufsetzen
        self.blend = min(600.0, 0.5 * (p3 - p1))
        self.line = -(h1 - h3) / (p3 - p1)
        self.lam = 1.5 * v_final_kt * 0.5144444444444445
        self.sink_b = 0.6 * 1.5
        glide = (h3 - h4) / -p3
        for _ in range(6):
            self.flare_a = glide * self.lam
            flare_h = self.flare_a - self.sink_b
            if flare_h <= 0:
                raise ValueError('Abfangkurve nicht berechenbar')
            self.abfangen = aufsetzen - self.lam * math.log(self.flare_a / self.sink_b)
            self.boden = self.abfangen + flare_h / glide
            glide = h3 / (self.boden - p3)
        self.glide = glide
        self.final_blend = min(400.0, min(0.5 * (p3 - p1 - self.blend / 2), -p3))
        if self.abfangen <= p3 + self.final_blend / 2:
            raise ValueError('Abfangbeginn vor P3')

    def hoehe(self, x):
        """(Höhe über Bahn in ft, Steigung in ft/m) bei Längsabstand x von P4."""
        p1, p3, blend, fb = self.p1, self.p3, self.blend, self.final_blend
        if x <= p1 - blend / 2:
            return self.h1, 0.0
        if x < p1 + blend / 2:
            u = x - p1 + blend / 2
            return self.h1 + self.line * u * u / (2 * blend), self.line * u / blend
        if x <= p3 - fb / 2:
            return self.h1 + self.line * (x - p1), self.line
        final_slope = -self.glide
        if x < p3 + fb / 2:
            u = x - p3 + fb / 2
            return (self.h3 + self.line * (x - p3) + (final_slope - self.line) * u * u / (2 * fb),
                    self.line + (final_slope - self.line) * u / fb)
        if x < self.abfangen:
            return self.glide * (self.boden - x), final_slope
        if x < self.aufsetzen:
            decay = math.exp(-(x - self.abfangen) / self.lam)
            return self.flare_a * decay - self.sink_b, -self.flare_a / self.lam * decay
        return 0.0, 0.0


def genau(zeit, abw, grenze, faktor=SPITZE_FAKTOR, max_s=SPITZE_S):
    """Genauigkeitsgrenze mit Spitzenausnahme (Allgemeine Regeln): (Urteil 'ok' | 'spitze' | 'abw', Maximum, Dauer über der Grenze in s)."""
    mx = max(abw)
    if mx <= grenze:
        return 'ok', mx, 0.0
    dauer = sum(min(zeit[i] - zeit[i - 1], 0.5) for i in range(1, len(zeit)) if abw[i] > grenze)
    return ('spitze' if mx <= faktor * grenze and dauer <= max_s else 'abw'), mx, dauer


def luft_abzug(zeit, werte, wind_fpm):
    """Zieht den von der Vertikalluft erklärten Böenanteil ab (nur wenn |r| >= LUFT_KORRELATION, sonst Rohwerte); Ergebnis (Werte, r).

    Beide Reihen werden um den gleitenden 30-s-Mittelwert bereinigt; abgezogen wird die Regression auf die Böe (windY)."""
    if len(zeit) < 100:
        return werte, None
    x = [w - m for w, m in zip(wind_fpm, glatt(zeit, wind_fpm, 30.0))]
    y = [v - m for v, m in zip(werte, glatt(zeit, werte, 30.0))]
    sx, sy = statistics.pstdev(x), statistics.pstdev(y)
    if sx < 1e-9 or sy < 1e-9:
        return werte, None
    kov = sum(a * c for a, c in zip(x, y)) / len(x)
    r = kov / (sx * sy)
    if abs(r) < LUFT_KORRELATION:
        return werte, r
    k = kov / (sx * sx)
    return [v - k * a for v, a in zip(werte, x)], r


class Anflug:
    """Bahnbezogene Größen eines Landeanflugs (Telemetriezeilen s der Phase): s/q je Zeile, Zeiten der Planpunkte, Sollkurve,
    Konfigurationswechsel, Aufsetzen und Stillstand. Ohne Bahnplan (plan = None) gibt es nur die reinen Telemetriegrößen."""

    def __init__(self, s, plan, tw, gross):
        self.s, self.plan, self.tw, self.gross = s, plan, tw, gross
        n = len(s)
        self.T = [r['t'] for r in s]
        self.ALT = [r['alt'] for r in s]
        self.AGL = [r['agl'] for r in s]
        self.IAS = [r['ias'] for r in s]
        self.VS = [r['vs'] for r in s]
        self.G = [r['gforce'] for r in s]
        self.NICK = [-r['pitch'] for r in s]          # Nase hoch positiv
        self.THR = [r['thr'] for r in s]
        self.VS1S = glatt(self.T, self.VS, 1.0)
        self.W = glatt(self.T, [r.get('windY', 0.0) * 101.269 for r in s], 1.0)   # Vertikalluft in ft/min (windY in kt)
        self.hinweise = []
        # Aufsetzen: erster Bodenkontakt nach einem Flug über 20 ft AGL; Stillstand: GS unter 2 kt am Boden
        self.td_i = None
        luft = False
        for i, r in enumerate(s):
            if luft and r['onGround'] == 1 and r['t'] > s[0]['t'] + 5:
                self.td_i = i
                break
            luft = luft or (r['onGround'] == 0 and r['agl'] > 20)
        self.stop_i = None
        self.agl_boden = None
        if self.td_i is not None:
            self.stop_i = next((i for i in range(self.td_i, n) if s[i]['gs'] < 2 and s[i]['onGround'] == 1), None)
            ende = self.stop_i if self.stop_i is not None else n - 1
            boden = [r['agl'] for r in s[self.td_i:ende + 1] if r['onGround'] == 1 and r['t'] >= s[self.td_i]['t'] + 1.0]
            self.agl_boden = statistics.median(boden) if boden else s[self.td_i]['agl']
        self.luft_ende = self.td_i if self.td_i is not None else n - 1
        self.t_td = s[self.td_i]['t'] if self.td_i is not None else None
        self.t_stop = s[self.stop_i]['t'] if self.stop_i is not None else None
        self.t_luft_ende = self.T[self.luft_ende]
        # Klappenwechsel in der Luft (t, von, nach) und Fahrwerk (Beginn des Ausfahrens, unten und verriegelt)
        self.klappen = []
        letzte = s[0]['flaps']
        for r in s[1:]:
            if r['flaps'] != letzte:
                if r['onGround'] == 0:
                    self.klappen.append((r['t'], letzte, r['flaps']))
                letzte = r['flaps']
        self.gear_bekannt = 'gearCenter' in s[0]
        self.t_fahrwerk_start = self.t_fahrwerk_unten = None
        if self.gear_bekannt:
            bewegt = [max(r['gearCenter'], r['gearLeft'], r['gearRight']) for r in s]
            unten = [min(r['gearCenter'], r['gearLeft'], r['gearRight']) for r in s]
            self.t_fahrwerk_start = next((self.T[i] for i in range(1, n) if bewegt[i] > 0.02 >= bewegt[i - 1] and s[i]['onGround'] == 0), None)
            self.t_fahrwerk_unten = next((self.T[i] for i in range(n) if unten[i] >= 0.99), None)
        # Bahnplan: s/q, Planpunkt-Zeiten, Sollkurve
        self.bahn = Bahn(plan) if plan else None
        self.kurve = None
        self.ts = {}
        self.t_abf = None
        self.v_final = self.s_td_soll = None
        self.SOLL_ALT = self.SOLL_STEIG = self.S = self.Q = self.KURS_ABW = None
        self._kurs_grund = None
        if self.bahn:
            pts = plan['punkte']
            sq = [self.bahn.sq(r['lat'], r['lon']) for r in s]
            self.S = [p[0] for p in sq]
            self.Q = [p[1] for p in sq]
            self.KURS_ABW = [angdiff(r['hdgTrue'], self.bahn.kurs_bei(x)) for r, x in zip(s, self.S)]
            self.rw = pts['P5'][2]
            self.s_pkt = {k: self.bahn.s_punkt(plan, k) for k in pts}
            self.ts = {k: (self.kreuzung(self.s_pkt[k]) if k in pts else None) for k in ('PA', 'P1', 'P2', 'P3', 'P4')}
            self.v_final = plan.get('soll_ias_final') or tw.get('final')
            self.s_td_soll = plan.get('soll_td_m') or min(0.2 * self.bahn.laenge, 600.0)
            if not self.v_final:
                self.hinweise.append('Endanfluggeschwindigkeit unbekannt (Sollkurve mit 74 kt gerechnet)')
            try:
                self.kurve = Sollkurve(self.s_pkt['P1'], self.s_pkt['P3'], pts['P1'][2] - self.rw, pts['P3'][2] - self.rw,
                                       pts['P4'][2] - self.rw, self.v_final or 74.0, self.s_td_soll)
            except (KeyError, ValueError, ZeroDivisionError):
                self.kurve = None
            if self.kurve:
                hs = [self.kurve.hoehe(x) for x in self.S]
                self.SOLL_ALT = [self.rw + h[0] for h in hs]
                self.SOLL_STEIG = [h[1] for h in hs]
                self.t_abf = self.kreuzung(self.kurve.abfangen)

    def kreuzung(self, s_ziel):
        """Zeit (s) des letzten Überschreitens von s_ziel in Flugrichtung vor dem Aufsetzen bzw. Phasenende; None, wenn nie."""
        for i in range(self.luft_ende, 0, -1):
            if self.S[i - 1] < s_ziel <= self.S[i]:
                d = self.S[i] - self.S[i - 1]
                return self.T[i - 1] + (self.T[i] - self.T[i - 1]) * (s_ziel - self.S[i - 1]) / d if d else self.T[i]
        return None

    def idx(self, t_von, t_bis):
        """Indexbereich [i0, i1) der Zeilen mit t_von <= t <= t_bis; None bei fehlender Grenze oder weniger als 3 Zeilen."""
        if t_von is None or t_bis is None or t_bis <= t_von:
            return None
        i0, i1 = bisect.bisect_left(self.T, t_von), bisect.bisect_right(self.T, t_bis)
        return (i0, i1) if i1 - i0 >= 3 else None

    def i_bei(self, t):
        """Index der letzten Zeile mit Zeit <= t."""
        return max(0, min(bisect.bisect_right(self.T, t) - 1, len(self.T) - 1))

    def kurs_grund_abw(self):
        """Abweichung des Kurses über Grund (aus der Positionsänderung in ±1 s) vom Kurs der Planlinie; 0 bei Stillstand."""
        if self._kurs_grund is None:
            xy = [self.bahn.xy(r['lat'], r['lon']) for r in self.s]
            out = []
            for i, t in enumerate(self.T):
                j0 = bisect.bisect_left(self.T, t - 1.0)
                j1 = min(bisect.bisect_right(self.T, t + 1.0) - 1, len(self.T) - 1)
                dx, dy = xy[j1][0] - xy[j0][0], xy[j1][1] - xy[j0][1]
                out.append(0.0 if math.hypot(dx, dy) < 20.0 else
                           angdiff(math.degrees(math.atan2(dx, dy)) % 360.0, self.bahn.kurs_bei(self.S[i])))
            self._kurs_grund = out
        return self._kurs_grund


def nick_fenster(zeit, nick, ausgenommen, fenster_s=10.0, grenze=2.5):
    """Spitze-Spitze der Nicklage in gleitenden Fenstern (Schritt 1 s) ohne die ausgenommenen Zeitbereiche.

    Ergebnis (größte Spitze-Spitze, längste Zeit in einem Fenster außerhalb eines Bandes der Breite `grenze`); None bei zu wenig Daten."""
    tt, nn, letzte = [], [], None
    for t, v in zip(zeit, nick):
        if any(a <= t <= c for a, c in ausgenommen):
            continue
        if letzte is None or t - letzte >= 0.1:
            tt.append(t)
            nn.append(v)
            letzte = t
    if len(tt) < 20:
        return None
    pp_max, aussen_max, t = 0.0, 0.0, tt[0]
    while True:
        ende = min(t + fenster_s, tt[-1])
        w = nn[bisect.bisect_left(tt, t):bisect.bisect_right(tt, ende)]
        if len(w) >= 5:
            lo, hi = min(w), max(w)
            pp_max = max(pp_max, hi - lo)
            if hi - lo > grenze:
                aussen_max = max(aussen_max, 0.1 * min(sum(v > lo + grenze for v in w), sum(v < hi - grenze for v in w)))
        if ende >= tt[-1]:
            return pp_max, aussen_max
        t += 1.0


class Kriterien:
    """Gemeinsame Ausgabe der Teilurteile für E (Landung) und F (Durchstarten); Schlüssel e<N>_<teil> bzw. f<N>_<teil>."""

    def __init__(self, b, name, praefix, titel):
        self.b, self.name, self.praefix, self.titel = b, name, praefix, titel
        self.erg = {}

    def zeile(self, n, schl, label, wert, einheit='', richt='', urteil=None, hinweis=''):
        """urteil: 'ok' | 'spitze' (bestanden mit Spitzenausnahme) | 'abw' | 'nm' (nicht messbar) | None (nur Information)."""
        ok = None if urteil in (None, 'nm') else urteil in ('ok', 'spitze')
        if urteil == 'spitze':
            hinweis = 'Spitzenausnahme' + (f': {hinweis}' if hinweis else '')
        self.b.add(self.name, f'{self.praefix.lower()}{n}_{schl}', f'{self.praefix}{n} {label}', wert, einheit, richt, ok, hinweis)
        if urteil is not None:
            self.erg.setdefault(n, []).append(urteil)

    def nm(self, n, schl, label, grund, richt=''):
        self.zeile(n, schl, label, f'nicht messbar: {grund}', '', richt, 'nm')

    def genauigkeit(self, n, schl, label, T, fenster, serie, grenze, einheit):
        """Genauigkeitsgrenze (Betrag der Abweichung) mit Spitzenausnahme über das Indexfenster."""
        i0, i1 = fenster
        urteil, mx, dauer = genau(T[i0:i1], [abs(v) for v in serie[i0:i1]], grenze)
        self.zeile(n, schl, label, mx, einheit, f'≤ {grenze:g} {einheit} (Spitze ≤ {SPITZE_FAKTOR * grenze:.3g} {einheit} bis {SPITZE_S:g} s)',
                   urteil, f'{dauer:.1f} s über der Grenze' if dauer > 0 else '')

    def abschluss(self, gesamt_name):
        """Gesamturteil je Kriterium (Zeile <p><N>_gesamt) und Gesamturteil des Teils (<p>_gesamt)."""
        stand = {}
        p = self.praefix
        for n in sorted(self.titel):
            u = self.erg.get(n, [])
            if 'abw' in u:
                text, ok = 'nicht erfüllt', False
            elif not u or all(x == 'nm' for x in u):
                text, ok = 'nicht messbar', None
            elif 'nm' in u:
                text, ok = 'erfüllt, Teile nicht messbar', None
            else:
                text, ok = ('erfüllt (mit Spitzenausnahme)' if 'spitze' in u else 'erfüllt'), True
            self.b.add(self.name, f'{p.lower()}{n}_gesamt', f'{p}{n} gesamt: {self.titel[n]}', text, '', '', ok)
            stand[n] = ok
        n_ok = sum(v is True for v in stand.values())
        n_abw = sum(v is False for v in stand.values())
        n_nm = len(stand) - n_ok - n_abw
        text = f'{n_ok} von {len(stand)} Kriterien erfüllt' + (f', {n_abw} nicht erfüllt' if n_abw else '') + (f', {n_nm} nicht (voll) messbar' if n_nm else '')
        self.b.add(self.name, f'{p.lower()}_gesamt', f'Gesamturteil {gesamt_name}: alle Kriterien {p}{min(stand)}–{p}{max(stand)} erfüllt',
                   text, '', 'alle erfüllt', False if n_abw else (True if n_nm == 0 else None))


class LandeBewertung(Kriterien):
    """Wertet einen Anflug (Anflug) nach den Abnahmekriterien E1-E19 aus."""
    TITEL = {1: 'Flughafen und Bahn', 2: 'Eindrehen: Querneigung, IAS', 3: 'Ab PA: Querablage, Kurs, Höhe', 4: 'Höhenabweichung zur Sollkurve',
             5: 'Querablage und Kurs über Grund', 6: 'Stetiger Sinkflug: VS, g, VS-Abweichung', 7: 'Klappen-/Fahrwerkswechsel ohne Hüpfer',
             8: 'IAS: Soll, Minimum, Klappen-/Fahrwerksgrenzen', 9: 'Konfiguration (Klappen, Fahrwerk)', 10: 'Nick ruhig, kein Durchstarten',
             11: 'Schub auf Leerlauf', 12: 'Aufsetzpunkt', 13: 'Querablage, Kurs, Querneigung beim Aufsetzen', 14: 'Sinkrate und g beim Aufsetzen',
             15: 'Nicklage und IAS beim Aufsetzen', 16: 'Kein Prellen', 17: 'Ausrollen', 18: 'Stillstand', 19: 'Lichter'}

    def __init__(self, b, name, A, G, ph, meta, tw):
        super().__init__(b, name, 'E', self.TITEL)
        self.A, self.G, self.ph, self.meta, self.tw = A, G, ph, meta, tw
        self.anflug_h = 3000.0 if A.gross else 1500.0

    def ohne_plan(self, n, schl, label):
        self.nm(n, schl, label, 'Bahnplan (app-debug.log mit Planpunkten) fehlt')

    def fenster(self, n, schl, label, von, bis, grund):
        """Indexfenster oder None (dann steht "nicht messbar" im Bericht)."""
        f = self.A.idx(self.A.ts.get(von) if isinstance(von, str) else von, self.A.ts.get(bis) if isinstance(bis, str) else bis)
        if f is None:
            self.nm(n, schl, label, grund)
        return f

    def vs_korrigiert(self):
        """Vertikalgeschwindigkeit (1 s geglättet) mit Böenabzug (nur bei messbarer Korrelation mit der Vertikalluft) von 5 s vor P1 bis
        zum Aufsetzen: ((Index-Bereich), VS-Reihe über alle Zeilen, Korrelation r)."""
        A = self.A
        t_p1 = A.ts.get('P1')
        i0 = A.idx(t_p1 - 5.0 if t_p1 is not None else None, A.t_luft_ende)
        if i0 is None:
            return None
        a, c = i0
        werte, r = luft_abzug(A.T[a:c], A.VS1S[a:c], A.W[a:c])
        serie = [0.0] * len(A.T)
        serie[a:c] = werte
        return (a, c), serie, r

    # ------------------------------------------------------------------ Stufe 1: Eindrehen
    def e1(self):
        A, n = self.A, 1
        plan = A.plan or {}
        icao = plan.get('icao') or self.ph.get('icao')
        soll = (self.meta.get('parameter') or {}).get('LandingIcao') or self.ph.get('icao_soll') or E_ICAO
        if icao:
            self.zeile(n, 'flughafen', 'Gewählter Flughafen', icao, '', f'= {soll}', 'ok' if icao == soll else 'abw')
        else:
            self.nm(n, 'flughafen', 'Gewählter Flughafen', 'kein Flughafen im Protokoll')
        laenge = plan.get('laenge')
        if laenge is None:
            self.nm(n, 'bahn', 'Länge der gewählten Bahn', 'Bahnlänge fehlt im app-debug.log')
        elif self.tw['min_bahn']:
            self.zeile(n, 'bahn', f"Länge der gewählten Bahn ({plan.get('gewaehlt') or '?'})", laenge, 'm', f"> {self.tw['min_bahn']:g} m (landingMinimumRunwayMeters)",
                       'ok' if laenge > self.tw['min_bahn'] else 'abw')
        else:
            self.zeile(n, 'bahn', f"Länge der gewählten Bahn ({plan.get('gewaehlt') or '?'})", laenge, 'm',
                       'landingMinimumRunwayMeters des Typs unbekannt, nur Information')

    def e2(self):
        A, n = self.A, 2
        if A.plan is None:
            return self.ohne_plan(n, 'bank', 'Querneigung im Eindrehen')
        f = A.idx(A.T[0], A.ts.get('PA'))
        if f is None:
            return self.nm(n, 'bank', 'Querneigung und IAS im Eindrehen', 'PA im aufgezeichneten Bereich nicht überflogen')
        bank = [r['bank'] for r in A.s]
        self.genauigkeit(n, 'bank', 'Querneigung im Eindrehen (Maximum)', A.T, f, bank, self.G['bank_eindrehen'], '°')
        grenze, quelle = ((self.tw['vno_typ'], 'VNO') if self.tw['vno_typ'] > 0 else
                          ((self.tw['vne_typ'] - 10.0, 'VNE − 10 kt') if self.tw['vne_typ'] > 0 else (None, '')))
        if not self.tw['bekannt'] or grenze is None:
            return self.nm(n, 'ias', 'IAS im Eindrehen (Maximum)', 'VNO/VNE des Typs fehlen in aircraft-speeds.json')
        mx = max(A.IAS[f[0]:f[1]])
        self.zeile(n, 'ias', 'IAS im Eindrehen (Maximum)', mx, 'kt', f'< {grenze:g} kt ({quelle})', 'ok' if mx < grenze else 'abw')

    def e3(self):
        A, n = self.A, 3
        if A.plan is None:
            return self.ohne_plan(n, 'quer', 'Querablage ab PA')
        f = self.fenster(n, 'quer', 'Ab PA bis P1', 'PA', 'P1', 'PA oder P1 im aufgezeichneten Bereich nicht überflogen')
        if f is None:
            return
        self.genauigkeit(n, 'quer', 'Querablage PA bis P1 (Maximum)', A.T, f, A.Q, self.G['quer_pa'], 'm')
        self.genauigkeit(n, 'kurs', 'Kursabweichung zur Bahn PA bis P1 (Maximum)', A.T, f, A.KURS_ABW, self.G['kurs_pa'], '°')
        self.genauigkeit(n, 'hoehe', f'Höhe über Bahn gegenüber {self.anflug_h:g} ft, PA bis P1 (Maximum)', A.T, f,
                         [h - A.rw - self.anflug_h for h in A.ALT], self.G['hoehe_pa'], 'ft')

    # ------------------------------------------------------------------ Stufe 2: Landeanflug
    def e4(self):
        A, n = self.A, 4
        if A.plan is None:
            return self.ohne_plan(n, 'p1p3', 'Höhenabweichung zur Sollkurve')
        if A.kurve is None:
            return self.nm(n, 'p1p3', 'Höhenabweichung zur Sollkurve', 'Sollkurve aus den Planpunkten nicht berechenbar')
        dh = [h - s for h, s in zip(A.ALT, A.SOLL_ALT)]
        f = self.fenster(n, 'p1p3', 'P1 bis P3', 'P1', 'P3', 'P1 oder P3 im aufgezeichneten Bereich nicht überflogen')
        if f:
            self.genauigkeit(n, 'p1p3', 'Höhenabweichung P1 bis P3 (Maximum)', A.T, f, dh, self.G['hoehe_p1p3'], 'ft')
        f = self.fenster(n, 'p3abf', 'P3 bis Abfangbeginn', A.ts.get('P3'), A.t_abf or A.t_luft_ende, 'P3 oder Abfangbeginn im aufgezeichneten Bereich nicht überflogen')
        if f:
            self.genauigkeit(n, 'p3abf', 'Höhenabweichung P3 bis Abfangbeginn (Maximum)', A.T, f, dh, self.G['hoehe_p3abf'], 'ft')

    def e5(self):
        A, n = self.A, 5
        if A.plan is None:
            return self.ohne_plan(n, 'quer_p1', 'Querablage ab P1')
        f = self.fenster(n, 'quer_p1', 'Querablage ab P1', A.ts.get('P1'), A.t_luft_ende, 'P1 im aufgezeichneten Bereich nicht überflogen')
        if f:
            self.genauigkeit(n, 'quer_p1', 'Querablage P1 bis Aufsetzen (Maximum)', A.T, f, A.Q, self.G['quer_p1'], 'm')
            self.genauigkeit(n, 'kurs', 'Kurs über Grund gegenüber der Bahn, P1 bis Aufsetzen (Maximum)', A.T, f, A.kurs_grund_abw(), self.G['kurs_grund'], '°')
        f = self.fenster(n, 'quer_p3', 'Querablage ab P3', A.ts.get('P3'), A.t_luft_ende, 'P3 im aufgezeichneten Bereich nicht überflogen')
        if f:
            self.genauigkeit(n, 'quer_p3', 'Querablage P3 bis Aufsetzen (Maximum)', A.T, f, A.Q, self.G['quer_p3'], 'm')

    def e6(self):
        A, n = self.A, 6
        if A.plan is None:
            return self.ohne_plan(n, 'vs_steigen', 'Stetiger Sinkflug')
        v = self.vs_korrigiert()
        if v is None:
            return self.nm(n, 'vs_steigen', 'Stetiger Sinkflug', 'P1 im aufgezeichneten Bereich nicht überflogen')
        (a, c), vsk, r = v
        f = A.idx(A.ts.get('P1'), A.t_abf or A.t_luft_ende)
        if f is None:
            return self.nm(n, 'vs_steigen', 'Stetiger Sinkflug', 'P1 bis Abfangbeginn nicht aufgezeichnet')
        i0, i1 = f
        luft = ('Vertikalluft nicht abgezogen' if r is None or abs(r) < LUFT_KORRELATION else 'nach Abzug der Vertikalluft')
        if r is not None:
            self.zeile(n, 'luft_r', 'Vertikalluft: Korrelation mit der VS-Abweichung (Abzug erst ab |r| ≥ 0,5)', r, '', 'nur Information')
        mx = max(vsk[i0:i1])
        self.zeile(n, 'vs_steigen', f'Höchste VS im Sinkflug P1 bis Abfangbeginn ({luft})', mx, 'ft/min', f"≤ +{self.G['vs_steigen']:g} ft/min",
                   'ok' if mx <= self.G['vs_steigen'] else 'abw')
        g, rg = luft_abzug(A.T[i0:i1], A.G[i0:i1], A.W[i0:i1])
        gmin, gmax = min(g), max(g)
        luft_g = 'Vertikalluft nicht abgezogen' if rg is None or abs(rg) < LUFT_KORRELATION else 'nach Abzug der Vertikalluft'
        if rg is not None:
            self.zeile(n, 'g_luft_r', 'Vertikalluft: Korrelation mit g (Abzug erst ab |r| ≥ 0,5)', rg, '', 'nur Information')
        self.zeile(n, 'g', f'Vertikalbeschleunigung P1 bis Abfangbeginn, Min … Max ({luft_g})', f'{gmin:.2f} … {gmax:.2f}', 'g',
                   f"{self.G['g_min']:g} … {self.G['g_max']:g}", 'ok' if gmin >= self.G['g_min'] and gmax <= self.G['g_max'] else 'abw')
        if A.SOLL_STEIG is None:
            return self.nm(n, 'vs_abw', 'VS-Abweichung vom Soll', 'Sollkurve aus den Planpunkten nicht berechenbar')
        soll = [st * r_['gs'] * KT_MS * 60.0 for st, r_ in zip(A.SOLL_STEIG, A.s)]
        abw = [v_ - s_ for v_, s_ in zip(A.VS1S, soll)]
        wa, ra = luft_abzug(A.T[i0:i1], abw[i0:i1], A.W[i0:i1])
        luft_a = 'Vertikalluft nicht abgezogen' if ra is None or abs(ra) < LUFT_KORRELATION else 'nach Abzug der Vertikalluft'
        mx = max(abs(x) for x in wa)
        self.zeile(n, 'vs_abw', f'Größte VS-Abweichung vom Soll (Steigung × Bodengeschwindigkeit), P1 bis Abfangbeginn ({luft_a})', mx, 'ft/min',
                   f"≤ {self.G['vs_abw']:g} ft/min", 'ok' if mx <= self.G['vs_abw'] else 'abw')

    def ereignisse(self):
        """Konfigurationswechsel zwischen P1 und Aufsetzen: [(t, Text, Stufe)]; Fahrwerk als ('Fahrwerk ausfahren', None)."""
        A = self.A
        t_von = A.ts.get('P1') if A.ts.get('P1') is not None else A.T[0]
        ev = [(t, f'Klappen {von:g}→{nach:g}', nach) for t, von, nach in A.klappen if nach > von and t_von <= t <= A.t_luft_ende]
        if A.t_fahrwerk_start is not None and t_von <= A.t_fahrwerk_start <= A.t_luft_ende:
            ev.append((A.t_fahrwerk_start, 'Fahrwerk ausfahren', None))
        return sorted(ev)

    def e7(self):
        A, n = self.A, 7
        v = self.vs_korrigiert()
        if A.plan is None or v is None:
            return self.nm(n, 'wechsel', 'VS-Änderung nach Konfigurationswechseln', 'Bahnplan oder P1 fehlt')
        _, vsk, _ = v
        ev = self.ereignisse()
        if not ev:
            return self.nm(n, 'wechsel', 'VS-Änderung nach Konfigurationswechseln', 'kein Klappen- oder Fahrwerkswechsel zwischen P1 und Aufsetzen aufgezeichnet')
        for k, (t, text, _) in enumerate(ev, 1):
            a = A.idx(t - 2.5, t - 1.5)
            c = A.idx(t, min(t + 10.0, A.t_luft_ende))
            if a is None or c is None:
                self.nm(n, f'wechsel{k}', f'VS-Änderung binnen 10 s nach {text} (t = {t:.0f} s)', 'zu wenig Daten vor/nach dem Wechsel')
                continue
            ref = statistics.fmean(vsk[a[0]:a[1]])
            mx = max(abs(x - ref) for x in vsk[c[0]:c[1]])
            self.zeile(n, f'wechsel{k}', f'VS-Änderung binnen 10 s nach {text} (t = {t:.0f} s)', mx, 'ft/min', f"≤ {self.G['vs_wechsel']:g} ft/min gegenüber 2 s vor dem Wechsel",
                       'ok' if mx <= self.G['vs_wechsel'] else 'abw')

    def e8(self):
        A, n, tw = self.A, 8, self.tw
        if A.plan is None:
            return self.ohne_plan(n, 'ias_p1p3', 'IAS-Abweichung vom Soll')
        v_fin = tw['final'] or A.v_final
        v_app = tw['approach'] or (A.v_final + 20.0 if A.v_final else None)
        if A.v_final and tw['final'] and abs(A.v_final - tw['final']) > 0.5:
            self.zeile(n, 'soll_log', 'Endanflug-Soll-IAS laut Protokoll (geflogen)', A.v_final, 'kt',
                       f"nur Information; bewertet wird gegen die Typwerte {tw['approach']} / {tw['final']} kt")
        for schl, label, von, bis, soll in (
                ('ias_p1p3', 'IAS-Abweichung vom Soll, 20 s nach P1 bis P3', A.ts.get('P1'), A.ts.get('P3'), v_app),
                ('ias_p3', 'IAS-Abweichung vom Soll, 20 s nach P3 bis Abfangbeginn', A.ts.get('P3'), A.t_abf or A.t_luft_ende, v_fin)):
            if soll is None:
                self.nm(n, schl, label, 'Soll-IAS unbekannt (kein Typwert, keine Zeile "P4 überflogen" im app-debug.log)')
                continue
            f = A.idx(von + 20.0 if von is not None else None, bis)
            if f is None:
                self.nm(n, schl, label, 'Planpunkte im aufgezeichneten Bereich nicht überflogen oder Abschnitt unter 20 s')
                continue
            self.genauigkeit(n, schl, f'{label} (Soll {soll:g} kt)', A.T, f, [x - soll for x in A.IAS], self.G['ias_abw'], 'kt')
        f = A.idx(A.ts.get('P1'), A.t_luft_ende)
        if f is None:
            self.nm(n, 'ias_min', 'IAS-Minimum ab P1', 'P1 im aufgezeichneten Bereich nicht überflogen')
        elif tw['vs1'] > 0:
            mn = min(A.IAS[f[0]:f[1]])
            self.zeile(n, 'ias_min', 'IAS-Minimum ab P1', mn, 'kt', f"≥ {1.2 * tw['vs1']:.1f} kt (1,2 × VS1 {tw['vs1']:g} kt)", 'ok' if mn >= 1.2 * tw['vs1'] else 'abw')
        else:
            self.nm(n, 'ias_min', 'IAS-Minimum ab P1 gegenüber 1,2 × VS1', f'VS1 des Typs unbekannt (IAS-Minimum {min(A.IAS[f[0]:f[1]]):.1f} kt)')
        ev = [e for e in self.ereignisse() if e[2] is not None or tw['gear_aus'] > 0]
        for k, (t, text, stufe) in enumerate(ev, 1):
            ias = A.IAS[A.i_bei(t)]
            grenze = flaps_grenze(tw, stufe) if stufe is not None else tw['gear_aus']
            if grenze <= 0 or not tw['bekannt']:
                self.nm(n, f'grenze{k}', f'IAS bei {text}', 'Klappen-/Fahrwerksgrenze des Typs fehlt in aircraft-speeds.json')
                continue
            self.zeile(n, f'grenze{k}', f'IAS bei {text} (t = {t:.0f} s)', ias, 'kt', f'≤ {grenze:g} kt', 'ok' if ias <= grenze else 'abw')
        # Harte Grenze VFE: auch zwischen den Wechseln darf die IAS die Grenze der ausgefahrenen Stufe nicht überschreiten (0,5 kt Messtoleranz)
        f = A.idx(A.ts.get('P1') if A.ts.get('P1') is not None else A.T[0], A.t_luft_ende)
        if f and tw['bekannt'] and tw['flap1'] > 0:
            ueber = sum(min(A.T[i] - A.T[i - 1], 0.5) for i in range(max(f[0], 1), f[1])
                        if A.s[i]['flaps'] > 0 and A.IAS[i] > flaps_grenze(tw, int(A.s[i]['flaps'])) + 0.5)
            self.zeile(n, 'vfe_dauer', 'Zeit mit IAS über der Klappengrenze (VFE) der ausgefahrenen Stufe, P1 bis Aufsetzen', ueber, 's', '0 s (harte Grenze)', 'ok' if ueber == 0 else 'abw')

    def e9(self):
        A, n, tw = self.A, 9, self.tw
        if A.plan is None:
            return self.ohne_plan(n, 'stufe1', 'Klappen Stufe 1 nicht vor P2')
        ev = [e for e in A.klappen if e[2] > e[1]]
        erste = next((e for e in ev if e[1] == 0), None)
        t_p2, t_p3 = A.ts.get('P2'), A.ts.get('P3')
        if t_p2 is None:
            self.nm(n, 'stufe1', 'Klappen Stufe 1 nicht vor P2', 'P2 im aufgezeichneten Bereich nicht überflogen')
        elif erste is None:
            self.nm(n, 'stufe1', 'Klappen Stufe 1 nicht vor P2', 'Klappenstufe 1 in der Aufzeichnung nicht gesetzt oder Klappen schon beim Start ausgefahren')
        else:
            self.zeile(n, 'stufe1', 'Klappen Stufe 1 gesetzt gegenüber P2 (negativ = vor P2)', erste[0] - t_p2, 's', '≥ −1 s (nicht vor P2)',
                       'ok' if erste[0] >= t_p2 - 1.0 else 'abw')
        if A.t_fahrwerk_start is not None and A.ts.get('P1') is not None:
            self.zeile(n, 'fahrwerk_start', 'Fahrwerk: Beginn des Ausfahrens nach P1 (Bremshilfe ab P1 erlaubt)', A.t_fahrwerk_start - A.ts['P1'], 's', 'nur Information')
        if t_p3 is None:
            return self.nm(n, 'voll', 'Klappen voll und Fahrwerk unten bei P3', 'P3 im aufgezeichneten Bereich nicht überflogen')
        i = A.i_bei(t_p3 + 2.0)
        stufe = A.s[i]['flaps']
        self.zeile(n, 'voll', 'Klappenstufe 2 s nach P3 (voll erforderlich)', stufe, '', f"≥ {tw['voll']} (Toleranz 2 s)", 'ok' if stufe >= tw['voll'] else 'abw')
        if not A.gear_bekannt:
            self.nm(n, 'fahrwerk', 'Fahrwerk unten und verriegelt bei P3', 'Fahrwerksspalten fehlen in flugdaten.csv')
        else:
            r = A.s[i]
            unten = min(r['gearCenter'], r['gearLeft'], r['gearRight'])
            self.zeile(n, 'fahrwerk', 'Fahrwerk (kleinste Stellung) 2 s nach P3', unten, '', '≥ 0,99 (unten und verriegelt)', 'ok' if unten >= 0.99 else 'abw')
        sprung = [e for e in ev if e[2] - e[1] > 1 and e[0] < t_p3 - 0.5]
        self.zeile(n, 'folge', 'Klappenstufen in Folge (übersprungene Stufen vor P3)', float(len(sprung)), '', '0',
                   'ok' if not sprung else 'abw', '' if not sprung else ', '.join(f'{e[1]:g}→{e[2]:g} bei {e[0]:.0f} s' for e in sprung))

    def e10(self):
        A, n = self.A, 10
        if A.plan is None:
            return self.ohne_plan(n, 'nick', 'Nick ruhig')
        f = A.idx(A.ts.get('P1'), A.t_abf or A.t_luft_ende)
        if f is None:
            self.nm(n, 'nick', 'Nick Spitze-Spitze P1 bis Abfangbeginn', 'P1 im aufgezeichneten Bereich nicht überflogen')
        else:
            # Ausgenommen: 3 s um jeden Klappen-/Fahrwerkswechsel (0,5 s davor, 2,5 s danach)
            ausn = [(t - 0.5, t + 2.5) for t, _, _ in self.ereignisse()]
            erg = nick_fenster(A.T[f[0]:f[1]], A.NICK[f[0]:f[1]], ausn, 10.0, self.G['nick_pp'])
            if erg is None:
                self.nm(n, 'nick', 'Nick Spitze-Spitze P1 bis Abfangbeginn', 'zu wenig Daten nach Abzug der Wechselzeiten')
            else:
                pp, aussen = erg
                grenze = self.G['nick_pp']
                urteil = 'ok' if pp <= grenze else ('spitze' if pp <= SPITZE_FAKTOR * grenze and aussen <= SPITZE_S else 'abw')
                self.zeile(n, 'nick', 'Nick Spitze-Spitze im 10-s-Fenster, P1 bis Abfangbeginn (Maximum)', pp, '°',
                           f'≤ {grenze:g}° (Spitze ≤ {SPITZE_FAKTOR * grenze:.3g}° bis {SPITZE_S:g} s; 3 s um Konfigurationswechsel ausgenommen)',
                           urteil, f'{aussen:.1f} s außerhalb' if aussen > 0 else '')
        ds = A.plan['durchstarten']
        self.zeile(n, 'durchstarten', 'Durchstart-Auslösung im Standardtest', float(len(ds)), '×', '0', 'ok' if not ds else 'abw',
                   '' if not ds else ds[0][1][:80])

    # ------------------------------------------------------------------ Stufe 3: Landung und Ausrollen
    def e11(self):
        A, n = self.A, 11
        if A.plan is None or A.t_td is None:
            return self.nm(n, 'leerlauf', 'Schub auf Leerlauf', 'Bahnplan fehlt oder kein Aufsetzen aufgezeichnet')
        leer = self.tw['idle'] + 3.0
        kandidaten = []
        if A.t_abf is not None:
            kandidaten.append(A.t_abf)
        i3 = A.idx(A.ts.get('P3') if A.ts.get('P3') is not None else A.T[0], A.t_td)
        if i3:
            t_agl = next((A.T[i] for i in range(i3[0], i3[1]) if A.AGL[i] - A.agl_boden <= self.tw['cut_agl']), None)
            if t_agl is not None:
                kandidaten.append(t_agl)
        if not kandidaten:
            return self.nm(n, 'leerlauf', 'Schub auf Leerlauf', 'Abfangbeginn nicht bestimmbar')
        frist = min(kandidaten) + 1.0      # 1 s Toleranz für Zeitzuordnung und Hebelbewegung
        thr = A.THR[A.i_bei(frist)]
        self.zeile(n, 'leerlauf', f'Schubhebel beim Abfangbeginn bzw. {self.tw["cut_agl"]:g} ft über Boden (+1 s)', thr, '%', f'≤ {leer:g} % (Leerlauf {self.tw["idle"]:g} % + 3)', 'ok' if thr <= leer else 'abw')
        f = A.idx(frist, A.t_stop if A.t_stop is not None else A.T[-1])
        if f:
            mx = max(A.THR[f[0]:f[1]])
            self.zeile(n, 'nicht_angehoben', 'Höchster Schub nach dem Leerlauf (nicht wieder angehoben)', mx, '%', f'≤ {leer:g} %', 'ok' if mx <= leer else 'abw')

    def e12(self):
        A, n = self.A, 12
        if A.plan is None or A.td_i is None:
            return self.nm(n, 'aufsetzpunkt', 'Aufsetzpunkt', 'Bahnplan fehlt oder kein Aufsetzen aufgezeichnet')
        s_td = A.S[A.td_i]
        soll, tol, bis = A.s_td_soll, self.G['td_abw'], self.G['td_anteil'] * A.bahn.laenge
        self.zeile(n, 'aufsetzpunkt', 'Aufsetzpunkt hinter P4 (erster Bodenkontakt)', s_td, 'm', f'Soll {soll:.0f} m ± {tol:g} m', 'ok' if abs(s_td - soll) <= tol else 'abw',
                   f'Abweichung {s_td - soll:+.0f} m')
        self.zeile(n, 'bereich', 'Aufsetzpunkt in Prozent der Bahnlänge', 100.0 * s_td / A.bahn.laenge, '%', f"0 … {100 * self.G['td_anteil']:g} %",
                   'ok' if 0 <= s_td <= bis else 'abw')

    def e13(self):
        A, n = self.A, 13
        if A.plan is None or A.td_i is None:
            return self.nm(n, 'quer', 'Aufsetzen: Querablage, Kurs, Querneigung', 'Bahnplan fehlt oder kein Aufsetzen aufgezeichnet')
        i = A.td_i
        quer, kurs = abs(A.Q[i]), abs(A.KURS_ABW[max(i - 1, 0)])
        bank = abs(A.s[max(i - 1, 0)]['bank'])
        self.zeile(n, 'quer', 'Querablage beim Aufsetzen', quer, 'm', f"≤ {self.G['td_quer']:g} m", 'ok' if quer <= self.G['td_quer'] else 'abw')
        self.zeile(n, 'kurs', 'Kursabweichung zur Bahn beim Aufsetzen', kurs, '°', f"≤ {self.G['td_kurs']:g}°", 'ok' if kurs <= self.G['td_kurs'] else 'abw')
        self.zeile(n, 'bank', 'Querneigung beim Aufsetzen', bank, '°', f"≤ {self.G['td_bank']:g}°", 'ok' if bank <= self.G['td_bank'] else 'abw')

    def e14(self):
        A, n = self.A, 14
        if A.td_i is None:
            return self.nm(n, 'vs', 'Sinkrate und g beim Aufsetzen', 'kein Aufsetzen aufgezeichnet')
        f = A.idx(A.t_td - 2.0, A.t_td - 1e-6)
        if f:
            vs = min(A.VS[f[0]:f[1]])
            self.zeile(n, 'vs', 'Sinkrate in den letzten 2 s vor dem Aufsetzen', vs, 'ft/min', f"≥ −{self.G['td_vs']:g} ft/min (harte Grenze)", 'ok' if vs >= -self.G['td_vs'] else 'abw')
        else:
            self.nm(n, 'vs', 'Sinkrate in den letzten 2 s vor dem Aufsetzen', 'zu wenig Daten vor dem Aufsetzen')
        f = A.idx(A.t_td, A.t_td + 2.0)
        if f:
            g = max(A.G[f[0]:f[1]])
            self.zeile(n, 'g', 'Größte Vertikalbeschleunigung in den ersten 2 s nach dem Aufsetzen', g, 'g', f"≤ {self.G['td_g']:g} g (harte Grenze)", 'ok' if g <= self.G['td_g'] else 'abw')
        else:
            self.nm(n, 'g', 'Größte Vertikalbeschleunigung nach dem Aufsetzen', 'zu wenig Daten nach dem Aufsetzen')

    def e15(self):
        A, n, tw = self.A, 15, self.tw
        if A.td_i is None:
            return self.nm(n, 'nick', 'Nicklage und IAS beim Aufsetzen', 'kein Aufsetzen aufgezeichnet')
        i = max(A.td_i - 1, 0)          # letzter Luftframe vor dem Bodenkontakt
        nick = A.NICK[i]
        lo, hi = self.G['td_nick_min'], self.G['td_nick_max']
        self.zeile(n, 'nick', 'Nicklage Nase hoch beim Aufsetzen', nick, '°', f'+{lo:g}° … +{hi:g}° (kein Heckaufsetzer)', 'ok' if lo <= nick <= hi else 'abw')
        ias = A.IAS[i]
        v_fin = tw['final'] or A.v_final
        if v_fin:
            self.zeile(n, 'ias_soll', 'IAS beim Aufsetzen gegenüber der Soll-IAS im Endanflug', ias, 'kt', f'≤ {v_fin:g} kt', 'ok' if ias <= v_fin else 'abw')
        else:
            self.nm(n, 'ias_soll', 'IAS beim Aufsetzen gegenüber der Soll-IAS im Endanflug', 'Soll-IAS unbekannt')
        if tw['vs1'] > 0:
            f = A.idx(A.ts.get('P3') if A.ts.get('P3') is not None else A.T[0], A.t_td)
            mn = min(A.IAS[f[0]:f[1]]) if f else ias
            self.zeile(n, 'ias_vs1', 'IAS-Minimum ab P3 bis Aufsetzen', mn, 'kt', f"≥ VS1 {tw['vs1']:g} kt", 'ok' if mn >= tw['vs1'] else 'abw')
        else:
            self.nm(n, 'ias_vs1', 'IAS-Minimum ab P3 gegenüber VS1', 'VS1 des Typs unbekannt')

    def e16(self):
        A, n = self.A, 16
        if A.td_i is None:
            return self.nm(n, 'prellen', 'Kein Prellen', 'kein Aufsetzen aufgezeichnet')
        ende = A.stop_i if A.stop_i is not None else len(A.s) - 1
        hoehe = [A.AGL[i] - A.agl_boden for i in range(A.td_i + 1, ende + 1) if A.s[i]['onGround'] == 0]
        mx = max(hoehe, default=0.0)
        self.zeile(n, 'prellen', 'Größte Höhe über Grund nach dem Erstkontakt', max(mx, 0.0), 'ft', '≤ 3 ft (harte Grenze)', 'ok' if mx <= 3.0 else 'abw',
                   f'{len(hoehe)} Zeilen in der Luft' if hoehe else '')

    def e17(self):
        A, n, tw = self.A, 17, self.tw
        if A.td_i is None:
            return self.nm(n, 'ausrollen', 'Ausrollen', 'kein Aufsetzen aufgezeichnet')
        ende = A.t_stop if A.t_stop is not None else A.T[-1]
        f = A.idx(A.t_td, ende)
        if f and A.plan is not None:
            self.genauigkeit(n, 'quer', 'Querablage im Ausrollen (Maximum)', A.T, f, A.Q, self.G['rollen_quer'], 'm')
            self.genauigkeit(n, 'kurs', 'Kursabweichung zur Bahn im Ausrollen (Maximum)', A.T, f, A.KURS_ABW, self.G['rollen_kurs'], '°')
            ausser = [i for i in range(f[0], f[1]) if abs(A.Q[i]) > A.bahn.breite / 2 or not 0 <= A.S[i] <= A.bahn.laenge]
            self.zeile(n, 'bahn', 'Bahn nicht verlassen (Zeilen außerhalb der Bahn)', float(len(ausser)), '', f'0 (halbe Breite {A.bahn.breite / 2:g} m, harte Grenze)', 'ok' if not ausser else 'abw')
        elif A.plan is None:
            self.ohne_plan(n, 'quer', 'Querablage und Kurs im Ausrollen')
        brems = next((r for r in A.s[A.td_i:] if min(r['brkL'], r['brkR']) >= 0.5), None)
        if brems is None:
            self.zeile(n, 'bremse', 'Radbremsen nach dem Aufsetzen', 'keine Bremswirkung ≥ 50 % aufgezeichnet', '', f"≤ {self.G['bremse_s']:g} s", 'abw')
        else:
            dt = brems['t'] - A.t_td
            self.zeile(n, 'bremse', 'Radbremsen ≥ 50 % nach dem Aufsetzen', dt, 's', f"≤ {self.G['bremse_s']:g} s", 'ok' if dt <= self.G['bremse_s'] else 'abw')
        if tw['speedbrake']:
            sp = next((r for r in A.s[A.td_i:] if r.get('spoilers', 0.0) >= self.G['spoiler_anteil']), None)
            dt = None if sp is None else sp['t'] - A.t_td
            self.zeile(n, 'spoiler', f"Spoiler ≥ {100 * self.G['spoiler_anteil']:g} % nach dem Aufsetzen", 'nie' if dt is None else dt, 's' if dt is not None else '',
                       f"≤ {self.G['spoiler_s']:g} s", 'ok' if dt is not None and dt <= self.G['spoiler_s'] else 'abw')
        else:
            self.zeile(n, 'spoiler', 'Spoiler: Typ ohne Bremsklappen (hasSpeedbrake = false), nicht bewertet', '–')
        if f:
            nick = glatt(A.T[f[0]:f[1]], A.NICK[f[0]:f[1]], 0.5)
            w = richtungswechsel(nick, 1.0)
            self.zeile(n, 'nick', 'Nickwinkel im Ausrollen: Richtungswechsel über 1°', float(w), '', '≤ 1 (gedämpft)', 'ok' if w <= 1 else 'abw')

    def e18(self):
        A, n = self.A, 18
        if A.plan is None or A.td_i is None:
            return self.nm(n, 'stillstand', 'Stillstand', 'Bahnplan fehlt oder kein Aufsetzen aufgezeichnet')
        if A.stop_i is None:
            return self.zeile(n, 'stillstand', 'Stillstand (GS unter 2 kt) innerhalb der Aufzeichnung', 'nicht erreicht', '', 'ja', 'abw')
        s_stop = A.S[A.stop_i]
        L = A.bahn.laenge
        grenze = self.G['stillstand_anteil'] * L
        self.zeile(n, 'stillstand', 'Stillstand hinter P4', s_stop, 'm', f'≤ {grenze:.0f} m ({100 * self.G["stillstand_anteil"]:g} % der Bahnlänge {L:.0f} m), vor P5',
                   'ok' if 0 <= s_stop <= grenze else 'abw', f'{100 * s_stop / L:.1f} % der Bahnlänge')
        quer = abs(A.Q[A.stop_i])
        self.zeile(n, 'in_bahn', 'Stillstand innerhalb der Bahn (Querablage)', quer, 'm', f'≤ {A.bahn.breite / 2:g} m', 'ok' if quer <= A.bahn.breite / 2 else 'abw')

    def e19(self):
        A, n = self.A, 19
        lichter = A.plan['lichter'] if A.plan else []
        if not lichter:
            return self.nm(n, 'lichter', 'Lichter', 'keine [Lichter]-Zeilen im app-debug.log')
        start = lichter[0][1]
        aus = [k for k, v in start.items() if not v]
        self.zeile(n, 'start', 'Lichter zu Beginn der Auto-Landung (Position, Beacon, Strobe, Landelicht, Instrumente)', 'alle an' if not aus else 'aus: ' + ', '.join(aus), '',
                   'alle an', 'ok' if not aus else 'abw')
        ref = A.plan.get('t_aufsetzen') or A.plan.get('t_ende')
        nach = [z for z in lichter if ref is None or z[0] >= ref - datetime.timedelta(seconds=2)]
        if not nach:
            return self.nm(n, 'ende', 'Landelicht und Strobe nach der Landung', 'keine [Lichter]-Zeile nach dem Aufsetzen im app-debug.log')
        ende = nach[-1][1]
        an = [k for k in ('Landelicht', 'Strobe') if ende[k]]
        self.zeile(n, 'ende', 'Landelicht und Strobe nach der Landung', 'beide aus' if not an else 'noch an: ' + ', '.join(an), '', 'beide aus', 'ok' if not an else 'abw')

    def alle(self):
        for n in sorted(self.TITEL):
            getattr(self, f'e{n}')()
        self.abschluss('Landung')


def landung_info(b, name, A, ph):
    """Weitere Messwerte (nur Information, ohne Bewertung): Aufsetzen, Ausrollen, Klappenverlauf."""
    s = A.s
    for g in (1000, 500, 200, 100, 50, 20):
        r = next((x for x in s if x['onGround'] == 0 and x['agl'] <= g and x['vs'] < 0 and x['t'] > ph['t0'] + 30), None)
        if r:
            b.add(name, f'agl{g}_ias', f'IAS bei {g} ft AGL', r['ias'], 'kt')
            b.add(name, f'agl{g}_vs', f'VS bei {g} ft AGL', r['vs'], 'ft/min')
            if g in (500, 200, 50):
                b.add(name, f'agl{g}_bank', f'Querneigung bei {g} ft AGL', abs(r['bank']), '°')
    b.add(name, 'aufgesetzt', 'Aufgesetzt', 1 if A.td_i is not None else 0, '', 'ja', A.td_i is not None)
    if A.td_i is not None:
        td, last = s[A.td_i], s[max(A.td_i - 1, 0)]
        if A.bahn:
            b.add(name, 'aufsetzen_p4_m', 'Aufsetzposition relativ zu P4 (vorwärts positiv)', A.S[A.td_i], 'm')
            b.add(name, 'aufsetzen_quer_m', 'Seitliche Abweichung beim Aufsetzen', abs(A.Q[A.td_i]), 'm')
        b.add(name, 'aufsetzen_t', 'Aufsetzzeit nach Start der Phase', td['t'] - ph['t0'], 's')
        b.add(name, 'aufsetzen_ias', 'IAS beim Aufsetzen (letzter Luftframe)', last['ias'], 'kt')
        b.add(name, 'aufsetzen_gs', 'GS beim Aufsetzen', td['gs'], 'kt')
        b.add(name, 'aufsetzen_vs', 'Sinkrate beim Aufsetzen (letzter Luftframe)', last['vs'], 'ft/min')
        b.add(name, 'aufsetzen_pitch', 'Nicklage Nase hoch beim Aufsetzen (letzter Luftframe)', -last['pitch'], '°')
        b.add(name, 'aufsetzen_bank', 'Querneigung beim Aufsetzen (letzter Luftframe)', abs(last['bank']), '°')
        b.add(name, 'aufsetzen_g', 'Max. G in den ersten 2 s nach dem Aufsetzen', max(A.G[i] for i in range(A.td_i, A.i_bei(A.t_td + 2.0) + 1)), 'g')
        b.add(name, 'aufsetzen_pos_agl_flaps', 'Klappenstufe beim Aufsetzen', td['flaps'], '')
        for key, label in (('gearCenter', 'Bugfahrwerk'), ('gearLeft', 'Hauptfahrwerk links'), ('gearRight', 'Hauptfahrwerk rechts'), ('spoilers', 'Bremsklappen')):
            if key in td:
                b.add(name, f'aufsetzen_{key}', f'{label} beim Aufsetzen', td[key] * 100, '%')
        nach = s[A.td_i:]
        if A.stop_i is not None:
            b.add(name, 'ausrollen_t', 'Ausrollzeit', A.t_stop - A.t_td, 's')
            b.add(name, 'ausrollen_strecke', 'Ausrollstrecke', dist_m(td, s[A.stop_i]), 'm')
        b.add(name, 'brems_max', 'Max. Bremse (links)', max(r['brkL'] for r in nach), '%')
        b.add(name, 'rud_max', 'Max. Seitenruder (Betrag) im Ausrollen', max(abs(r['rud']) for r in nach), '%')
    kl = []
    letzte = None
    for r in s:
        if letzte is None or abs(r['flaps'] - letzte) > 0.5:
            kl.append(f"{r['t'] - ph['t0']:.0f}s:{r['flaps']:.0f}")
            letzte = r['flaps']
    b.add(name, 'klappen_verlauf', 'Klappenverlauf (Zeit seit Phasenstart : Stellung)', ' → '.join(kl))
    if A.hinweise:
        b.add(name, 'hinweise', 'Hinweise zur Auswertung', '; '.join(A.hinweise))


def landung_kennzahlen(b, name, rows, ph, plan, meta):
    """Teil E: Auto-Landung nach den Abnahmekriterien E1-E19 (Klein/Groß je Kriterium) plus Messwerte zur Information."""
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return
    titel = str(meta.get('flugzeug') or s[0].get('title') or '')
    tw = typ_landung(titel)
    gross = ist_gross(titel, meta, ph, tw)
    G = landegrenzen(gross, tw)
    A = Anflug(s, plan, tw, gross)
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    b.add(name, 'klasse', 'Typklasse nach Testvorschrift (Grenzen Klein/Groß)', 'Groß' if gross else 'Klein')
    if not tw['bekannt']:
        b.add(name, 'typ', 'Flugzeugtyp nicht in aircraft-speeds.json', 'Standardwerte (VNO/VNE, Klappen, VS1 unbekannt)')
    if plan:
        b.add(name, 'bahn', 'Bahn laut Bahnplan', f"{plan.get('icao')} {plan.get('gewaehlt')}, Länge {plan.get('laenge')} m, Breite {plan.get('breite')} m, Kurs {plan.get('kurs')}°")
    LandeBewertung(b, name, A, G, ph, meta, tw).alle()
    landung_info(b, name, A, ph)


def durchstarten_kennzahlen(b, name, rows, ph, plan, meta):
    """Teil F: Durchstarten nach den Abnahmekriterien F1-F4 (Phasentyp 'durchstarten', Auslösung aus der Zeile "Durchstarten" im app-debug.log)."""
    s = seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return
    titel = str(meta.get('flugzeug') or s[0].get('title') or '')
    tw = typ_landung(titel)
    gross = ist_gross(titel, meta, ph, tw)
    idx = 1 if gross else 0
    G = {k: v[idx] for k, v in F_GRENZEN.items()}
    T = [r['t'] for r in s]
    K = Kriterien(b, name, 'F', {1: 'Auslösung vor dem Aufsetzen, danach kein Bodenkontakt', 2: 'Schub, Steigrate', 3: 'Kurs, IAS, Klappen/Fahrwerk',
                                 4: 'Zielhöhe, Überschwingen, Halten'})
    b.add(name, 'dauer', 'Dauer der Phase', ph['t1'] - ph['t0'], 's')
    b.add(name, 'klasse', 'Typklasse nach Testvorschrift (Grenzen Klein/Groß)', 'Groß' if gross else 'Klein')
    # Auslösung: erste Zeile "Durchstarten an P3/P4" (sonst erste Durchstart-Zeile) auf die Telemetriezeit abgebildet
    zeilen = (plan or {}).get('durchstarten') or []
    zeile = next((z for z in zeilen if re.match(r'Durchstarten an P[34]', z[1])), zeilen[0] if zeilen else None)
    t_ds = log_zu_t(s, zeile[0]) if zeile else None
    bahnhoehe = plan['punkte']['P5'][2] if plan else None
    kurs = plan.get('kurs') if plan else None
    if plan is None:
        K.nm(1, 'ausloesung', 'Durchstarten ausgelöst', 'Bahnplan (app-debug.log) fehlt')
    elif zeile is None:
        K.zeile(1, 'ausloesung', 'Durchstarten ausgelöst', 'nein (keine Zeile "Durchstarten" im app-debug.log)', '', 'vor dem Aufsetzen', 'abw')
    elif t_ds is None:
        K.nm(1, 'ausloesung', 'Durchstarten ausgelöst', 'Uhrzeit der Auslösung nicht auf die Telemetrie abbildbar (utcMs fehlt oder außerhalb des Laufs)')
    else:
        luft = False
        t_boden = None
        for r in s:
            luft = luft or (r['onGround'] == 0 and r['agl'] > 20)
            if luft and r['onGround'] == 1:
                t_boden = r['t']
                break
        K.zeile(1, 'ausloesung', f'Durchstarten ausgelöst bei t = {t_ds:.1f} s ({zeile[1][:60]})', 'vor dem Aufsetzen' if t_boden is None or t_ds < t_boden else 'nach dem Aufsetzen',
                '', 'vor dem Aufsetzen', 'ok' if t_boden is None or t_ds < t_boden else 'abw')
        nach = [r for r in s if r['t'] >= t_ds and r['onGround'] == 1]
        K.zeile(1, 'kein_boden', 'Bodenkontakt nach der Auslösung', float(len(nach)), 'Zeilen', '0', 'ok' if not nach else 'abw')
    vs1s = glatt(T, [r['vs'] for r in s], 1.0)
    ziel = bahnhoehe + G['ziel_ueber_bahn'] if bahnhoehe is not None else None
    t_ziel = None
    if t_ds is not None:
        if ziel is not None:
            t_ziel = next((r['t'] for r in s if r['t'] >= t_ds and r['alt'] >= ziel - G['halten']), None)
        ende = t_ziel if t_ziel is not None else T[-1]
        # F2: Schub und Steigrate
        thr = next((r['t'] - t_ds for r in s if r['t'] >= t_ds and r['thr'] >= tw['start_schub']), None)
        K.zeile(2, 'schub', f"Zeit bis Startleistung (Hebel ≥ {tw['start_schub']:g} %)", 'nie' if thr is None else thr, 's' if thr is not None else '', f"≤ {G['schub_s']:g} s",
                'ok' if thr is not None and thr <= G['schub_s'] else 'abw')
        i_pos = next((i for i, r in enumerate(s) if r['t'] >= t_ds and vs1s[i] > 0), None)
        dt = None if i_pos is None else T[i_pos] - t_ds
        K.zeile(2, 'steigen', 'Zeit bis positive Steigrate', 'nie' if dt is None else dt, 's' if dt is not None else '', f"≤ {G['steigen_s']:g} s",
                'ok' if dt is not None and dt <= G['steigen_s'] else 'abw')
        if i_pos is not None:
            f = [i for i in range(i_pos, len(s)) if T[i] <= ende]
            mn = min((vs1s[i] for i in f), default=0.0)
            K.zeile(2, 'nie_sinken', 'Kleinste Steigrate nach dem ersten Steigen bis zur Zielhöhe (1 s geglättet)', mn, 'ft/min', '≥ 0 ft/min', 'ok' if mn >= 0 else 'abw')
        # F3: Kurs, IAS, Klappen und Fahrwerk
        fi = [i for i in range(len(s)) if t_ds <= T[i] <= ende]
        if kurs is None or len(fi) < 3:
            K.nm(3, 'kurs', 'Kursabweichung zum Bahnkurs im Steigflug', 'Bahnkurs oder Steigflug nicht aufgezeichnet')
        else:
            abw = [angdiff(s[i]['hdgTrue'], kurs) for i in fi]
            K.genauigkeit(3, 'kurs', 'Kursabweichung zum Bahnkurs im Steigflug (Maximum)', [T[i] for i in fi], (0, len(fi)), abw, G['kurs'], '°')
        if tw['vs1'] > 0 and fi:
            mn = min(s[i]['ias'] for i in fi)
            K.zeile(3, 'ias_min', 'IAS-Minimum im Steigflug', mn, 'kt', f"≥ {1.2 * tw['vs1']:.1f} kt (1,2 × VS1)", 'ok' if mn >= 1.2 * tw['vs1'] else 'abw')
        else:
            K.nm(3, 'ias_min', 'IAS-Minimum im Steigflug gegenüber 1,2 × VS1', 'VS1 des Typs unbekannt')
        if fi and tw['bekannt']:
            zu_schnell = [i for i in fi if tw['flap1'] > 0 and s[i]['flaps'] > 0 and s[i]['ias'] > flaps_grenze(tw, int(s[i]['flaps'])) + 0.5]
            K.zeile(3, 'flaps', 'Zeilen mit IAS über der Klappengrenze (VFE)', float(len(zu_schnell)), '', '0', 'ok' if not zu_schnell else 'abw')
            if s[0].get('gearCenter') is not None and (tw['gear_ein'] > 0 or tw['gear_aus'] > 0):
                lim = max(tw['gear_ein'], tw['gear_aus'])
                zu_schnell = [i for i in fi if 0.02 < max(s[i]['gearCenter'], s[i]['gearLeft'], s[i]['gearRight']) < 0.98 and s[i]['ias'] > lim + 0.5]
                K.zeile(3, 'fahrwerk', 'Zeilen mit IAS über der Fahrwerksgrenze (VLO) bei bewegtem Fahrwerk', float(len(zu_schnell)), '', '0', 'ok' if not zu_schnell else 'abw')
        else:
            K.nm(3, 'flaps', 'Klappen/Fahrwerk innerhalb VFE/VLO', 'Typ nicht in aircraft-speeds.json')
        # F4: Zielhöhe, Überschwingen, Halten
        if ziel is None:
            K.nm(4, 'ziel', 'Zielhöhe über Bahn', 'Bahnhöhe (Planpunkt P5) fehlt')
        else:
            K.zeile(4, 'ziel', f'Zielhöhe {ziel:.0f} ft MSL ({G["ziel_ueber_bahn"]:g} ft über Bahn) erreicht (±{G["halten"]:g} ft)', 'nie' if t_ziel is None else t_ziel - t_ds,
                    's' if t_ziel is not None else '', 'erreicht', 'ok' if t_ziel is not None else 'abw')
            if t_ziel is not None:
                ue = max(r['alt'] for r in s if r['t'] >= t_ziel) - ziel
                K.zeile(4, 'ueberschwingen', 'Überschwingen über der Zielhöhe', max(0.0, ue), 'ft', f"≤ {G['ueberschwingen']:g} ft", 'ok' if ue <= G['ueberschwingen'] else 'abw')
                halte = [r for r in s if r['t'] >= max(t_ziel, ph['t1'] - ph.get('halte_s', 30))]
                if len(halte) >= 3:
                    ha = max(abs(r['alt'] - ziel) for r in halte)
                    K.zeile(4, 'halten', f"Höhe im Halten (letzte {ph.get('halte_s', 30):g} s) gegenüber der Zielhöhe, größte Abweichung", ha, 'ft', f"≤ {G['halten']:g} ft",
                            'ok' if ha <= G['halten'] else 'abw')
    else:
        for n, schl, text in ((2, 'schub', 'Schub und Steigrate'), (3, 'kurs', 'Kurs, IAS, Klappen/Fahrwerk'), (4, 'ziel', 'Zielhöhe')):
            K.nm(n, schl, text, 'Auslösezeit unbekannt')
    K.abschluss('Durchstarten')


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
    # Die Sammelzeilen je Kriterium (E<N>/F<N> gesamt) zählen nicht doppelt; das Gesamturteil des Teils (e_gesamt/f_gesamt) zählt.
    gezaehlt = [z for z in b.zeilen if not re.fullmatch(r'[ef]\d+_gesamt', z[6])]
    abw = [z for z in gezaehlt if z[5].startswith('ABWEICHUNG')]
    ok = [z for z in gezaehlt if z[5].startswith('OK')]
    nicht_messbar = [z for z in gezaehlt if z[5] == 'NICHT MESSBAR']
    L.append(f'## Gesamtergebnis: {len(ok)} Richtwerte erfüllt, {len(abw)} Abweichungen' +
             (f', {len(nicht_messbar)} nicht messbar' if nicht_messbar else ''))
    L.append('')
    for z in abw:
        L.append(f'- **{z[0]}**: {z[1]} = {z[2]} {z[3]} (Richtwert {z[4]})')
    for z in nicht_messbar:
        L.append(f'- **{z[0]}**: {z[1]}: {z[2]}')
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
    elif nicht_messbar:
        L.append('**Keine Abweichung, aber nicht alles messbar** (siehe oben): Abnahme erst nach vollständiger Messung.')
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
                landung_kennzahlen(b, anzeigename(ph), rows, ph, lade_landeplan(ordner), meta)
            elif ph['typ'] == 'durchstarten':
                durchstarten_kennzahlen(b, anzeigename(ph), rows, ph, lade_landeplan(ordner), meta)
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
