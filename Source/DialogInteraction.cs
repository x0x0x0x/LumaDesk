using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Collections.Generic;using System.Windows.Forms;
namespace LumaDesk {
public static class DialogInteraction {
 public static void Paint(Graphics g,Rectangle bounds,bool hover,bool focus,bool pressed=false){if(bounds.Width<4||bounds.Height<4||(!hover&&!focus))return;var save=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;bounds.Inflate(-1,-1);int radius=Math.Min(7,Math.Min(bounds.Width,bounds.Height)/2);using(var path=Theme.Round(bounds,radius)){if(hover)using(var b=new SolidBrush(Color.FromArgb(pressed?46:AppTheme.Light?18:24,AppTheme.Accent)))g.FillPath(b,path);using(var p=new Pen(Color.FromArgb(focus||pressed?235:175,AppTheme.Accent),focus||pressed?1.8f:1.2f))g.DrawPath(p,path);}g.Restore(save);}
}
// Covers native controls added to any dialog, including dynamically rebuilt account forms.
public sealed class DialogFields {
 readonly HashSet<Control> watched=new HashSet<Control>();readonly HashSet<Control> hovered=new HashSet<Control>();
 static bool Native(Control c){if(c.Parent is DarkField||c.Parent is NumericUpDown||c.Parent is ComboBox)return false;return c is CheckBox||c is ListBox||(c is ComboBox&&((ComboBox)c).DropDownStyle==ComboBoxStyle.DropDownList);}
 public void Attach(Control control){if(!watched.Add(control))return;control.ControlAdded+=(s,e)=>Attach(e.Control);control.Disposed+=(s,e)=>{watched.Remove(control);hovered.Remove(control);};
 if(control is Panel&&!(control is DarkField))control.Paint+=(s,e)=>Paint(e.Graphics,control);
 Control owner=Native(control)?control:null;
 if(owner!=null){if(control is CheckBox)control.Cursor=Cursors.Hand;control.MouseEnter+=(s,e)=>{hovered.Add(owner);Invalidate(owner);};control.MouseLeave+=(s,e)=>{hovered.Remove(owner);Invalidate(owner);};control.GotFocus+=(s,e)=>Invalidate(owner);control.LostFocus+=(s,e)=>Invalidate(owner);control.EnabledChanged+=(s,e)=>{if(!control.Enabled)hovered.Remove(owner);Invalidate(control);};control.SizeChanged+=(s,e)=>Invalidate(control);control.LocationChanged+=(s,e)=>Invalidate(control);}
 foreach(Control child in control.Controls)Attach(child);}
 static void Invalidate(Control control){if(control.Parent!=null&&!control.Parent.IsDisposed)control.Parent.Invalidate();}
 public void Paint(Graphics g,Control parent){foreach(Control c in parent.Controls)if(Native(c)&&c.Enabled&&c.Visible){var bounds=c.Bounds;bounds.Inflate(3,3);DialogInteraction.Paint(g,bounds,hovered.Contains(c),c.ContainsFocus);}}
}
public static class EventRowTargets {
 public static Rectangle EditBounds(int width,int y){return new Rectangle(width-102,y+48,32,28);}
 public static Rectangle DeleteBounds(int width,int y){return new Rectangle(width-64,y+48,32,28);}
 // 1 edit, 2 enable, 3 delete; returned bounds are also used for the highlight.
 public static int At(int width,Point p,int offset,int count,out int index,out Rectangle bounds){index=(p.Y+offset)/94;bounds=Rectangle.Empty;if(p.Y<0||index<0||index>=count||(p.Y+offset)%94>=84||p.X<0||p.X>=width-10)return 0;int y=index*94-offset;var toggle=new Rectangle(width-84,y+13,56,32);var delete=DeleteBounds(width,y);var edit=EditBounds(width,y);if(toggle.Contains(p)){bounds=toggle;return 2;}if(delete.Contains(p)){bounds=delete;return 3;}bounds=edit.Contains(p)?edit:new Rectangle(0,y,width-10,84);return 1;}
}
}
