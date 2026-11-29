param([string]$Klasor, [string]$Cikti, [string]$Gorunum, [string]$Liste, [int]$Sutun = 4, [int]$Boyut = 360)
Add-Type -AssemblyName System.Drawing
$adlar = $Liste.Split(',')
$satir = [math]::Ceiling($adlar.Count / $Sutun)
$bmp = New-Object System.Drawing.Bitmap ($Sutun * $Boyut), ($satir * ($Boyut + 22))
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(222, 224, 228))
$g.InterpolationMode = 'HighQualityBicubic'
$font = New-Object System.Drawing.Font("Segoe UI", 11, [System.Drawing.FontStyle]::Bold)
$i = 0
foreach ($a in $adlar) {
  $x = ($i % $Sutun) * $Boyut; $y = [math]::Floor($i / $Sutun) * ($Boyut + 22)
  $p = Join-Path $Klasor ("{0}_{1}.png" -f $a, $Gorunum)
  if (Test-Path $p) { $im = [System.Drawing.Image]::FromFile($p); $g.DrawImage($im, $x, $y + 22, $Boyut, $Boyut); $im.Dispose() }
  $g.DrawString($a, $font, [System.Drawing.Brushes]::Black, $x + 6, $y + 2)
  $i++
}
$bmp.Save($Cikti, [System.Drawing.Imaging.ImageFormat]::Png)
