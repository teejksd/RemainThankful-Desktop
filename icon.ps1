Add-Type -AssemblyName System.Drawing
$logo=[Drawing.Bitmap]::new("$PSScriptRoot\logo-bar.png")
$sizes=16,20,24,32,40,48,64,96,128,256
$ico=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\app.ico"))
$ico.Write([uint16]0);$ico.Write([uint16]1);$ico.Write([uint16]$sizes.Count)
$offset=6+16*$sizes.Count
$streams=@()
foreach ($n in $sizes){
 $b=[Drawing.Bitmap]::new($n,$n)
 $g=[Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias'
 $g.InterpolationMode='HighQualityBicubic'
 $g.PixelOffsetMode='HighQuality'
 $rect=[Drawing.Rectangle]::new(0,0,$n,$n)
 $fill=[Drawing.Drawing2D.LinearGradientBrush]::new($rect,[Drawing.Color]::FromArgb(54,78,96),[Drawing.Color]::FromArgb(21,31,44),90.0)
 $path=[Drawing.Drawing2D.GraphicsPath]::new()
 $d=[int]($n*.32)
 $path.AddArc(0,0,$d,$d,180,90);$path.AddArc(($n-$d),0,$d,$d,270,90);$path.AddArc(($n-$d),($n-$d),$d,$d,0,90);$path.AddArc(0,($n-$d),$d,$d,90,90);$path.CloseFigure()
 $g.FillPath($fill,$path)
 $g.DrawImage($logo,[Drawing.RectangleF]::new($n*.035,$n*.29,$n*.93,$n*.42))
 $ms=[IO.MemoryStream]::new()
 $b.Save($ms,[Drawing.Imaging.ImageFormat]::Png)
 $streams+=$ms
 $ico.Write([byte]($n%256));$ico.Write([byte]($n%256));$ico.Write([uint16]0);$ico.Write([uint16]1);$ico.Write([uint16]32)
 $ico.Write([int]$ms.Length);$ico.Write([int]$offset);$offset+=$ms.Length
 $g.Dispose();$b.Dispose();$path.Dispose();$fill.Dispose()
}
foreach($ms in $streams){$ico.Write($ms.ToArray());$ms.Dispose()}
$ico.Dispose();$logo.Dispose()
