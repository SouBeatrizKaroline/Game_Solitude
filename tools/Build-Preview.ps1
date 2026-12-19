# Build against the existing Mono player in a disposable GitHub-hosted environment.
$ErrorActionPreference = 'Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted') {
    throw 'Use a execução hospedada do GitHub para manter o perfil de teste isolado.'
}
$repo = Split-Path $PSScriptRoot
$temp = $env:RUNNER_TEMP
$preview = New-Item -ItemType Directory -Path "$temp/preview"
$base = $repo
$name = 'Solitude'
foreach ($part in @("$name.exe", "$($name)_Data", 'MonoBleedingEdge', 'UnityPlayer.dll', 'UnityCrashHandler64.exe', 'UnityCrashHandler32.exe')) {
    $item = Join-Path $base $part
    if (Test-Path -LiteralPath $item) { Copy-Item -LiteralPath $item -Destination $preview.FullName -Recurse -Force }
}
$managed = Join-Path $preview.FullName "$($name)_Data/Managed"
$runtime = Join-Path $managed 'Assembly-CSharp.dll'
if (!(Test-Path $runtime)) { throw 'Assembly-CSharp.dll ausente.' }
$references = @(Get-ChildItem $managed -File -Filter *.dll |
    Where-Object Name -ne 'Assembly-CSharp.dll' | ForEach-Object { "-r:$($_.FullName)" })
$assets = Join-Path $repo 'Solitude/Assets'
$files = @(Get-ChildItem $assets -Recurse -Filter *.cs -File | Where-Object {
    $_.FullName -notmatch '[\\/](Editor|Tests|Plugins|SREditor)[\\/]'
} | ForEach-Object FullName)
# Match the original binary scene layout. New tuning fields retain their code defaults.
$symbols = 'SOLITUDE_PREVIEW,UNITY_STANDALONE,UNITY_STANDALONE_WIN,UNITY_64,UNITY_5_3_OR_NEWER,ENABLE_MONO,ENABLE_LEGACY_INPUT_MANAGER,UNITY_2021_3_OR_NEWER,UNITY_2021_3'
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) "sdk/$(dotnet --version)/Roslyn/bincore/csc.dll"
Write-Host "Compilando $($files.Count) fontes de $name com $($references.Count) referências."
function Build-Scripts([string[]]$Sources) {
    & dotnet $csc -nologo -noconfig -nostdlib+ -target:library -langversion:9.0 -optimize+ -unsafe+ "-define:$symbols" "-out:$runtime" @references @Sources
    if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação dos scripts.' }
}

# Keep the shipping assembly separate. Never upload the instrumented player.
Build-Scripts $files
$clean = Join-Path $temp 'Assembly-CSharp.dll'
Move-Item -LiteralPath $runtime -Destination $clean
Build-Scripts ($files + "$PSScriptRoot/PlayerSmoke.cs")
$log = Join-Path $temp 'preview-player.log'
$process = Start-Process -FilePath "$($preview.FullName)/$name.exe" -WorkingDirectory $preview.FullName -PassThru -ArgumentList @(
    '-batchmode', '-force-d3d11', '-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '720',
    '-logFile', ('"{0}"' -f $log)
)
$finished = $process.WaitForExit(90000)
if (!$finished) { $process.Kill(); $process.WaitForExit() }
if (!(Test-Path $log)) { throw "Player sem log, código $($process.ExitCode)" }
$lines = Get-Content -LiteralPath $log
$errors = $lines | Select-String 'Exception:|error CS|could not load file or assembly|missing on a game object'
if (!$finished -or $process.ExitCode -ne 0 -or $errors -or !($lines -match 'PLAYER_CHECK_OK')) {
    $errors | Select-Object -First 20
    $lines | Where-Object { $_ -notmatch 'SymType:|SymGetSymFromAddr64|^0x[0-9A-F]+' } | Select-Object -First 100
    $lines | Select-Object -Last 10
    throw "O player não concluiu o teste, código $($process.ExitCode)."
}
$lines -match 'PLAYER_CHECK_OK|Initialize engine version:|Renderer:'
Move-Item -LiteralPath $clean -Destination $runtime -Force
Remove-Item "$managed/Assembly-CSharp.pdb" -ErrorAction SilentlyContinue
@"
Solitude | Prévia Windows
Extraia a pasta inteira antes de abrir $name.exe.
Scripts do commit $env:GITHUB_SHA. Motor, configurações e cenas da versão incluída no repositório.
Para incorporar mudanças nos mapas e recursos, gere a versão completa no Unity Editor.
"@ | Set-Content "$($preview.FullName)/LEIA-ME.txt" -Encoding utf8
