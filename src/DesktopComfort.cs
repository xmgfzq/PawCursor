using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Host-side pieces of the 2.2 companion guide adapted to the 1.5.4 custom
// Windows build: placement/mode state, fullscreen auto-hide, GUI flags for
// drag/menu protection, and the Alt+P / Alt+Shift+P shortcuts.
partial class DesktopCat
{
    bool pauseRegistered, reducedMotion, fullscreen, systemMenu;
    bool middleShortcut=true, studioShortcut=true, hideFullscreen, findSpace;
    int spot=Partner.Smart, distance, pauseKey=1;
    Point pin;
    double checkScreenAt, inspectAt;
    RectangleF caret;
    IntPtr foreground;

    Partner Role
    {
        get
        {
            return new Partner { Kind=Partner.Cat, Id=coat, Size=selected, Spot=spot, Pin=pin };
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Edges { public int Left,Top,Right,Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    struct GuiState
    {
        public int size,flags;
        public IntPtr active,focus,capture,menu,move,caret;
        public Edges rect;
    }
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint id, ref GuiState state);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr window, ref Point p);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] static extern IntPtr GetDesktopWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out Edges r);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr window, System.Text.StringBuilder name, int capacity);

    bool RefreshWorkArea(Partner role, Point pointer)
    {
        Point reference=role.Fixed?role.Pin:pointer;
        IntPtr mon=MonitorFromPoint(reference,2);
        if(ready && mon==monitor && count%80!=0)return false;
        Rectangle work=test ? SystemInformation.VirtualScreen : Screen.FromPoint(reference).WorkingArea;
        uint dx,dy;
        float next=!test && GetDpiForMonitor(mon,0,out dx,out dy)==0 ? dx/96f : 1;
        if(ready && mon==monitor && work==area && next==dpi)return false;
        monitor=mon; dpi=next; area=work; ready=true;
        return true;
    }

    static bool IsPrecise(IntPtr cursor, bool drag)
    {
        return cursor==Cursors.Cross.Handle || cursor==Cursors.SizeNS.Handle || cursor==Cursors.SizeWE.Handle ||
            cursor==Cursors.SizeNESW.Handle || cursor==Cursors.SizeNWSE.Handle || cursor==Cursors.SizeAll.Handle ||
            (drag && cursor==Cursors.IBeam.Handle);
    }

    static bool IsFullscreen()
    {
        IntPtr w=GetForegroundWindow();
        Edges r;
        if(w==IntPtr.Zero || w==GetShellWindow() || w==GetDesktopWindow() || !GetWindowRect(w,out r))return false;
        Rectangle screen=Screen.FromHandle(w).Bounds;
        if(r.Left>screen.Left || r.Top>screen.Top || r.Right<screen.Right || r.Bottom<screen.Bottom)return false;
        var name=new System.Text.StringBuilder(96);
        GetClassName(w,name,name.Capacity);
        string cls=name.ToString();
        return cls!="Progman" && cls!="WorkerW" && cls!="Shell_TrayWnd" && cls!="Shell_SecondaryTrayWnd";
    }

    bool SuspendForFullscreen()
    {
        if(test)return false;
        double now=clock.Elapsed.TotalSeconds;
        if(now>=checkScreenAt || studio.Visible)
        {
            checkScreenAt=now+.24;
            bool was=fullscreen;
            fullscreen=hideFullscreen && !studio.Visible && IsFullscreen();
            if(was!=fullscreen)
            {
                if(fullscreen)
                {
                    ready=false;
                    away=false;
                    cursorWatch.Reset();
                    guide.Reset();
                    timer.Interval=120;
                    Hide();
                    laserOverlay.HideOverlay();
                    ApplyCursorToy();
                }
                else
                {
                    checkScreenAt=0;
                }
            }
        }
        return fullscreen;
    }

    void InspectGui()
    {
        if(test)return;
        double now=clock.Elapsed.TotalSeconds;
        if(now<inspectAt)return;
        inspectAt=now+.07;
        if(findSpace) foreground=GetForegroundWindow();
        var state=new GuiState { size=Marshal.SizeOf(typeof(GuiState)) };
        bool ok=GetGUIThreadInfo(0,ref state);
        systemMenu=ok && (state.flags&0x1e)!=0;
        caret=RectangleF.Empty;
        if(ok && state.caret!=IntPtr.Zero && state.rect.Bottom>state.rect.Top)
        {
            var pt=new Point(state.rect.Left,state.rect.Top);
            if(ClientToScreen(state.caret,ref pt))
                caret=new RectangleF(pt.X,pt.Y,Math.Max(1,state.rect.Right-state.rect.Left),state.rect.Bottom-state.rect.Top);
        }
    }

    void ClearShortcuts()
    {
        if(hotkeyRegistered && IsHandleCreated) UnregisterHotKey(Handle,1);
        if(pauseRegistered && IsHandleCreated) UnregisterHotKey(Handle,2);
        hotkeyRegistered=pauseRegistered=false;
    }

    void RegisterShortcut()
    {
        if(test) return;
        if(studioShortcut && !hotkeyRegistered)
            hotkeyRegistered=RegisterHotKey(Handle,1,0x4001,0x50); // Alt + P
        if(pauseKey!=0 && !pauseRegistered)
            pauseRegistered=RegisterHotKey(Handle,2,pauseKey==1?0x4005u:0x4003u,0x50); // Alt+Shift/Alt+Ctrl + P
    }

    void TogglePause()
    {
        if(test) return;
        paused=!paused;
        ready=false;
        if(paused)
        {
            demo="";
            Hide();
            laserOverlay.HideOverlay();
            effects.Stop();
            wheel=0;
        }
        ApplyCursorToy();
        timer.Interval=paused?160:10;
        SyncStudio();
    }
}
