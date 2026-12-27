$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $root 'dist'
$stage = Join-Path $dist 'package'
$references = Join-Path $dist 'references'
$sources = Join-Path $PSScriptRoot 'references'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'

New-Item -ItemType Directory -Force $stage, $references | Out-Null
Copy-Item -LiteralPath (Join-Path $root 'README.txt') -Destination $stage
Copy-Item -LiteralPath (Join-Path $root 'LICENSE') -Destination $stage
Copy-Item -LiteralPath (Join-Path $root 'support') -Destination $stage -Recurse -Force

function Build-Reference($Assembly, $Source, [string[]]$Dependencies = @()) {
    $argsList = @('/nologo', '/target:library', "/out:$references\$Assembly.dll")
    $argsList += $Dependencies | ForEach-Object { "/r:$references\$_.dll" }
    $argsList += "$sources\$Source"
    & $compiler @argsList
    if ($LASTEXITCODE -ne 0) { throw "Reference compilation failed for $Assembly." }
}

Build-Reference 'UnityEngine.CoreModule' 'Core.cs'
Build-Reference 'UnityEngine.TextRenderingModule' 'Text.cs'
Build-Reference 'UnityEngine.IMGUIModule' 'Gui.cs' @('UnityEngine.CoreModule', 'UnityEngine.TextRenderingModule')
Build-Reference 'UnityEngine.UI' 'Ui.cs' @('UnityEngine.CoreModule')
Build-Reference 'Assembly-CSharp' 'Loria.cs'

& "$stage\support\Build.ps1" -ReferenceDirectory $references

$archive = Join-Path $dist 'Loria-CmdPause.zip'
Compress-Archive -Path "$stage\*" -DestinationPath $archive -Force
$hash = (Get-FileHash -LiteralPath $archive).Hash.ToLowerInvariant()
"$hash  Loria-CmdPause.zip" | Set-Content -Encoding ascii (Join-Path $dist 'SHA256SUMS.txt')
