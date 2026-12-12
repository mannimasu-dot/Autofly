namespace AutoFly;

/// <summary>
/// Sperre der Bedienelemente, solange eine Automatikfunktion läuft (Auto-Höhe, Auto-Start oder Auto-Landung):
/// Alle anderen Elemente der unteren Toolleiste sowie die Wegpunkt-Schaltflächen und die Wegpunktbearbeitung in der Karte
/// sind gesperrt, nur die Schaltfläche der laufenden Funktion bleibt bedienbar (zum Beenden). Bei Auto-Höhe bleibt zusätzlich
/// die Kurseingabe (Zielkurs-Feld und Übernahme des aktuellen Kurses) bedienbar, weil Auto-Höhe nur die Höhe führt.
/// Auto-Start ist außerdem nur bedienbar, solange das Flugzeug am Boden steht; der AP dagegen nur, solange es nicht am Boden steht
/// (ein eingeschalteter AP bleibt zum Ausschalten bedienbar).
/// Folgen, löschen, zurücksetzen und sichern sind nur bedienbar, wenn Wegpunkte in der Karte vorhanden sind.
/// Während „folgen“ läuft, sind Zielhöhe, Zielkurs (Felder und Übernahme-Tasten) sowie laden, löschen und zurücksetzen gesperrt.
/// </summary>
public partial class AutoflyMain
{
    private enum OperationOwner { None, AutoElevation, Autostart, AutoLand }

    private bool waypointLoadInProgress;    // Die Lade-Schaltfläche ist während des Ladens einer Wegpunktdatei gesperrt.

    // Autostart und Auto-Landung beenden Auto-Höhe beim Start, deshalb haben sie bei der Zuordnung Vorrang.
    private OperationOwner CurrentOperationOwner =>
        IsAutostartActive ? OperationOwner.Autostart :
        autoLandState.Phase != AutoLandPhase.Inactive ? OperationOwner.AutoLand :
        terrainFollow.Enabled ? OperationOwner.AutoElevation :
        OperationOwner.None;

    private bool OperationLocked => CurrentOperationOwner != OperationOwner.None;

    private const double GroundHeightFeet = 15.0;    // Ab dieser Höhe über Grund gilt das Flugzeug nicht mehr als am Boden, auch wenn SIM ON GROUND veraltet ist.

    // Am Boden: SIM ON GROUND = 1, ersatzweise geringe Höhe über Grund (wird jedes Bild geliefert); ohne beide Werte unbekannt = nicht am Boden.
    private static bool AircraftOnGround =>
        (TryGetWaypointTelemetry(Flight_Data.SIM_ON_GROUND.Value, out double onGround) && onGround == 1.0) ||
        (TryGetWaypointTelemetry(Flight_Data.PLANE_ALT_ABOVE_GROUND.Value, out double height) && height <= GroundHeightFeet);

    // Untere Toolleiste (ohne Beschriftungen) und Wegpunkt-Schaltflächen.
    private ToolStripItem[] OperationItems =>
    [
        tsbAP, tstbAltitude, GetCurrALT, tsbALT, tstbHeading, GetCurrHDG, tsbHDG, tstbSpeed, GetCurrIAS, tsbAutoThrottle,
        TsbAutoElevation, tsbTakeOff, tsbAutoland,
        TsbFollow, tsbClear, tsbReset, tsbSave, TsbLoad
    ];

    private System.Windows.Forms.Timer? operationLockTimer;

    /// <summary>Gleicht die Sperren alle 500 ms ab, unabhängig von Simulatorverbindung und Autopilot-Zeitgeber.</summary>
    private void InitializeOperationLock()
    {
        components ??= new System.ComponentModel.Container();
        operationLockTimer = new System.Windows.Forms.Timer(components) { Interval = 500 };
        operationLockTimer.Tick += (_, _) => ApplyOperationLock();
        operationLockTimer.Start();
        ApplyOperationLock();
    }

