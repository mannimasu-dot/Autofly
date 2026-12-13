# AutoFly Standard-Flugtest (siehe Testvorschrift.md). Nur ASCII, damit Windows PowerShell 5.1 die Datei korrekt liest.
# Auto-Start (A) -> Abnahmeflug Autopilot (B) -> Wegpunktfolge (C) -> Harz -> EDDV im selben Flug.
# Wiederholung ab einer Phase (z.B. nach Absturz bei der Landung): -Ab Landung  (Flugzeug wird fliegend in den Zustand
# zu Beginn dieser Phase versetzt, Zustand aus dem Referenzprotokoll; ohne -Referenz wird das neueste passende Protokoll genommen).
param(
	[ValidateSet('Start', 'Manoever', 'Fuenfeck', 'Gelaende', 'Landung')][string]$Ab = 'Start',
	[ValidateSet('Start', 'Manoever', 'Fuenfeck', 'Gelaende', 'Landung')][string]$Bis = 'Landung',
	[string]$Schritte = '1,2,3,4,5,6',
	[string]$Hoehen = '',
	[string[]]$Manoever = @(),
	[string]$Profil = '',
	[switch]$InterneSimulation,
	[switch]$NurInterneSimulation,
	[string[]]$SimulationsKalibrierung = @(),
	[string]$SimulationsVergleich = '',
	[string]$Referenz = '',
	[ValidateRange(1, 100)][int]$ResumeManoeuvreNumber,
	[string]$Zusatz = '',
	[switch]$SkipBuild,
	[switch]$OhneFuenfeck,
	[switch]$OhneGelaende,
	[switch]$Grossflugzeug,
	[switch]$ClickAutoThrottle,
	[switch]$RequireStartGearUp,
	[switch]$AskBeforeAbort,
	[ValidateRange(500, 15000)][int]$StartAltitudeFeet,
	[double]$Trim = 3.0,
	[double]$Flaps = -1,
	[ValidateRange(60, 3600)][int]$TerrainSeconds = 420,
	[double]$TerrainHeading = 90,
	# Kurs nach Ablauf der Auto-Hoehe-Zeit (Testvorschrift D): der Autopilot dreht darauf und haelt die letzte Hoehe.
	[double]$TerrainEndHeading = 300,
	[double]$TerrainLat = 51.810,
	[double]$TerrainLon = 10.237,
	# Auto-Hoehe D): Starthoehe fuer Versetzen und Autopilot = Gelaendehoehe Bad Grund + Bodenabstand (leer = berechnet; Gelaende 1234 ft laut Simulator, gemessen in d_lauf3).
	[double]$TerrainStartAltFeet = [double]::NaN,
	[double]$TerrainGroundFeet = 1234,
	[double]$TerrainClearanceFeet = 1000,
	# Auto-Hoehe D): IAS beim Versetzen und im Autopilot (leer = Vy des Typs, bestClimbSpeedKnots) und Schubhebel beim Versetzen (Horizontalflug bei Vy).
	[double]$TerrainIas = [double]::NaN,
	[double]$TerrainStartThrottle = 60,
	[double]$MinRunwayMeters = 1000,
	[double]$SideMeters = 4000,
	[ValidateRange(1, 86400)][int]$RouteTimeoutSeconds = 600,
	[ValidateRange(20, 300)][int]$ManoeuvreHoldSeconds = 20,
	[double]$ResumeMinAltFeet = 3000,
	[double]$FirstPointMeters = 4000,
	[int]$LandingTimeoutSeconds = 1500,
	[string]$LandingIcao = 'EDDV',
	[double]$LandingStartLat = [double]::NaN,
	[double]$LandingStartLon = [double]::NaN,
	[double]$LandingStartAltFeet = [double]::NaN,
	[double]$LandingStartHeading = [double]::NaN,
	[double]$LandingStartIas = [double]::NaN,
	[double]$LandingPrepHeadingMag = [double]::NaN,
	# Landung ohne Versatz: AutoLand waehlt den naechsten passenden Flughafen (Bahn >= MinRunwayMeters, Abstand >= LandingMinDistanceNm).
	[switch]$LandingNoMove,
	[double]$LandingMinDistanceNm = [double]::NaN,
	[double]$LandingStartThrottle = [double]::NaN,
	[double]$LandingStartTrim = [double]::NaN,
	[switch]$LandingStabilizeAfterMove,
	# Teiltest F (Durchstarten): Normaler Landeanflug (-Ab Landung -LandingStabilizeAfterMove); kurz vor P3 wird das Flugzeug um DurchstartenUeberSollFeet angehoben (nur Position, Konfiguration bleibt).
	# Danach wird geprueft, dass AutoFly durchstartet, auf die Zielhoehe (Klein 2000 ft, Gross 3000 ft ueber Bahn) steigt und dort 20 s haelt.
	[switch]$Durchstarten,
	[double]$DurchstartenUeberSollFeet = 450,
	[double]$DurchstartenAbstandP3Meters = 450,
	[int]$DurchstartenTimeoutSeconds = 420,
	[int]$LogSeconds = 6000,
	# Abnahmeflug B: IAS-Ziel statt der Reisegeschwindigkeit des Typs (aircraft-speeds.json).
	[double]$AbnahmeIas = [double]::NaN,
	# Nach dem Lauf in der Luft: AutoFly laeuft weiter und das Flugzeug fliegt weiter (kein Beenden, kein Reset); die Aufzeichnung endet trotzdem.
	# Gilt immer bei Teillaeufen (-Bis vor Landung), solange der Test Auto-Landung noch fehlt; sonst nur mit diesem Schalter.
	[switch]$WeiterFliegen
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$repo = Split-Path -Parent $here
$inv = [Globalization.CultureInfo]::InvariantCulture
$order = @('Start', 'Manoever', 'Fuenfeck', 'Gelaende', 'Landung')
$abIdx = [Array]::IndexOf($order, $Ab)
$bisIdx = [Array]::IndexOf($order, $Bis)
if ($OhneGelaende -and ($Ab -eq 'Gelaende' -or $Bis -eq 'Gelaende')) { throw 'OhneGelaende ist mit Ab/Bis Gelaende nicht vereinbar.' }
if ($OhneFuenfeck -and ($Ab -eq 'Fuenfeck' -or $Bis -eq 'Fuenfeck')) { throw 'OhneFuenfeck ist mit Ab/Bis Fuenfeck nicht vereinbar.' }
$stepList = @($Schritte -split '[,; ]+' | Where-Object { $_ } | ForEach-Object { [int]$_ })
$customSteps = @()
# Abnahmeflug nach Testvorschrift B: Standard, solange keine eigenen Manoever (-Manoever, -Hoehen, -Schritte) verlangt sind.
# Die Phasen Gelaende und Landung folgen erst nach Anbindung an den neuen Autopiloten (Standard fuer -Bis: Fuenfeck = Wegpunktfolge C).
$useB = ($Manoever.Count -eq 0) -and (-not $Hoehen) -and (-not $PSBoundParameters.ContainsKey('Schritte'))
if ($useB -and -not $PSBoundParameters.ContainsKey('Bis')) { $Bis = 'Fuenfeck'; $bisIdx = 2 }
if ($Manoever.Count -gt 0) {
	if ($Hoehen) { throw 'Manoever und Hoehen sind nicht kombinierbar.' }
	$customSteps = @($Manoever | ForEach-Object {
		if ($_ -notmatch '^([0-9]{1,5})/([0-9]{1,3})$' -or [int]$Matches[1] -lt 500 -or [int]$Matches[1] -gt 15000 -or [int]$Matches[2] -gt 359) {
			throw "Ungueltiges Manoever '$_': erwartet Hoehe (500-15000)/Kurs (0-359)."
		}
		@{ alt = [int]$Matches[1]; hdg = [int]$Matches[2] }
	})
	if (-not $PSBoundParameters.ContainsKey('Schritte')) { $stepList = @(1..$customSteps.Count) }
}
$probe = "$here\Probe\bin\x64\Release\net10.0\probe.exe"
$app = "$repo\bin\x64\Debug\net10.0-windows\AutoFly.exe"

# ---------------------------------------------------------------- Protokollordner
$stamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
$suffix = ''
if ($Ab -ne 'Start') { $suffix += "_Ab$Ab" }
if ($Zusatz) { $suffix += '_' + ($Zusatz -replace '[^A-Za-z0-9_\-]', '') }
$out = "$repo\Protokoll\$stamp$suffix"
New-Item -ItemType Directory -Path $out -Force | Out-Null
$script:csv = "$out\flugdaten.csv"

function Log([string]$m) {
	$l = "{0:HH:mm:ss} {1}" -f (Get-Date), $m
	Write-Host $l
	Add-Content -Path "$out\ablauf.log" -Value $l -Encoding UTF8
}

if ($InterneSimulation -or $NurInterneSimulation) {
	if (-not $Profil -or $SimulationsKalibrierung.Count -lt 2 -or -not $SimulationsVergleich) {
		throw 'Interne Simulation erfordert -Profil, mindestens zwei -SimulationsKalibrierung-Verzeichnisse und -SimulationsVergleich.'
	}
	Log 'Interne Simulation vor Build und MSFS-Verbindung'
	& python -B "$here\InterneSimulation.py" --profile $Profil --calibration @SimulationsKalibrierung --validation $SimulationsVergleich --output $out
	if ($LASTEXITCODE -ne 0) { throw "Interne Simulation fehlgeschlagen (Exitcode $LASTEXITCODE). MSFS nicht gestartet." }
	$simulation = Get-Content -LiteralPath "$out\simulation.json" -Raw -Encoding UTF8 | ConvertFrom-Json
	$simulation.tabelle | Format-Table bereich, kennzahl, modell, messung, status -AutoSize | Out-Host
	if ($NurInterneSimulation) {
		Log 'Offline-Auswertung erstellt; kein MSFS-Test gestartet.'
		return
	}
	if ($simulation.msfs_freigegeben -isnot [bool] -or -not $simulation.msfs_freigegeben) {
		throw "Keine MSFS-Freigabe. $($simulation.blockiert_durch -join ' ') Bericht: $out\simulation.md"
	}
}
. "$here\drv.ps1"

# ---------------------------------------------------------------- Metadaten
$phases = New-Object System.Collections.ArrayList
$meta = [ordered]@{
	stamp = $stamp; ab = $Ab; referenz = ''; status = 'laeuft'; flugzeug = ''; commit = ''; geaendert = 0
	parameter = [ordered]@{ Trim = $Trim; Flaps = $Flaps; TerrainSeconds = $TerrainSeconds; TerrainHeading = $TerrainHeading
		MinRunwayMeters = $MinRunwayMeters; SideMeters = $SideMeters; ClickAutoThrottle = [bool]$ClickAutoThrottle }
	phasen = $phases
}
try {
	$meta.commit = (git -C $repo rev-parse --short HEAD 2>$null)
	$meta.geaendert = @(git -C $repo status --porcelain 2>$null).Count
} catch { }
function Save-Meta {
	$path = Join-Path $out 'phasen.json'
	$tmp = "$path.$([guid]::NewGuid().ToString('N')).tmp"
	try {
		[IO.File]::WriteAllText($tmp, ($meta | ConvertTo-Json -Depth 8))
		for ($attempt = 0; ; $attempt++) {
			try {
				if ([IO.File]::Exists($path)) { [IO.File]::Replace($tmp, $path, [System.Management.Automation.Language.NullString]::Value) }
				else { [IO.File]::Move($tmp, $path) }
				break
			} catch [IO.IOException] {
				if ($attempt -ge 19 -or ($_.Exception.GetBaseException().HResult -band 0xffff) -notin @(32, 33)) { throw }
				Start-Sleep -Milliseconds 100
			}
		}
	} finally { [IO.File]::Delete($tmp) }
}

# ---------------------------------------------------------------- Telemetrie lesen (laufende CSV des Loggers)
$script:hdr = $null
function Get-Row {
	if (-not (Test-Path $script:csv)) { return $null }
	$fs = New-Object IO.FileStream($script:csv, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::ReadWrite)
	try {
		if (-not $script:hdr) {
			$sr = New-Object IO.StreamReader($fs)
			$h = $sr.ReadLine()
			if (-not $h) { return $null }
			$script:hdr = $h.Split(',')
		}
		$n = [int][Math]::Min(6000, $fs.Length)
		[void]$fs.Seek(-$n, [IO.SeekOrigin]::End)
		$buf = New-Object byte[] $n
		[void]$fs.Read($buf, 0, $n)
	} finally { $fs.Dispose() }
	$lines = [Text.Encoding]::UTF8.GetString($buf).Replace("`r", '').Split("`n")
	if ($lines.Count -lt 3) { return $null }
	$f = $lines[$lines.Count - 2].Split(',')
	if ($f.Count -lt $script:hdr.Count) { return $null }
	$r = @{}
	for ($i = 0; $i -lt $script:hdr.Count; $i++) {
		if ($script:hdr[$i] -eq 'title') { $r['title'] = $f[$i]; continue }
		$v = 0.0
		if (-not [double]::TryParse($f[$i], [Globalization.NumberStyles]::Float, $inv, [ref]$v)) { return $null }
		$r[$script:hdr[$i]] = $v
	}
	return $r
}

function AngDiff([double]$a, [double]$b) { return ((($a - $b + 540) % 360) + 360) % 360 - 180 }
function Get-BearingDeg([double]$lat1, [double]$lon1, [double]$lat2, [double]$lon2) {
	$p1 = $lat1 * [Math]::PI / 180; $p2 = $lat2 * [Math]::PI / 180; $dl = ($lon2 - $lon1) * [Math]::PI / 180
	$y = [Math]::Sin($dl) * [Math]::Cos($p2)
	$x = [Math]::Cos($p1) * [Math]::Sin($p2) - [Math]::Sin($p1) * [Math]::Cos($p2) * [Math]::Cos($dl)
	return (([Math]::Atan2($y, $x) * 180 / [Math]::PI) + 360) % 360
}
# Anflugpunkt (PA, P1 ... P5) aus dem Debugprotokoll von AutoFly (Zeile '[AutoLand] P3: lat=..., lon=...; absolute=...ft'); $null, solange er fehlt.
function Get-AutoLandPoint([string]$label) {
	$f = "$out\debug_raw.txt"
	if (-not (Test-Path $f)) { return $null }
	try {
		$m = Select-String -Path $f -Pattern ('\[AutoLand\] ' + $label + ': lat=([0-9.\-]+), lon=([0-9.\-]+); absolute=([0-9.\-]+)ft') -Encoding UTF8 | Select-Object -Last 1
		if ($m) {
			$g = $m.Matches[0].Groups
			return @{ lat = [double]::Parse($g[1].Value, $inv); lon = [double]::Parse($g[2].Value, $inv); alt = [double]::Parse($g[3].Value, $inv) }
		}
	} catch { }
	return $null
}

# Wetter nach Testvorschrift (Allgemeine Regeln): immer Klarer Himmel, Wind unter 5 kt, Turbulenz aus. Das Wetter wird im Simulator eingestellt (SimConnect kann es nicht setzen);
# der Treiber misst Wind und Vertikalluft ueber einige Sekunden und warnt nur (kein Abbruch). windY = AMBIENT WIND Y (Vertikalluft), am Boden nur eingeschraenkt aussagekraeftig.
function Test-Weather {
	$wind = New-Object System.Collections.ArrayList
	$vert = New-Object System.Collections.ArrayList
	for ($i = 0; $i -lt 8; $i++) {
		$s = Get-Row
		if ($s -and $s.ContainsKey('windSpd')) { [void]$wind.Add([double]$s.windSpd) }
		if ($s -and $s.ContainsKey('windY')) { [void]$vert.Add([double]$s.windY) }
		Start-Sleep -Milliseconds 500
	}
	if ($wind.Count -eq 0) { Log 'Wetter: keine Winddaten in der Telemetrie, Warnung nicht moeglich'; return }
	$meanWind = ($wind | Measure-Object -Average).Average
	$sigmaVert = 0.0
	if ($vert.Count -gt 1) {
		$m = ($vert | Measure-Object -Average).Average
		$sigmaVert = [Math]::Sqrt((($vert | ForEach-Object { ($_ - $m) * ($_ - $m) } | Measure-Object -Sum).Sum) / ($vert.Count - 1))
	}
	$meta.parameter.WetterWindKnoten = [Math]::Round($meanWind, 1)
	$meta.parameter.WetterVertikalluftSigma = [Math]::Round($sigmaVert, 2)
	if ($meanWind -ge 5) { Log ("WARNUNG Wetter: Wind {0:N1} kt, Soll unter 5 kt (Klarer Himmel, Wind unter 5 kt, Turbulenz aus im Simulator einstellen)" -f $meanWind) }
	elseif ($sigmaVert -gt 0.3) { Log ("WARNUNG Wetter: Vertikalluft unruhig (windY Streuung {0:N2}), Turbulenz im Simulator ausschalten" -f $sigmaVert) }
	else { Log ("Wetter ok: Wind {0:N1} kt, Vertikalluft Streuung {1:N2}" -f $meanWind, $sigmaVert) }
}
function Dist-M([double]$lat1, [double]$lon1, [double]$lat2, [double]$lon2) {
	$dn = ($lat2 - $lat1) * 111320.0
	$de = ($lon2 - $lon1) * 111320.0 * [Math]::Cos(($lat1 + $lat2) / 2 * [Math]::PI / 180)
	return [Math]::Sqrt($dn * $dn + $de * $de)
}
function Move-Pt([double]$lat, [double]$lon, [double]$brg, [double]$m) {
	$b = $brg * [Math]::PI / 180
	return @{ lat = $lat + $m * [Math]::Cos($b) / 111320.0; lon = $lon + $m * [Math]::Sin($b) / (111320.0 * [Math]::Cos($lat * [Math]::PI / 180)) }
}
# Route nach Testvorschrift C): WP1 liegt auf dem Ausgangskurs, danach folgen feste Kursaenderungen je Kante.
# alt = Abstand ueber Grund am Wegpunkt (wird von AutoFly mit der Gelaendehoehe zur Sollhoehe aufgeloest).
# turn_deg = Kursaenderung am Wegpunkt (rechts positiv), kurs_ein = wahrer Kurs der ankommenden Kante.
function New-RouteC([double]$lat, [double]$lon, [double]$hdgTrue, [bool]$gross, [double]$firstM, [double]$sideM) {
	$turns = if ($gross) { @(45, -60, 70, -40) } else { @(60, -80, 100, -45) }
	$alts = if ($gross) { @(4600, 4000, 4600, 5300, 6000) } else { @(2300, 2000, 2300, 2650, 3000) }
	$route = @()
	$brg = $hdgTrue
	$p = Move-Pt $lat $lon $brg $firstM
	for ($k = 0; $k -lt 5; $k++) {
		$turn = if ($k -lt 4) { $turns[$k] } else { $null }
		$route += [ordered]@{ lat = [Math]::Round($p.lat, 6); lon = [Math]::Round($p.lon, 6); alt = $alts[$k]; turn_deg = $turn; kurs_ein = [Math]::Round($brg, 2) }
		if ($k -lt 4) {
			$brg = ((($brg + $turns[$k]) % 360) + 360) % 360
			$p = Move-Pt $p.lat $p.lon $brg $sideM
		}
	}
	return $route
}
function Snap($r) {
	return [ordered]@{ lat = $r.lat; lon = $r.lon; alt = $r.alt; agl = $r.agl; hdgTrue = $r.hdgTrue; hdgMag = $r.hdgMag; ias = $r.ias
		thr = $r.thr; trim = $r.elevTrim; flaps = $r.flaps }
}

$script:airborne = $false
$script:checkGround = $true
$script:phaseName = ''
$script:abortApproved = $false
$script:pausedForDecision = $false
$script:decisionCount = 0
$script:acceptedWarnings = @{}
function Wait-TestDecision([string]$Reason, [bool]$CanContinue) {
	$script:decisionCount++
	$answer = Join-Path $out "entscheidung-$script:decisionCount.txt"
	Log "RUECKFRAGE: $Reason"
	$state = & $probe pause on
	$script:pausedForDecision = ($LASTEXITCODE -eq 0 -and $state -eq 'pause=1')
	if (-not $script:pausedForDecision) { Log 'WARNUNG: MSFS-Pause nicht bestaetigt; bitte im Simulator pausieren' }
	$choices = if ($CanContinue) { 'weiter oder abbruch' } else { 'abbruch (technischer Fehler, kein automatisches Fortsetzen)' }
	Log "ENTSCHEIDUNG OFFEN: $choices -> $answer"
	while ($true) {
		Start-Sleep -Milliseconds 500
		if (-not (Test-Path -LiteralPath $answer)) { continue }
		$value = (Get-Content -LiteralPath $answer -Raw).Trim()
		if ($value -eq 'abbruch') { $script:abortApproved = $true; return $false }
		if ($value -ne 'weiter' -or -not $CanContinue) { continue }
		$state = & $probe pause off
		if ($LASTEXITCODE -ne 0 -or $state -ne 'pause=0') { throw 'MSFS konnte nicht bestaetigt fortgesetzt werden' }
		$script:pausedForDecision = $false
		Log 'Entscheidung: Flugtest fortsetzen'
		return $true
	}
}
function Test-Warning([string]$Reason) {
	$key = "$script:phaseName|$Reason"
	if ($script:acceptedWarnings.ContainsKey($key)) { return }
	if (-not $AskBeforeAbort -or -not (Wait-TestDecision $Reason $true)) { throw $Reason }
	$script:acceptedWarnings[$key] = $true
}
function Test-Abort($r) {
	if (-not (Get-Process AutoFly -ErrorAction SilentlyContinue)) { throw "AutoFly beendet (Phase $script:phaseName)" }
	if ($RequireStartGearUp -and $r -and $script:phaseName -like 'Start bis *') {
		if ($r.ias -ge 290) { Test-Warning 'Beobachtungsgrenze des Testskripts: 290 kt IAS im Startabschnitt erreicht' }
		if ($r.agl -ge 800 -and ($null -eq $r.gearCenter -or $null -eq $r.gearLeft -or $null -eq $r.gearRight -or
			$r.gearCenter -gt 0.01 -or $r.gearLeft -gt 0.01 -or $r.gearRight -gt 0.01)) {
			Test-Warning 'Fahrwerk bei 800 ft AGL nicht vollstaendig eingefahren'
		}
	}
	if ($r -and $r.agl -gt 150) { $script:airborne = $true }
	if ($r -and $script:checkGround -and $script:airborne -and $r.onGround -eq 1 -and $r.gs -gt 20) {
		throw "Bodenkontakt in Phase $script:phaseName (Absturz?)"
	}
}

# Wartet (Simulatorzeit), bis Bedingung $Cond fuer $Hold Sekunden erfuellt ist; liefert ok/t/row
function Wait-Until([scriptblock]$Cond, [double]$Hold, [double]$Timeout, [switch]$DurationOnly) {
	$t0 = $null; $since = $null; $wall = Get-Date
	while ($true) {
		Start-Sleep -Milliseconds 500
		$r = Get-Row
		$wallExpired = ((Get-Date) - $wall).TotalSeconds -gt $Timeout * 3
		if ($wallExpired -and -not $AskBeforeAbort) { throw "Zeitlimit: $script:phaseName" }
		if ($wallExpired -and -not $r) { throw 'Keine auswertbare Telemetrie innerhalb des Zeitfensters' }
		if (-not $r) { continue }
		if ($r.utcMs -and [DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds() - $r.utcMs -gt 10000) { throw 'Telemetrie steht still' }
		$before = $script:decisionCount
		Test-Abort $r
		if ($script:decisionCount -ne $before) { $wall = Get-Date; $t0 = $null; $since = $null; continue }
		if ($null -eq $t0) { $t0 = $r.t }
		if (& $Cond $r) {
			if ($null -eq $since) { $since = $r.t }
			if ($r.t - $since -ge $Hold) { return @{ ok = $true; t = $r.t; row = $r } }
		} else { $since = $null }
		if ($r.t - $t0 -ge $Timeout -or $wallExpired) {
			if ($AskBeforeAbort -and -not $DurationOnly) {
				$reason = "Sollbedingung nach $Timeout s nicht erreicht: $script:phaseName"
				if (-not (Wait-TestDecision $reason $true)) { throw $reason }
				$wall = Get-Date; $t0 = $null; $since = $null
				continue
			}
			if ($wallExpired -and $DurationOnly -and $r.t - $t0 -lt $Timeout) { throw 'Vorgesehene Haltezeit nicht erreicht: Telemetriezeit laeuft nicht' }
			return @{ ok = $false; t = $r.t; row = $r }
		}
	}
}
function Wait-Time([double]$Seconds) { Wait-Until { param($r) $false } 0 $Seconds -DurationOnly }

# ---------------------------------------------------------------- Phasen
function New-Phase([string]$typ, [string]$name, $r) {
	$script:phaseName = $name
	$ph = [ordered]@{ typ = $typ; name = $name; t0 = $r.t; t1 = $null; ergebnis = 'laeuft'; snap = (Snap $r) }
	[void]$phases.Add($ph)
	Save-Meta
	Log "Phase: $name (t=$([Math]::Round($r.t,1)) s)"
	return $ph
}
function End-Phase($ph, [string]$ergebnis, $r) {
	$ph.t1 = $r.t
	$ph.ergebnis = $ergebnis
	Save-Meta
	Log "Phase beendet: $($ph.name) -> $ergebnis (t=$([Math]::Round($r.t,1)) s)"
}

function Get-AfToggle([string]$name) {
	$b = Find-AfByName $name
	if (-not $b) { return $null }
	$p = $null
	if ($b.TryGetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern, [ref]$p)) { return ($p.Current.ToggleState -eq 'On') }
	return $null
}
# A/THR-Zustand: lesbar per UIA, sonst aus Klick bzw. Profil (Vision Jet schaltet A/THR nach der Uebergabe selbst ein).
function Get-AthrState {
	$s = Get-AfToggle 'Automatische Schubregelung'
	if ($null -ne $s) { return $s }
	return [bool]($ClickAutoThrottle -or ([string]$meta.flugzeug -match 'Vision Jet|SF50|Longitude|A320neo'))
}
# Schaltet eine Taste ein. Ist der Zustand nicht lesbar, wird nur bei $assumeOff geklickt.
function Ensure-AfOn([string]$name, [bool]$assumeOff) {
	$s = Get-AfToggle $name
	if ($s -eq $true) { return }
	if ($s -eq $false -or $assumeOff) { Click-Af $name; Start-Sleep -Milliseconds 700 }
}
# A/THR-Zustand aus der Debugausgabe der Anwendung ("[Autopilot] A/THR:True/False"); $null, wenn noch keine Meldung vorliegt.
function Get-AthrLogState {
	$f = "$out\debug_raw.txt"
	if (-not (Test-Path $f)) { return $null }
	try {
		$m = Select-String -Path $f -Pattern '\[Autopilot\] A/THR:(True|False)' -Encoding UTF8 | Select-Object -Last 1
		if ($m) { return ($m.Matches[0].Groups[1].Value -eq 'True') }
	} catch { }
	return $null
}
# Anzahl der Einschaltmeldungen von HDG in der Debugausgabe; der Taster folgen schaltet HDG und ALT beim Einschalten ein (und meldet das).
function Get-HdgOnCount {
	Start-Sleep -Milliseconds 1500
	$f = "$out\debug_raw.txt"
	if (-not (Test-Path $f)) { return 0 }
	try { return @(Select-String -Path $f -Pattern '\[Autopilot\] HDG:True' -Encoding UTF8).Count } catch { return 0 }
}
# Schaltet A/THR ein und prueft es an der Debugausgabe (der Taster ist per UIA nicht lesbar); bei Abweichung wird erneut geklickt.
function Ensure-AthrOn {
	for ($i = 0; $i -lt 4; $i++) {
		$st = Get-AthrLogState
		if ($st -eq $true) { return }
		Click-Af 'Automatische Schubregelung'
		Start-Sleep -Milliseconds 1500
	}
	Log 'Warnung: A/THR laesst sich nicht dauerhaft einschalten'
}

# Zustand einer AP-Taste aus der Debugausgabe ("[Autopilot] AP:True", ALT, HDG); $null, wenn noch keine Meldung vorliegt.
function Get-ApLogState([string]$key) {
	$f = "$out\debug_raw.txt"
	if (-not (Test-Path $f)) { return $null }
	try {
		$m = Select-String -Path $f -Pattern ('\[Autopilot\] ' + $key + ':(True|False)') -Encoding UTF8 | Select-Object -Last 1
		if ($m) { return ($m.Matches[0].Groups[1].Value -eq 'True') }
	} catch { }
	return $null
}
# Schaltet AP, ALT oder HDG ein und prueft es an der Debugausgabe; schaltet nie aus, wenn die Taste schon an ist.
function Ensure-ApOnLogged([string]$name, [string]$key) {
	for ($i = 0; $i -lt 4; $i++) {
		if ((Get-ApLogState $key) -eq $true) { return $true }
		Click-Af $name
		Start-Sleep -Milliseconds 900
	}
	return ((Get-ApLogState $key) -eq $true)
}

# Typwert aus aircraft-speeds.json (Abschnitt autopilot) des Flugzeugs, z. B. cruiseSpeedKnots oder bestClimbSpeedKnots; 0, wenn nicht hinterlegt.
function Get-TypeApValue([string]$title, [string]$name) {
	try { $tab = (Get-Content "$repo\aircraft-speeds.json" -Raw -Encoding UTF8 | ConvertFrom-Json).aircraftSpeeds } catch { return 0 }
	$low = $title.ToLower()
	foreach ($pass in 1, 2) {
		foreach ($e in $tab) {
			$words = @([regex]::Split($e.column.ToLower(), '[^a-z0-9]+') | Where-Object { $_ -and ($pass -eq 1 -or ($_.Length -ge 3 -and $_ -match '[0-9]')) })
			if ($words.Count -eq 0) { continue }
			$missing = @($words | Where-Object { -not $low.Contains($_) })
			if ($missing.Count -eq 0) {
				if ($e.autopilot -and $e.autopilot.$name) { return [double]$e.autopilot.$name }
				return 0
			}
		}
	}
	return 0
}

# Reisegeschwindigkeit (IAS) des Typs aus aircraft-speeds.json (autopilot.cruiseSpeedKnots); 0, wenn nicht hinterlegt.
function Get-TypeCruiseIas([string]$title) {
	try { $tab = (Get-Content "$repo\aircraft-speeds.json" -Raw -Encoding UTF8 | ConvertFrom-Json).aircraftSpeeds } catch { return 0 }
	$low = $title.ToLower()
	foreach ($pass in 1, 2) {
		foreach ($e in $tab) {
			$words = @([regex]::Split($e.column.ToLower(), '[^a-z0-9]+') | Where-Object { $_ -and ($pass -eq 1 -or ($_.Length -ge 3 -and $_ -match '[0-9]')) })
			if ($words.Count -eq 0) { continue }
			$missing = @($words | Where-Object { -not $low.Contains($_) })
			if ($missing.Count -eq 0) {
				if ($e.autopilot -and $e.autopilot.cruiseSpeedKnots) { return [double]$e.autopilot.cruiseSpeedKnots }
				return 0
			}
		}
	}
	return 0
}

$amp = 'Auto-H' + [char]0xF6 + 'he'
$apButtons = @('AP', 'ALT', 'HDG')
# Protokolliert, welche Bedienelemente der App frei oder gesperrt sind (UIA IsEnabled): untere Toolleiste, Wegpunkt-Schaltflaechen, Eingabefelder (Hoehe, Kurs, IAS).
function Log-OperationLock([string]$title) {
	Start-Sleep -Milliseconds 1200
	$parts = @()
	foreach ($n in @('AP', 'ALT', 'HDG', 'Automatische Schubregelung', $amp, 'Auto-Start', 'Auto-Landung', 'folgen', 'laden')) {
		$b = $null
		try { $b = Find-AfByName $n } catch { }
		$state = if ($b) { if ($b.Current.IsEnabled) { 'frei' } else { 'gesperrt' } } else { '?' }
		$parts += "$n=$state"
	}
	try {
		$edits = @(Get-AfEdits | ForEach-Object { if ($_.Current.IsEnabled) { 'frei' } else { 'gesperrt' } })
		$parts += ('Felder(Hoehe,Kurs,IAS)=' + ($edits -join ','))
	} catch { }
	Log ($title + ': ' + ($parts -join '; '))
}

# ---------------------------------------------------------------- Referenz bei Wiederaufnahme
$resume = $null
if ($abIdx -gt 0) {
	$refDir = $Referenz
	if (-not $refDir) {
		$refDir = (Get-ChildItem "$repo\Protokoll" -Directory | Where-Object { $_.FullName -ne $out } | Sort-Object Name -Descending |
			Where-Object { (Test-Path "$($_.FullName)\phasen.json") -and ((Get-Content "$($_.FullName)\phasen.json" -Raw -Encoding UTF8) -match ('"typ":\s*"' + $Ab.ToLower() + '"')) } |
			Select-Object -First 1).FullName
	}
	if (-not $refDir -or -not (Test-Path "$refDir\phasen.json")) { throw "Kein Referenzprotokoll fuer -Ab $Ab gefunden" }
	$refMeta = Get-Content "$refDir\phasen.json" -Raw -Encoding UTF8 | ConvertFrom-Json
	$refPhase = $refMeta.phasen | Where-Object { $_.typ -eq $Ab.ToLower() } | Select-Object -First 1
	# Referenzlaeufe des Abnahmeflugs B haben keine Phase "manoever": Ausgangslage ist dann der Beginn von Segment 1.
	if (-not $refPhase -and $Ab -eq 'Manoever') { $refPhase = $refMeta.phasen | Where-Object { $_.typ -eq 'ap_segment' } | Select-Object -First 1 }
	# Fuer die Wegpunktfolge C) genuegt ebenfalls die Ausgangslage am Beginn von Segment 1 des Abnahmeflugs B.
	if (-not $refPhase -and $Ab -eq 'Fuenfeck') { $refPhase = $refMeta.phasen | Where-Object { $_.typ -eq 'ap_segment' } | Select-Object -First 1 }
	# Fuer die Auto-Hoehe D) genuegt der Zustand am Beginn der Wegpunktfolge (Referenz ohne Phase gelaende, z. B. nach Abbruch).
	if (-not $refPhase -and $Ab -eq 'Gelaende') { $refPhase = $refMeta.phasen | Where-Object { $_.typ -eq 'fuenfeck' } | Select-Object -First 1 }
	if ($Ab -eq 'Manoever' -and $PSBoundParameters.ContainsKey('ResumeManoeuvreNumber')) {
		$refPhase = $refMeta.phasen | Where-Object typ -eq 'manoever' | Select-Object -Skip ($ResumeManoeuvreNumber - 1) -First 1
	}
	if (-not $refPhase -and $Ab -eq 'Landung' -and $LandingStabilizeAfterMove -and $Referenz) {
		$refPhase = $refMeta.phasen | Where-Object { $_.typ -eq 'vorversatz' -and $_.snap.agl -gt 150 } | Select-Object -First 1
		if (-not $refPhase -and $refMeta.status -eq 'ok') {
			$refPhase = $refMeta.phasen | Where-Object { $_.typ -eq 'manoever' -and $_.ergebnis -eq 'ok' -and $_.snap.agl -gt 150 } | Select-Object -Last 1
		}
	}
	if (-not $refPhase) { throw "Referenz $refDir enthaelt keine Phase $Ab" }
	$resume = @{ snap = $refPhase.snap; icao = $refPhase.icao; athr = $refPhase.athr; dir = $refDir }
	if ($abIdx -ge 1 -and $abIdx -le 3 -and $resume.snap.alt -lt $ResumeMinAltFeet) {
		$resume.snap.alt = $ResumeMinAltFeet
	}
	# Optional: Landung von einer anderen Position und zu einem vorgegebenen Flugplatz (z. B. Kirchhorst -> EDDV).
	if ($Ab -eq 'Landung') {
		if ($LandingIcao) { $resume.icao = $LandingIcao }
		if (-not [double]::IsNaN($LandingStartLat)) { $resume.snap.lat = $LandingStartLat }
		if (-not [double]::IsNaN($LandingStartLon)) { $resume.snap.lon = $LandingStartLon }
		if (-not [double]::IsNaN($LandingStartAltFeet)) { $resume.snap.alt = $LandingStartAltFeet }
		if (-not [double]::IsNaN($LandingStartHeading)) { $resume.snap.hdgTrue = $LandingStartHeading }
		if (-not [double]::IsNaN($LandingStartIas)) { $resume.snap.ias = $LandingStartIas }
		if (-not [double]::IsNaN($LandingStartThrottle)) { $resume.snap.thr = $LandingStartThrottle }
		if (-not [double]::IsNaN($LandingStartTrim)) { $resume.snap.trim = $LandingStartTrim }
	}
	$meta.referenz = $refDir
	Log "Wiederaufnahme ab $Ab, Referenz: $refDir"
}

# ---------------------------------------------------------------- Vorbereitung
$procs = @()
function Stop-Tracked { foreach ($p in $script:procs) { try { Stop-Process -Id $p -ErrorAction SilentlyContinue } catch { } } }
function Run-Probe([string[]]$a) {
	& $probe @a | ForEach-Object { Log "Probe: $_" }
	if ($LASTEXITCODE -ne 0) { throw "Probe fehlgeschlagen: $($a -join ' ')" }
}

function Move-AirVerified($before, [double]$lat, [double]$lon, [double]$alt, [double]$hdg, [double]$ias, [double]$thr, [double]$trim, [scriptblock]$OnConfirmed = $null) {
	$arguments = @('air') + @($lat, $lon, $alt, $hdg, $ias, $thr, $trim | ForEach-Object { $_.ToString($inv) })
	$atr = $before.title -match 'ATR (42|72)-600'
	if ($atr) {
		if ($before.flaps -ne 0 -or $before.comb -ne 1 -or $before.n1Second -lt 60) {
			throw 'ATR-Versatz gesperrt: Klappen nicht auf 0 oder Triebwerke nicht bereit'
		}
		$arguments += $(if ($before.title -match 'ATR 72-600') { 'atr72' } else { 'atr' })
	}
	$move = Start-Process $probe -ArgumentList $arguments -PassThru -WindowStyle Hidden
	$script:procs += $move.Id
	$confirmation = Wait-Until {
		param($x)
		$x.t -gt $before.t -and $x.onGround -eq 0 -and
			(Dist-M $x.lat $x.lon $lat $lon) -lt 500 -and [Math]::Abs($x.alt - $alt) -le 100 -and
			[Math]::Abs((AngDiff $x.hdgTrue $hdg)) -le 10
	} 0 10
	# Umgehend nach der Positionsbestaetigung (noch waehrend die Probe Schub, Klappen und Fahrwerk setzt), z. B. den Autopiloten einschalten.
	if ($confirmation.ok -and $OnConfirmed) { & $OnConfirmed }
	if (-not $move.WaitForExit(15 * 1000)) { throw 'Versatzbefehl wurde nicht beendet' }
	if ($move.ExitCode -ne 0 -or -not $confirmation.ok) { throw 'Landeversatz nicht per frischer Telemetrie bestaetigt' }
	if ($atr) {
		$engines = Wait-Until { param($x) $x.t -gt $confirmation.t -and $x.onGround -eq 0 -and $x.comb -eq 1 -and $x.n1Second -ge 60 -and $x.flaps -eq 0 } 4 12
		if (-not $engines.ok) { throw 'ATR nach Versatz nicht bereit: Triebwerke oder Klappenstellung' }
		Log 'ATR nach Versatz: beide Triebwerke auf Drehzahl, Klappen 0'
	}
	$r = $confirmation.row
	Log ("Luftversatz bestaetigt: t={0:N2} s, {1:N0} m vom Ziel, {2:N0} ft MSL, {3:N0} kt IAS" -f $r.t, (Dist-M $r.lat $r.lon $lat $lon), $r.alt, $r.ias)
	return $r
}

try {
	$leftover = @(Get-Process AutoFly -ErrorAction SilentlyContinue)
	if ($leftover.Count -gt 0) {
		# Nur die vom letzten Lauf mit Weiterfliegen liegengebliebene Instanz wird beendet; eine fremde Instanz bleibt ein Fehler.
		$marker = "$env:TEMP\autofly_flugtest_weiter.pid"
		if ($leftover.Count -eq 1 -and (Test-Path $marker) -and ("$(Get-Content $marker -ErrorAction SilentlyContinue)".Trim() -eq "$($leftover[0].Id)")) {
			Log 'Liegengebliebene Test-Instanz von AutoFly beendet (Weiterfliegen nach dem letzten Lauf)'
			Stop-Process -Id $leftover[0].Id
			Remove-Item $marker -Force -ErrorAction SilentlyContinue
		} else { throw 'AutoFly laeuft bereits; Treiber startet eine eigene Instanz' }
	}
	Start-Sleep 2
	Set-Location $repo
	if (-not $SkipBuild) {
		Log 'Build AutoFly'
		$b = dotnet build AutoFly.csproj -c Debug -p:Platform=x64 --nologo -v q 2>&1 | Select-String 'error|Fehler'
		if ($LASTEXITCODE -ne 0) { $b | Select-Object -First 5 | ForEach-Object { Log $_.Line }; throw 'BUILD FAILED' }
	}
	if (-not (Test-Path $probe) -or (Get-Item "$here\Probe\Logger.cs").LastWriteTime -gt (Get-Item ([IO.Path]::ChangeExtension($probe, '.dll'))).LastWriteTime) {
		Log 'Build Probe'
		dotnet build "$here\Probe\probe.csproj" -c Release -p:Platform=x64 --nologo -v q 2>&1 | Out-Null
		if ($LASTEXITCODE -ne 0 -or -not (Test-Path $probe)) { throw 'Probe-Build fehlgeschlagen' }
	}

	if ($resume) { Run-Probe @('repair'); Start-Sleep 2 }

	$dbwin = Start-Process python -ArgumentList "`"$here\dbwin.py`"", "`"$out\debug_raw.txt`"", "$LogSeconds" -PassThru -WindowStyle Hidden
	$procs += $dbwin.Id
	$appDir = "$repo\bin\x64\Debug\net10.0-windows"
	# Profilvariante (aircraft-profiles.json) fuer Tuninglaeufe; ohne -Profil wird eine liegengebliebene Datei entfernt.
	if ($Profil) {
		Copy-Item -Path $Profil -Destination "$appDir\aircraft-profiles.json" -Force
		Copy-Item -Path $Profil -Destination "$out\aircraft-profiles.json" -Force
		Log "Profilvariante: $Profil"
	} elseif (Test-Path "$appDir\aircraft-profiles.json") {
		Remove-Item "$appDir\aircraft-profiles.json" -Force
		Log 'Liegengebliebene aircraft-profiles.json entfernt'
	}
	Set-Location $appDir
	$env:AUTOFLY_FLIGHTTEST_WAYPOINT_INPUT = "$out\fuenfeck.json"
	$appProc = Start-Process $app -PassThru
	Set-Location $out
	Start-Sleep 5

	$logger = Start-Process $probe -ArgumentList "`"$out\flugdaten.csv`"", "$LogSeconds", 'watch-n1', 'no-debug' -PassThru -WindowStyle Hidden
	$procs += $logger.Id
	$r = $null
	for ($i = 0; $i -lt 40 -and -not $r; $i++) { Start-Sleep 1; $r = Get-Row }
	if (-not $r) { throw 'Keine Telemetrie vom Logger' }
	if (-not $resume -and ($r.onGround -ne 1 -or $r.gs -gt 3 -or $r.comb -ne 1)) { throw 'Flugzeug ist nicht startbereit am Boden' }
	# Wiederaufnahme in der Luft: Der Motor muss laufen. Nach einem Absturz und Reset ist er aus, und das Flugzeug stuerzt ohne Schub ab, bevor der Autopilot greift.
	if ($resume -and $r.comb -ne 1) { throw 'Motor ist aus: Flugzeug im Simulator vorbereiten (Motor starten, oder ESC, Neustart, Neustart, Bereit zum Fliegen)' }
	if (-not $resume -and $RequireStartGearUp -and ($r.ias -ge 5 -or $r.gearCenter -lt 0.99 -or $r.gearLeft -lt 0.99 -or $r.gearRight -lt 0.99)) {
		throw 'Start nicht freigegeben: IAS oder Fahrwerksposition am Boden nicht plausibel'
	}
	if ($resume -and $refMeta.flugzeug -ne $r.title) { throw "Referenzflugzeug stimmt nicht mit $($r.title) ueberein" }
	$gross = $Grossflugzeug -or $r.title -match 'Airbus|Boeing|A3[2-8]\d|B7[3-8]\d'
	$startAltitude = if ($PSBoundParameters.ContainsKey('StartAltitudeFeet')) { $StartAltitudeFeet } elseif ($gross) { 3000 } else { 2000 }
	if ($gross) {
		if (-not $PSBoundParameters.ContainsKey('SideMeters')) { $SideMeters = 8000 }
		if (-not $PSBoundParameters.ContainsKey('FirstPointMeters')) { $FirstPointMeters = 8000 }
		if (-not $PSBoundParameters.ContainsKey('RouteTimeoutSeconds')) { $RouteTimeoutSeconds = 1200 }
		if (-not $PSBoundParameters.ContainsKey('TerrainSeconds')) { $TerrainSeconds = 600 }
		if (-not $PSBoundParameters.ContainsKey('MinRunwayMeters')) { $MinRunwayMeters = 2000 }
	}
	$meta.parameter.StartAltitudeFeet = $startAltitude
	Test-Weather
	$meta.parameter.Grossflugzeug = $gross
	$meta.parameter.OhneGelaende = [bool]$OhneGelaende
	$meta.parameter.OhneFuenfeck = [bool]$OhneFuenfeck
	$meta.parameter.TerrainSeconds = $TerrainSeconds
	if ([double]::IsNaN($TerrainStartAltFeet)) { $TerrainStartAltFeet = [Math]::Round($TerrainGroundFeet + $TerrainClearanceFeet) }
	$meta.parameter.TerrainStartAltFeet = $TerrainStartAltFeet
	$meta.parameter.TerrainLat = $TerrainLat
	$meta.parameter.TerrainLon = $TerrainLon
	$meta.parameter.SideMeters = $SideMeters
	$meta.parameter.FirstPointMeters = $FirstPointMeters
	$meta.parameter.MinRunwayMeters = $MinRunwayMeters
	$meta.parameter.RouteTimeoutSeconds = $RouteTimeoutSeconds
	$meta.parameter.ManoeuvreHoldSeconds = $ManoeuvreHoldSeconds

	$directLandingMove = $Ab -eq 'Landung' -and $LandingStabilizeAfterMove
	# Auto-Hoehe D) ab Wiederaufnahme: Das Flugzeug wird einmal direkt nach Bad Grund versetzt, der Autopilot sofort danach eingeschaltet.
	$directTerrainMove = $Ab -eq 'Gelaende'
	if ($resume) {
		if ($r.title -match 'ATR (42|72)-600' -and $r.onGround -eq 1 -and $r.flaps -ne 0) {
			Log 'ATR vor Luftversatz: Klappen am Boden einfahren'
			Run-Probe @('gear', 'flapsup')
			$clean = Wait-Until { param($x) $x.onGround -eq 1 -and $x.flaps -eq 0 } 2 20
			if (-not $clean.ok) { throw 'ATR-Klappen am Boden nicht eingefahren' }
			$r = $clean.row
		}
		$s = $resume.snap
		$setupLon = $s.lon
		$setupThr = $s.thr
		if ($directLandingMove) {
			# The landing preparation will position the aircraft once, directly at the test site.
		} elseif ($Ab -eq 'Landung') {
			$setupLon += 0.15
			if ($r.title -match 'Vision Jet|SF50' -and $setupThr -lt 30) { $setupThr = 55 }
		}
		if (-not $directLandingMove -and -not $directTerrainMove -and -not $LandingNoMove) {
			Log ("Flugzeug fliegend setzen: lat={0} lon={1} alt={2:N0} ft hdg={3:N0} ias={4:N0} kt" -f $s.lat, $setupLon, $s.alt, $s.hdgTrue, $s.ias)
			[void](Move-AirVerified $r $s.lat $setupLon $s.alt $s.hdgTrue $s.ias $setupThr $s.trim)
			Start-Sleep 2
			if ($r.title -match 'Vision Jet|SF50') { Run-Probe @('ie', 'SF50_HANDLING_LANDING_GEAR_LEVER', '0') }
			Start-Sleep 2
		}
	}

	$r = Get-Row
	$meta.flugzeug = $r.title
	Save-Meta
	Log "Flugzeug: $($r.title)"
	if (-not $resume) { Start-Sleep 3 }
	$r = Get-Row

	# ------------------------------------------------------------ Phase 1: Auto-Start
	if ($abIdx -le 0) {
		$ph = New-Phase 'start' "Start bis $startAltitude ft" $r
		$ph.ziel_alt = $startAltitude
		Click-Af 'Auto-Start'
		Log 'Auto-Start ausgeloest'
		$w = Wait-Until { param($x) $x.onGround -eq 0 -and $x.agl -ge 200 } 0 180
		if (-not $w.ok) { End-Phase $ph 'abgebrochen: kein Start' $w.row; throw 'Start wurde nicht ausgefuehrt (Klick zu frueh / Telemetrie?)' }
		$ph.t_handover = $w.t
		if (($gross -or $PSBoundParameters.ContainsKey('StartAltitudeFeet')) -and -not (Set-AfAltVerified $startAltitude 30)) { throw "Starthoehe $startAltitude ft nicht bestaetigt" }
		if ($ClickAutoThrottle) { Ensure-AfOn 'Automatische Schubregelung' $true }
		$ph.athr = Get-AthrState
		$w = Wait-Until { param($x) $x.alt -ge $startAltitude - 10 -and [Math]::Abs($x.vs) -le 150 } 10 400
		$ph.t_settled = if ($w.ok) { $w.t } else { $null }
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w.row
		if ($RequireStartGearUp -and -not $w.ok) { throw 'Startziel nicht stabil erreicht' }
	}

	# ------------------------------------------------------------ Phase 2: Manoever
	$steps = @(
		@{ alt = 1000; hdg = 60 }, @{ alt = 1500; hdg = $null }, @{ alt = 2000; hdg = 180 },
		@{ alt = 3000; hdg = $null }, @{ alt = 2000; hdg = 0 }, @{ alt = 500; hdg = 180 })
	if ($gross) {
		$steps = @(
			@{ alt = 3000; hdg = 60 }, @{ alt = 9500; hdg = $null }, @{ alt = 5000; hdg = 180 },
			@{ alt = 10000; hdg = $null }, @{ alt = 7000; hdg = 0 }, @{ alt = 2000; hdg = 180 })
	}
	# -Hoehen '10000,3000': eigene Zielhoehen (Kurs bleibt) statt der sechs Standardmanoever; -Schritte waehlt dann aus dieser Liste.
	if ($Hoehen) {
		$steps = @($Hoehen -split '[,; ]+' | Where-Object { $_ } | ForEach-Object { @{ alt = [int]$_; hdg = $null } })
		if (-not $PSBoundParameters.ContainsKey('Schritte')) { $stepList = @(1..$steps.Count) }
	}
	if ($customSteps.Count -gt 0) { $steps = $customSteps }
	$r = Get-Row
	$curHdg = [int][Math]::Round($r.hdgMag) % 360
	if ($abIdx -eq 1) {
		$s = $resume.snap
		Log 'Autopilot fuer Wiederaufnahme einschalten'
		$curHdg = [int]([Math]::Round($s.hdgMag)) % 360
		[void](Set-AfAltVerified ([int]([Math]::Round($s.alt / 100) * 100)))
		[void](Set-AfHdgVerified $curHdg)
		[void](Set-AfIasVerified ([int][Math]::Round($s.ias)))
		foreach ($n in $apButtons) { Ensure-AfOn $n $true }
		Start-Sleep 2
		# Pruefung an der Debugausgabe: ein doppelter Klick kann HDG wieder ausschalten (Flugzeug kurvt dann ohne Kursregelung in den Spiralsturz).
		for ($try = 0; $try -lt 3; $try++) {
			$off = @($apButtons | Where-Object { (Get-ApLogState $_) -eq $false })
			if ($off.Count -eq 0) { break }
			foreach ($n in $off) { Log "Warnung: $n war aus, erneut einschalten"; Click-Af $n; Start-Sleep -Milliseconds 1200 }
		}
		Ensure-AthrOn
		Start-Sleep 5
		# Das Versetzen regt eine Ausgleichsschwingung an; Manoever beginnen erst im ruhigen Flug auf der gehaltenen Hoehe.
		$holdAlt = [int]([Math]::Round($s.alt / 100) * 100)
		$calm = Wait-Until { param($x) [Math]::Abs($x.alt - $holdAlt) -le 30 -and [Math]::Abs($x.vs) -le 100 } 15 300
		Log ("Ruhiger Flug auf {0} ft nach {1} s: {2}" -f $holdAlt, [Math]::Round($calm.t), $calm.ok)
		$r = Get-Row
	} elseif ($abIdx -le 0) {
		$v = Get-AfEditNumber 1
		if ($null -ne $v) { $curHdg = $v % 360 }
	}
	if (-not $useB -and $abIdx -le 1 -and $bisIdx -ge 1) {
		$nr = 0
		foreach ($st in $steps) {
			$nr++
			if ($stepList -notcontains $nr) { continue }
			$r = Get-Row
			$ph = New-Phase 'manoever' ("Manoever $nr") $r
			if ($nr -eq 1) { $ph.athr = Get-AthrState }
			$ph.nr = $nr
			$ph.ziel_alt = $st.alt
			$ph.ziel_hdg = $st.hdg
			if (-not (Set-AfAltVerified $st.alt)) { throw "Hoehe $($st.alt) nicht gesetzt" }
			if ($null -ne $st.hdg) {
				if (-not (Set-AfHdgVerified $st.hdg)) { throw "Kurs $($st.hdg) nicht gesetzt" }
				$curHdg = $st.hdg
			}
			$ph.hdg_soll = $curHdg
			$tgt = $st.alt; $hd = $curHdg
			$toSec = [Math]::Max(300, 150 + [Math]::Abs($st.alt - $r.alt) / 1000 * 80)
			$w = Wait-Until { param($x) [Math]::Abs($x.alt - $tgt) -le 30 -and [Math]::Abs($x.vs) -le 100 -and [Math]::Abs((AngDiff $x.hdgMag $hd)) -le 3 } 8 $toSec
			$ph.t_settled = if ($w.ok) { $w.t } else { $null }
			$ph.halte_s = $ManoeuvreHoldSeconds
			$w2 = Wait-Time $ManoeuvreHoldSeconds
			End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w2.row
		}
	}

	# ------------------------------------------------------------ Phase 2 (B): Abnahmeflug Autopilot
	# Ausgangslage: ruhiger Horizontalflug (Klein 2000 ft, Gross 3000 ft), AP + ALT + HDG + A/THR an, IAS-Feld = aktuelle IAS.
	# Segmente mit relativer Kursaenderung (rechts positiv), danach Engkurve, IAS-Sprung und Zielwechsel im Manoever.
	if ($useB -and $abIdx -le 1 -and $bisIdx -ge 1) {
		$baseAlt = if ($gross) { 3000 } else { 2000 }
		$segs = if ($gross) { @(@{ alt = 3000; d = 60 }, @{ alt = 9500; d = 120 }, @{ alt = 1000; d = 180 }, @{ alt = 2000; d = -90 }) }
			else { @(@{ alt = 1000; d = 60 }, @{ alt = 3000; d = 120 }, @{ alt = 2000; d = 90 }) }
		$iasDelta = if ($gross) { 20 } else { 10 }
		$tolAlt = if ($gross) { 50 } else { 20 }
		function Wrap360([double]$h) { return ((($h % 360) + 360) % 360) }
		# Zielwert in ein Eingabefeld schreiben und per Anzeige pruefen; liefert die Telemetriezeit nach der Uebernahme.
		function Set-ApTarget([int]$idx, [int]$value, [bool]$circular) {
			for ($i = 0; $i -lt 6; $i++) {
				try { Set-AfEdit $idx "$value" } catch { }
				$tc = (Get-Row).t
				Start-Sleep -Milliseconds 300
				try {
					$v = Get-AfEditNumber $idx
					if ($null -ne $v) {
						$d = if ($circular) { (($v - $value) % 360 + 360) % 360 } else { $v - $value }
						if ($d -eq 0) { return $tc }
					}
				} catch { }
				Start-Sleep -Milliseconds 800
			}
			throw "Zielwert (Feld $idx) $value nicht gesetzt"
		}
		$r = Get-Row
		if ($abIdx -le 0) {
			$calm = Wait-Until { param($x) [Math]::Abs($x.alt - $baseAlt) -le 30 -and [Math]::Abs($x.vs) -le 100 } 15 300
			Log ("Ruhiger Flug auf {0} ft nach {1} s: {2}" -f $baseAlt, [Math]::Round($calm.t), $calm.ok)
			$r = Get-Row
			$v = Get-AfEditNumber 1
			if ($null -ne $v) { $curHdg = $v % 360 }
			$vi = Get-AfEditNumber 2
			$iasTarget = if ($null -ne $vi -and $vi -gt 0) { [int]$vi } else { [int][Math]::Round($r.ias) }
		} else {
			$iasTarget = [int][Math]::Round($resume.snap.ias)
			$baseAlt = [int]([Math]::Round($resume.snap.alt / 100) * 100)
		}
		# Der Abnahmeflug beginnt mit der Reisegeschwindigkeit des Typs (aircraft-speeds.json, cruiseSpeedKnots): im Langsamflug ist der Anstellwinkel zu hoch.
		$cruiseIas = if (-not [double]::IsNaN($AbnahmeIas)) { $AbnahmeIas } else { Get-TypeCruiseIas $r.title }
		if ($cruiseIas -gt 0 -and [Math]::Abs($cruiseIas - $iasTarget) -gt 2) {
			Log ("Reisegeschwindigkeit des Typs: IAS-Ziel {0} kt" -f [int]$cruiseIas)
			[void](Set-ApTarget 2 ([int]$cruiseIas) $false)
			Ensure-AthrOn
			$iasTarget = [int]$cruiseIas
			$ci = $iasTarget
			$cw = Wait-Until { param($x) [Math]::Abs($x.ias - $ci) -le 2 -and [Math]::Abs($x.alt - $baseAlt) -le 30 -and [Math]::Abs($x.vs) -le 100 } 15 420
			Log ("Reisegeschwindigkeit {0} kt stabil nach {1} s: {2}" -f $ci, [Math]::Round($cw.t), $cw.ok)
			$r = Get-Row
		}
		$meta.parameter.IasStart = $iasTarget
		Log ("Abnahmeflug B: Ausgangslage {0} ft, Kurs {1}, IAS {2} kt" -f [Math]::Round($r.alt), $curHdg, $iasTarget)
		$nr = 0
		foreach ($sg in $segs) {
			$nr++
			$r = Get-Row
			$ph = New-Phase 'ap_segment' ("AP Segment $nr") $r
			$newHdg = Wrap360 ($curHdg + $sg.d)
			$ph.nr = $nr; $ph.gross = [bool]$gross; $ph.athr = $true
			$ph.alt_start = $r.alt; $ph.hdg_start = $curHdg; $ph.d_hdg = $sg.d
			$ph.ziel_alt = $sg.alt; $ph.ziel_hdg = $newHdg; $ph.ias_soll = $iasTarget
			$ph.t_set = Set-ApTarget 0 $sg.alt $false
			$ph.t_set_hdg = Set-ApTarget 1 $newHdg $true
			$curHdg = $newHdg
			$tgt = $sg.alt; $hd = $newHdg; $ia = $iasTarget
			$toSec = [Math]::Max(300, 120 + [Math]::Abs($sg.alt - $r.alt) / 6.5)
			$w = Wait-Until { param($x) [Math]::Abs($x.alt - $tgt) -le $tolAlt -and [Math]::Abs($x.vs) -le 100 -and [Math]::Abs((AngDiff $x.hdgMag $hd)) -le 1.5 -and [Math]::Abs($x.ias - $ia) -le 3 } 8 $toSec
			$ph.t_settled = if ($w.ok) { $w.t } else { $null }
			$ph.halte_s = 30
			$w2 = Wait-Time 30
			End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w2.row
		}
		# Engkurve: Vollkreis 360 Grad rechts bei konstanter Hoehe; das Kursziel steht laufend 90 Grad voraus.
		$r = Get-Row
		$ph = New-Phase 'ap_engkurve' 'AP Engkurve 360 Grad' $r
		$ph.gross = [bool]$gross; $ph.athr = $true; $ph.alt_start = $r.alt; $ph.hdg_start = $curHdg; $ph.ias_soll = $iasTarget
		$ph.t_set = $r.t
		$rot = 0.0; $prevH = $r.hdgMag; $lastSet = -100.0
		while ($rot -lt 350) {
			$x = Get-Row
			if (-not $x) { Start-Sleep -Milliseconds 200; continue }
			Test-Abort $x
			if ($x.t - $ph.t_set -gt 300) { break }
			$rot += (AngDiff $x.hdgMag $prevH); $prevH = $x.hdgMag
			if ($x.t - $lastSet -ge 4) {
				[void](Set-ApTarget 1 ([int](Wrap360 ([Math]::Round($x.hdgMag + 90)))) $true)
				$lastSet = $x.t
			}
			Start-Sleep -Milliseconds 300
		}
		$ph.t_kreis_ende = (Get-Row).t
		[void](Set-ApTarget 1 $curHdg $true)
		$tgt = $ph.alt_start; $hd = $curHdg
		$w = Wait-Until { param($x) [Math]::Abs($x.alt - $tgt) -le $tolAlt -and [Math]::Abs($x.vs) -le 100 -and [Math]::Abs((AngDiff $x.hdgMag $hd)) -le 1.5 } 8 120
		$ph.t_settled = if ($w.ok) { $w.t } else { $null }
		$ph.halte_s = 20
		$w2 = Wait-Time 20
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w2.row
		# IAS-Sprung im Horizontalflug: erst minus, dann plus.
		foreach ($dl in @(-$iasDelta, $iasDelta)) {
			$r = Get-Row
			$ph = New-Phase 'ap_ias' ("AP IAS-Sprung $dl kt") $r
			$ph.gross = [bool]$gross; $ph.athr = $true; $ph.delta = $dl; $ph.alt_start = $r.alt; $ph.ias_alt = $iasTarget
			$iasTarget += $dl
			$ph.ias_soll = $iasTarget
			$ph.t_set = Set-ApTarget 2 $iasTarget $false
			$it = $iasTarget
			$w = Wait-Until { param($x) [Math]::Abs($x.ias - $it) -le 1 } 8 ([Math]::Max(90, 6 * [Math]::Abs($dl)))
			$ph.t_settled = if ($w.ok) { $w.t } else { $null }
			$ph.halte_s = 30
			$w2 = Wait-Time 30
			End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w2.row
		}
		# Zielwechsel mitten im Manoever: +1000 ft und +90 Grad, nach 10 s +2000 ft und +150 Grad gegenueber dem Ausgang.
		$r = Get-Row
		$ph = New-Phase 'ap_zielwechsel' 'AP Zielwechsel im Manoever' $r
		$alt0 = [int]([Math]::Round($r.alt / 100) * 100); $hdg0 = $curHdg
		$ph.gross = [bool]$gross; $ph.athr = $true; $ph.alt_start = $r.alt; $ph.alt0 = $alt0; $ph.hdg_start = $hdg0; $ph.ias_soll = $iasTarget
		$ph.t_set = Set-ApTarget 0 ($alt0 + 1000) $false
		[void](Set-ApTarget 1 ([int](Wrap360 ($hdg0 + 90))) $true)
		$elapsed = (Get-Row).t - $ph.t_set
		if ($elapsed -lt 10) { [void](Wait-Time (10 - $elapsed)) }
		$ph.t_set2 = Set-ApTarget 0 ($alt0 + 2000) $false
		$hdgEnd = [int](Wrap360 ($hdg0 + 150))
		[void](Set-ApTarget 1 $hdgEnd $true)
		$ph.ziel_alt = $alt0 + 2000; $ph.ziel_hdg = $hdgEnd
		$curHdg = $hdgEnd
		$tgt = $alt0 + 2000; $hd = $hdgEnd
		$w = Wait-Until { param($x) [Math]::Abs($x.alt - $tgt) -le $tolAlt -and [Math]::Abs($x.vs) -le 100 -and [Math]::Abs((AngDiff $x.hdgMag $hd)) -le 1.5 } 8 600
		$ph.t_settled = if ($w.ok) { $w.t } else { $null }
		$ph.halte_s = 20
		$w2 = Wait-Time 20
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w2.row
	}

	# ------------------------------------------------------------ Phase 3 (C): Wegpunktfolge
	# Route, Hoehen und Ablauf nach Testvorschrift C). Keine Abnahmekriterien: Die Wegpunktfolge (Button folgen) liefert dem Autopiloten nur Kurs und Hoehe.
	if ($OhneFuenfeck -and $abIdx -le 2 -and $bisIdx -ge 2) { Log 'Phase 3 Wegpunktfolge entfaellt laut Testauftrag' }
	if (-not $OhneFuenfeck -and $abIdx -le 2 -and $bisIdx -ge 2) {
		$r = Get-Row
		# Ausgangslage wie bei B): ruhiger Horizontalflug auf Klein 2000 ft / Gross 3000 ft mit der Reisegeschwindigkeit des Typs, AP + ALT + HDG + A/THR an.
		$routeAlt = $startAltitude
		$routeIas = if (-not [double]::IsNaN($AbnahmeIas)) { $AbnahmeIas } else { Get-TypeCruiseIas $r.title }
		if ($routeIas -le 0) { $routeIas = if ($abIdx -eq 2) { $resume.snap.ias } else { $r.ias } }
		if ($abIdx -eq 2) {
			Log 'Autopilot fuer Wiederaufnahme einschalten'
			[void](Set-AfAltVerified ([int]$routeAlt))
			[void](Set-AfHdgVerified ([int]([Math]::Round($resume.snap.hdgMag)) % 360))
			[void](Set-AfIasVerified ([int][Math]::Round($routeIas)))
			foreach ($n in $apButtons) { Ensure-AfOn $n $true }
			Start-Sleep 2
		} else {
			Log 'Ausgangslage Wegpunktfolge: Hoehe und IAS wie bei B) setzen'
			[void](Set-AfAltVerified ([int]$routeAlt))
			[void](Set-AfIasVerified ([int][Math]::Round($routeIas)))
		}
		Ensure-AthrOn
		Start-Sleep 3
		$ra = $routeAlt; $ri = $routeIas
		$calm = Wait-Until { param($x) [Math]::Abs($x.alt - $ra) -le 30 -and [Math]::Abs($x.vs) -le 100 -and [Math]::Abs($x.ias - $ri) -le 2 } 15 420
		Log ("Ausgangslage Wegpunktfolge: {0} ft, IAS {1} kt, ruhig nach {2} s: {3}" -f $ra, [Math]::Round($ri), [Math]::Round($calm.t), $calm.ok)
		$r = Get-Row
		$ph = New-Phase 'fuenfeck' 'Wegpunktfolge' $r
		$ph.athr = Get-AthrState
		$ph.gross = [bool]$gross
		$ph.zeitlimit_s = $RouteTimeoutSeconds
		$ph.ias_soll = [Math]::Round($routeIas)
		$ph.erster_punkt_m = $FirstPointMeters
		$ph.kante_m = $SideMeters
		$ph.kurs_start_true = $r.hdgTrue
		$wps = @(New-RouteC $r.lat $r.lon $r.hdgTrue $gross $FirstPointMeters $SideMeters)
		$ph.waypoints = $wps
		$ph.start_pos = [ordered]@{ lat = $r.lat; lon = $r.lon }
		$json = '[' + (($wps | ForEach-Object { '  { "lat": ' + $_.lat.ToString($inv) + ', "long": ' + $_.lon.ToString($inv) + ', "heightAboveGroundFeet": ' + $_.alt + ' }' }) -join ",`r`n") + ']'
		Set-Content -Path "$out\fuenfeck.json" -Value $json -Encoding ASCII
		Add-Type -AssemblyName Microsoft.VisualBasic
		$load = Start-Process powershell -WindowStyle Hidden -PassThru -ArgumentList '-NoProfile', '-Command', ". '$here\drv.ps1'; Click-Af 'laden'"
		Start-Sleep 4
		[Microsoft.VisualBasic.Interaction]::AppActivate($appProc.Id)
		Start-Sleep 1
		[System.Windows.Forms.SendKeys]::SendWait("$out\fuenfeck.json")
		Start-Sleep 1
		[System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
		$resolved = "$out\fuenfeck.resolved.json"
		$until = (Get-Date).AddSeconds(75)
		while (-not (Test-Path $resolved) -and (Get-Date) -lt $until) { Start-Sleep -Milliseconds 500 }
		if (-not (Test-Path $resolved)) {
			Log 'Keine neuen Gelaendehoehen; Route nicht gestartet. Weiter mit Harz.'
			End-Phase $ph 'nicht geflogen: Gelaendehoehen fehlen' (Get-Row)
		} else {
		$points = @((Get-Content $resolved -Raw | ConvertFrom-Json))
		if ($points.Count -ne 5) { throw 'Wegpunktfreigabe enthaelt nicht genau fuenf Punkte' }
		for ($k = 0; $k -lt 5; $k++) {
			$wps[$k].heightAboveGroundFeet = $points[$k].heightAboveGroundFeet
			$wps[$k].groundElevationFeet = $points[$k].groundElevationFeet
			$wps[$k].alt = $points[$k].alt
		}
		Click-Af 'folgen'
		Log 'Route geladen, Folgen gestartet'
		$idx = 0; $minD = 1e9; $pass = @()
		$wall = Get-Date; $t0 = (Get-Row).t
		while ($idx -lt 5) {
			if (((Get-Date) - $wall).TotalSeconds -gt $RouteTimeoutSeconds * 2) { throw 'Keine aktuelle Routentelemetrie' }
			Start-Sleep -Milliseconds 500
			$x = Get-Row
			if (-not $x) { continue }
			Test-Abort $x
			$d = Dist-M $x.lat $x.lon $wps[$idx].lat $wps[$idx].lon
			if ($d -lt $minD) { $minD = $d }
			if ($minD -lt 1500 -and $d -gt $minD + 300) {
				$pass += [ordered]@{ wp = $idx + 1; t = $x.t; min_m = [Math]::Round($minD, 0) }
				Log "Wegpunkt $($idx + 1) passiert, Abstand $([Math]::Round($minD)) m"
				$idx++; $minD = 1e9
			}
			if ($x.t - $t0 -gt $RouteTimeoutSeconds) { break }
		}
		# AutoFly schaltet folgen nach dem letzten Wegpunkt selbst aus; ein Klick wuerde es wieder einschalten und die Route neu starten.
		# Nur bei unvollstaendiger Route laeuft folgen noch. Meldet die Debugausgabe danach ein neues HDG:True, war es schon aus: erneut klicken.
		$hdgOn0 = Get-HdgOnCount
		if ($idx -lt 5) { Click-Af 'folgen' }
		if ((Get-HdgOnCount) -gt $hdgOn0) { Click-Af 'folgen'; Log 'folgen war schon aus und wurde zurueckgeschaltet' }
		Log 'Wegpunktfuehrung beendet; Kurs und Hoehe wieder frei setzbar'
		$ph.passiert = $pass
		$ph.route_completed = ($idx -eq 5)
		End-Phase $ph $(if ($idx -ge 5) { 'ok' } else { 'zeitueberschreitung' }) (Get-Row)
		}
	}

	# ------------------------------------------------------------ Phase 4: Gelaende-Hoehe ab Bad Grund
	if ($OhneGelaende -and $abIdx -le 3 -and $bisIdx -ge 3) { Log 'Phase 4 Auto-Hoehe entfaellt laut Testauftrag' }
	if (-not $OhneGelaende -and $abIdx -le 3 -and $bisIdx -ge 3) {
		$r = Get-Row
		# Ausgangslage D) (Nutzervorgabe): Versetzen nach Bad Grund auf 3000 ft, Kurs 90, Trimmung 0; Autopilot ALT 3000, HDG 90,
		# IAS = Vy des Typs (C172 80 kt), umgehend nach dem Versetzen eingeschaltet. Die Zielwerte stehen schon vor dem Versetzen in den Feldern.
		$terrIas = if (-not [double]::IsNaN($TerrainIas)) { $TerrainIas } else { Get-TypeApValue $r.title 'bestClimbSpeedKnots' }
		if ($terrIas -le 0) { $terrIas = Get-TypeApValue $r.title 'cruiseSpeedKnots' }
		if ($terrIas -le 0) { $terrIas = $r.ias }
		[void](Set-AfAltVerified ([int]$TerrainStartAltFeet))
		[void](Set-AfIasVerified ([int][Math]::Round($terrIas)))
		if (-not (Set-AfHdgVerified ([int]$TerrainHeading))) { throw 'Kurs fuer Gelaendeflug nicht gesetzt' }
		Log ("Ziele gesetzt: ALT {0} ft, HDG {1}, IAS {2} kt" -f [int]$TerrainStartAltFeet, [int]$TerrainHeading, [int][Math]::Round($terrIas))
		$r = Get-Row
		$decl = AngDiff $r.hdgTrue $r.hdgMag
		$tHdgTrue = ($TerrainHeading + $decl + 360) % 360
		Log ("Versetzen zum Harz: lat={0} lon={1} alt={2:N0} ft kurs(mag)={3:N0} IAS={4:N0} kt Schub={5:N0} % Trimmung=0" -f $TerrainLat, $TerrainLon, $TerrainStartAltFeet, $TerrainHeading, $terrIas, $TerrainStartThrottle)
		$apOn = {
			$okAp = Ensure-ApOnLogged 'AP' 'AP'
			$okAlt = Ensure-ApOnLogged 'ALT' 'ALT'
			$okHdg = Ensure-ApOnLogged 'HDG' 'HDG'
			Log ("AP nach dem Versetzen eingeschaltet: AP {0}, ALT {1}, HDG {2}" -f $okAp, $okAlt, $okHdg)
		}
		$near = Move-AirVerified $r $TerrainLat $TerrainLon $TerrainStartAltFeet $tHdgTrue $terrIas $TerrainStartThrottle 0 $apOn
		Ensure-AthrOn
		Log 'A/THR an'
		if ($near.simSeconds -le 0) { throw 'Simulatoruhr fuer den Harz-Test fehlt' }
		$ph = New-Phase 'gelaende' "Auto-Hoehe Bad Grund ($TerrainSeconds s ab Versatz)" $near
		$simStart = $near.simSeconds
		$ph.sim_start = $simStart
		Click-Af $amp
		$ph.t_auto_hoehe = (Get-Row).t
		Log-OperationLock 'Bedienelemente bei Auto-Hoehe'
		$ph.athr = $true
		$clock = @{ previous = -1 }
		try {
			$w = Wait-Until {
				param($x)
				$remaining = [Math]::Max(0, [Math]::Ceiling(($simStart + $TerrainSeconds - $x.simSeconds) / 60))
				if ($remaining -ne $clock.previous) {
					Log "Harz: noch $remaining min (Simulatorzeit ab Versatz)"
					$clock.previous = $remaining
				}
				$remaining -eq 0
			} 0 ($TerrainSeconds + 60)
		} finally { Click-Af $amp }
		Log-OperationLock 'Bedienelemente nach Auto-Hoehe'
		$ph.dauer_sim_s = $w.row.simSeconds - $simStart
		if (-not $w.ok) { End-Phase $ph 'Zeitueberschreitung Harz' $w.row; throw 'Geforderte Harz-Simulatorzeit nicht erreicht' }
		End-Phase $ph 'ok' $w.row
		# Nach Zeitablauf: Auto-Hoehe ist aus, die letzte Hoehe bleibt im Autopilot; Kurs von 90 auf 300 Grad drehen.
		$turnHdg = [int]$TerrainEndHeading
		if (Set-AfHdgVerified $turnHdg) { Log ("Kurs nach Auto-Hoehe: {0} Grad gesetzt, letzte Hoehe bleibt" -f $turnHdg) }
		else { Log "Warnung: Kurs $turnHdg nach der Auto-Hoehe nicht gesetzt" }
	}

	# ------------------------------------------------------------ Phase 5: Landung
	if ($bisIdx -lt 4) { $meta.status = 'ok'; return }
	$r = Get-Row
	if ($bisIdx -eq 4) {
		# Landeanflughoehe (PA) ueber der Bahn: Klein 1500 ft, Gross 3000 ft; EDDV-Bahn liegt auf 171 ft MSL, der Treiber nutzt MSL.
		$landAlt = if ($gross) { 3170 } else { 1670 }
		$landLat = if ($gross) { 52.446 } else { 52.446157 }
		$landLon = if ($gross) { 10.006 } else { 9.960958 }
		$trueHdg = 277
		if ($Ab -eq 'Landung' -or $OhneGelaende) {
			if ($PSBoundParameters.ContainsKey('LandingStartLat')) { $landLat = $LandingStartLat }
			if ($PSBoundParameters.ContainsKey('LandingStartLon')) { $landLon = $LandingStartLon }
			if ($PSBoundParameters.ContainsKey('LandingStartAltFeet')) { $landAlt = $LandingStartAltFeet }
			if ($PSBoundParameters.ContainsKey('LandingStartHeading')) { $trueHdg = $LandingStartHeading }
		}
		$landHdg = [int][Math]::Round($trueHdg - (AngDiff $r.hdgTrue $r.hdgMag))
		# Sollkurs (magnetisch) fuer die Stabilisierung vor dem Versatz, z. B. 270 wie am Ende des letzten Manoevers.
		if (-not [double]::IsNaN($LandingPrepHeadingMag)) { $landHdg = [int][Math]::Round($LandingPrepHeadingMag) }
		# Ohne Versatz gelten die aktuelle Hoehe und der aktuelle Kurs (Ende des letzten Manoevers), sofern nicht vorgegeben.
		if ($LandingNoMove) {
			if (-not $PSBoundParameters.ContainsKey('LandingStartAltFeet')) { $landAlt = [int]([Math]::Round($r.alt / 100) * 100) }
			if ([double]::IsNaN($LandingPrepHeadingMag)) { $landHdg = [int][Math]::Round($r.hdgMag) % 360 }
		}
		$prep = New-Phase 'vorversatz' 'Landevorbereitung AP/ALT/HDG/A-THR' $r
		if ($LandingNoMove -and $abIdx -lt 4) {
			Log "Landung ohne Versatz: Flug nach dem letzten Manoever ist stabil (AP/ALT/HDG laufen), aktuell $([Math]::Round($r.alt)) ft / $([Math]::Round($r.hdgMag)) Grad"
			$prep.stabil = Snap $r
		} else {
		if ($LandingStabilizeAfterMove) {
			Log ("Versatz EDDV: {0}, {1} ft MSL" -f $(if ($gross) { 'Katensen' } else { 'Burgdorf' }), $landAlt)
			$setup = if ($directLandingMove) { $resume.snap } else { Snap $r }
			$near = Move-AirVerified $r $landLat $landLon $landAlt $trueHdg $setup.ias $setup.thr $setup.trim
			$prep.luftversatz = Snap $near
			foreach ($n in @('ALT', 'HDG')) {
				# Nur ausschalten, wenn die Taste sicher als eingeschaltet gelesen wird; bei frischem AutoFly (Zustand nicht lesbar, Tasten aus)
				# schaltete der blinde Klick sie ein und der zweite Klick nach 15 s wieder aus (ALT/HDG waren dann aus).
				if ((Get-AfToggle $n) -ne $true) { continue }
				Click-Af $n
			}
			foreach ($n in @('AP')) { Ensure-AfOn $n $true }
			Ensure-AfOn 'Automatische Schubregelung' $true
			# Nach einem Simulator-Neustart koennen Klappen ausgefahren sein und am Boden nicht auf Klappenbefehle reagieren;
			# in der Luft fahren sie ein. Mit ausgefahrenen Klappen waere der Landetest nicht vergleichbar (Anflug beginnt mit Klappen 0).
			$beforeFlaps = Get-Row
			if ($beforeFlaps.flaps -ne 0) {
				Log "Klappen nach Luftversatz auf Stufe $($beforeFlaps.flaps): FLAPS_UP"
				Run-Probe @('gear', 'flapsup')
				$flapsUp = Wait-Until { param($x) $x.onGround -eq 0 -and $x.flaps -eq 0 } 3 45
				if (-not $flapsUp.ok) { throw 'Klappen nach dem Luftversatz nicht eingefahren' }
			}
			$landHdg = [int][Math]::Round($trueHdg - (AngDiff $near.hdgTrue $near.hdgMag))
		}
		Log 'Landevorbereitung: AP und A/THR, nach 15 s ALT/HDG'
		if ($LandingStabilizeAfterMove) {
			# AP und A/THR wurden nach dem Versatz bereits aktiviert.
		} elseif ($Ab -eq 'Landung') {
			foreach ($n in @('AP')) { Ensure-AfOn $n $true }
			Ensure-AfOn 'Automatische Schubregelung' $true
		} else {
			Click-Af 'ALT'
			Click-Af 'HDG'
		}
		[void](Wait-Time 15)
		if ($LandingStabilizeAfterMove) { Ensure-AfOn 'ALT' $true; Ensure-AfOn 'HDG' $true } else { Click-Af 'ALT'; Click-Af 'HDG' }
		if (-not (Set-AfAltVerified $landAlt) -or -not (Set-AfHdgVerified $landHdg)) { throw 'Landevorbereitung: Sollwerte nicht gesetzt' }
		if ($LandingStabilizeAfterMove) {
			# Das Eingabefeld kann den Fokus-Knopf erneut betaetigen: nach dem Setzen nur nachschalten, wenn sicher "aus" gelesen wird.
			Ensure-AfOn 'ALT' $false; Ensure-AfOn 'HDG' $false
		}
		$stableHold = if ($LandingStabilizeAfterMove) { 20 } else { 8 }
		$stableFlight = Wait-Until { param($x) $x.onGround -eq 0 -and [Math]::Abs($x.alt - $landAlt) -le 50 -and [Math]::Abs($x.vs) -le 150 -and [Math]::Abs((AngDiff $x.hdgMag $landHdg)) -le 3 } $stableHold 420
		if (-not $stableFlight.ok) { throw 'Flug fuer die Landevorbereitung nicht stabil' }
		$s = $stableFlight.row
		$prep.stabil = Snap $s
		if (-not $LandingStabilizeAfterMove -and -not $LandingNoMove) {
			Log ("Versatz EDDV: {0}, {1} ft" -f $(if ($gross) { 'Katensen' } else { 'Burgdorf' }), $landAlt)
			$near = Move-AirVerified $s $landLat $landLon $landAlt $trueHdg $s.ias $s.thr $s.elevTrim
			$prep.luftversatz = Snap $near
		} else {
			Log "Landevorbereitung: $stableHold s stabil bei $landAlt ft / $landHdg Grad magnetisch"
		}
		}
		$r = Get-Row
		End-Phase $prep 'ok' $r
	}
	$ph = New-Phase 'landung' 'Landung' $r
	$ph.athr = Get-AthrState
	$script:checkGround = $false
	Click-Af 'Auto-Landung'
	Start-Sleep 6
	$chosen = $null; $stable = 0; $last = -1; $wall = Get-Date
	# Ohne Versatz (und ohne ausdruecklich genannten Flughafen) gilt: naechster Flughafen mit ausreichender Bahn und ausreichendem Abstand.
	$icaoFilter = if ($LandingNoMove -and -not $PSBoundParameters.ContainsKey('LandingIcao')) { $null } else { $LandingIcao }
	$minDistanceNm = if (-not [double]::IsNaN($LandingMinDistanceNm)) { $LandingMinDistanceNm } elseif ($gross) { 15 } else { 8 }
	while (((Get-Date) - $wall).TotalSeconds -lt 120) {
		$rows = @(Get-AfAirportRows)
		if ($rows.Count -eq $last -and $rows.Count -gt 0) { $stable++ } else { $stable = 0 }
		$last = $rows.Count
		if ($stable -ge 3) {
			$cand = @()
			foreach ($row in $rows) {
				$len = $null
				for ($c = $row.Cells.Count - 1; $c -ge 1; $c--) {
					$n = ConvertTo-AfNumber $row.Cells[$c]
					if ($null -ne $n) { $len = $n; break }
				}
				if ($null -ne $len) {
					$dist = if ($row.Cells.Count -ge 3) { ConvertTo-AfNumber $row.Cells[$row.Cells.Count - 2] } else { $null }
					$cand += [pscustomobject]@{ Row = $row; Len = $len; Icao = $row.Cells[0]; Dist = $dist }
				}
			}
			if ($LandingNoMove -and -not $icaoFilter) {
				$chosen = @($cand | Where-Object { $_.Len -ge $MinRunwayMeters -and $null -ne $_.Dist -and $_.Dist -ge $minDistanceNm } | Sort-Object Dist) | Select-Object -First 1
				if (-not $chosen -and $stable -ge 12) {
					$chosen = @($cand | Where-Object { $_.Len -ge $MinRunwayMeters -and $null -ne $_.Dist } | Sort-Object Dist -Descending) | Select-Object -First 1
					if ($chosen) { Log "Kein Flughafen mit mindestens $minDistanceNm NM Abstand; nehme den entferntesten mit ausreichender Bahn." }
				}
			} else {
				$chosen = $cand | Where-Object { (-not $icaoFilter -or $_.Icao -eq $icaoFilter) -and $_.Len -ge $MinRunwayMeters } | Select-Object -First 1
			}
			if ($chosen -or $stable -ge 12) { break }
		}
		Start-Sleep 2
	}
	if (-not $chosen) {
		Log 'Airport-Liste:'; Get-AfAirportRows | ForEach-Object { Log ($_.Cells -join ' | ') }
		End-Phase $ph 'abgebrochen: kein Flugplatz' (Get-Row); throw 'Kein Flugplatz mit ausreichender Bahnlaenge gefunden'
	}
	$ph.icao = $chosen.Icao
	$ph.bahn_m = $chosen.Len
	$ph.zeile = $chosen.Row.Cells
	Log "Gewaehlt: $($chosen.Row.Cells -join ' | ')"
	$chosen.Row.Item.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
	Start-Sleep 1
	# Die OK-Taste erscheint nach der Auswahl nicht immer sofort; bis 15 s wiederholen.
	$ok = $null
	for ($try = 0; $try -lt 15 -and -not $ok; $try++) {
		$ok = Find-AfByName 'OK'
		if (-not $ok) { Start-Sleep 1 }
	}
	if (-not $ok) { throw 'Auto-Landung: OK-Taste im Flughafen-Dialog nicht gefunden' }
	$ok.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
	Log 'Auto-Landung gestartet'
	if ($Durchstarten) {
		# Teiltest F: Ausloeser herbeifuehren, Durchstarten und Steigflug auf die Zielhoehe pruefen.
		$ph.typ = 'durchstarten'
		$ph.name = 'Durchstarten'
		$ph.ueber_soll_ft = $DurchstartenUeberSollFeet
		$p3 = $null; $p5 = $null
		$planWait = Get-Date
		while ((-not $p3 -or -not $p5) -and ((Get-Date) - $planWait).TotalSeconds -lt 90) {
			$p3 = Get-AutoLandPoint 'P3'; $p5 = Get-AutoLandPoint 'P5'
			if (-not $p3 -or -not $p5) { Start-Sleep 1 }
		}
		if (-not $p3 -or -not $p5) { End-Phase $ph 'abgebrochen: kein Bahnplan' (Get-Row); throw 'Durchstarten: Anflugpunkte P3/P5 nicht im Debugprotokoll' }
		$goAroundTarget = $p5.alt + $(if ($gross) { 3000 } else { 2000 })
		Log ("Durchstarten-Test: P3 {0:N5}/{1:N5}, Zielhoehe {2:N0} ft MSL (Bahn {3:N0} ft + {4})" -f $p3.lat, $p3.lon, $goAroundTarget, $p5.alt, $(if ($gross) { 3000 } else { 2000 }))
		$approach = Wait-Until { param($x)
			$x.onGround -eq 0 -and (Dist-M $x.lat $x.lon $p3.lat $p3.lon) -le $DurchstartenAbstandP3Meters -and
			[Math]::Abs((AngDiff (Get-BearingDeg $x.lat $x.lon $p3.lat $p3.lon) $x.hdgTrue)) -le 60 } 0 $LandingTimeoutSeconds
		if (-not $approach.ok) { End-Phase $ph 'zeitueberschreitung: P3 nicht erreicht' $approach.row; throw 'Durchstarten: P3 nicht erreicht' }
		$x = $approach.row
		Log ("Durchstarten-Test: {0:N0} m vor P3, {1:N0} ft MSL, {2:N0} kt IAS; Flugzeug wird um {3:N0} ft angehoben" -f (Dist-M $x.lat $x.lon $p3.lat $p3.lon), $x.alt, $x.ias, $DurchstartenUeberSollFeet)
		$ph.t_angehoben = $x.t
		Run-Probe (@('air') + @($x.lat, $x.lon, ($x.alt + $DurchstartenUeberSollFeet), $x.hdgTrue, $x.ias, $x.thr, $x.elevTrim | ForEach-Object { $_.ToString($inv) }) + @('pos'))
		$w = Wait-Until { param($y) $y.t -gt $x.t -and $y.alt -ge $goAroundTarget - 75 -and $y.alt -le $goAroundTarget + 75 -and [Math]::Abs($y.vs) -le 150 } 20 $DurchstartenTimeoutSeconds
		if ($w.ok) { Log ("Durchstarten: Zielhoehe {0:N0} ft MSL erreicht und 20 s gehalten (t={1:N1} s)" -f $goAroundTarget, $w.t) }
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung: Zielhoehe nicht erreicht' }) $w.row
	}
	if (-not $Durchstarten) {
	$tdone = $null
	$w = Wait-Until { param($x) $x.onGround -eq 1 -and $x.agl -lt 20 -and $x.ias -gt 30 } 0 $LandingTimeoutSeconds
	if ($w.ok) {
		$ph.t_aufsetzen = $w.t
		Log "Aufgesetzt t=$([Math]::Round($w.t,1)) s, IAS $([Math]::Round($w.row.ias)) kt"
		$atrLandingFlaps = if ($r.title -match 'ATR 72-600') { 2 } elseif ($r.title -match 'ATR 42-600') { 3 } else { 0 }
		if ($atrLandingFlaps -gt 0 -and ($w.row.gearCenter -lt 0.99 -or $w.row.gearLeft -lt 0.99 -or $w.row.gearRight -lt 0.99 -or $w.row.flaps -lt $atrLandingFlaps)) {
			throw 'ATR-Bodenkontakt ohne vollstaendige Landekonfiguration'
		}
		$w = Wait-Until { param($x) $x.onGround -eq 1 -and $x.gs -lt 3 } 10 300
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung: kein Stillstand' }) $w.row
	} else {
		End-Phase $ph 'zeitueberschreitung: nicht aufgesetzt' $w.row
	}
	}
	$meta.status = if (@($phases | Where-Object { $_.ergebnis -ne 'ok' }).Count) { 'unvollstaendig: siehe Phasen' } else { 'ok' }
}
catch {
	if ($AskBeforeAbort -and $phases.Count -gt 0 -and -not $script:abortApproved) {
		[void](Wait-TestDecision $_.Exception.Message $false)
	}
	$meta.status = "abgebrochen: $($_.Exception.Message)"
	Log "ABBRUCH: $($_.Exception.Message)"
	$lr = $null; try { $lr = Get-Row } catch { }
	if ($lr -and $phases.Count -gt 0 -and $null -eq $phases[$phases.Count - 1].t1) { $phases[$phases.Count - 1].t1 = $lr.t; $phases[$phases.Count - 1].ergebnis = 'abgebrochen' }
}
finally {
	try { Save-Meta } catch [IO.IOException] { Log "WARNUNG: Phasenprotokoll nicht gespeichert: $($_.Exception.Message)" }
	Start-Sleep 2
	# Teillauf (-Bis): Das Flugzeug ist beim Beenden von AutoFly noch in der Luft und fliegt sonst unkontrolliert weiter.
	$endRow = $null; try { $endRow = Get-Row } catch { }
	$airborneAtEnd = ($null -ne $endRow -and ($endRow.onGround -ne 1 -or $endRow.gs -ge 3))
	$keepFlying = ($WeiterFliegen -or $Bis -ne 'Landung') -and $airborneAtEnd -and $meta.status -notlike 'abgebrochen:*' -and $meta.status -notlike 'unvollstaendig:*'
	Stop-Tracked
	if ($keepFlying) {
		Log 'Weiter fliegen: AutoFly laeuft weiter, das Flugzeug bleibt in der Luft (Aufzeichnung beendet)'
		if ($appProc) { Set-Content "$env:TEMP\autofly_flugtest_weiter.pid" $appProc.Id }
	}
	elseif ($appProc -and -not $appProc.HasExited) { Stop-Process -Id $appProc.Id }
	if (-not $keepFlying -and $airborneAtEnd -and $meta.status -notlike 'abgebrochen:*' -and $meta.status -notlike 'unvollstaendig:*') {
		try {
			Log 'Lauf beendet in der Luft: Flugzeug per Reset auf die Startbahn setzen (kein repair)'
			if ($script:pausedForDecision) { Run-Probe @('pause', 'off') }
			Run-Probe @('reset')
			Run-Probe @('reset')
			Run-Probe @('gear', 'read')
		} catch { Log "WARNUNG: Sichern nach Lauf fehlgeschlagen: $($_.Exception.Message)" }
	}
	if ($meta.status -like 'abgebrochen:*' -or ($meta.status -like 'unvollstaendig:*' -and
		($null -eq $w -or -not $w.row -or $w.row.onGround -ne 1 -or $w.row.gs -ge 3))) {
		try {
			Log 'Abbruchbehandlung: Simulatorflug sichern, kein MSFS-Neustart'
			if ($script:pausedForDecision) { Run-Probe @('pause', 'off') }
			Run-Probe @('repair')
			Run-Probe @('reset')
			Run-Probe @('reset')
			Run-Probe @('gear', 'read')
		} catch { Log "WARNUNG: Abbruchbehandlung fehlgeschlagen: $($_.Exception.Message)" }
	}
	if (Test-Path "$out\debug_raw.txt") {
		$ids = @(); if ($appProc) { $ids += "$($appProc.Id)" }
		Get-Content "$out\debug_raw.txt" -Encoding UTF8 | Where-Object { $ids -contains ($_ -split "`t")[0] } | Set-Content "$out\app-debug.log" -Encoding UTF8
		Remove-Item "$out\debug_raw.txt" -Force
	}
	Set-Location $repo
	Log "Protokoll wird erstellt: $out"
	python "$here\Bericht.py" "$out"
	python "$here\Testablauf.py" "$out"
}
