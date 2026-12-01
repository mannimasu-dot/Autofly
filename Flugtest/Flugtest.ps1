# AutoFly Standard-Flugtest (siehe Testvorschrift.md). Nur ASCII, damit Windows PowerShell 5.1 die Datei korrekt liest.
# Start -> 1500 ft -> 6 Manoever -> Fuenfeck-Route -> 10 min Gelaende-Hoehe -> Landung, ohne Neustart und ohne Nutzereingriff.
# Wiederholung ab einer Phase (z.B. nach Absturz bei der Landung): -Ab Landung  (Flugzeug wird fliegend in den Zustand
# zu Beginn dieser Phase versetzt, Zustand aus dem Referenzprotokoll; ohne -Referenz wird das neueste passende Protokoll genommen).
param(
	[ValidateSet('Start', 'Manoever', 'Fuenfeck', 'Gelaende', 'Landung')][string]$Ab = 'Start',
	[ValidateSet('Start', 'Manoever', 'Fuenfeck', 'Gelaende', 'Landung')][string]$Bis = 'Landung',
	[string]$Schritte = '1,2,3,4,5,6',
	[string]$Hoehen = '',
	[string]$Profil = '',
	[string]$Referenz = '',
	[string]$Zusatz = '',
	[switch]$SkipBuild,
	[switch]$ClickAutoThrottle,
	[double]$Trim = 3.0,
	[double]$Flaps = -1,
	[int]$TerrainSeconds = 600,
	[double]$TerrainHeading = 90,
	[double]$TerrainLat = 51.84,
	[double]$TerrainLon = 9.95,
	[double]$TerrainStartAltFeet = 3000,
	[double]$MinRunwayMeters = 1000,
	[double]$SideMeters = 10000,
	[int]$RouteTimeoutSeconds = 900,
	[double]$ResumeMinAltFeet = 3000,
	[double]$FirstPointMeters = 10000,
	[int]$LandingTimeoutSeconds = 1500,
	[string]$LandingIcao = '',
	[double]$LandingStartLat = [double]::NaN,
	[double]$LandingStartLon = [double]::NaN,
	[double]$LandingStartAltFeet = [double]::NaN,
	[double]$LandingStartHeading = [double]::NaN,
	[int]$LogSeconds = 6000
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$repo = Split-Path -Parent $here
. "$here\drv.ps1"
$inv = [Globalization.CultureInfo]::InvariantCulture
$order = @('Start', 'Manoever', 'Fuenfeck', 'Gelaende', 'Landung')
$abIdx = [Array]::IndexOf($order, $Ab)
$bisIdx = [Array]::IndexOf($order, $Bis)
$stepList = @($Schritte -split '[,; ]+' | Where-Object { $_ } | ForEach-Object { [int]$_ })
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
function Save-Meta { $meta | ConvertTo-Json -Depth 8 | Set-Content -Path "$out\phasen.json" -Encoding UTF8 }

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
function Dist-M([double]$lat1, [double]$lon1, [double]$lat2, [double]$lon2) {
	$dn = ($lat2 - $lat1) * 111320.0
	$de = ($lon2 - $lon1) * 111320.0 * [Math]::Cos(($lat1 + $lat2) / 2 * [Math]::PI / 180)
	return [Math]::Sqrt($dn * $dn + $de * $de)
}
function Move-Pt([double]$lat, [double]$lon, [double]$brg, [double]$m) {
	$b = $brg * [Math]::PI / 180
	return @{ lat = $lat + $m * [Math]::Cos($b) / 111320.0; lon = $lon + $m * [Math]::Sin($b) / (111320.0 * [Math]::Cos($lat * [Math]::PI / 180)) }
}
function Snap($r) {
	return [ordered]@{ lat = $r.lat; lon = $r.lon; alt = $r.alt; agl = $r.agl; hdgTrue = $r.hdgTrue; hdgMag = $r.hdgMag; ias = $r.ias
		thr = $r.thr; trim = $r.elevTrim; flaps = $r.flaps }
}

$script:airborne = $false
$script:checkGround = $true
$script:phaseName = ''
function Test-Abort($r) {
	if (-not (Get-Process AutoFly -ErrorAction SilentlyContinue)) { throw "AutoFly beendet (Phase $script:phaseName)" }
	if ($r -and $r.agl -gt 150) { $script:airborne = $true }
	if ($r -and $script:checkGround -and $script:airborne -and $r.onGround -eq 1 -and $r.gs -gt 20) {
		throw "Bodenkontakt in Phase $script:phaseName (Absturz?)"
	}
}

# Wartet (Simulatorzeit), bis Bedingung $Cond fuer $Hold Sekunden erfuellt ist; liefert ok/t/row
function Wait-Until([scriptblock]$Cond, [double]$Hold, [double]$Timeout) {
	$t0 = $null; $since = $null; $wall = Get-Date
	while ($true) {
		Start-Sleep -Milliseconds 500
		$r = Get-Row
		if (-not $r) { continue }
		Test-Abort $r
		if ($null -eq $t0) { $t0 = $r.t }
		if (& $Cond $r) {
			if ($null -eq $since) { $since = $r.t }
			if ($r.t - $since -ge $Hold) { return @{ ok = $true; t = $r.t; row = $r } }
		} else { $since = $null }
		if ($r.t - $t0 -ge $Timeout -or ((Get-Date) - $wall).TotalSeconds -gt $Timeout * 3) { return @{ ok = $false; t = $r.t; row = $r } }
	}
}
function Wait-Time([double]$Seconds) { Wait-Until { param($r) $false } 0 $Seconds }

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
	return [bool]($ClickAutoThrottle -or ([string]$meta.flugzeug -match 'Vision Jet|SF50|Longitude|A310'))
}
# Schaltet eine Taste ein. Ist der Zustand nicht lesbar, wird nur bei $assumeOff geklickt.
function Ensure-AfOn([string]$name, [bool]$assumeOff) {
	$s = Get-AfToggle $name
	if ($s -eq $true) { return }
	if ($s -eq $false -or $assumeOff) { Click-Af $name; Start-Sleep -Milliseconds 700 }
}

