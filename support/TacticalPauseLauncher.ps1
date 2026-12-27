# Loria - CmdPause - portable community launcher
# Installs a reversible managed-code patch; original assembly is backed up.
param([switch]$ValidateOnly)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Windows.Forms.Application]::EnableVisualStyles()
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot 'Hotkeys.dll'))

$script:Builds = @([pscustomobject]@{ Name = 'Loria'; Exe = 'Loria.exe'; Key = 'loria' })
$script:SettingsDirectory = Join-Path $env:LOCALAPPDATA 'LoriaCmdPause'
$script:SettingsFile = Join-Path $script:SettingsDirectory 'settings.json'
$script:GameDirectory = ''

[void][Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot 'Patcher.dll'))

function Test-GameFolder([string]$Path) {
    if ([string]::IsNullOrWhiteSpace($Path)) { return $false }
    foreach ($game in $script:Builds) {
        if (-not (Test-Path -LiteralPath (Join-Path $Path 'Loria_Data\Managed\Assembly-CSharp.dll') -PathType Leaf) -or -not (Test-Path -LiteralPath (Join-Path $Path $game.Exe) -PathType Leaf)) { return $false }
    }
    return $true
}

. (Join-Path $PSScriptRoot 'GameDiscovery.ps1')
. (Join-Path $PSScriptRoot 'LaunchGame.ps1')

function Save-Settings {
    try {
        if (-not (Test-Path -LiteralPath $script:SettingsDirectory)) {
            New-Item -ItemType Directory -Path $script:SettingsDirectory -Force | Out-Null
        }
        @{ gameDirectory = $script:GameDirectory } | ConvertTo-Json | Set-Content -LiteralPath $script:SettingsFile -Encoding UTF8
    } catch { }
}

function New-LogoBitmap {
    $source = [System.Drawing.Image]::FromFile((Join-Path $PSScriptRoot 'Loria-Crest.png'))
    try {
        $bitmap = [System.Drawing.Bitmap]::new(68,68)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        try {
            $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
            $graphics.DrawImage($source,0,0,68,68)
        } finally { $graphics.Dispose() }
        return $bitmap
    } finally { $source.Dispose() }
}
$form = New-Object System.Windows.Forms.Form
$form.Text = 'Loria - CmdPause'
$form.StartPosition = 'CenterScreen'
$form.ClientSize = New-Object System.Drawing.Size(720, 500)
$form.MinimumSize = New-Object System.Drawing.Size(736, 539)
$form.BackColor = [System.Drawing.Color]::FromArgb(245, 243, 237)
$form.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$form.FormBorderStyle = 'FixedDialog'
$form.MaximizeBox = $false
$form.Icon = [System.Drawing.Icon]::new((Join-Path $PSScriptRoot 'Loria-Crest.ico'))

$header = New-Object System.Windows.Forms.Panel
$header.Location = New-Object System.Drawing.Point(0, 0)
$header.Size = New-Object System.Drawing.Size(720, 132)
$header.BackColor = [System.Drawing.Color]::FromArgb(31, 39, 50)
$form.Controls.Add($header)

$logo = New-Object System.Windows.Forms.PictureBox
$logo.Image = New-LogoBitmap
$logo.SizeMode = 'CenterImage'
$logo.Location = New-Object System.Drawing.Point(24, 29)
$logo.Size = New-Object System.Drawing.Size(68, 68)
$header.Controls.Add($logo)

$title = New-Object System.Windows.Forms.Label
$title.Text = 'Loria'
$title.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 20, [System.Drawing.FontStyle]::Bold)
$title.ForeColor = [System.Drawing.Color]::FromArgb(249, 246, 238)
$title.AutoSize = $true
$title.Location = New-Object System.Drawing.Point(112, 34)
$header.Controls.Add($title)

$subtitle = New-Object System.Windows.Forms.Label
$subtitle.Text = 'CmdPause'
$subtitle.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 15, [System.Drawing.FontStyle]::Bold)
$subtitle.ForeColor = [System.Drawing.Color]::FromArgb(245, 199, 66)
$subtitle.AutoSize = $true
$subtitle.Location = New-Object System.Drawing.Point(115, 76)
$header.Controls.Add($subtitle)

