[CmdletBinding(DefaultParameterSetName='Game')]
param(
    [Parameter(Mandatory=$true, ParameterSetName='Game')][string]$GameDirectory,
    [Parameter(Mandatory=$true, ParameterSetName='References')][string]$ReferenceDirectory
)
$ErrorActionPreference='Stop'
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
function Compile([string[]]$Arguments) { & $csc @Arguments; if($LASTEXITCODE -ne 0){throw 'Compilation failed.'} }
Compile @('/nologo','/target:library',"/out:$PSScriptRoot\Hotkeys.dll",'/r:System.Windows.Forms.dll','/r:System.Drawing.dll',"$PSScriptRoot\Hotkeys.cs")
Compile @('/nologo','/target:library',"/out:$PSScriptRoot\Patcher.dll","/r:$PSScriptRoot\Mono.Cecil.dll","$PSScriptRoot\Patcher.cs")
Compile @('/nologo','/target:winexe',"/win32icon:$PSScriptRoot\Loria-Desktop.ico","/out:$PSScriptRoot\..\Loria-CmdPause.exe",'/r:System.Windows.Forms.dll',"$PSScriptRoot\Bootstrap.cs")
$argsList=@('/nologo','/noconfig','/nostdlib+','/target:library',"/out:$PSScriptRoot\Loria.CmdPause.Runtime.dll")
if ($PSCmdlet.ParameterSetName -eq 'Game') {
    $managed = Join-Path $GameDirectory 'Loria_Data\Managed'
    foreach ($file in @('mscorlib','System','System.Core','System.Xml','UnityEngine','UnityEngine.InputModule')) {
        $argsList += "/r:$managed\$file.dll"
    }
} else {
    $managed = $ReferenceDirectory
    foreach ($file in @('mscorlib','System','System.Core','System.Xml')) {
        $argsList += "/r:$(Split-Path -Parent $csc)\$file.dll"
    }
}
foreach ($file in @('UnityEngine.CoreModule','UnityEngine.IMGUIModule','UnityEngine.TextRenderingModule','UnityEngine.UI','Assembly-CSharp')) {
    $argsList += "/r:$managed\$file.dll"
}
$argsList+="$PSScriptRoot\Runtime.cs"
Compile $argsList
