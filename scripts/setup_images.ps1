# setup_images.ps1 - generates placeholder.png (item 5 of the ticket).
# Run once:  powershell -NoProfile -ExecutionPolicy Bypass -File scripts\setup_images.ps1
# The file is pure ASCII on purpose: PowerShell 5.1 reads .ps1 without BOM as ANSI,
# so any non-ASCII char in quotes would break parsing. Keep it ASCII only.

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$dir = Join-Path $PSScriptRoot '..\ExamApp\ExamApp\Resources\Images'
New-Item -ItemType Directory -Force -Path $dir | Out-Null

$bmp = New-Object System.Drawing.Bitmap 160, 160
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(235, 235, 235))
$font = New-Object System.Drawing.Font 'Segoe UI', 13
$brush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(150, 150, 150))
$g.DrawString('NO PHOTO', $font, $brush, 18, 66)
$g.Dispose()

$path = Join-Path $dir 'placeholder.png'
$bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output ("OK: " + $path)