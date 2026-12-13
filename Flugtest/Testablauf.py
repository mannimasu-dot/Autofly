"""Diagrammblatt je Test: SVG\\Testablauf_<Typ>_<Laufordner>.svg (Pflicht nach jedem Test, siehe Testvorschrift.md).

Aufruf: python Flugtest\\Testablauf.py <Protokollordner> [Ausgabeordner]   (Standard-Ausgabe: Ordner SVG im Projektverzeichnis)
Liest flugdaten.csv und phasen.json (schreibt nichts in vorhandene Protokolldateien) und stapelt je Teil des Tests
(A Autostart, B Autopilot-Manöver, C Wegpunktfolge, D Auto-Höhe, E Auto-Landung, F Durchstarten) Diagramme mit gemeinsamer Zeitachse, Sollwerten
und Prüfmaß-Grenzen. Teil E enthält zusätzlich Diagramme über dem Abstand zu P4 (Höhe mit Soll-Sinkkurve, Querablage, Höhenabweichung), sofern
im Laufordner ein app-debug.log mit dem Bahnplan liegt.
"""
import bisect
import datetime
import json
import math
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import Bericht  # noqa: E402

BREITE = 1100
LINKS = 78
RECHTS = 24
PANEL_H = 150
PANEL_ABSTAND = 34
KOPF = 70
FARBEN = {'blau': '#1f5fbf', 'rot': '#c62828', 'gruen': '#2e7d32', 'orange': '#ef6c00', 'grau': '#777777',
          'lila': '#7b1fa2', 'schwarz': '#222222'}


def esc(text):
    return str(text).replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')


def typwerte(titel):
    """Autostart-Typwerte aus aircraft-speeds.json (Sollgeschwindigkeiten, Zielhöhe, Drehzahlgrenze) und Typname."""
    pfad = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'aircraft-speeds.json')
    try:
        with open(pfad, encoding='utf-8') as f:
            tabelle = json.load(f)['aircraftSpeeds']
    except (OSError, ValueError, KeyError):
        return None, {}
    for eintrag in tabelle:
        worte = [w for w in re.split(r'[^A-Za-z0-9]+', eintrag['column'].lower()) if w]
        if worte and all(w in titel.lower() for w in worte):
            return eintrag['column'], eintrag.get('autostart') or {}
    # Wie im Flugzeugprofil: Titel wie "C172SP" enthalten nur die Typnummer des Tabellennamens "Cessna 172S".
    for eintrag in tabelle:
        zahlworte = [w for w in re.split(r'[^A-Za-z0-9]+', eintrag['column'].lower()) if len(w) >= 3 and any(c.isdigit() for c in w)]
        if zahlworte and all(w in titel.lower() for w in zahlworte):
            return eintrag['column'], eintrag.get('autostart') or {}
    return None, {}


class Blatt:
    def __init__(self, kopf):
        self.kopf = kopf
        self.teile = []      # (Überschrift, [Panels])

    def teil(self, ueberschrift, panels):
        if panels:
            self.teile.append((ueberschrift, panels))

    def svg(self):
        gesamt = sum(getattr(p, 'hoehe', PANEL_H) + PANEL_ABSTAND for _, ps in self.teile for p in ps)
        hoehe = KOPF + gesamt + len(self.teile) * 40 + 30
        out = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{BREITE}" height="{hoehe}" viewBox="0 0 {BREITE} {hoehe}" '
               f'font-family="Segoe UI, Arial, sans-serif" font-size="12">',
               f'<rect width="{BREITE}" height="{hoehe}" fill="#ffffff"/>',
               f'<text x="{BREITE / 2}" y="30" text-anchor="middle" font-size="18" font-weight="bold">{esc(self.kopf)}</text>']
        y = KOPF
        for ueberschrift, panels in self.teile:
            out.append(f'<text x="{LINKS}" y="{y + 12}" font-size="15" font-weight="bold" fill="#0d47a1">{esc(ueberschrift)}</text>')
            y += 30
            for panel in panels:
                out.extend(panel.zeichne(y))
                y += getattr(panel, 'hoehe', PANEL_H) + PANEL_ABSTAND
            y += 10
        out.append('</svg>')
        return '\n'.join(out)


