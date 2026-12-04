using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Globalization;
namespace LumaDesk {
public static class EditorArt {
 public static Color Bg {get{return AppTheme.Bg;}} public static Color Panel {get{return AppTheme.Panel;}}
 public static Color Edge {get{return AppTheme.Edge;}} public static Color Accent {get{return AppTheme.Accent;}}
 public static Color Text {get{return AppTheme.Text;}} public static Color Muted {get{return AppTheme.Muted;}}
 public static void T(Graphics g,string text,float size,Color color,float x,float y,bool bold=false){using(var f=new Font(Scene.FontName,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(color))g.DrawString(text,f,b,x,y,StringFormat.GenericTypographic);}
 public static void Box(Graphics g,Rectangle r,Color c,int radius=8){Theme.Fill(g,r,c,radius);}
 public static void Border(Graphics g,Rectangle r,Color c,int radius=8){using(var p=Theme.Round(r,radius))using(var pen=new Pen(c))g.DrawPath(pen,p);}
 public static void Center(Graphics g,string text,Rectangle r,float size,Color c,bool bold=false){using(var f=new Font(Scene.FontName,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(c))using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})g.DrawString(text,f,b,r,fmt);}
 public static void Frame(Graphics g,bool alarm,bool editing){Scene.ConfigureGraphics(g);Box(g,new Rectangle(24,22,38,38),AppTheme.Selection,10);Center(g,alarm?"◷":"+",new Rectangle(24,22,38,38),23,Accent);T(g,editing?"Настроить событие":alarm?"Новый будильник":"Новое напоминание",23,Text,76,23,true);T(g,"LumaDesk  /  "+(alarm?"Время для важного":"Чтобы ничего не забыть"),11,Muted,77,53);
 T(g,"НАЗВАНИЕ",10,Muted,25,99,true);T(g,"ДАТА",10,Muted,25,180,true);T(g,"ВРЕМЯ",10,Muted,269,180,true);T(g,"ПОВТОР",10,Muted,25,266,true);T(g,"Не выбрано — один раз",11,Muted,320,266);T(g,"МЕЛОДИЯ",10,Muted,25,350,true);T(g,"Выбери настроение сигнала",11,Muted,310,350);T(g,"Отложить на",12,Muted,25,544);T(g,"мин",11,Muted,294,544);T(g,"Включено",12,Muted,351,544);
 using(var pen=new Pen(Edge))g.DrawLine(pen,24,582,496,582);T(g,"Местное время Windows",10,Muted,25,659);}
 public static void Field(Graphics g,Rectangle r){Box(g,r,Panel);Border(g,new Rectangle(r.X,r.Y,r.Width-1,r.Height-1),Edge);}
 public static void Button(Graphics g,Rectangle r,string text,bool primary,bool hover,bool selected=false){Box(g,r,selected?AppTheme.Selection:primary?AppTheme.Primary:hover?AppTheme.Hover:Panel);Center(g,text,r,13,primary?Color.White:Accent,true);}
 public static void Melody(Graphics g,Rectangle r,int index,bool selected,bool hover){Box(g,r,selected?AppTheme.Selection:hover?AppTheme.Hover:Panel);Border(g,new Rectangle(r.X,r.Y,r.Width-1,r.Height-1),selected?Accent:Edge);using(var p=new Pen(selected?Accent:Muted,1.5f))g.DrawEllipse(p,r.Right-22,r.Y+13,10,10);if(selected)using(var b=new SolidBrush(Accent))g.FillEllipse(b,r.Right-19,r.Y+16,4,4);T(g,Melodies.Names[index],12,Text,r.X+12,r.Y+14,true);T(g,Melodies.Descriptions[index],9,Muted,r.X+12,r.Y+42);}
 public static void Switch(Graphics g,Rectangle r,bool value){Box(g,r,value?AppTheme.Primary:Panel,r.Height/2);using(var b=new SolidBrush(value?Color.White:Muted))g.FillEllipse(b,r.X+(value?r.Width-r.Height+3:3),r.Y+3,r.Height-6,r.Height-6);}
 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
 public static void DarkChrome(Form form){try{int dark=AppTheme.Light?0:1;DwmSetWindowAttribute(form.Handle,20,ref dark,4);int corner=2;DwmSetWindowAttribute(form.Handle,33,ref corner,4);}catch{}}
}
public abstract class SmoothControl:Control {
 protected bool hover,pressed;protected Point pointer;protected virtual Rectangle ActiveBounds(Point point){return ClientRectangle;}
 protected SmoothControl(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);BackColor=EditorArt.Bg;Cursor=Cursors.Hand;TabStop=true;}
 protected override void OnMouseEnter(EventArgs e){pointer=PointToClient(System.Windows.Forms.Cursor.Position);hover=!ActiveBounds(pointer).IsEmpty;Invalidate();base.OnMouseEnter(e);}protected override void OnMouseLeave(EventArgs e){hover=false;pressed=false;Invalidate();base.OnMouseLeave(e);}protected override void OnGotFocus(EventArgs e){Invalidate();base.OnGotFocus(e);}protected override void OnLostFocus(EventArgs e){Invalidate();base.OnLostFocus(e);}
 protected override void OnMouseMove(MouseEventArgs e){var before=ActiveBounds(pointer);pointer=e.Location;bool active=!ActiveBounds(pointer).IsEmpty;if(before!=ActiveBounds(pointer)||active!=hover){hover=active;Invalidate();}if(!(this is EventRows))Cursor=active?Cursors.Hand:Cursors.Default;base.OnMouseMove(e);}
 protected override void OnMouseDown(MouseEventArgs e){if(e.Button==MouseButtons.Left){Focus();pressed=hover;Invalidate();}base.OnMouseDown(e);}
 protected override void OnMouseUp(MouseEventArgs e){pressed=false;Invalidate();base.OnMouseUp(e);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter){OnClick(EventArgs.Empty);e.Handled=true;e.SuppressKeyPress=true;}else base.OnKeyDown(e);}
 protected abstract void Draw(Graphics g);
 protected override void OnPaint(PaintEventArgs e)
 {
  if (Width < 1 || Height < 1) return;
  // WinForms already provides a double buffer for this control.
  var graphics = e.Graphics;
  var state = graphics.Save();
  try
  {
   Scene.ConfigureGraphics(graphics);
   Draw(graphics);
   if (Enabled && !(this is EventRows))
    DialogInteraction.Paint(graphics, hover ? ActiveBounds(pointer) : ClientRectangle,
      hover, Focused && ShowFocusCues, pressed);
  }
  finally { graphics.Restore(state); }
 }
}
public class SmoothButton:SmoothControl {public bool Primary,Selected;public SmoothButton(string text,Rectangle bounds,EventHandler click){Text=text;Bounds=bounds;AccessibleRole=AccessibleRole.PushButton;Click+=click;}protected override void Draw(Graphics g){EditorArt.Button(g,new Rectangle(0,0,Width,Height),Text,Primary,hover,Selected);}}
public class MelodyCard:SmoothControl {public int Index;public bool Selected;public MelodyCard(int index,Rectangle bounds,EventHandler click){Index=index;Bounds=bounds;AccessibleRole=AccessibleRole.RadioButton;AccessibleName=Melodies.Names[index];Click+=click;}protected override void Draw(Graphics g){EditorArt.Melody(g,new Rectangle(0,0,Width,Height),Index,Selected,hover);}}
public class Switch:SmoothControl {public bool Value;public Switch(Rectangle bounds,bool value){Bounds=bounds;Value=value;AccessibleName="Событие включено";AccessibleRole=AccessibleRole.CheckButton;Click+=(s,e)=>{Value=!Value;Invalidate();};}protected override void Draw(Graphics g){EditorArt.Switch(g,new Rectangle(0,0,Width,Height),Value);}}
public class Stepper:SmoothControl {public int Value=5;public Stepper(Rectangle bounds,int value){Bounds=bounds;Value=Math.Max(1,Math.Min(120,value));AccessibleName="Отложить на минут";AccessibleRole=AccessibleRole.SpinButton;MouseClick+=(s,e)=>{if(e.Button!=MouseButtons.Left)return;if(e.X<34)Change(-1);else if(e.X>=Width-34)Change(1);};}
 protected override Rectangle ActiveBounds(Point p){return p.X<34?new Rectangle(0,0,34,Height):p.X>=Width-34?new Rectangle(Width-34,0,34,Height):Rectangle.Empty;}
 void Change(int d){Value=Math.Max(1,Math.Min(120,Value+d));Invalidate();}protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Right){Change(1);e.Handled=true;}else if(e.KeyCode==Keys.Down||e.KeyCode==Keys.Left){Change(-1);e.Handled=true;}else base.OnKeyDown(e);}protected override void Draw(Graphics g){EditorArt.Field(g,new Rectangle(0,0,Width,Height));EditorArt.Center(g,"−",new Rectangle(0,0,34,Height),18,EditorArt.Accent);EditorArt.Center(g,Value.ToString(),new Rectangle(35,0,Width-70,Height),14,EditorArt.Text,true);EditorArt.Center(g,"+",new Rectangle(Width-34,0,34,Height),18,EditorArt.Accent);}}
