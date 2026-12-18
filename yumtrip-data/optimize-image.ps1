# Resize (max width) and save as an optimized JPG.
# Usage: powershell -File optimize-image.ps1 <source> <destination.jpg> [maxWidth=1600] [quality=82]
param([string]$Source, [string]$Destination, [int]$MaxWidth = 1600, [long]$Quality = 82)
Add-Type -AssemblyName System.Drawing
$img = [System.Drawing.Image]::FromFile($Source)
try {
    $w = [Math]::Min($MaxWidth, $img.Width)
    $h = [int][Math]::Round($img.Height * $w / $img.Width)
    $bmp = New-Object System.Drawing.Bitmap($w, $h)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
    $g.Clear([System.Drawing.Color]::White)
    $g.DrawImage($img, 0, 0, $w, $h)
    $enc = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
    $params = New-Object System.Drawing.Imaging.EncoderParameters(1)
    $params.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter([System.Drawing.Imaging.Encoder]::Quality, $Quality)
    $bmp.Save($Destination, $enc, $params)
    $g.Dispose(); $bmp.Dispose()
} finally { $img.Dispose() }
"{0}x{1} -> {2} KB" -f $w, $h, [int]((Get-Item $Destination).Length / 1KB)
