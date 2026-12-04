using System;
using System.Drawing;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
namespace LumaDesk {
public static class Scene {
 public static Color Blue {get{return AppTheme.Pick(Color.FromArgb(158,175,236),Color.FromArgb(0,95,184));}}
 public static Color Ink {get{return AppTheme.Pick(Color.FromArgb(238,240,247),Color.FromArgb(30,37,48));}}
 public static Color Muted {get{return AppTheme.Pick(Color.FromArgb(153,160,179),Color.FromArgb(91,104,121));}}
 public static Color Paper {get{return Theme.Bg;}} public static Color Night {get{return AppTheme.Bg;}}
 public static readonly string FontName=PickFont();
 static string PickFont()
 {
  using (var fonts = new InstalledFontCollection())
  {
   foreach (string name in new[] { "Segoe UI", "Arial", "DejaVu Sans" })
   {
    foreach (var family in fonts.Families)
     if (string.Equals(family.Name, name, StringComparison.OrdinalIgnoreCase) &&
         family.IsStyleAvailable(FontStyle.Regular) && family.IsStyleAvailable(FontStyle.Bold))
      return family.Name;
   }
  }
  using (var fallback = FontFamily.GenericSansSerif) return fallback.Name;
 }

 internal static void ConfigureGraphics(Graphics graphics)
 {
  graphics.SmoothingMode = SmoothingMode.AntiAlias;
  // Grayscale antialiasing preserves text coverage on the layered ARGB surface.
  graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
  graphics.PixelOffsetMode = PixelOffsetMode.None;
 }
 static void T(Graphics g,string t,float size,Color c,float x,float y,bool bold=false){using(var f=new Font(FontName,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(c))using(var fmt=new StringFormat(StringFormat.GenericTypographic)){fmt.FormatFlags=StringFormatFlags.NoWrap;g.DrawString(t,f,b,x,y,fmt);}}
 static void TC(Graphics g,string t,float size,Color c,Rectangle r,bool bold=false){using(var f=new Font(FontName,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(c))using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})g.DrawString(t,f,b,r,fmt);}
 static void Box(Graphics g,Rectangle r,Color c,int rad=7){Theme.Fill(g,r,c,rad);}
 static void Line(Graphics g,Color c,float x,float y,float xx,float yy,float width=1.5f){using(var p=new Pen(c,width){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(p,x,y,xx,yy);}
 static void Dot(Graphics g,Color c,float x,float y,float size){using(var b=new SolidBrush(c))g.FillEllipse(b,x,y,size,size);}
 static void Chevron(Graphics g,float x,float y,Color c,bool right){float d=right?1:-1;Line(g,c,x-d*3,y-4,x+d*1,y);Line(g,c,x+d*1,y,x-d*3,y+4);}

 public static void Logo(Graphics g,Rectangle r){var saved=g.Save();g.TranslateTransform(r.X,r.Y);g.ScaleTransform(r.Width/256f,r.Height/256f);using(var path=Theme.Round(new Rectangle(0,0,256,256),48))using(var brush=new LinearGradientBrush(new Rectangle(0,0,256,256),Color.FromArgb(48,52,70),Color.FromArgb(22,24,33),65f))g.FillPath(brush,path);
 Box(g,new Rectangle(49,48,65,65),Color.FromArgb(153,185,181),22);Box(g,new Rectangle(128,48,80,65),Color.FromArgb(151,163,210),22);Box(g,new Rectangle(49,127,65,80),Color.White,22);Box(g,new Rectangle(128,127,80,80),Color.FromArgb(191,173,164),25);Dot(g,Color.FromArgb(36,39,54),152,151,32);g.Restore(saved);}
 static void Header(Graphics g,string text,Color c,int type){if(type==0){using(var pen=new Pen(c,1.6f))g.DrawEllipse(pen,24,25,14,14);Line(g,c,31,28,31,32);Line(g,c,31,32,34,34);}else if(type==1){using(var p=new Pen(c,1.6f))g.DrawRectangle(p,24,25,15,14);Line(g,c,24,29,39,29);Line(g,c,28,23,28,27);Line(g,c,35,23,35,27);}else if(type==3){using(var pen=new Pen(c,1.6f)){g.DrawRectangle(pen,25,24,13,16);g.DrawLine(pen,28,29,35,29);g.DrawLine(pen,28,33,35,33);}}else WeatherIcon(g,25,25,0,16);T(g,text,12,c,48,25,true);}
 // While drawing the widget geometry, capture text commands and their layout clips.
 // Replay the labels at the final pixel size before drawing the hover decoration.
 [ThreadStatic] static WidgetLabels currentLabels;

 sealed class WidgetLabels
 {
  internal readonly Graphics Source;
  internal readonly List<Action<Graphics>> Commands = new List<Action<Graphics>>();

  internal WidgetLabels(Graphics source) { Source = source; }
 }

 internal static void DrawWidgetLabel(Graphics graphics, Action<Graphics> draw)
 {
  var labels = currentLabels;
  if (labels == null || !ReferenceEquals(graphics, labels.Source))
  {
   draw(graphics);
   return;
  }
  var clip = graphics.ClipBounds;
  labels.Commands.Add(destination =>
  {
   var saved = destination.Save();
   try
   {
    destination.IntersectClip(clip);
    draw(destination);
   }
   finally { destination.Restore(saved); }
  });
 }

 public static Bitmap Render(int kind, int height, DateTime now, DateTime month, State state,
     WeatherData weather, string status, int noteOffset = 0, WidgetHit hover = null, bool pressed = false, int dpi = WidgetDpi.Default)
 {
  const int logicalWidth = 360;
  int width = WidgetDpi.Pixels(logicalWidth, dpi);
  int pixelHeight = WidgetDpi.Pixels(height, dpi);
  float dpiScale = dpi / (float)WidgetDpi.Default;
  const int scale = 2;
  var image = new Bitmap(width, pixelHeight, PixelFormat.Format32bppPArgb);
  try
  {
   using (var large = new Bitmap(width * scale, pixelHeight * scale, PixelFormat.Format32bppPArgb))
   using (var geometry = Graphics.FromImage(large))
   using (var destination = Graphics.FromImage(image))
   {
    geometry.ScaleTransform(scale * dpiScale, scale * dpiScale);
    var labels = new WidgetLabels(geometry);
    var previousLabels = currentLabels;
    currentLabels = labels;
    try { DesktopArt.Paint(geometry, kind, height, now, month, state, weather, status, noteOffset); }
    finally { currentLabels = previousLabels; }

    using (var attributes = new ImageAttributes())
    {
     destination.CompositingMode = CompositingMode.SourceCopy;
     destination.InterpolationMode = InterpolationMode.HighQualityBicubic;
     destination.PixelOffsetMode = PixelOffsetMode.HighQuality;
     attributes.SetWrapMode(WrapMode.TileFlipXY);
     destination.DrawImage(large, new Rectangle(0, 0, width, pixelHeight), 0, 0,
       large.Width, large.Height, GraphicsUnit.Pixel, attributes);
    }
    destination.CompositingMode = CompositingMode.SourceOver;
    ConfigureGraphics(destination);
    destination.ScaleTransform(dpiScale, dpiScale);
    foreach (var draw in labels.Commands) draw(destination);
    WidgetTargets.PaintHover(destination, hover, pressed);
   }
   return image;
  }
  catch
  {
   image.Dispose();
   throw;
  }
 }
 public static void Paint(Graphics g,int kind,int height,DateTime now,DateTime month,State state,WeatherData weather,string status,int noteOffset=0,WidgetHit hover=null,bool pressed=false){DesktopArt.Paint(g,kind,height,now,month,state,weather,status,noteOffset);WidgetTargets.PaintHover(g,hover,pressed);}

 static void Clock(Graphics g,DateTime n,State s){Color pale=Muted;Header(g,"ЧАСЫ",pale,0);T(g,n.ToString("HH:mm"),70,Ink,23,62,true);if(s.Seconds){Box(g,new Rectangle(291,96,45,38),AppTheme.Pick(Color.FromArgb(21,255,255,255),Color.FromArgb(229,238,249)),6);TC(g,n.ToString("ss"),23,Blue,new Rectangle(291,95,45,38));}
 T(g,n.ToString("dddd, d MMMM",Program.Ru),14,pale,28,145);Box(g,new Rectangle(22,184,316,31),AppTheme.Panel,6);var a=s.Items.Where(x=>x.Kind=="alarm"&&x.Enabled).OrderBy(x=>x.Next).FirstOrDefault();Bell(g,34,192,Blue);T(g,a==null?"Добавить будильник":a.Next.ToString("dd.MM  ·  HH:mm")+"   Будильник",12,Ink,58,192);Chevron(g,322,200,Blue,true);}
 static void Bell(Graphics g,int x,int y,Color c){using(var p=new Pen(c,1.6f)){g.DrawArc(p,x+2,y,11,12,180,180);g.DrawLine(p,x+2,y+6,x+1,y+11);g.DrawLine(p,x+13,y+6,x+14,y+11);g.DrawLine(p,x+1,y+11,x+14,y+11);g.DrawArc(p,x+5,y+11,5,4,0,180);}}
 static void Calendar(Graphics g,DateTime now,DateTime month,State s){Header(g,"КАЛЕНДАРЬ",Muted,1);string title=month.ToString("MMMM",Program.Ru);title=char.ToUpper(title[0],Program.Ru)+title.Substring(1);T(g,title,26,Ink,23,61,true);T(g,month.Year.ToString(),13,Muted,25,94);Box(g,new Rectangle(261,62,33,32),AppTheme.Panel,6);Box(g,new Rectangle(301,62,33,32),AppTheme.Panel,6);Chevron(g,278,78,Ink,false);Chevron(g,318,78,Ink,true);
 string[] names={"ПН","ВТ","СР","ЧТ","ПТ","СБ","ВС"};for(int i=0;i<7;i++)TC(g,names[i],10,i>4?Blue:Muted,new Rectangle(22+i*45,111,36,18),true);
 var first=new DateTime(month.Year,month.Month,1);int off=((int)first.DayOfWeek+6)%7;for(int i=0;i<42;i++){var d=first.AddDays(i-off);int x=22+(i%7)*45,y=130+(i/7)*34;bool today=d.Date==now.Date;if(today)Box(g,new Rectangle(x,y,36,31),AppTheme.Primary,6);TC(g,d.Day.ToString(),13,today?Color.White:d.Month!=month.Month?AppTheme.Pick(Color.FromArgb(84,89,108),Color.FromArgb(137,148,162)):i%7>4?Blue:Ink,new Rectangle(x,y,36,29),today);if(s.Items.Any(a=>a.Kind=="reminder"&&a.Enabled&&Host.MatchesDate(a,d)))Dot(g,today?Color.White:Blue,x+16,y+26,3);}
 Box(g,new Rectangle(22,346,316,29),AppTheme.Panel,6);T(g,"Напоминания",12,Blue,35,353,true);Chevron(g,322,361,Blue,true);}
 public static void WeatherIcon(Graphics g,float x,float y,int code,float size){var save=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size/64,size/64);bool sun=code<=2;bool snow=code==69||code>=71&&code<=77||code>=85&&code<=86;bool rain=code>=51&&code<=67||code>=80&&code<=82;
 if(sun){for(int i=0;i<8;i++){double a=i*Math.PI/4;Line(g,Color.FromArgb(206,182,125),24+(float)Math.Cos(a)*16,23+(float)Math.Sin(a)*16,24+(float)Math.Cos(a)*21,23+(float)Math.Sin(a)*21,3);}Dot(g,Color.FromArgb(226,204,154),11,10,26);}
 if(code!=0){using(var brush=new LinearGradientBrush(new Rectangle(8,18,52,38),Color.FromArgb(196,204,225),Color.FromArgb(124,139,175),90f)){g.FillEllipse(brush,12,29,27,24);g.FillEllipse(brush,25,18,29,34);g.FillEllipse(brush,39,31,23,22);g.FillRectangle(brush,25,36,27,17);}if(rain)for(int i=0;i<3;i++)Line(g,Blue,24+i*12,56,21+i*12,62,3);if(snow)for(int i=0;i<3;i++){Line(g,Blue,22+i*13,57,22+i*13,63,2);Line(g,Blue,19+i*13,60,25+i*13,60,2);}if(code>=95){using(var b=new SolidBrush(Color.FromArgb(255,183,62)))g.FillPolygon(b,new[]{new Point(34,45),new Point(26,58),new Point(34,58),new Point(30,67),new Point(45,52),new Point(36,52)});}if(code>=45&&code<=48)for(int i=0;i<2;i++)Line(g,Color.FromArgb(133,166,209),11,55+i*6,54,55+i*6,3);}
 g.Restore(save);}
 static string Desc(int c){if(c==69)return "Мокрый снег";if(c==0)return "Ясно";if(c<=3)return "Облачно";if(c<=48)return "Туман";if(c<=57)return "Морось";if(c<=67)return "Дождь";if(c<=77)return "Снег";if(c<=82)return "Ливни";if(c<=86)return "Снегопад";return "Гроза";}
 static string Temp(double v){return (v>0?"+":"")+Math.Round(v).ToString(CultureInfo.InvariantCulture)+"°";}
 static void Weather(Graphics g,int height,DateTime now,State s,WeatherData w,string status){Header(g,"ПОГОДА",Muted,2);string city=s.City.Length>23?s.City.Substring(0,22)+"…":s.City;T(g,city,25,Ink,23,59,true);Line(g,Muted,322,70,327,75);Line(g,Muted,327,75,332,70);
 if(w==null){bool loading=status.StartsWith("Загрузка");WeatherIcon(g,151,106,3,58);TC(g,loading?"Загружаем погоду":"Не удалось обновить погоду",15,Ink,new Rectangle(20,174,320,23),true);TC(g,loading?"Получаем прогноз для твоего города":"Проверь подключение и попробуй ещё раз",11,Muted,new Rectangle(20,201,320,18));Box(g,new Rectangle(22,231,151,34),AppTheme.Primary,6);TC(g,"Повторить",12,Color.White,new Rectangle(22,231,151,34),true);Box(g,new Rectangle(185,231,153,34),AppTheme.Panel,6);TC(g,"Выбрать город",12,Blue,new Rectangle(185,231,153,34),true);T(g,"MET Norway / Open-Meteo",9,Muted,24,280);return;}
 T(g,Temp(w.current.temperature_2m),62,Ink,21,99,true);WeatherIcon(g,243,104,w.current.weather_code,83);T(g,Desc(w.current.weather_code),13,Muted,27,169);Box(g,new Rectangle(22,195,151,29),AppTheme.Panel,6);T(g,(w.current.relative_humidity_2m.HasValue?"Влажность "+Math.Round(w.current.relative_humidity_2m.Value)+"%":"Ощущается "+Temp(w.current.apparent_temperature)),11,Muted,32,203);Box(g,new Rectangle(185,195,153,29),AppTheme.Panel,6);T(g,"Ветер "+w.current.wind_speed_10m.ToString("0.#")+" м/с",11,Muted,198,203);
 T(g,"НА СЛЕДУЮЩИЕ 7 ДНЕЙ",10,Muted,25,240,true);int row=0;DateTime cityNow;DateTime.TryParse(w.current.time,CultureInfo.InvariantCulture,DateTimeStyles.None,out cityNow);for(int i=0;i<w.daily.time.Length&&row<7;i++){DateTime d;if(!DateTime.TryParse(w.daily.time[i],CultureInfo.InvariantCulture,DateTimeStyles.None,out d)||d.Date<=cityNow.Date)continue;int y=263+row*25;T(g,d.ToString("ddd",Program.Ru),12,Ink,25,y+4,row==0);T(g,d.ToString("dd.MM"),10,Muted,61,y+6);WeatherIcon(g,118,y,w.daily.weather_code[i],24);T(g,Desc(w.daily.weather_code[i]),10,Muted,154,y+6);T(g,Temp(w.daily.temperature_2m_max[i]),12,Ink,267,y+4,true);T(g,Temp(w.daily.temperature_2m_min[i]),11,Muted,310,y+5);row++;}
 Line(g,AppTheme.Pick(Color.FromArgb(57,60,76),Color.FromArgb(215,224,236)),23,448,337,448,1);string footer=(w.Provider??"Open-Meteo")+" · "+status;footer=footer.Length>45?footer.Substring(0,44)+"…":footer;T(g,footer,9,Muted,24,459);using(var p=new Pen(Blue,1.5f))g.DrawArc(p,321,458,12,12,40,280);Line(g,Blue,332,458,334,463);Line(g,Blue,334,463,329,462);
 }
}
}
