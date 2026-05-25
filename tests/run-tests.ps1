$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$compiler = "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe"
if (!(Test-Path $compiler)) {
    $compiler = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
}

$outDir = Join-Path $repoRoot "artifacts\tests"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$outExe = Join-Path $outDir "NeonHarbor.Tests.exe"
$runtimeConfig = Join-Path $outDir "NeonHarbor.Tests.runtimeconfig.json"

$sources = @()
$sources += Join-Path $repoRoot "src\NeonHarbor.Core\Contracts\IStableDefinition.cs"
$sources += Get-ChildItem -Path (Join-Path $repoRoot "src\NeonHarbor.Core\Data") -Filter "*.cs" | ForEach-Object { $_.FullName }
$sources += Join-Path $repoRoot "src\NeonHarbor.Core\Registry\RegistryRecord.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Core\Debugging\DebugCommandContracts.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\QualityTier.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\QualityMapper.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductDefinition.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductEffectDefinition.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductValueConfig.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductValueBreakdown.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductValueCalculator.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductInstance.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductMetadataSnapshot.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductFactory.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Products\ProductCatalog.cs"
$sources += Get-ChildItem -Path (Join-Path $repoRoot "src\NeonHarbor.Gameplay\Packaging") -Filter "*.cs" | ForEach-Object { $_.FullName }
$sources += Get-ChildItem -Path (Join-Path $repoRoot "src\NeonHarbor.Gameplay\Economy") -Filter "*.cs" | ForEach-Object { $_.FullName }
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Businesses\BusinessDefinition.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Businesses\BusinessState.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Businesses\BusinessLaunderingService.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Businesses\LaunderingBatch.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Debug\DebugCommandResult.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Debug\DebugCommandRouter.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Debug\MoneyDebugCommands.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Debug\NhSpawnProductCommand.cs"
$sources += Join-Path $repoRoot "src\NeonHarbor.Gameplay\Debug\ProductDebugCommands.cs"
$sources += Join-Path $repoRoot "tests\NeonHarbor.Tests\TestAssert.cs"
$sources += Join-Path $repoRoot "tests\NeonHarbor.Tests\MoneyEconomyTests.cs"
$sources += Join-Path $repoRoot "tests\NeonHarbor.Tests\ProductSystemTests.cs"
$sources += Get-ChildItem -Path (Join-Path $repoRoot "tests\NeonHarbor.EconomyHarness") -Filter "*.cs" | ForEach-Object { $_.FullName }

$runtime = Get-ChildItem "C:\Program Files\dotnet\shared\Microsoft.NETCore.App" -Directory -ErrorAction SilentlyContinue |
    Sort-Object Name -Descending |
    Select-Object -First 1

if ($runtime) {
    $referenceFiles = @()
    $referenceFiles += Get-ChildItem $runtime.FullName -Filter "System*.dll" | Where-Object { $_.Name -notlike "*.Native.dll" }
    $referenceFiles += Get-ChildItem $runtime.FullName -Filter "Microsoft.CSharp.dll"
    $referenceFiles += Get-ChildItem $runtime.FullName -Filter "netstandard.dll"
    $references = $referenceFiles | Sort-Object FullName -Unique | ForEach-Object { "/r:$($_.FullName)" }
    & $compiler /nologo /noconfig /nostdlib /langversion:latest /nullable:enable /target:exe /out:$outExe $references $sources
} else {
    & $compiler /nologo /target:exe /out:$outExe $sources
}

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

@"
{
  "runtimeOptions": {
    "tfm": "net8.0",
    "framework": {
      "name": "Microsoft.NETCore.App",
      "version": "$($runtime.Name)"
    }
  }
}
"@ | Set-Content -Path $runtimeConfig -Encoding UTF8

dotnet $outExe
exit $LASTEXITCODE
