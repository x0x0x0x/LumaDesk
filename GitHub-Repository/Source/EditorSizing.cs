using System;using System.Drawing;
namespace LumaDesk {
public static class EditorSizing {
 public static readonly Size Default=new Size(560,656),Minimum=new Size(480,526),Maximum=new Size(4096,4096);
 public static Size Clamp(int width,int height){return new Size(Math.Max(Minimum.Width,Math.Min(Maximum.Width,width<=0?Default.Width:width)),Math.Max(Minimum.Height,Math.Min(Maximum.Height,height<=0?Default.Height:height)));}
 public static int Edge(Size size,Point p){if(p.X<0||p.Y<0||p.X>=size.Width||p.Y>=size.Height)return 0;int edge=p.X<8?1:p.X>=size.Width-8?2:0;return edge|(p.Y<8?4:p.Y>=size.Height-8?8:0);}
 public static Rectangle Resize(Rectangle origin,Point delta,int edge){int left=origin.Left,top=origin.Top,width=origin.Width,height=origin.Height;if((edge&1)!=0){width=Clamp(origin.Width-delta.X,origin.Height).Width;left=origin.Right-width;}else if((edge&2)!=0)width=Clamp(origin.Width+delta.X,origin.Height).Width;if((edge&4)!=0){height=Clamp(origin.Width,origin.Height-delta.Y).Height;top=origin.Bottom-height;}else if((edge&8)!=0)height=Clamp(origin.Width,origin.Height+delta.Y).Height;return new Rectangle(left,top,width,height);}
 public static Rectangle Body(Size client){return new Rectangle(38,ChromeForm.CaptionHeight+224,client.Width-76,client.Height-ChromeForm.CaptionHeight-364);}
}
}
