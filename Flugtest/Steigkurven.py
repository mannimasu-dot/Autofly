#!/usr/bin/env python3
"""Auto-Start: Kennzahlen und Steigkurven aus den Protokollen (Phase "Start bis ... ft").

Nimmt je Flugzeugtyp den neuesten Lauf in Protokoll\\ mit einer Startphase, berechnet Kennzahlen
(Startlauf, Abheben, Steigflug) und schreibt zwei Diagramme nach doc\\:
  Autostart_Startlauf.svg   IAS und Schubhebel ueber der Zeit seit Beginn des Startlaufs
  Autostart_Steigkurven.svg Hoehe ueber Grund, Steigrate, IAS und Nicklage ueber der Zeit seit dem Abheben
Die Kennzahlen erscheinen als Markdown-Tabelle auf der Standardausgabe.

Aufruf:  python Flugtest\\Steigkurven.py
"""
import csv
import math
import sys
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
PROTOKOLL = REPO / 'Protokoll'
DOC = REPO / 'doc'
KNOTEN_IN_MS = 0.514444

# Titelteil -> Anzeigename (Reihenfolge = Reihenfolge in Tabelle und Legende).
NAMEN = [
    ('C172', 'Cessna 172'), ('Cessna C152', 'Cessna 152'), ('Vision Jet', 'Vision Jet'),
    ('Longitude', 'Citation Longitude'), ('A320neo', 'A320neo'), ('ATR 42', 'ATR 42-600'),
    ('ATR 72', 'ATR 72-600'), ('L-39', 'L-39 Albatros'), ('Optica', 'Optica'),
    ('Ae45', 'Aero Ae45'), ('Ae145', 'Aero Ae145'), ('AT802', 'AT802'),
]
FARBEN = ['#1f77b4', '#ff7f0e', '#2ca02c', '#d62728', '#9467bd', '#8c564b',
          '#e377c2', '#7f7f7f', '#bcbd22', '#17becf', '#393b79', '#843c39']


def zahl(text):
    try:
        return float(text)
    except (TypeError, ValueError):
        return math.nan


def lies_start(ordner):
    """Liest die Startphase eines Laufs: Liste von Zeilen (dict) und die Zielhoehe aus dem Dateinamen."""
    for datei in sorted((ordner / 'phasen').glob('01_Start*.csv')):
        with open(datei, encoding='utf-8', newline='') as f:
            zeilen = list(csv.DictReader(f))
        if not zeilen:
            continue
        ziel = None
        for teil in datei.stem.split('_'):
            if teil.isdigit():
                ziel = int(teil)
        return zeilen, ziel
    return None, None


