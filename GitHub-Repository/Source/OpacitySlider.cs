using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
namespace LumaDesk {
public static class Transparency {
 public const int Maximum=60;
 public static int Clamp(int value){return Math.Max(0,Math.Min(Maximum,value));}
 public static int FromOpacity(int opacity){return Clamp(100-opacity);}
 public static int ToOpacity(int value){return 100-Clamp(value);}
 public static Rectangle Track(Size size){return new Rectangle(12,size.Height/2-2,Math.Max(1,size.Width-70),4);}
 public static int FromPoint(int x,Size size){var track=Track(size);return Clamp((int)Math.Round((x-track.Left)*Maximum/(double)track.Width));}
 public static void Paint(Graphics g,Size size,int value,bool hot,bool focus){value=Clamp(value);g.SmoothingMode=SmoothingMode.AntiAlias;var track=Track(size);float x=track.X+track.Width*value/(float)Maximum,y=size.Height/2f;Theme.Fill(g,track,AppTheme.Edge,2);if(x-track.X>=4)Theme.Fill(g,new Rectangle(track.X,track.Y,(int)(x-track.X),track.Height),AppTheme.Accent,2);if(hot||focus)using(var brush=new SolidBrush(Color.FromArgb(35,AppTheme.Accent)))g.FillEllipse(brush,x-11,y-11,22,22);using(var brush=new SolidBrush(AppTheme.Accent))g.FillEllipse(brush,x-7,y-7,14,14);using(var pen=new Pen(AppTheme.Pick(AppTheme.Bg,Color.White),2))g.DrawEllipse(pen,x-5,y-5,10,10);EditorArt.Center(g,value+"%",new Rectangle(size.Width-44,0,44,size.Height),12,AppTheme.Text,true);}
}
public sealed class OpacitySlider:Control {
 int value;bool dragging,hot;public event EventHandler ValueChanged;
 public int Value {get{return value;}set{int next=Transparency.Clamp(value);if(this.value==next)return;this.value=next;AccessibleDescription=next+" процентов прозрачности";Invalidate();if(ValueChanged!=null)ValueChanged(this,EventArgs.Empty);}}
 public OpacitySlider(Rectangle bounds,int initial){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable|ControlStyles.ResizeRedraw,true);Bounds=bounds;BackColor=AppTheme.Bg;TabStop=true;AccessibleRole=AccessibleRole.Slider;AccessibleName="Прозрачность виджетов";Value=initial;}
 bool TrackAt(Point point){return new Rectangle(0,0,Width-46,Height).Contains(point);}
 protected override void OnMouseDown(MouseEventArgs e){if(e.Button==MouseButtons.Left&&TrackAt(e.Location)){Focus();dragging=true;Capture=true;Value=Transparency.FromPoint(e.X,ClientSize);}base.OnMouseDown(e);}
 protected override void OnMouseMove(MouseEventArgs e){bool next=TrackAt(e.Location);if(next!=hot){hot=next;Invalidate();}Cursor=next||dragging?Cursors.Hand:Cursors.Default;if(dragging)Value=Transparency.FromPoint(e.X,ClientSize);base.OnMouseMove(e);}
 protected override void OnMouseLeave(EventArgs e){hot=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnMouseUp(MouseEventArgs e){if(e.Button==MouseButtons.Left){dragging=false;Capture=false;Invalidate();}base.OnMouseUp(e);}
 protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture){dragging=false;Invalidate();}base.OnMouseCaptureChanged(e);}
 protected override bool IsInputKey(Keys keyData){switch(keyData&Keys.KeyCode){case Keys.Left:case Keys.Right:case Keys.Up:case Keys.Down:case Keys.Home:case Keys.End:case Keys.PageUp:case Keys.PageDown:return true;default:return base.IsInputKey(keyData);}}
 protected override void OnKeyDown(KeyEventArgs e){switch(e.KeyCode){case Keys.Left:case Keys.Down:Value--;break;case Keys.Right:case Keys.Up:Value++;break;case Keys.Home:Value=0;break;case Keys.End:Value=Transparency.Maximum;break;case Keys.PageUp:Value+=10;break;case Keys.PageDown:Value-=10;break;default:base.OnKeyDown(e);return;}e.Handled=true;e.SuppressKeyPress=true;}
 protected override void OnGotFocus(EventArgs e){Invalidate();base.OnGotFocus(e);}protected override void OnLostFocus(EventArgs e){Invalidate();base.OnLostFocus(e);}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.Clear(BackColor);Transparency.Paint(e.Graphics,ClientSize,value,Enabled&&(hot||dragging),Enabled&&Focused);}
}
}
