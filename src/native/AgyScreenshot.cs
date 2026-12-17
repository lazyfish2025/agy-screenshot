using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;

namespace AgyScreenshot
{
    static class NativeMethods
    {
        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);
        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAKED = 14;
        public const int WM_HOTKEY = 0x0312;
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int SW_HIDE = 0;
        public const int SW_SHOWMAXIMIZED = 3;
        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_SHOW = 5;
        public const int SW_RESTORE = 9;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WM_MOUSEACTIVATE = 0x0021;
        public const int MA_NOACTIVATE = 3;
        public const int VK_LBUTTON = 0x01;
        public const int VK_RETURN = 0x0D;
        public const byte VK_SHIFT = 0x10;
        public const byte VK_CONTROL = 0x11;
        public const byte VK_MENU = 0x12;
        public const byte VK_V = 0x56;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;
        public const uint MOD_NOREPEAT = 0x4000;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiFlag);

        [DllImport("shcore.dll")]
        public static extern int SetProcessDpiAwareness(int awareness);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr SetActiveWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern void SwitchToThisWindow(IntPtr hWnd, bool fAltTab);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        public const uint INPUT_KEYBOARD = 1;
        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool DestroyIcon(IntPtr handle);

        public static void EnableDpiAwareness()
        {
            try
            {
                if (SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
                    return;
            }
            catch { }
            try
            {
                if (SetProcessDpiAwareness(2) == 0)
                    return;
            }
            catch { }
            try
            {
                SetProcessDPIAware();
            }
            catch { }
        }
    }

    static class JsonUtil
    {
        public static string Escape(string s)
        {
            if (s == null) return "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 32) sb.AppendFormat("\\u{0:x4}", (int)c);
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        public static string ReadSimpleStringField(string json, string key, string fallback)
        {
            if (string.IsNullOrEmpty(json)) return fallback;
            string token = "\"" + key + "\"";
            int idx = json.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return fallback;
            int colon = json.IndexOf(':', idx + token.Length);
            if (colon < 0) return fallback;
            int q1 = json.IndexOf('"', colon + 1);
            if (q1 < 0) return fallback;
            StringBuilder sb = new StringBuilder();
            for (int i = q1 + 1; i < json.Length; i++)
            {
                char c = json[i];
                if (c == '\\' && i + 1 < json.Length)
                {
                    sb.Append(json[++i]);
                }
                else if (c == '"')
                {
                    return sb.ToString();
                }
                else
                {
                    sb.Append(c);
                }
            }
            return fallback;
        }
        public static bool ReadSimpleBoolField(string json, string key, bool fallback)
        {
            if (string.IsNullOrEmpty(json)) return fallback;
            string token = "\"" + key + "\"";
            int idx = json.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return fallback;
            int colon = json.IndexOf(':', idx + token.Length);
            if (colon < 0) return fallback;
            int i = colon + 1;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            if (i + 4 <= json.Length && string.Compare(json, i, "true", 0, 4, StringComparison.OrdinalIgnoreCase) == 0)
                return true;
            if (i + 5 <= json.Length && string.Compare(json, i, "false", 0, 5, StringComparison.OrdinalIgnoreCase) == 0)
                return false;
            return fallback;
        }

        public static int ReadSimpleIntField(string json, string key, int fallback)
        {
            if (string.IsNullOrEmpty(json)) return fallback;
            string token = "\"" + key + "\"";
            int idx = json.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return fallback;
            int colon = json.IndexOf(':', idx + token.Length);
            if (colon < 0) return fallback;
            int i = colon + 1;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            int start = i;
            if (i < json.Length && json[i] == '-') i++;
            while (i < json.Length && char.IsDigit(json[i])) i++;
            int val;
            if (i > start && int.TryParse(json.Substring(start, i - start), out val))
                return val;
            return fallback;
        }
    }

    enum DrawTool
    {
        None,
        Rect,
        Ellipse,
        Arrow,
        Brush,
        Highlighter,
        Mosaic,
        Text,
        Step
    }

    class AnnotationItem
    {
        public DrawTool Tool;
        public Color Color;
        public int SizeLevel; // 0=Small, 1=Med, 2=Large
        public Point Start;
        public Point End;
        public List<Point> Points;
        public string Text;
        public int StepNumber;

        public AnnotationItem()
        {
            Points = new List<Point>();
        }
    }

    class ToolbarButton
    {
        public string Id;
        public string Tooltip;
        public Rectangle Bounds;
        public bool IsSeparator;
    }

    static class Renderer
    {
        public static float GetStrokeWidth(int sizeLevel, DrawTool tool)
        {
            if (tool == DrawTool.Highlighter)
            {
                if (sizeLevel == 0) return 12f;
                if (sizeLevel == 2) return 26f;
                return 18f;
            }
            if (tool == DrawTool.Mosaic)
            {
                if (sizeLevel == 0) return 14f;
                if (sizeLevel == 2) return 32f;
                return 22f;
            }
            if (sizeLevel == 0) return 2f;
            if (sizeLevel == 2) return 6f;
            return 3.5f;
        }

        public static int GetMosaicBlockSize(int sizeLevel)
        {
            if (sizeLevel == 0) return 8;
            if (sizeLevel == 2) return 18;
            return 12;
        }

        public static float GetFontSize(int sizeLevel)
        {
            if (sizeLevel == 0) return 14f;
            if (sizeLevel == 2) return 26f;
            return 19f;
        }

        public static void DrawAnnotation(Graphics g, AnnotationItem item, Bitmap sourceScreen, Point offset)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            float w = GetStrokeWidth(item.SizeLevel, item.Tool);
            Point s = new Point(item.Start.X - offset.X, item.Start.Y - offset.Y);
            Point e = new Point(item.End.X - offset.X, item.End.Y - offset.Y);

            switch (item.Tool)
            {
                case DrawTool.Rect:
                    {
                        Rectangle r = MakeRect(s, e);
                        if (r.Width > 0 && r.Height > 0)
                        {
                            using (Pen p = new Pen(item.Color, w))
                            {
                                p.LineJoin = LineJoin.Round;
                                g.DrawRectangle(p, r);
                            }
                        }
                        break;
                    }
                case DrawTool.Ellipse:
                    {
                        Rectangle r = MakeRect(s, e);
                        if (r.Width > 0 && r.Height > 0)
                        {
                            using (Pen p = new Pen(item.Color, w))
                            {
                                g.DrawEllipse(p, r);
                            }
                        }
                        break;
                    }
                case DrawTool.Arrow:
                    {
                        DrawQQArrow(g, s, e, item.Color, w);
                        break;
                    }
                case DrawTool.Brush:
                    {
                        if (item.Points != null && item.Points.Count >= 2)
                        {
                            Point[] pts = OffsetPoints(item.Points, offset);
                            using (Pen p = new Pen(item.Color, w))
                            {
                                p.StartCap = LineCap.Round;
                                p.EndCap = LineCap.Round;
                                p.LineJoin = LineJoin.Round;
                                g.DrawLines(p, pts);
                            }
                        }
                        break;
                    }
                case DrawTool.Highlighter:
                    {
                        if (item.Points != null && item.Points.Count >= 2)
                        {
                            Point[] pts = OffsetPoints(item.Points, offset);
                            Color hc = Color.FromArgb(105, item.Color);
                            using (Pen p = new Pen(hc, w))
                            {
                                p.StartCap = LineCap.Round;
                                p.EndCap = LineCap.Round;
                                p.LineJoin = LineJoin.Round;
                                g.DrawLines(p, pts);
                            }
                        }
                        break;
                    }
                case DrawTool.Mosaic:
                    {
                        DrawMosaicStroke(g, item, sourceScreen, offset);
                        break;
                    }
                case DrawTool.Text:
                    {
                        if (!string.IsNullOrEmpty(item.Text))
                        {
                            float fs = GetFontSize(item.SizeLevel);
                            using (Font f = new Font("Microsoft YaHei UI", fs, FontStyle.Bold, GraphicsUnit.Pixel))
                            {
                                // Subtle shadow for readability
                                Color shadow = (item.Color.GetBrightness() > 0.5f)
                                    ? Color.FromArgb(140, 0, 0, 0)
                                    : Color.FromArgb(110, 255, 255, 255);
                                using (Brush sb = new SolidBrush(shadow))
                                using (Brush tb = new SolidBrush(item.Color))
                                {
                                    g.DrawString(item.Text, f, sb, s.X + 1, s.Y + 1);
                                    g.DrawString(item.Text, f, tb, s.X, s.Y);
                                }
                            }
                        }
                        break;
                    }
                case DrawTool.Step:
                    {
                        int radius = item.SizeLevel == 0 ? 12 : (item.SizeLevel == 2 ? 19 : 15);
                        Rectangle circle = new Rectangle(s.X - radius, s.Y - radius, radius * 2, radius * 2);
                        using (Brush shadow = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                        {
                            g.FillEllipse(shadow, circle.X + 1, circle.Y + 2, circle.Width, circle.Height);
                        }
                        using (Brush bg = new SolidBrush(item.Color))
                        using (Pen border = new Pen(Color.White, 2f))
                        {
                            g.FillEllipse(bg, circle);
                            g.DrawEllipse(border, circle);
                        }
                        string num = item.StepNumber.ToString();
                        float fontSize = radius * 1.15f;
                        Color textColor = item.Color.GetBrightness() > 0.72f ? Color.FromArgb(30, 30, 30) : Color.White;
                        using (Font f = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (Brush tb = new SolidBrush(textColor))
                        using (StringFormat sf = new StringFormat())
                        {
                            sf.Alignment = StringAlignment.Center;
                            sf.LineAlignment = StringAlignment.Center;
                            g.DrawString(num, f, tb, new RectangleF(circle.X, circle.Y + 0.5f, circle.Width, circle.Height), sf);
                        }
                        break;
                    }
            }
        }

        private static void DrawQQArrow(Graphics g, Point start, Point end, Color color, float strokeWidth)
        {
            float dx = end.X - start.X;
            float dy = end.Y - start.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 4f) return;

            float ux = dx / len;
            float uy = dy / len;
            float px = -uy;
            float py = ux;

            float headLen = Math.Min(len * 0.45f, 12f + strokeWidth * 3.2f);
            float headHalfW = headLen * 0.46f;
            float neckHalfW = Math.Max(1.6f, strokeWidth * 0.75f);
            float tailHalfW = Math.Max(0.8f, strokeWidth * 0.25f);

            float baseX = end.X - ux * headLen;
            float baseY = end.Y - uy * headLen;
            float notchX = end.X - ux * (headLen * 0.82f);
            float notchY = end.Y - uy * (headLen * 0.82f);

            PointF[] poly = new PointF[]
            {
                new PointF(start.X + px * tailHalfW, start.Y + py * tailHalfW),
                new PointF(notchX + px * neckHalfW, notchY + py * neckHalfW),
                new PointF(baseX + px * headHalfW, baseY + py * headHalfW),
                new PointF(end.X, end.Y),
                new PointF(baseX - px * headHalfW, baseY - py * headHalfW),
                new PointF(notchX - px * neckHalfW, notchY - py * neckHalfW),
                new PointF(start.X - px * tailHalfW, start.Y - py * tailHalfW)
            };

            using (Brush b = new SolidBrush(color))
            {
                g.FillPolygon(b, poly);
            }
        }

        private static void DrawMosaicStroke(Graphics g, AnnotationItem item, Bitmap sourceScreen, Point offset)
        {
            if (sourceScreen == null || item.Points == null || item.Points.Count == 0) return;
            int block = GetMosaicBlockSize(item.SizeLevel);
            int brushRadius = (int)(GetStrokeWidth(item.SizeLevel, DrawTool.Mosaic) / 2f);
            HashSet<long> drawnCells = new HashSet<long>();

            g.SmoothingMode = SmoothingMode.None;
            for (int i = 0; i < item.Points.Count; i++)
            {
                Point p = item.Points[i];
                int minX = Math.Max(0, ((p.X - brushRadius) / block) * block);
                int maxX = Math.Min(sourceScreen.Width - 1, ((p.X + brushRadius) / block) * block);
                int minY = Math.Max(0, ((p.Y - brushRadius) / block) * block);
                int maxY = Math.Min(sourceScreen.Height - 1, ((p.Y + brushRadius) / block) * block);

                for (int cx = minX; cx <= maxX; cx += block)
                {
                    for (int cy = minY; cy <= maxY; cy += block)
                    {
                        long key = (((long)cx) << 32) | (uint)cy;
                        if (drawnCells.Contains(key)) continue;
                        drawnCells.Add(key);

                        int sx = Math.Min(sourceScreen.Width - 1, cx + block / 2);
                        int sy = Math.Min(sourceScreen.Height - 1, cy + block / 2);
                        Color c = sourceScreen.GetPixel(sx, sy);
                        int bw = Math.Min(block, sourceScreen.Width - cx);
                        int bh = Math.Min(block, sourceScreen.Height - cy);
                        using (Brush br = new SolidBrush(c))
                        {
                            g.FillRectangle(br, cx - offset.X, cy - offset.Y, bw, bh);
                        }
                    }
                }
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
        }

        public static Rectangle MakeRect(Point a, Point b)
        {
            int x = Math.Min(a.X, b.X);
            int y = Math.Min(a.Y, b.Y);
            int w = Math.Abs(a.X - b.X);
            int h = Math.Abs(a.Y - b.Y);
            return new Rectangle(x, y, w, h);
        }

        private static Point[] OffsetPoints(List<Point> pts, Point offset)
        {
            Point[] res = new Point[pts.Count];
            for (int i = 0; i < pts.Count; i++)
            {
                res[i] = new Point(pts[i].X - offset.X, pts[i].Y - offset.Y);
            }
            return res;
        }

        public static GraphicsPath CreateRoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    class CaptureResult
    {
        public string Status; // ok, cancelled
        public string Action; // captured, saved, pinned
        public string Path;
        public int Width;
        public int Height;
        public bool CopiedToClipboard;
    }

    class ScreenshotOverlayForm : Form
    {
        private readonly Rectangle _virtualBounds;
        private readonly Bitmap _screenBitmap;
        private readonly List<Rectangle> _windowRects;
        private readonly string _outputDir;
        private readonly Action _onOverlayShown;

        private Rectangle _selection = Rectangle.Empty;
        private Rectangle _hoverWindowRect = Rectangle.Empty;
        private bool _hasSelection = false;

        // Interaction state
        private bool _isDraggingSelection = false;
        private bool _isMovingSelection = false;
        private int _resizeHandle = -1; // 0..7
        private Point _dragStart;
        private Rectangle _selectionAtDragStart;
        private Point _mousePos;

        // Drawing state
        private DrawTool _activeTool = DrawTool.None;
        private Color _activeColor = Color.FromArgb(255, 59, 48); // QQ classic red
        private int _activeSizeLevel = 1; // 0=S, 1=M, 2=L
        private readonly Color[] _palette = new Color[]
        {
            Color.FromArgb(255, 59, 48),   // Red
            Color.FromArgb(255, 204, 0),   // Yellow
            Color.FromArgb(52, 199, 89),   // Green
            Color.FromArgb(0, 122, 255),   // Blue
            Color.FromArgb(255, 255, 255), // White
            Color.FromArgb(28, 28, 30)     // Black
        };

        private readonly List<AnnotationItem> _annotations = new List<AnnotationItem>();
        private readonly Stack<AnnotationItem> _redoStack = new Stack<AnnotationItem>();
        private AnnotationItem _currentDrawing = null;
        private int _stepCounter = 1;

        // Inline Text Box
        private TextBox _textEditor = null;
        private Point _textEditLocation;

        // Toolbar layout
        private Rectangle _toolbarRect = Rectangle.Empty;
        private Rectangle _subbarRect = Rectangle.Empty;
        private readonly List<ToolbarButton> _toolbarButtons = new List<ToolbarButton>();
        private readonly List<Rectangle> _sizeRects = new List<Rectangle>();
        private readonly List<Rectangle> _colorRects = new List<Rectangle>();
        private string _hoverButtonId = null;

        // Toast notification
        private string _toastText = null;
        private DateTime _toastUntil = DateTime.MinValue;
        private System.Windows.Forms.Timer _toastTimer;

        public CaptureResult Result { get; private set; }

        public ScreenshotOverlayForm(Bitmap screenBitmap, Rectangle virtualBounds, List<Rectangle> windowRects, string outputDir, Action onOverlayShown)
        {
            _screenBitmap = screenBitmap;
            _virtualBounds = virtualBounds;
            _windowRects = windowRects;
            _outputDir = outputDir;
            _onOverlayShown = onOverlayShown;
            Result = new CaptureResult { Status = "cancelled" };

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Bounds = virtualBounds;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.Cursor = Cursors.Cross;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            _mousePos = PointToClient(Cursor.Position);
            UpdateHoverWindow(_mousePos);

            _toastTimer = new System.Windows.Forms.Timer();
            _toastTimer.Interval = 250;
            _toastTimer.Tick += delegate
            {
                if (_toastText != null && DateTime.Now > _toastUntil)
                {
                    _toastText = null;
                    _toastTimer.Stop();
                    Invalidate();
                }
            };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            this.Bounds = _virtualBounds;
            this.Activate();
            NativeMethods.SetForegroundWindow(this.Handle);
            if (_onOverlayShown != null)
            {
                try { _onOverlayShown(); } catch { }
                this.TopMost = true;
                this.Activate();
                NativeMethods.SetForegroundWindow(this.Handle);
            }
        }

        private void ShowToast(string msg, int durationMs)
        {
            _toastText = msg;
            _toastUntil = DateTime.Now.AddMilliseconds(durationMs);
            _toastTimer.Start();
            Invalidate();
        }

        private void UpdateHoverWindow(Point pt)
        {
            _hoverWindowRect = new Rectangle(0, 0, this.Width, this.Height);
            for (int i = 0; i < _windowRects.Count; i++)
            {
                if (_windowRects[i].Contains(pt))
                {
                    _hoverWindowRect = _windowRects[i];
                    return;
                }
            }
        }

        private Rectangle[] GetResizeHandles(Rectangle r)
        {
            int s = 8;
            int hs = s / 2;
            int mx = r.Left + r.Width / 2;
            int my = r.Top + r.Height / 2;
            return new Rectangle[]
            {
                new Rectangle(r.Left - hs, r.Top - hs, s, s),       // 0 TL
                new Rectangle(mx - hs, r.Top - hs, s, s),           // 1 T
                new Rectangle(r.Right - hs, r.Top - hs, s, s),      // 2 TR
                new Rectangle(r.Right - hs, my - hs, s, s),         // 3 R
                new Rectangle(r.Right - hs, r.Bottom - hs, s, s),   // 4 BR
                new Rectangle(mx - hs, r.Bottom - hs, s, s),        // 5 B
                new Rectangle(r.Left - hs, r.Bottom - hs, s, s),    // 6 BL
                new Rectangle(r.Left - hs, my - hs, s, s)           // 7 L
            };
        }

        private int HitTestHandle(Point pt)
        {
            if (!_hasSelection || _activeTool != DrawTool.None) return -1;
            Rectangle[] handles = GetResizeHandles(_selection);
            for (int i = 0; i < handles.Length; i++)
            {
                Rectangle hit = Rectangle.Inflate(handles[i], 3, 3);
                if (hit.Contains(pt)) return i;
            }
            return -1;
        }

        private Cursor CursorForHandle(int idx)
        {
            switch (idx)
            {
                case 0:
                case 4: return Cursors.SizeNWSE;
                case 2:
                case 6: return Cursors.SizeNESW;
                case 1:
                case 5: return Cursors.SizeNS;
                case 3:
                case 7: return Cursors.SizeWE;
                default: return Cursors.Default;
            }
        }

        private void LayoutToolbars()
        {
            _toolbarButtons.Clear();
            _sizeRects.Clear();
            _colorRects.Clear();
            _toolbarRect = Rectangle.Empty;
            _subbarRect = Rectangle.Empty;

            if (!_hasSelection || _isDraggingSelection) return;

            string[,] defs = new string[,]
            {
                { "rect", "矩形 (1)" },
                { "ellipse", "椭圆 (2)" },
                { "arrow", "箭头 (3)" },
                { "brush", "画笔 (4)" },
                { "highlighter", "荧光笔 (5)" },
                { "mosaic", "马赛克 (6)" },
                { "text", "文字 (7)" },
                { "step", "序号 (8)" },
                { "sep", "" },
                { "undo", "撤销 (Ctrl+Z)" },
                { "redo", "重做 (Ctrl+Y)" },
                { "sep", "" },
                { "pin", "贴图到桌面 (F3)" },
                { "save", "另存为 (Ctrl+S)" },
                { "cancel", "取消 (Esc)" },
                { "ok", "完成并复制 (Enter)" }
            };

            int btnSize = 32;
            int gap = 3;
            int padX = 8;
            int barH = 42;
            int totalW = padX * 2;
            for (int i = 0; i < defs.GetLength(0); i++)
            {
                if (defs[i, 0] == "sep") totalW += 11;
                else totalW += btnSize + gap;
            }
            totalW -= gap;

            bool showSub = (_activeTool != DrawTool.None);
            int subH = 38;
            int subGap = 6;
            int neededBelow = barH + 8 + (showSub ? subH + subGap : 0);

            // Find the monitor containing selection bottom-right so toolbar doesn't split across monitors
            Screen scr = Screen.FromPoint(new Point(_virtualBounds.X + _selection.Right - 2, _virtualBounds.Y + _selection.Bottom - 2));
            Rectangle mon = new Rectangle(
                scr.Bounds.X - _virtualBounds.X,
                scr.Bounds.Y - _virtualBounds.Y,
                scr.Bounds.Width,
                scr.Bounds.Height);

            int x = _selection.Right - totalW;
            if (x < mon.Left + 8) x = mon.Left + 8;
            if (x + totalW > mon.Right - 8) x = mon.Right - totalW - 8;

            int y;
            bool subAbove = false;
            if (_selection.Bottom + neededBelow <= mon.Bottom - 6)
            {
                y = _selection.Bottom + 8;
            }
            else if (_selection.Top - neededBelow >= mon.Top + 6)
            {
                y = _selection.Top - barH - 8;
                subAbove = true;
            }
            else
            {
                // Float inside bottom-right of selection
                y = Math.Min(mon.Bottom - barH - 12, _selection.Bottom - barH - 10);
                subAbove = true;
            }

            _toolbarRect = new Rectangle(x, y, totalW, barH);

            int cx = x + padX;
            int cy = y + (barH - btnSize) / 2;
            for (int i = 0; i < defs.GetLength(0); i++)
            {
                if (defs[i, 0] == "sep")
                {
                    _toolbarButtons.Add(new ToolbarButton
                    {
                        Id = "sep",
                        IsSeparator = true,
                        Bounds = new Rectangle(cx + 4, y + 10, 1, barH - 20)
                    });
                    cx += 11;
                }
                else
                {
                    _toolbarButtons.Add(new ToolbarButton
                    {
                        Id = defs[i, 0],
                        Tooltip = defs[i, 1],
                        Bounds = new Rectangle(cx, cy, btnSize, btnSize)
                    });
                    cx += btnSize + gap;
                }
            }

            if (showSub)
            {
                int subW = 286;
                int sx = x;
                if (sx + subW > mon.Right - 8) sx = mon.Right - subW - 8;
                int sy = subAbove ? (y - subH - subGap) : (y + barH + subGap);
                _subbarRect = new Rectangle(sx, sy, subW, subH);

                // 3 size dots
                int dx = sx + 12;
                int dy = sy + (subH - 24) / 2;
                for (int i = 0; i < 3; i++)
                {
                    _sizeRects.Add(new Rectangle(dx + i * 28, dy, 24, 24));
                }

                // 6 colors
                int px = sx + 108;
                int py = sy + (subH - 22) / 2;
                for (int i = 0; i < _palette.Length; i++)
                {
                    _colorRects.Add(new Rectangle(px + i * 28, py, 22, 22));
                }
            }
        }

        private void CommitTextEditor()
        {
            if (_textEditor == null) return;
            string txt = _textEditor.Text;
            if (!string.IsNullOrEmpty(txt) && txt.Trim().Length > 0)
            {
                AnnotationItem item = new AnnotationItem
                {
                    Tool = DrawTool.Text,
                    Color = _activeColor,
                    SizeLevel = _activeSizeLevel,
                    Start = _textEditLocation,
                    Text = txt
                };
                _annotations.Add(item);
                _redoStack.Clear();
            }
            this.Controls.Remove(_textEditor);
            _textEditor.Dispose();
            _textEditor = null;
            this.Focus();
            Invalidate();
        }

        private void CancelTextEditor()
        {
            if (_textEditor == null) return;
            this.Controls.Remove(_textEditor);
            _textEditor.Dispose();
            _textEditor = null;
            this.Focus();
            Invalidate();
        }

        private void StartTextEditor(Point pt)
        {
            CommitTextEditor();
            _textEditLocation = pt;
            float fs = Renderer.GetFontSize(_activeSizeLevel);
            _textEditor = new TextBox();
            _textEditor.Multiline = true;
            _textEditor.AcceptsReturn = true;
            _textEditor.BorderStyle = BorderStyle.FixedSingle;
            _textEditor.BackColor = Color.FromArgb(28, 30, 36);
            _textEditor.ForeColor = _activeColor.GetBrightness() < 0.25f ? Color.White : _activeColor;
            _textEditor.Font = new Font("Microsoft YaHei UI", fs, FontStyle.Bold, GraphicsUnit.Pixel);
            int maxW = Math.Max(140, _selection.Right - pt.X - 6);
            int maxH = Math.Max(42, _selection.Bottom - pt.Y - 6);
            _textEditor.Location = pt;
            _textEditor.Size = new Size(Math.Min(260, maxW), Math.Min(72, maxH));
            _textEditor.KeyDown += delegate(object sender, KeyEventArgs ke)
            {
                if (ke.KeyCode == Keys.Escape)
                {
                    ke.SuppressKeyPress = true;
                    CancelTextEditor();
                }
                else if (ke.KeyCode == Keys.Enter && ke.Control)
                {
                    ke.SuppressKeyPress = true;
                    CommitTextEditor();
                }
            };
            this.Controls.Add(_textEditor);
            _textEditor.Focus();
        }

        private void HandleToolbarClick(string id)
        {
            CommitTextEditor();
            switch (id)
            {
                case "rect": ToggleTool(DrawTool.Rect); break;
                case "ellipse": ToggleTool(DrawTool.Ellipse); break;
                case "arrow": ToggleTool(DrawTool.Arrow); break;
                case "brush": ToggleTool(DrawTool.Brush); break;
                case "highlighter": ToggleTool(DrawTool.Highlighter); break;
                case "mosaic": ToggleTool(DrawTool.Mosaic); break;
                case "text": ToggleTool(DrawTool.Text); break;
                case "step": ToggleTool(DrawTool.Step); break;
                case "undo": DoUndo(); break;
                case "redo": DoRedo(); break;
                case "pin": FinishCapture("pinned", false); break;
                case "save": FinishCapture("saved", true); break;
                case "cancel":
                    Result = new CaptureResult { Status = "cancelled" };
                    this.Close();
                    break;
                case "ok": FinishCapture("captured", false); break;
            }
            LayoutToolbars();
            Invalidate();
        }

        private void ToggleTool(DrawTool tool)
        {
            _activeTool = (_activeTool == tool) ? DrawTool.None : tool;
        }

        private void DoUndo()
        {
            CommitTextEditor();
            if (_annotations.Count > 0)
            {
                AnnotationItem last = _annotations[_annotations.Count - 1];
                _annotations.RemoveAt(_annotations.Count - 1);
                if (last.Tool == DrawTool.Step && _stepCounter > 1) _stepCounter--;
                _redoStack.Push(last);
                Invalidate();
            }
        }

        private void DoRedo()
        {
            CommitTextEditor();
            if (_redoStack.Count > 0)
            {
                AnnotationItem item = _redoStack.Pop();
                if (item.Tool == DrawTool.Step) _stepCounter++;
                _annotations.Add(item);
                Invalidate();
            }
        }

        private Bitmap RenderFinalImage()
        {
            Rectangle sel = Rectangle.Intersect(_selection, new Rectangle(0, 0, _screenBitmap.Width, _screenBitmap.Height));
            if (sel.Width <= 0 || sel.Height <= 0) return null;

            Bitmap bmp = new Bitmap(sel.Width, sel.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImage(_screenBitmap, new Rectangle(0, 0, sel.Width, sel.Height), sel, GraphicsUnit.Pixel);
                Point offset = new Point(sel.X, sel.Y);
                for (int i = 0; i < _annotations.Count; i++)
                {
                    Renderer.DrawAnnotation(g, _annotations[i], _screenBitmap, offset);
                }
            }
            return bmp;
        }

        private void FinishCapture(string action, bool askSavePath)
        {
            CommitTextEditor();
            if (!_hasSelection || _selection.Width < 2 || _selection.Height < 2) return;

            using (Bitmap finalBmp = RenderFinalImage())
            {
                if (finalBmp == null) return;

                // Always copy to clipboard first (both PNG stream + Bitmap, persisted after exit)
                bool copied = Program.CopyImageToClipboard(finalBmp);

                if (!Directory.Exists(_outputDir))
                {
                    Directory.CreateDirectory(_outputDir);
                }

                string fileName = "cap_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
                string historyPath = Path.Combine(_outputDir, fileName);
                finalBmp.Save(historyPath, ImageFormat.Png);
                Program.SaveThumbnail(finalBmp, _outputDir, fileName);

                string returnPath = historyPath;
                if (askSavePath)
                {
                    this.TopMost = false;
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Title = "保存截图";
                        sfd.Filter = "PNG 图片 (*.png)|*.png|JPEG 图片 (*.jpg)|*.jpg";
                        sfd.FileName = fileName;
                        if (sfd.ShowDialog(this) == DialogResult.OK)
                        {
                            ImageFormat fmt = sfd.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                ? ImageFormat.Jpeg
                                : ImageFormat.Png;
                            finalBmp.Save(sfd.FileName, fmt);
                            returnPath = sfd.FileName;
                        }
                        else
                        {
                            this.TopMost = true;
                            this.Activate();
                            return;
                        }
                    }
                }

                if (action == "pinned")
                {
                    try
                    {
                        int pinX = _virtualBounds.X + _selection.X;
                        int pinY = _virtualBounds.Y + _selection.Y;
                        ProcessStartInfo psi = new ProcessStartInfo();
                        psi.FileName = Application.ExecutablePath;
                        psi.Arguments = string.Format("--pin \"{0}\" --x {1} --y {2}", historyPath, pinX, pinY);
                        psi.UseShellExecute = false;
                        Process.Start(psi);
                    }
                    catch { }
                }

                Result = new CaptureResult
                {
                    Status = "ok",
                    Action = action,
                    Path = returnPath,
                    Width = finalBmp.Width,
                    Height = finalBmp.Height,
                    CopiedToClipboard = copied
                };
            }

            // Wait for user to finish releasing mouse button / Enter while overlay is still covering the screen
            // so WM_LBUTTONUP never leaks to Desktop/other windows behind a non-maximized Antigravity window!
            Program.WaitForUserInputRelease(350);

            // Hand foreground privilege cleanly back to Antigravity while overlay is still foreground
            if (action != "pinned")
            {
                IntPtr agy = Program.FindVisibleAntigravityWindow();
                if (agy != IntPtr.Zero)
                {
                    NativeMethods.BringWindowToTop(agy);
                    NativeMethods.SetForegroundWindow(agy);
                }
            }

            this.Close();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _mousePos = e.Location;

            if (e.Button == MouseButtons.Right)
            {
                if (_textEditor != null)
                {
                    CancelTextEditor();
                    return;
                }
                if (_activeTool != DrawTool.None)
                {
                    _activeTool = DrawTool.None;
                    LayoutToolbars();
                    Invalidate();
                    return;
                }
                if (_hasSelection)
                {
                    _hasSelection = false;
                    _selection = Rectangle.Empty;
                    _annotations.Clear();
                    _redoStack.Clear();
                    _stepCounter = 1;
                    LayoutToolbars();
                    UpdateHoverWindow(e.Location);
                    Invalidate();
                }
                else
                {
                    Result = new CaptureResult { Status = "cancelled" };
                    this.Close();
                }
                return;
            }

            if (e.Button != MouseButtons.Left) return;

            // 1. Check toolbar clicks
            if (!_toolbarRect.IsEmpty && _toolbarRect.Contains(e.Location))
            {
                for (int i = 0; i < _toolbarButtons.Count; i++)
                {
                    if (!_toolbarButtons[i].IsSeparator && _toolbarButtons[i].Bounds.Contains(e.Location))
                    {
                        HandleToolbarClick(_toolbarButtons[i].Id);
                        return;
                    }
                }
                return;
            }

            // 2. Check subbar clicks (size & color)
            if (!_subbarRect.IsEmpty && _subbarRect.Contains(e.Location))
            {
                for (int i = 0; i < _sizeRects.Count; i++)
                {
                    if (_sizeRects[i].Contains(e.Location))
                    {
                        _activeSizeLevel = i;
                        if (_textEditor != null)
                        {
                            _textEditor.Font = new Font("Microsoft YaHei UI", Renderer.GetFontSize(_activeSizeLevel), FontStyle.Bold, GraphicsUnit.Pixel);
                        }
                        Invalidate();
                        return;
                    }
                }
                for (int i = 0; i < _colorRects.Count; i++)
                {
                    if (_colorRects[i].Contains(e.Location))
                    {
                        _activeColor = _palette[i];
                        if (_textEditor != null)
                        {
                            _textEditor.ForeColor = _activeColor.GetBrightness() < 0.25f ? Color.White : _activeColor;
                        }
                        Invalidate();
                        return;
                    }
                }
                return;
            }

            // Commit text editor if clicking outside it
            if (_textEditor != null)
            {
                CommitTextEditor();
            }

            // 3. No selection yet -> start dragging selection (or click-to-snap window)
            if (!_hasSelection)
            {
                _isDraggingSelection = true;
                _dragStart = e.Location;
                _selection = new Rectangle(e.Location, Size.Empty);
                Invalidate();
                return;
            }

            // 4. Drawing tool active inside selection
            if (_activeTool != DrawTool.None)
            {
                if (!_selection.Contains(e.Location)) return;

                if (_activeTool == DrawTool.Text)
                {
                    StartTextEditor(e.Location);
                    return;
                }

                if (_activeTool == DrawTool.Step)
                {
                    AnnotationItem step = new AnnotationItem
                    {
                        Tool = DrawTool.Step,
                        Color = _activeColor,
                        SizeLevel = _activeSizeLevel,
                        Start = e.Location,
                        StepNumber = _stepCounter++
                    };
                    _annotations.Add(step);
                    _redoStack.Clear();
                    Invalidate();
                    return;
                }

                _currentDrawing = new AnnotationItem
                {
                    Tool = _activeTool,
                    Color = _activeColor,
                    SizeLevel = _activeSizeLevel,
                    Start = e.Location,
                    End = e.Location
                };
                if (_activeTool == DrawTool.Brush || _activeTool == DrawTool.Highlighter || _activeTool == DrawTool.Mosaic)
                {
                    _currentDrawing.Points.Add(e.Location);
                }
                Invalidate();
                return;
            }

            // 5. Resize handles
            int handle = HitTestHandle(e.Location);
            if (handle >= 0)
            {
                _resizeHandle = handle;
                _dragStart = e.Location;
                _selectionAtDragStart = _selection;
                return;
            }

            // 6. Move selection
            if (_selection.Contains(e.Location))
            {
                _isMovingSelection = true;
                _dragStart = e.Location;
                _selectionAtDragStart = _selection;
                return;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mousePos = e.Location;

            if (_isDraggingSelection)
            {
                _selection = Renderer.MakeRect(_dragStart, e.Location);
                Invalidate();
                return;
            }

            if (_currentDrawing != null)
            {
                Point clamped = new Point(
                    Math.Max(_selection.Left, Math.Min(_selection.Right, e.X)),
                    Math.Max(_selection.Top, Math.Min(_selection.Bottom, e.Y)));
                _currentDrawing.End = clamped;
                if (_currentDrawing.Tool == DrawTool.Brush ||
                    _currentDrawing.Tool == DrawTool.Highlighter ||
                    _currentDrawing.Tool == DrawTool.Mosaic)
                {
                    List<Point> pts = _currentDrawing.Points;
                    if (pts.Count == 0 ||
                        Math.Abs(pts[pts.Count - 1].X - clamped.X) + Math.Abs(pts[pts.Count - 1].Y - clamped.Y) >= 2)
                    {
                        pts.Add(clamped);
                    }
                }
                Invalidate();
                return;
            }

            if (_resizeHandle >= 0)
            {
                int dx = e.X - _dragStart.X;
                int dy = e.Y - _dragStart.Y;
                int l = _selectionAtDragStart.Left;
                int t = _selectionAtDragStart.Top;
                int r = _selectionAtDragStart.Right;
                int b = _selectionAtDragStart.Bottom;

                if (_resizeHandle == 0 || _resizeHandle == 6 || _resizeHandle == 7) l += dx;
                if (_resizeHandle == 2 || _resizeHandle == 3 || _resizeHandle == 4) r += dx;
                if (_resizeHandle == 0 || _resizeHandle == 1 || _resizeHandle == 2) t += dy;
                if (_resizeHandle == 4 || _resizeHandle == 5 || _resizeHandle == 6) b += dy;

                Rectangle nr = Renderer.MakeRect(new Point(l, t), new Point(r, b));
                nr = Rectangle.Intersect(nr, new Rectangle(0, 0, this.Width, this.Height));
                if (nr.Width >= 8 && nr.Height >= 8)
                {
                    _selection = nr;
                    LayoutToolbars();
                    Invalidate();
                }
                return;
            }

            if (_isMovingSelection)
            {
                int dx = e.X - _dragStart.X;
                int dy = e.Y - _dragStart.Y;
                int nx = Math.Max(0, Math.Min(this.Width - _selectionAtDragStart.Width, _selectionAtDragStart.X + dx));
                int ny = Math.Max(0, Math.Min(this.Height - _selectionAtDragStart.Height, _selectionAtDragStart.Y + dy));
                _selection = new Rectangle(nx, ny, _selectionAtDragStart.Width, _selectionAtDragStart.Height);
                LayoutToolbars();
                Invalidate();
                return;
            }

            if (!_hasSelection)
            {
                UpdateHoverWindow(e.Location);
                this.Cursor = Cursors.Cross;
                Invalidate();
                return;
            }

            // Hover toolbar tooltips & cursor updates
            string prevHover = _hoverButtonId;
            _hoverButtonId = null;
            if (!_toolbarRect.IsEmpty && _toolbarRect.Contains(e.Location))
            {
                this.Cursor = Cursors.Hand;
                for (int i = 0; i < _toolbarButtons.Count; i++)
                {
                    if (!_toolbarButtons[i].IsSeparator && _toolbarButtons[i].Bounds.Contains(e.Location))
                    {
                        _hoverButtonId = _toolbarButtons[i].Id;
                        break;
                    }
                }
            }
            else if (!_subbarRect.IsEmpty && _subbarRect.Contains(e.Location))
            {
                this.Cursor = Cursors.Hand;
            }
            else if (_activeTool != DrawTool.None)
            {
                this.Cursor = _selection.Contains(e.Location)
                    ? (_activeTool == DrawTool.Text ? Cursors.IBeam : Cursors.Cross)
                    : Cursors.Default;
            }
            else
            {
                int h = HitTestHandle(e.Location);
                if (h >= 0) this.Cursor = CursorForHandle(h);
                else if (_selection.Contains(e.Location)) this.Cursor = Cursors.SizeAll;
                else this.Cursor = Cursors.Default;
            }

            if (prevHover != _hoverButtonId)
            {
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;

            if (_isDraggingSelection)
            {
                _isDraggingSelection = false;
                if (_selection.Width < 5 && _selection.Height < 5)
                {
                    // Single click -> snap to hovered window!
                    if (!_hoverWindowRect.IsEmpty && _hoverWindowRect.Width >= 10 && _hoverWindowRect.Height >= 10)
                    {
                        _selection = _hoverWindowRect;
                        _hasSelection = true;
                    }
                }
                else
                {
                    _selection = Rectangle.Intersect(_selection, new Rectangle(0, 0, this.Width, this.Height));
                    _hasSelection = (_selection.Width >= 4 && _selection.Height >= 4);
                }
                LayoutToolbars();
                Invalidate();
                return;
            }

            if (_currentDrawing != null)
            {
                bool valid = true;
                if ((_currentDrawing.Tool == DrawTool.Rect ||
                     _currentDrawing.Tool == DrawTool.Ellipse ||
                     _currentDrawing.Tool == DrawTool.Arrow) &&
                    Math.Abs(_currentDrawing.End.X - _currentDrawing.Start.X) < 3 &&
                    Math.Abs(_currentDrawing.End.Y - _currentDrawing.Start.Y) < 3)
                {
                    valid = false;
                }
                if (valid)
                {
                    _annotations.Add(_currentDrawing);
                    _redoStack.Clear();
                }
                _currentDrawing = null;
                Invalidate();
                return;
            }

            _resizeHandle = -1;
            _isMovingSelection = false;
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left && _hasSelection && _activeTool == DrawTool.None)
            {
                if (_selection.Contains(e.Location) &&
                    (_toolbarRect.IsEmpty || !_toolbarRect.Contains(e.Location)) &&
                    (_subbarRect.IsEmpty || !_subbarRect.Contains(e.Location)))
                {
                    FinishCapture("captured", false);
                }
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_textEditor != null && _textEditor.Focused) return;

            if (e.KeyCode == Keys.Escape)
            {
                Result = new CaptureResult { Status = "cancelled" };
                this.Close();
                return;
            }

            if (e.KeyCode == Keys.C && !e.Control && (!_hasSelection || _isDraggingSelection))
            {
                // Copy pixel HEX color just like QQ!
                int px = Math.Max(0, Math.Min(_screenBitmap.Width - 1, _mousePos.X));
                int py = Math.Max(0, Math.Min(_screenBitmap.Height - 1, _mousePos.Y));
                Color c = _screenBitmap.GetPixel(px, py);
                string hex = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
                try { Clipboard.SetText(hex); } catch { }
                ShowToast("已复制色值 " + hex, 1200);
                return;
            }

            if (e.KeyCode == Keys.Enter && _hasSelection)
            {
                FinishCapture("captured", false);
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z) { DoUndo(); return; }
            if (e.Control && e.KeyCode == Keys.Y) { DoRedo(); return; }
            if (e.Control && e.KeyCode == Keys.S && _hasSelection) { FinishCapture("saved", true); return; }
            if ((e.KeyCode == Keys.F3 || (e.Control && e.KeyCode == Keys.P)) && _hasSelection) { FinishCapture("pinned", false); return; }

            if (_hasSelection && !e.Control)
            {
                // Number keys 1..8 quick switch tools
                switch (e.KeyCode)
                {
                    case Keys.D1: HandleToolbarClick("rect"); return;
                    case Keys.D2: HandleToolbarClick("ellipse"); return;
                    case Keys.D3: HandleToolbarClick("arrow"); return;
                    case Keys.D4: HandleToolbarClick("brush"); return;
                    case Keys.D5: HandleToolbarClick("highlighter"); return;
                    case Keys.D6: HandleToolbarClick("mosaic"); return;
                    case Keys.D7: HandleToolbarClick("text"); return;
                    case Keys.D8: HandleToolbarClick("step"); return;
                }

                // Arrow keys fine nudge
                int step = e.Shift ? 5 : 1;
                if (e.KeyCode == Keys.Left && _selection.X > 0) { _selection.X = Math.Max(0, _selection.X - step); LayoutToolbars(); Invalidate(); }
                else if (e.KeyCode == Keys.Right && _selection.Right < this.Width) { _selection.X = Math.Min(this.Width - _selection.Width, _selection.X + step); LayoutToolbars(); Invalidate(); }
                else if (e.KeyCode == Keys.Up && _selection.Y > 0) { _selection.Y = Math.Max(0, _selection.Y - step); LayoutToolbars(); Invalidate(); }
                else if (e.KeyCode == Keys.Down && _selection.Bottom < this.Height) { _selection.Y = Math.Min(this.Height - _selection.Height, _selection.Y + step); LayoutToolbars(); Invalidate(); }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawImageUnscaled(_screenBitmap, 0, 0);

            // Dark dim overlay
            Rectangle activeRect = (_hasSelection || _isDraggingSelection) ? _selection : _hoverWindowRect;
            using (Region dimRegion = new Region(new Rectangle(0, 0, this.Width, this.Height)))
            {
                if (!activeRect.IsEmpty && activeRect.Width > 0 && activeRect.Height > 0)
                {
                    dimRegion.Exclude(activeRect);
                }
                using (Brush dimBrush = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
                {
                    g.FillRegion(dimBrush, dimRegion);
                }
            }

            // Render annotations clipped to selection
            if (_hasSelection && !_selection.IsEmpty)
            {
                GraphicsState state = g.Save();
                g.SetClip(_selection);
                for (int i = 0; i < _annotations.Count; i++)
                {
                    Renderer.DrawAnnotation(g, _annotations[i], _screenBitmap, Point.Empty);
                }
                if (_currentDrawing != null)
                {
                    Renderer.DrawAnnotation(g, _currentDrawing, _screenBitmap, Point.Empty);
                }
                g.Restore(state);
            }

            // Selection / hover border
            if (!activeRect.IsEmpty && activeRect.Width > 0 && activeRect.Height > 0)
            {
                Color accent = Color.FromArgb(30, 167, 255); // QQ Signature Cyan-Blue
                float penWidth = (_hasSelection || _isDraggingSelection) ? 2f : 2.5f;
                using (Pen borderPen = new Pen(accent, penWidth))
                {
                    g.DrawRectangle(borderPen, activeRect);
                }

                // Draw resize handles if selection active and no tool locked
                if (_hasSelection && !_isDraggingSelection && _activeTool == DrawTool.None)
                {
                    Rectangle[] handles = GetResizeHandles(activeRect);
                    using (Brush fill = new SolidBrush(Color.White))
                    using (Pen pen = new Pen(accent, 1.5f))
                    {
                        for (int i = 0; i < handles.Length; i++)
                        {
                            g.FillRectangle(fill, handles[i]);
                            g.DrawRectangle(pen, handles[i]);
                        }
                    }
                }

                // Draw dimension pill above top-left of activeRect
                DrawSizeBadge(g, activeRect);
            }

            // Magnifier when selecting / hovering before lock / resizing
            if (!_hasSelection || _isDraggingSelection || _resizeHandle >= 0)
            {
                DrawMagnifier(g, _mousePos);
            }

            // Draw QQ-style floating toolbars
            if (!_toolbarRect.IsEmpty)
            {
                DrawToolbar(g);
            }
            if (!_subbarRect.IsEmpty)
            {
                DrawSubbar(g);
            }

            // Draw toast
            if (_toastText != null)
            {
                DrawToast(g, _toastText);
            }
        }

        private void DrawSizeBadge(Graphics g, Rectangle rect)
        {
            string label = string.Format("{0} × {1}", rect.Width, rect.Height);
            using (Font f = new Font("Segoe UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                SizeF sz = g.MeasureString(label, f);
                int w = (int)sz.Width + 14;
                int h = 24;
                int x = rect.Left;
                int y = rect.Top - h - 6;
                if (y < 6) y = rect.Top + 6;
                if (x + w > this.Width - 6) x = this.Width - w - 6;

                Rectangle pill = new Rectangle(x, y, w, h);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = Renderer.CreateRoundedRect(pill, 5))
                using (Brush bg = new SolidBrush(Color.FromArgb(215, 22, 24, 30)))
                using (Brush fg = new SolidBrush(Color.White))
                {
                    g.FillPath(bg, path);
                    g.DrawString(label, f, fg, x + 7, y + 4);
                }
            }
        }

        private void DrawMagnifier(Graphics g, Point cursor)
        {
            int boxW = 136;
            int previewH = 96;
            int infoH = 54;
            int boxH = previewH + infoH;

            int ox = cursor.X + 20;
            int oy = cursor.Y + 24;

            Screen scr = Screen.FromPoint(new Point(_virtualBounds.X + cursor.X, _virtualBounds.Y + cursor.Y));
            Rectangle mon = new Rectangle(
                scr.Bounds.X - _virtualBounds.X,
                scr.Bounds.Y - _virtualBounds.Y,
                scr.Bounds.Width,
                scr.Bounds.Height);

            if (ox + boxW > mon.Right - 8) ox = cursor.X - boxW - 18;
            if (oy + boxH > mon.Bottom - 8) oy = cursor.Y - boxH - 18;

            Rectangle box = new Rectangle(ox, oy, boxW, boxH);
            Rectangle previewRect = new Rectangle(ox + 2, oy + 2, boxW - 4, previewH - 2);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Renderer.CreateRoundedRect(box, 6))
            using (Brush bg = new SolidBrush(Color.FromArgb(238, 22, 25, 32)))
            using (Pen border = new Pen(Color.FromArgb(90, 255, 255, 255), 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            // Zoomed pixels (5x zoom)
            int zoom = 5;
            int srcW = previewRect.Width / zoom;
            int srcH = previewRect.Height / zoom;
            int sx = cursor.X - srcW / 2;
            int sy = cursor.Y - srcH / 2;

            GraphicsState st = g.Save();
            g.SetClip(previewRect);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(_screenBitmap, previewRect, new Rectangle(sx, sy, srcW, srcH), GraphicsUnit.Pixel);

            // Crosshair
            int cx = previewRect.X + previewRect.Width / 2;
            int cy = previewRect.Y + previewRect.Height / 2;
            using (Pen cross = new Pen(Color.FromArgb(210, 30, 167, 255), 1.5f))
            {
                g.DrawLine(cross, previewRect.Left, cy, previewRect.Right, cy);
                g.DrawLine(cross, cx, previewRect.Top, cx, previewRect.Bottom);
            }
            g.Restore(st);

            // Pixel info
            int px = Math.Max(0, Math.Min(_screenBitmap.Width - 1, cursor.X));
            int py = Math.Max(0, Math.Min(_screenBitmap.Height - 1, cursor.Y));
            Color c = _screenBitmap.GetPixel(px, py);
            string hex = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);

            int iy = oy + previewH + 5;
            using (Brush sw = new SolidBrush(c))
            using (Pen swp = new Pen(Color.White, 1f))
            {
                g.FillRectangle(sw, ox + 8, iy + 2, 12, 12);
                g.DrawRectangle(swp, ox + 8, iy + 2, 12, 12);
            }
            using (Font f = new Font("Consolas", 11f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font fHint = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush fg = new SolidBrush(Color.White))
            using (Brush muted = new SolidBrush(Color.FromArgb(170, 180, 195)))
            {
                g.DrawString(hex, f, fg, ox + 26, iy + 1);
                g.DrawString(string.Format("RGB({0},{1},{2})", c.R, c.G, c.B), f, muted, ox + 8, iy + 18);
                g.DrawString("C复制色值 | 右键取消", fHint, muted, ox + 8, iy + 33);
            }
        }

        private void DrawToolbar(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // Drop shadow
            Rectangle shadow = new Rectangle(_toolbarRect.X, _toolbarRect.Y + 3, _toolbarRect.Width, _toolbarRect.Height);
            using (GraphicsPath sp = Renderer.CreateRoundedRect(shadow, 8))
            using (Brush sb = new SolidBrush(Color.FromArgb(95, 0, 0, 0)))
            {
                g.FillPath(sb, sp);
            }

            using (GraphicsPath path = Renderer.CreateRoundedRect(_toolbarRect, 8))
            using (Brush bg = new SolidBrush(Color.FromArgb(242, 28, 31, 38)))
            using (Pen border = new Pen(Color.FromArgb(65, 255, 255, 255), 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            ToolbarButton hoveredBtn = null;
            for (int i = 0; i < _toolbarButtons.Count; i++)
            {
                ToolbarButton btn = _toolbarButtons[i];
                if (btn.IsSeparator)
                {
                    using (Pen sep = new Pen(Color.FromArgb(55, 255, 255, 255), 1f))
                    {
                        g.DrawLine(sep, btn.Bounds.X, btn.Bounds.Top, btn.Bounds.X, btn.Bounds.Bottom);
                    }
                    continue;
                }

                bool active = IsToolButtonActive(btn.Id);
                bool hover = (btn.Id == _hoverButtonId);
                if (hover) hoveredBtn = btn;

                if (active || hover)
                {
                    Color fill = active
                        ? Color.FromArgb(220, 30, 167, 255)
                        : Color.FromArgb(55, 255, 255, 255);
                    using (GraphicsPath bp = Renderer.CreateRoundedRect(btn.Bounds, 6))
                    using (Brush bb = new SolidBrush(fill))
                    {
                        g.FillPath(bb, bp);
                    }
                }

                DrawToolIcon(g, btn.Id, btn.Bounds, active);
            }

            // Tooltip
            if (hoveredBtn != null && !string.IsNullOrEmpty(hoveredBtn.Tooltip))
            {
                using (Font f = new Font("Microsoft YaHei UI", 11f, FontStyle.Regular, GraphicsUnit.Pixel))
                {
                    SizeF sz = g.MeasureString(hoveredBtn.Tooltip, f);
                    int tw = (int)sz.Width + 12;
                    int th = 22;
                    int tx = hoveredBtn.Bounds.X + (hoveredBtn.Bounds.Width - tw) / 2;
                    int ty = _toolbarRect.Top - th - 6;
                    if (ty < 4) ty = _toolbarRect.Bottom + 6;
                    tx = Math.Max(4, Math.Min(this.Width - tw - 4, tx));

                    Rectangle tip = new Rectangle(tx, ty, tw, th);
                    using (GraphicsPath tp = Renderer.CreateRoundedRect(tip, 4))
                    using (Brush tb = new SolidBrush(Color.FromArgb(230, 18, 20, 25)))
                    using (Brush tf = new SolidBrush(Color.White))
                    {
                        g.FillPath(tb, tp);
                        g.DrawString(hoveredBtn.Tooltip, f, tf, tx + 6, ty + 3);
                    }
                }
            }
        }

        private bool IsToolButtonActive(string id)
        {
            if (id == "rect" && _activeTool == DrawTool.Rect) return true;
            if (id == "ellipse" && _activeTool == DrawTool.Ellipse) return true;
            if (id == "arrow" && _activeTool == DrawTool.Arrow) return true;
            if (id == "brush" && _activeTool == DrawTool.Brush) return true;
            if (id == "highlighter" && _activeTool == DrawTool.Highlighter) return true;
            if (id == "mosaic" && _activeTool == DrawTool.Mosaic) return true;
            if (id == "text" && _activeTool == DrawTool.Text) return true;
            if (id == "step" && _activeTool == DrawTool.Step) return true;
            return false;
        }

        private void DrawToolIcon(Graphics g, string id, Rectangle r, bool active)
        {
            Color c = Color.FromArgb(235, 240, 248);
            if (id == "cancel") c = Color.FromArgb(255, 95, 86);
            else if (id == "ok") c = Color.FromArgb(52, 211, 105);
            else if (id == "undo" && _annotations.Count == 0) c = Color.FromArgb(100, 108, 120);
            else if (id == "redo" && _redoStack.Count == 0) c = Color.FromArgb(100, 108, 120);
            else if (active) c = Color.White;

            int cx = r.X + r.Width / 2;
            int cy = r.Y + r.Height / 2;

            using (Pen p = new Pen(c, 1.8f))
            using (Brush b = new SolidBrush(c))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;

                switch (id)
                {
                    case "rect":
                        g.DrawRectangle(p, cx - 8, cy - 6, 16, 12);
                        break;
                    case "ellipse":
                        g.DrawEllipse(p, cx - 8, cy - 6, 16, 12);
                        break;
                    case "arrow":
                        g.DrawLine(p, cx - 7, cy + 7, cx + 6, cy - 6);
                        g.DrawLine(p, cx + 6, cy - 6, cx, cy - 6);
                        g.DrawLine(p, cx + 6, cy - 6, cx + 6, cy);
                        break;
                    case "brush":
                        g.DrawBezier(p, cx - 8, cy + 5, cx - 3, cy - 7, cx + 2, cy + 7, cx + 8, cy - 5);
                        break;
                    case "highlighter":
                        using (Pen hp = new Pen(Color.FromArgb(170, 255, 214, 10), 4.5f))
                        {
                            hp.StartCap = LineCap.Round;
                            hp.EndCap = LineCap.Round;
                            g.DrawLine(hp, cx - 7, cy + 4, cx + 7, cy - 4);
                        }
                        g.DrawLine(p, cx - 7, cy + 7, cx + 7, cy + 7);
                        break;
                    case "mosaic":
                        int ms = 4;
                        for (int mx = 0; mx < 3; mx++)
                            for (int my = 0; my < 3; my++)
                                if ((mx + my) % 2 == 0)
                                    g.FillRectangle(b, cx - 6 + mx * ms, cy - 6 + my * ms, ms, ms);
                        using (Pen mp = new Pen(Color.FromArgb(120, c), 1f))
                        {
                            g.DrawRectangle(mp, cx - 6, cy - 6, 12, 12);
                        }
                        break;
                    case "text":
                        using (Font f = new Font("Georgia", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        {
                            g.DrawString("T", f, b, r, sf);
                        }
                        break;
                    case "step":
                        g.DrawEllipse(p, cx - 7, cy - 7, 14, 14);
                        using (Font f = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        {
                            g.DrawString("1", f, b, new RectangleF(r.X, r.Y + 0.5f, r.Width, r.Height), sf);
                        }
                        break;
                    case "undo":
                        g.DrawArc(p, cx - 5, cy - 3, 12, 10, 270, 180);
                        g.DrawLine(p, cx - 5, cy - 3, cx + 2, cy - 3);
                        g.DrawLine(p, cx - 5, cy - 3, cx - 2, cy - 6);
                        g.DrawLine(p, cx - 5, cy - 3, cx - 2, cy);
                        break;
                    case "redo":
                        g.DrawArc(p, cx - 7, cy - 3, 12, 10, 90, 180);
                        g.DrawLine(p, cx + 5, cy - 3, cx - 2, cy - 3);
                        g.DrawLine(p, cx + 5, cy - 3, cx + 2, cy - 6);
                        g.DrawLine(p, cx + 5, cy - 3, cx + 2, cy);
                        break;
                    case "pin":
                        g.DrawLine(p, cx - 5, cy - 5, cx + 5, cy - 5);
                        g.DrawLine(p, cx - 3, cy - 5, cx - 4, cy + 1);
                        g.DrawLine(p, cx + 3, cy - 5, cx + 4, cy + 1);
                        g.DrawLine(p, cx - 6, cy + 1, cx + 6, cy + 1);
                        g.DrawLine(p, cx, cy + 1, cx, cy + 7);
                        break;
                    case "save":
                        g.DrawRectangle(p, cx - 7, cy - 7, 14, 14);
                        g.DrawRectangle(p, cx - 4, cy - 7, 8, 5);
                        g.DrawRectangle(p, cx - 4, cy + 1, 8, 6);
                        break;
                    case "cancel":
                        g.DrawLine(p, cx - 6, cy - 6, cx + 6, cy + 6);
                        g.DrawLine(p, cx + 6, cy - 6, cx - 6, cy + 6);
                        break;
                    case "ok":
                        using (Pen okp = new Pen(c, 2.3f))
                        {
                            okp.StartCap = LineCap.Round;
                            okp.EndCap = LineCap.Round;
                            okp.LineJoin = LineJoin.Round;
                            g.DrawLines(okp, new Point[]
                            {
                                new Point(cx - 7, cy),
                                new Point(cx - 2, cy + 6),
                                new Point(cx + 8, cy - 6)
                            });
                        }
                        break;
                }
            }
        }

        private void DrawSubbar(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Renderer.CreateRoundedRect(_subbarRect, 7))
            using (Brush bg = new SolidBrush(Color.FromArgb(240, 28, 31, 38)))
            using (Pen border = new Pen(Color.FromArgb(65, 255, 255, 255), 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            // 3 size dots
            int[] dotSizes = new int[] { 6, 10, 14 };
            for (int i = 0; i < _sizeRects.Count; i++)
            {
                Rectangle r = _sizeRects[i];
                if (i == _activeSizeLevel)
                {
                    using (GraphicsPath sp = Renderer.CreateRoundedRect(r, 5))
                    using (Brush sb = new SolidBrush(Color.FromArgb(65, 30, 167, 255)))
                    {
                        g.FillPath(sb, sp);
                    }
                }
                int ds = dotSizes[i];
                Color dc = (i == _activeSizeLevel) ? Color.FromArgb(30, 167, 255) : Color.FromArgb(200, 210, 222);
                using (Brush db = new SolidBrush(dc))
                {
                    g.FillEllipse(db, r.X + (r.Width - ds) / 2, r.Y + (r.Height - ds) / 2, ds, ds);
                }
            }

            // Divider
            using (Pen sep = new Pen(Color.FromArgb(55, 255, 255, 255), 1f))
            {
                g.DrawLine(sep, _subbarRect.X + 98, _subbarRect.Y + 9, _subbarRect.X + 98, _subbarRect.Bottom - 9);
            }

            // 6 color swatches
            for (int i = 0; i < _colorRects.Count; i++)
            {
                Rectangle r = _colorRects[i];
                bool selected = (_palette[i].ToArgb() == _activeColor.ToArgb());
                if (selected)
                {
                    using (Pen ring = new Pen(Color.FromArgb(30, 167, 255), 2f))
                    {
                        g.DrawEllipse(ring, r.X - 2, r.Y - 2, r.Width + 4, r.Height + 4);
                    }
                }
                using (Brush cb = new SolidBrush(_palette[i]))
                using (Pen outline = new Pen(Color.FromArgb(140, 255, 255, 255), 1f))
                {
                    g.FillEllipse(cb, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
                    g.DrawEllipse(outline, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
                }
            }
        }

        private void DrawToast(Graphics g, string text)
        {
            using (Font f = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                SizeF sz = g.MeasureString(text, f);
                int w = (int)sz.Width + 28;
                int h = 36;
                int x = _mousePos.X - w / 2;
                int y = _mousePos.Y - h - 26;
                x = Math.Max(12, Math.Min(this.Width - w - 12, x));
                y = Math.Max(12, Math.Min(this.Height - h - 12, y));

                Rectangle r = new Rectangle(x, y, w, h);
                using (GraphicsPath p = Renderer.CreateRoundedRect(r, 8))
                using (Brush bg = new SolidBrush(Color.FromArgb(230, 20, 24, 32)))
                using (Brush fg = new SolidBrush(Color.FromArgb(100, 225, 255)))
                {
                    g.FillPath(bg, p);
                    g.DrawString(text, f, fg, x + 14, y + 8);
                }
            }
        }
    }

    class PinForm : Form
    {
        private readonly Bitmap _image;
        private readonly string _sourcePath;
        private double _scale = 1.0;
        private bool _dragging = false;
        private Point _dragOffset;

        public PinForm(string imagePath, int? x, int? y)
        {
            _sourcePath = imagePath;
            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image tmp = Image.FromStream(fs))
            {
                _image = new Bitmap(tmp);
            }

            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.DoubleBuffered = true;
            this.StartPosition = (x.HasValue && y.HasValue) ? FormStartPosition.Manual : FormStartPosition.CenterScreen;
            this.Size = new Size(_image.Width + 4, _image.Height + 4);
            if (x.HasValue && y.HasValue)
            {
                this.Location = new Point(x.Value - 2, y.Value - 2);
            }

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("复制图片 (Ctrl+C)", null, delegate { CopyImage(); });
            menu.Items.Add("另存为 (Ctrl+S)", null, delegate { SaveImage(); });
            menu.Items.Add("重置大小 (100%)", null, delegate { SetScale(1.0); });
            menu.Items.Add("半透明切换", null, delegate { this.Opacity = (this.Opacity > 0.85) ? 0.65 : 1.0; });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("关闭贴图 (Esc)", null, delegate { this.Close(); });
            this.ContextMenuStrip = menu;

            this.MouseWheel += delegate(object s, MouseEventArgs me)
            {
                double next = _scale + (me.Delta > 0 ? 0.1 : -0.1);
                SetScale(next);
            };
        }

        private void SetScale(double scale)
        {
            _scale = Math.Max(0.25, Math.Min(4.0, scale));
            int nw = Math.Max(40, (int)Math.Round(_image.Width * _scale)) + 4;
            int nh = Math.Max(40, (int)Math.Round(_image.Height * _scale)) + 4;
            this.Size = new Size(nw, nh);
            Invalidate();
        }

        private void CopyImage()
        {
            try { Clipboard.SetImage(_image); } catch { }
        }

        private void SaveImage()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG 图片 (*.png)|*.png|JPEG 图片 (*.jpg)|*.jpg";
                sfd.FileName = Path.GetFileName(_sourcePath);
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    ImageFormat fmt = sfd.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                        ? ImageFormat.Jpeg
                        : ImageFormat.Png;
                    _image.Save(sfd.FileName, fmt);
                }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragOffset = e.Location;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                Point screenPt = PointToScreen(e.Location);
                this.Location = new Point(screenPt.X - _dragOffset.X, screenPt.Y - _dragOffset.Y);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left) this.Close();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape) this.Close();
            else if (e.Control && e.KeyCode == Keys.C) CopyImage();
            else if (e.Control && e.KeyCode == Keys.S) SaveImage();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(_image, new Rectangle(2, 2, this.Width - 4, this.Height - 4));
            using (Pen border = new Pen(Color.FromArgb(30, 167, 255), 2f))
            {
                g.DrawRectangle(border, 1, 1, this.Width - 2, this.Height - 2);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _image != null) _image.Dispose();
            base.Dispose(disposing);
        }
    }

    class ComposerDockForm : Form
    {
        private readonly Action<int, bool, bool> _onTriggerCapture;
        private readonly Func<bool> _getHideWindow;
        private readonly Action<bool> _setHideWindow;
        private readonly Func<bool> _getAutoPaste;
        private readonly Action<bool> _setAutoPaste;
        private readonly Action _onHideDock;
        private readonly Action<int, int> _onOffsetChanged;

        private readonly System.Windows.Forms.Timer _trackTimer;
        private readonly ContextMenuStrip _dropMenu;
        private ToolStripMenuItem _menuHideWin;
        private ToolStripMenuItem _menuAutoPaste;

        private int _offsetX;
        private int _offsetY;
        private bool _enabled = true;
        private bool _dragging = false;
        private Point _dragStartScreen;
        private Point _dragStartLoc;
        private int _hoverZone = 0; // 0=none, 1=grip, 2=capture, 3=dropdown
        private bool _menuOpen = false;
        private DateTime _menuClosedAt = DateTime.MinValue;
        private IntPtr _lastTargetHwnd = IntPtr.Zero;
        private Rectangle _lastMainRect = Rectangle.Empty;

        private readonly Rectangle _gripRect = new Rectangle(4, 3, 14, 24);
        private readonly Rectangle _capRect = new Rectangle(19, 3, 66, 24);
        private readonly Rectangle _dropRect = new Rectangle(87, 3, 25, 24);

        public ComposerDockForm(
            int offsetX,
            int offsetY,
            bool enabled,
            Action<int, int> onOffsetChanged,
            Action<int, bool, bool> onTriggerCapture,
            Func<bool> getHideWindow,
            Action<bool> setHideWindow,
            Func<bool> getAutoPaste,
            Action<bool> setAutoPaste,
            Action onHideDock)
        {
            _offsetX = offsetX;
            _offsetY = offsetY;
            _enabled = enabled;
            _onOffsetChanged = onOffsetChanged;
            _onTriggerCapture = onTriggerCapture;
            _getHideWindow = getHideWindow;
            _setHideWindow = setHideWindow;
            _getAutoPaste = getAutoPaste;
            _setAutoPaste = setAutoPaste;
            _onHideDock = onHideDock;

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(116, 30);
            this.BackColor = Color.FromArgb(28, 32, 41);

            using (GraphicsPath path = Renderer.CreateRoundedRect(new Rectangle(0, 0, this.Width, this.Height), 8))
            {
                this.Region = new Region(path);
            }

            _dropMenu = new ContextMenuStrip();
            _dropMenu.Opening += delegate
            {
                _menuOpen = true;
                if (_menuHideWin != null) _menuHideWin.Checked = _getHideWindow();
                if (_menuAutoPaste != null) _menuAutoPaste.Checked = _getAutoPaste();
            };
            _dropMenu.Closed += delegate
            {
                _menuOpen = false;
                _menuClosedAt = DateTime.UtcNow;
            };

            _dropMenu.Items.Add("区域截图", null, delegate { _onTriggerCapture(0, false, _getHideWindow()); });
            _dropMenu.Items.Add("隐藏反重力窗口截图", null, delegate { _onTriggerCapture(0, false, true); });
            _dropMenu.Items.Add("延时 3 秒截图", null, delegate { _onTriggerCapture(3000, false, _getHideWindow()); });
            _dropMenu.Items.Add("全屏截图", null, delegate { _onTriggerCapture(0, true, _getHideWindow()); });
            _dropMenu.Items.Add(new ToolStripSeparator());

            _menuAutoPaste = new ToolStripMenuItem("截完自动粘贴到输入框（不发送）");
            _menuAutoPaste.CheckOnClick = true;
            _menuAutoPaste.Click += delegate { _setAutoPaste(_menuAutoPaste.Checked); };
            _dropMenu.Items.Add(_menuAutoPaste);

            _menuHideWin = new ToolStripMenuItem("截图时默认隐藏反重力窗口");
            _menuHideWin.CheckOnClick = true;
            _menuHideWin.Click += delegate { _setHideWindow(_menuHideWin.Checked); };
            _dropMenu.Items.Add(_menuHideWin);

            _dropMenu.Items.Add(new ToolStripSeparator());
            _dropMenu.Items.Add("重置按钮位置", null, delegate
            {
                _offsetX = 0;
                _offsetY = 0;
                _onOffsetChanged(0, 0);
                UpdateDockPosition();
            });
            _dropMenu.Items.Add("隐藏快捷按钮（可在面板重新开启）", null, delegate { _onHideDock(); });

            _trackTimer = new System.Windows.Forms.Timer();
            _trackTimer.Interval = 90;
            _trackTimer.Tick += delegate { UpdateDockPosition(); };
            _trackTimer.Start();
        }

        public void SetConfig(bool enabled, int offsetX, int offsetY)
        {
            _enabled = enabled;
            if (!_dragging)
            {
                _offsetX = offsetX;
                _offsetY = offsetY;
            }
            if (!_enabled && this.Visible) this.Hide();
            else UpdateDockPosition();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_MOUSEACTIVATE)
            {
                m.Result = new IntPtr(NativeMethods.MA_NOACTIVATE);
                return;
            }
            base.WndProc(ref m);
        }

        private static bool IsAntigravityWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero || !NativeMethods.IsWindowVisible(hWnd) || NativeMethods.IsIconic(hWnd))
                return false;
            int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
            if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0)
                return false;
            uint pid = 0;
            NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
            if (pid == 0) return false;
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    return p.ProcessName.IndexOf("antigravity", StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }

        private Point ComputeBaseAnchor(Rectangle r)
        {
            // Stable anchor directly below the left side of Antigravity's chat composer
            int baseX = r.Left + (int)(r.Width * 0.34);
            int baseY = r.Bottom - this.Height - 10;
            return new Point(baseX, baseY);
        }

        private void UpdateDockPosition()
        {
            if (_dragging) return;

            if (!_enabled)
            {
                if (this.Visible) this.Hide();
                return;
            }

            IntPtr fg = NativeMethods.GetForegroundWindow();
            bool keepVisible = false;
            IntPtr target = IntPtr.Zero;

            if (IsAntigravityWindow(fg))
            {
                target = fg;
                _lastTargetHwnd = fg;
                keepVisible = true;
            }
            else if ((_menuOpen || fg == this.Handle) && IsAntigravityWindow(_lastTargetHwnd))
            {
                target = _lastTargetHwnd;
                keepVisible = true;
            }

            if (!keepVisible || target == IntPtr.Zero)
            {
                if (this.Visible) this.Hide();
                return;
            }

            NativeMethods.RECT nr;
            if (NativeMethods.DwmGetWindowAttribute(target, NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS, out nr, Marshal.SizeOf(typeof(NativeMethods.RECT))) != 0)
            {
                NativeMethods.GetWindowRect(target, out nr);
            }

            Rectangle r = new Rectangle(nr.Left, nr.Top, nr.Right - nr.Left, nr.Bottom - nr.Top);
            // Only anchor to the main Antigravity window, never small popups/dropdowns
            if (r.Width < 600 || r.Height < 400)
            {
                return;
            }
            _lastMainRect = r;

            Point anchor = ComputeBaseAnchor(r);
            int nx = Math.Max(r.Left + 8, Math.Min(r.Right - this.Width - 8, anchor.X + _offsetX));
            int ny = Math.Max(r.Top + 40, Math.Min(r.Bottom - this.Height - 4, anchor.Y + _offsetY));

            if (this.Left != nx || this.Top != ny)
            {
                this.Location = new Point(nx, ny);
            }
            if (!this.Visible)
            {
                this.Show();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right)
            {
                if (_menuOpen) { _dropMenu.Close(); return; }
                if ((DateTime.UtcNow - _menuClosedAt).TotalMilliseconds < 250) return;
                _dropMenu.Show(this, new Point(0, -_dropMenu.PreferredSize.Height - 4));
                return;
            }
            if (e.Button != MouseButtons.Left) return;

            if (_gripRect.Contains(e.Location))
            {
                if (_menuOpen) _dropMenu.Close();
                _dragging = true;
                _dragStartScreen = Cursor.Position;
                _dragStartLoc = this.Location;
                return;
            }
            if (_dropRect.Contains(e.Location))
            {
                if (_menuOpen)
                {
                    _dropMenu.Close();
                    return;
                }
                // Clicking ▾ while menu is open dismisses the menu right before MouseDown arrives;
                // ignore immediate re-open within 260ms so clicking ▾ toggles open/close cleanly.
                if ((DateTime.UtcNow - _menuClosedAt).TotalMilliseconds < 260)
                {
                    return;
                }
                _dropMenu.Show(this, new Point(0, -_dropMenu.PreferredSize.Height - 4));
                return;
            }
            if (_capRect.Contains(e.Location))
            {
                if (_menuOpen) { _dropMenu.Close(); return; }
                if ((DateTime.UtcNow - _menuClosedAt).TotalMilliseconds < 220) return;
                _onTriggerCapture(0, false, _getHideWindow());
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                Point cur = Cursor.Position;
                int nx = _dragStartLoc.X + (cur.X - _dragStartScreen.X);
                int ny = _dragStartLoc.Y + (cur.Y - _dragStartScreen.Y);
                if (!_lastMainRect.IsEmpty)
                {
                    nx = Math.Max(_lastMainRect.Left + 8, Math.Min(_lastMainRect.Right - this.Width - 8, nx));
                    ny = Math.Max(_lastMainRect.Top + 40, Math.Min(_lastMainRect.Bottom - this.Height - 4, ny));
                }
                this.Location = new Point(nx, ny);
                return;
            }

            int nextHover = 0;
            if (_gripRect.Contains(e.Location)) { nextHover = 1; this.Cursor = Cursors.SizeAll; }
            else if (_capRect.Contains(e.Location)) { nextHover = 2; this.Cursor = Cursors.Hand; }
            else if (_dropRect.Contains(e.Location)) { nextHover = 3; this.Cursor = Cursors.Hand; }
            else { this.Cursor = Cursors.Default; }

            if (nextHover != _hoverZone)
            {
                _hoverZone = nextHover;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                if (!_lastMainRect.IsEmpty)
                {
                    Point anchor = ComputeBaseAnchor(_lastMainRect);
                    _offsetX = this.Left - anchor.X;
                    _offsetY = this.Top - anchor.Y;
                    _onOffsetChanged(_offsetX, _offsetY);
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverZone != 0)
            {
                _hoverZone = 0;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle full = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath bgPath = Renderer.CreateRoundedRect(full, 8))
            using (Brush bg = new SolidBrush(Color.FromArgb(245, 28, 32, 41)))
            using (Pen bd = new Pen(Color.FromArgb(65, 255, 255, 255), 1f))
            {
                g.FillPath(bg, bgPath);
                g.DrawPath(bd, bgPath);
            }

            if (_hoverZone == 2)
            {
                using (GraphicsPath hp = Renderer.CreateRoundedRect(_capRect, 5))
                using (Brush hb = new SolidBrush(Color.FromArgb(42, 30, 167, 255)))
                {
                    g.FillPath(hb, hp);
                }
            }
            else if (_hoverZone == 3)
            {
                using (GraphicsPath hp = Renderer.CreateRoundedRect(_dropRect, 5))
                using (Brush hb = new SolidBrush(Color.FromArgb(42, 255, 255, 255)))
                {
                    g.FillPath(hb, hp);
                }
            }

            // 6-dot drag grip
            using (Brush dot = new SolidBrush(_hoverZone == 1 ? Color.FromArgb(200, 220, 240) : Color.FromArgb(95, 115, 140)))
            {
                for (int r = 0; r < 3; r++)
                {
                    g.FillEllipse(dot, 7, 9 + r * 5, 2, 2);
                    g.FillEllipse(dot, 12, 9 + r * 5, 2, 2);
                }
            }

            // Crisp QQ-style scissors icon
            using (Pen sc = new Pen(Color.FromArgb(30, 167, 255), 1.6f))
            {
                sc.StartCap = LineCap.Round;
                sc.EndCap = LineCap.Round;
                g.DrawEllipse(sc, 24, 9, 5, 5);
                g.DrawEllipse(sc, 24, 16, 5, 5);
                g.DrawLine(sc, 28, 12, 38, 19);
                g.DrawLine(sc, 28, 18, 38, 11);
            }

            // Label
            using (Font f = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush fg = new SolidBrush(Color.FromArgb(234, 240, 248)))
            {
                g.DrawString("截图", f, fg, 43, 7);
            }

            // Divider
            using (Pen sep = new Pen(Color.FromArgb(48, 255, 255, 255), 1f))
            {
                g.DrawLine(sep, 85, 7, 85, this.Height - 8);
            }

            // Dropdown chevron
            using (Pen ch = new Pen(Color.FromArgb(190, 205, 224), 1.6f))
            {
                ch.StartCap = LineCap.Round;
                ch.EndCap = LineCap.Round;
                g.DrawLine(ch, 95, 13, 99, 17);
                g.DrawLine(ch, 99, 17, 103, 13);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _trackTimer != null)
            {
                _trackTimer.Stop();
                _trackTimer.Dispose();
            }
            if (disposing && _dropMenu != null) _dropMenu.Dispose();
            base.Dispose(disposing);
        }
    }

    class HotkeyDaemonForm : Form
    {
        private const int HOTKEY_ID = 0x4147;
        private readonly string _outputDir;
        private readonly string _configPath;
        private readonly NotifyIcon _trayIcon;
        private readonly System.Windows.Forms.Timer _watchTimer;
        private string _currentHotkey = "Ctrl+Alt+A";
        private bool _hideWindow = false;
        private bool _autoPaste = true;
        private bool _showComposerButton = true;
        private int _dockOffsetX = 0;
        private int _dockOffsetY = 0;
        private DateTime _lastConfigWrite = DateTime.MinValue;
        private bool _isCapturing = false;
        private Icon _generatedIcon;
        private ToolStripMenuItem _hideToggleItem;
        private ToolStripMenuItem _pasteToggleItem;
        private ToolStripMenuItem _dockToggleItem;
        private ComposerDockForm _dockForm;

        public HotkeyDaemonForm(string outputDir, string configPath, string initialHotkey)
        {
            _outputDir = outputDir;
            _configPath = configPath;
            if (!string.IsNullOrEmpty(initialHotkey)) _currentHotkey = initialHotkey;

            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 0;
            this.Size = new Size(1, 1);

            _generatedIcon = CreateTrayIcon();
            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _generatedIcon;
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += delegate { TriggerCapture(0, false, _hideWindow); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("立即区域截图", null, delegate { TriggerCapture(0, false, _hideWindow); });
            menu.Items.Add("隐藏反重力窗口截图", null, delegate { TriggerCapture(0, false, true); });
            menu.Items.Add("延时 3 秒截图", null, delegate { TriggerCapture(3000, false, _hideWindow); });
            menu.Items.Add("全屏截图", null, delegate { TriggerCapture(0, true, _hideWindow); });
            menu.Items.Add(new ToolStripSeparator());

            _pasteToggleItem = new ToolStripMenuItem("截完自动粘贴到输入框（不发送）");
            _pasteToggleItem.CheckOnClick = true;
            _pasteToggleItem.Checked = _autoPaste;
            _pasteToggleItem.Click += delegate
            {
                _autoPaste = _pasteToggleItem.Checked;
                PersistSettings();
            };
            menu.Items.Add(_pasteToggleItem);

            _hideToggleItem = new ToolStripMenuItem("截图时默认隐藏反重力窗口");
            _hideToggleItem.CheckOnClick = true;
            _hideToggleItem.Click += delegate
            {
                _hideWindow = _hideToggleItem.Checked;
                PersistSettings();
            };
            menu.Items.Add(_hideToggleItem);

            _dockToggleItem = new ToolStripMenuItem("在反重力对话框下侧显示截图按钮");
            _dockToggleItem.CheckOnClick = true;
            _dockToggleItem.Checked = _showComposerButton;
            _dockToggleItem.Click += delegate
            {
                _showComposerButton = _dockToggleItem.Checked;
                if (_dockForm != null) _dockForm.SetConfig(_showComposerButton, _dockOffsetX, _dockOffsetY);
                PersistSettings();
            };
            menu.Items.Add(_dockToggleItem);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("打开截图目录", null, delegate
            {
                if (!Directory.Exists(_outputDir)) Directory.CreateDirectory(_outputDir);
                Process.Start("explorer.exe", _outputDir);
            });
            menu.Items.Add("退出反重力截图守护", null, delegate
            {
                _trayIcon.Visible = false;
                Application.Exit();
            });
            _trayIcon.ContextMenuStrip = menu;

            _watchTimer = new System.Windows.Forms.Timer();
            _watchTimer.Interval = 1200;
            _watchTimer.Tick += delegate { ReloadConfigIfNeeded(); };
            _watchTimer.Start();
        }

        private Icon CreateTrayIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath bg = Renderer.CreateRoundedRect(new Rectangle(2, 2, 28, 28), 7))
                using (Brush br = new LinearGradientBrush(new Rectangle(0, 0, 32, 32), Color.FromArgb(30, 167, 255), Color.FromArgb(72, 98, 255), 45f))
                {
                    g.FillPath(br, bg);
                }
                using (Pen p = new Pen(Color.White, 2.5f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    g.DrawRectangle(p, 8, 9, 16, 12);
                    g.DrawEllipse(p, 13, 12, 6, 6);
                }
                IntPtr hIcon = bmp.GetHicon();
                Icon icon = (Icon)Icon.FromHandle(hIcon).Clone();
                NativeMethods.DestroyIcon(hIcon);
                return icon;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ReloadConfigIfNeeded();
            ApplyHotkey(_currentHotkey);
            _dockForm = new ComposerDockForm(
                _dockOffsetX,
                _dockOffsetY,
                _showComposerButton,
                delegate(int ox, int oy)
                {
                    _dockOffsetX = ox;
                    _dockOffsetY = oy;
                    PersistSettings();
                },
                delegate(int delayMs, bool fullscreen, bool hideWin) { TriggerCapture(delayMs, fullscreen, hideWin); },
                delegate { return _hideWindow; },
                delegate(bool v)
                {
                    _hideWindow = v;
                    if (_hideToggleItem != null) _hideToggleItem.Checked = v;
                    PersistSettings();
                },
                delegate { return _autoPaste; },
                delegate(bool v)
                {
                    _autoPaste = v;
                    if (_pasteToggleItem != null) _pasteToggleItem.Checked = v;
                    PersistSettings();
                },
                delegate
                {
                    _showComposerButton = false;
                    if (_dockToggleItem != null) _dockToggleItem.Checked = false;
                    if (_dockForm != null) _dockForm.SetConfig(false, _dockOffsetX, _dockOffsetY);
                    PersistSettings();
                });
        }

        private void PersistSettings()
        {
            if (string.IsNullOrEmpty(_configPath)) return;
            try
            {
                string dir = Path.GetDirectoryName(_configPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string json = string.Format(
                    "{{\n  \"hotkey\": \"{0}\",\n  \"autoStartDaemon\": true,\n  \"hideWindow\": {1},\n  \"autoPaste\": {2},\n  \"showComposerButton\": {3},\n  \"dockOffsetX\": {4},\n  \"dockOffsetY\": {5}\n}}",
                    JsonUtil.Escape(_currentHotkey),
                    _hideWindow ? "true" : "false",
                    _autoPaste ? "true" : "false",
                    _showComposerButton ? "true" : "false",
                    _dockOffsetX,
                    _dockOffsetY);
                File.WriteAllText(_configPath, json, Encoding.UTF8);
                _lastConfigWrite = File.GetLastWriteTimeUtc(_configPath);
            }
            catch { }
        }

        private void ReloadConfigIfNeeded()
        {
            if (string.IsNullOrEmpty(_configPath) || !File.Exists(_configPath)) return;
            try
            {
                DateTime wt = File.GetLastWriteTimeUtc(_configPath);
                if (wt == _lastConfigWrite) return;
                _lastConfigWrite = wt;
                string txt = File.ReadAllText(_configPath, Encoding.UTF8);
                string hk = JsonUtil.ReadSimpleStringField(txt, "hotkey", _currentHotkey);
                _hideWindow = JsonUtil.ReadSimpleBoolField(txt, "hideWindow", _hideWindow);
                _autoPaste = JsonUtil.ReadSimpleBoolField(txt, "autoPaste", _autoPaste);
                _showComposerButton = JsonUtil.ReadSimpleBoolField(txt, "showComposerButton", _showComposerButton);
                _dockOffsetX = JsonUtil.ReadSimpleIntField(txt, "dockOffsetX", _dockOffsetX);
                _dockOffsetY = JsonUtil.ReadSimpleIntField(txt, "dockOffsetY", _dockOffsetY);
                if (_hideToggleItem != null) _hideToggleItem.Checked = _hideWindow;
                if (_pasteToggleItem != null) _pasteToggleItem.Checked = _autoPaste;
                if (_dockToggleItem != null) _dockToggleItem.Checked = _showComposerButton;
                if (_dockForm != null) _dockForm.SetConfig(_showComposerButton, _dockOffsetX, _dockOffsetY);
                if (!string.IsNullOrEmpty(hk) && hk != _currentHotkey)
                {
                    _currentHotkey = hk;
                    ApplyHotkey(_currentHotkey);
                }
            }
            catch { }
        }

        private bool ApplyHotkey(string spec)
        {
            NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_ID);
            uint mods;
            uint vk;
            if (!ParseHotkey(spec, out mods, out vk))
            {
                _trayIcon.Text = "反重力截图 (快捷键格式无效)";
                return false;
            }
            bool ok = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_ID, mods | NativeMethods.MOD_NOREPEAT, vk);
            string tip = ok
                ? ("反重力截图助手 (" + spec + ")")
                : ("反重力截图助手 (" + spec + " 被占用)");
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            _trayIcon.Text = tip;
            return ok;
        }

        private static bool ParseHotkey(string spec, out uint mods, out uint vk)
        {
            mods = 0;
            vk = 0;
            if (string.IsNullOrEmpty(spec)) return false;
            string[] parts = spec.Split('+');
            for (int i = 0; i < parts.Length; i++)
            {
                string t = parts[i].Trim().ToUpperInvariant();
                if (t == "CTRL" || t == "CONTROL") mods |= NativeMethods.MOD_CONTROL;
                else if (t == "ALT") mods |= NativeMethods.MOD_ALT;
                else if (t == "SHIFT") mods |= NativeMethods.MOD_SHIFT;
                else if (t == "WIN" || t == "META") mods |= NativeMethods.MOD_WIN;
                else
                {
                    Keys k;
                    if (t.Length == 1 && t[0] >= 'A' && t[0] <= 'Z')
                    {
                        vk = (uint)t[0];
                    }
                    else if (t.Length == 1 && t[0] >= '0' && t[0] <= '9')
                    {
                        vk = (uint)t[0];
                    }
                    else if (Enum.TryParse<Keys>(t, true, out k))
                    {
                        vk = (uint)k;
                    }
                }
            }
            return vk != 0;
        }

        private void TriggerCapture(int delayMs, bool fullscreen, bool hideWindow)
        {
            if (_isCapturing) return;
            _isCapturing = true;
            if (_dockForm != null && _dockForm.Visible)
            {
                try { _dockForm.Hide(); } catch { }
            }
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    Thread.Sleep(50);
                    string modeArg = fullscreen ? "--fullscreen" : "--capture";
                    string delayArg = delayMs > 0 ? (" --delay " + delayMs) : "";
                    string hideArg = hideWindow ? " --hide-window" : "";
                    string pasteArg = _autoPaste ? " --auto-paste" : "";
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = Application.ExecutablePath;
                    psi.Arguments = string.Format("{0}{1}{2}{3} --output \"{4}\"", modeArg, delayArg, hideArg, pasteArg, _outputDir);
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    using (Process p = Process.Start(psi))
                    {
                        if (p != null) p.WaitForExit();
                    }
                }
                catch { }
                finally
                {
                    _isCapturing = false;
                }
            });
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                TriggerCapture(0, false, _hideWindow);
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_ID);
            if (_dockForm != null)
            {
                _dockForm.Close();
                _dockForm.Dispose();
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
            if (_generatedIcon != null) _generatedIcon.Dispose();
            base.OnFormClosing(e);
        }
    }

    static class Program
    {
        private static Mutex _daemonMutex;

        [STAThread]
        static void Main(string[] args)
        {
            NativeMethods.EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string mode = "capture";
            string outputDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".gemini", "config", "plugins", "agy-screenshot", "captures");
            string pinPath = null;
            string copyPath = null;
            string configPath = null;
            string hotkey = "Ctrl+Alt+A";
            int delayMs = 0;
            bool hideWindow = false;
            bool autoPaste = false;
            int? pinX = null;
            int? pinY = null;

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "--capture") mode = "capture";
                else if (a == "--fullscreen") mode = "fullscreen";
                else if (a == "--daemon") mode = "daemon";
                else if (a == "--hide-window") hideWindow = true;
                else if (a == "--auto-paste") autoPaste = true;
                else if (a == "--test-find-input") mode = "test-find-input";
                else if (a == "--paste-file" && i + 1 < args.Length) { mode = "paste-file"; copyPath = args[++i]; }
                else if (a == "--pin" && i + 1 < args.Length) { mode = "pin"; pinPath = args[++i]; }
                else if (a == "--copy" && i + 1 < args.Length) { mode = "copy"; copyPath = args[++i]; }
                else if (a == "--output" && i + 1 < args.Length) { outputDir = args[++i]; }
                else if (a == "--config" && i + 1 < args.Length) { configPath = args[++i]; }
                else if (a == "--hotkey" && i + 1 < args.Length) { hotkey = args[++i]; }
                else if (a == "--delay" && i + 1 < args.Length) { int.TryParse(args[++i], out delayMs); }
                else if (a == "--x" && i + 1 < args.Length) { int v; if (int.TryParse(args[++i], out v)) pinX = v; }
                else if (a == "--y" && i + 1 < args.Length) { int v; if (int.TryParse(args[++i], out v)) pinY = v; }
            }

            if (mode == "test-find-input")
            {
                IntPtr agy = FindVisibleAntigravityWindow();
                if (agy == IntPtr.Zero)
                {
                    Console.WriteLine("{\"found\":false,\"reason\":\"no_antigravity_window\"}");
                    return;
                }
                Rectangle r;
                AutomationElement el = FindAntigravityInputElement(agy, out r);
                if (el != null)
                {
                    Console.WriteLine(string.Format(
                        "{{\"found\":true,\"name\":\"{0}\",\"x\":{1},\"y\":{2},\"w\":{3},\"h\":{4}}}",
                        JsonUtil.Escape(el.Current.Name), r.X, r.Y, r.Width, r.Height));
                }
                else
                {
                    Console.WriteLine("{\"found\":false,\"reason\":\"no_input_element\"}");
                }
                return;
            }

            if (mode == "copy" || mode == "paste-file")
            {
                if (!string.IsNullOrEmpty(copyPath) && File.Exists(copyPath))
                {
                    using (Image img = Image.FromFile(copyPath))
                    using (Bitmap bmp = new Bitmap(img))
                    {
                        CopyImageToClipboard(bmp);
                    }
                    bool pasted = false;
                    if (mode == "paste-file")
                    {
                        pasted = PasteClipboardToAntigravity();
                    }
                    Console.WriteLine(string.Format("{{\"status\":\"ok\",\"copiedToClipboard\":true,\"pastedToInput\":{0}}}", pasted ? "true" : "false"));
                }
                else
                {
                    Console.WriteLine("{\"status\":\"error\",\"message\":\"file not found\"}");
                }
                return;
            }

            if (mode == "pin")
            {
                if (!string.IsNullOrEmpty(pinPath) && File.Exists(pinPath))
                {
                    Application.Run(new PinForm(pinPath, pinX, pinY));
                }
                return;
            }

            if (mode == "daemon")
            {
                bool createdNew;
                _daemonMutex = new Mutex(true, "Local\\AgyScreenshotDaemonMutex_v1", out createdNew);
                if (!createdNew)
                {
                    Console.WriteLine("{\"status\":\"already_running\"}");
                    return;
                }
                Application.Run(new HotkeyDaemonForm(outputDir, configPath, hotkey));
                GC.KeepAlive(_daemonMutex);
                return;
            }

            if (delayMs > 0)
            {
                Thread.Sleep(delayMs);
            }

            CaptureResult res = (mode == "fullscreen")
                ? RunFullscreenCapture(outputDir, hideWindow)
                : RunInteractiveCapture(outputDir, hideWindow);

            if (autoPaste && res != null && res.Status == "ok" && res.CopiedToClipboard && res.Action != "pinned")
            {
                PasteClipboardToAntigravity(hideWindow);
            }

            PrintResult(res);
        }

        public static IntPtr FindVisibleAntigravityWindow()
        {
            IntPtr fg = NativeMethods.GetForegroundWindow();
            if (IsAntigravityHwnd(fg)) return fg;
            IntPtr found = IntPtr.Zero;
            NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (IsAntigravityHwnd(hWnd))
                {
                    found = hWnd;
                    return false;
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        private static bool IsAntigravityHwnd(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero || !NativeMethods.IsWindowVisible(hWnd) || NativeMethods.IsIconic(hWnd))
                return false;
            int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
            if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0)
                return false;
            NativeMethods.RECT r;
            if (NativeMethods.GetWindowRect(hWnd, out r))
            {
                if ((r.Right - r.Left) < 400 || (r.Bottom - r.Top) < 300)
                    return false;
            }
            uint pid = 0;
            NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
            if (pid == 0) return false;
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    return p.ProcessName.IndexOf("antigravity", StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }

        public static bool ForceActivateWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return false;
            if (NativeMethods.IsIconic(hWnd))
                NativeMethods.ShowWindow(hWnd, NativeMethods.SW_RESTORE);
            else if (!NativeMethods.IsWindowVisible(hWnd))
                NativeMethods.ShowWindow(hWnd, NativeMethods.IsZoomed(hWnd) ? NativeMethods.SW_SHOWMAXIMIZED : NativeMethods.SW_SHOW);

            if (NativeMethods.GetForegroundWindow() == hWnd) return true;

            IntPtr fg = NativeMethods.GetForegroundWindow();
            uint dummy;
            uint fgThread = (fg != IntPtr.Zero) ? NativeMethods.GetWindowThreadProcessId(fg, out dummy) : 0;
            uint curThread = NativeMethods.GetCurrentThreadId();
            uint targetThread = NativeMethods.GetWindowThreadProcessId(hWnd, out dummy);

            bool attachedFg = false;
            bool attachedTarget = false;
            try
            {
                if (fgThread != 0 && fgThread != curThread)
                    attachedFg = NativeMethods.AttachThreadInput(curThread, fgThread, true);
                if (targetThread != 0 && targetThread != curThread && targetThread != fgThread)
                    attachedTarget = NativeMethods.AttachThreadInput(curThread, targetThread, true);

                NativeMethods.BringWindowToTop(hWnd);
                NativeMethods.SetForegroundWindow(hWnd);
                NativeMethods.SetActiveWindow(hWnd);
            }
            finally
            {
                if (attachedTarget) NativeMethods.AttachThreadInput(curThread, targetThread, false);
                if (attachedFg) NativeMethods.AttachThreadInput(curThread, fgThread, false);
            }

            if (NativeMethods.GetForegroundWindow() != hWnd)
            {
                NativeMethods.SetWindowPos(hWnd, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE);
                NativeMethods.SetWindowPos(hWnd, NativeMethods.HWND_NOTOPMOST, 0, 0, 0, 0, NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE);
                NativeMethods.SwitchToThisWindow(hWnd, true);
                NativeMethods.SetForegroundWindow(hWnd);
            }
            return NativeMethods.GetForegroundWindow() == hWnd;
        }

        public static bool CopyImageToClipboard(Bitmap bmp)
        {
            if (bmp == null) return false;
            try
            {
                // Pure standard CF_BITMAP / CF_DIB (100% kernel-persisted & compatible with Electron/Chromium)
                // Avoid managed MemoryStream under "PNG" format which can cause Chromium PNG decode mismatch
                Clipboard.SetImage(bmp);
                return true;
            }
            catch { return false; }
        }

        public static AutomationElement FindAntigravityInputElement(IntPtr agyHwnd, out Rectangle bounds)
        {
            bounds = Rectangle.Empty;
            if (agyHwnd == IntPtr.Zero) return null;

            NativeMethods.RECT winRaw;
            if (NativeMethods.DwmGetWindowAttribute(agyHwnd, NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS, out winRaw, Marshal.SizeOf(typeof(NativeMethods.RECT))) != 0)
            {
                NativeMethods.GetWindowRect(agyHwnd, out winRaw);
            }
            Rectangle winRect = new Rectangle(winRaw.Left, winRaw.Top, winRaw.Right - winRaw.Left, winRaw.Bottom - winRaw.Top);

            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    AutomationElement root = AutomationElement.FromHandle(agyHwnd);
                    if (root == null) return null;

                    // ONLY match real keyboard-focusable ComboBox or Edit controls (NEVER Text nodes in chat messages!)
                    Condition typeCond = new OrCondition(
                        new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.ComboBox),
                        new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit));
                    Condition focusCond = new AndCondition(
                        typeCond,
                        new PropertyCondition(AutomationElement.IsKeyboardFocusableProperty, true));

                    AutomationElementCollection matches = root.FindAll(TreeScope.Descendants, focusCond);
                    AutomationElement bestNamed = null;
                    Rectangle bestNamedRect = Rectangle.Empty;
                    AutomationElement bestFallback = null;
                    Rectangle bestFallbackRect = Rectangle.Empty;
                    double bestFallbackBottom = -1;

                    for (int i = 0; i < matches.Count; i++)
                    {
                        try
                        {
                            AutomationElement cand = matches[i];
                            if (cand.Current.IsOffscreen) continue;
                            System.Windows.Rect cr = cand.Current.BoundingRectangle;
                            if (cr.IsEmpty || cr.Width < 80 || cr.Height < 18) continue;

                            Rectangle r = new Rectangle((int)cr.X, (int)cr.Y, (int)cr.Width, (int)cr.Height);
                            // Must actually be visible INSIDE the Antigravity window bounds (reject scrolled-out Y=-4933 nodes!)
                            Rectangle inter = Rectangle.Intersect(r, winRect);
                            if (inter.Width < 60 || inter.Height < 14) continue;

                            string name = cand.Current.Name ?? "";
                            bool isExactName =
                                string.Equals(name, "Message input", StringComparison.OrdinalIgnoreCase) ||
                                name.IndexOf("消息输入", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                name.IndexOf("输入消息", StringComparison.OrdinalIgnoreCase) >= 0;

                            if (isExactName)
                            {
                                if (bestNamed == null || r.Bottom > bestNamedRect.Bottom)
                                {
                                    bestNamed = cand;
                                    bestNamedRect = r;
                                }
                                continue;
                            }

                            if (r.Width >= 160 && r.Y >= winRect.Y + (int)(winRect.Height * 0.45))
                            {
                                if (r.Bottom > bestFallbackBottom)
                                {
                                    bestFallbackBottom = r.Bottom;
                                    bestFallback = cand;
                                    bestFallbackRect = r;
                                }
                            }
                        }
                        catch { }
                    }

                    if (bestNamed != null)
                    {
                        bounds = bestNamedRect;
                        return bestNamed;
                    }
                    if (bestFallback != null)
                    {
                        bounds = bestFallbackRect;
                        return bestFallback;
                    }
                }
                catch { }

                if (attempt == 0) Thread.Sleep(120);
            }
            return null;
        }

        private static void SendCtrlV()
        {
            // Release any lingering modifier keys first (e.g. Alt from Ctrl+Alt+A)
            if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_MENU) & 0x8000) != 0)
                NativeMethods.keybd_event(NativeMethods.VK_MENU, 0, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);
            if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_SHIFT) & 0x8000) != 0)
                NativeMethods.keybd_event(NativeMethods.VK_SHIFT, 0, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);
            if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_CONTROL) & 0x8000) != 0)
                NativeMethods.keybd_event(NativeMethods.VK_CONTROL, 0, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);

            ushort scanCtrl = (ushort)NativeMethods.MapVirtualKey(NativeMethods.VK_CONTROL, 0);
            ushort scanV = (ushort)NativeMethods.MapVirtualKey(NativeMethods.VK_V, 0);

            NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[4];
            inputs[0].type = NativeMethods.INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = NativeMethods.VK_CONTROL;
            inputs[0].U.ki.wScan = scanCtrl;
            inputs[0].U.ki.dwFlags = 0;

            inputs[1].type = NativeMethods.INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = NativeMethods.VK_V;
            inputs[1].U.ki.wScan = scanV;
            inputs[1].U.ki.dwFlags = 0;

            inputs[2].type = NativeMethods.INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = NativeMethods.VK_V;
            inputs[2].U.ki.wScan = scanV;
            inputs[2].U.ki.dwFlags = NativeMethods.KEYEVENTF_KEYUP;

            inputs[3].type = NativeMethods.INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = NativeMethods.VK_CONTROL;
            inputs[3].U.ki.wScan = scanCtrl;
            inputs[3].U.ki.dwFlags = NativeMethods.KEYEVENTF_KEYUP;

            uint sent = NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(NativeMethods.INPUT)));
            if (sent == 0)
            {
                NativeMethods.keybd_event(NativeMethods.VK_CONTROL, (byte)scanCtrl, 0, UIntPtr.Zero);
                NativeMethods.keybd_event(NativeMethods.VK_V, (byte)scanV, 0, UIntPtr.Zero);
                NativeMethods.keybd_event(NativeMethods.VK_V, (byte)scanV, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);
                NativeMethods.keybd_event(NativeMethods.VK_CONTROL, (byte)scanCtrl, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);
            }
        }

        private static bool PasteClipboardToAntigravity()
        {
            return PasteClipboardToAntigravity(false);
        }

        public static void WaitForUserInputRelease(int maxWaitMs)
        {
            int waited = 0;
            while (waited < maxWaitMs)
            {
                bool lbtn = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0;
                bool ret = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RETURN) & 0x8000) != 0;
                bool alt = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_MENU) & 0x8000) != 0;
                if (!lbtn && !ret && !alt) break;
                Thread.Sleep(25);
                waited += 25;
            }
        }

        private static bool PasteClipboardToAntigravity(bool wasHidden)
        {
            try
            {
                WaitForUserInputRelease(400);
                IntPtr agy = FindVisibleAntigravityWindow();
                if (agy == IntPtr.Zero) return false;

                // Reliably bring Antigravity to top & foreground even when non-maximized or behind other apps
                for (int a = 0; a < 3; a++)
                {
                    if (ForceActivateWindow(agy)) break;
                    Thread.Sleep(90);
                }

                // Allow Electron to settle focus (and resume compositor if returning from SW_HIDE)
                Thread.Sleep(wasHidden ? 420 : 200);

                // Query fresh window bounds & Message input rect AFTER activation
                NativeMethods.RECT winRectRaw;
                if (NativeMethods.DwmGetWindowAttribute(agy, NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS, out winRectRaw, Marshal.SizeOf(typeof(NativeMethods.RECT))) != 0)
                {
                    NativeMethods.GetWindowRect(agy, out winRectRaw);
                }
                Rectangle winRect = new Rectangle(winRectRaw.Left, winRectRaw.Top, winRectRaw.Right - winRectRaw.Left, winRectRaw.Bottom - winRectRaw.Top);

                Rectangle inputRect = Rectangle.Empty;
                AutomationElement inputEl = null;
                int tries = wasHidden ? 3 : 2;
                for (int t = 0; t < tries; t++)
                {
                    inputEl = FindAntigravityInputElement(agy, out inputRect);
                    if (inputEl != null && !inputRect.IsEmpty && inputRect.Width > 60 && inputRect.Height > 16)
                        break;
                    Thread.Sleep(180);
                }

                // Re-verify foreground right before clicking so we never click another window
                if (NativeMethods.GetForegroundWindow() != agy)
                {
                    ForceActivateWindow(agy);
                    Thread.Sleep(100);
                }

                if (inputEl != null && !inputRect.IsEmpty && inputRect.Width > 60 && inputRect.Height > 16)
                {
                    try { inputEl.SetFocus(); } catch { }
                    Rectangle safeClickArea = Rectangle.Intersect(inputRect, Rectangle.Inflate(winRect, -4, -4));
                    if (safeClickArea.Width > 20 && safeClickArea.Height > 10)
                    {
                        Point origCursor = Cursor.Position;
                        int clickX = safeClickArea.Left + Math.Min(60, safeClickArea.Width / 3);
                        int clickY = safeClickArea.Top + safeClickArea.Height / 2;
                        NativeMethods.SetCursorPos(clickX, clickY);
                        Thread.Sleep(35);
                        NativeMethods.mouse_event(NativeMethods.MOUSEEVENTF_LEFTDOWN | NativeMethods.MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
                        Thread.Sleep(90);
                        NativeMethods.SetCursorPos(origCursor.X, origCursor.Y);
                        Thread.Sleep(70);
                    }
                }

                // Send Ctrl+V ONLY (never Enter, so image stays in composer waiting for user)
                SendCtrlV();
                // Wait briefly so Chromium finishes async clipboard read before process exits
                Thread.Sleep(340);
                return true;
            }
            catch { return false; }
        }

        private struct HiddenWindowInfo
        {
            public IntPtr Hwnd;
            public bool WasMaximized;
        }

        private static List<HiddenWindowInfo> HideTargetWindows(out IntPtr prevForeground)
        {
            prevForeground = NativeMethods.GetForegroundWindow();
            List<HiddenWindowInfo> hidden = new List<HiddenWindowInfo>();
            int myPid = Process.GetCurrentProcess().Id;

            // 1. Prefer hiding all visible top-level Antigravity windows (skipping tool windows)
            NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (!NativeMethods.IsWindowVisible(hWnd) || NativeMethods.IsIconic(hWnd)) return true;
                int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
                if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0) return true;
                uint pid = 0;
                NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
                if (pid == 0 || (int)pid == myPid) return true;
                try
                {
                    using (Process proc = Process.GetProcessById((int)pid))
                    {
                        if (proc.ProcessName.IndexOf("antigravity", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            hidden.Add(new HiddenWindowInfo
                            {
                                Hwnd = hWnd,
                                WasMaximized = NativeMethods.IsZoomed(hWnd)
                            });
                        }
                    }
                }
                catch { }
                return true;
            }, IntPtr.Zero);

            // 2. Fallback: if no visible Antigravity window was found, hide the current foreground window
            if (hidden.Count == 0 && prevForeground != IntPtr.Zero && NativeMethods.IsWindowVisible(prevForeground))
            {
                StringBuilder cls = new StringBuilder(64);
                NativeMethods.GetClassName(prevForeground, cls, cls.Capacity);
                string clsName = cls.ToString();
                if (clsName != "Progman" && clsName != "WorkerW" && clsName != "Shell_TrayWnd" && clsName != "Shell_SecondaryTrayWnd")
                {
                    hidden.Add(new HiddenWindowInfo
                    {
                        Hwnd = prevForeground,
                        WasMaximized = NativeMethods.IsZoomed(prevForeground)
                    });
                }
            }

            for (int i = 0; i < hidden.Count; i++)
            {
                NativeMethods.ShowWindow(hidden[i].Hwnd, NativeMethods.SW_HIDE);
            }
            if (hidden.Count > 0)
            {
                // Allow DWM compositor to cleanly repaint underlying windows before screen capture
                Thread.Sleep(240);
            }
            return hidden;
        }

        private static void RestoreHiddenWindows(List<HiddenWindowInfo> hidden, bool activateIfWasForeground, IntPtr prevForeground)
        {
            if (hidden == null || hidden.Count == 0) return;
            bool wasForeground = false;
            for (int i = 0; i < hidden.Count; i++)
            {
                if (hidden[i].Hwnd == prevForeground) wasForeground = true;
            }
            for (int i = 0; i < hidden.Count; i++)
            {
                int cmd = hidden[i].WasMaximized ? NativeMethods.SW_SHOWMAXIMIZED : NativeMethods.SW_SHOW;
                NativeMethods.ShowWindow(hidden[i].Hwnd, cmd);
            }
            if (activateIfWasForeground)
            {
                IntPtr target = (prevForeground != IntPtr.Zero && wasForeground) ? prevForeground : hidden[0].Hwnd;
                ForceActivateWindow(target);
            }
        }

        private static List<Rectangle> CollectVisibleWindowRects(Rectangle virtBounds)
        {
            List<Rectangle> rects = new List<Rectangle>();
            NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (!NativeMethods.IsWindowVisible(hWnd) || NativeMethods.IsIconic(hWnd)) return true;

                int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
                if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0) return true;

                int cloaked = 0;
                if (NativeMethods.DwmGetWindowAttribute(hWnd, NativeMethods.DWMWA_CLOAKED, out cloaked, Marshal.SizeOf(typeof(int))) == 0 && cloaked != 0)
                    return true;

                StringBuilder cls = new StringBuilder(64);
                NativeMethods.GetClassName(hWnd, cls, cls.Capacity);
                string clsName = cls.ToString();
                if (clsName == "Progman" || clsName == "WorkerW" || clsName == "Windows.UI.Core.CoreWindow")
                    return true;

                NativeMethods.RECT r;
                if (NativeMethods.DwmGetWindowAttribute(hWnd, NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(NativeMethods.RECT))) != 0)
                {
                    NativeMethods.GetWindowRect(hWnd, out r);
                }

                Rectangle rect = new Rectangle(
                    r.Left - virtBounds.X,
                    r.Top - virtBounds.Y,
                    r.Right - r.Left,
                    r.Bottom - r.Top);
                rect = Rectangle.Intersect(rect, new Rectangle(0, 0, virtBounds.Width, virtBounds.Height));
                if (rect.Width >= 24 && rect.Height >= 24)
                {
                    rects.Add(rect);
                }
                return true;
            }, IntPtr.Zero);
            return rects;
        }

        public static CaptureResult RunFullscreenCapture(string outputDir, bool hideWindow)
        {
            IntPtr prevFg = IntPtr.Zero;
            List<HiddenWindowInfo> hidden = hideWindow ? HideTargetWindows(out prevFg) : null;
            try
            {
                Rectangle virt = SystemInformation.VirtualScreen;
                using (Bitmap bmp = new Bitmap(virt.Width, virt.Height, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(virt.X, virt.Y, 0, 0, virt.Size, CopyPixelOperation.SourceCopy);
                    }

                    RestoreHiddenWindows(hidden, true, prevFg);
                    hidden = null;

                    bool copied = CopyImageToClipboard(bmp);

                    if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);
                    string fileName = "cap_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
                    string path = Path.Combine(outputDir, fileName);
                    bmp.Save(path, ImageFormat.Png);
                    SaveThumbnail(bmp, outputDir, fileName);

                    return new CaptureResult
                    {
                        Status = "ok",
                        Action = "captured",
                        Path = path,
                        Width = bmp.Width,
                        Height = bmp.Height,
                        CopiedToClipboard = copied
                    };
                }
            }
            finally
            {
                RestoreHiddenWindows(hidden, true, prevFg);
            }
        }

        public static CaptureResult RunInteractiveCapture(string outputDir, bool hideWindow)
        {
            IntPtr prevFg = IntPtr.Zero;
            List<HiddenWindowInfo> hidden = hideWindow ? HideTargetWindows(out prevFg) : null;
            try
            {
                Rectangle virt = SystemInformation.VirtualScreen;
                List<Rectangle> windows = CollectVisibleWindowRects(virt);

                using (Bitmap screenBmp = new Bitmap(virt.Width, virt.Height, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(screenBmp))
                    {
                        g.CopyFromScreen(virt.X, virt.Y, 0, 0, virt.Size, CopyPixelOperation.SourceCopy);
                    }

                    // Do NOT call SW_SHOWNOACTIVATE while maximized (that un-maximizes Electron windows!).
                    // Restore cleanly with SW_SHOWMAXIMIZED / SW_SHOW right after overlay closes in finally.
                    using (ScreenshotOverlayForm form = new ScreenshotOverlayForm(screenBmp, virt, windows, outputDir, null))
                    {
                        Application.Run(form);
                        return form.Result;
                    }
                }
            }
            finally
            {
                if (hidden != null && hidden.Count > 0)
                {
                    RestoreHiddenWindows(hidden, true, prevFg);
                }
            }
        }

        public static void SaveThumbnail(Bitmap src, string outputDir, string pngFileName)
        {
            try
            {
                string thumbDir = Path.Combine(outputDir, ".thumbs");
                if (!Directory.Exists(thumbDir)) Directory.CreateDirectory(thumbDir);
                int maxSide = 360;
                double ratio = Math.Min(1.0, Math.Min((double)maxSide / src.Width, (double)maxSide / src.Height));
                int tw = Math.Max(1, (int)Math.Round(src.Width * ratio));
                int th = Math.Max(1, (int)Math.Round(src.Height * ratio));
                using (Bitmap thumb = new Bitmap(tw, th, PixelFormat.Format24bppRgb))
                {
                    using (Graphics g = Graphics.FromImage(thumb))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.DrawImage(src, 0, 0, tw, th);
                    }
                    string thumbName = Path.ChangeExtension(pngFileName, ".jpg");
                    thumb.Save(Path.Combine(thumbDir, thumbName), ImageFormat.Jpeg);
                }
            }
            catch { }
        }

        private static void PrintResult(CaptureResult r)
        {
            if (r == null || r.Status != "ok")
            {
                Console.WriteLine("{\"status\":\"cancelled\"}");
                return;
            }
            string json = string.Format(
                "{{\"status\":\"ok\",\"action\":\"{0}\",\"path\":\"{1}\",\"width\":{2},\"height\":{3},\"copiedToClipboard\":{4},\"timestamp\":\"{5}\"}}",
                JsonUtil.Escape(r.Action),
                JsonUtil.Escape(r.Path),
                r.Width,
                r.Height,
                r.CopiedToClipboard ? "true" : "false",
                DateTime.Now.ToString("o"));
            Console.WriteLine(json);
        }
    }
}
