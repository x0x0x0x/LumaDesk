using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
namespace LumaDesk {
// The app uses the system DPI consistently for HWNDs and screen coordinates.
public static class WidgetDpi
{
 public const int Default = 96;
 public static int SystemDpi { get; private set; } = Default;

 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern uint GetDpiForSystem();

 internal static void Initialize()
 {
  SetProcessDPIAware();
  // GetDpiForSystem returns 96 if Windows compatibility settings enforce
  // an unaware context, so we don't apply the scaling twice in that case.
  try
  {
   int dpi = (int)GetDpiForSystem();
   if (dpi > 0) SystemDpi = dpi;
  }
  catch (EntryPointNotFoundException)
  {
   using (var graphics = Graphics.FromHwnd(IntPtr.Zero))
    SystemDpi = Math.Max(1, (int)Math.Round(graphics.DpiX));
  }
 }

 public static int Pixels(int logical, int dpi)
 {
  return Rescale(logical, Default, dpi);
 }

 public static int Rescale(int value, int fromDpi, int toDpi)
 {
  return (int)Math.Round(value * (double)toDpi / fromDpi, MidpointRounding.AwayFromZero);
 }

 public static int Logical(int pixels, int dpi)
 {
  return (int)Math.Floor(pixels * (double)Default / dpi);
 }
}

// Per-pixel alpha avoids the binary clipping of a Form.Region.
public static class NativeSurface {
 [StructLayout(LayoutKind.Sequential)]struct Point {public int X,Y;public Point(int x,int y){X=x;Y=y;}}
 [StructLayout(LayoutKind.Sequential)]struct Size {public int Width,Height;public Size(int w,int h){Width=w;Height=h;}}
 [StructLayout(LayoutKind.Sequential,Pack=1)]struct Blend {public byte Operation,Flags,Opacity,Alpha;}
 [StructLayout(LayoutKind.Sequential)]struct Header {public uint Size;public int Width,Height;public ushort Planes,Bits;public uint Compression,ImageSize;public int Xppm,Yppm;public uint Used,Important;}
 [DllImport("user32.dll",SetLastError=true)]static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr screen,ref Point dst,ref Size size,IntPtr source,ref Point src,uint key,ref Blend blend,uint flags);
 [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr window);
 [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr window,IntPtr dc);
 [DllImport("gdi32.dll",SetLastError=true)]static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll",SetLastError=true)]static extern IntPtr CreateDIBSection(IntPtr dc,ref Header info,uint usage,out IntPtr bits,IntPtr section,uint offset);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
 // One reusable transfer buffer replaces hundreds of per-row interop calls.
 [ThreadStatic]static byte[] transfer;
 internal static void CopyPixels(BitmapData locked,IntPtr pixels,int width,int height){
  int rowBytes=checked(width*4),size=checked(rowBytes*height);
  int needed=locked.Stride==rowBytes?size:rowBytes;
  if(transfer==null||transfer.Length<needed)transfer=new byte[needed];
  if(locked.Stride==rowBytes){Marshal.Copy(locked.Scan0,transfer,0,size);Marshal.Copy(transfer,0,pixels,size);}
  else for(int y=0;y<height;y++){Marshal.Copy(IntPtr.Add(locked.Scan0,y*locked.Stride),transfer,0,rowBytes);Marshal.Copy(transfer,0,IntPtr.Add(pixels,y*rowBytes),rowBytes);}
 }
 public static void Present(IntPtr window,Rectangle bounds,Bitmap image,byte opacity){
 IntPtr screen=IntPtr.Zero,dc=IntPtr.Zero,dib=IntPtr.Zero,previous=IntPtr.Zero;
 try{screen=GetDC(IntPtr.Zero);if(screen==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());dc=CreateCompatibleDC(screen);if(dc==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
 var info=new Header{Size=40,Width=image.Width,Height=-image.Height,Planes=1,Bits=32};IntPtr pixels;dib=CreateDIBSection(dc,ref info,0,out pixels,IntPtr.Zero,0);if(dib==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
 var locked=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{CopyPixels(locked,pixels,image.Width,image.Height);}finally{image.UnlockBits(locked);}
 previous=SelectObject(dc,dib);var dst=new Point(bounds.X,bounds.Y);var src=new Point(0,0);var size=new Size(image.Width,image.Height);var blend=new Blend{Operation=0,Flags=0,Opacity=opacity,Alpha=1};if(!UpdateLayeredWindow(window,screen,ref dst,ref size,dc,ref src,0,ref blend,2))throw new Win32Exception(Marshal.GetLastWin32Error());
 }finally{if(previous!=IntPtr.Zero&&dc!=IntPtr.Zero)SelectObject(dc,previous);if(dib!=IntPtr.Zero)DeleteObject(dib);if(dc!=IntPtr.Zero)DeleteDC(dc);if(screen!=IntPtr.Zero)ReleaseDC(IntPtr.Zero,screen);}}
}
}