def analysiere(zeilen, ziel_ft):
    def spalte(name, faktor=1.0):
        return [zahl(z.get(name)) * faktor for z in zeilen]

    t = spalte('t')
    agl = spalte('agl')
    alt = spalte('alt')
    ias = spalte('ias')
    gs = spalte('gs')
    vs = spalte('vs')
    nase = spalte('pitch', -1.0)  # CSV: Nase hoch = negativ
    boden = spalte('onGround')
    hebel = spalte('thr')
    klappen = spalte('flaps')
    # Aeltere Protokolle haben keine Fahrwerksspalte: dann bleibt die Fahrwerkszeit leer.
    fahrwerk = spalte('gearCenter')
    kurs = spalte('hdgTrue')
    n = len(t)

    # Beginn des Startlaufs: erste IAS >= 5 kt. Abheben: erster Zeitpunkt, ab dem 1 s lang durchgehend onGround = 0 gilt.
    i_lauf = next((i for i in range(n) if ias[i] >= 5), None)
    i_ab = None
    if i_lauf is not None:
        for i in range(i_lauf, n):
            if boden[i] == 0 and all(boden[j] == 0 for j in range(i, n) if t[j] <= t[i] + 1.0):
                i_ab = i
                break
    if i_lauf is None or i_ab is None:
        return None
    ruhe = sorted(agl[:max(1, i_lauf)])
    agl_boden = ruhe[len(ruhe) // 2]
    hoehe = [a - agl_boden for a in agl]

    def zeit_bei(grenze, ab=i_ab):
        return next((i for i in range(ab, n) if hoehe[i] >= grenze), None)

    strecke = 0.0
    for i in range(i_lauf + 1, i_ab + 1):
        strecke += gs[i] * KNOTEN_IN_MS * (t[i] - t[i - 1])

    k = {'t': t, 'hoehe': hoehe, 'alt': alt, 'ias': ias, 'vs': vs, 'nase': nase, 'hebel': hebel,
         'kurs': kurs, 'fahrwerk_roh': fahrwerk, 'i_lauf': i_lauf, 'i_ab': i_ab, 'ziel': ziel_ft}
    k['lauf_s'] = t[i_ab] - t[i_lauf]
    k['lauf_m'] = strecke
    k['ias_ab'] = ias[i_ab]
    k['hebel_ab'] = hebel[i_ab]
    for grenze in (200, 500, 1000):
        i = zeit_bei(grenze)
        k[f't{grenze}'] = t[i] - t[i_ab] if i is not None else None
        k[f'ias{grenze}'] = ias[i] if i is not None else None
    i200, i1000 = zeit_bei(200), zeit_bei(1000)
    if i200 is not None and i1000 is not None and t[i1000] > t[i200]:
        k['vs_mittel'] = (hoehe[i1000] - hoehe[i200]) / (t[i1000] - t[i200]) * 60.0
    else:
        k['vs_mittel'] = None
    fenster = [i for i in range(i_ab, n) if t[i] <= t[i_ab] + 60]
    k['vs_max'] = max(vs[i] for i in fenster)
    k['nase_max'] = max(nase[i] for i in fenster)
    i_gear = next((i for i in range(i_ab, n) if fahrwerk[i] < 0.05), None)
    k['fahrwerk'] = (t[i_gear] - t[i_ab], hoehe[i_gear]) if i_gear is not None else None
    i_fl = next((i for i in range(i_ab, n) if klappen[i] == 0 and klappen[i_ab] > 0), None)
    k['klappen'] = (t[i_fl] - t[i_ab], hoehe[i_fl]) if i_fl is not None else None
    k['dauer'] = t[-1] - t[i_ab]
    if ziel_ft:
        i_z = next((i for i in range(i_ab, n) if alt[i] >= ziel_ft - 50), None)
        k['t_ziel'] = t[i_z] - t[i_ab] if i_z is not None else None
        k['ueberhoehe'] = max(alt[i_ab:]) - ziel_ft
    return k


def waehle_laeufe():
    """Je Flugzeugtyp den neuesten Lauf mit auswertbarer Startphase."""
    gefunden = {}
    for ordner in sorted(PROTOKOLL.iterdir()):
        if not ordner.is_dir():
            continue
        zeilen, ziel = lies_start(ordner)
        if not zeilen:
            continue
        titel = zeilen[0].get('title', '')
        for schluessel, name in NAMEN:
            if schluessel.lower() in titel.lower():
                k = analysiere(zeilen, ziel)
                if k is not None:
                    k['name'], k['lauf'] = name, ordner.name
                    gefunden[name] = k
                break
    return [gefunden[name] for _, name in NAMEN if name in gefunden]


def glatt(zeiten, werte, breite=1.0):
    """Gleitender Mittelwert ueber +-breite/2 Sekunden (zeitbasiert, unabhaengig von der Abtastrate)."""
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


def streuung(werte):
    mittel = sum(werte) / len(werte)
    return math.sqrt(sum((w - mittel) ** 2 for w in werte) / len(werte))


def glaette(k):
    """Masse fuer Schwankungen im Steigflug zwischen 200 und 1000 ft ueber Grund (Phase 2 des Sollablaufs)."""
    t, h, i0 = k['t'], k['hoehe'], k['i_ab']
    i200 = next((i for i in range(i0, len(t)) if h[i] >= 200), None)
    i1000 = next((i for i in range(i0, len(t)) if h[i] >= 1000), None)
    if i200 is None or i1000 is None or i1000 - i200 < 10:
        return None
    zeit = t[i200:i1000 + 1]
    hoehe = h[i200:i1000 + 1]
    # Ausgleichsgerade der Hoehe ueber der Zeit
    tm, hm = sum(zeit) / len(zeit), sum(hoehe) / len(hoehe)
    steigung = sum((a - tm) * (b - hm) for a, b in zip(zeit, hoehe)) / sum((a - tm) ** 2 for a in zeit)
    rest = [b - (hm + steigung * (a - tm)) for a, b in zip(zeit, hoehe)]
    vs = glatt(zeit, k['vs'][i200:i1000 + 1])
    nase = glatt(zeit, k['nase'][i200:i1000 + 1])
    ias = glatt(zeit, k['ias'][i200:i1000 + 1])
    hebel = k['hebel'][i200:i1000 + 1]
    kurs0 = k['kurs'][k['i_lauf']]
    abweichung = max(abs((kurs - kurs0 + 180) % 360 - 180) for kurs in k['kurs'][k['i_lauf']:i1000 + 1])
    g = {
        'dauer': zeit[-1] - zeit[0],
        'gerade_max': max(abs(r) for r in rest),
        'gerade_rms': math.sqrt(sum(r * r for r in rest) / len(rest)),
        'vs_mittel': sum(vs) / len(vs), 'vs_streu': streuung(vs), 'vs_pp': max(vs) - min(vs),
        'nase_streu': streuung(nase), 'nase_pp': max(nase) - min(nase),
        'ias_pp': max(ias) - min(ias), 'ias_beschl': (ias[-1] - ias[0]) / (zeit[-1] - zeit[0]),
        'kurs_max': abweichung, 'hebel_pp': max(hebel) - min(hebel),
    }
    # Positive Steigrate: erster Zeitpunkt nach dem Abheben, ab dem 1 s lang VS > 0 gilt.
    pos = next((i for i in range(i0, len(t)) if k['vs'][i] > 0 and
                all(k['vs'][j] > 0 for j in range(i, len(t)) if t[j] <= t[i] + 1.0)), None)
    g['t_pos'] = t[pos] - t[i0] if pos is not None else None
    fw = next((i for i in range(i0, len(t)) if k['fahrwerk_roh'][i] < 0.98), None)
    g['fahrwerk'] = (t[fw] - t[i0], h[fw]) if fw is not None else None
    return g


def tabelle_glaette(laeufe):
    print('| Flugzeug | Fenster [s] | max. Abweichung von der Geraden [ft] | Ø VS [ft/min] | VS Streuung [ft/min] | VS Spitze-Spitze [ft/min] | '
          'Nick Streuung [Grad] | Nick Spitze-Spitze [Grad] | IAS Spitze-Spitze [kt] | Kurs max. [Grad] | Schubhebel Spitze-Spitze [%] |')
    print('| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |')
    for k in laeufe:
        g = glaette(k)
        if g is None:
            print(f"| {k['name']} | - | - | - | - | - | - | - | - | - | - |")
            continue
        print(f"| {k['name']} | {f(g['dauer'])} | {f(g['gerade_max'])} | {f(g['vs_mittel'])} | {f(g['vs_streu'])} | {f(g['vs_pp'])} | "
              f"{f(g['nase_streu'], 1)} | {f(g['nase_pp'], 1)} | {f(g['ias_pp'])} | {f(g['kurs_max'], 1)} | {f(g['hebel_pp'])} |")
    print()
    print('| Flugzeug | positive Steigrate nach [s] | Fahrwerk beginnt einzufahren (nach s / bei ft AGL) |')
    print('| --- | ---: | --- |')
    for k in laeufe:
        g = glaette(k)
        if g is None:
            continue
        fw = f"{f(g['fahrwerk'][0], 1)} s / {f(g['fahrwerk'][1])} ft" if g['fahrwerk'] else '-'
        print(f"| {k['name']} | {f(g['t_pos'], 1)} | {fw} |")


# ----------------------------------------------------------------------------- SVG

def schritt(spanne, anzahl=5):
    roh = spanne / anzahl
    mag = 10 ** math.floor(math.log10(roh))
    for m in (1, 2, 2.5, 5, 10):
        if roh <= m * mag:
            return m * mag
    return 10 * mag


def esc(text):
    return text.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')


class Feld:
    def __init__(self, ausgabe, x, y, b, h, xmin, xmax, ymin, ymax, titel, ylabel, xlabel):
        self.o, self.x, self.y, self.b, self.h = ausgabe, x, y, b, h
        self.xmin, self.xmax, self.ymin, self.ymax = xmin, xmax, ymin, ymax
        o = ausgabe
        o.append(f'<text x="{x}" y="{y - 10}" font-size="14" font-weight="bold">{esc(titel)}</text>')
        o.append(f'<rect x="{x}" y="{y}" width="{b}" height="{h}" fill="white" stroke="#888"/>')
        sx_ = schritt(xmax - xmin, 8)
        v = math.ceil(xmin / sx_) * sx_
        while v <= xmax + 1e-9:
            px = self.sx(v)
            o.append(f'<line x1="{px:.1f}" y1="{y}" x2="{px:.1f}" y2="{y + h}" stroke="#e4e4e4"/>')
            o.append(f'<text x="{px:.1f}" y="{y + h + 14}" font-size="11" text-anchor="middle" fill="#444">{v:g}</text>')
            v += sx_
        sy_ = schritt(ymax - ymin, 5)
        v = math.ceil(ymin / sy_) * sy_
        while v <= ymax + 1e-9:
            py = self.sy(v)
            o.append(f'<line x1="{x}" y1="{py:.1f}" x2="{x + b}" y2="{py:.1f}" stroke="#e4e4e4"/>')
            o.append(f'<text x="{x - 6}" y="{py + 4:.1f}" font-size="11" text-anchor="end" fill="#444">{v:g}</text>')
            v += sy_
        o.append(f'<text x="{x + b / 2}" y="{y + h + 30}" font-size="11" text-anchor="middle" fill="#444">{esc(xlabel)}</text>')
        o.append(f'<text transform="rotate(-90 {x - 42} {y + h / 2})" x="{x - 42}" y="{y + h / 2}" font-size="11" '
                 f'text-anchor="middle" fill="#444">{esc(ylabel)}</text>')

    def sx(self, v):
        return self.x + (v - self.xmin) / (self.xmax - self.xmin) * self.b

    def sy(self, v):
        return self.y + self.h - (v - self.ymin) / (self.ymax - self.ymin) * self.h

    def linie(self, punkte, farbe, breite=1.6, dash=None):
        pts = []
        for px, py in punkte:
            if math.isnan(px) or math.isnan(py):
                continue
            py = min(max(py, self.ymin), self.ymax)
            pts.append(f'{self.sx(px):.1f},{self.sy(py):.1f}')
        if len(pts) > 1:
            extra = f' stroke-dasharray="{dash}"' if dash else ''
            self.o.append(f'<polyline points="{" ".join(pts)}" fill="none" stroke="{farbe}" '
                          f'stroke-width="{breite}"{extra}/>')

    def waagerecht(self, wert, text, links=False):
        py = self.sy(wert)
        self.o.append(f'<line x1="{self.x}" y1="{py:.1f}" x2="{self.x + self.b}" y2="{py:.1f}" stroke="#999" '
                      f'stroke-dasharray="3 3"/>')
        ankerx, anker = (self.x + 4, 'start') if links else (self.x + self.b - 4, 'end')
        self.o.append(f'<text x="{ankerx}" y="{py - 3:.1f}" font-size="10" text-anchor="{anker}" fill="#777">{esc(text)}</text>')

    def senkrecht(self, wert, text):
        px = self.sx(wert)
        self.o.append(f'<line x1="{px:.1f}" y1="{self.y}" x2="{px:.1f}" y2="{self.y + self.h}" stroke="#999" '
                      f'stroke-dasharray="3 3"/>')
        self.o.append(f'<text x="{px + 4:.1f}" y="{self.y + 12}" font-size="10" fill="#777">{esc(text)}</text>')


def reihe(k, x, y, bis, schrittweite=0.5):
    """Punkte (Zeit seit Bezug, Wert) mit hoechstens einem Punkt je schrittweite Sekunden.

    bis='lauf': Bezug ist der Beginn des Startlaufs; bis='ab': Bezug ist das Abheben (ab 10 s davor)."""
    t = k['t']
    bezug = t[k['i_lauf']] if bis == 'lauf' else t[k['i_ab']]
    start = t[k['i_lauf']] if bis == 'lauf' else bezug - 10.0
    out, letzte = [], -1e9
    for i in range(len(t)):
        if t[i] < start:
            continue
        if t[i] - letzte >= schrittweite:
            out.append((t[i] - bezug, y[i]))
            letzte = t[i]
    return out


def kopf(breite, hoehe):
    return [f'<?xml version="1.0" encoding="UTF-8"?>',
            f'<svg xmlns="http://www.w3.org/2000/svg" width="{breite}" height="{hoehe}" viewBox="0 0 {breite} {hoehe}" '
            f'font-family="Segoe UI, Arial, sans-serif">',
            f'<rect width="{breite}" height="{hoehe}" fill="#fafafa"/>']


def legende(o, laeufe, x, y):
    for n, k in enumerate(laeufe):
        o.append(f'<line x1="{x}" y1="{y + n * 20}" x2="{x + 24}" y2="{y + n * 20}" stroke="{FARBEN[n]}" stroke-width="3"/>')
        o.append(f'<text x="{x + 30}" y="{y + n * 20 + 4}" font-size="12">{esc(k["name"])}</text>')


def diagramm_startlauf(laeufe, pfad):
    b, h = 900, 760
    o = kopf(b, h)
    o.append('<text x="20" y="26" font-size="17" font-weight="bold">Auto-Start: Startlauf je Flugzeug</text>')
    xmax = min(90, max(k['lauf_s'] for k in laeufe) + 5)
    f1 = Feld(o, 80, 60, 640, 300, 0, xmax, 0, 180, 'Angezeigte Fluggeschwindigkeit (IAS)', 'IAS [kt]',
              'Zeit seit Beginn des Startlaufs (IAS >= 5 kt) [s]')
    f2 = Feld(o, 80, 430, 640, 300, 0, xmax, 0, 100, 'Schubhebel', 'Schubhebel [%]',
              'Zeit seit Beginn des Startlaufs (IAS >= 5 kt) [s]')
    for n, k in enumerate(laeufe):
        farbe = FARBEN[n]
        ende = k['lauf_s']
        t0 = k['t'][k['i_lauf']]
        for feld, werte in ((f1, k['ias']), (f2, k['hebel'])):
            punkte = [(p[0], p[1]) for p in reihe(k, None, werte, 'lauf') if p[0] <= ende + 3]
            feld.linie(punkte, farbe)
        f1.o.append(f'<circle cx="{f1.sx(ende):.1f}" cy="{f1.sy(min(k["ias_ab"], 180)):.1f}" r="4" fill="{farbe}"/>')
    f1.o.append('<text x="84" y="76" font-size="10" fill="#777">Punkt = Abheben</text>')
    legende(o, laeufe, 740, 80)
    o.append('</svg>')
    pfad.write_text('\n'.join(o), encoding='utf-8')


def diagramm_steigflug(laeufe, pfad):
    b, h = 900, 1120
    o = kopf(b, h)
    o.append('<text x="20" y="26" font-size="17" font-weight="bold">Auto-Start: Steigflug je Flugzeug (Zeit ab Abheben)</text>')
    xmax = min(300, max(k['dauer'] for k in laeufe))
    xmax = max(60, math.ceil(xmax / 20) * 20)
    felder = [
        ('Hoehe ueber Grund (Anzeige bis 3000 ft)', 'AGL [ft]', 0, 3000, 'hoehe'),
        ('Steigrate (Anzeige -500 bis 2500 ft/min)', 'VS [ft/min]', -500, 2500, 'vs'),
        ('Angezeigte Fluggeschwindigkeit (IAS)', 'IAS [kt]', 0, 260, 'ias'),
        ('Nicklage (Nase hoch positiv)', 'Nick [Grad]', -5, 20, 'nase'),
    ]
    panel = []
    for nr, (titel, achse, lo, hi, _) in enumerate(felder):
        panel.append(Feld(o, 80, 60 + nr * 262, 640, 215, -10, xmax, lo, hi, titel, achse, 'Zeit seit Abheben [s]'))
    panel[0].waagerecht(200, 'Uebergabe: AP/HDG/LVL, ALT 2000 ft (200 ft; A320neo 800 ft)')
    panel[0].waagerecht(300, 'Klappen einfahren (ab 300 ft)', links=True)
    for p in panel:
        p.senkrecht(0, 'Abheben')
    for n, k in enumerate(laeufe):
        for p, (_, _, _, _, schluessel) in zip(panel, felder):
            p.linie(reihe(k, None, k[schluessel], 'ab'), FARBEN[n])
    legende(o, laeufe, 740, 80)
    o.append('</svg>')
    pfad.write_text('\n'.join(o), encoding='utf-8')


def f(wert, stellen=0, leer='-'):
    if wert is None or (isinstance(wert, float) and math.isnan(wert)):
        return leer
    return f'{wert:.{stellen}f}'.replace('.', ',')


def tabellen(laeufe):
    print('| Flugzeug | Lauf | Startlauf [s] | Startlauf [m] | Abheben IAS [kt] | Schubhebel beim Abheben [%] |')
    print('| --- | --- | ---: | ---: | ---: | ---: |')
    for k in laeufe:
        print(f"| {k['name']} | `{k['lauf']}` | {f(k['lauf_s'])} | {f(k['lauf_m'])} | {f(k['ias_ab'])} | {f(k['hebel_ab'])} |")
    print()
    print('| Flugzeug | Ziel [ft] | t bis 200 ft [s] | t bis 500 ft [s] | t bis 1000 ft [s] | Ø VS 200-1000 ft [ft/min] | '
          'max. VS (60 s) [ft/min] | max. Nase hoch [Grad] | IAS bei 500 ft [kt] | IAS bei 1000 ft [kt] |')
    print('| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |')
    for k in laeufe:
        print(f"| {k['name']} | {k['ziel'] or '-'} | {f(k['t200'])} | {f(k['t500'])} | {f(k['t1000'])} | {f(k['vs_mittel'])} | "
              f"{f(k['vs_max'])} | {f(k['nase_max'], 1)} | {f(k['ias500'])} | {f(k['ias1000'])} |")
    print()
    print('| Flugzeug | Fahrwerk ein (Zeit / Höhe) | Klappen ein (Zeit / Höhe) | Zeit bis Ziel-50 ft [s] | Höchste Höhe über Ziel [ft] | Phasendauer ab Abheben [s] |')
    print('| --- | --- | --- | ---: | ---: | ---: |')
    for k in laeufe:
        gear = f"{f(k['fahrwerk'][0])} s / {f(k['fahrwerk'][1])} ft" if k['fahrwerk'] else '-'
        flap = f"{f(k['klappen'][0])} s / {f(k['klappen'][1])} ft" if k['klappen'] else '-'
        print(f"| {k['name']} | {gear} | {flap} | {f(k.get('t_ziel'))} | {f(k.get('ueberhoehe'))} | {f(k['dauer'])} |")


def main():
    laeufe = waehle_laeufe()
    if not laeufe:
        print('Keine Protokolle mit Startphase gefunden.', file=sys.stderr)
        return 1
    DOC.mkdir(exist_ok=True)
    diagramm_startlauf(laeufe, DOC / 'Autostart_Startlauf.svg')
    diagramm_steigflug(laeufe, DOC / 'Autostart_Steigkurven.svg')
    tabellen(laeufe)
    if '--glaette' in sys.argv:
        print()
        tabelle_glaette(laeufe)
    return 0


if __name__ == '__main__':
    sys.exit(main())
