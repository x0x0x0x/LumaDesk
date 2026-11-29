using System;
using System.Drawing;
using System.Linq;
namespace LumaDesk {
public static class WidgetSizes {public const int Count=5;public static int Height(int kind){return kind==0||kind==4?224:kind==1?520:284;}}
public static class WidgetPlacement {
 public static Point Restore(Placement saved,Size size,Rectangle[] areas,Rectangle primary,int index){
  bool assigned=saved.X!=-1||saved.Y!=-1;
  var point=assigned?new Point(saved.X,saved.Y):new Point(primary.Left+32+(index==1?372:index==3||index==4?744:0),primary.Top+32+(index==2?236:index==4?296:0));
  // Keep exact coordinates, including negative monitor coordinates, if the
  // title can still be grabbed. Only recover windows on disconnected screens.
  var title=new Rectangle(point.X,point.Y,size.Width,48);
  if(areas.Any(area=>{var visible=Rectangle.Intersect(area,title);return visible.Width>=48&&visible.Height>=24;}))return point;
  return new Point(primary.Right-size.Width-24,primary.Top+24+index*42);
 }
}
}
