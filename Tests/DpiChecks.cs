using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using LumaDesk;

class DpiChecks
{
 static void Check(bool success, string message)
 {
  if (!success) throw new Exception(message);
 }

 static void Main()
 {
  var now = new DateTime(2026, 12, 2, 13, 55, 0);
  var state = new State();
  foreach (bool light in new[] { false, true })
  {
   AppTheme.Change(light);
   foreach (int dpi in new[] { 96, 120, 144 })
   {
    for (int kind = 0; kind < WidgetSizes.Count; kind++)
    {
     int height = WidgetSizes.Height(kind);
     using (var result = Scene.Render(kind, height, now, now, state, null, "", dpi: dpi))
     {
      Check(result.Size == new Size(360 * dpi / 96, height * dpi / 96), "Incorrect bitmap size for DPI " + dpi);
      Check(result.GetPixel(0, 0).A == 0, "Rounded corner must remain transparent");
      Check(result.GetPixel(result.Width / 2, result.Height / 2).A > 0, "Widget background must remain visible");
     }
    }
   }
  }

  var addNote = NoteHeader.PlusBounds;
  var center = new Point(addNote.Left + addNote.Width / 2, addNote.Top + addNote.Height / 2);
  var mouse = new Point(WidgetDpi.Pixels(center.X, 120), WidgetDpi.Pixels(center.Y, 120));
  var logical = new Point(WidgetDpi.Logical(mouse.X, 120), WidgetDpi.Logical(mouse.Y, 120));
  var target = WidgetTargets.At(3, logical, state, now, now, null, 0);
  Check(target.Action == WidgetAction.AddNote, "Plus clicked via physical coordinates at 125%");

  using (var original = Scene.Render(0, 224, now, now, state, null, ""))
  using (var scaled = Scene.Render(0, 224, now, now, state, null, "", dpi: 120))
  using (var stretched = new Bitmap(450, 280))
  {
   using (var graphics = Graphics.FromImage(stretched))
   {
    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
    graphics.DrawImage(original, 0, 0, 450, 280);
   }
   int distinctPixels = 0;
   for (int y = 93; y < 145; y++)
    for (int x = 186; x < 355; x++)
     if (Math.Abs(scaled.GetPixel(x, y).R - stretched.GetPixel(x, y).R) > 30)
      distinctPixels++;
   Check(distinctPixels > 50, "125% clock digits must differ from bitmap enlargement");
  }

  var migrate = typeof(WidgetPlacement).GetMethod("UsePhysicalCoordinates", BindingFlags.Static | BindingFlags.NonPublic);
  state.Windows[0].X = 160;
  state.Windows[0].Y = 200;
  migrate.Invoke(null, new object[] { state, 1, 120 });
  Check(state.Windows[0].X == 200 && state.Windows[0].Y == 250, "Old single-screen placement scaled to 125%");
  Check(state.Windows[1].X == -1 && state.Windows[1].Y == -1, "Unassigned widgets stay unassigned");
  migrate.Invoke(null, new object[] { state, 1, 120 });
  Check(state.Windows[0].X == 200 && state.Windows[0].Y == 250, "Position migration happens once");
  state.Windows[0].X = -600;
  migrate.Invoke(null, new object[] { state, 2, 144 });
  Check(state.Windows[0].X == -600, "Secondary screen coordinates are preserved");

  Console.WriteLine("DPI checks passed for all five widgets at 100%, 125%, and 150% in both themes");
 }
}
