# Használat: .\teszt.ps1 01_2025A   vagy   .\teszt.ps1 megoldasok\01_2025A
param([string]$feladat)
if ($feladat -match "[\\/]") { $dir = $feladat } else { $dir = "feladatok\$feladat" }
if (-not (Test-Path $dir)) { Write-Host "Nincs ilyen feladat: $dir"; exit 1 }
dotnet build $dir -v q -nologo | Out-Null
if ($LASTEXITCODE -ne 0) { Write-Host "FORDÍTÁSI HIBA"; dotnet build $dir -v q -nologo; exit 1 }
Get-ChildItem "$dir\minta*.be" | ForEach-Object {
  $ki = $_.FullName -replace '\.be$', '.ki'
  $kapott = (Get-Content $_.FullName -Raw | dotnet run --no-build --project $dir) -join "`n"
  $vart = (Get-Content $ki -Raw).TrimEnd("`r", "`n")
  if ($kapott.TrimEnd() -eq $vart.TrimEnd()) { Write-Host "JÓ     $($_.Name)" }
  else { Write-Host "HIBÁS  $($_.Name)"; Write-Host "  várt:   $vart"; Write-Host "  kapott: $kapott" }
}
