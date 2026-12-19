# Run with PowerShell 7 on Windows. All scene preparation happens on a disposable copy.
param(
    [string]$EditorPath = "$env:ProgramFiles/Unity/Hub/Editor/2021.3.16f1/Editor/Unity.exe",
    [string]$ProjectPath = (Join-Path $PSScriptRoot '../Solitude')
)
$ErrorActionPreference = 'Stop'
$EditorPath = (Resolve-Path -LiteralPath $EditorPath).Path
$ProjectPath = (Resolve-Path -LiteralPath $ProjectPath).Path
$id = [guid]::NewGuid().ToString('N')
$work = Join-Path ([IO.Path]::GetTempPath()) "Solitude-$id"
$resultPath = Join-Path $ProjectPath "TestResults/Unity-$id"
New-Item -ItemType Directory -Path $resultPath | Out-Null
Write-Host "Resultados em $resultPath"

function Invoke-UnityStep([string[]]$StepArguments, [string]$LogName) {
    $log = Join-Path $resultPath $LogName
    # Piping the GUI process keeps PowerShell waiting for the editor to exit.
    & $EditorPath -batchmode -projectPath $work -logFile $log @StepArguments | Out-Host
    if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $log)) {
        throw "Unity não concluiu a etapa. Consulte $log"
    }
}

function Test-Project {
    $xml = Join-Path $resultPath 'EditMode.xml'
    # Do not pass -quit to the test runner.
    Invoke-UnityStep @('-buildTarget', 'Win64', '-runTests', '-testPlatform', 'EditMode', '-testResults', $xml) 'tests.log'
    [xml]$report = Get-Content -Raw -LiteralPath $xml
    $run = $report.'test-run'
    if ($run.result -ne 'Passed' -or [int]$run.failed -ne 0) { throw "Testes com falhas em $xml" }
    $passed = @($report.SelectNodes("//test-case[@result='Passed']") | ForEach-Object { $_.fullname })
    $required = @(
        'LightSystemTests.DamageUpdatesTimeWithoutOptionalUI'
        'LightSystemTests.LethalDamageStopsGameAndClampsAtZero'
        'LightSystemTests.NegativeDamageDoesNotHeal'
        'LightSystemTests.PauseRejectsDamageAndCanResume'
        'LightSystemTests.RefreshClampsToMaximum'
        'LightSystemTests.BackgroundingRequiresAnExplicitResume'
        'LightSystemTests.SurplusAbsorbsOnlyImpactsAndHasALimit'
        'LightSystemTests.SmallSurplusIsNotRoundedUp'
        'LightSystemTests.GentlePaceOnlyChangesPassiveDrain'
    )
    foreach ($test in $required) {
        if ($test -notin $passed) { throw "Teste obrigatório ausente ou pendente em $xml - $test" }
    }
    Write-Host "$($passed.Count) testes aprovados em EditMode."
}

function Compress-Player([string]$Folder, [string]$EntryPoint) {
    $source = Join-Path $resultPath $Folder
    if (!(Test-Path -LiteralPath (Join-Path $source $EntryPoint) -PathType Leaf)) {
        throw "A saída esperada não foi gerada em $source"
    }
    # Retain diagnostics alongside the archive, outside the player folder.
    Get-ChildItem $source -Directory | Where-Object { $_.Name -match 'DoNotShip|BackUpThisFolder' } |
        ForEach-Object { Move-Item -LiteralPath $_.FullName -Destination (Join-Path $resultPath "$Folder-$($_.Name)") }
    $zip = Join-Path $resultPath "Solitude-$Folder.zip"
    [IO.Compression.ZipFile]::CreateFromDirectory($source, $zip)
    Write-Host "Pacote gerado em $zip"
}

New-Item -ItemType Directory -Path $work | Out-Null
try {
    foreach ($dir in 'Assets', 'Packages', 'ProjectSettings') {
        Copy-Item -LiteralPath (Join-Path $ProjectPath $dir) -Destination $work -Recurse -Force
    }
    $settings = Get-Content -LiteralPath "$work/ProjectSettings/EditorBuildSettings.asset" -Raw
    $scenes = [regex]::Matches($settings, '- enabled: 1\s+path: Assets/Scenes/([^\r\n]+)\.unity') |
        ForEach-Object { $_.Groups[1].Value }
    if (($scenes -join ',') -ne 'Menu,SampleScene,final' -or
        [regex]::Matches($settings, '- enabled: 1').Count -ne 3) {
        throw 'Confira a ordem das cenas de Solitude nos ajustes de compilação.'
    }
    Test-Project
    $folder = New-Item -ItemType Directory -Path (Join-Path $resultPath 'Windows')
    $exe = Join-Path $folder.FullName 'Solitude.exe'
    Invoke-UnityStep @('-quit', '-buildTarget', 'Win64', '-buildWindows64Player', $exe) 'windows.log'
    Compress-Player 'Windows' 'Solitude.exe'
} finally {
    Remove-Item -LiteralPath $work -Recurse -Force
}