public class DarkField:Panel {
 public TextBoxBase Input;public DarkField(Rectangle r,string text,string mask){Bounds=r;BackColor=EditorArt.Bg;Cursor=Cursors.IBeam;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);Input=mask==null?(TextBoxBase)new TextBox{MaxLength=100}:new MaskedTextBox{Mask=mask,PromptChar='_',AsciiOnly=true,Culture=CultureInfo.InvariantCulture,InsertKeyMode=InsertKeyMode.Overwrite};Input.BorderStyle=BorderStyle.None;Input.BackColor=EditorArt.Panel;Input.ForeColor=EditorArt.Text;Input.Font=new Font(Scene.FontName,11);Input.Text=text;Input.Bounds=new Rectangle(13,(r.Height-23)/2,r.Width-26,25);Input.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;Controls.Add(Input);MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left)Input.Focus();};}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;EditorArt.Field(e.Graphics,new Rectangle(0,0,Width,Height));}
}
public class CalendarPopup:ChromeForm {
 DateTime month,selected;Action<DateTime> chosen;int hot=-1;
 static int Target(Point p){if(new Rectangle(221,9,35,35).Contains(p))return 42;if(new Rectangle(259,9,35,35).Contains(p))return 43;if(p.X>=10&&p.X<290&&p.Y>=78&&p.Y<288){int cell=(p.Y-78)/35*7+(p.X-10)/40;return TargetBounds(cell).Contains(p)?cell:-1;}return -1;}
 static Rectangle TargetBounds(int target){return target==42?new Rectangle(221,9,35,35):target==43?new Rectangle(259,9,35,35):new Rectangle(10+target%7*40,78+target/7*35,36,31);}
 public CalendarPopup(DateTime date,Action<DateTime> choose){month=new DateTime(date.Year,date.Month,1);selected=date.Date;chosen=choose;SetContentSize(300,310);Text="Выбрать дату";BackColor=EditorArt.Bg;ForeColor=EditorArt.Text;StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;DoubleBuffered=true;KeyPreview=true;Deactivate+=(s,e)=>Close();KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();};MouseMove+=(s,e)=>{int target=Target(new Point(e.X,e.Y-CaptionHeight));if(target!=hot){hot=target;Invalidate();}if(e.Y>=CaptionHeight)Cursor=target>=0?Cursors.Hand:Cursors.Default;};MouseLeave+=(s,e)=>{hot=-1;Invalidate();};MouseClick+=(s,e)=>{if(e.Button!=MouseButtons.Left)return;int target=Target(new Point(e.X,e.Y-CaptionHeight));if(target==42||target==43){month=month.AddMonths(target==42?-1:1);Invalidate();}else if(target>=0){chosen(month.AddDays(target-((int)month.DayOfWeek+6)%7));Close();}};}
 protected override void OnShown(EventArgs e){base.OnShown(e);EditorArt.DarkChrome(this);}protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;var saved=g.Save();g.TranslateTransform(0,CaptionHeight);Scene.ConfigureGraphics(g);EditorArt.T(g,month.ToString("MMMM yyyy",Program.Ru),15,EditorArt.Text,14,18,true);EditorArt.Center(g,"‹",new Rectangle(221,9,35,35),23,EditorArt.Accent);EditorArt.Center(g,"›",new Rectangle(259,9,35,35),23,EditorArt.Accent);var names=new[]{"ПН","ВТ","СР","ЧТ","ПТ","СБ","ВС"};for(int i=0;i<7;i++)EditorArt.Center(g,names[i],new Rectangle(10+i*40,53,36,22),10,EditorArt.Muted);for(int i=0;i<42;i++){var d=month.AddDays(i-((int)month.DayOfWeek+6)%7);var r=new Rectangle(10+i%7*40,78+i/7*35,36,31);if(d==selected)EditorArt.Box(g,r,AppTheme.Primary,7);EditorArt.Center(g,d.Day.ToString(),r,13,d==selected?Color.White:d.Month==month.Month?EditorArt.Text:AppTheme.Muted,d==selected);}if(hot>=0)DialogInteraction.Paint(g,TargetBounds(hot),true,false);g.Restore(saved);}}
