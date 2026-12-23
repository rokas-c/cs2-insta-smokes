using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class InstaSmokes {
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindow(string cls,string name);
    [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr w,int x,int y,int width,int height,bool repaint);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr w,int cmd);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr w);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    static IntPtr Viewer() { return FindWindow("Chrome_WidgetWin_1","Insta Smokes · CS2"); }

    [STAThread] static void Main() {
        SetProcessDPIAware();
        var html=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Insta Smokes.html");
        var brave=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"BraveSoftware\Brave-Browser\Application\brave.exe");
        try {
            var window=Viewer();
            if(window==IntPtr.Zero) {
                if(!File.Exists(html)) throw new FileNotFoundException("Keep Insta Smokes.html next to the launcher.");
                if(!File.Exists(brave)) { Process.Start(html); return; }
                Process.Start(brave,"--app="+new Uri(html).AbsoluteUri);
                for(int i=0;i<120 && window==IntPtr.Zero;i++) {
                    Thread.Sleep(80);
                    window=Viewer();
                }
                if(window==IntPtr.Zero) return;
            }
            var side=Screen.AllScreens.Where(s=>!s.Primary).OrderBy(s=>(double)s.Bounds.Width/s.Bounds.Height).FirstOrDefault();
            if(side!=null && !side.Equals(Screen.FromHandle(window))) {
                ShowWindow(window,9);
                var a=side.WorkingArea;
                MoveWindow(window,a.X+16,a.Y+16,a.Width-32,a.Height-32,true);
            }
            ShowWindow(window,3);
            SetForegroundWindow(window);
        } catch(Exception e) { MessageBox.Show(e.Message,"Insta Smokes"); }
    }
}