$about = New-Object System.Windows.Forms.Button
$about.Text = 'About'
$about.Location = [System.Drawing.Point]::new(600, 20)
$about.Size = [System.Drawing.Size]::new(90, 32)
$about.FlatStyle = 'Flat'
$about.ForeColor = [System.Drawing.Color]::FromArgb(245, 199, 66)
$about.BackColor = $header.BackColor
$about.Add_Click({
    $dialog = [CmdPause.AboutDialog]::new()
    try { [void]$dialog.ShowDialog($form) } finally { $dialog.Dispose() }
})
$header.Controls.Add($about)

$pathField = New-Object System.Windows.Forms.Panel
$pathField.Location = New-Object System.Drawing.Point(30, 202)
$pathField.Size = New-Object System.Drawing.Size(660, 32)
$pathField.BackColor = [System.Drawing.Color]::White
$pathField.BorderStyle = 'FixedSingle'
$pathField.TabIndex = 1
$form.Controls.Add($pathField)
$pathBox = New-Object System.Windows.Forms.TextBox
$pathBox.Location = New-Object System.Drawing.Point(8, 3)
$pathBox.Size = New-Object System.Drawing.Size(594, 20)
$pathBox.ReadOnly = $true
$pathBox.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$pathBox.BackColor = [System.Drawing.Color]::White
$pathBox.BorderStyle = 'None'
$pathBox.TabIndex = 0
$pathBox.AccessibleName = 'Game installation path'
$pathField.Controls.Add($pathBox)

$browse = New-Object System.Windows.Forms.Button
$browse.Text = '...'
$browse.AccessibleName = 'Browse for game installation'
$browse.TabIndex = 1
$browse.FlatAppearance.BorderSize = 0
$browse.Location = New-Object System.Drawing.Point(614, 0)
$browse.Size = New-Object System.Drawing.Size(44, 30)
$browse.FlatStyle = 'Flat'
$browse.BackColor = [System.Drawing.Color]::FromArgb(231, 228, 219)
$browse.ForeColor = [System.Drawing.Color]::FromArgb(50, 55, 60)
$pathField.Controls.Add($browse)
$pathField.Height = $pathBox.PreferredHeight + 8
$browse.Height = $pathField.ClientSize.Height

$section2 = New-Object System.Windows.Forms.Label
$section2.Text = 'GAME INSTALLATION'
$section2.Font = New-Object System.Drawing.Font('Segoe UI', 10, [System.Drawing.FontStyle]::Bold)
$section2.ForeColor = [System.Drawing.Color]::FromArgb(54, 61, 68)
$section2.AutoSize = $true
$section2.Location = New-Object System.Drawing.Point(28, 158)
$form.Controls.Add($section2)

$status = New-Object System.Windows.Forms.Label
$status.Text = 'Select the folder containing Loria.exe.'
$status.Font = New-Object System.Drawing.Font('Segoe UI', 8.5)
$status.ForeColor = [System.Drawing.Color]::FromArgb(93, 99, 104)
$status.AutoEllipsis = $true
$status.Location = New-Object System.Drawing.Point(30, 400)
$status.Size = New-Object System.Drawing.Size(660, 24)
$form.Controls.Add($status)

$launch = New-Object System.Windows.Forms.Button
$launch.Text = "Save`r`n&`r`nPlay"
$launch.UseMnemonic = $false
$launch.Location = New-Object System.Drawing.Point(527, 445)
$launch.Size = New-Object System.Drawing.Size(163, 40)
$launch.FlatStyle = 'Flat'
$launch.FlatAppearance.BorderSize = 0
$launch.BackColor = [System.Drawing.Color]::FromArgb(196, 148, 65)
$launch.ForeColor = [System.Drawing.Color]::White
$launch.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9, [System.Drawing.FontStyle]::Bold)
$form.Controls.Add($launch)
$form.AcceptButton = $launch