class Panel:
    def __init__(self, titel, einheit, t0, t1, serien, hlinien=(), schatten=(), marken=(), ylim=None, stufen=(), hoehe=PANEL_H, xtitel='Zeit (s)'):
        self.hoehe = hoehe
        self.xtitel = xtitel          # Beschriftung der waagerechten Achse
        self.titel, self.einheit, self.t0, self.t1 = titel, einheit, t0, t1
        self.serien = serien          # (Name, [(t, wert)], Farbe, gestrichelt)
        self.hlinien = hlinien        # (wert, Name, Farbe)
        self.schatten = schatten      # (t_von, t_bis, Name)
        self.marken = marken          # (t, Name)
        self.ylim = ylim
        self.stufen = stufen          # (Name, [(t, wert)], Farbe): Sollwert als Treppenlinie

    def zeichne(self, y0):
        PANEL_H = self.hoehe  # lokale Panelhöhe; überdeckt die Standardhöhe nur in dieser Methode
        werte = [v for _, pts, _, _ in self.serien for _, v in pts]
        werte += [w for w, _, _ in self.hlinien] + [v for _, pts, _ in self.stufen for _, v in pts]
        if self.ylim:
            lo, hi = self.ylim
        elif werte:
            lo, hi = min(werte), max(werte)
            rand = (hi - lo) * 0.08 or 1.0
            lo, hi = lo - rand, hi + rand
        else:
            lo, hi = 0.0, 1.0
        if hi - lo < 1e-9:
            hi = lo + 1.0
        breite = BREITE - LINKS - RECHTS
        dt = max(self.t1 - self.t0, 1e-6)

        def px(t):
            return LINKS + (t - self.t0) / dt * breite

        def py(v):
            return y0 + PANEL_H - (v - lo) / (hi - lo) * PANEL_H

        out = [f'<text x="{LINKS}" y="{y0 - 8}" font-weight="bold">{esc(self.titel)} ({esc(self.einheit)})</text>',
               f'<rect x="{LINKS}" y="{y0}" width="{breite}" height="{PANEL_H}" fill="none" stroke="#999"/>']
        for a, b, name in self.schatten:
            a, b = max(a, self.t0), min(b, self.t1)
            if b > a:
                out.append(f'<rect x="{px(a):.1f}" y="{y0}" width="{px(b) - px(a):.1f}" height="{PANEL_H}" fill="#fff3c4" opacity="0.7"/>')
                out.append(f'<text x="{px(a) + 3:.1f}" y="{y0 + 12}" fill="#8a6d00" font-size="10">{esc(name)}</text>')
        # Gitter und Achsenbeschriftung
        for i in range(5):
            v = lo + (hi - lo) * i / 4
            out.append(f'<line x1="{LINKS}" y1="{py(v):.1f}" x2="{LINKS + breite}" y2="{py(v):.1f}" stroke="#e3e3e3"/>')
            out.append(f'<text x="{LINKS - 5}" y="{py(v) + 4:.1f}" text-anchor="end" fill="#555">{v:.4g}</text>')
        schritt = nice_step(dt / 8)
        t = math.ceil(self.t0 / schritt) * schritt
        while t <= self.t1:
            out.append(f'<line x1="{px(t):.1f}" y1="{y0}" x2="{px(t):.1f}" y2="{y0 + PANEL_H}" stroke="#eeeeee"/>')
            if px(t) <= LINKS + breite - 60:   # rechts bleibt Platz für den Achsentitel
                out.append(f'<text x="{px(t):.1f}" y="{y0 + PANEL_H + 14}" text-anchor="middle" fill="#555">{t:.0f}</text>')
            t += schritt
        out.append(f'<text x="{LINKS + breite}" y="{y0 + PANEL_H + 14}" text-anchor="end" fill="#555" font-style="italic">{esc(self.xtitel)}</text>')
        for t, name in self.marken:
            if self.t0 <= t <= self.t1:
                out.append(f'<line x1="{px(t):.1f}" y1="{y0}" x2="{px(t):.1f}" y2="{y0 + PANEL_H}" stroke="#8e24aa" stroke-dasharray="4 3"/>')
                out.append(f'<text x="{px(t) + 3:.1f}" y="{y0 + PANEL_H - 4}" fill="#8e24aa" font-size="10">{esc(name)}</text>')
        for w, name, farbe in self.hlinien:
            out.append(f'<line x1="{LINKS}" y1="{py(w):.1f}" x2="{LINKS + breite}" y2="{py(w):.1f}" stroke="{FARBEN.get(farbe, farbe)}" stroke-dasharray="6 4"/>')
            out.append(f'<text x="{LINKS + breite - 3}" y="{py(w) - 3:.1f}" text-anchor="end" fill="{FARBEN.get(farbe, farbe)}" font-size="10">{esc(name)}</text>')
        for name, pts, farbe in self.stufen:
            if len(pts) >= 2:
                d = ''
                letzter = None
                for t, v in pts:
                    if letzter is not None:
                        d += f' L{px(t):.1f},{py(letzter):.1f}'
                    d += (' M' if letzter is None else ' L') + f'{px(t):.1f},{py(v):.1f}'
                    letzter = v
                out.append(f'<path d="{d.strip()}" fill="none" stroke="{FARBEN.get(farbe, farbe)}" stroke-width="1.5" stroke-dasharray="5 3"/>')
        legende_x = LINKS + 8
        for name, pts, farbe, gestrichelt in self.serien:
            pts = [(t, v) for t, v in pts if self.t0 <= t <= self.t1]
            if len(pts) > 1:
                pts = dünn(pts, 1400)
                d = 'M' + ' L'.join(f'{px(t):.1f},{py(v):.1f}' for t, v in pts)
                dash = ' stroke-dasharray="5 3"' if gestrichelt else ''
                out.append(f'<path d="{d}" fill="none" stroke="{FARBEN.get(farbe, farbe)}" stroke-width="1.4"{dash}/>')
            out.append(f'<text x="{legende_x}" y="{y0 + PANEL_H - 6}" fill="{FARBEN.get(farbe, farbe)}" font-size="11">{esc(name)}</text>')
            legende_x += 12 + 6.5 * len(name)
        return out


