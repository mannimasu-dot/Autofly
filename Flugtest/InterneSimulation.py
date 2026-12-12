"""Telemetry-calibrated ground-roll model for the preflight of Flugtest.ps1."""

import argparse
import json
import math
import statistics
from itertools import groupby
from pathlib import Path

from Bericht import dist_m, lade


KNOT_TO_MPS = 1852 / 3600
SPEED_GATES_KT = (10, 30, 50, 70, 90, 110, 130, 150)
# Model validation tolerances, not aircraft performance or release limits.
GROUND_TIME_ERROR_LIMIT = 0.15
GROUND_DISTANCE_ERROR_LIMIT = 0.15


def read_run(folder, title, *, calibration=False):
    meta = json.loads((folder / 'phasen.json').read_text(encoding='utf-8-sig'))
    if meta['flugzeug'] != title:
        raise ValueError(f'{folder.name}: Telemetrie gehoert nicht zu {title}')
    phase = next((p for p in meta['phasen'] if p['typ'] == 'start'), None)
    if phase is None or phase.get('t0') is None or (phase.get('t1') is None and not calibration):
        raise ValueError(f'{folder.name}: Startphase ohne Zeitgrenzen')
    end = phase.get('t1')
    rows = [r for r in lade(folder / 'flugdaten.csv') if phase['t0'] <= r['t'] and (end is None or r['t'] <= end)]
    if not rows or any(r['title'] != title for r in rows):
        raise ValueError(f'{folder.name}: keine durchgehende Telemetrie fuer {title}')
    lift = next((i for i, r in enumerate(rows) if r['onGround'] == 0 and r['gs'] > 40), None)
    if lift is None or any(r['onGround'] != 1 for r in rows[:lift]):
        raise ValueError(f'{folder.name}: kein eindeutiger Startlauf bis zum Abheben')
    # The CSV logger may publish multiple updates at the same rounded timestamp.
    roll = [list(samples)[-1] for _, samples in groupby(rows[:lift], key=lambda r: r['t'])]
    return phase, roll, rows[lift:]


def ground_crossings(roll):
    times = []
    for gate in SPEED_GATES_KT:
        for a, b in zip(roll, roll[1:]):
            if a['gs'] < gate <= b['gs']:
                dt = b['t'] - a['t']
                if not 0 < dt <= 0.5 or not all(math.isfinite(r['gs']) for r in (a, b)):
                    raise ValueError(f'Telemetrieluecke an der Messmarke {gate} kt GS')
                times.append(a['t'] + dt * (gate - a['gs']) / (b['gs'] - a['gs']))
                break
        else:
            raise ValueError(f'Messmarke {gate} kt GS nicht auf dem Boden erreicht')
    if any(b <= a for a, b in zip(times, times[1:])):
        raise ValueError('Zeitmarken des Startlaufs nicht streng monoton')
    return times


def fit_acceleration(training_rolls):
    times = [ground_crossings(roll) for roll in training_rolls]
    return [statistics.median((hi - lo) / (t[i + 1] - t[i]) for t in times)
            for i, (lo, hi) in enumerate(zip(SPEED_GATES_KT, SPEED_GATES_KT[1:]))]


def simulate_ground(acceleration):
    # Exact integration of constant acceleration within each calibrated speed band.
    duration = distance = 0.0
    for lo, hi, rate in zip(SPEED_GATES_KT[:-1], SPEED_GATES_KT[1:], acceleration, strict=True):
        elapsed = (hi - lo) / rate
        duration += elapsed
        distance += KNOT_TO_MPS * (lo + hi) / 2 * elapsed
    return duration, distance


def measured_ground(roll, times):
    begin, end = times[0], times[-1]
    samples = [(begin, SPEED_GATES_KT[0]), *((r['t'], r['gs']) for r in roll if begin < r['t'] < end),
               (end, SPEED_GATES_KT[-1])]
    pairs = list(zip(samples, samples[1:]))
    if any(not 0 < t1 - t0 <= 0.5 or not all(math.isfinite(v) for v in (v0, v1))
           for (t0, v0), (t1, v1) in pairs):
        raise ValueError('Ungueltige oder lueckenhafte Startroll-Telemetrie')
    return end - begin, KNOT_TO_MPS * sum((t1 - t0) * (v0 + v1) / 2 for (t0, v0), (t1, v1) in pairs)


