# Route only a manifest-verified Steam installation through Steam.
function Get-LoriaLaunchInfo([string]$GameDirectory) {
    $selected = [IO.Path]::GetFullPath($GameDirectory).TrimEnd('\','/')
    $directory = [IO.DirectoryInfo]::new($selected)
    for ($depth = 0; $directory -and $depth -lt 5; $depth++) {
        $manifest = Join-Path $directory.FullName 'appmanifest_946660.acf'
        if (Test-Path -LiteralPath $manifest -PathType Leaf) {
            $text = [IO.File]::ReadAllText($manifest)
            $app = [regex]::Match($text, '"appid"\s+"(\d+)"')
            $install = [regex]::Match($text, '"installdir"\s+"([^"\r\n]+)"')
            if ($app.Success -and $app.Groups[1].Value -eq '946660' -and $install.Success) {
                $root = [IO.Path]::GetFullPath((Join-Path (Join-Path $directory.FullName 'common') $install.Groups[1].Value)).TrimEnd('\','/')
                $nested = Join-Path $root 'Loria'
                if ($selected -eq $root -or $selected -eq $nested) {
                    $start = [Diagnostics.ProcessStartInfo]::new('steam://rungameid/946660')
                    $start.UseShellExecute = $true
                    return $start
                }
            }
        }
        $directory = $directory.Parent
    }
    $start = [Diagnostics.ProcessStartInfo]::new((Join-Path $selected 'Loria.exe'))
    $start.WorkingDirectory = $selected
    $start.UseShellExecute = $true
    return $start
}