class PlanPanel:
    """Draufsicht in km (Nord oben, gleicher Maßstab): Sollroute, Wegpunkte und Flugspur."""

    def __init__(self, titel, spur, route, punkte, hoehe=470):
        self.titel, self.hoehe = titel, hoehe
        # Die Karte muss nicht nordgenau sein: Die Hauptachse der Route liegt waagerecht (Flugrichtung von links nach rechts).
        # Die Drehung steht im Titel (Kurs, der im Bild nach rechts zeigt) und als Nordpfeil.
        n = len(route)
        mx, my = sum(p[0] for p in route) / n, sum(p[1] for p in route) / n
        sxx = sum((p[0] - mx) ** 2 for p in route)
        syy = sum((p[1] - my) ** 2 for p in route)
        sxy = sum((p[0] - mx) * (p[1] - my) for p in route)
        theta = 0.5 * math.atan2(2 * sxy, sxx - syy)
        if (route[-1][0] - route[0][0]) * math.cos(theta) + (route[-1][1] - route[0][1]) * math.sin(theta) < 0:
            theta += math.pi
        c, s = math.cos(theta), math.sin(theta)

        def dreh(p):
            return (p[0] * c + p[1] * s, -p[0] * s + p[1] * c)

        self.spur = [dreh(p) for p in spur]
        self.route = [dreh(p) for p in route]
        self.punkte = [(*dreh(p[:2]), p[2], p[3]) for p in punkte]
        self.nord = (s, c)
        self.rechts_kurs = math.degrees(math.atan2(c, s)) % 360.0

    def zeichne(self, y0):
        breite = BREITE - LINKS - RECHTS
        alle = self.spur + self.route
        xmin, xmax = min(p[0] for p in alle) - 0.6, max(p[0] for p in alle) + 0.6
        ymin, ymax = min(p[1] for p in alle) - 0.6, max(p[1] for p in alle) + 0.6
        massstab = min(breite / (xmax - xmin), self.hoehe / (ymax - ymin))
        ox = LINKS + (breite - (xmax - xmin) * massstab) / 2
        oy = y0 + (self.hoehe - (ymax - ymin) * massstab) / 2

        def px(x):
            return ox + (x - xmin) * massstab

        def py(y):
            return oy + (ymax - y) * massstab

        out = [f'<text x="{LINKS}" y="{y0 - 8}" font-weight="bold">{esc(self.titel)} (km ab Start; Karte gedreht: rechts = Kurs {self.rechts_kurs:.0f}° wahr, siehe Nordpfeil)</text>',
               f'<rect x="{LINKS}" y="{y0}" width="{breite}" height="{self.hoehe}" fill="none" stroke="#999"/>']
        schritt = max(1.0, nice_step(max(xmax - xmin, ymax - ymin) / 8))
        x = math.ceil(xmin / schritt) * schritt
        while x <= xmax:
            out.append(f'<line x1="{px(x):.1f}" y1="{py(ymin):.1f}" x2="{px(x):.1f}" y2="{py(ymax):.1f}" stroke="#eeeeee"/>')
            out.append(f'<text x="{px(x):.1f}" y="{py(ymin) + 13:.1f}" text-anchor="middle" fill="#777">{x:.0f}</text>')
            x += schritt
        y = math.ceil(ymin / schritt) * schritt
        while y <= ymax:
            out.append(f'<line x1="{px(xmin):.1f}" y1="{py(y):.1f}" x2="{px(xmax):.1f}" y2="{py(y):.1f}" stroke="#eeeeee"/>')
            out.append(f'<text x="{px(xmin) - 5:.1f}" y="{py(y) + 4:.1f}" text-anchor="end" fill="#777">{y:.0f}</text>')
            y += schritt
        out.append('<polyline fill="none" stroke="#2e7d32" stroke-width="2" stroke-dasharray="8 5" points="' +
                   ' '.join(f'{px(a):.1f},{py(b):.1f}' for a, b in self.route) + '"/>')
        out.append('<polyline fill="none" stroke="#1f5fbf" stroke-width="2" points="' +
                   ' '.join(f'{px(a):.1f},{py(b):.1f}' for a, b in dünn(self.spur, 1500)) + '"/>')
        out.append(f'<circle cx="{px(self.spur[0][0]):.1f}" cy="{py(self.spur[0][1]):.1f}" r="5" fill="#1f5fbf"/>')
        out.append(f'<text x="{px(self.spur[0][0]) + 9:.1f}" y="{py(self.spur[0][1]) + 4:.1f}" fill="#1f5fbf">Start</text>')
        for a, b, name, text in self.punkte:
            out.append(f'<circle cx="{px(a):.1f}" cy="{py(b):.1f}" r="7" fill="#ffffff" stroke="#c62828" stroke-width="2.5"/>')
            out.append(f'<text x="{px(a) + 11:.1f}" y="{py(b) - 6:.1f}" font-weight="bold" fill="#c62828">{esc(name)}</text>')
            out.append(f'<text x="{px(a) + 11:.1f}" y="{py(b) + 9:.1f}" fill="#555" font-size="11">{esc(text)}</text>')
        out.append(f'<text x="{LINKS + 8}" y="{y0 + self.hoehe - 8}" fill="#2e7d32" font-size="11">- - Sollroute</text>')
        out.append(f'<text x="{LINKS + 96}" y="{y0 + self.hoehe - 8}" fill="#1f5fbf" font-size="11">— Flugspur</text>')
        cx, cy = LINKS + breite - 40, y0 + 42
        out.append(f'<line x1="{cx:.1f}" y1="{cy:.1f}" x2="{cx + 26 * self.nord[0]:.1f}" y2="{cy - 26 * self.nord[1]:.1f}" stroke="#333" stroke-width="2.5"/>')
        out.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="3" fill="#333"/>')
        out.append(f'<text x="{cx + 34 * self.nord[0]:.1f}" y="{cy - 34 * self.nord[1] + 4:.1f}" text-anchor="middle" font-weight="bold">N</text>')
        return out


def nice_step(roh):
    if roh <= 0:
        return 1.0
    p = 10 ** math.floor(math.log10(roh))
    for f in (1, 2, 5, 10):
        if roh <= f * p:
            return f * p
    return 10 * p


def dünn(pts, maximal):
    if len(pts) <= maximal:
        return pts
    schritt = len(pts) / maximal
    return [pts[int(i * schritt)] for i in range(maximal)]


def reihe(rows, schluessel, faktor=1.0, glaettung=0.0):
    zeiten = [r['t'] for r in rows]
    werte = [(r[schluessel] if not callable(schluessel) else schluessel(r)) * faktor for r in rows]
    if glaettung and zeiten:
        werte = Bericht.glatt(zeiten, werte, glaettung)
    return list(zip(zeiten, werte))


def fenster_zeiten(rows, agl_von, agl_bis):
    luft = [r for r in rows if r['onGround'] == 0 and agl_von <= r['agl'] <= agl_bis]
    return (luft[0]['t'], luft[-1]['t']) if luft else (None, None)


