"""Vergleicht zwei Flugtest-Protokolle (kennzahlen.json).

Aufruf: python Vergleich.py [Ordner_A Ordner_B]    (ohne Argumente: die zwei neuesten Protokolle; A = älter, B = neuer)
Ergebnis: Protokoll\\Vergleich_<A>_vs_<B>.md
"""
import json
import os
import sys

WURZEL = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Protokoll')


def neueste(n):
    ordner = [d for d in sorted(os.listdir(WURZEL)) if os.path.exists(os.path.join(WURZEL, d, 'kennzahlen.json'))]
    return [os.path.join(WURZEL, d) for d in ordner[-n:]]


def lade(ordner):
    with open(os.path.join(ordner, 'kennzahlen.json'), encoding='utf-8') as f:
        return json.load(f)


def main():
    if len(sys.argv) >= 3:
        a, b = (x if os.path.isabs(x) or os.path.exists(x) else os.path.join(WURZEL, x) for x in sys.argv[1:3])
    else:
        paar = neueste(2)
        if len(paar) < 2:
            print('Weniger als zwei Protokolle vorhanden')
            return 1
        a, b = paar
    ka, kb = lade(a), lade(b)
    na, nb = os.path.basename(os.path.normpath(a)), os.path.basename(os.path.normpath(b))
    L = [f'# Vergleich {na} → {nb}', '',
         f"- A: {na} – {ka.get('flugzeug', '')} – {ka.get('status', '')}",
         f"- B: {nb} – {kb.get('flugzeug', '')} – {kb.get('status', '')}", '']
    if ka.get('flugzeug') != kb.get('flugzeug'):
        L += ['**Achtung: unterschiedliche Flugzeuge, Vergleich nur eingeschränkt aussagekräftig.**', '']
    schluessel = sorted(set(ka['kennzahlen']) | set(kb['kennzahlen']))
    schluessel = [k for k in schluessel if not k.endswith('.ok')]
    L += ['| Kennzahl | A | B | Δ (B−A) | Bewertung A | Bewertung B |', '|----------|--:|--:|--------:|:-----------:|:-----------:|']
    verbessert = verschlechtert = 0
    for k in schluessel:
        va, vb = ka['kennzahlen'].get(k), kb['kennzahlen'].get(k)
        oa, ob = ka['kennzahlen'].get(k + '.ok'), kb['kennzahlen'].get(k + '.ok')
        d = '' if va is None or vb is None else f'{vb - va:+.2f}'
        txt = lambda o: '' if o is None else ('OK' if o else 'ABW')
        if oa is not None and ob is not None:
            if ob > oa:
                verbessert += 1
            elif ob < oa:
                verschlechtert += 1
        L.append(f"| {k} | {'' if va is None else va} | {'' if vb is None else vb} | {d} | {txt(oa)} | {txt(ob)} |")
    L += ['', f'Richtwerte verbessert: {verbessert}, verschlechtert: {verschlechtert}']
    ziel = os.path.join(WURZEL, f'Vergleich_{na}_vs_{nb}.md')
    with open(ziel, 'w', encoding='utf-8') as f:
        f.write('\n'.join(L) + '\n')
    print(ziel)
    return 0


if __name__ == '__main__':
    sys.exit(main())
