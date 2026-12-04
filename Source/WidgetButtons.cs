using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace LumaDesk {
public static class WidgetButtons {
 public static readonly Rectangle WeatherRefreshBounds=new Rectangle(307,14,36,36);
 public static readonly Rectangle CalendarAddBounds=new Rectangle(18,482,156,28);
 public static readonly Rectangle CalendarAllBounds=new Rectangle(182,482,160,28);
 public static void CalendarFooter(Graphics g,bool hasEvents){CalendarButton(g,CalendarAddBounds,"+  Добавить");CalendarButton(g,CalendarAllBounds,"Все напоминания");}
 static void CalendarButton(Graphics g,Rectangle bounds,string text){Theme.Fill(g,bounds,AppTheme.Panel,8);Scene.DrawWidgetLabel(g, target => {using(var font=new Font(Scene.FontName,12,FontStyle.Bold,GraphicsUnit.Pixel))using(var brush=new SolidBrush(DesktopArt.Accent))using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap})target.DrawString(text,font,brush,bounds,format);});}
 public static void Refresh(Graphics g){float cx=WeatherRefreshBounds.X+WeatherRefreshBounds.Width/2f,cy=WeatherRefreshBounds.Y+WeatherRefreshBounds.Height/2f,r=7.5f;using(var p=new Pen(DesktopArt.Accent,1.7f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){g.DrawArc(p,cx-r,cy-r,2*r,2*r,40,285);double a=-35*Math.PI/180;var tip=new PointF(cx+r*(float)Math.Cos(a),cy+r*(float)Math.Sin(a));float tx=-(float)Math.Sin(a),ty=(float)Math.Cos(a);g.DrawLines(p,new[]{new PointF(tip.X-tx*4-ty*2.7f,tip.Y-ty*4+tx*2.7f),tip,new PointF(tip.X-tx*4+ty*2.7f,tip.Y-ty*4-tx*2.7f)});}}
}
}