def teil_autostart(ph, rows, typ):
    s = Bericht.seg(rows, ph['t0'], ph['t1'])
    if not s:
        return []
    t0, t1 = s[0]['t'], s[-1]['t']
    fa, fb = fenster_zeiten(s, 200, 1000)
    schatten = [(fa, fb, 'Messfenster 200–1000 ft')] if fa else []
    abheb = next((r for r in s if r['onGround'] == 0 and r['ias'] > 40), None)
    rollstart = next((r for r in s if r['ias'] > 5), None)
    marken = [(abheb['t'], 'Abheben')] if abheb else []
    ziel = typ.get('targetAltitudeFeet') or ph.get('ziel_alt', 2000)
    p = []
    p.append(Panel('Höhe (Steigflug)', 'ft', t0, t1, [('Höhe MSL', reihe(s, 'alt'), 'blau', False), ('Höhe über Grund', reihe(s, 'agl'), 'grau', True)],
                   hlinien=[(ziel, f'Zielhöhe {ziel:g} ft', 'gruen')], schatten=schatten, marken=marken))
    mittel = None
    if fa:
        fen = [r['vs'] for r in s if r['onGround'] == 0 and 200 <= r['agl'] <= 1000]
        mittel = sum(fen) / len(fen) if fen else None
    p.append(Panel('Steigrate', 'ft/min', t0, t1, [('Steigrate (1 s geglättet)', reihe(s, 'vs', glaettung=1.0), 'orange', False)],
                   hlinien=[(mittel, f'Mittel im Fenster {mittel:.0f}', 'grau')] if mittel else [], schatten=schatten, marken=marken))
    h = []
    for key, name, farbe in (('v2Knots', 'V2', 'grau'), ('climbSpeedKnots', 'Ziel Phase 2', 'gruen'), ('accelerationSpeedKnots', 'Ziel Phase 3', 'lila')):
        if typ.get(key):
            h.append((typ[key], f'{name} {typ[key]:g} kt', farbe))
    p.append(Panel('Fluggeschwindigkeit', 'kt IAS', t0, t1, [('IAS', reihe(s, 'ias'), 'rot', False)], hlinien=h, schatten=schatten, marken=marken))
    p.append(Panel('Nicklage (Nase hoch positiv)', '°', t0, t1, [('Nicklage (1 s geglättet)', reihe(s, 'pitch', -1.0, 1.0), 'blau', False)],
                   schatten=schatten, marken=marken))
    if s[0].get('engType', 1) == 0:
        grenze = typ.get('maximumRpm')
        p.append(Panel('Triebwerksdrehzahl', 'U/min', t0, t1, [('Drehzahl', reihe(s, 'rpm'), 'gruen', False)],
                       hlinien=[(grenze, f'Grenze {grenze:g}', 'rot')] if grenze else [(2700, 'Redline 2700', 'rot')], schatten=schatten, marken=marken))
    p.append(Panel('Schubhebel', '%', t0, t1, [('Schub', reihe(s, 'thr'), 'gruen', False)], ylim=(0, 105), schatten=schatten, marken=marken))
    if rollstart:
        p.append(Panel('Kursabweichung vom Bahnkurs', '°', t0, t1,
                       [('Kursabweichung', [(r['t'], Bericht.angdiff(r['hdgTrue'], rollstart['hdgTrue'])) for r in s if r['t'] >= rollstart['t']], 'blau', False)],
                       hlinien=[(1.5, '+1,5°', 'rot'), (-1.5, '-1,5°', 'rot')], schatten=schatten, marken=marken, ylim=(-3, 3)))
    p.append(Panel('Klappen und Fahrwerk', 'Stufe / Stellung', t0, t1,
                   [('Klappenstufe', reihe(s, 'flaps'), 'orange', False)] +
                   ([('Fahrwerk (Bug)', reihe(s, 'gearCenter'), 'blau', False)] if 'gearCenter' in s[0] else []),
                   schatten=schatten, marken=marken))
    return p


def teil_manoever(phasen, rows):
    ps = [ph for ph in phasen if ph['typ'] in ('manoever', 'ap_segment', 'ap_engkurve', 'ap_ias', 'ap_zielwechsel') and
          ph.get('t0') is not None and ph.get('t1') is not None]
    if not ps:
        return []
    t0, t1 = min(ph['t0'] for ph in ps), max(ph['t1'] for ph in ps)
    s = Bericht.seg(rows, t0, t1)
    if not s:
        return []
    hoehe_soll, kurs_soll, ias_soll, marken = [], [], [], []
    for ph in ps:
        soll_alt = ph.get('ziel_alt', ph.get('alt_start') if ph['typ'] in ('ap_engkurve', 'ap_ias') else None)
        if soll_alt is not None:
            hoehe_soll += [(ph['t0'], soll_alt), (ph['t1'], soll_alt)]
        soll = ph.get('hdg_soll', ph.get('ziel_hdg'))
        if soll is not None:
            kurs_soll += [(ph['t0'], soll), (ph['t1'], soll)]
        if ph.get('ias_soll') is not None:
            ias_soll += [(ph['t0'], ph['ias_soll']), (ph['t1'], ph['ias_soll'])]
        kurz = {'ap_segment': f"S{ph.get('nr', '')}", 'ap_engkurve': 'Kreis', 'ap_ias': f"IAS {ph.get('delta', 0):+g}",
                'ap_zielwechsel': 'Zielwechsel'}.get(ph['typ'], f"M{ph.get('nr', '')}")
        marken.append((ph['t0'], kurz))
    p = [Panel('Höhe', 'ft', t0, t1, [('Höhe MSL', reihe(s, 'alt'), 'blau', False)], stufen=[('Soll-Höhe', hoehe_soll, 'gruen')], marken=marken),
         Panel('Steigrate', 'ft/min', t0, t1, [('Steigrate (1 s geglättet)', reihe(s, 'vs', glaettung=1.0), 'orange', False)], marken=marken),
         Panel('Fluggeschwindigkeit', 'kt IAS', t0, t1, [('IAS', reihe(s, 'ias'), 'rot', False)],
               stufen=[('Soll-IAS', ias_soll, 'gruen')] if ias_soll else [], marken=marken),
         Panel('Schub (Störgröße der Höhenregelung)', '%', t0, t1, [('Schubhebel', reihe(s, 'thr'), 'gruen', False)], ylim=(0, 105), marken=marken),
         Panel('Kurs', '° true', t0, t1, [('Kurs', reihe(s, 'hdgTrue'), 'blau', False)], stufen=[('Sollkurs', kurs_soll, 'gruen')] if kurs_soll else [], marken=marken),
         Panel('Querneigung', '°', t0, t1, [('Bank', reihe(s, 'bank', -1.0), 'lila', False)], marken=marken)]
    return p