def report(profile, calibration, validation):
    profiles = json.loads(profile.read_text(encoding='utf-8-sig'))
    if not isinstance(profiles, dict) or len(profiles) != 1:
        raise ValueError('Ein explizites Profil mit genau einem Flugzeugtitel ist erforderlich')
    title, settings = next(iter(profiles.items()))
    if not isinstance(settings, dict) or not title.strip():
        raise ValueError('Ungueltiger Titel oder Profilinhalt')
    inputs = [folder.resolve() for folder in [*calibration, validation]]
    if len(calibration) < 2 or len(set(inputs)) != len(inputs):
        raise ValueError('Mindestens zwei verschiedene Kalibrierlaeufe und ein separater Vergleichslauf erforderlich')
    phase, roll, air = read_run(validation, title)
    training = [read_run(folder, title, calibration=True)[1] for folder in calibration]
    for sample in training:
        measured_ground(sample, ground_crossings(sample))
    acceleration = fit_acceleration(training)
    duration, distance = simulate_ground(acceleration)
    measured_duration, measured_distance = measured_ground(roll, ground_crossings(roll))
    time_error = abs(duration / measured_duration - 1)
    distance_error = abs(distance / measured_distance - 1)
    ground_status = 'OK (Teilmodell)' if (time_error <= GROUND_TIME_ERROR_LIMIT and
                                          distance_error <= GROUND_DISTANCE_ERROR_LIMIT) else 'ABWEICHUNG'
    lift = air[0]
    first_roll = next(r for r in roll if r['gs'] >= 5)
    climb = [r for r in air if r['agl'] > 100 and r['gs'] > 0 and r['onGround'] == 0]
    table = []

    def add(area, name, model='-', measured='-', result=''):
        table.append(dict(bereich=area, kennzahl=name, modell=model, messung=measured, status=result))

    for key, value in settings.items():
        area = ('Start' if key.startswith('Autostart') else 'Landung' if key.startswith('Landing')
                else 'Flug' if key in ('AutoThrottleTargetKnots', 'ClimbSpeedMaximumKnots') else 'Regler')
        add(area, key, json.dumps(value, ensure_ascii=True), result='Profilvorgabe; nicht optimiert')
    add('Start', 'Zeit 10 bis 150 kt GS', f'{duration:.2f} s', f'{measured_duration:.2f} s', f'{time_error:.1%}; {ground_status}')
    add('Start', 'Strecke 10 bis 150 kt GS', f'{distance:.1f} m', f'{measured_distance:.1f} m', f'{distance_error:.1%}; {ground_status}')
    add('Start', 'Abheben IAS', measured=f"{lift['ias']:.1f} kt", result='kein Rotationsmodell')
    add('Start', 'Rollstrecke ab 5 kt GS bis Abheben', measured=f'{dist_m(first_roll, lift):.1f} m', result='kein Rotationsmodell')
    if climb:
        gradients = [100 * r['vs'] * 0.3048 / 60 / (r['gs'] * KNOT_TO_MPS) for r in climb]
        add('Flug', 'Steiggradient min/max', measured=f'{min(gradients):.2f} / {max(gradients):.2f} %')
        add('Flug', 'Nicklage min/max (SimVar)', measured=f"{min(r['pitch'] for r in climb):.2f} / {max(r['pitch'] for r in climb):.2f} deg")
        add('Flug', 'Max. absolute Querneigung', measured=f"{max(abs(r['bank']) for r in climb):.2f} deg")
        add('Flug', 'Max. IAS im Startabschnitt', measured=f"{max(r['ias'] for r in climb):.1f} kt")
    add('Flug', f"{phase.get('ziel_alt', '?')} ft stabil im Referenzlauf",
        measured='ja' if phase.get('t_settled') else 'nein')
    blockers = ['Seitenfuehrung und Rotation nicht modelliert.',
                'Flug und Landung sind nicht modelliert.']
    if ground_status == 'ABWEICHUNG':
        blockers.insert(0, 'Startrollmodell verfehlt die Vergleichstoleranz.')
    return dict(flugzeug=title, kalibrierung=[p.name for p in calibration], vergleich=validation.name,
                startrollmodell=dict(gs_marken_kt=SPEED_GATES_KT, beschleunigung_kt_s=acceleration),
                msfs_freigegeben=False, blockiert_durch=blockers, tabelle=table)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--profile', type=Path, required=True)
    parser.add_argument('--calibration', type=Path, nargs='+', required=True)
    parser.add_argument('--validation', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    try:
        result = report(args.profile, args.calibration, args.validation)
        header = [f"# Interne Simulation: {result['flugzeug']}", '',
                  '*Modellspalte: Schätzung oder Profilvorgabe; Messspalte: archivierte MSFS-Telemetrie.*', '',
                  f"Kalibrierung: {', '.join(result['kalibrierung'])}; Vergleich: {result['vergleich']}", '',
                  '| Bereich | Kennzahl | Modell/Profil | Messung | Status |', '|---|---|---|---|---|']
        lines = ['| ' + ' | '.join(str(v).replace('|', r'\|') for v in row.values()) + ' |'
                 for row in result['tabelle']]
        footer = ['', '**Keine MSFS-Freigabe.**', *('- ' + item for item in result['blockiert_durch'])]
        with (args.output / 'simulation.json').open('x', encoding='utf-8') as f:
            f.write(json.dumps(result, indent=2, allow_nan=False) + '\n')
        with (args.output / 'simulation.md').open('x', encoding='utf-8') as f:
            f.write('\n'.join(header + lines + footer) + '\n')
    except (OSError, KeyError, ValueError) as e:
        parser.exit(1, f'Interne Simulation: {e}\n')
    print(f"Interne Simulation: {args.output / 'simulation.md'}")
    return 0


if __name__ == '__main__':
    raise SystemExit(main())