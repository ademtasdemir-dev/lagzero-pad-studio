# Zeichnet app.ico und logo.png (Makropad mit Drehknopf, L|Z-Display und rotem PAD-Schild)
Add-Type -AssemblyName System.Drawing
function RR($x,$y,$w,$h,$r){ $p=New-Object Drawing.Drawing2D.GraphicsPath; $d=2*$r; $p.AddArc($x,$y,$d,$d,180,90); $p.AddArc($x+$w-$d,$y,$d,$d,270,90); $p.AddArc($x+$w-$d,$y+$h-$d,$d,$d,0,90); $p.AddArc($x,$y+$h-$d,$d,$d,90,90); $p.CloseFigure(); return ,$p }
function Col($h){ [Drawing.ColorTranslator]::FromHtml($h) }
function LG($x,$y,$w,$h,$a,$b){ New-Object Drawing.Drawing2D.LinearGradientBrush((New-Object Drawing.RectangleF($x,$y,$w,$h)),(Col $a),(Col $b),[single]60) }
function Draw($s){
  $b=New-Object Drawing.Bitmap($s,$s,[Drawing.Imaging.PixelFormat]::Format32bppArgb); $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.TextRenderingHint='AntiAliasGridFit'; $g.ScaleTransform($s/256,$s/256)
  $g.FillPath((LG 8 8 240 240 '#3B404D' '#0D0E13'),(RR 10 10 236 236 46)); $g.DrawPath((New-Object Drawing.Pen((Col '#C9CED6'),7)),(RR 13 13 230 230 44))
  # Drehknopf
  $g.FillEllipse((LG 32 34 88 88 '#F2F4F8' '#6B7280'),32,34,88,88); $g.FillEllipse((LG 42 44 68 68 '#2A2E38' '#08090C'),42,44,68,68)
  $pen=New-Object Drawing.Pen((Col '#FF3B47'),9); $pen.StartCap='Round'; $pen.EndCap='Round'; $g.DrawLine($pen,76,78,98,56)
  # Display L|Z
  $g.FillPath((New-Object Drawing.SolidBrush((Col '#050608'))),(RR 132 40 92 74 12)); $g.DrawPath((New-Object Drawing.Pen((Col '#7E8795'),4)),(RR 132 40 92 74 12))
  $f=New-Object Drawing.Font('Arial',44,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel); $w=New-Object Drawing.SolidBrush((Col '#F4F6FA')); $r=New-Object Drawing.SolidBrush((Col '#FF3B47'))
  $g.DrawString('L',$f,$w,136,52); $g.FillRectangle($r,174,54,6,46); $g.DrawString('Z',$f,$w,181,52)
  # drei Tasten
  foreach($i in 0..2){ $x=32+$i*66; $g.FillPath((LG $x 134 60 56 '#59606F' '#14161C'),(RR $x 134 60 56 12)); $g.FillPath((LG ($x+8) 139 44 40 '#F4F6FA' '#A9B0BD'),(RR ($x+8) 139 44 40 9)) }
  # rotes Schild
  $g.FillPath((LG 60 184 136 50 '#FF3B47' '#B3101C'),(RR 60 188 136 46 12)); $f2=New-Object Drawing.Font('Arial',36,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel); $sf=New-Object Drawing.StringFormat; $sf.Alignment='Center'; $sf.LineAlignment='Center'
  $g.DrawString('PAD',$f2,[Drawing.Brushes]::White,(New-Object Drawing.RectangleF(60,190,136,46)),$sf); $g.Dispose(); return $b }
$here=Split-Path -Parent $MyInvocation.MyCommand.Path; $pngs=@()
foreach($s in 16,20,24,32,48,64,128,256){ $b=Draw $s; $m=New-Object IO.MemoryStream; $b.Save($m,[Drawing.Imaging.ImageFormat]::Png); $pngs+=,@($s,$m.ToArray()); if($s -eq 256){ $b.Save("$here\logo.png",[Drawing.Imaging.ImageFormat]::Png) } }
$o=New-Object IO.MemoryStream; $w=New-Object IO.BinaryWriter($o); $w.Write([uint16]0);$w.Write([uint16]1);$w.Write([uint16]$pngs.Count); $off=6+16*$pngs.Count
foreach($p in $pngs){ $w.Write([byte]($p[0]%256));$w.Write([byte]($p[0]%256));$w.Write([byte]0);$w.Write([byte]0);$w.Write([uint16]1);$w.Write([uint16]32);$w.Write([uint32]$p[1].Length);$w.Write([uint32]$off);$off+=$p[1].Length }
foreach($p in $pngs){ $w.Write([byte[]]$p[1]) }; [IO.File]::WriteAllBytes("$here\app.ico",$o.ToArray())