def begrenzen(punkte, lo, hi):
    """Werte auf [lo, hi] begrenzen, damit die Linie nicht über den Rahmen des Diagramms hinausläuft."""
    return [(x, max(lo, min(hi, v))) for x, v in punkte]


def marken_gruppiert(marken, x0, x1, anteil=0.06):
    """Dicht beieinanderliegende Marken (z. B. P4, Abfangen, Aufsetzen) bekommen eine gemeinsame Beschriftung; die Linien bleiben einzeln."""
    out, gruppe = [], []

    def schliessen(g):
        return [(g[0][0], ' / '.join(n for _, n in g))] + [(x, '') for x, _ in g[1:]] if g else []

    for x, n in sorted(marken):
        if gruppe and x - gruppe[0][0] > anteil * (x1 - x0):
            out += schliessen(gruppe)
            gruppe = []
        gruppe.append((x, n))
    return out + schliessen(gruppe)


def bahn_panels(ph, rows, ordner, titel):
    """Diagramme von Teil E über dem Abstand s zu P4 (m): Höhe MSL mit Soll-Sinkkurve, Querablage (Grenzen E3/E5) und Höhenabweichung zur
    Sollkurve (Grenzen E4). Leer, wenn im Laufordner kein app-debug.log mit Planpunkten liegt oder PA nicht überflogen wurde."""
    plan = Bericht.lade_landeplan(ordner) if ordner else None
    s = Bericht.seg(rows, ph['t0'], ph['t1'])
    if not plan or len(s) < 10:
        return []
    tw = Bericht.typ_landung(titel)
    gross = Bericht.ist_gross(titel, {}, ph, tw)
    G = Bericht.landegrenzen(gross, tw)
    A = Bericht.Anflug(s, plan, tw, gross)
    t_pa, t_p1, t_p3 = A.ts.get('PA'), A.ts.get('P1'), A.ts.get('P3')
    if A.kurve is None or t_pa is None or t_p1 is None or t_p3 is None:
        return []
    ende = A.stop_i if A.stop_i is not None else len(s) - 1
    i0 = A.i_bei(t_pa - 3.0)
    s_td = A.S[A.td_i] if A.td_i is not None else None
    marken = [(A.s_pkt[k], k) for k in ('PA', 'P1', 'P2', 'P3', 'P4') if k in A.s_pkt]
    marken.append((A.kurve.abfangen, 'Abfangen'))
    if s_td is not None:
        marken.append((s_td, 'Aufsetzen'))
    x_min, x_max = min(A.S[i0:ende + 1]), max(A.S[i0:ende + 1])

    def achse(x0, x1):
        """Achsenende mit 12 % Platz rechts für die Beschriftung der Marken; Marken innerhalb der Achse, gruppiert."""
        x_plot = x1 + 0.12 * (x1 - x0)
        return x_plot, marken_gruppiert([m for m in marken if x0 <= m[0] <= x1], x0, x_plot)

    gitter = [x_min + (x_max - x_min) * k / 600.0 for k in range(601)]
    soll = [(x, A.rw + A.kurve.hoehe(x)[0]) for x in gitter]
    ist_h = [(A.S[i], A.ALT[i]) for i in range(i0, ende + 1)]
    x_plot, mk = achse(x_min, x_max)
    p = [Panel('Höhe MSL über dem Abstand zu P4 mit Soll-Sinkkurve (AutoLandDescentCurve)', 'ft (Abstand in m)', x_min, x_plot,
               [('Ist-Höhe MSL', ist_h, 'blau', False), ('Soll-Sinkkurve', soll, 'gruen', True)], hlinien=[(A.rw, f'Bahnhöhe {A.rw:.0f} ft', 'grau')],
               marken=mk, hoehe=230, xtitel='Abstand zu P4 (m)')]
    # Querablage: Grenzen E3 (PA bis P1), E5 (ab P1) und E5 (ab P3) als Stufenlinie, Anzeige auf das 1,5-fache der E3-Grenze begrenzt
    s_pa, s_p1, s_p3 = A.s_pkt['PA'], A.s_pkt['P1'], A.s_pkt['P3']
    s_ende = s_td if s_td is not None else x_max
    a, b, c = G['quer_pa'], G['quer_p1'], G['quer_p3']
    pos = [(s_pa, a), (s_p1, a), (s_p1, b), (s_p3, b), (s_p3, c), (s_ende, c)]
    neg = [(x, -v) for x, v in pos]
    q_ist = [(A.S[i], A.Q[i]) for i in range(i0, ende + 1)]
    lim = 1.5 * a
    p.append(Panel(f'Querablage zur Planlinie, rechts positiv (Grenzen E3 {a:g} m, E5 {b:g} m ab P1 und {c:g} m ab P3; Anzeige auf ±{lim:g} m begrenzt)', 'm', x_min, x_plot,
                   [('Querablage', begrenzen(q_ist, -lim, lim), 'blau', False), ('Grenze E3/E5', pos, 'rot', True), ('Grenze', neg, 'rot', True)],
                   ylim=(-lim, lim), marken=mk, hoehe=190, xtitel='Abstand zu P4 (m)'))
    # Ausschnitt ab P1, damit die E5-Grenzen (Klein 30 m / 10 m) lesbar sind
    j0 = A.i_bei(t_p1)
    x1 = A.S[j0]
    lim2 = 1.8 * b
    pos2 = [(s_p1, b), (s_p3, b), (s_p3, c), (s_ende, c)]
    x_plot2, mk2 = achse(x1, x_max)
    p.append(Panel(f'Querablage ab P1, Ausschnitt (Grenzen E5 {b:g} m ab P1, {c:g} m ab P3; Anzeige auf ±{lim2:g} m begrenzt)', 'm', x1, x_plot2,
                   [('Querablage', begrenzen([(A.S[i], A.Q[i]) for i in range(j0, ende + 1)], -lim2, lim2), 'blau', False),
                    ('Grenze E5', pos2, 'rot', True), ('Grenze', [(x, -v) for x, v in pos2], 'rot', True)],
                   ylim=(-lim2, lim2), marken=mk2, hoehe=170, xtitel='Abstand zu P4 (m)'))
    # Höhenabweichung zur Sollkurve von P1 bis Abfangbeginn (Grenzen E4)
    h1, h2 = G['hoehe_p1p3'], G['hoehe_p3abf']
    s_abf = A.kurve.abfangen
    j1 = A.i_bei(A.t_abf if A.t_abf is not None else A.t_luft_ende)
    dh = [(A.S[i], A.ALT[i] - A.SOLL_ALT[i]) for i in range(j0, j1 + 1)]
    pos3 = [(s_p1, h1), (s_p3, h1), (s_p3, h2), (s_abf, h2)]
    lim3 = 1.8 * h1
    x_plot3, mk3 = achse(x1, max(s_abf, x1 + 1.0))
    p.append(Panel(f'Höhenabweichung zur Sollkurve, Ist minus Soll (Grenzen E4 {h1:g} ft P1 bis P3, {h2:g} ft P3 bis Abfangbeginn; Anzeige auf ±{lim3:g} ft begrenzt)', 'ft',
                   x1, x_plot3,
                   [('Höhenabweichung', begrenzen(dh, -lim3, lim3), 'blau', False), ('Grenze E4', pos3, 'rot', True), ('Grenze', [(x, -v) for x, v in pos3], 'rot', True)],
                   ylim=(-lim3, lim3), marken=mk3, hoehe=170, xtitel='Abstand zu P4 (m)'))
    return p


