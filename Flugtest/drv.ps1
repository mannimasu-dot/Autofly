# UI-Automation-Hilfen fuer AutoFly (nur ASCII, damit Windows PowerShell 5.1 die Datei korrekt liest)
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes,System.Windows.Forms
$script:AE = [System.Windows.Automation.AutomationElement]

function Get-AfWin {
	$p = (Get-Process AutoFly -ErrorAction Stop | Select-Object -First 1).Id
	$script:AE::RootElement.FindFirst('Children', (New-Object System.Windows.Automation.PropertyCondition($script:AE::ProcessIdProperty, $p)))
}

function Find-AfByName([string]$name) {
	$w = Get-AfWin
	$w.FindFirst('Descendants', (New-Object System.Windows.Automation.PropertyCondition($script:AE::NameProperty, $name)))
}

function Click-Af([string]$name) {
	# UIA liefert gelegentlich kurzzeitig keinen Treffer; deshalb einige Wiederholungen.
	# Gesperrte Tasten (z. B. AP am Boden, Wegpunkt-Tasten ohne Wegpunkte) werden bis zur Freigabe abgewartet (App gleicht alle 500 ms ab).
	$b = $null
	for ($i = 0; $i -lt 24 -and -not $b; $i++) {
		$b = Find-AfByName $name
		if ($b -and -not $b.Current.IsEnabled) { $b = $null }
		if (-not $b) { Start-Sleep -Milliseconds 750 }
	}
	if (-not $b) { throw "button $name not found or disabled" }
	$b.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
}

function Get-AfEdits {
	$w = Get-AfWin
	$w.FindAll('Descendants', (New-Object System.Windows.Automation.PropertyCondition($script:AE::ControlTypeProperty, [System.Windows.Automation.ControlType]::Edit)))
}

# Index 0 = Zielhoehe, 1 = Zielkurs
function Set-AfEdit([int]$idx, [string]$text) {
	$e = (Get-AfEdits)[$idx]
	$e.SetFocus()
	Start-Sleep -Milliseconds 150
	$e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($text)
	Start-Sleep -Milliseconds 100
	# Der Enter-Handler der App gibt den Fokus ab; ein verlorener Tastendruck wird wiederholt.
	for ($k = 0; $k -lt 4; $k++) {
		[System.Windows.Forms.SendKeys]::SendWait("{ENTER}")
		Start-Sleep -Milliseconds 250
		if (-not $e.Current.HasKeyboardFocus) { break }
	}
}

function Get-AfEditNumber([int]$idx) {
	$txt = (Get-AfEdits)[$idx].GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value
	$m = [regex]::Match([string]$txt, '-?\d+')
	if ($m.Success) { return [int]$m.Value }
	return $null
}

# Setzt ein Eingabefeld und prueft den angezeigten Wert (die Felder sind waehrend des Autostarts gesperrt).
function Set-AfEditVerified([int]$idx, [int]$value, [bool]$circular = $false, [int]$tries = 8) {
	for ($i = 0; $i -lt $tries; $i++) {
		try { Set-AfEdit $idx "$value" } catch { }
		Start-Sleep -Milliseconds 400
		try {
			$v = Get-AfEditNumber $idx
			if ($null -ne $v) {
				$d = if ($circular) { (($v - $value) % 360 + 360) % 360 } else { $v - $value }
				if ($d -eq 0) { return $true }
			}
		} catch { }
		Start-Sleep -Milliseconds 1500
	}
	return $false
}

function Set-AfAltVerified([int]$v, [int]$tries = 8) { Set-AfEditVerified 0 $v $false $tries }
function Set-AfHdgVerified([int]$v) { Set-AfEditVerified 1 $v $true }
# Index 2 = Ziel-IAS (nach dem Zielkurs-Feld)
function Set-AfIasVerified([int]$v, [int]$tries = 8) { Set-AfEditVerified 2 $v $false $tries }

# Liste der Flugplaetze im Auswahldialog: je Zeile Zellentexte (ICAO, Name, Entfernung, Bahnlaenge)
function Get-AfAirportRows {
	$w = Get-AfWin
	$tc = New-Object System.Windows.Automation.PropertyCondition($script:AE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ListItem)
	foreach ($it in $w.FindAll('Descendants', $tc)) {
		$cells = New-Object System.Collections.ArrayList
		[void]$cells.Add([string]$it.Current.Name)
		foreach ($k in $it.FindAll('Children', [System.Windows.Automation.Condition]::TrueCondition)) {
			[void]$cells.Add([string]$k.Current.Name)
		}
		[pscustomobject]@{ Item = $it; Cells = $cells.ToArray() }
	}
}

# Zahl im deutschen oder englischen Format ("2.440", "12,3") in double wandeln
function ConvertTo-AfNumber([string]$text) {
	$t = $text.Trim()
	if ($t -match '^\d{1,3}(\.\d{3})+$') { $t = $t -replace '\.', '' }
	elseif ($t -match '^\d{1,3}(,\d{3})+$') { $t = $t -replace ',', '' }
	else { $t = $t -replace ',', '.' }
	$v = 0.0
	if ([double]::TryParse($t, [Globalization.NumberStyles]::Float, [Globalization.CultureInfo]::InvariantCulture, [ref]$v)) { return $v }
	return $null
}
