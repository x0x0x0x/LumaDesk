using System;using System.Drawing;using LumaDesk;
class NoteHeaderChecks {
 static int n;static void Check(bool ok,string text){if(!ok)throw new Exception(text);n++;Console.WriteLine("PASS "+text);}
 static void Main(){var s=new State();var now=new DateTime(2026,11,19);var r=NoteHeader.PlusBounds;using(var image=new Bitmap(360,60)){using(var g=Graphics.FromImage(image)){g.Clear(Color.Transparent);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;NoteHeader.DrawPlus(g);}int l=360,t=60,right=0,b=0;for(int y=0;y<image.Height;y++)for(int x=0;x<image.Width;x++)if(image.GetPixel(x,y).A>120){l=Math.Min(l,x);t=Math.Min(t,y);right=Math.Max(right,x+1);b=Math.Max(b,y+1);}Check(Math.Abs((l+right)-(r.Left+r.Right))<=3&&Math.Abs((t+b)-(r.Top+r.Bottom))<=3,"hover rectangle is centered around original plus glyph");Check(l>r.Left&&right<r.Right&&t>r.Top&&b<r.Bottom,"plus has padding on all sides");}
 Check(WidgetTargets.At(3,new Point(r.X+r.Width/2,r.Y+r.Height/2),s,now,now,null,0).Action==WidgetAction.AddNote,"plus center is clickable");Check(WidgetTargets.At(3,new Point(120,490),s,now,now,null,0).Action==WidgetAction.None,"removed quick field has no click action");
 foreach(bool light in new[]{false,true}){s.LightTheme=light;using(var image=Scene.Render(3,284,now,now,s,null,"")){bool clean=true;for(int y=248;y<=265;y++)for(int x=20;x<340;x++)if(image.GetPixel(x,y)!=image.GetPixel(200,y)){clean=false;break;}Check(clean,"no quick field fill underline or placeholder light="+light);}}
 Console.WriteLine(n+" notes header checks passed");}
}