def teil_landung(ph, rows, ordner=None, titel=''):
    s = Bericht.seg(rows, ph['t0'], ph['t1'])
    if not s:
        return []
    t0, t1 = s[0]['t'], s[-1]['t']
    luft = False
    aufsetz = None
    for r in s:
        if r['onGround'] == 0:
            luft = True
        elif luft:
            aufsetz = r
            break
    marken = [(aufsetz['t'], 'Aufsetzen')] if aufsetz else []
    p = bahn_panels(ph, rows, ordner, titel or str(s[0].get('title') or ''))
    p += [Panel('Höhe über Grund', 'ft', t0, t1, [('Höhe über Grund', reihe(s, 'agl'), 'blau', False)], marken=marken),
          Panel('Sinkrate', 'ft/min', t0, t1, [('Steigrate (1 s geglättet)', reihe(s, 'vs', glaettung=1.0), 'orange', False)], marken=marken),
          Panel('Fluggeschwindigkeit', 'kt IAS', t0, t1, [('IAS', reihe(s, 'ias'), 'rot', False)], marken=marken),
          Panel('Nicklage (Nase hoch positiv)', '°', t0, t1, [('Nicklage', reihe(s, 'pitch', -1.0, 0.5), 'blau', False)], marken=marken),
          Panel('Schubhebel', '%', t0, t1, [('Schub', reihe(s, 'thr'), 'gruen', False)], ylim=(0, 105), marken=marken),
          Panel('Klappen', 'Stufe', t0, t1, [('Klappenstufe', reihe(s, 'flaps'), 'orange', False)] +
                ([('Fahrwerk (Bug)', reihe(s, 'gearCenter'), 'blau', False)] if 'gearCenter' in s[0] else []), marken=marken),
          Panel('Vertikalbeschleunigung', 'g', t0, t1, [('g-Kraft', reihe(s, 'gforce'), 'lila', False)], marken=marken)]
    return p


def teil_durchstarten(ph, rows, ordner, titel=''):
    """Teil F (Phasentyp 'durchstarten'): Höhe MSL mit Zielhöhe, Steigrate und Schub über der Zeit; Auslösung aus dem app-debug.log."""
    s = Bericht.seg(rows, ph['t0'], ph['t1'])
    if len(s) < 10:
        return []
    t0, t1 = s[0]['t'], s[-1]['t']
    plan = Bericht.lade_landeplan(ordner) if ordner else None
    titel = titel or str(s[0].get('title') or '')
    tw = Bericht.typ_landung(titel)
    gross = Bericht.ist_gross(titel, {}, ph, tw)
    marken, hlinien = [], []
    if plan:
        zeilen = plan['durchstarten']
        z = next((x for x in zeilen if re.match(r'Durchstarten an P[34]', x[1])), zeilen[0] if zeilen else None)
        t_ds = Bericht.log_zu_t(s, z[0]) if z else None
        if t_ds is not None:
            marken.append((t_ds, 'Auslösung'))
        ziel = plan['punkte']['P5'][2] + Bericht.F_GRENZEN['ziel_ueber_bahn'][1 if gross else 0]
        hlinien.append((ziel, f'Zielhöhe {ziel:.0f} ft MSL', 'gruen'))
    return [Panel('Durchstarten: Höhe MSL', 'ft', t0, t1, [('Höhe MSL', reihe(s, 'alt'), 'blau', False)], hlinien=hlinien, marken=marken),
            Panel('Durchstarten: Steigrate', 'ft/min', t0, t1, [('Steigrate (1 s geglättet)', reihe(s, 'vs', glaettung=1.0), 'orange', False)],
                  hlinien=[(0, '0 ft/min', 'grau')], marken=marken),
            Panel('Durchstarten: Schubhebel', '%', t0, t1, [('Schub', reihe(s, 'thr'), 'gruen', False)], ylim=(0, 105), marken=marken)]