    /// <summary>Setzt die Bedienbarkeit aller betroffenen Elemente nach der laufenden Automatikfunktion und den Betriebsbedingungen; nur im UI-Thread aufrufen.</summary>
    private void ApplyOperationLock()
    {
        if (IsDisposed || Disposing)
            return;
        OperationOwner owner = CurrentOperationOwner;
        bool hasWaypoints = waypointManager.GetWaypoints().Count > 0;
        // Ohne Simulatorverbindung oder Autopilot und während des Versetzens tun die Funktionstasten nichts.
        bool ready = simconnect != null && autopilot != null && !relocationInProgress && !relocationControlsSuspended;
        bool onGround = AircraftOnGround;
        ToolStripItem? own = owner switch
        {
            OperationOwner.AutoElevation => TsbAutoElevation,
            OperationOwner.Autostart => tsbTakeOff,
            OperationOwner.AutoLand => tsbAutoland,
            _ => null
        };
        foreach (ToolStripItem item in OperationItems)
        {
            bool allowed = owner == OperationOwner.None || ReferenceEquals(item, own) ||
                (owner == OperationOwner.AutoElevation && (ReferenceEquals(item, tstbHeading) || ReferenceEquals(item, GetCurrHDG)));
            if (owner == OperationOwner.None)
            {
                // Funktionstasten brauchen Verbindung und Autopilot; ein laufendes Folgen lässt sich immer beenden.
                bool needsConnection = ReferenceEquals(item, tsbAP) || ReferenceEquals(item, tsbALT) || ReferenceEquals(item, tsbHDG) ||
                    ReferenceEquals(item, tsbAutoThrottle) || ReferenceEquals(item, TsbAutoElevation) ||
                    ReferenceEquals(item, tsbTakeOff) || ReferenceEquals(item, tsbAutoland) ||
                    (ReferenceEquals(item, TsbFollow) && !_isWayPointFollow);
                if (needsConnection && !ready)
                    allowed = false;
                // Auto-Start nur am Boden; während der Bodenprüfung bleibt die Taste zum Abbrechen bedienbar.
                if (ReferenceEquals(item, tsbTakeOff) && !autostartGroundProbePending && !onGround)
                    allowed = false;
                // Auto-Höhe, Auto-Landung und Folgen nur im Flug (sie schalten den AP ein bzw. brauchen Flugdaten);
                // ein laufendes Folgen lässt sich am Boden noch beenden.
                if (onGround && (ReferenceEquals(item, TsbAutoElevation) || ReferenceEquals(item, tsbAutoland) ||
                    (ReferenceEquals(item, TsbFollow) && !_isWayPointFollow)))
                    allowed = false;
                // AP am Boden nicht einschaltbar; ein noch eingeschalteter AP bleibt zum Ausschalten bedienbar.
                if (ReferenceEquals(item, tsbAP) && !_isLocalAutopilotActive && onGround)
                    allowed = false;
            }
            if (ReferenceEquals(item, TsbLoad) && waypointLoadInProgress)
                allowed = false;
            // Während „folgen“ läuft, führt die Route Zielhöhe und Zielkurs (überschreibt Feld und Übernahme) und lässt sich
            // nicht laden, löschen oder zurücksetzen; zuerst „folgen“ beenden.
            if (_isWayPointFollow && (ReferenceEquals(item, tstbAltitude) || ReferenceEquals(item, GetCurrALT) ||
                ReferenceEquals(item, tstbHeading) || ReferenceEquals(item, GetCurrHDG) ||
                ReferenceEquals(item, TsbLoad) || ReferenceEquals(item, tsbClear) || ReferenceEquals(item, tsbReset)))
                allowed = false;
            // Folgen (zum Einschalten), löschen, zurücksetzen und sichern ergeben nur mit Wegpunkten in der Karte einen Sinn.
            if (!hasWaypoints && (ReferenceEquals(item, TsbFollow) || ReferenceEquals(item, tsbClear) ||
                ReferenceEquals(item, tsbReset) || ReferenceEquals(item, tsbSave)))
                allowed = false;
            if (item.Enabled != allowed)
                item.Enabled = allowed;
        }
    }
}
