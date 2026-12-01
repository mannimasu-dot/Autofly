using Microsoft.FlightSimulator.SimConnect;
using System.Diagnostics;
using System.Runtime.InteropServices;
using static AutoFly.AutoflyMain;

namespace AutoFly
{
    public class AutoPilot
    {
        public enum EVENT_IDS : uint
        {
            AUTOPILOT_OFF = 1,
            AILERON_SET = 2,
            AXIS_ELEV_TRIM_SET = 3,
        }
        private enum DummyGroup : uint { Group0 = 0 }
        private enum WriteDefinitionId : uint { RollTrim = 10000, PitchTrim = 10001 }
        private SimConnect? simconnect;
        private bool trimDefinitionsRegistered;

        /// <summary>Gibt an, ob eine SimConnect-Verbindung und registrierte Trimdefinitionen vorliegen.</summary>
        public bool IsReady => simconnect != null && trimDefinitionsRegistered;

        private bool rollTrimInitialized;
        private bool pitchTrimInitialized;
        private double rollTrimPercent;
        private double pitchTrimRadians;
        private double? previousBankDegrees;
        private double? previousVerticalSpeed;
        private long lastControlSampleTimestamp;
        private double? previousIndicatedAirspeed;
        private double? previousTrimFeedforwardSpeed;
        private bool autoThrottleEnabled;
        private readonly HeadingTurnController headingController = new();
        private bool headingAxisOwned;
        private DateTime? lastHeadingSample;
        private DateTime? lastHeadingBankSample;
        private double lastHeadingDegrees;
        private double lastHeadingBankDegrees;
        private string? headingAircraftTitle;
        private bool preserveHeadingControlsOnWarmup;

        // ----------------------- Felder für lokalen Autopilot-Status ----------------------
        private bool LokalAutopilotEnabled = false;
        private bool ALTControlEnabled = false;
        private bool HDGControlEnabled = false;
        private bool ATTControlEnabled = false;
        private bool LVLControlEnabled = false;
        // ------------------------ Felder für Höhen Trim-Regelung ------------------------
        public int localTargetAltDeg = 0;

        // Fester Schub bei großen Höhenänderungen (AircraftProfile.AutoThrottleFixed*): Zustand der laufenden Höhenänderung.
        private int? thrustManeuverTarget;
        private double thrustManeuverStartError;
        private bool thrustManeuverFixed;
        private long thrustManeuverTicks;
        // Glatte Schubregelung (AircraftProfile.AutoThrottleIntegralGain): gefilterte IAS und zuletzt vorgegebener Schub je Motor.
        private double filteredSpeed;
        private bool filteredSpeedValid;
        private readonly double?[] thrustCommand = new double?[4];
        // Schubbasis (Schub bei VS 0) und gefilterte VS der glatten Schubregelung.
        private double smoothBase;
        private bool smoothBaseValid;
        private double filteredVerticalSpeed;
        private bool filteredVerticalSpeedValid;
        private const double VerticalSpeedFilterSeconds = 6.0;

        // Liefert den festen Schub in Prozent, solange noch mehr als der Reglerbruchteil der Strecke zur Sollhöhe fehlt; sonst null.
        private double? FixedManeuverThrustPercent(double altitude, double speed, double targetSpeed)
        {
            AircraftProfile profile = AircraftProfile.Active;
            if (!ALTControlEnabled || profile.AutoThrottleFixedClimbPercent <= 0.0 || profile.AutoThrottleFixedDescentPercent <= 0.0)
            {
                thrustManeuverTarget = null;
                thrustManeuverFixed = false;
                return null;
            }
            if (thrustManeuverTarget != localTargetAltDeg)
            {
                thrustManeuverTarget = localTargetAltDeg;
                thrustManeuverStartError = localTargetAltDeg - altitude;
                thrustManeuverFixed = Math.Abs(thrustManeuverStartError) >= profile.AutoThrottleFixedMinimumFeet;
            }
            if (!thrustManeuverFixed)
                return null;
            double error = localTargetAltDeg - altitude;
            if (Math.Sign(error) != Math.Sign(thrustManeuverStartError) ||
                Math.Abs(error) <= profile.AutoThrottleFixedRegulateFraction * Math.Abs(thrustManeuverStartError) ||
                (profile.AutoThrottleFixedSpeedExitKnots > 0.0 && speed - targetSpeed > profile.AutoThrottleFixedSpeedExitKnots))
            {
                // Einmal beendet, bleibt die Regelung bis zur nächsten Sollhöhenänderung aktiv.
                thrustManeuverFixed = false;
                return null;
            }
            return error > 0.0 ? profile.AutoThrottleFixedClimbPercent : profile.AutoThrottleFixedDescentPercent;
        }
        // Aktuelle Sollhöhe in Fuß, solange die lokale Höhenregelung eingeschaltet ist (sonst null).
        public double? ActiveTargetAltitudeFeet => ALTControlEnabled ? localTargetAltDeg : null;
        // Aktueller Sollkurs (magnetisch) bei eingeschalteter Kursregelung (sonst null).
        public int? ActiveTargetHeadingDegrees => HDGControlEnabled ? LocalTargetHdgDeg : null;

        // ------------------------ Felder für Kursregelung ------------------------
        public int LocalTargetHdgDeg = 0;
        // ------------------------ Konstruktor ----------------------------------      
        public AutoPilot(SimConnect? simconnect = null)
        {
            SetSimConnect(simconnect);
        }

