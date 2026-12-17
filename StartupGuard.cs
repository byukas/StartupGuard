using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Microsoft.Win32;

namespace StartupGuard
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            EnableDpiAwareness();

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\StartupGuard_SingleInstance", out createdNew))
            {
                if (!createdNew)
                    return;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayAppContext());
                GC.KeepAlive(mutex);
            }
        }

        private static void EnableDpiAwareness()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                if (NativeMethods.SetProcessDpiAwarenessContext(new IntPtr(-4)))
                    return;
            }
            catch
            {
            }

            try
            {
                NativeMethods.SetProcessDPIAware();
            }
            catch
            {
            }
        }
    }

    internal static class Config
    {
        public const bool WatchRootTasks = true;
        public const int DebounceMs = 350;
    }

    internal sealed class ThemePalette
    {
        public bool IsDark;
        public Color WindowBg;
        public Color CardBg;
        public Color CardBorder;
        public Color InputBg;
        public Color InputBorder;
        public Color FooterBg;
        public Color Divider;
        public Color TextPrimary;
        public Color TextSecondary;

        public Color PrimaryBg;
        public Color PrimaryHover;
        public Color PrimaryPress;
        public Color PrimaryBorder;
        public Color PrimaryText;

        public Color DangerBg;
        public Color DangerHover;
        public Color DangerPress;
        public Color DangerText;

        public Color BadgeNewBg;
        public Color BadgeNewText;
        public Color BadgeModBg;
        public Color BadgeModText;
        public Color BadgeKindBg;
        public Color BadgeKindText;

        public Color ErrorBannerBg;
        public Color ErrorBannerText;

        public Color MenuBg;
        public Color MenuBorder;
        public Color MenuHover;
        public Color MenuSeparator;

        public static bool IsSystemDarkMode()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (key != null)
                    {
                        object val = key.GetValue("AppsUseLightTheme");
                        if (val is int)
                            return ((int)val) == 0;
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        public static bool IsTaskbarDarkMode()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (key != null)
                    {
                        object val = key.GetValue("SystemUsesLightTheme");
                        if (val is int)
                            return ((int)val) == 0;
                    }
                }
            }
            catch
            {
            }
            return true;
        }

        public static ThemePalette Current()
        {
            return IsSystemDarkMode() ? CreateDark() : CreateLight();
        }

        private static ThemePalette CreateDark()
        {
            ThemePalette t = new ThemePalette();
            t.IsDark = true;
            t.WindowBg = Color.FromArgb(32, 32, 32);
            t.CardBg = Color.FromArgb(43, 43, 43);
            t.CardBorder = Color.FromArgb(62, 62, 62);
            t.InputBg = Color.FromArgb(34, 34, 34);
            t.InputBorder = Color.FromArgb(68, 68, 68);
            t.FooterBg = Color.FromArgb(26, 26, 26);
            t.Divider = Color.FromArgb(52, 52, 52);
            t.TextPrimary = Color.FromArgb(243, 243, 243);
            t.TextSecondary = Color.FromArgb(166, 166, 166);

            t.PrimaryBg = Color.FromArgb(53, 53, 53);
            t.PrimaryHover = Color.FromArgb(64, 64, 64);
            t.PrimaryPress = Color.FromArgb(45, 45, 45);
            t.PrimaryBorder = Color.FromArgb(78, 78, 78);
            t.PrimaryText = Color.FromArgb(245, 245, 245);

            t.DangerBg = Color.FromArgb(196, 43, 28);
            t.DangerHover = Color.FromArgb(217, 56, 41);
            t.DangerPress = Color.FromArgb(168, 34, 21);
            t.DangerText = Color.White;

            t.BadgeNewBg = Color.FromArgb(68, 39, 38);
            t.BadgeNewText = Color.FromArgb(255, 153, 164);
            t.BadgeModBg = Color.FromArgb(67, 53, 25);
            t.BadgeModText = Color.FromArgb(252, 225, 0);
            t.BadgeKindBg = Color.FromArgb(46, 56, 70);
            t.BadgeKindText = Color.FromArgb(124, 200, 255);

            t.ErrorBannerBg = Color.FromArgb(68, 39, 38);
            t.ErrorBannerText = Color.FromArgb(255, 168, 176);

            t.MenuBg = Color.FromArgb(44, 44, 44);
            t.MenuBorder = Color.FromArgb(68, 68, 68);
            t.MenuHover = Color.FromArgb(60, 60, 60);
            t.MenuSeparator = Color.FromArgb(64, 64, 64);
            return t;
        }

        private static ThemePalette CreateLight()
        {
            ThemePalette t = new ThemePalette();
            t.IsDark = false;
            t.WindowBg = Color.FromArgb(243, 243, 243);
            t.CardBg = Color.White;
            t.CardBorder = Color.FromArgb(229, 229, 229);
            t.InputBg = Color.FromArgb(250, 250, 250);
            t.InputBorder = Color.FromArgb(218, 218, 218);
            t.FooterBg = Color.FromArgb(236, 236, 236);
            t.Divider = Color.FromArgb(222, 222, 222);
            t.TextPrimary = Color.FromArgb(26, 26, 26);
            t.TextSecondary = Color.FromArgb(95, 95, 95);

            t.PrimaryBg = Color.White;
            t.PrimaryHover = Color.FromArgb(246, 246, 246);
            t.PrimaryPress = Color.FromArgb(236, 236, 236);
            t.PrimaryBorder = Color.FromArgb(204, 204, 204);
            t.PrimaryText = Color.FromArgb(26, 26, 26);

            t.DangerBg = Color.FromArgb(196, 43, 28);
            t.DangerHover = Color.FromArgb(178, 36, 22);
            t.DangerPress = Color.FromArgb(154, 30, 18);
            t.DangerText = Color.White;

            t.BadgeNewBg = Color.FromArgb(253, 231, 233);
            t.BadgeNewText = Color.FromArgb(196, 43, 28);
            t.BadgeModBg = Color.FromArgb(255, 244, 206);
            t.BadgeModText = Color.FromArgb(138, 83, 0);
            t.BadgeKindBg = Color.FromArgb(232, 242, 252);
            t.BadgeKindText = Color.FromArgb(0, 95, 184);

            t.ErrorBannerBg = Color.FromArgb(253, 231, 233);
            t.ErrorBannerText = Color.FromArgb(164, 30, 20);

            t.MenuBg = Color.FromArgb(249, 249, 249);
            t.MenuBorder = Color.FromArgb(216, 216, 216);
            t.MenuHover = Color.FromArgb(234, 234, 234);
            t.MenuSeparator = Color.FromArgb(226, 226, 226);
            return t;
        }
    }

    internal sealed class RegTarget
    {
        public RegistryHive Hive;
        public IntPtr NativeHive;
        public string RootName;
        public string SubKey;

        public RegTarget(RegistryHive hive, IntPtr nativeHive, string rootName, string subKey)
        {
            Hive = hive;
            NativeHive = nativeHive;
            RootName = rootName;
            SubKey = subKey;
        }

        public string FullPath
        {
            get { return RootName + "\\" + SubKey; }
        }
    }

    internal sealed class RegWatcher
    {
        public RegTarget Target;
        public ManualResetEvent Event;
        public IntPtr KeyHandle;
        public string WatchedSubKey;
        public bool WatchSubtree;
        public uint Filter;
        public bool IsFallback;
        public bool Active;
    }

    internal sealed class StartupEntry
    {
        public string Id;
        public string Kind; // REG, FILE, TASK
        public string Location;
        public string Name;
        public string Value;
        public string OldValue;
        public string Status;
        public bool IsModified;
        public RegistryHive Hive;
        public string SubKey;
        public string FilePath;
    }

    internal static class NativeMethods
    {
        public static readonly IntPtr HKEY_CURRENT_USER = new IntPtr(unchecked((int)0x80000001));
        public static readonly IntPtr HKEY_LOCAL_MACHINE = new IntPtr(unchecked((int)0x80000002));

        public const uint KEY_NOTIFY = 0x0010u;
        public const uint KEY_WOW64_64KEY = 0x0100u;

        public const uint REG_NOTIFY_CHANGE_NAME = 0x00000001u;
        public const uint REG_NOTIFY_CHANGE_LAST_SET = 0x00000004u;

        public const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWCP_ROUND = 2;

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
        public static extern int RegOpenKeyExW(
            IntPtr hKey,
            string lpSubKey,
            uint ulOptions,
            uint samDesired,
            out IntPtr phkResult);

        [DllImport("advapi32.dll")]
        public static extern int RegNotifyChangeKeyValue(
            IntPtr hKey,
            bool bWatchSubtree,
            uint dwNotifyFilter,
            IntPtr hEvent,
            bool fAsynchronous);

        [DllImport("advapi32.dll")]
        public static extern int RegCloseKey(IntPtr hKey);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        public static void ApplyWindowChrome(IntPtr hwnd, bool dark)
        {
            if (hwnd == IntPtr.Zero)
                return;

            try
            {
                int useDark = dark ? 1 : 0;
                if (DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int)) != 0)
                    DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref useDark, sizeof(int));

                int corner = DWMWCP_ROUND;
                DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));
            }
            catch
            {
            }
        }

        public static void ApplyControlScrollbarTheme(IntPtr hwnd, bool dark)
        {
            if (hwnd == IntPtr.Zero)
                return;
            try
            {
                SetWindowTheme(hwnd, dark ? "DarkMode_Explorer" : "Explorer", null);
            }
            catch
            {
            }
        }
    }

    internal static class UiHelpers
    {
        public static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            if (diameter <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            if (diameter > bounds.Width)
                diameter = bounds.Width;
            if (diameter > bounds.Height)
                diameter = bounds.Height;

            Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Icon CreateShieldIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                PointF[] shield = new PointF[]
                {
                    new PointF(16f, 2f),
                    new PointF(28f, 6.5f),
                    new PointF(27f, 16.5f),
                    new PointF(22.5f, 24.5f),
                    new PointF(16f, 30f),
                    new PointF(9.5f, 24.5f),
                    new PointF(5f, 16.5f),
                    new PointF(4f, 6.5f)
                };

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(shield);
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new Rectangle(0, 0, 32, 32),
                        Color.FromArgb(72, 168, 255),
                        Color.FromArgb(24, 114, 224),
                        LinearGradientMode.Vertical))
                    {
                        g.FillPath(brush, path);
                    }
                    using (Pen borderPen = new Pen(Color.FromArgb(165, 220, 255), 1.4f))
                    {
                        g.DrawPath(borderPen, path);
                    }
                }

                using (Pen checkPen = new Pen(Color.White, 2.8f))
                {
                    checkPen.StartCap = LineCap.Round;
                    checkPen.EndCap = LineCap.Round;
                    checkPen.LineJoin = LineJoin.Round;
                    g.DrawLines(checkPen, new PointF[]
                    {
                        new PointF(10.5f, 16.2f),
                        new PointF(14.3f, 20.0f),
                        new PointF(21.8f, 12.2f)
                    });
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        public static Icon CreateTrayIcon(bool darkTaskbar, bool hasAlert)
        {
            int size = Math.Max(16, Math.Min(64, SystemInformation.SmallIconSize.Width));
            float s = size / 16f;
            Color stroke = darkTaskbar ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24);

            using (Bitmap bmp = new Bitmap(size, size))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);

                PointF[] shield = new PointF[]
                {
                    new PointF(8.0f * s, 1.4f * s),
                    new PointF(13.6f * s, 3.6f * s),
                    new PointF(13.2f * s, 8.6f * s),
                    new PointF(11.1f * s, 12.2f * s),
                    new PointF(8.0f * s, 14.6f * s),
                    new PointF(4.9f * s, 12.2f * s),
                    new PointF(2.8f * s, 8.6f * s),
                    new PointF(2.4f * s, 3.6f * s)
                };

                using (Pen p = new Pen(stroke, Math.Max(1.3f, 1.45f * s)))
                {
                    p.LineJoin = LineJoin.Round;
                    g.DrawPolygon(p, shield);
                }

                using (Pen check = new Pen(stroke, Math.Max(1.3f, 1.45f * s)))
                {
                    check.StartCap = LineCap.Round;
                    check.EndCap = LineCap.Round;
                    check.LineJoin = LineJoin.Round;
                    g.DrawLines(check, new PointF[]
                    {
                        new PointF(5.5f * s, 8.0f * s),
                        new PointF(7.3f * s, 9.8f * s),
                        new PointF(10.8f * s, 6.0f * s)
                    });
                }

                if (hasAlert)
                {
                    float d = 5.4f * s;
                    float x = size - d - 0.6f * s;
                    float y = size - d - 0.6f * s;
                    using (SolidBrush badge = new SolidBrush(Color.FromArgb(232, 65, 52)))
                    {
                        g.FillEllipse(badge, x, y, d, d);
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        public static float GetScaleFactor(Form form)
        {
            try
            {
                if (form.IsHandleCreated)
                {
                    uint dpi = NativeMethods.GetDpiForWindow(form.Handle);
                    if (dpi >= 96)
                        return dpi / 96f;
                }
            }
            catch
            {
            }

            try
            {
                using (Graphics g = form.CreateGraphics())
                {
                    return g.DpiX / 96f;
                }
            }
            catch
            {
                return 1f;
            }
        }
    }

    internal sealed class RoundedPanel : Panel
    {
        public Color FillColor = Color.Transparent;
        public Color BorderColor = Color.Transparent;
        public int CornerRadius = 8;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color parentBg = Parent != null ? Parent.BackColor : BackColor;
            using (SolidBrush bg = new SolidBrush(parentBg))
            {
                e.Graphics.FillRectangle(bg, ClientRectangle);
            }

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiHelpers.CreateRoundedRect(rect, CornerRadius))
            {
                using (SolidBrush fill = new SolidBrush(FillColor))
                {
                    e.Graphics.FillPath(fill, path);
                }
                if (BorderColor != Color.Transparent)
                {
                    using (Pen pen = new Pen(BorderColor, 1f))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }
    }

    internal sealed class BadgeLabel : Control
    {
        public Color PillBackColor;
        public Color PillForeColor;
        public int CornerRadius = 5;

        public BadgeLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color parentBg = Parent != null ? Parent.BackColor : BackColor;
            using (SolidBrush bg = new SolidBrush(parentBg))
            {
                e.Graphics.FillRectangle(bg, ClientRectangle);
            }

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiHelpers.CreateRoundedRect(rect, CornerRadius))
            using (SolidBrush fill = new SolidBrush(PillBackColor))
            {
                e.Graphics.FillPath(fill, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                PillForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    internal sealed class ModernButton : Button
    {
        public Color NormalBg;
        public Color HoverBg;
        public Color PressBg;
        public Color BorderCol;
        public Color TextCol;
        public int CornerRadius = 6;

        private bool _hover;
        private bool _pressed;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _pressed = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBg = Parent != null ? Parent.BackColor : SystemColors.Control;
            using (SolidBrush clearBrush = new SolidBrush(parentBg))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            Color bg = _pressed ? PressBg : (_hover ? HoverBg : NormalBg);
            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);

            using (GraphicsPath path = UiHelpers.CreateRoundedRect(rect, CornerRadius))
            {
                using (SolidBrush fill = new SolidBrush(bg))
                {
                    g.FillPath(fill, path);
                }

                Color border = (Focused && ShowFocusCues) ? Color.FromArgb(96, 205, 255) : BorderCol;
                if (border != Color.Transparent)
                {
                    using (Pen pen = new Pen(border, (Focused && ShowFocusCues) ? 1.5f : 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                TextCol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    internal sealed class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly ThemePalette _theme;

        public ModernMenuRenderer(ThemePalette theme)
        {
            _theme = theme;
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush bg = new SolidBrush(_theme.MenuBg))
            {
                e.Graphics.FillRectangle(bg, e.AffectedBounds);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            Rectangle r = new Rectangle(0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
            using (Pen pen = new Pen(_theme.MenuBorder, 1f))
            {
                e.Graphics.DrawRectangle(pen, r);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(4, 1, e.Item.Width - 9, e.Item.Height - 3);
            if (e.Item.Selected && e.Item.Enabled)
            {
                using (GraphicsPath path = UiHelpers.CreateRoundedRect(rect, 4))
                using (SolidBrush hover = new SolidBrush(_theme.MenuHover))
                {
                    e.Graphics.FillPath(hover, path);
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? _theme.TextPrimary : _theme.TextSecondary;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen pen = new Pen(_theme.MenuSeparator, 1f))
            {
                e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
            }
        }
    }

    internal sealed class TrayAppContext : ApplicationContext
    {
        private readonly RegTarget[] _regTargets;
        private readonly string[] _startupDirs;
        private readonly string _tasksDir;

        private readonly List<RegWatcher> _regWatchers = new List<RegWatcher>();
        private readonly List<FileSystemWatcher> _dirWatchers = new List<FileSystemWatcher>();
        private readonly ManualResetEvent _stopEvent = new ManualResetEvent(false);
        private readonly ManualResetEvent _watchersReady = new ManualResetEvent(false);
        private readonly object _sync = new object();

        private readonly Control _uiInvoker;
        private readonly Icon _appIcon;
        private Icon _trayIconImage;
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _trayMenu;
        private readonly System.Windows.Forms.Timer _debounceTimer;
        private readonly Queue<StartupEntry> _alertQueue = new Queue<StartupEntry>();

        private Dictionary<string, StartupEntry> _baseline = new Dictionary<string, StartupEntry>(StringComparer.OrdinalIgnoreCase);
        private Thread _regThread;
        private bool _alertOpen;
        private volatile bool _disposing;

        public TrayAppContext()
        {
            _regTargets = new RegTarget[]
            {
                new RegTarget(RegistryHive.CurrentUser, NativeMethods.HKEY_CURRENT_USER, "HKCU", @"Software\Microsoft\Windows\CurrentVersion\Run"),
                new RegTarget(RegistryHive.CurrentUser, NativeMethods.HKEY_CURRENT_USER, "HKCU", @"Software\Microsoft\Windows\CurrentVersion\RunOnce"),
                new RegTarget(RegistryHive.CurrentUser, NativeMethods.HKEY_CURRENT_USER, "HKCU", @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer\Run"),
                new RegTarget(RegistryHive.LocalMachine, NativeMethods.HKEY_LOCAL_MACHINE, "HKLM", @"Software\Microsoft\Windows\CurrentVersion\Run"),
                new RegTarget(RegistryHive.LocalMachine, NativeMethods.HKEY_LOCAL_MACHINE, "HKLM", @"Software\Microsoft\Windows\CurrentVersion\RunOnce"),
                new RegTarget(RegistryHive.LocalMachine, NativeMethods.HKEY_LOCAL_MACHINE, "HKLM", @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer\Run"),
                new RegTarget(RegistryHive.LocalMachine, NativeMethods.HKEY_LOCAL_MACHINE, "HKLM", @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run"),
                new RegTarget(RegistryHive.LocalMachine, NativeMethods.HKEY_LOCAL_MACHINE, "HKLM", @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\RunOnce")
            };

            List<string> dirs = new List<string>();
            string userStartup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            string commonStartup = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup);
            if (!string.IsNullOrEmpty(userStartup))
                dirs.Add(userStartup);
            if (!string.IsNullOrEmpty(commonStartup))
                dirs.Add(commonStartup);
            _startupDirs = dirs.ToArray();

            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
                _tasksDir = Path.Combine(winDir, @"Sysnative\Tasks");
            else
                _tasksDir = Path.Combine(winDir, @"System32\Tasks");

            _uiInvoker = new Control();
            IntPtr forceHandle = _uiInvoker.Handle;
            if (forceHandle == IntPtr.Zero)
                throw new InvalidOperationException("Failed to initialize UI message invoker.");

            _debounceTimer = new System.Windows.Forms.Timer();
            _debounceTimer.Interval = Config.DebounceMs;
            _debounceTimer.Tick += OnDebounceTick;

            _trayMenu = new ContextMenuStrip();
            _trayMenu.ShowImageMargin = false;
            _trayMenu.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _trayMenu.Padding = new Padding(2, 4, 2, 4);
            _trayMenu.Items.Add("Check now", null, delegate { CheckStartup(true); });
            _trayMenu.Items.Add("WinAPI watchers status", null, delegate { ShowWatcherStatus(); });
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add("Exit", null, delegate { ExitApp(); });
            _trayMenu.Opening += delegate { ApplyTrayMenuTheme(); };
            ApplyTrayMenuTheme();

            _appIcon = UiHelpers.CreateShieldIcon();

            _trayIcon = new NotifyIcon();
            _trayIcon.Text = "Startup Guard (WinAPI)";
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.DoubleClick += delegate { ShowWatcherStatus(); };
            UpdateTrayIcon(false);
            _trayIcon.Visible = true;

            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

            StartWatchers();
            _baseline = TakeSnapshot();
        }

        private void UpdateTrayIcon(bool hasAlert)
        {
            Icon next = UiHelpers.CreateTrayIcon(ThemePalette.IsTaskbarDarkMode(), hasAlert);
            Icon prev = _trayIconImage;
            _trayIconImage = next;
            _trayIcon.Icon = next;
            if (prev != null)
                prev.Dispose();
        }

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if ((e.Category != UserPreferenceCategory.General && e.Category != UserPreferenceCategory.Color) || _disposing)
                return;

            try
            {
                if (_uiInvoker.IsHandleCreated)
                {
                    _uiInvoker.BeginInvoke(new MethodInvoker(delegate
                    {
                        if (!_disposing)
                            UpdateTrayIcon(_alertOpen || _alertQueue.Count > 0);
                    }));
                }
            }
            catch
            {
            }
        }

        private void ApplyTrayMenuTheme()
        {
            ThemePalette theme = ThemePalette.Current();
            _trayMenu.Renderer = new ModernMenuRenderer(theme);
            _trayMenu.BackColor = theme.MenuBg;
            _trayMenu.ForeColor = theme.TextPrimary;
            for (int i = 0; i < _trayMenu.Items.Count; i++)
            {
                _trayMenu.Items[i].Padding = new Padding(10, 4, 14, 4);
            }
        }

        private void StartWatchers()
        {
            for (int i = 0; i < _regTargets.Length; i++)
            {
                RegWatcher rw = new RegWatcher();
                rw.Target = _regTargets[i];
                rw.Event = new ManualResetEvent(false);
                rw.KeyHandle = IntPtr.Zero;
                rw.WatchedSubKey = string.Empty;
                _regWatchers.Add(rw);
            }

            _regThread = new Thread(RegistryWatcherLoop);
            _regThread.IsBackground = true;
            _regThread.Name = "StartupGuard_RegWatcher";
            _regThread.Start();

            _watchersReady.WaitOne(2000);

            List<string> watchDirs = new List<string>(_startupDirs);
            if (Config.WatchRootTasks)
                watchDirs.Add(_tasksDir);

            for (int i = 0; i < watchDirs.Count; i++)
            {
                string dir = watchDirs[i];
                if (!Directory.Exists(dir))
                    continue;

                try
                {
                    FileSystemWatcher fsw = new FileSystemWatcher(dir);
                    fsw.IncludeSubdirectories = false;
                    fsw.NotifyFilter = NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite | NotifyFilters.CreationTime;
                    fsw.Created += OnFsEvent;
                    fsw.Changed += OnFsEvent;
                    fsw.Renamed += OnFsRenamed;
                    fsw.Deleted += OnFsEvent;
                    fsw.Error += OnFsError;
                    fsw.EnableRaisingEvents = true;
                    _dirWatchers.Add(fsw);
                }
                catch
                {
                }
            }
        }

        private void RegistryWatcherLoop()
        {
            WaitHandle[] handles = new WaitHandle[1 + _regWatchers.Count];
            handles[0] = _stopEvent;

            for (int i = 0; i < _regWatchers.Count; i++)
            {
                BindRegWatcher(_regWatchers[i]);
                handles[i + 1] = _regWatchers[i].Event;
            }

            _watchersReady.Set();

            while (!_disposing)
            {
                int idx;
                try
                {
                    idx = WaitHandle.WaitAny(handles);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }

                if (idx == 0 || _disposing)
                    break;

                if (idx > 0 && idx - 1 < _regWatchers.Count)
                {
                    HandleRegSignal(_regWatchers[idx - 1]);

                    for (int j = 0; j < _regWatchers.Count; j++)
                    {
                        if (j == idx - 1)
                            continue;
                        if (_regWatchers[j].Event.WaitOne(0))
                            HandleRegSignal(_regWatchers[j]);
                    }

                    ScheduleDebouncedCheck();
                }
            }
        }

        private void HandleRegSignal(RegWatcher rw)
        {
            rw.Event.Reset();

            if (rw.IsFallback)
            {
                BindRegWatcher(rw);
                return;
            }

            if (!ArmRegWatcher(rw))
                BindRegWatcher(rw);
        }

        private bool BindRegWatcher(RegWatcher rw)
        {
            lock (_sync)
            {
                if (rw.KeyHandle != IntPtr.Zero)
                {
                    NativeMethods.RegCloseKey(rw.KeyHandle);
                    rw.KeyHandle = IntPtr.Zero;
                }

                string cur = rw.Target.SubKey;
                bool isExact = true;

                while (!string.IsNullOrEmpty(cur))
                {
                    IntPtr hKey;
                    int rc = NativeMethods.RegOpenKeyExW(
                        rw.Target.NativeHive,
                        cur,
                        0,
                        NativeMethods.KEY_NOTIFY | NativeMethods.KEY_WOW64_64KEY,
                        out hKey);

                    if (rc == 0 && hKey != IntPtr.Zero)
                    {
                        rw.KeyHandle = hKey;
                        rw.WatchedSubKey = cur;
                        rw.IsFallback = !isExact;

                        if (isExact)
                        {
                            rw.WatchSubtree = false;
                            rw.Filter = NativeMethods.REG_NOTIFY_CHANGE_NAME | NativeMethods.REG_NOTIFY_CHANGE_LAST_SET;
                        }
                        else if (cur.EndsWith(@"\Policies", StringComparison.OrdinalIgnoreCase) ||
                                 cur.EndsWith(@"\Policies\Explorer", StringComparison.OrdinalIgnoreCase))
                        {
                            rw.WatchSubtree = true;
                            rw.Filter = NativeMethods.REG_NOTIFY_CHANGE_NAME | NativeMethods.REG_NOTIFY_CHANGE_LAST_SET;
                        }
                        else
                        {
                            rw.WatchSubtree = false;
                            rw.Filter = NativeMethods.REG_NOTIFY_CHANGE_NAME;
                        }

                        rw.Active = ArmRegWatcher(rw);
                        return rw.Active;
                    }

                    int slash = cur.LastIndexOf('\\');
                    if (slash <= 0)
                        break;

                    cur = cur.Substring(0, slash);
                    isExact = false;
                }

                rw.Active = false;
                return false;
            }
        }

        private bool ArmRegWatcher(RegWatcher rw)
        {
            if (rw.KeyHandle == IntPtr.Zero)
                return false;

            IntPtr eventHandle = rw.Event.SafeWaitHandle.DangerousGetHandle();
            int rc = NativeMethods.RegNotifyChangeKeyValue(
                rw.KeyHandle,
                rw.WatchSubtree,
                rw.Filter,
                eventHandle,
                true);

            return rc == 0;
        }

        private void OnFsEvent(object sender, FileSystemEventArgs e)
        {
            ScheduleDebouncedCheck();
        }

        private void OnFsRenamed(object sender, RenamedEventArgs e)
        {
            ScheduleDebouncedCheck();
        }

        private void OnFsError(object sender, ErrorEventArgs e)
        {
            ScheduleDebouncedCheck();
        }

        private void ScheduleDebouncedCheck()
        {
            if (_disposing)
                return;

            try
            {
                if (_uiInvoker.IsHandleCreated)
                {
                    _uiInvoker.BeginInvoke(new MethodInvoker(delegate
                    {
                        if (_disposing)
                            return;
                        _debounceTimer.Stop();
                        _debounceTimer.Start();
                    }));
                }
            }
            catch
            {
            }
        }

        private void OnDebounceTick(object sender, EventArgs e)
        {
            _debounceTimer.Stop();
            CheckStartup(false);
        }

        private Dictionary<string, StartupEntry> TakeSnapshot()
        {
            Dictionary<string, StartupEntry> snap = new Dictionary<string, StartupEntry>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < _regTargets.Length; i++)
            {
                RegTarget t = _regTargets[i];
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(t.Hive, RegistryView.Registry64))
                    using (RegistryKey sub = baseKey.OpenSubKey(t.SubKey, false))
                    {
                        if (sub == null)
                            continue;

                        string[] names = sub.GetValueNames();
                        for (int j = 0; j < names.Length; j++)
                        {
                            string valName = names[j];
                            if (string.IsNullOrEmpty(valName))
                                continue;

                            string formattedVal;
                            try
                            {
                                object raw = sub.GetValue(valName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                                formattedVal = FormatRegValue(raw);
                            }
                            catch
                            {
                                formattedVal = "<unable to read value>";
                            }

                            StartupEntry entry = new StartupEntry();
                            entry.Id = "REG|" + t.FullPath + "|" + valName;
                            entry.Kind = "REG";
                            entry.Location = t.FullPath;
                            entry.Name = valName;
                            entry.Value = formattedVal;
                            entry.Hive = t.Hive;
                            entry.SubKey = t.SubKey;
                            entry.FilePath = string.Empty;
                            snap[entry.Id] = entry;
                        }
                    }
                }
                catch
                {
                }
            }

            for (int i = 0; i < _startupDirs.Length; i++)
            {
                string dir = _startupDirs[i];
                if (!Directory.Exists(dir))
                    continue;

                try
                {
                    string[] files = Directory.GetFiles(dir, "*", SearchOption.TopDirectoryOnly);
                    for (int j = 0; j < files.Length; j++)
                    {
                        string filePath = files[j];
                        string fileName = Path.GetFileName(filePath);
                        if (string.Equals(fileName, "desktop.ini", StringComparison.OrdinalIgnoreCase))
                            continue;

                        string displayVal = filePath;
                        if (string.Equals(Path.GetExtension(filePath), ".lnk", StringComparison.OrdinalIgnoreCase))
                            displayVal = ReadShortcutCommand(filePath);

                        StartupEntry entry = new StartupEntry();
                        entry.Id = "FILE|" + filePath;
                        entry.Kind = "FILE";
                        entry.Location = dir;
                        entry.Name = fileName;
                        entry.Value = displayVal;
                        entry.FilePath = filePath;
                        snap[entry.Id] = entry;
                    }
                }
                catch
                {
                }
            }

            if (Config.WatchRootTasks && Directory.Exists(_tasksDir))
            {
                try
                {
                    string[] tasks = Directory.GetFiles(_tasksDir, "*", SearchOption.TopDirectoryOnly);
                    for (int i = 0; i < tasks.Length; i++)
                    {
                        string taskFile = tasks[i];
                        string taskName = Path.GetFileName(taskFile);

                        StartupEntry entry = new StartupEntry();
                        entry.Id = "TASK|" + taskName;
                        entry.Kind = "TASK";
                        entry.Location = @"Task Scheduler (\)";
                        entry.Name = taskName;
                        entry.Value = ReadTaskCommand(taskFile);
                        entry.FilePath = taskFile;
                        snap[entry.Id] = entry;
                    }
                }
                catch
                {
                }
            }

            return snap;
        }

        private void CheckStartup(bool manual)
        {
            Dictionary<string, StartupEntry> current = TakeSnapshot();
            List<StartupEntry> found = new List<StartupEntry>();

            foreach (KeyValuePair<string, StartupEntry> kv in current)
            {
                StartupEntry oldEntry;
                if (!_baseline.TryGetValue(kv.Key, out oldEntry))
                {
                    kv.Value.Status = "New startup entry detected";
                    kv.Value.IsModified = false;
                    kv.Value.OldValue = string.Empty;
                    found.Add(kv.Value);
                }
                else if (!string.Equals(oldEntry.Value, kv.Value.Value, StringComparison.Ordinal))
                {
                    kv.Value.Status = "Startup entry modified";
                    kv.Value.IsModified = true;
                    kv.Value.OldValue = oldEntry.Value;
                    found.Add(kv.Value);
                }
            }

            _baseline = current;

            if (found.Count > 0)
            {
                for (int i = 0; i < found.Count; i++)
                    _alertQueue.Enqueue(found[i]);
                ShowNextAlert();
            }
            else if (manual)
            {
                _trayIcon.ShowBalloonTip(2500, "Startup Guard", "No new startup entries detected.", ToolTipIcon.Info);
            }
        }

        private void ShowNextAlert()
        {
            if (_alertOpen || _alertQueue.Count == 0 || _disposing)
                return;

            _alertOpen = true;
            UpdateTrayIcon(true);
            StartupEntry item = _alertQueue.Dequeue();

            SystemSounds.Exclamation.Play();

            AlertForm form = new AlertForm(
                item,
                _appIcon,
                ThemePalette.Current(),
                delegate { return DeleteEntryAndUpdateBaseline(item); });

            form.FormClosed += delegate
            {
                _alertOpen = false;
                form.Dispose();
                if (!_disposing)
                {
                    UpdateTrayIcon(_alertQueue.Count > 0);
                    if (_alertQueue.Count > 0)
                        _uiInvoker.BeginInvoke(new MethodInvoker(ShowNextAlert));
                }
            };
            form.Show();
        }

        private bool DeleteEntryAndUpdateBaseline(StartupEntry item)
        {
            bool ok = DeleteEntry(item);
            if (ok)
            {
                _baseline.Remove(item.Id);
                _trayIcon.ShowBalloonTip(3000, "Startup Guard", "Entry deleted: " + item.Name, ToolTipIcon.Info);
            }
            return ok;
        }

        private static bool DeleteEntry(StartupEntry item)
        {
            if (item.Kind == "REG")
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(item.Hive, RegistryView.Registry64))
                    using (RegistryKey sub = baseKey.OpenSubKey(item.SubKey, true))
                    {
                        if (sub != null)
                        {
                            sub.DeleteValue(item.Name, false);
                            return true;
                        }
                    }
                }
                catch
                {
                }

                try
                {
                    string escapedName = item.Name.Replace("\"", "\\\"");
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "reg.exe";
                    psi.Arguments = string.Format("delete \"{0}\" /v \"{1}\" /f /reg:64", item.Location, escapedName);
                    psi.Verb = "runas";
                    psi.UseShellExecute = true;
                    psi.WindowStyle = ProcessWindowStyle.Hidden;

                    using (Process p = Process.Start(psi))
                    {
                        if (p != null)
                            p.WaitForExit();
                    }

                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(item.Hive, RegistryView.Registry64))
                    using (RegistryKey sub = baseKey.OpenSubKey(item.SubKey, false))
                    {
                        return sub == null || sub.GetValue(item.Name, null) == null;
                    }
                }
                catch
                {
                    return false;
                }
            }

            if (item.Kind == "FILE")
            {
                try
                {
                    if (File.Exists(item.FilePath))
                        File.Delete(item.FilePath);
                    return !File.Exists(item.FilePath);
                }
                catch
                {
                }

                try
                {
                    string psPath = item.FilePath.Replace("'", "''");
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "powershell.exe";
                    psi.Arguments = string.Format("-NoProfile -NonInteractive -WindowStyle Hidden -Command \"Remove-Item -LiteralPath '{0}' -Force\"", psPath);
                    psi.Verb = "runas";
                    psi.UseShellExecute = true;
                    psi.WindowStyle = ProcessWindowStyle.Hidden;

                    using (Process p = Process.Start(psi))
                    {
                        if (p != null)
                            p.WaitForExit();
                    }

                    return !File.Exists(item.FilePath);
                }
                catch
                {
                    return false;
                }
            }

            if (item.Kind == "TASK")
            {
                try
                {
                    string escapedTask = item.Name.Replace("\"", "\\\"");
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "schtasks.exe";
                    psi.Arguments = string.Format("/delete /tn \"\\{0}\" /f", escapedTask);
                    psi.Verb = "runas";
                    psi.UseShellExecute = true;
                    psi.WindowStyle = ProcessWindowStyle.Hidden;

                    using (Process p = Process.Start(psi))
                    {
                        if (p != null)
                            p.WaitForExit();
                    }

                    return !File.Exists(item.FilePath);
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }

        private void ShowWatcherStatus()
        {
            List<string> lines = new List<string>();
            int activeReg = 0;

            lock (_sync)
            {
                for (int i = 0; i < _regWatchers.Count; i++)
                {
                    RegWatcher rw = _regWatchers[i];
                    if (rw.Active)
                        activeReg++;

                    string state;
                    if (!rw.Active)
                        state = "inactive";
                    else if (rw.IsFallback)
                        state = "via parent (" + rw.Target.RootName + "\\" + rw.WatchedSubKey + ")";
                    else
                        state = "direct";

                    lines.Add("[REG] " + rw.Target.FullPath + "\r\n      -> " + state);
                }
            }

            for (int i = 0; i < _dirWatchers.Count; i++)
            {
                lines.Add("[DIR] " + _dirWatchers[i].Path + "\r\n      -> FileSystemWatcher (ReadDirectoryChangesW)");
            }

            string subtitle = string.Format(
                "Active watchers: {0}  (Registry: {1}/{2}, Folders: {3})",
                activeReg + _dirWatchers.Count,
                activeReg,
                _regWatchers.Count,
                _dirWatchers.Count);

            InfoForm dlg = new InfoForm(
                "WinAPI Watchers Status",
                subtitle,
                string.Join("\r\n\r\n", lines.ToArray()),
                _appIcon,
                ThemePalette.Current());
            dlg.FormClosed += delegate { dlg.Dispose(); };
            dlg.Show();
        }

        private static string FormatRegValue(object val)
        {
            if (val == null)
                return string.Empty;

            string[] arr = val as string[];
            if (arr != null)
                return string.Join(" | ", arr);

            byte[] bytes = val as byte[];
            if (bytes != null)
                return BitConverter.ToString(bytes);

            return val.ToString();
        }

        private static string ReadShortcutCommand(string lnkPath)
        {
            object shell = null;
            object shortcut = null;
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null)
                    return lnkPath;

                shell = Activator.CreateInstance(shellType);
                shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { lnkPath });

                if (shortcut != null)
                {
                    Type scType = shortcut.GetType();
                    string target = scType.InvokeMember("TargetPath", BindingFlags.GetProperty, null, shortcut, null) as string;
                    string args = scType.InvokeMember("Arguments", BindingFlags.GetProperty, null, shortcut, null) as string;
                    if (!string.IsNullOrEmpty(target))
                        return string.IsNullOrEmpty(args) ? target : (target + " " + args);
                }
            }
            catch
            {
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut))
                    Marshal.FinalReleaseComObject(shortcut);
                if (shell != null && Marshal.IsComObject(shell))
                    Marshal.FinalReleaseComObject(shell);
            }

            return lnkPath;
        }

        private static string ReadTaskCommand(string xmlPath)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.XmlResolver = null;
                doc.Load(xmlPath);

                XmlNode cmdNode = doc.SelectSingleNode("//*[local-name()='Command']");
                XmlNode argsNode = doc.SelectSingleNode("//*[local-name()='Arguments']");
                string cmd = cmdNode != null ? cmdNode.InnerText.Trim() : string.Empty;
                string args = argsNode != null ? argsNode.InnerText.Trim() : string.Empty;

                if (!string.IsNullOrEmpty(cmd))
                    return string.IsNullOrEmpty(args) ? cmd : (cmd + " " + args);
            }
            catch
            {
            }

            return xmlPath;
        }

        private void ExitApp()
        {
            if (_disposing)
                return;

            _disposing = true;
            SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            _debounceTimer.Stop();
            _stopEvent.Set();

            if (_regThread != null && _regThread.IsAlive)
                _regThread.Join(1500);

            for (int i = 0; i < _dirWatchers.Count; i++)
            {
                try
                {
                    _dirWatchers[i].EnableRaisingEvents = false;
                    _dirWatchers[i].Dispose();
                }
                catch
                {
                }
            }
            _dirWatchers.Clear();

            lock (_sync)
            {
                for (int i = 0; i < _regWatchers.Count; i++)
                {
                    if (_regWatchers[i].KeyHandle != IntPtr.Zero)
                    {
                        NativeMethods.RegCloseKey(_regWatchers[i].KeyHandle);
                        _regWatchers[i].KeyHandle = IntPtr.Zero;
                    }
                    _regWatchers[i].Event.Close();
                }
            }

            _stopEvent.Close();
            _watchersReady.Close();
            _debounceTimer.Dispose();
            _uiInvoker.Dispose();

            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayMenu.Dispose();

            if (_trayIconImage != null)
                _trayIconImage.Dispose();
            _appIcon.Dispose();

            ExitThread();
        }
    }

    internal sealed class AlertForm : Form
    {
        public delegate bool DeleteHandler();

        private readonly ThemePalette _theme;
        private readonly float _scale;
        private readonly RoundedPanel _errorBanner;
        private readonly Label _errorLabel;
        private readonly List<TextBox> _scrollableInputs = new List<TextBox>();

        private int S(int px)
        {
            return (int)Math.Round(px * _scale);
        }

        public AlertForm(StartupEntry item, Icon appIcon, ThemePalette theme, DeleteHandler onDelete)
        {
            _theme = theme;
            Text = "Startup Guard";
            Icon = appIcon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = theme.WindowBg;
            ForeColor = theme.TextPrimary;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            IntPtr forceHandle = Handle;
            if (forceHandle != IntPtr.Zero)
                NativeMethods.ApplyWindowChrome(forceHandle, theme.IsDark);

            _scale = UiHelpers.GetScaleFactor(this);

            int formW = S(560);
            int padX = S(20);
            int contentW = formW - padX * 2;
            bool hasOld = !string.IsNullOrEmpty(item.OldValue);

            BadgeLabel statusBadge = new BadgeLabel();
            statusBadge.Text = item.IsModified ? "MODIFIED" : "NEW ENTRY";
            statusBadge.Font = new Font("Segoe UI", 7.8f, FontStyle.Bold);
            statusBadge.PillBackColor = item.IsModified ? theme.BadgeModBg : theme.BadgeNewBg;
            statusBadge.PillForeColor = item.IsModified ? theme.BadgeModText : theme.BadgeNewText;
            statusBadge.CornerRadius = S(4);
            statusBadge.Location = new Point(padX, S(18));
            statusBadge.Size = new Size(S(item.IsModified ? 76 : 84), S(22));
            Controls.Add(statusBadge);

            string kindText = item.Kind == "REG" ? "REGISTRY" : (item.Kind == "FILE" ? "STARTUP FOLDER" : "TASK SCHEDULER");
            BadgeLabel kindBadge = new BadgeLabel();
            kindBadge.Text = kindText;
            kindBadge.Font = new Font("Segoe UI", 7.8f, FontStyle.Bold);
            kindBadge.PillBackColor = theme.BadgeKindBg;
            kindBadge.PillForeColor = theme.BadgeKindText;
            kindBadge.CornerRadius = S(4);
            kindBadge.Location = new Point(statusBadge.Right + S(8), S(18));
            kindBadge.Size = new Size(S(item.Kind == "REG" ? 74 : 114), S(22));
            Controls.Add(kindBadge);

            Label lblTitle = new Label();
            lblTitle.Text = item.Status;
            lblTitle.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            lblTitle.ForeColor = theme.TextPrimary;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Location = new Point(padX - S(2), S(47));
            lblTitle.Size = new Size(contentW, S(28));
            Controls.Add(lblTitle);

            int cardPad = S(16);
            int innerW = contentW - cardPad * 2;
            int cardH = hasOld ? S(268) : S(202);

            RoundedPanel card = new RoundedPanel();
            card.FillColor = theme.CardBg;
            card.BorderColor = theme.CardBorder;
            card.CornerRadius = S(8);
            card.Location = new Point(padX, S(84));
            card.Size = new Size(contentW, cardH);
            Controls.Add(card);

            AddMetaField(card, "ENTRY NAME", item.Name, cardPad, S(14), innerW, true);
            AddMetaField(card, "LOCATION", item.Location, cardPad, S(64), innerW, false);
            AddCodeBox(card, "COMMAND / PATH", item.Value, cardPad, S(114), innerW, S(54));

            if (hasOld)
                AddCodeBox(card, "PREVIOUS VALUE", item.OldValue, cardPad, S(194), innerW, S(40));

            _errorBanner = new RoundedPanel();
            _errorBanner.FillColor = theme.ErrorBannerBg;
            _errorBanner.BorderColor = Color.Transparent;
            _errorBanner.CornerRadius = S(6);
            _errorBanner.Location = new Point(padX, card.Bottom + S(12));
            _errorBanner.Size = new Size(contentW, S(34));
            _errorBanner.Visible = false;

            _errorLabel = new Label();
            _errorLabel.ForeColor = theme.ErrorBannerText;
            _errorLabel.BackColor = Color.Transparent;
            _errorLabel.Font = new Font("Segoe UI", 8.8f, FontStyle.Regular);
            _errorLabel.Location = new Point(S(12), S(7));
            _errorLabel.Size = new Size(contentW - S(24), S(20));
            _errorBanner.Controls.Add(_errorLabel);
            Controls.Add(_errorBanner);

            int footerH = S(64);
            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = footerH;
            footer.BackColor = theme.FooterBg;
            footer.Paint += delegate(object sender, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(theme.Divider, 1f))
                {
                    pe.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
                }
            };
            Controls.Add(footer);

            int btnY = S(15);
            int btnH = S(34);

            ModernButton btnKeep = CreateSecondaryButton("Keep", theme);
            btnKeep.Location = new Point(formW - padX - S(104), btnY);
            btnKeep.Size = new Size(S(104), btnH);
            btnKeep.Click += delegate { Close(); };
            footer.Controls.Add(btnKeep);

            ModernButton btnDelete = CreateDangerButton("Delete entry", theme);
            btnDelete.Location = new Point(btnKeep.Left - S(10) - S(126), btnY);
            btnDelete.Size = new Size(S(126), btnH);
            btnDelete.Click += delegate
            {
                if (onDelete())
                {
                    Close();
                }
                else
                {
                    ShowInlineError("Could not delete entry. UAC prompt may have been canceled.");
                }
            };
            footer.Controls.Add(btnDelete);

            ClientSize = new Size(formW, card.Bottom + S(18) + footerH);
            AcceptButton = btnKeep;
            CancelButton = btnKeep;

            Shown += delegate
            {
                for (int i = 0; i < _scrollableInputs.Count; i++)
                    NativeMethods.ApplyControlScrollbarTheme(_scrollableInputs[i].Handle, _theme.IsDark);
                btnKeep.Focus();
            };
        }

        private void ShowInlineError(string message)
        {
            _errorLabel.Text = message;
            if (!_errorBanner.Visible)
            {
                _errorBanner.Visible = true;
                ClientSize = new Size(ClientSize.Width, ClientSize.Height + _errorBanner.Height + S(10));
            }
        }

        private void AddMetaField(Control parent, string caption, string value, int x, int y, int width, bool boldValue)
        {
            Label lbl = new Label();
            lbl.Text = caption;
            lbl.Font = new Font("Segoe UI", 7.8f, FontStyle.Bold);
            lbl.ForeColor = _theme.TextSecondary;
            lbl.BackColor = _theme.CardBg;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(width, S(16));
            parent.Controls.Add(lbl);

            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.ReadOnly = true;
            tb.TabStop = false;
            tb.BackColor = _theme.CardBg;
            tb.ForeColor = _theme.TextPrimary;
            tb.Font = new Font("Segoe UI", boldValue ? 10f : 9f, boldValue ? FontStyle.Bold : FontStyle.Regular);
            tb.Text = value;
            tb.Location = new Point(x, y + S(18));
            tb.Size = new Size(width, S(22));
            parent.Controls.Add(tb);
        }

        private void AddCodeBox(Control parent, string caption, string value, int x, int y, int width, int boxHeight)
        {
            Label lbl = new Label();
            lbl.Text = caption;
            lbl.Font = new Font("Segoe UI", 7.8f, FontStyle.Bold);
            lbl.ForeColor = _theme.TextSecondary;
            lbl.BackColor = _theme.CardBg;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(width, S(16));
            parent.Controls.Add(lbl);

            RoundedPanel box = new RoundedPanel();
            box.FillColor = _theme.InputBg;
            box.BorderColor = _theme.InputBorder;
            box.CornerRadius = S(6);
            box.Location = new Point(x, y + S(20));
            box.Size = new Size(width, boxHeight);
            parent.Controls.Add(box);

            int pad = S(8);
            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.Multiline = true;
            tb.ReadOnly = true;
            tb.TabStop = false;
            tb.ScrollBars = ScrollBars.Vertical;
            tb.BackColor = _theme.InputBg;
            tb.ForeColor = _theme.TextPrimary;
            tb.Font = new Font("Consolas", 9f, FontStyle.Regular);
            tb.Text = value;
            tb.Location = new Point(pad, S(6));
            tb.Size = new Size(width - pad * 2, boxHeight - S(12));
            box.Controls.Add(tb);
            _scrollableInputs.Add(tb);
        }

        private ModernButton CreateSecondaryButton(string text, ThemePalette theme)
        {
            ModernButton b = new ModernButton();
            b.Text = text;
            b.Font = new Font("Segoe UI", 9.2f, FontStyle.Regular);
            b.NormalBg = theme.PrimaryBg;
            b.HoverBg = theme.PrimaryHover;
            b.PressBg = theme.PrimaryPress;
            b.BorderCol = theme.PrimaryBorder;
            b.TextCol = theme.PrimaryText;
            b.CornerRadius = S(6);
            return b;
        }

        private ModernButton CreateDangerButton(string text, ThemePalette theme)
        {
            ModernButton b = new ModernButton();
            b.Text = text;
            b.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
            b.NormalBg = theme.DangerBg;
            b.HoverBg = theme.DangerHover;
            b.PressBg = theme.DangerPress;
            b.BorderCol = Color.Transparent;
            b.TextCol = theme.DangerText;
            b.CornerRadius = S(6);
            return b;
        }
    }

    internal sealed class InfoForm : Form
    {
        private readonly float _scale;

        private int S(int px)
        {
            return (int)Math.Round(px * _scale);
        }

        public InfoForm(string title, string subtitle, string body, Icon appIcon, ThemePalette theme)
        {
            Text = title;
            Icon = appIcon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = theme.WindowBg;
            ForeColor = theme.TextPrimary;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            IntPtr forceHandle = Handle;
            if (forceHandle != IntPtr.Zero)
                NativeMethods.ApplyWindowChrome(forceHandle, theme.IsDark);

            _scale = UiHelpers.GetScaleFactor(this);

            int formW = S(580);
            int padX = S(20);
            int contentW = formW - padX * 2;
            int boxH = S(280);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            lblTitle.ForeColor = theme.TextPrimary;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Location = new Point(padX - S(2), S(16));
            lblTitle.Size = new Size(contentW, S(26));
            Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = subtitle;
            lblSub.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            lblSub.ForeColor = theme.TextSecondary;
            lblSub.BackColor = Color.Transparent;
            lblSub.Location = new Point(padX, S(45));
            lblSub.Size = new Size(contentW, S(20));
            Controls.Add(lblSub);

            RoundedPanel card = new RoundedPanel();
            card.FillColor = theme.InputBg;
            card.BorderColor = theme.CardBorder;
            card.CornerRadius = S(8);
            card.Location = new Point(padX, S(74));
            card.Size = new Size(contentW, boxH);
            Controls.Add(card);

            int pad = S(10);
            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.Multiline = true;
            tb.ReadOnly = true;
            tb.TabStop = false;
            tb.ScrollBars = ScrollBars.Vertical;
            tb.BackColor = theme.InputBg;
            tb.ForeColor = theme.TextPrimary;
            tb.Font = new Font("Consolas", 9f, FontStyle.Regular);
            tb.Text = body;
            tb.Location = new Point(pad, pad);
            tb.Size = new Size(contentW - pad * 2, boxH - pad * 2);
            card.Controls.Add(tb);

            int footerH = S(60);
            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = footerH;
            footer.BackColor = theme.FooterBg;
            footer.Paint += delegate(object sender, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(theme.Divider, 1f))
                {
                    pe.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
                }
            };
            Controls.Add(footer);

            int btnY = S(13);
            int btnH = S(34);

            ModernButton btnClose = new ModernButton();
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 9.2f, FontStyle.Regular);
            btnClose.NormalBg = theme.PrimaryBg;
            btnClose.HoverBg = theme.PrimaryHover;
            btnClose.PressBg = theme.PrimaryPress;
            btnClose.BorderCol = theme.PrimaryBorder;
            btnClose.TextCol = theme.PrimaryText;
            btnClose.CornerRadius = S(6);
            btnClose.Location = new Point(formW - padX - S(100), btnY);
            btnClose.Size = new Size(S(100), btnH);
            btnClose.Click += delegate { Close(); };
            footer.Controls.Add(btnClose);

            ModernButton btnCopy = new ModernButton();
            btnCopy.Text = "Copy";
            btnCopy.Font = new Font("Segoe UI", 9.2f, FontStyle.Regular);
            btnCopy.NormalBg = theme.PrimaryBg;
            btnCopy.HoverBg = theme.PrimaryHover;
            btnCopy.PressBg = theme.PrimaryPress;
            btnCopy.BorderCol = theme.PrimaryBorder;
            btnCopy.TextCol = theme.PrimaryText;
            btnCopy.CornerRadius = S(6);
            btnCopy.Location = new Point(btnClose.Left - S(10) - S(96), btnY);
            btnCopy.Size = new Size(S(96), btnH);
            btnCopy.Click += delegate
            {
                try
                {
                    Clipboard.SetText(subtitle + "\r\n\r\n" + body);
                    btnCopy.Text = "Copied!";
                }
                catch
                {
                }
            };
            footer.Controls.Add(btnCopy);

            ClientSize = new Size(formW, card.Bottom + S(16) + footerH);
            AcceptButton = btnClose;
            CancelButton = btnClose;

            Shown += delegate
            {
                NativeMethods.ApplyControlScrollbarTheme(tb.Handle, theme.IsDark);
                btnClose.Focus();
            };
        }
    }
}