def lade_soll_hoehe(ordner, rows):
    """Soll-Höhe (ALT-Ziel) aus [AP-Diag] des Debugprotokolls, über utcMs auf die Telemetriezeit abgebildet; leer ohne Protokoll."""
    pfad = os.path.join(ordner, 'app-debug.log')
    zeiten = [(r['utcMs'], r['t']) for r in rows if r.get('utcMs')]
    if not os.path.isfile(pfad) or not zeiten:
        return []
    muster = re.compile(r'(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}) - \[AP-Diag\] \S+ alt=-?\d+ ziel=(-?\d+)')
    ms = [z[0] for z in zeiten]
    out = []
    with open(pfad, encoding='utf-8-sig', errors='replace') as f:
        for zeile in f:
            m = muster.search(zeile)
            if not m:
                continue
            epoch = datetime.datetime.strptime(m.group(1), '%Y-%m-%d %H:%M:%S').timestamp() * 1000.0
            i = bisect.bisect_left(ms, epoch)
            if i < len(ms) and abs(ms[i] - epoch) < 5000:
                out.append((zeiten[i][1], float(m.group(2))))
    return out


def teil_wegpunkte(ph, rows):
    """Wegpunktfolge: Draufsicht (Route und Flugspur) und Queransicht (Höhe über der geflogenen Strecke mit Soll-Stufen je Wegpunkt)."""
    wps = ph.get('waypoints') or []
    s = Bericht.seg(rows, ph['t0'], ph['t1'])
    if not wps or len(s) < 2:
        return []
    passiert = ph.get('passiert') or []
    if isinstance(passiert, dict):
        passiert = [passiert]
    lat0, lon0 = s[0]['lat'], s[0]['lon']
    kx = 111.32 * math.cos(math.radians(lat0))

    def xy(lat, lon):
        return ((lon - lon0) * kx, (lat - lat0) * 111.32)

    strecke = [0.0]
    for a, b in zip(s, s[1:]):
        strecke.append(strecke[-1] + Bericht.dist_m(a, b) / 1000.0)
    zeiten = [r['t'] for r in s]
    pass_km = [strecke[min(bisect.bisect_left(zeiten, p['t']), len(s) - 1)] for p in passiert]
    punkte = []
    for k, w in enumerate(wps, 1):
        p = next((q for q in passiert if q.get('wp') == k), None)
        text = f"Soll {w['alt']:.0f} ft" + (f", {p['min_m']:.0f} m daneben" if p else '')
        punkte.append((*xy(w['lat'], w['lon']), f'WP{k}', text))
    plan = PlanPanel('Draufsicht: Sollroute und Flugspur', [xy(r['lat'], r['lon']) for r in s],
                     [(0.0, 0.0)] + [(p[0], p[1]) for p in punkte], punkte)
    # Soll-Treppe: Die Soll-Höhe eines Wegpunkts gilt, bis der Vorgänger passiert ist, und bleibt dann bis zu seinem eigenen Passieren.
    soll_msl, soll_agl, anfang = [], [], 0.0
    for k, w in enumerate(wps):
        bis = pass_km[k] if k < len(pass_km) else strecke[-1]
        soll_msl += [(anfang, w['alt']), (bis, w['alt'])]
        if w.get('heightAboveGroundFeet') is not None:
            soll_agl += [(anfang, w['heightAboveGroundFeet']), (bis, w['heightAboveGroundFeet'])]
        anfang = bis
        if k >= len(pass_km):
            break
    marken = [(km, f'WP{k + 1}') for k, km in enumerate(pass_km)]
    ende = strecke[-1]
    quer = Panel('Queransicht: Höhe MSL über der geflogenen Strecke', 'ft (Strecke in km)', 0.0, ende,
                 [('Ist-Höhe MSL', list(zip(strecke, (r['alt'] for r in s))), 'blau', False)],
                 stufen=[('Soll-Höhe (Wegpunkt)', soll_msl, 'gruen')], marken=marken, hoehe=300, xtitel='Strecke (km)')
    agl = Panel('Queransicht: Höhe über Grund über der geflogenen Strecke', 'ft (Strecke in km)', 0.0, ende,
                [('Ist-Höhe über Grund', list(zip(strecke, (r['agl'] for r in s))), 'blau', False),
                 ('Geländehöhe MSL', list(zip(strecke, (r['gndalt'] for r in s))), 'grau', True)],
                stufen=[('Soll über Grund', soll_agl, 'gruen')] if soll_agl else [], marken=marken, hoehe=220, xtitel='Strecke (km)')
    return [plan, quer, agl]


def teil_gelaende(ph, rows, soll):
    t0 = ph['t0']
    t1 = min(ph['t1'] + 60.0, rows[-1]['t']) if rows else ph['t1']
    s = Bericht.seg(rows, t0, t1)
    if not s:
        return []
    marken = [(ph['t1'], 'Zeit abgelaufen')]
    serien = [('Ist-Höhe MSL', reihe(s, 'alt'), 'blau', False)]
    sp = [(t, v) for t, v in soll if t0 <= t <= t1]
    if sp:
        serien.append(('Soll-Höhe (Auto-Höhe)', sp, 'gruen', True))
    serien.append(('Geländehöhe', reihe(s, 'gndalt'), 'grau', False))
    return [Panel('Auto-Höhe: Ist, Soll und Gelände', 'ft', t0, t1, serien, marken=marken),
            Panel('Auto-Höhe: Höhe über Grund', 'ft', t0, t1, [('Höhe über Grund', reihe(s, 'agl'), 'blau', False)], marken=marken,
                  hlinien=[(Bericht.AGL_SOLL_FT, 'Sollabstand 1000 ft (zum Boden unter dem Flugzeug)', 'gruen')])]