        // ------------------------ SimConnect-Setup -----------------------------
        public void SetSimConnect(SimConnect? sc)
        {
            headingAxisOwned = false;
            simconnect = sc;
            trimDefinitionsRegistered = false;
            ResetCruiseControlState();
            if (simconnect != null)
            {
                try
                {
                    //************** Autopilot im Flugzeug ****************************
                    simconnect.MapClientEventToSimEvent(EVENT_IDS.AUTOPILOT_OFF, "AUTOPILOT_OFF");
                    //************** Autopilot hier ***********************************
                    simconnect.MapClientEventToSimEvent(EVENT_IDS.AILERON_SET, "AILERON_SET");
                    simconnect.MapClientEventToSimEvent(EVENT_IDS.AXIS_ELEV_TRIM_SET, "AXIS_ELEV_TRIM_SET");

                    simconnect.AddToDataDefinition(WriteDefinitionId.RollTrim, "AILERON TRIM PCT",
                        "percent over 100", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                    simconnect.RegisterDataDefineStruct<double>(WriteDefinitionId.RollTrim);
                    simconnect.AddToDataDefinition(WriteDefinitionId.PitchTrim, "ELEVATOR TRIM POSITION",
                        "radians", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                    simconnect.RegisterDataDefineStruct<double>(WriteDefinitionId.PitchTrim);
                    for (int engine = 1; engine <= 4; engine++)
                    {
                        Enum definition = (WriteDefinitionId)(10100 + engine);
                        simconnect.AddToDataDefinition(definition, $"GENERAL ENG THROTTLE LEVER POSITION:{engine}",
                            "percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                        simconnect.RegisterDataDefineStruct<double>(definition);
                    }
                    trimDefinitionsRegistered = true;

                    Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] alle Events angemeldet");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Fehler beim Mapping der Events: {ex.Message}");
                }
            }
        }

        // Schaltet ausschließlich die lokale Reisegeschwindigkeits-Schubregelung frei.
        public void AutoThrottleOnOff(bool value)
        {
            if (autoThrottleEnabled != value)
            {
                previousIndicatedAirspeed = null;
                ResetSmoothThrottleState();
            }
            if (!value)
                AutoThrottleTargetOverrideKnots = null;
            autoThrottleEnabled = value;
        }

        // Sollgeschwindigkeit der Schubregelung statt Profil/VC (z. B. AutoLand-Ausrichten); wird beim Ausschalten gelöscht.
        public double? AutoThrottleTargetOverrideKnots { get; set; }

        // Querlagegrenze der HDG-Regelung in Grad; Standard 20, AutoLand-Ausrichten verwendet 30.
        public double HeadingMaximumBankDegrees { get; set; } = HeadingTurnController.DefaultMaximumBankDegrees;

        private const double AlignmentImmediateIdleExcessKnots = 15.0;

        // Berechnet die gestaffelten Schubänderungen in Prozentpunkten gemäß Tutorial.
        public static double[] CalculateThrottleChanges(double speedKnots, double speedChangeKnotsPerSecond,
            double cruiseSpeedKnots, double weightPounds, double altitudeFeet, double? targetAltitudeFeet = null,
            double stepScale = 1.0, double deadbandKnots = 2.0)
        {
            if (!double.IsFinite(deadbandKnots) || deadbandKnots < 0.0)
                throw new ArgumentOutOfRangeException(nameof(deadbandKnots));
            if (!double.IsFinite(stepScale) || stepScale <= 0.0)
                throw new ArgumentOutOfRangeException(nameof(stepScale));
            if (!double.IsFinite(speedKnots) || speedKnots < 0.0)
                throw new ArgumentOutOfRangeException(nameof(speedKnots));
            if (!double.IsFinite(speedChangeKnotsPerSecond))
                throw new ArgumentOutOfRangeException(nameof(speedChangeKnotsPerSecond));
            if (!double.IsFinite(cruiseSpeedKnots) || cruiseSpeedKnots <= 0.0)
                throw new ArgumentOutOfRangeException(nameof(cruiseSpeedKnots));
            if (!double.IsFinite(weightPounds) || weightPounds <= 0.0)
                throw new ArgumentOutOfRangeException(nameof(weightPounds));
            if (!double.IsFinite(altitudeFeet))
                throw new ArgumentOutOfRangeException(nameof(altitudeFeet));
            if (targetAltitudeFeet.HasValue && !double.IsFinite(targetAltitudeFeet.Value))
                throw new ArgumentOutOfRangeException(nameof(targetAltitudeFeet));
            double diff = Math.Abs(speedKnots - cruiseSpeedKnots);
            double threshold = FlightMath.ConstrainMap(diff, 0.0, 10.0, 0.01, 0.2);
            double step = FlightMath.ConstrainMap(diff, 0.0, 50.0, 1.0, 5.0);
            step = FlightMath.ConstrainMap(weightPounds, 1000.0, 6000.0, step / 5.0, step) * stepScale;
            double altitudeDifference = targetAltitudeFeet.HasValue ? targetAltitudeFeet.Value - altitudeFeet : 0.0;
            double altitudeFactor = FlightMath.ConstrainMap(altitudeDifference, 0.0, 100.0, 0.0, 0.25);
            List<double> changes = [];
            if (cruiseSpeedKnots - speedKnots > deadbandKnots)
            {
                if (speedChangeKnotsPerSecond <= threshold)
                    changes.Add(step);
                if (altitudeDifference > 50.0)
                    changes.Add(altitudeFactor * step);
                if (speedChangeKnotsPerSecond > threshold)
                    changes.Add(step / 4.0);
            }
            if (speedKnots - cruiseSpeedKnots > deadbandKnots)
            {
                if (speedChangeKnotsPerSecond >= -3.0 * threshold)
                    changes.Add(-step);
                if (altitudeDifference < -50.0)
                    changes.Add(-altitudeFactor * step);
                if (speedChangeKnotsPerSecond < -3.0 * threshold)
                    changes.Add(step / 4.0);
            }
            return [.. changes];
        }

        // --------------- Methoden für Autopilot-Steuerung im Flugzeug-----------
        public void DisablePlaneAutopilot()
        {
            if (simconnect == null) return;
            simconnect.TransmitClientEvent(
                SimConnect.SIMCONNECT_OBJECT_ID_USER,
                EVENT_IDS.AUTOPILOT_OFF,
                0u,
                DummyGroup.Group0,
                SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Flugzeug AUTOPILOT OFF angefordert");
        }

        // --------------- Methoden für Steuerung Flugzeug -----------------------

        // ---------------- Methoden für Kursregelung -----------------------
        public static class FlyLevel
        {
            // Waagerechte Tragflächen entsprechen einem Bankwinkel von null Grad.
            private const double DefaultTargetBank = 0.0;
            // Obergrenze für die Berechnung, keine allgemeine Sicherheitsgarantie.
            private const double DefaultMaxBank = 30.0;
            // Bezugswert der Rollratendämpfung in Grad pro Sekunde.
            private const double DefaultMaxRollRate = 3.0;
            private const double HeadingBumpFactor = 1.8;
            // Berechnet die neue Querrudertrimmung, ohne Steuerbefehle zu senden.
            // <param name="bankDegrees">Bankwinkel in Grad; rechts negativ, links positiv.</param>
            // <param name="speedKnots">Fluggeschwindigkeit in Knoten.</param>
            // <param name="rollRateDegreesPerSecond">Änderung des Bankwinkels in Grad pro Sekunde.</param>
            // <param name="currentTrimPercent">Aktuelle Querrudertrimmung in Prozent.</param>
            // <param name="currentHeadingDegrees">Aktueller magnetischer Kurs in Grad.</param>
            // <param name="targetHeadingDegrees">Magnetischer Sollkurs; null lässt die Zielbank bei null Grad.</param>
            // <returns>Querrudertrimmung zwischen -100 und 100 Prozent.</returns>
            public static double CalculateRollTrim(
                double bankDegrees,
                double speedKnots,
                double rollRateDegreesPerSecond,
                double currentTrimPercent,
                double currentHeadingDegrees = 0.0,
                double? targetHeadingDegrees = null,
                bool useStickInstead = false,
                double weightPounds = 1000.0,
                bool isAcrobatic = false)
            {
                if (!double.IsFinite(bankDegrees))
                    throw new ArgumentOutOfRangeException(nameof(bankDegrees));
                if (!double.IsFinite(speedKnots))
                    throw new ArgumentOutOfRangeException(nameof(speedKnots));
                if (!double.IsFinite(rollRateDegreesPerSecond))
                    throw new ArgumentOutOfRangeException(nameof(rollRateDegreesPerSecond));
                if (!double.IsFinite(currentTrimPercent))
                    throw new ArgumentOutOfRangeException(nameof(currentTrimPercent));
                if (!double.IsFinite(currentHeadingDegrees))
                    throw new ArgumentOutOfRangeException(nameof(currentHeadingDegrees));
                if (targetHeadingDegrees.HasValue && !double.IsFinite(targetHeadingDegrees.Value))
                    throw new ArgumentOutOfRangeException(nameof(targetHeadingDegrees));
                ArgumentOutOfRangeException.ThrowIfNegative(speedKnots);
                if (!double.IsFinite(weightPounds) || weightPounds <= 0.0)
                    throw new ArgumentOutOfRangeException(nameof(weightPounds));
                // Die numerische Schrittweite der Vorlage bleibt erhalten; sie ist kein Bankwinkel.
                double step = FlightMath.ConstrainMap(
                    speedKnots, 20.0, 150.0, FlightMath.ToRadians(0.1), FlightMath.ToRadians(5.0));
                if (useStickInstead)
                    step = FlightMath.ConstrainMap(weightPounds, 1000.0, 6000.0, 1.0, 3.0);
                // Bei geringer Geschwindigkeit wird die für die Berechnung verwendete Bank begrenzt.
                double maxBank = FlightMath.ConstrainMap(speedKnots, 50.0, 200.0, 10.0, DefaultMaxBank);
                double targetBank = DefaultTargetBank;
                double maxRollRate = DefaultMaxRollRate;
                double headingDiff = 0.0;
                if (targetHeadingDegrees.HasValue)
                {
                    headingDiff = FlightMath.GetCompassDiff(currentHeadingDegrees, targetHeadingDegrees.Value);
                    if (!isAcrobatic)
                        headingDiff /= 2.0;
                    targetBank = FlightMath.ConstrainMap(headingDiff, -30.0, 30.0, maxBank, -maxBank);
                    maxRollRate = FlightMath.ConstrainMap(Math.Abs(headingDiff), 0.0, 10.0, 0.0, DefaultMaxRollRate);
                }
                double diff = targetBank - bankDegrees;
                if (isAcrobatic)
                    step = FlightMath.ConstrainMap(Math.Abs(headingDiff), 0.0, 10.0, step / 5.0, step / 20.0);
                double bankCorrection = FlightMath.ConstrainMap(diff, -maxBank, maxBank, -step, step);
                double absoluteHeadingDiff = Math.Abs(headingDiff);
                // Nur den Bankanteil verstärken; Rollratendämpfung und Nahdämpfung folgen danach.
                if (targetHeadingDegrees.HasValue && absoluteHeadingDiff > 0.5 && absoluteHeadingDiff < 5.0)
                {
                    bankCorrection *= HeadingBumpFactor;
                    if (absoluteHeadingDiff < 2.0)
                    {
                        bankCorrection *= HeadingBumpFactor;
                        if (absoluteHeadingDiff < 1.0)
                            bankCorrection *= HeadingBumpFactor;
                    }
                }
                double update = -bankCorrection;
                // Die Rollrate dämpft die Korrektur, um ein Überschwingen zu verringern.
                update += FlightMath.ConstrainMap(
                    rollRateDegreesPerSecond, -4.0 * maxRollRate, 4.0 * maxRollRate,
                    -2.0 * step, 2.0 * step);
                if (Math.Abs(diff) < 2.0)
                    update /= 2.0;
                // Die Vorlage addiert normierte Trimmanteile; die öffentliche Schnittstelle nutzt Prozent.
                return Math.Clamp(currentTrimPercent + (useStickInstead ? update : update * 100.0), -100.0, 100.0);
            }
        }

        // --------------- Methoden für Höhenregelung -----------------------
        public static class AltitudeHold
        {
            // Ohne Sollhöhe bleibt das Ziel waagerechter Flug; mit Sollhöhe wird eine Soll-VS berechnet.
            private const double DefaultTargetVerticalSpeed = 0.0;
            // Obergrenze der VS-Abweichung für die Trimmkorrektur in ft/min.
            private const double DefaultMaxVerticalSpeed = 1000.0;
            // Bezugswert für die Dämpfung bei Änderungen der Vertikalgeschwindigkeit.
            private const double DefaultMaxVerticalSpeedChange = 200.0;
            private const double EmergencyCorrectionFactor = 4.0;
            private const double VerticalSpeedFullStepError = 500.0;
            // Dämpfungsanteil auf der VS-Änderungsrate relativ zum Fehlerterm; 1 war bei ω≈0,45 rad/s (Steigflug-Phugoid) zu schwach.
            private const double RateDampingGain = 2.0;

            // Berechnet die Trimmposition; optionale IAS und VY begrenzen positive Soll-VS bei geringer Fahrt.
            public static double CalculatePitchTrim(
                double verticalSpeedFeetPerMinute,
                double verticalSpeedChangeFeetPerMinute,
                double currentTrimRadians,
                double pitchTrimUpLimitRadians,
                double currentAltitudeFeet = 0.0,
                double? targetAltitudeFeet = null,
                double? indicatedAirspeedKnots = null,
                double? climbSpeedKnots = null,
                double gainScale = 1.0,
                double altitudeLeadSeconds = 0.0,
                double rateDampingGain = RateDampingGain,
                double fineGain = 1.0,
                double farGain = 1.0,
                double nearAltitudeFeet = 100.0,
                double farAltitudeFeet = 500.0,
                double counterVerticalSpeedFeetPerMinute = 0.0,
                double maxVerticalSpeedFeetPerMinute = DefaultMaxVerticalSpeed)
            {
                if (!double.IsFinite(maxVerticalSpeedFeetPerMinute) || maxVerticalSpeedFeetPerMinute < DefaultMaxVerticalSpeed)
                    throw new ArgumentOutOfRangeException(nameof(maxVerticalSpeedFeetPerMinute));
                if (!double.IsFinite(counterVerticalSpeedFeetPerMinute) || counterVerticalSpeedFeetPerMinute < 0.0)
                    throw new ArgumentOutOfRangeException(nameof(counterVerticalSpeedFeetPerMinute));
                if (!double.IsFinite(fineGain) || fineGain < 1.0)
                    throw new ArgumentOutOfRangeException(nameof(fineGain));
                if (!double.IsFinite(farGain) || farGain <= 0.0)
                    throw new ArgumentOutOfRangeException(nameof(farGain));
                if (!double.IsFinite(nearAltitudeFeet) || nearAltitudeFeet < 0.0 ||
                    !double.IsFinite(farAltitudeFeet) || farAltitudeFeet <= nearAltitudeFeet)
                    throw new ArgumentOutOfRangeException(nameof(farAltitudeFeet));
                if (!double.IsFinite(rateDampingGain) || rateDampingGain < 0.0)
                    throw new ArgumentOutOfRangeException(nameof(rateDampingGain));
                if (!double.IsFinite(gainScale) || gainScale <= 0.0)
                    throw new ArgumentOutOfRangeException(nameof(gainScale));
                if (!double.IsFinite(altitudeLeadSeconds) || altitudeLeadSeconds < 0.0)
                    throw new ArgumentOutOfRangeException(nameof(altitudeLeadSeconds));
                if (!double.IsFinite(verticalSpeedFeetPerMinute))
                    throw new ArgumentOutOfRangeException(nameof(verticalSpeedFeetPerMinute));
                if (!double.IsFinite(verticalSpeedChangeFeetPerMinute))
                    throw new ArgumentOutOfRangeException(nameof(verticalSpeedChangeFeetPerMinute));
                if (!double.IsFinite(currentTrimRadians))
                    throw new ArgumentOutOfRangeException(nameof(currentTrimRadians));
                if (!double.IsFinite(pitchTrimUpLimitRadians))
                    throw new ArgumentOutOfRangeException(nameof(pitchTrimUpLimitRadians));
                if (!double.IsFinite(currentAltitudeFeet))
                    throw new ArgumentOutOfRangeException(nameof(currentAltitudeFeet));
                if (targetAltitudeFeet.HasValue && !double.IsFinite(targetAltitudeFeet.Value))
                    throw new ArgumentOutOfRangeException(nameof(targetAltitudeFeet));
                ArgumentOutOfRangeException.ThrowIfNegative(pitchTrimUpLimitRadians);
                if (indicatedAirspeedKnots.HasValue != climbSpeedKnots.HasValue)
                    throw new ArgumentException(null, nameof(climbSpeedKnots));
                if (indicatedAirspeedKnots.HasValue &&
                    (!double.IsFinite(indicatedAirspeedKnots.Value) || indicatedAirspeedKnots.Value < 0.0))
                    throw new ArgumentOutOfRangeException(nameof(indicatedAirspeedKnots));
                if (climbSpeedKnots.HasValue &&
                    (!double.IsFinite(climbSpeedKnots.Value) || climbSpeedKnots.Value <= 0.0))
                    throw new ArgumentOutOfRangeException(nameof(climbSpeedKnots));

                // Die Vorlage nutzt den numerischen Gradwert als Regelfaktor für die Radiant-Ausgabe.
                double trimLimit = pitchTrimUpLimitRadians == 0.0
                    ? 10.0
                    : pitchTrimUpLimitRadians * 180.0 / Math.PI;
                // Vorhalt: die Höhenabweichung wird um die in der Vorhaltezeit zurückgelegte Höhe verkleinert,
                // damit die verzögerte VS-Schleife den Soll-Wert nicht überschwingt (0 s = bisheriges Verhalten).
                // Über 1200 ft/min wächst der Vorhalt: die gedrosselte VS-Schleife braucht dann mehr Anlauf (Steigflug mit
                // 2200 ft/min überschwang 2000 ft um ca. 400 ft).
                double leadSeconds = altitudeLeadSeconds > 0.0
                    ? altitudeLeadSeconds * (1.0 + Math.Max(0.0, Math.Abs(verticalSpeedFeetPerMinute) - 1200.0) / 1000.0)
                    : 0.0;
                double leadFeet = leadSeconds * verticalSpeedFeetPerMinute / 60.0;
                double targetVerticalSpeed = targetAltitudeFeet.HasValue
                    ? FlightMath.ConstrainMap(targetAltitudeFeet.Value - currentAltitudeFeet - leadFeet,
                        -250.0, 250.0, -DefaultMaxVerticalSpeed, DefaultMaxVerticalSpeed)
                    : DefaultTargetVerticalSpeed;
                // Stufig: ab 250 ft Abweichung steigt die Soll-VS bis maxVerticalSpeedFeetPerMinute bei 1000 ft Abweichung,
                // damit große Höhenänderungen nicht mit 1000 ft/min kriechen.
                if (targetAltitudeFeet.HasValue && maxVerticalSpeedFeetPerMinute > DefaultMaxVerticalSpeed)
                {
                    double leadError = targetAltitudeFeet.Value - currentAltitudeFeet - leadFeet;
                    if (Math.Abs(leadError) > 250.0)
                        targetVerticalSpeed = Math.Sign(leadError) * FlightMath.ConstrainMap(Math.Abs(leadError),
                            250.0, 1000.0, DefaultMaxVerticalSpeed, maxVerticalSpeedFeetPerMinute);
                }
                // Unter der Sollhöhe nie sinken, darüber nie steigen: der Vorhalt darf das Vorzeichen der Soll-VS nicht umkehren.
                if (targetAltitudeFeet.HasValue)
                {
                    double altitudeError = targetAltitudeFeet.Value - currentAltitudeFeet;
                    if (altitudeError > 0.0)
                        targetVerticalSpeed = Math.Max(-counterVerticalSpeedFeetPerMinute, targetVerticalSpeed);
                    else if (altitudeError < 0.0)
                        targetVerticalSpeed = Math.Min(counterVerticalSpeedFeetPerMinute, targetVerticalSpeed);
                }
                if (targetVerticalSpeed > 0.0 && indicatedAirspeedKnots.HasValue && climbSpeedKnots.HasValue)
                {
                    double threshold = climbSpeedKnots.Value + 15.0;
                    if (indicatedAirspeedKnots.Value < threshold)
                        targetVerticalSpeed = FlightMath.ConstrainMap(indicatedAirspeedKnots.Value,
                            climbSpeedKnots.Value, threshold, 0.0, targetVerticalSpeed);
                }
                double diff = targetVerticalSpeed - verticalSpeedFeetPerMinute;
                // Die Fahrtskalierung dämpft nur den Beharrungszustand; bei großer VS-Abweichung (Einfangen aus dem
                // Steig-/Sinkflug) greift die volle Verstärkung, sonst korrigiert die Trimmung bei hoher IAS zu langsam.
                double effectiveGainScale = gainScale + (1.0 - gainScale) *
                    FlightMath.ConstrainMap(Math.Abs(diff), 600.0, 2100.0, 0.0, 1.0);
                // Stufige Verstärkung nach Höhenabweichung: bis nearAltitudeFeet 1, ab farAltitudeFeet farGain, dazwischen linear.
                double altitudeGain = targetAltitudeFeet.HasValue
                    ? FlightMath.ConstrainMap(Math.Abs(targetAltitudeFeet.Value - currentAltitudeFeet),
                        nearAltitudeFeet, farAltitudeFeet, 1.0, farGain)
                    : 1.0;
                double trimStep = trimLimit / 10_000.0 * effectiveGainScale * altitudeGain *
                    (1.0 + (fineGain - 1.0) * FlightMath.ConstrainMap(Math.Abs(diff), 300.0, 0.0, 0.0, 1.0));
                // Die VS-Abweichung bestimmt die Korrektur, begrenzt auf einen Trimmschritt.
                // Verstärkung verdoppelt: der Integrator reagierte zu träge (Auslauf nach Erfassung über 25 s).
                double update = FlightMath.ConstrainMap(
                    diff, -VerticalSpeedFullStepError, VerticalSpeedFullStepError, -trimStep, trimStep);

                // Änderungen der Vertikalgeschwindigkeit wirken der Korrektur dämpfend entgegen.
                double maxVerticalSpeedChange = FlightMath.ConstrainMap(
                    Math.Abs(diff), 0.0, 100.0, 0.0, DefaultMaxVerticalSpeedChange);
                update -= FlightMath.ConstrainMap(
                    verticalSpeedChangeFeetPerMinute, -maxVerticalSpeedChange,
                    maxVerticalSpeedChange, -rateDampingGain * trimStep, rateDampingGain * trimStep);

                // Die Schwelle bezieht sich auf den VS-Regelfehler, nicht auf die Höhendifferenz.
                // Keine Halbierung bei mittleren Fehlern: sie verlängerte den Auslauf auf über 60 s.
                if (Math.Abs(diff) < 20.0)
                    update /= 2.0;

                bool verticalSpeedEmergency = Math.Abs(verticalSpeedFeetPerMinute) > maxVerticalSpeedFeetPerMinute;
                bool verticalSpeedChangeEmergency = Math.Abs(verticalSpeedChangeFeetPerMinute) > DefaultMaxVerticalSpeedChange;
                if (verticalSpeedEmergency || verticalSpeedChangeEmergency)
                {
                    // Der Notfalleingriff ersetzt die normale Sollwertkorrektur und ihre Nahdämpfung.
                    update = 0.0;
                    double emergencyStep = EmergencyCorrectionFactor * trimStep;
                    if (verticalSpeedEmergency)
                    {
                        double emergencyMaxVerticalSpeed = EmergencyCorrectionFactor * maxVerticalSpeedFeetPerMinute;
                        update += FlightMath.ConstrainMap(verticalSpeedFeetPerMinute,
                            -emergencyMaxVerticalSpeed, emergencyMaxVerticalSpeed, emergencyStep, -emergencyStep);
                    }
                    if (verticalSpeedChangeEmergency)
                    {
                        double emergencyMaxVerticalSpeedChange = EmergencyCorrectionFactor * maxVerticalSpeedChange;
                        update += FlightMath.ConstrainMap(verticalSpeedChangeFeetPerMinute,
                            -emergencyMaxVerticalSpeedChange, emergencyMaxVerticalSpeedChange, emergencyStep, -emergencyStep);
                    }
                }

                return currentTrimRadians + update;
            }
        }

        public void AutopilotLocalOnOff(bool value)
        {
            if (LokalAutopilotEnabled != value)
                ResetCruiseControlState();
            LokalAutopilotEnabled = value;
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Lokal Autopilot:{value}");
        }

        /// <summary>Nach dem Einschalten von AP/HDG die Autostart-Stellungen ohne Neutralimpuls übernehmen.</summary>
        public void PrepareAutostartHeadingHandover(string aircraftTitle)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(aircraftTitle);
            if (!LokalAutopilotEnabled || !HDGControlEnabled || headingAxisOwned || lastHeadingSample.HasValue)
                throw new InvalidOperationException("Autostart-Übergabe erfordert einen frisch eingeschalteten AP/HDG.");
            headingAircraftTitle = aircraftTitle;
            preserveHeadingControlsOnWarmup = true;
        }

        public void AltOnOff(bool value)
        {
            bool wasPitchEnabled = ATTControlEnabled || ALTControlEnabled;
            ALTControlEnabled = value;
            if (wasPitchEnabled != (ATTControlEnabled || ALTControlEnabled))
            {
                pitchTrimInitialized = false;
                previousVerticalSpeed = null;
            }
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] ALT Höhen-Regelung:{value}");
        }
        public void HdgOnOff(bool value)
        {
            if (HDGControlEnabled != value)
                ReleaseHeadingControl();
            HDGControlEnabled = value;
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] HDG Kurs Regelung:{value}");
        }
        public void AttOnOff(bool value)
        {
            bool wasPitchEnabled = ATTControlEnabled || ALTControlEnabled;
            ATTControlEnabled = value;
            if (wasPitchEnabled != (ATTControlEnabled || ALTControlEnabled))
            {
                pitchTrimInitialized = false;
                previousVerticalSpeed = null;
            }
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] ATT:{value}");
        }
        public void LvlOnOff(bool value)
        {
            if (LVLControlEnabled != value)
            {
                ReleaseHeadingControl();
                rollTrimInitialized = false;
                previousBankDegrees = null;
            }
            LVLControlEnabled = value;
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] LVL:{value}");
        }

        public static class FlightMath
        {
            // Reines Mapping von einer Range [a,b] auf [c,d]
            public static double Map(double v, double a, double b, double c, double d)
            {
                double sourceInterval = b - a;
                if (sourceInterval == 0) return (c + d) / 2;
                return c + ((v - a) * (d - c)) / sourceInterval;
            }

            // Begrenzt einen Wert auf Min/Max
            public static double Constrain(double v, double min, double max)
            {
                if (min > max) return Constrain(v, max, min);
                return v > max ? max : (v < min ? min : v);
            }

            // Kombiniert Mapping und Begrenzung (Pomax' wichtigste Funktion)
            public static double ConstrainMap(double v, double a, double b, double c, double d)
            {
                return Constrain(Map(v, a, b, c, d), c, d);
            }

            // Berechnet die kürzeste Differenz zwischen zwei Kompasskursen (-180 bis +180 Grad)
            public static double GetCompassDiff(double current, double target)
            {
                if (!double.IsFinite(current))
                    throw new ArgumentOutOfRangeException(nameof(current));
                if (!double.IsFinite(target))
                    throw new ArgumentOutOfRangeException(nameof(target));
                current = ((current % 360.0) + 360.0) % 360.0;
                target = ((target % 360.0) + 360.0) % 360.0;

                return ((target - current + 540.0) % 360.0) - 180.0;
            }

            // Wandelt Grad in Radiant um (falls wir für Trigonometrie Math.Sin/Cos nutzen müssen)
            public static double ToRadians(double degrees) => (degrees / 180.0) * Math.PI;
        }

        internal void ResetAfterRelocation() => ResetCruiseControlState();

        private void ResetCruiseControlState()
        {
            ReleaseHeadingControl();
            rollTrimInitialized = false;
            pitchTrimInitialized = false;
            previousBankDegrees = null;
            previousVerticalSpeed = null;
            lastControlSampleTimestamp = 0;
            previousIndicatedAirspeed = null;
            ResetSmoothThrottleState();
        }

        private void ResetSmoothThrottleState()
        {
            filteredSpeedValid = false;
            smoothBaseValid = false;
            filteredVerticalSpeedValid = false;
            thrustManeuverTicks = 0;
            Array.Clear(thrustCommand);
        }

        private void ReleaseHeadingControl()
        {
            if (headingAxisOwned && simconnect != null)
                simconnect.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER,
                    EVENT_IDS.AILERON_SET, 0u, DummyGroup.Group0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            headingAxisOwned = false;
            lastHeadingSample = null;
            lastHeadingBankSample = null;
            lastHeadingDegrees = 0.0;
            lastHeadingBankDegrees = 0.0;
            headingAircraftTitle = null;
            preserveHeadingControlsOnWarmup = false;
            headingController.Reset();
        }

        private static bool TryGetFreshValue(DataItem? item, DateTime now, out double value)
        {
            value = 0.0;
            return item != null && TryGetFiniteValue(item, out value) &&
                now >= item.LastUpdated && (now - item.LastUpdated).TotalSeconds <= 2.0;
        }

        private void ApplyHeadingControl(DataItem headingItem, DataItem speedItem, DataItem bankItem,
            DataItem? turnRateItem, DataItem? stallSpeedItem, DataItem? cruiseSpeedItem,
            DataItem? weightItem, DataItem? wingAreaItem, string? title)
        {
            DateTime now = DateTime.UtcNow;
            if (simconnect == null || string.IsNullOrWhiteSpace(title) || !double.IsFinite(LocalTargetHdgDeg) ||
                !TryGetFreshValue(headingItem, now, out double heading) ||
                !TryGetFreshValue(speedItem, now, out double speed) || speed < 0.0 ||
                !TryGetFreshValue(bankItem, now, out double bank) || Math.Abs(bank) >= 90.0 ||
                Math.Abs((headingItem.LastUpdated - bankItem.LastUpdated).TotalSeconds) > 0.1 ||
                 turnRateItem == null || !TryGetFreshValue(turnRateItem, now, out _) ||
                stallSpeedItem == null || !TryGetFiniteValue(stallSpeedItem, out double stallSpeed) || stallSpeed <= 0.0 ||
                cruiseSpeedItem == null || !TryGetFiniteValue(cruiseSpeedItem, out double cruiseSpeed) || cruiseSpeed <= stallSpeed ||
                weightItem == null || !TryGetFiniteValue(weightItem, out double weight) || weight <= 0.0 ||
                wingAreaItem == null || !TryGetFiniteValue(wingAreaItem, out double wingArea) || wingArea <= 0.0 ||
                !double.IsFinite(weight * 2.2046226218487757 / wingArea))
            {
                ReleaseHeadingControl();
                return;
            }
            if (headingAircraftTitle != title)
                ReleaseHeadingControl();
            // TURN INDICATOR RATE ist eine Instrumentenanzeige und folgt im Fluglog
            // nicht der momentanen Kursänderung. HDG und Bank mit eigenen Zeitstempeln ableiten.
            DateTime sample = headingItem.LastUpdated;
            DateTime bankSample = bankItem.LastUpdated;
            if (lastHeadingSample.HasValue && (sample <= lastHeadingSample.Value ||
                bankSample <= lastHeadingBankSample!.Value))
            {
                return;
            }
            double elapsed = lastHeadingSample.HasValue ? (sample - lastHeadingSample.Value).TotalSeconds : 0.5;
            double bankElapsed = lastHeadingBankSample.HasValue ? (bankSample - lastHeadingBankSample.Value).TotalSeconds : 0.5;
            if (elapsed > 2.0 || bankElapsed > 2.0)
            {
                ReleaseHeadingControl();
                elapsed = bankElapsed = 0.5;
            }
            // Sehr kurze Folge-Samples nicht differenzieren; Zeit und Änderung aufsummieren.
            if (lastHeadingSample.HasValue && (elapsed < 0.1 || bankElapsed < 0.1))
            {
                return;
            }
            bool warmup = !lastHeadingSample.HasValue;
            double turnRate = warmup ? 0.0 : FlightMath.GetCompassDiff(lastHeadingDegrees, heading) / elapsed;
            double headingRollRate = warmup ? 0.0 : (bank - lastHeadingBankDegrees) / bankElapsed;
            bool acrobatic = title.Contains("Pitts", StringComparison.OrdinalIgnoreCase) ||
                title.Contains("Gee Bee", StringComparison.OrdinalIgnoreCase);
            // Erster Snapshot nach Freigabe/Reset normalerweise neutral; bei Autostart Stellungen halten.
            bool preserveAutostartControls = warmup && preserveHeadingControlsOnWarmup;
            int command = warmup ? 0 : headingController.Calculate(heading, LocalTargetHdgDeg, turnRate, speed,
                stallSpeed, cruiseSpeed, weight, wingArea, acrobatic, elapsed, bank, headingRollRate,
                HeadingMaximumBankDegrees);
            if (!headingAxisOwned)
            {
                // Nur bei der ausdrücklich vorbereiteten Autostart-Übergabe die Quertrimmung erhalten.
                if (!preserveAutostartControls)
                    simconnect.SetDataOnSimObject(WriteDefinitionId.RollTrim,
                        SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
                headingAxisOwned = true;
            }
            if (!preserveAutostartControls)
                simconnect.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER,
                    EVENT_IDS.AILERON_SET, unchecked((uint)command), DummyGroup.Group0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            else
                Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Autostart-Übergabe: Quertrimmung und Querruderstellung unverändert");
            preserveHeadingControlsOnWarmup = false;
            headingAircraftTitle = title;
            lastHeadingSample = sample;
            lastHeadingBankSample = bankSample;
            lastHeadingDegrees = heading;
            lastHeadingBankDegrees = bank;
        }

        private static bool TryGetFiniteValue(DataItem item, out double value)
        {
            ArgumentNullException.ThrowIfNull(item);
            value = item.Value switch
            {
                double number => number,
                float number => number,
                int number => number,
                uint number => number,
                bool state => state ? 1.0 : 0.0,
                _ => double.NaN
            };

            return double.IsFinite(value);
        }

        // Verarbeitet den 500-ms-Snapshot und schreibt nur die freigegebenen Steuerachsen.
        public void ProcessCurrentValues(
            DataItem currentAltFeet,                                    // Höhe in Fuß
            DataItem currentHdgDeg,                                     // Magnetischer Kurs in Grad
            DataItem currentBankDeg,                                    // Bankwinkel in Grad
            DataItem currentAileronTrimPct,                             // Querrudertrimmung in Prozent
            DataItem verticalSpeed,                                     // Vertikalgeschwindigkeit in Fuß pro Minute
            DataItem AirSpeedIndicated,                                 // Indizierte Fluggeschwindigkeit in Knoten
            DataItem currentElevatorTrimPosition,                       // Höhenrudertrimmung in Radiant
            DataItem ElevatorTrimUpLimit,                               // Maximaler Höhenrudertrimm in Radiant
            DataItem ElevatorTrimDownLimit,                             // Minimaler Höhenrudertrimm in Radiant
            DataItem simulatorAutopilotMaster,                          // Autopilot Master Switch (0=off, 1=on)
            DataItem? designSpeedClimb = null,                          // Design Climb Speed in Knoten
            DataItem? aircraftTitle = null,                             // Flugzeugbezeichnung
            DataItem? totalWeightKg = null,                             // Gesamtgewicht in Kilogramm
            DataItem? currentAileronPosition = null,                    // Aktuelle Querruderposition in Radiant
            DataItem? designCruiseSpeed = null,                         // Design Cruise Speed in Knoten
            DataItem? engineCount = null,                               // Anzahl der Triebwerke
            IReadOnlyList<DataItem>? engineThrottlePositions = null,   // Triebwerksdrosselstellungen in Prozent
            DataItem? currentTurnRate = null,                          // Drehrate in Grad/Sekunde, rechts positiv
            DataItem? designStallSpeed = null,                         // VS1 in Knoten
            DataItem? wingAreaSquareFeet = null)                       // Flügelfläche in Quadratfuß
        {
            try
            {
                if (!LokalAutopilotEnabled || simconnect == null || !trimDefinitionsRegistered) return;
                if (!TryGetFiniteValue(simulatorAutopilotMaster, out double simulatorMaster) || simulatorMaster != 0.0)
                {
                    ResetCruiseControlState();
                    return;
                }

                long now = Stopwatch.GetTimestamp();
                double elapsedSeconds = lastControlSampleTimestamp == 0
                    ? 0.0
                    : Stopwatch.GetElapsedTime(lastControlSampleTimestamp, now).TotalSeconds;
                lastControlSampleTimestamp = now;
                bool bankValid = TryGetFiniteValue(currentBankDeg, out double bank);
                bool verticalSpeedValid = TryGetFiniteValue(verticalSpeed, out double vs);
                bool altitudeValid = TryGetFiniteValue(currentAltFeet, out double altitude);
                bool headingValid = TryGetFiniteValue(currentHdgDeg, out double heading);
                string? title = aircraftTitle?.Value as string;
                bool modelValid = aircraftTitle == null || !string.IsNullOrWhiteSpace(title);
                bool useStickInstead = title?.Contains("Turbo Arrow", StringComparison.OrdinalIgnoreCase) == true;
                bool isAcrobatic = title?.Contains("Pitts", StringComparison.OrdinalIgnoreCase) == true;
                double weightPounds = 1000.0;
                bool weightValid = totalWeightKg != null && TryGetFiniteValue(totalWeightKg, out double weightKg) && weightKg > 0.0;
                if (weightValid)
                    weightPounds = Convert.ToDouble(totalWeightKg!.Value) * 2.2046226218487757;
                bool rollPositionValid = !useStickInstead ||
                    (currentAileronPosition != null && TryGetFiniteValue(currentAileronPosition, out double stickPosition) &&
                        stickPosition >= -100.0 && stickPosition <= 100.0);
                bool speedValid = TryGetFiniteValue(AirSpeedIndicated, out double speed) && speed >= 0.0;
                double speedChange = speedValid && previousIndicatedAirspeed.HasValue && elapsedSeconds > 0.0
                    ? (speed - previousIndicatedAirspeed.Value) / elapsedSeconds : 0.0;
                previousIndicatedAirspeed = autoThrottleEnabled && speedValid ? speed : null;
                double climbSpeed = 0.0;
                bool climbSpeedValid = designSpeedClimb != null &&
                    TryGetFiniteValue(designSpeedClimb, out climbSpeed) && climbSpeed > 0.0;
                // Beim AutoLand-Ausrichten gilt die Landegeschwindigkeit als Steiggrenze; die Simulator-Steigfahrt (Jet ca. Vy)
                // lag dar\u00fcber und sperrte das Steigen auf die Anflugh\u00f6he (Jet blieb ca. 390 ft zu tief).
                if (climbSpeedValid && AutoThrottleTargetOverrideKnots is > 0.0 &&
                    AircraftProfile.Active.LandingFinalSpeedKnots > 0.0)
                    climbSpeed = Math.Min(climbSpeed, AircraftProfile.Active.LandingFinalSpeedKnots);
                bool climbProtectionRequired = designSpeedClimb != null && ALTControlEnabled &&
                    altitudeValid && localTargetAltDeg > altitude;
                double rollRate = bankValid && previousBankDegrees.HasValue && elapsedSeconds > 0.0
                    ? (bank - previousBankDegrees.Value) / elapsedSeconds
                    : 0.0;
                double vsChange = verticalSpeedValid && previousVerticalSpeed.HasValue && elapsedSeconds > 0.0
                    ? (vs - previousVerticalSpeed.Value) / elapsedSeconds
                    : 0.0;
                previousBankDegrees = bankValid ? bank : null;
                previousVerticalSpeed = verticalSpeedValid ? vs : null;

                if (LVLControlEnabled && HDGControlEnabled)
                    ApplyHeadingControl(currentHdgDeg, AirSpeedIndicated, currentBankDeg, currentTurnRate,
                        designStallSpeed, designCruiseSpeed, totalWeightKg, wingAreaSquareFeet, title);
                else
                    ReleaseHeadingControl();

                if (LVLControlEnabled && !HDGControlEnabled && modelValid && (!useStickInstead || weightValid) && rollPositionValid &&
                    bankValid && double.IsFinite(rollRate) &&
                    (!HDGControlEnabled || (headingValid && double.IsFinite(LocalTargetHdgDeg))) &&
                    speedValid &&
                    TryGetFiniteValue(useStickInstead ? currentAileronPosition! : currentAileronTrimPct, out double measuredRollTrim) &&
                    measuredRollTrim >= -100.0 && measuredRollTrim <= 100.0)
                {
                    if (!rollTrimInitialized)
                    {
                        rollTrimPercent = measuredRollTrim;
                        rollTrimInitialized = true;
                    }
                    double nextRollTrim = FlyLevel.CalculateRollTrim(bank, speed, rollRate,
                        useStickInstead ? measuredRollTrim : rollTrimPercent,
                        headingValid ? heading : 0.0, HDGControlEnabled ? LocalTargetHdgDeg : null,
                        useStickInstead, weightPounds, isAcrobatic);
                    if (useStickInstead)
                    {
                        int aileronCommand = (int)(-16383.0 * nextRollTrim / 100.0);
                        simconnect.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER,
                            EVENT_IDS.AILERON_SET, unchecked((uint)aileronCommand), DummyGroup.Group0,
                            SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                    }
                    else
                    {
                        simconnect.SetDataOnSimObject(WriteDefinitionId.RollTrim,
                            SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, nextRollTrim / 100.0);
                    }
                    rollTrimPercent = nextRollTrim;
                }
                else
                {
                    rollTrimInitialized = false;
                    previousBankDegrees = null;
                }

                if ((ATTControlEnabled || ALTControlEnabled) && verticalSpeedValid && double.IsFinite(vsChange) &&
                    (!ALTControlEnabled || (altitudeValid && double.IsFinite(localTargetAltDeg))) &&
                    (!climbProtectionRequired || (speedValid && climbSpeedValid)) &&
                    TryGetFiniteValue(currentElevatorTrimPosition, out double measuredPitchTrim) &&
                    TryGetFiniteValue(ElevatorTrimUpLimit, out double upLimit) && upLimit > 0.0 &&
                    TryGetFiniteValue(ElevatorTrimDownLimit, out double downLimit) && downLimit != 0.0)
                {
                    if (!pitchTrimInitialized)
                    {
                        pitchTrimRadians = measuredPitchTrim;
                        pitchTrimInitialized = true;
                    }
                    // Fahrtabhängige Gleichgewichtstrimmung vorsteuern, damit der Höhenregler bei Verzögerung/Beschleunigung nicht nachläuft.
                    double trimBase = pitchTrimRadians;
                    double feedforwardK = AircraftProfile.Active.PitchTrimSpeedFeedforward;
                    if (feedforwardK > 0.0 && speedValid && speed > 60.0)
                    {
                        if (previousTrimFeedforwardSpeed is double previousSpeed)
                            trimBase += feedforwardK * (1.0 / (speed * speed) - 1.0 / (previousSpeed * previousSpeed)) * Math.PI / 180.0;
                        previousTrimFeedforwardSpeed = speed;
                    }
                    else
                        previousTrimFeedforwardSpeed = null;
                    double nextPitchTrim = Math.Clamp(
                        AltitudeHold.CalculatePitchTrim(vs, vsChange, trimBase, upLimit,
                            altitudeValid ? altitude : 0.0, ALTControlEnabled ? localTargetAltDeg : null,
                            climbProtectionRequired ? speed : null, climbProtectionRequired ? climbSpeed : null,
                            AircraftProfile.Active.PitchTrimGainScale(speedValid ? speed : 0.0),
                            AircraftProfile.Active.AltitudeLeadSeconds,
                            AircraftProfile.Active.PitchTrimRateDamping,
                            AircraftProfile.Active.PitchTrimFineGain,
                            AircraftProfile.Active.PitchTrimFarGain,
                            AircraftProfile.Active.PitchTrimNearAltitudeFeet,
                            AircraftProfile.Active.PitchTrimFarAltitudeFeet,
                            AircraftProfile.Active.AltitudeCounterVerticalSpeedFeetPerMinute,
                            AircraftProfile.Active.AltitudeMaxVerticalSpeedFeetPerMinute),
                        -Math.Min(Math.Abs(downLimit), AircraftProfile.Active.PitchTrimMinimumDegrees < 0.0
                            ? -AircraftProfile.Active.PitchTrimMinimumDegrees * Math.PI / 180.0 : double.MaxValue), upLimit);
                    double axisFullScale = AircraftProfile.Active.PitchTrimAxisFullScaleRadians;
                    if (axisFullScale > 0.0)
                    {
                        int trimAxis = (int)Math.Round(Math.Clamp(nextPitchTrim / axisFullScale, -1.0, 1.0) * 16383.0);
                        simconnect.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, EVENT_IDS.AXIS_ELEV_TRIM_SET,
                            unchecked((uint)trimAxis), DummyGroup.Group0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                    }
                    else
                        simconnect.SetDataOnSimObject(WriteDefinitionId.PitchTrim,
                            SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, nextPitchTrim);
                    pitchTrimRadians = nextPitchTrim;
                }
                else
                {
                    pitchTrimInitialized = false;
                    previousVerticalSpeed = null;
                    previousTrimFeedforwardSpeed = null;
                }

                if (autoThrottleEnabled && speedValid && double.IsFinite(speedChange) && weightValid && altitudeValid &&
                    (!ALTControlEnabled || double.IsFinite(localTargetAltDeg)) &&
                    designCruiseSpeed != null && TryGetFiniteValue(designCruiseSpeed, out double cruiseSpeed) && cruiseSpeed > 0.0 &&
                    engineCount != null && TryGetFiniteValue(engineCount, out double engines) &&
                    engines >= 1.0 && engines <= 4.0 && engines == Math.Truncate(engines) &&
                    engineThrottlePositions != null && engineThrottlePositions.Count >= (int)engines)
                {
                    double[] throttles = new double[(int)engines];
                    bool throttlesValid = true;
                    for (int engine = 0; engine < throttles.Length; engine++)
                    {
                        if (!TryGetFiniteValue(engineThrottlePositions[engine], out throttles[engine]) ||
                            throttles[engine] < 0.0 || throttles[engine] > 105.0)
                            throttlesValid = false;
                    }
                    if (throttlesValid)
                    {
                        double throttleTargetSpeed = AircraftProfile.Active.LimitSpeedTarget(
                            AutoThrottleTargetOverrideKnots is > 0.0 ? AutoThrottleTargetOverrideKnots.Value :
                            AircraftProfile.Active.AutoThrottleTargetKnots > 0.0
                                ? AircraftProfile.Active.AutoThrottleTargetKnots : cruiseSpeed);
                        double? fixedThrust = AutoThrottleTargetOverrideKnots is > 0.0
                            ? null : FixedManeuverThrustPercent(altitude, speed, throttleTargetSpeed);
                        long nowTicks = Environment.TickCount64;
                        AircraftProfile throttleProfile = AircraftProfile.Active;
                        double throttleDt = thrustManeuverTicks == 0 ? 0.0 : Math.Min(1000L, nowTicks - thrustManeuverTicks) / 1000.0;
                        double fixedMaxDelta = throttleDt * throttleProfile.AutoThrottleFixedSlewPercentPerSecond;
                        thrustManeuverTicks = nowTicks;
                        // Glatte Regelung: Totzone um die Sollgeschwindigkeit, dort bleibt der Schub unverändert; außerhalb steigt er
                        // proportional zur Abweichung der gefilterten IAS mit begrenzter Rate. Der Filter unterdrückt die Phugoide.
                        bool smoothThrottle = throttleProfile.AutoThrottleIntegralGain > 0.0 && AutoThrottleTargetOverrideKnots is not > 0.0;
                        double smoothDelta = 0.0;
                        double smoothDesired = 0.0;
                        if (smoothThrottle)
                        {
                            filteredSpeed = filteredSpeedValid
                                ? filteredSpeed + (speed - filteredSpeed) * throttleDt / (throttleProfile.AutoThrottleSpeedFilterSeconds + throttleDt)
                                : speed;
                            filteredSpeedValid = true;
                            if (verticalSpeedValid)
                            {
                                filteredVerticalSpeed = filteredVerticalSpeedValid
                                    ? filteredVerticalSpeed + (vs - filteredVerticalSpeed) * throttleDt / (VerticalSpeedFilterSeconds + throttleDt)
                                    : vs;
                                filteredVerticalSpeedValid = true;
                            }
                            double speedError = throttleTargetSpeed - filteredSpeed;
                            double excess = Math.Abs(speedError) - throttleProfile.AutoThrottleDeadbandKnots;
                            if (excess > 0.0)
                                smoothDelta = Math.Sign(speedError) * Math.Min(throttleProfile.AutoThrottleIntegralGain * excess,
                                    throttleProfile.AutoThrottleMaxSlewPercentPerSecond) * throttleDt;
                            // Schub = Basis + Vorsteuerung*VS; die Basis wird im festen Schub so nachgeführt, dass der Schub am Ende stetig bleibt.
                            double feedforwardVs = filteredVerticalSpeed;
                            // Sinken unter der Sollhöhe (bzw. Steigen darüber) darf den Schub nicht weiter in die falsche Richtung ziehen.
                            if (throttleProfile.AutoThrottleFeedforwardOnlyTowardTarget && ALTControlEnabled &&
                                Math.Sign(localTargetAltDeg - altitude) * Math.Sign(feedforwardVs) < 0)
                                feedforwardVs = 0.0;
                            double feedforward = filteredVerticalSpeedValid
                                ? feedforwardVs * (feedforwardVs < 0.0 && throttleProfile.AutoThrottleVerticalSpeedFeedforwardDescent > 0.0
                                    ? throttleProfile.AutoThrottleVerticalSpeedFeedforwardDescent : throttleProfile.AutoThrottleVerticalSpeedFeedforward)
                                : 0.0;
                            if (!smoothBaseValid)
                            {
                                smoothBase = throttles[0] - feedforward;
                                smoothBaseValid = true;
                            }
                            smoothBase = fixedThrust.HasValue ? fixedThrust.Value - feedforward : Math.Clamp(smoothBase + smoothDelta, throttleProfile.AutoThrottleBaseMinimumPercent, throttleProfile.AutoThrottleBaseMaximumPercent);
                            smoothDesired = smoothBase + feedforward;
                        }
                        double[] changes = CalculateThrottleChanges(speed, speedChange,
                            throttleTargetSpeed,
                            weightPounds,
                            altitude, ALTControlEnabled ? localTargetAltDeg : null,
                            AircraftProfile.Active.AutoThrottleStepScale,
                            AutoThrottleTargetOverrideKnots is > 0.0 ? 2.0 : AircraftProfile.Active.AutoThrottleDeadbandKnots);
                        // Beim AutoLand-Ausrichten (Override) gilt die Landeschubgrenze des Profils, damit der Jet abbremst.
                        double minimumThrottle = AutoThrottleTargetOverrideKnots is > 0.0
                            ? AircraftProfile.Active.LandingMinimumThrottlePercent : 25.0;
                        if (smoothThrottle && throttleProfile.AutoThrottleFixedDescentPercent > 0.0)
                            minimumThrottle = Math.Min(minimumThrottle, throttleProfile.AutoThrottleFixedDescentPercent);
                        // Beim Ausrichten mit deutlich zu hoher Fahrt sofort auf die Schubgrenze zurück (kleinster Kurvenradius).
                        bool immediateIdle = AutoThrottleTargetOverrideKnots is > 0.0 &&
                            speed - AutoThrottleTargetOverrideKnots.Value > AlignmentImmediateIdleExcessKnots;
                        // VNE/VMO aus der V-Speeds-Tabelle: oberhalb VNE-5 kt Schub auf Leerlauf, unabhängig vom Sollwert.
                        bool overspeed = AircraftProfile.Active.IsOverspeed(speed);
                        for (int engine = 0; engine < throttles.Length; engine++)
                        {
                            double throttle = throttles[engine];
                            // Der Messwert folgt der Vorgabe nur ungenau (Hebelverstärkung); mit eigener Vorgabe gibt es keine Rückkopplung.
                            if (smoothThrottle && thrustCommand[engine] is double lastCommand && Math.Abs(lastCommand - throttle) <= 6.0)
                                throttle = lastCommand;
                            if (overspeed)
                            {
                                throttle = 0.0;
                            }
                            else if (immediateIdle)
                            {
                                throttle = minimumThrottle;
                            }
                            else if (fixedThrust.HasValue)
                            {
                                throttle += Math.Clamp(fixedThrust.Value - throttle, -fixedMaxDelta, fixedMaxDelta);
                            }
                            else if (smoothThrottle)
                            {
                                throttle = Math.Clamp(throttle + Math.Clamp(smoothDesired - throttle, -fixedMaxDelta, fixedMaxDelta),
                                    minimumThrottle, 100.0);
                            }
                            else
                            {
                                foreach (double change in changes)
                                {
                                    if ((change < 0.0 && throttle > minimumThrottle) || (change > 0.0 && throttle < 100.0))
                                        throttle = Math.Clamp(throttle + change, minimumThrottle, 100.0);
                                }
                            }
                            bool throttleChanged = throttle != throttles[engine];
                            if (smoothThrottle)
                            {
                                // Unveränderte eigene Vorgabe nicht erneut senden.
                                throttleChanged = throttle != throttles[engine] && thrustCommand[engine] != throttle;
                                thrustCommand[engine] = throttle;
                            }
                            if (throttleChanged)
                            {
                                if (ThrottleOutput.UsesEvents)
                                    ThrottleOutput.SendEvent(simconnect, engine, throttle);
                                else
                                    simconnect.SetDataOnSimObject((WriteDefinitionId)(10101 + engine),
                                        SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, throttle);
                            }
                        }
                    }
                }
                else
                {
                    previousIndicatedAirspeed = null;
                    ResetSmoothThrottleState();
                }
            }
            catch (COMException ex)
            {
                ResetCruiseControlState();
                Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Exception in ProcessCurrentValues: {ex}");
            }
        }   
    }

    /// <summary>HDG-Regelung mit begrenzter Bank und Rollratendämpfung; unabhängig von SimConnect.</summary>
    public sealed class HeadingTurnController
    {
        public const double DefaultMaximumBankDegrees = 20.0;

        private HeadingBankState bankState = new();
        private HeadingHoldState holdState = new();
        private double? previousHoldTarget;

        /// <summary>Aktuelle Grenze des Querruderbefehls in SimConnect-Achseinheiten.</summary>
        public double MaximumDeflection { get; private set; }

        /// <summary>Zuletzt berechnete Solldrehrate in Grad pro Sekunde, rechts positiv.</summary>
        public double TargetTurnRate { get; private set; }

        /// <summary>Sollbank in Grad, links positiv; auf +/-20 Grad begrenzt.</summary>
        public double TargetBankDegrees { get; private set; }

        /// <summary>Verwirft die flugzeugabhängige Anpassung bei Modus- oder Flugzeugwechsel.</summary>
        public void Reset()
        {
            bankState = new();
            holdState = new();
            previousHoldTarget = null;
            MaximumDeflection = 0.0;
            TargetTurnRate = 0.0;
            TargetBankDegrees = 0.0;
        }

        /// <summary>
        /// Berechnet AILERON_SET: negativer Befehl dreht rechts, positive Drehrate bedeutet rechts.
        /// Gewicht in kg, Flügelfläche in Quadratfuß, Geschwindigkeiten in Knoten, Kurse in Grad.
        /// turnRateDegreesPerSecond ist die zeitgestützte Kursänderung, nicht TURN INDICATOR RATE.
        /// Bank und Rollrate sind links positiv; ihre Standardwerte beschreiben waagerechten Flug.
        /// Die IAS dient nur zur konservativen Sollbank-Vorsteuerung, nicht als TAS-Messung.
        /// Ungültige Eingaben verändern den Zustand nicht.
        /// </summary>
        public int Calculate(double currentHeadingDegrees, double targetHeadingDegrees,
            double turnRateDegreesPerSecond, double speedKnots, double stallSpeedKnots,
            double cruiseSpeedKnots, double weightKg, double wingAreaSquareFeet,
            bool isAcrobatic, double elapsedSeconds = 0.5,
            double bankDegrees = 0.0, double rollRateDegreesPerSecond = 0.0,
            double maximumBankDegrees = DefaultMaximumBankDegrees)
        {
            RequireFinite(maximumBankDegrees, nameof(maximumBankDegrees));
            RequireFinite(currentHeadingDegrees, nameof(currentHeadingDegrees));
            RequireFinite(targetHeadingDegrees, nameof(targetHeadingDegrees));
            RequireFinite(turnRateDegreesPerSecond, nameof(turnRateDegreesPerSecond));
            RequireFinite(speedKnots, nameof(speedKnots));
            ArgumentOutOfRangeException.ThrowIfNegative(speedKnots);
            RequirePositive(stallSpeedKnots, nameof(stallSpeedKnots));
            RequirePositive(cruiseSpeedKnots, nameof(cruiseSpeedKnots));
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(cruiseSpeedKnots, stallSpeedKnots);
            RequirePositive(weightKg, nameof(weightKg));
            RequirePositive(wingAreaSquareFeet, nameof(wingAreaSquareFeet));
            RequirePositive(elapsedSeconds, nameof(elapsedSeconds));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(elapsedSeconds, 2.0);
            RequireFinite(bankDegrees, nameof(bankDegrees));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(Math.Abs(bankDegrees), 90.0, nameof(bankDegrees));
            RequireFinite(rollRateDegreesPerSecond, nameof(rollRateDegreesPerSecond));
            double wingLoading = weightKg * 2.2046226218487757 / wingAreaSquareFeet;
            RequirePositive(wingLoading, nameof(weightKg));

            bool ultralight = wingLoading < 5.0;
            bool twitchy = isAcrobatic || ultralight;
            // Keine Aufschaukelung der Stellverstärkung bei langsamer/falsch gerichteter Anzeige.
            // Die frühere Grenze konnte dabei bis auf 8192 Achseinheiten anwachsen.
            MaximumDeflection = twitchy ? 300.0 : AutoPilot.FlightMath.ConstrainMap(
                wingLoading, 4.0, 20.0, 600.0, 1500.0);
            double speedFactor = AutoPilot.FlightMath.ConstrainMap(
                speedKnots, stallSpeedKnots, cruiseSpeedKnots, 0.5, 1.0);
            double headingDiff = AutoPilot.FlightMath.GetCompassDiff(currentHeadingDegrees,
                targetHeadingDegrees) * speedFactor;
            double bankLimit = Math.Clamp(maximumBankDegrees, DefaultMaximumBankDegrees, HeadingBankController.AbsoluteMaximumBankDegrees);
            double maxTurnRate = ultralight ? 1.0 : 3.0;
            // Bei erhöhter Bankgrenze muss auch die Solldrehrate die Standardrate dieser Bank erreichen dürfen.
            if (!ultralight && bankLimit > DefaultMaximumBankDegrees)
                maxTurnRate = Math.Max(maxTurnRate, 9.80665 * Math.Tan(bankLimit * Math.PI / 180.0) /
                    (Math.Max(speedKnots, stallSpeedKnots) * 0.5144444444444445) * 180.0 / Math.PI);
            // 10 s statt 30 s: bewegliche Sollkurse nicht mit fast waagerechten Flügeln verfolgen.
            // Vorhalt aus echter HDG-Änderung bleibt erhalten; die Sollbank begrenzt zusätzlich.
            // Außenschleife: effektive Zeitkonstante 5 s * (1 + 0,6) = 8 s statt 15 s; die Drehratenrückführung
            // leitet das Ausrollen bei ca. 9 Grad Restfehler (3 Grad/s) ein.
            double anticipatedTurnRate = headingDiff / 5.0 - 0.6 * turnRateDegreesPerSecond;
            // Jede echte Solländerung verwirft den gelernten Kursvorhalt; Wrap 0/360 bleibt gleich.
            if (!previousHoldTarget.HasValue ||
                Math.Abs(AutoPilot.FlightMath.GetCompassDiff(previousHoldTarget.Value, targetHeadingDegrees)) > 1e-6)
                holdState = new();
            previousHoldTarget = targetHeadingDegrees;
            HeadingHoldOutput holdOutput = HeadingHoldController.Update(holdState,
                new(headingDiff, elapsedSeconds, anticipatedTurnRate, maxTurnRate));
            HeadingHoldState nextHoldState = holdOutput.State;
            TargetTurnRate = holdOutput.TurnRate;

            // Querruder steuert die Rollbewegung, nicht unmittelbar die Kursdrehrate.
            // Bankrückführung verhindert weiteres Einrollen bei bereits ausreichender Bank.
            TargetBankDegrees = Math.Clamp(-Math.Atan(speedKnots * 0.5144444444444445 *
                (TargetTurnRate * Math.PI / 180.0) / 9.80665) * 180.0 / Math.PI, -bankLimit, bankLimit);
            HeadingBankOutput bankOutput = HeadingBankController.Update(bankState,
                new(TargetBankDegrees, bankDegrees, rollRateDegreesPerSecond, elapsedSeconds,
                    MaximumBankDegrees: bankLimit));
            // Kein äußeres Auflaufen bei Bank-/Achsenbegrenzung. Gegenläufiger Abbau bleibt erlaubt.
            bool blocked = Math.Abs(bankOutput.NormalizedCommand) >= 1 ||
                Math.Abs(TargetBankDegrees) >= bankLimit || Math.Abs(bankDegrees) >= bankLimit;
            if (!blocked || (nextHoldState.IntegralRate - holdState.IntegralRate) * holdState.IntegralRate < 0)
                holdState = nextHoldState;
            bankState = bankOutput.State;
            int command = (int)(MaximumDeflection * bankOutput.NormalizedCommand);
            return command;
        }

        private static void RequireFinite(double value, string parameterName)
        {
            if (!double.IsFinite(value))
                throw new ArgumentOutOfRangeException(parameterName);
        }

        private static void RequirePositive(double value, string parameterName)
        {
            RequireFinite(value, parameterName);
            if (value <= 0.0)
                throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    /// <summary>Äußerer Kursausgleich in Grad/s, unabhängig vom Bank-I-Anteil.</summary>
    public sealed record HeadingHoldState(double IntegralRate = 0);
    public sealed record HeadingHoldInput(double ErrorDegrees, double ElapsedSeconds,
        double BaseTurnRate, double MaximumTurnRate, bool CorrectionBlocked = false);
    public sealed record HeadingHoldOutput(HeadingHoldState State, double TurnRate);

    /// <summary>Reiner Restfehlerausgleich. Vorläufige lokale Auslegung, kein identifiziertes Optimum.</summary>
    public static class HeadingHoldController
    {
        public const double IntegralGain = 0.003; // 1/s²: zur P-Verstärkung 0.1/s ergibt sich Ti≈33,3 s.
        public const double MaximumIntegralRate = 0.15; // Grad/s, begrenzt den gespeicherten Vorhalt.
        public const double CaptureErrorDegrees = 2.0; // Nur nahe am Ziel lernen, nicht im großen Kurswechsel.

        public static HeadingHoldOutput Update(HeadingHoldState state, HeadingHoldInput input)
        {
            ArgumentNullException.ThrowIfNull(state);
            ArgumentNullException.ThrowIfNull(input);
            if (!double.IsFinite(state.IntegralRate) || Math.Abs(state.IntegralRate) > MaximumIntegralRate ||
                !double.IsFinite(input.ErrorDegrees) || !double.IsFinite(input.BaseTurnRate) ||
                !double.IsFinite(input.ElapsedSeconds) || input.ElapsedSeconds <= 0 || input.ElapsedSeconds > 2 ||
                !double.IsFinite(input.MaximumTurnRate) || input.MaximumTurnRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(input));
            double delta = Math.Abs(input.ErrorDegrees) <= CaptureErrorDegrees
                ? IntegralGain * input.ErrorDegrees * input.ElapsedSeconds : 0;
            double integral = Math.Clamp(state.IntegralRate + delta, -MaximumIntegralRate, MaximumIntegralRate);
            double requested = input.BaseTurnRate + integral;
            bool unwinds = delta * state.IntegralRate < 0;
            if ((input.CorrectionBlocked && !unwinds) ||
                (requested > input.MaximumTurnRate && delta > 0) ||
                (requested < -input.MaximumTurnRate && delta < 0))
                integral = state.IntegralRate;
            return new(new(integral), Math.Clamp(input.BaseTurnRate + integral,
                -input.MaximumTurnRate, input.MaximumTurnRate));
        }
    }

    /// <summary>Persistenter, normierter Stellanteil; eine neue Instanz verwirft den Ausgleich.</summary>
    public sealed record HeadingBankState(double IntegralCommand = 0.0);

    /// <summary>Bank links positiv, Zeit in Sekunden; Gain ist eine vorläufige lokale Auslegung.</summary>
    public sealed record HeadingBankInput(double TargetBankDegrees, double BankDegrees,
        double RollRateDegreesPerSecond, double ElapsedSeconds, double IntegralGain = 0.02,
        double MaximumBankDegrees = 20.0);

    public sealed record HeadingBankOutput(HeadingBankState State, double NormalizedCommand);

    /// <summary>Reiner Bank-PI-/Rollratenschritt ohne Simulatorzugriff.</summary>
    public static class HeadingBankController
    {
        public const double AbsoluteMaximumBankDegrees = 35.0;

        public static HeadingBankOutput Update(HeadingBankState state, HeadingBankInput input)
        {
            ArgumentNullException.ThrowIfNull(state);
            ArgumentNullException.ThrowIfNull(input);
            if (!double.IsFinite(state.IntegralCommand) || Math.Abs(state.IntegralCommand) > 1 ||
                !double.IsFinite(input.MaximumBankDegrees) || input.MaximumBankDegrees < 20 || input.MaximumBankDegrees > AbsoluteMaximumBankDegrees ||
                !double.IsFinite(input.TargetBankDegrees) || Math.Abs(input.TargetBankDegrees) > input.MaximumBankDegrees ||
                !double.IsFinite(input.BankDegrees) || Math.Abs(input.BankDegrees) >= 90 ||
                !double.IsFinite(input.RollRateDegreesPerSecond) ||
                !double.IsFinite(input.ElapsedSeconds) || input.ElapsedSeconds <= 0 || input.ElapsedSeconds > 2 ||
                !double.IsFinite(input.IntegralGain) || input.IntegralGain < 0 || input.IntegralGain > 0.1)
                throw new ArgumentOutOfRangeException(nameof(input));

            double error = input.TargetBankDegrees - input.BankDegrees;
            double proportional = (error - 2 * input.RollRateDegreesPerSecond) / 10;
            double delta = input.IntegralGain * error * input.ElapsedSeconds;
            // Lokale Stellgrenzen entsprechen dem bestehenden normierten Achsenbereich.
            double integral = Math.Clamp(state.IntegralCommand + delta, -1, 1);
            double requested = proportional + integral;
            // Nicht weiter in eine aktive Begrenzung integrieren; Entsättigung bleibt möglich.
            bool pushesLimit = (requested > 1 && delta > 0) || (requested < -1 && delta < 0) ||
                (input.BankDegrees >= input.MaximumBankDegrees && requested > 0 && delta > 0) ||
                (input.BankDegrees <= -input.MaximumBankDegrees && requested < 0 && delta < 0);
            if (pushesLimit)
                integral = state.IntegralCommand;

            double command = Math.Clamp(proportional + integral, -1, 1);
            if (input.BankDegrees >= input.MaximumBankDegrees) command = Math.Min(command, 0);
            if (input.BankDegrees <= -input.MaximumBankDegrees) command = Math.Max(command, 0);
            return new(new(integral), command);
        }
    }
}
