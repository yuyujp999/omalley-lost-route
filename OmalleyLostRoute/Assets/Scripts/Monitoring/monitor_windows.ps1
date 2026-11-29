param(
    [Parameter(Mandatory = $true)][int]$ProcessId,
    [Parameter(Mandatory = $true)][string]$OutputPath,
    [ValidateRange(1, 3600)][int]$DurationSeconds = 300,
    [ValidateRange(1, 60)][int]$IntervalSeconds = 5
)
# Local Windows counters; no telemetry is transmitted. The file must not exist.
$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $OutputPath) { throw 'Output file already exists.' }
if (-not (Get-Process -Id $ProcessId -ErrorAction SilentlyContinue)) { throw 'Process does not exist.' }
$writer = [System.IO.StreamWriter]::new($OutputPath, $false, [System.Text.UTF8Encoding]::new($false))
try {
    $end = [DateTime]::UtcNow.AddSeconds($DurationSeconds)
    while ([DateTime]::UtcNow -lt $end -and (Get-Process -Id $ProcessId -ErrorAction SilentlyContinue)) {
        $records = @()
        $counterPaths = [ordered]@{
            gpu_engine_utilization_percent = '\GPU Engine(*)\Utilization Percentage'
            process_dedicated_gpu_memory_bytes = '\GPU Process Memory(*)\Dedicated Usage'
            process_shared_gpu_memory_bytes = '\GPU Process Memory(*)\Shared Usage'
        }
        $unavailable = @()
        foreach ($entry in $counterPaths.GetEnumerator()) {
            try {
                $set = Get-Counter -Counter $entry.Value -ErrorAction Stop
                foreach ($sample in $set.CounterSamples) {
                    if ($sample.InstanceName -match ('^pid_' + $ProcessId + '_')) {
                        $records += [ordered]@{ counter = $entry.Key; instance = $sample.InstanceName; value = $sample.CookedValue }
                    }
                }
            } catch { $unavailable += $entry.Key }
        }
        $status = if ($records.Count) { 'available' } elseif ($unavailable.Count -eq $counterPaths.Count) { 'counter_unavailable' } else { 'no_instances_for_process' }
        $line = [ordered]@{
            timestamp_utc = [DateTime]::UtcNow.ToString('o')
            process_id = $ProcessId
            status = $status
            unavailable_counters = @($unavailable)
            measurements = @($records)
            semantics = 'GPU usage is per engine; shared usage is system RAM mapped for GPU, not dedicated VRAM. Counter availability and accuracy depend on Windows and the driver.'
        }
        $writer.WriteLine(($line | ConvertTo-Json -Depth 6 -Compress))
        $writer.Flush()
        Start-Sleep -Seconds $IntervalSeconds
    }
} finally { $writer.Dispose() }
