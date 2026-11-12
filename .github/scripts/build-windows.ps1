param(
    [string]$ProjectPath = 'OmalleyLostRoute',
    [string]$UnityExecutable = $env:UNITY_EXE,
    [switch]$ValidateOnly
)

$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path -LiteralPath $ProjectPath).Path
$versionFile = Get-Content -LiteralPath (Join-Path $projectRoot 'ProjectSettings/ProjectVersion.txt') -Raw
if ($versionFile -notmatch 'm_EditorVersionWithRevision:\s*(\d+\.\d+\.\d+[abfp]\d+)\s*\(([a-f0-9]+)\)') {
    throw 'No se puede determinar la version y revision exactas de Unity.'
}
$unityVersion = $Matches[1]
$unityRevision = $Matches[2]
if ([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT) {
    throw 'Este build necesita Unity nativo de Windows para importar los MP4 existentes.'
}

# Un checkout incompleto de LFS tambien puede provocar errores de lectura de video.
$videos = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets') -Recurse -File -Filter '*.mp4')
foreach ($video in $videos) {
    $stream = [IO.File]::OpenRead($video.FullName)
    try {
        $header = New-Object byte[] 64
        $count = $stream.Read($header, 0, $header.Length)
        if ([Text.Encoding]::ASCII.GetString($header, 0, $count).StartsWith('version https://git-lfs')) {
            throw "Falta descargar Git LFS: $($video.FullName)"
        }
    } finally { $stream.Dispose() }
}
Write-Host "Unity $unityVersion ($unityRevision), Windows64; $($videos.Count) videos originales."
if ($ValidateOnly) {
    Write-Host 'Validacion completada sin instalar, activar ni compilar Unity.'
    return
}
if ([string]::IsNullOrWhiteSpace($env:UNITY_LICENSE)) {
    throw 'Falta el secreto UNITY_LICENSE. Se necesita una licencia valida para Unity en Windows.'
}

# Windows Server necesita Media Foundation para el importador MP4 de Unity.
if (!(Test-Path -LiteralPath (Join-Path $env:WINDIR 'System32/mfplat.dll'))) {
    $feature = Install-WindowsFeature -Name Server-Media-Foundation
    if (!$feature.Success -or "$($feature.RestartNeeded)" -eq 'Yes') {
        throw 'Media Foundation requiere reiniciar o no pudo instalarse. Usa un runner Windows con Media Foundation habilitado.'
    }
}
if (!(Test-Path -LiteralPath (Join-Path $env:WINDIR 'System32/mfplat.dll'))) {
    throw 'No esta disponible Media Foundation; no se compilaran videos con un importador incompatible.'
}

$workRoot = $env:RUNNER_TEMP
if ([string]::IsNullOrWhiteSpace($workRoot)) { throw 'Este script instala Unity solo dentro de RUNNER_TEMP del runner de CI.' }
if ([string]::IsNullOrWhiteSpace($UnityExecutable)) {
    $installRoot = Join-Path $workRoot 'UnityEditor'
    $UnityExecutable = Join-Path $installRoot 'Editor/Unity.exe'
    $installer = Join-Path $workRoot "UnitySetup64-$unityVersion.exe"
    $download = "https://download.unity3d.com/download_unity/$unityRevision/Windows64EditorInstaller/UnitySetup64-$unityVersion.exe"
    Write-Host "Descargando Unity $unityVersion desde el servidor oficial."
    Invoke-WebRequest -Uri $download -OutFile $installer
    if ((Get-AuthenticodeSignature -FilePath $installer).Status -ne 'Valid') {
        throw 'El instalador de Unity no tiene una firma digital valida.'
    }
    $setup = Start-Process -FilePath $installer -ArgumentList @('/S', "/D=$installRoot") -WindowStyle Hidden -Wait -PassThru
    if ($setup.ExitCode -ne 0) { throw "La instalacion de Unity fallo: $($setup.ExitCode)" }
    # Solo el instalador temporal descargado por este script, nunca assets del proyecto.
    Remove-Item -LiteralPath $installer -Force
}
if (!(Test-Path -LiteralPath $UnityExecutable)) { throw "No existe el editor: $UnityExecutable" }

$licenseFile = Join-Path $workRoot 'OMalley-CI.ulf'
$activationLog = Join-Path $workRoot 'unity-activation.log'
$buildLog = Join-Path $workRoot 'unity-build.log'
$outputDirectory = [IO.Path]::GetFullPath((Join-Path (Get-Location) 'build/StandaloneWindows64'))
$outputExe = Join-Path $outputDirectory 'StandaloneWindows64.exe'
New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
try {
    [IO.File]::WriteAllText($licenseFile, $env:UNITY_LICENSE, [Text.UTF8Encoding]::new($false))
    $activation = Start-Process -FilePath $UnityExecutable -ArgumentList @(
        '-batchmode', '-nographics', '-quit', '-manualLicenseFile', "`"$licenseFile`"", '-logFile', "`"$activationLog`""
    ) -WindowStyle Hidden -Wait -PassThru
    if ($activation.ExitCode -ne 0) {
        throw "No se pudo activar Unity en Windows (codigo $($activation.ExitCode)). Revisa UNITY_LICENSE; el log de activacion no se publica para proteger la licencia."
    }

    # Conservar las escenas habilitadas, Player Settings y videos originales.
    # Omitir -nographics durante la importacion permite inicializar el backend multimedia.
    $build = Start-Process -FilePath $UnityExecutable -ArgumentList @(
        '-batchmode', '-quit', '-projectPath', "`"$projectRoot`"", '-buildTarget', 'Win64',
        '-buildWindows64Player', "`"$outputExe`"", '-logFile', "`"$buildLog`""
    ) -WindowStyle Hidden -Wait -PassThru
    if ($build.ExitCode -ne 0) { throw "Unity no completo el build: codigo $($build.ExitCode)." }
    if (!(Test-Path -LiteralPath $outputExe)) { throw 'Unity no genero el ejecutable esperado.' }
    if (!(Test-Path -LiteralPath $buildLog)) { throw 'Unity no genero el log de compilacion.' }
    if (Select-String -LiteralPath $buildLog -Pattern "Error while reading movie|Can't create .*VideoMedia|VideoClip import error" -Quiet) {
        throw 'La importacion de video fallo. No se publicara un ejecutable con los fondos incompletos.'
    }
    Write-Host "Build Windows completado: $outputExe"
} finally {
    if (Test-Path -LiteralPath $licenseFile) { Remove-Item -LiteralPath $licenseFile -Force }
    if (Test-Path -LiteralPath $buildLog) { Get-Content -LiteralPath $buildLog }
}