$amp = 'Auto-H' + [char]0xF6 + 'he'
$apButtons = @('AP', 'ALT', 'HDG', 'LVL')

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
	}
	$meta.referenz = $refDir
	Log "Wiederaufnahme ab $Ab, Referenz: $refDir"
}

# ---------------------------------------------------------------- Vorbereitung
$procs = @()
function Stop-Tracked { foreach ($p in $script:procs) { try { Stop-Process -Id $p -ErrorAction SilentlyContinue } catch { } } }
function Run-Probe([string[]]$a) { & $probe @a | Out-Null }

try {
	Get-Process AutoFly, probe -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.Id }
	Start-Sleep 2
	Set-Location $repo
	if (-not $SkipBuild) {
		Log 'Build AutoFly'
		$b = dotnet build AutoFly.csproj -c Debug -p:Platform=x64 --nologo -v q 2>&1 | Select-String 'error|Fehler'
		if ($LASTEXITCODE -ne 0) { $b | Select-Object -First 5 | ForEach-Object { Log $_.Line }; throw 'BUILD FAILED' }
	}
	if (-not (Test-Path $probe) -or (Get-Item "$here\Probe\Logger.cs").LastWriteTime -gt (Get-Item $probe).LastWriteTime) {
		Log 'Build Probe'
		dotnet build "$here\Probe\probe.csproj" -c Release -p:Platform=x64 --nologo -v q 2>&1 | Out-Null
		if (-not (Test-Path $probe)) { throw 'Probe-Build fehlgeschlagen' }
	}

	Log 'Simulator: Reparatur und Zuruecksetzen'
	Run-Probe @('repair'); Start-Sleep 2
	Run-Probe @('reset'); Start-Sleep 4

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
	$appProc = Start-Process $app -PassThru
	Set-Location $out
	Start-Sleep 14
	Run-Probe @('reset', "$Trim", "$Flaps")
	Start-Sleep 10

	$logger = Start-Process $probe -ArgumentList "`"$out\flugdaten.csv`"", "$LogSeconds" -PassThru -WindowStyle Hidden
	$procs += $logger.Id
	$r = $null
	for ($i = 0; $i -lt 40 -and -not $r; $i++) { Start-Sleep 1; $r = Get-Row }
	if (-not $r) { throw 'Keine Telemetrie vom Logger' }

	if ($resume) {
		$s = $resume.snap
		Log ("Flugzeug fliegend setzen: lat={0} lon={1} alt={2:N0} ft hdg={3:N0} ias={4:N0} kt" -f $s.lat, $s.lon, $s.alt, $s.hdgTrue, $s.ias)
		$hold = Start-Process $probe -ArgumentList 'hold', "$($s.thr.ToString($inv))", '45' -PassThru -WindowStyle Hidden
		$procs += $hold.Id
		Run-Probe @('air', "$($s.lat.ToString($inv))", "$($s.lon.ToString($inv))", "$($s.alt.ToString($inv))", "$($s.hdgTrue.ToString($inv))",
			"$($s.ias.ToString($inv))", "$($s.thr.ToString($inv))", "$($s.trim.ToString($inv))")
		Start-Sleep 2
		Run-Probe @('ie', 'SF50_HANDLING_LANDING_GEAR_LEVER', '0')
		Start-Sleep 2
	}

	$r = Get-Row
	$meta.flugzeug = $r.title
	Save-Meta
	Log "Flugzeug: $($r.title)"
	if (-not $resume) { Start-Sleep 3 }
	$r = Get-Row

	# ------------------------------------------------------------ Phase 1: Start bis 1500 ft
	if ($abIdx -le 0) {
		$ph = New-Phase 'start' 'Start bis 1500 ft' $r
		for ($i = 1; $i -le 3; $i++) {
			Click-Af 'Auto-Start'
			Log "Auto-Start geklickt ($i)"
			Start-Sleep 25
			$r = Get-Row
			if ($r.ias -gt 5 -or $r.thr -gt 5) { break }
		}
		$w = Wait-Until { param($x) $x.agl -ge 250 } 0 300
		if (-not $w.ok) { End-Phase $ph 'abgebrochen: kein Start' $w.row; throw 'Start wurde nicht ausgefuehrt (Klick zu frueh / Telemetrie?)' }
		$ph.t_handover = $w.t
		if (-not (Set-AfAltVerified 1500)) { Log 'WARNUNG: Zielhoehe 1500 konnte nicht gesetzt werden' }
		if ($ClickAutoThrottle) { Ensure-AfOn 'Automatische Schubregelung' $true }
		$ph.athr = Get-AthrState
		$w = Wait-Until { param($x) [Math]::Abs($x.alt - 1500) -le 50 -and [Math]::Abs($x.vs) -le 150 } 10 400
		$ph.t_settled = if ($w.ok) { $w.t } else { $null }
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w.row
	}

	# ------------------------------------------------------------ Phase 2: Manoever
	$steps = @(
		@{ alt = 1000; hdg = 60 }, @{ alt = 1500; hdg = $null }, @{ alt = 2000; hdg = 180 },
		@{ alt = 3000; hdg = $null }, @{ alt = 2000; hdg = 0 }, @{ alt = 500; hdg = 180 })
	# -Hoehen '10000,3000': eigene Zielhoehen (Kurs bleibt) statt der sechs Standardmanoever; -Schritte waehlt dann aus dieser Liste.
	if ($Hoehen) {
		$steps = @($Hoehen -split '[,; ]+' | Where-Object { $_ } | ForEach-Object { @{ alt = [int]$_; hdg = $null } })
		if (-not $PSBoundParameters.ContainsKey('Schritte')) { $stepList = @(1..$steps.Count) }
	}
	$r = Get-Row
	$curHdg = [int][Math]::Round($r.hdgMag) % 360
	if ($abIdx -eq 1) {
		$s = $resume.snap
		Log 'Autopilot fuer Wiederaufnahme einschalten'
		$curHdg = [int]([Math]::Round($s.hdgMag)) % 360
		[void](Set-AfAltVerified ([int]([Math]::Round($s.alt / 100) * 100)))
		[void](Set-AfHdgVerified $curHdg)
		foreach ($n in $apButtons) { Ensure-AfOn $n $true }
		if ($resume.athr -eq $true -or $ClickAutoThrottle) { Ensure-AfOn 'Automatische Schubregelung' $true }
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
	if ($abIdx -le 1 -and $bisIdx -ge 1) {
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
			if (-not (Set-AfAltVerified $st.alt)) { Log "WARNUNG: Hoehe $($st.alt) nicht gesetzt" }
			if ($null -ne $st.hdg) {
				if (-not (Set-AfHdgVerified $st.hdg)) { Log "WARNUNG: Kurs $($st.hdg) nicht gesetzt" }
				$curHdg = $st.hdg
			}
			$ph.hdg_soll = $curHdg
			$tgt = $st.alt; $hd = $curHdg
			$toSec = [Math]::Max(300, 150 + [Math]::Abs($st.alt - $r.alt) / 1000 * 80)
			$w = Wait-Until { param($x) [Math]::Abs($x.alt - $tgt) -le 30 -and [Math]::Abs($x.vs) -le 100 -and [Math]::Abs((AngDiff $x.hdgMag $hd)) -le 3 } 8 $toSec
			$ph.t_settled = if ($w.ok) { $w.t } else { $null }
			$w2 = Wait-Time 20
			End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung' }) $w2.row
		}
	}

	# ------------------------------------------------------------ Phase 3: Fuenfeck-Route
	if ($abIdx -le 2 -and $bisIdx -ge 2) {
		$r = Get-Row
		if ($abIdx -eq 2) {
			Log 'Autopilot fuer Wiederaufnahme einschalten'
			[void](Set-AfAltVerified ([int]([Math]::Round($resume.snap.alt / 100) * 100)))
			[void](Set-AfHdgVerified ([int]([Math]::Round($resume.snap.hdgMag)) % 360))
			foreach ($n in $apButtons) { Ensure-AfOn $n $true }
			if ($resume.athr -eq $true -or $ClickAutoThrottle) { Ensure-AfOn 'Automatische Schubregelung' $true }
			Start-Sleep 5
			$r = Get-Row
		}
		$ph = New-Phase 'fuenfeck' 'Fuenfeck-Route' $r
		$ph.athr = Get-AthrState
		$rad = $SideMeters / (2 * [Math]::Sin([Math]::PI / 5))
		$c = Move-Pt $r.lat $r.lon $r.hdgTrue ($rad + $FirstPointMeters)
		$alts = @(1500, 2000, 1200, 2500, 1800)
		$wps = @()
		for ($k = 0; $k -lt 5; $k++) {
			$p = Move-Pt $c.lat $c.lon ($r.hdgTrue + 180 + 72 * $k) $rad
			$wps += [ordered]@{ lat = [Math]::Round($p.lat, 6); lon = [Math]::Round($p.lon, 6); alt = $alts[$k] }
		}
		$ph.waypoints = $wps
		$ph.start_pos = [ordered]@{ lat = $r.lat; lon = $r.lon }
		$json = '[' + (($wps | ForEach-Object { '  { "lat": ' + $_.lat.ToString($inv) + ', "long": ' + $_.lon.ToString($inv) + ', "alt": ' + $_.alt + ' }' }) -join ",`r`n") + ']'
		Set-Content -Path "$out\fuenfeck.json" -Value $json -Encoding ASCII
		Add-Type -AssemblyName Microsoft.VisualBasic
		$load = Start-Process powershell -WindowStyle Hidden -PassThru -ArgumentList '-NoProfile', '-Command', ". '$here\drv.ps1'; Click-Af 'laden'"
		Start-Sleep 4
		[Microsoft.VisualBasic.Interaction]::AppActivate($appProc.Id)
		Start-Sleep 1
		[System.Windows.Forms.SendKeys]::SendWait("$out\fuenfeck.json")
		Start-Sleep 1
		[System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
		Start-Sleep 4
		Click-Af 'folgen'
		Log 'Route geladen, Folgen gestartet'
		$idx = 0; $minD = 1e9; $pass = @()
		$wall = Get-Date; $t0 = $r.t
		while ($idx -lt 5) {
			Start-Sleep -Milliseconds 500
			$x = Get-Row
			if (-not $x) { continue }
			Test-Abort $x
			$d = Dist-M $x.lat $x.lon $wps[$idx].lat $wps[$idx].lon
			if ($d -lt $minD) { $minD = $d }
			if ($d -le 400 -or ($minD -lt 1500 -and $d -gt $minD + 300)) {
				$pass += [ordered]@{ wp = $idx + 1; t = $x.t; min_m = [Math]::Round($minD, 0) }
				Log "Wegpunkt $($idx + 1) passiert, Abstand $([Math]::Round($minD)) m"
				$idx++; $minD = 1e9
			}
			if ($x.t - $t0 -gt $RouteTimeoutSeconds -or ((Get-Date) - $wall).TotalSeconds -gt 1500) { break }
		}
		$ph.passiert = $pass
		End-Phase $ph $(if ($idx -ge 5) { 'ok' } else { 'zeitueberschreitung' }) (Get-Row)
	}

	# ------------------------------------------------------------ Phase 4: Gelaende-Hoehe, 10 Minuten
	if ($abIdx -le 3 -and $bisIdx -ge 3) {
		$r = Get-Row
		if ($abIdx -eq 3) {
			Log 'Autopilot fuer Wiederaufnahme einschalten'
			[void](Set-AfAltVerified ([int]([Math]::Round($resume.snap.alt / 100) * 100)))
			foreach ($n in $apButtons) { Ensure-AfOn $n $true }
			if ($resume.athr -eq $true -or $ClickAutoThrottle) { Ensure-AfOn 'Automatische Schubregelung' $true }
			Start-Sleep 5
			$r = Get-Row
		}
		# Kueste ist fuer die Gelaenderegelung ungeeignet: Versetzen ueber den Harz (Westrand, Kurs Ost ueber den Brocken)
		$decl = ($r.hdgTrue - $r.hdgMag + 540) % 360 - 180
		$tHdgTrue = ($TerrainHeading + $decl + 360) % 360
		Log ("Versetzen zum Harz: lat={0} lon={1} alt={2:N0} ft kurs(mag)={3:N0}" -f $TerrainLat, $TerrainLon, $TerrainStartAltFeet, $TerrainHeading)
		$hold = Start-Process $probe -ArgumentList 'hold', "$($r.thr.ToString($inv))", '45' -PassThru -WindowStyle Hidden
		$procs += $hold.Id
		Run-Probe @('air', "$($TerrainLat.ToString($inv))", "$($TerrainLon.ToString($inv))", "$($TerrainStartAltFeet.ToString($inv))", "$($tHdgTrue.ToString($inv))",
			"$($r.ias.ToString($inv))", "$($r.thr.ToString($inv))", "$($r.elevTrim.ToString($inv))")
		Start-Sleep 2
		[void](Set-AfAltVerified ([int]$TerrainStartAltFeet))
		[void](Set-AfHdgVerified ([int]$TerrainHeading))
		foreach ($n in $apButtons) { Ensure-AfOn $n $true }
		Start-Sleep 8
		$r = Get-Row
		$ph = New-Phase 'gelaende' 'Gelaende-Hoehe 10 min' $r
		$ph.athr = Get-AthrState
		Click-Af $amp
		Log 'Auto-Hoehe eingeschaltet'
		Start-Sleep 3
		if (-not (Set-AfHdgVerified ([int]$TerrainHeading))) { Log 'WARNUNG: Kurs fuer Gelaendeflug nicht gesetzt' }
		$w = Wait-Time $TerrainSeconds
		End-Phase $ph 'ok' $w.row
	}

	# ------------------------------------------------------------ Phase 5: Landung
	if ($bisIdx -lt 4) { $meta.status = 'ok'; return }
	$r = Get-Row
	$ph = New-Phase 'landung' 'Landung' $r
	$ph.athr = Get-AthrState
	$script:checkGround = $false
	Click-Af 'Auto-Landung'
	Start-Sleep 6
	$chosen = $null; $stable = 0; $last = -1; $wall = Get-Date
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
				if ($null -ne $len) { $cand += [pscustomobject]@{ Row = $row; Len = $len; Icao = $row.Cells[0] } }
			}
			if ($resume -and $resume.icao) { $chosen = $cand | Where-Object { $_.Icao -eq $resume.icao } | Select-Object -First 1 }
			if (-not $chosen) { $chosen = $cand | Where-Object { $_.Len -ge $MinRunwayMeters } | Select-Object -First 1 }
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
	$ok = Find-AfByName 'OK'
	$ok.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
	Log 'Auto-Landung gestartet'
	$tdone = $null
	$w = Wait-Until { param($x) $x.onGround -eq 1 -and $x.agl -lt 20 -and $x.ias -gt 30 } 0 $LandingTimeoutSeconds
	if ($w.ok) {
		$ph.t_aufsetzen = $w.t
		Log "Aufgesetzt t=$([Math]::Round($w.t,1)) s, IAS $([Math]::Round($w.row.ias)) kt"
		$w = Wait-Until { param($x) $x.onGround -eq 1 -and $x.gs -lt 3 } 10 300
		End-Phase $ph $(if ($w.ok) { 'ok' } else { 'zeitueberschreitung: kein Stillstand' }) $w.row
	} else {
		End-Phase $ph 'zeitueberschreitung: nicht aufgesetzt' $w.row
	}
	$meta.status = 'ok'
}
catch {
	$meta.status = "abgebrochen: $($_.Exception.Message)"
	Log "ABBRUCH: $($_.Exception.Message)"
	$lr = $null; try { $lr = Get-Row } catch { }
	if ($lr -and $phases.Count -gt 0 -and $null -eq $phases[$phases.Count - 1].t1) { $phases[$phases.Count - 1].t1 = $lr.t; $phases[$phases.Count - 1].ergebnis = 'abgebrochen' }
}
finally {
	Save-Meta
	Start-Sleep 2
	Stop-Tracked
	Get-Process AutoFly, probe -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.Id }
	if (Test-Path "$out\debug_raw.txt") {
		$ids = @(); if ($appProc) { $ids += "$($appProc.Id)" }
		Get-Content "$out\debug_raw.txt" -Encoding UTF8 | Where-Object { $ids -contains ($_ -split "`t")[0] } | Set-Content "$out\app-debug.log" -Encoding UTF8
		Remove-Item "$out\debug_raw.txt" -Force
	}
	Remove-Item "$out\flugdaten.dbg" -Force -ErrorAction SilentlyContinue
	Set-Location $repo
	Log "Protokoll wird erstellt: $out"
	python "$here\Bericht.py" "$out"
}