$browse.Add_Click({
    $picker = New-Object System.Windows.Forms.FolderBrowserDialog
    $picker.Description = 'Choose the folder containing Loria.exe.'
    $picker.ShowNewFolderButton = $false
    if ($script:GameDirectory -and (Test-Path -LiteralPath $script:GameDirectory)) { $picker.SelectedPath = $script:GameDirectory }
    if ($picker.ShowDialog($form) -eq [System.Windows.Forms.DialogResult]::OK) {
        if (Test-GameFolder $picker.SelectedPath) {
            $script:GameDirectory = $picker.SelectedPath
            $pathBox.Text = $script:GameDirectory
            $status.Text = 'Loria found. Close the game before installing.'
            $status.ForeColor = [System.Drawing.Color]::FromArgb(45, 119, 84)
            Save-Settings
        } else {
            $status.Text = 'That folder must contain Loria.exe.'
            $status.ForeColor = [System.Drawing.Color]::FromArgb(174, 70, 58)
        }
    }
    $picker.Dispose()
})

$launch.Add_Click({
    try {
        if (-not (Test-GameFolder $script:GameDirectory)) { throw 'Choose the Loria installation folder.' }
        $hotkeys.SaveCurrent()
        Save-Settings
        $status.Text = [LoriaPatcher]::Install($script:GameDirectory,$PSScriptRoot)
        $start = Get-LoriaLaunchInfo $script:GameDirectory
        [void][Diagnostics.Process]::Start($start)
        $form.Close()
    } catch {
        [void][Windows.Forms.MessageBox]::Show("$($_.Exception.Message)`r`n`r`nSave and close Loria before installation. If Windows denies access, run this launcher as administrator.",'Loria - CmdPause')
    }
})
$uninstall = [Windows.Forms.Button]::new()
$uninstall.Text = 'Uninstall mod'
$uninstall.Size = [Drawing.Size]::new(126,32)
$uninstall.Location = [Drawing.Point]::new(560,720)
$uninstall.Add_Click({
    try { [LoriaPatcher]::Uninstall($script:GameDirectory); $status.Text = 'Original game restored. Settings and backup retained.' }
    catch { [void][Windows.Forms.MessageBox]::Show($_.Exception.Message,'Uninstall') }
})
$form.Controls.Add($uninstall)

# Restore the user's previous folder, or locate a common GOG install on first run.
try {
    if (Test-Path -LiteralPath $script:SettingsFile) {
        $saved = Get-Content -LiteralPath $script:SettingsFile -Raw | ConvertFrom-Json
        if (Test-GameFolder $saved.gameDirectory) { $script:GameDirectory = $saved.gameDirectory }
    }
} catch { }
if (-not $script:GameDirectory) { $script:GameDirectory = Find-GameFolder }
if ($script:GameDirectory) {
    $pathBox.Text = $script:GameDirectory
    $status.Text = 'Loria found. Close the game before installing.'
    $status.ForeColor = [System.Drawing.Color]::FromArgb(45, 119, 84)
} else {
    $status.Text = 'Choose the folder containing Loria.exe.'
}

# This launcher always uses the Loria profile.
$form.ClientSize = [System.Drawing.Size]::new(720, 910)
$form.AutoScroll = $true
$hotkeys = [CmdPause.HotkeyPanel]::new()
$hotkeys.Location = [System.Drawing.Point]::new(30, 275)
$hotkeys.Size = [System.Drawing.Size]::new(660, 609)
$form.Controls.Add($hotkeys)
$status.Location = [System.Drawing.Point]::new(30, 241)
$launch.Location = [System.Drawing.Point]::new(561, 810)
$launch.Size = [System.Drawing.Size]::new(126, 74)
$hotkeys.LoadProfile('loria')
if ($ValidateOnly) {
    $aboutCheck = [CmdPause.AboutDialog]::new()
    $aboutCheck.Dispose()
    $hotkeys.LoadProfile('loria')
    $form.Dispose()
    Write-Output 'Launcher and Loria hotkey editor constructed successfully.'
} else {
    $form.Height = [Math]::Min($form.Height, [System.Windows.Forms.Screen]::PrimaryScreen.WorkingArea.Height - 40)
    $hotkeys.Height = [Math]::Max(306, $form.ClientSize.Height - $hotkeys.Top - 26)
    $launch.Top = $hotkeys.Bottom - $launch.Height
    $uninstall.Top = $launch.Top - 42
    $uninstall.BringToFront()
    [void]$form.ShowDialog()
}


