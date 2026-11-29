using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace LumaDesk {
public class ChromeForm:Form {
 readonly DialogFields fields=new DialogFields();
 public const int CaptionHeight=42;bool closeHover,minimizeHover;public bool Resizable,AllowMinimize;bool resizing;int resizeEdge;Rectangle resizeOrigin;Point resizePointer;
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr window,int message,IntPtr wp,IntPtr lp);
 public ChromeForm(){FormBorderStyle=FormBorderStyle.None;BackColor=EditorArt.Bg;ForeColor=EditorArt.Text;Font=Theme.F(10);DoubleBuffered=true;StartPosition=FormStartPosition.CenterScreen;ShowInTaskbar=false;KeyPreview=true;}
 public ChromeForm(string title,int width,int height):this(){Text=title;SetContentSize(width,height);}
 public void SetContentSize(int width,int height){ClientSize=new Size(width,height+CaptionHeight);}
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ClassStyle|=0x00020000;cp.Style|=0x02000000;return cp;}}
 protected override void OnControlAdded(ControlEventArgs e){e.Control.Top+=CaptionHeight;base.OnControlAdded(e);if(fields!=null)fields.Attach(e.Control);}
 public static Rectangle MinimizeBounds(int width){return new Rectangle(width-81,7,30,28);}
 public static void PaintChrome(Graphics g,int width,int height,bool hover=false,bool allowMinimize=false,bool minimizeHover=false){g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;using(var b=new SolidBrush(AppTheme.Chrome))g.FillRectangle(b,0,0,width,CaptionHeight);EditorArt.T(g,"LumaDesk",11,EditorArt.Muted,20,15,true);if(allowMinimize){var r=MinimizeBounds(width);if(minimizeHover)EditorArt.Box(g,r,AppTheme.Hover,6);using(var p=new Pen(minimizeHover?AppTheme.Accent:EditorArt.Muted,1.5f))g.DrawLine(p,r.X+10,r.Y+14,r.Right-10,r.Y+14);}if(hover)EditorArt.Box(g,new Rectangle(width-43,7,30,28),AppTheme.Pick(Color.FromArgb(89,49,58),Color.FromArgb(255,225,229)),6);using(var p=new Pen(hover?AppTheme.Error:EditorArt.Muted,1.5f)){g.DrawLine(p,width-32,16,width-23,25);g.DrawLine(p,width-23,16,width-32,25);}using(var pen=new Pen(AppTheme.Edge)){g.DrawLine(pen,0,CaptionHeight-1,width,CaptionHeight-1);g.DrawRectangle(pen,0,0,width-1,height-1);}}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);PaintChrome(e.Graphics,Width,Height,closeHover,AllowMinimize,minimizeHover);PaintInteractions(e.Graphics);}
 protected void PaintInteractions(Graphics g){fields.Paint(g,this);}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(resizing){var p=System.Windows.Forms.Cursor.Position;Bounds=EditorSizing.Resize(resizeOrigin,new Point(p.X-resizePointer.X,p.Y-resizePointer.Y),resizeEdge);return;}int edge=Resizable?EditorSizing.Edge(Size,e.Location):0;if(edge!=0){Cursor=edge==5||edge==10?Cursors.SizeNWSE:edge==6||edge==9?Cursors.SizeNESW:(edge&3)!=0?Cursors.SizeWE:Cursors.SizeNS;return;}bool min=AllowMinimize&&MinimizeBounds(Width).Contains(e.Location);if(min!=minimizeHover){minimizeHover=min;Invalidate(MinimizeBounds(Width));}bool over=e.Y<CaptionHeight&&e.X>Width-48;if(over!=closeHover){closeHover=over;Invalidate(new Rectangle(Width-48,0,48,CaptionHeight));}Cursor=over||min?Cursors.Hand:e.Y<CaptionHeight?Cursors.SizeAll:Cursors.Default;}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);if(minimizeHover){minimizeHover=false;Invalidate(MinimizeBounds(Width));}if(closeHover){closeHover=false;Invalidate(new Rectangle(Width-48,0,48,CaptionHeight));}}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left&&Resizable&&(resizeEdge=EditorSizing.Edge(Size,e.Location))!=0){resizing=true;resizeOrigin=Bounds;resizePointer=System.Windows.Forms.Cursor.Position;Capture=true;return;}if(e.Button==MouseButtons.Left&&e.Y<CaptionHeight){if(e.X>Width-48){Close();return;}if(AllowMinimize&&MinimizeBounds(Width).Contains(e.Location)){WindowState=FormWindowState.Minimized;return;}ReleaseCapture();SendMessage(Handle,0x00A1,new IntPtr(2),IntPtr.Zero);}}
 protected override void OnMouseUp(MouseEventArgs e){if(resizing){resizing=false;Capture=false;}base.OnMouseUp(e);}
 protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)resizing=false;base.OnMouseCaptureChanged(e);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Escape){Close();e.Handled=true;}base.OnKeyDown(e);}
}
}
