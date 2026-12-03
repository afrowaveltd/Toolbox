# Run only on a disposable elevated Windows CI runner.
param([Parameter(Mandatory=$true)][string]$Msi)
$ErrorActionPreference = 'Stop'
$msiPath = (Resolve-Path -LiteralPath $Msi).Path
$folder = Join-Path $env:ProgramFiles 'Afrowave\MdView'
function Normalize-PathEntry([string]$entry) {
    return $entry.Trim().Trim('"').TrimEnd('\')
}
function Get-MdViewPathCount {
    $entries = [Environment]::GetEnvironmentVariable('Path', 'Machine') -split ';'
    return @($entries | Where-Object { (Normalize-PathEntry $_) -ieq (Normalize-PathEntry $folder) }).Count
}
function Invoke-Msi([string]$verb) {
    $log = Join-Path $env:RUNNER_TEMP "mdview-msi-$($verb.TrimStart('/')).log"
    $process = Start-Process msiexec.exe -ArgumentList "$verb ""$msiPath"" /qn /norestart /l*v ""$log""" -Wait -PassThru
    if ($process.ExitCode -notin @(0,3010)) {
        Get-Content -LiteralPath $log -Tail 100
        throw "Windows Installer failed: $($process.ExitCode)"
    }
}
if ((Test-Path -LiteralPath $folder) -or (Get-MdViewPathCount) -ne 0) {
    throw 'Smoke test requires a clean runner with no preinstalled MdView.'
}
$oldProcessPath = $env:Path
try {
    Invoke-Msi '/i'
    if ((Get-MdViewPathCount) -ne 1) { throw 'MSI did not register exactly one PATH entry.' }
    $env:Path = [Environment]::GetEnvironmentVariable('Path', 'Machine') + ';' + [Environment]::GetEnvironmentVariable('Path', 'User')
    $command = Get-Command mdview.exe -CommandType Application
    if ($command.Source -ine (Join-Path $folder 'mdview.exe')) { throw 'PATH resolves the wrong executable.' }
    if ((& mdview.exe --version | Out-String).Trim() -ne 'mdview 0.1.0-preview.3' -or $LASTEXITCODE -ne 0) {
        throw 'Installed command failed version check.'
    }
    Invoke-Msi '/i'
    if ((Get-MdViewPathCount) -ne 1) { throw 'Reinstallation changed PATH registration.' }
}
finally {
    if (Test-Path -LiteralPath (Join-Path $folder 'mdview.exe')) { Invoke-Msi '/x' }
    $env:Path = $oldProcessPath
}
if ((Test-Path -LiteralPath (Join-Path $folder 'mdview.exe')) -or (Get-MdViewPathCount) -ne 0) {
    throw 'MSI uninstall did not remove the executable or PATH entry.'
}
Write-Host 'MSI install, PATH resolution, reinstall and uninstall passed.'
