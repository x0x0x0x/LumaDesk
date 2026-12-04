using System;
using System.Drawing;
using System.Linq;
namespace LumaDesk {
public static class WidgetSizes {public const int Count=5;public static int Height(int kind){return kind==0||kind==4?224:kind==1?520:284;}}
public static class WidgetPlacement {
 internal static bool UsePhysicalCoordinates(State state,int displays,int dpi)
 {
  int previous=state.PlacementDpi>0?state.PlacementDpi:WidgetDpi.Default;
  if(previous==dpi)return false;
  // Old DPI-unaware settings use 96-DPI coordinates. With multiple monitors
  // their origins may differ; retain positions and let Restore validate them.
  if(displays==1)
   foreach(var position in state.Windows)
    if(position.X!=-1||position.Y!=-1)
    {
     position.X=WidgetDpi.Rescale(position.X,previous,dpi);
     position.Y=WidgetDpi.Rescale(position.Y,previous,dpi);
    }
  state.PlacementDpi=dpi;
  return true;
 }

 public static Point Restore(Placement saved,Size size,Rectangle[] areas,Rectangle primary,int index,int dpi=WidgetDpi.Default){
  bool assigned=saved.X!=-1||saved.Y!=-1;
  var point=assigned?new Point(saved.X,saved.Y):new Point(primary.Left+WidgetDpi.Pixels(32+(index==1?372:index==3||index==4?744:0),dpi),primary.Top+WidgetDpi.Pixels(32+(index==2?236:index==4?296:0),dpi));
  // Keep exact coordinates, including negative monitor coordinates, if the
  // title can still be grabbed. Only recover windows on disconnected screens.
  var title=new Rectangle(point.X,point.Y,size.Width,WidgetDpi.Pixels(48,dpi));
  if(areas.Any(area=>{var visible=Rectangle.Intersect(area,title);return visible.Width>=WidgetDpi.Pixels(48,dpi)&&visible.Height>=WidgetDpi.Pixels(24,dpi);}))return point;
  return new Point(primary.Right-size.Width-WidgetDpi.Pixels(24,dpi),primary.Top+WidgetDpi.Pixels(24+index*42,dpi));
 }
}
}