public class EditorForm:ChromeForm {
 public Item Result;Item original;string kind,sound;DarkField title,date,time;SmoothButton[] days=new SmoothButton[7];MelodyCard[] cards=new MelodyCard[3];Switch enabled;Stepper snooze;SmoothButton preview;MelodyPlayer player=new MelodyPlayer();Timer previewTimer=new Timer();Label status;bool previewing;
 public EditorForm(Item item,string eventKind,DateTime? day){original=item;kind=eventKind;sound=item==null?Melodies.Ids[0]:string.IsNullOrEmpty(item.Sound)?Melodies.Ids[0]:item.Sound;Text="LumaDesk · "+(kind=="alarm"?"Будильник":"Напоминание");SetContentSize(520,681);Font=Theme.F(10);BackColor=EditorArt.Bg;ForeColor=EditorArt.Text;StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;MinimizeBox=false;DoubleBuffered=true;KeyPreview=true;
 DateTime initial=item!=null?item.Next:day.HasValue?day.Value.Date.AddHours(9):DateTime.Now.AddMinutes(5);title=new DarkField(new Rectangle(24,122,472,43),item==null?(kind=="alarm"?"Будильник":"Напоминание"):item.Title,null);date=new DarkField(new Rectangle(24,201,228,44),initial.ToString("dd.MM.yyyy"),"00.00.0000");time=new DarkField(new Rectangle(268,201,228,44),initial.ToString("HH:mm"),"00:00");title.Input.AccessibleName="Название события";date.Input.AccessibleName="Дата дд.мм.гггг";time.Input.AccessibleName="Время часы минуты";Controls.AddRange(new Control[]{title,date,time});date.Input.Width=159;
 var calendar=new SmoothButton("▦",new Rectangle(185,7,35,30),(s,e)=>PickDate());calendar.Font=Theme.F(12);calendar.BackColor=EditorArt.Panel;calendar.AccessibleName="Выбрать дату в календаре";date.Controls.Add(calendar);
 string[] labels={"ПН","ВТ","СР","ЧТ","ПТ","СБ","ВС"};for(int i=0;i<7;i++){int index=i;days[i]=new SmoothButton(labels[i],new Rectangle(24+i*68,292,64,37),(s,e)=>{days[index].Selected=!days[index].Selected;days[index].Invalidate();});days[i].Selected=item!=null&&(item.Days&(1<<((i+1)%7)))!=0;days[i].AccessibleRole=AccessibleRole.CheckButton;days[i].AccessibleName=labels[i];Controls.Add(days[i]);}
 for(int i=0;i<3;i++){int index=i;cards[i]=new MelodyCard(i,new Rectangle(24+i*161,376,150,72),(s,e)=>ChooseSound(Melodies.Ids[index]));Controls.Add(cards[i]);}
 preview=new SmoothButton("▶  Прослушать",new Rectangle(24,461,172,34),(s,e)=>Preview());var custom=new SmoothButton("Свой WAV",new Rectangle(206,461,140,34),(s,e)=>{using(var f=new OpenFileDialog{Filter="Звуковой файл WAV|*.wav",Title="Мелодия события"})if(f.ShowDialog(this)==DialogResult.OK)ChooseSound(f.FileName);});Controls.Add(preview);Controls.Add(custom);
 status=new Label{Bounds=new Rectangle(25,505,470,23),BackColor=EditorArt.Bg,ForeColor=EditorArt.Muted,Font=Theme.F(9),AutoEllipsis=true};Controls.Add(status);snooze=new Stepper(new Rectangle(164,535,122,32),item==null?5:item.Snooze);enabled=new Switch(new Rectangle(441,538,54,26),item==null||item.Enabled);Controls.Add(snooze);Controls.Add(enabled);
 Controls.Add(new SmoothButton("Отмена",new Rectangle(24,605,143,40),(s,e)=>{DialogResult=DialogResult.Cancel;Close();}));var save=new SmoothButton("Сохранить",new Rectangle(179,605,317,40),(s,e)=>Save()){Primary=true};Controls.Add(save);previewTimer.Tick+=(s,e)=>StopPreview();FormClosing+=(s,e)=>StopPreview();KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape){DialogResult=DialogResult.Cancel;Close();}else if(e.Control&&e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;e.Handled=true;Save();}};UpdateSound();}
 protected override void OnShown(EventArgs e){base.OnShown(e);EditorArt.DarkChrome(this);title.Input.Focus();title.Input.SelectAll();}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var save=e.Graphics.Save();e.Graphics.TranslateTransform(0,CaptionHeight);EditorArt.Frame(e.Graphics,kind=="alarm",original!=null);e.Graphics.Restore(save);}
 void PickDate(){DateTime value;if(!DateTime.TryParseExact(date.Input.Text,"dd.MM.yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out value))value=DateTime.Today;var popup=new CalendarPopup(value,d=>date.Input.Text=d.ToString("dd.MM.yyyy"));var point=date.PointToScreen(new Point(0,date.Height+5));var screen=Screen.FromPoint(point).WorkingArea;popup.Location=new Point(Math.Max(screen.Left,Math.Min(point.X,screen.Right-popup.Width)),point.Y+popup.Height>screen.Bottom?date.PointToScreen(Point.Empty).Y-popup.Height:point.Y);popup.Show(this);}
 void ChooseSound(string value){StopPreview();sound=value;UpdateSound();}
 void UpdateSound(){int selected=Melodies.Index(sound);for(int i=0;i<3;i++){cards[i].Selected=selected==i;cards[i].Invalidate();}status.ForeColor=EditorArt.Muted;status.Text=selected>=0?"Выбрано: "+Melodies.Names[selected]:"Свой файл: "+Path.GetFileName(sound);}
 void Preview(){if(previewing){StopPreview();return;}try{player.Play(sound,false);previewing=true;preview.Text="■  Остановить";preview.Invalidate();previewTimer.Interval=Melodies.Duration(sound)+100;previewTimer.Start();UpdateSound();}catch{StopPreview();Error("Не удалось проиграть мелодию. Проверь WAV-файл и звук Windows.");}}
 void StopPreview(){previewTimer.Stop();player.Stop();previewing=false;if(preview!=null){preview.Text="▶  Прослушать";preview.Invalidate();}}
 void Error(string message){status.ForeColor=AppTheme.Error;status.Text=message;}
 void Save(){DateTime d,t;if(string.IsNullOrWhiteSpace(title.Input.Text)){Error("Напиши название события.");title.Input.Focus();return;}if(!DateTime.TryParseExact(date.Input.Text,"dd.MM.yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out d)){Error("Проверь дату: дд.мм.гггг.");date.Input.Focus();return;}if(!DateTime.TryParseExact(time.Input.Text,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t)){Error("Проверь время: часы от 00 до 23, минуты от 00 до 59.");time.Input.Focus();return;}int mask=0;for(int i=0;i<7;i++)if(days[i].Selected)mask|=1<<((i+1)%7);var a=new Item{Id=original==null?Guid.NewGuid().ToString():original.Id,Title=title.Input.Text.Trim(),Kind=kind,Days=mask,Next=d.Date.AddHours(t.Hour).AddMinutes(t.Minute),Sound=sound,Snooze=snooze.Value,Enabled=enabled.Value};if(mask!=0)a.Next=Host.Advance(a,a.Next>DateTime.Now?a.Next.AddTicks(-1):DateTime.Now);else if(a.Enabled&&a.Next<=DateTime.Now){Error("Выбери дату и время в будущем.");return;}if(Melodies.Index(sound)<0&&!File.Exists(sound)){Error("WAV-файл не найден. Выбери другую мелодию.");return;}Result=a;StopPreview();DialogResult=DialogResult.OK;Close();}
 protected override void Dispose(bool disposing){if(disposing){previewTimer.Dispose();player.Dispose();}base.Dispose(disposing);}
}
}