def dateiname_typ(titel, spalte):
    name = spalte or ' '.join(titel.split()[:2])
    return re.sub(r'[^A-Za-z0-9]+', '_', name).strip('_') or 'Flugzeug'


def lade_lauf(ordner):
    """Telemetrie, Protokollkopf und Phasen eines Laufordners."""
    rows = Bericht.lade(os.path.join(ordner, 'flugdaten.csv'))
    with open(os.path.join(ordner, 'phasen.json'), encoding='utf-8-sig') as f:
        meta = json.load(f)
    phasen = [p for p in meta.get('phasen', []) if p.get('t0') is not None]
    for p in phasen:
        if p.get('t1') is None and rows:
            p['t1'] = rows[-1]['t']
    return rows, meta, phasen


def main():
    ordner = sys.argv[1]
    rows, meta, phasen = lade_lauf(ordner)
    titel = str(meta.get('flugzeug') or 'Flugzeug')
    spalte, typ = typwerte(titel)
    zeit = str(meta.get('stamp') or '')
    if len(zeit) == 19:
        zeit = zeit[:10] + ' ' + zeit[11:].replace('-', ':')
    blatt = Blatt(f'Testablauf  -  {titel}  -  {zeit}')
    # Optionaler 3. Parameter: nur diese Teile zeichnen, z. B. "C" oder "CD" (dann steht der Buchstabe im Dateinamen).
    # Weitere Parameter der Form "D=<Laufordner>" zeichnen diesen Teil aus einem anderen Lauf (Gesamtblatt aus mehreren Flügen);
    # der Teil trägt dann den Laufnamen in der Überschrift, der Dateiname bleibt der des ersten Laufs.
    weitere = sys.argv[3:]
    fremd = {a[0].upper(): a[2:] for a in weitere if len(a) > 2 and a[1] == '=' and a[0].upper() in 'ABCDEF'}
    nur_parameter = [a for a in weitere if not (len(a) > 2 and a[1] == '=' and a[0].upper() in 'ABCDEF')]
    nur = nur_parameter[0].upper() if nur_parameter else ''

    def quelle(buchstabe):
        """Telemetrie, Phasen, Ordner und Überschriftszusatz für einen Teil (eigener Lauf oder Fremdlauf)."""
        if buchstabe in fremd:
            r, _, p = lade_lauf(fremd[buchstabe])
            return r, p, fremd[buchstabe], f'  [Lauf {os.path.basename(os.path.normpath(fremd[buchstabe]))}]'
        return rows, phasen, ordner, ''

    q_rows, q_phasen, q_ordner, q_hinweis = quelle('A')
    start = next((p for p in q_phasen if p['typ'] == 'start'), None)
    if start and (not nur or 'A' in nur or 'A' in fremd):
        blatt.teil('A) Autostart (Sollablauf nach Testvorschrift A)' + q_hinweis, teil_autostart(start, q_rows, typ))
    q_rows, q_phasen, q_ordner, q_hinweis = quelle('B')
    if not nur or 'B' in nur or 'B' in fremd:
        blatt.teil('B) Autopilot: Höhe, Steigen/Sinken, Kurs, Schub' + q_hinweis, teil_manoever(q_phasen, q_rows))
    q_rows, q_phasen, q_ordner, q_hinweis = quelle('C')
    wegpunkte = next((p for p in q_phasen if p['typ'] == 'fuenfeck'), None)
    if wegpunkte and (not nur or 'C' in nur or 'C' in fremd):
        blatt.teil('C) Wegpunktfolge' + q_hinweis, teil_wegpunkte(wegpunkte, q_rows))
    q_rows, q_phasen, q_ordner, q_hinweis = quelle('D')
    gelaende = next((p for p in q_phasen if p['typ'] == 'gelaende'), None)
    if gelaende and (not nur or 'D' in nur or 'D' in fremd):
        blatt.teil('D) Auto-Höhe' + q_hinweis, teil_gelaende(gelaende, q_rows, lade_soll_hoehe(q_ordner, q_rows)))
    q_rows, q_phasen, q_ordner, q_hinweis = quelle('E')
    landung = next((p for p in q_phasen if p['typ'] == 'landung'), None)
    if landung and (not nur or 'E' in nur or 'E' in fremd):
        blatt.teil('E) Auto-Landung' + q_hinweis, teil_landung(landung, q_rows, q_ordner, str(q_rows[0].get('title') or titel) if q_rows else titel))
    q_rows, q_phasen, q_ordner, q_hinweis = quelle('F')
    durchstarten = next((p for p in q_phasen if p['typ'] == 'durchstarten'), None)
    if durchstarten and (not nur or 'F' in nur or 'F' in fremd):
        blatt.teil('F) Durchstarten' + q_hinweis, teil_durchstarten(durchstarten, q_rows, q_ordner, str(q_rows[0].get('title') or titel) if q_rows else titel))
    ausgabe = sys.argv[2] if len(sys.argv) > 2 else os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'SVG')
    os.makedirs(ausgabe, exist_ok=True)
    # Der Laufordner (Zeitstempel und Zusatz) steht im Namen: ein neues Blatt überschreibt nie ein früheres.
    lauf = os.path.basename(os.path.normpath(ordner))
    ziel = os.path.join(ausgabe, f'Testablauf_{dateiname_typ(titel, spalte)}_{lauf}{"_" + nur if nur else ""}.svg')
    with open(ziel, 'w', encoding='utf-8') as f:
        f.write(blatt.svg())
    print(f'Diagrammblatt: {ziel}')
    return 0


if __name__ == '__main__':
    sys.exit(main())
