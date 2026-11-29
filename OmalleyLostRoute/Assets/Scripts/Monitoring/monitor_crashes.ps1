param(
    [Parameter(Mandatory = $true)][string]$SessionPath,
    [Parameter(Mandatory = $true)][string]$ExecutableName,
    [Parameter(Mandatory = $true)][datetime]$Until
)
# Correlate Windows Application Error events conservatively; missing evidence is unknown.
$ErrorActionPreference = 'Stop'
$session = Get-Content -LiteralPath $SessionPath -Raw | ConvertFrom-Json
if (-not $session.process_id -or $session.process_id -lt 1 -or -not $session.start_utc) {
    throw 'Session has no valid process ID and start time.'
}
if ($ExecutableName -ne [System.IO.Path]::GetFileName($ExecutableName)) {
    throw 'Provide only the executable filename.'
}
$start = ([datetimeoffset]::Parse($session.start_utc)).LocalDateTime
if ($Until -le $start) { throw 'Until must be later than session start.' }
$confirmed = @()
try {
    $events = Get-WinEvent -FilterHashtable @{ LogName='Application'; ProviderName='Application Error'; Id=1000; StartTime=$start; EndTime=$Until } -ErrorAction Stop
    foreach ($event in $events) {
        $xml = [xml]$event.ToXml()
        $fields = @{}
        foreach ($item in $xml.Event.EventData.Data) {
            if ($item.Name) { $fields[$item.Name] = [string]$item.'#text' }
        }
        $name = $fields['AppName']
        $pidText = $fields['ProcessId']
        if (-not $name -or -not $pidText) { continue }
        try {
            $number = if ($pidText -match '^0x') { [Convert]::ToInt64($pidText.Substring(2),16) } else { [long]$pidText }
        } catch { continue }
        if ($number -eq [long]$session.process_id -and $name -ieq $ExecutableName) {
            $confirmed += [ordered]@{ timestamp_utc = $event.TimeCreated.ToUniversalTime().ToString('o'); event_id = 1000; record_id = $event.RecordId }
        }
    }
    $access = 'readable'
} catch [System.Exception] {
    if ($_.FullyQualifiedErrorId -match 'NoMatchingEventsFound') { $access = 'readable' }
    else { $access = 'unavailable' }
}
[ordered]@{
    session_id = $session.session_id
    application_log = $access
    matching_application_error_events = @($confirmed)
    classification = if ($confirmed.Count -gt 0) { 'confirmed_application_error_event' } else { 'unknown' }
    note = 'No matching event does not prove a crash-free session. Validate PID reuse, executable and time range.'
} | ConvertTo-Json -Depth 5
