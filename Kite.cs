using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Kite
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // build.bat bu modu cagirir: logoyu cizip Kite.ico uretir, sonra exe'ye gomulur.
            if (args.Length > 0 && args[0] == "--make-icon")
            {
                try { GenerateIcon(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Kite.ico")); }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        // Cok cozunurluklu .ico uretir (paneldeki logoyla ayni cizim).
        static void GenerateIcon(string path)
        {
            int[] sizes = { 256, 64, 48, 32, 16 };

            var master = new Bitmap(256, 256, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(master))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var rect = new Rectangle(8, 8, 240, 240);
                using (var p = Ui.Rounded(rect, 52))
                using (var bg = new LinearGradientBrush(rect, Color.FromArgb(42, 54, 78), Color.FromArgb(20, 26, 36), LinearGradientMode.ForwardDiagonal))
                    g.FillPath(bg, p);
                Ui.DrawKite(g, new RectangleF(44, 30, 168, 168));
            }

            var pngs = new List<byte[]>();
            foreach (var s in sizes)
            {
                using (var bm = new Bitmap(s, s, PixelFormat.Format32bppArgb))
                using (var g = Graphics.FromImage(bm))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);
                    g.DrawImage(master, new Rectangle(0, 0, s, s));
                    using (var ms = new MemoryStream())
                    {
                        bm.Save(ms, ImageFormat.Png);
                        pngs.Add(ms.ToArray());
                    }
                }
            }

            using (var fs = File.Create(path))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write((ushort)0);            // reserved
                bw.Write((ushort)1);            // type = icon
                bw.Write((ushort)sizes.Length); // adet
                int offset = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++)
                {
                    int s = sizes[i];
                    bw.Write((byte)(s >= 256 ? 0 : s)); // genislik
                    bw.Write((byte)(s >= 256 ? 0 : s)); // yukseklik
                    bw.Write((byte)0);                  // renk paleti
                    bw.Write((byte)0);                  // reserved
                    bw.Write((ushort)1);                // planes
                    bw.Write((ushort)32);               // bpp
                    bw.Write((uint)pngs[i].Length);     // veri boyutu
                    bw.Write((uint)offset);             // veri konumu
                    offset += pngs[i].Length;
                }
                for (int i = 0; i < pngs.Count; i++) bw.Write(pngs[i]);
            }
            master.Dispose();
        }
    }

    // Ortak cizim / yardimci fonksiyonlar
    static class Ui
    {
        public static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color Lighten(Color c, int amt)
        {
            return Color.FromArgb(c.A,
                Math.Min(255, c.R + amt),
                Math.Min(255, c.G + amt),
                Math.Min(255, c.B + amt));
        }

        // 100x100 normalize edilmis ucurtma cizimi
        public static void DrawKite(Graphics g, RectangleF area)
        {
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(area.X, area.Y);
            g.ScaleTransform(area.Width / 100f, area.Height / 100f);

            PointF T = new PointF(50, 6), L = new PointF(15, 41), R = new PointF(85, 41), B = new PointF(50, 84);

            // kuyruk
            using (var tail = new GraphicsPath())
            using (var tailPen = new Pen(Color.FromArgb(255, 176, 59), 3.2f))
            {
                tailPen.StartCap = LineCap.Round; tailPen.EndCap = LineCap.Round;
                tail.AddBezier(B, new PointF(60, 90), new PointF(42, 94), new PointF(62, 100));
                g.DrawPath(tailPen, tail);
            }
            DrawBow(g, new PointF(55, 90), 5f, Color.FromArgb(255, 138, 30));
            DrawBow(g, new PointF(50, 96), 4.3f, Color.FromArgb(255, 138, 30));

            // govde dolgusu
            using (var body = new GraphicsPath())
            {
                body.AddPolygon(new PointF[] { T, R, B, L });
                using (var lg = new LinearGradientBrush(new PointF(0, 4), new PointF(0, 86),
                        Color.FromArgb(125, 222, 255), Color.FromArgb(28, 118, 214)))
                    g.FillPath(lg, body);

                using (var cross = new Pen(Color.FromArgb(235, 255, 255, 255), 1.6f))
                {
                    g.DrawLine(cross, T, B);
                    g.DrawLine(cross, L, R);
                }
                using (var outline = new Pen(Color.White, 2.4f))
                {
                    outline.LineJoin = LineJoin.Round;
                    g.DrawPath(outline, body);
                }
            }
            g.Restore(state);
        }

        static void DrawBow(Graphics g, PointF c, float r, Color col)
        {
            var pts = new PointF[] {
                new PointF(c.X, c.Y - r), new PointF(c.X + r, c.Y),
                new PointF(c.X, c.Y + r), new PointF(c.X - r, c.Y) };
            using (var b = new SolidBrush(col)) g.FillPolygon(b, pts);
        }
    }

    // Yuvarlatilmis kosesi olan kart paneli
    public class Card : Panel
    {
        public int Radius = 12;
        public Card()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using (var p = Ui.Rounded(ClientRectangle, Radius)) Region = new Region(p);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var b = new SolidBrush(BackColor)) e.Graphics.FillRectangle(b, ClientRectangle);
        }
    }

    // Yuvarlatilmis, hover'da parlayan buton
    public class PillButton : Button
    {
        public Color Accent = Color.FromArgb(47, 191, 113);
        private bool _hover;
        public PillButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
        }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using (var p = Ui.Rounded(ClientRectangle, 13)) Region = new Region(p);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var c = _hover ? Ui.Lighten(Accent, 20) : Accent;
            using (var b = new SolidBrush(c)) g.FillRectangle(b, ClientRectangle);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class MainForm : Form
    {
        // ---- renk paleti ----
        static readonly Color BG = Color.FromArgb(24, 28, 36);
        static readonly Color CARD = Color.FromArgb(34, 40, 52);
        static readonly Color INPUTBG = Color.FromArgb(44, 51, 64);
        static readonly Color ACCENT = Color.FromArgb(111, 208, 255);
        static readonly Color GREEN = Color.FromArgb(47, 191, 113);
        static readonly Color RED = Color.FromArgb(229, 84, 75);
        static readonly Color TXT = Color.FromArgb(230, 233, 239);
        static readonly Color MUTED = Color.FromArgb(140, 150, 165);

        // ---- Win32 hook sabitleri ----
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;
        private const uint LLKHF_INJECTED = 0x10;
        private const int VK_F8 = 0x77;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private LowLevelKeyboardProc _proc;
        private IntPtr _hookID = IntPtr.Zero;

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo;
        }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        // ---- SendInput interop ----
        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT { public uint type; public InputUnion U; }
        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT { public uint uMsg; public ushort wParamL; public ushort wParamH; }

        private const uint INPUT_MOUSE = 0;
        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_SCANCODE = 0x0008;
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        // ---- Durum ----
        private volatile bool _enabled = false;
        private int _triggerVk = 0x43; // C
        private int _sendVk = 0x41;    // A
        private bool _suppressTrigger = false;
        private bool _scanMode = false;
        private int _mode = 0;         // 0=Tek, 1=Basili tut, 2=Ac/Kapa
        private int _delayMs = 10;
        private bool _triggerHeld = false;
        private bool _toggleActive = false;

        // ---- UI ----
        private Card statusCard;
        private ComboBox cmbTrigger, cmbSend, cmbMode;
        private NumericUpDown numInterval, numDelay;
        private CheckBox chkSuppress, chkScan;
        private PillButton btnToggle;
        private System.Windows.Forms.Timer repeatTimer;
        private readonly Font fHeader = new Font("Segoe UI", 19f, FontStyle.Bold);
        private readonly Font fSub = new Font("Segoe UI", 9.5f);
        private readonly Font fStatus = new Font("Segoe UI", 11.5f, FontStyle.Bold);

        public MainForm()
        {
            BuildUi();
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { }
            _proc = HookCallback;
            _hookID = SetHook(_proc);
        }

        private void BuildUi()
        {
            Text = "Kite";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(382, 492);
            BackColor = BG;
            Font = new Font("Segoe UI", 9.5f);
            ForeColor = TXT;

            // ---- Header (gradient + logo + baslik) ----
            var header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(382, 84);
            header.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = header.ClientRectangle;
                using (var bg = new LinearGradientBrush(r, Color.FromArgb(42, 54, 78), Color.FromArgb(26, 32, 44), LinearGradientMode.Horizontal))
                    g.FillRectangle(bg, r);
                Ui.DrawKite(g, new RectangleF(20, 16, 52, 52));
                TextRenderer.DrawText(g, "KITE", fHeader, new Point(86, 14), ACCENT);
                TextRenderer.DrawText(g, "Makro Paneli", fSub, new Point(89, 50), MUTED);
                using (var pen = new Pen(Color.FromArgb(58, 68, 86))) g.DrawLine(pen, 0, r.Height - 1, r.Width, r.Height - 1);
            };
            Controls.Add(header);

            // ---- Durum karti ----
            statusCard = new Card();
            statusCard.Location = new Point(18, 98);
            statusCard.Size = new Size(346, 46);
            statusCard.BackColor = CARD;
            statusCard.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var col = _enabled ? GREEN : RED;
                using (var glow = new SolidBrush(Color.FromArgb(60, col)))
                    g.FillEllipse(glow, 14, 14, 18, 18);
                using (var b = new SolidBrush(col)) g.FillEllipse(b, 17, 17, 12, 12);
                TextRenderer.DrawText(g, _enabled ? "AKTİF" : "PASİF", fStatus, new Point(40, 13), _enabled ? GREEN : Color.FromArgb(222, 120, 115));
                TextRenderer.DrawText(g, "F8 ile aç / kapat", fSub, new Point(statusCard.Width - 128, 15), MUTED);
            };
            Controls.Add(statusCard);

            // ---- Ayarlar ----
            int y = 162, step = 36;
            AddLabel("Tetik tuşu", y);
            cmbTrigger = AddCombo(y); FillKeys(cmbTrigger, "C");
            cmbTrigger.SelectedIndexChanged += (s, e) => { var k = cmbTrigger.SelectedItem as KeyItem; if (k != null) _triggerVk = k.Vk; };

            y += step;
            AddLabel("Gönderilecek tuş", y);
            cmbSend = AddCombo(y); FillKeys(cmbSend, "A");
            cmbSend.SelectedIndexChanged += (s, e) => { var k = cmbSend.SelectedItem as KeyItem; if (k != null) _sendVk = k.Vk; };

            y += step;
            AddLabel("Mod", y);
            cmbMode = AddCombo(y);
            cmbMode.Items.AddRange(new object[] { "Tek (bir kez)", "Basılı tutunca tekrar", "Aç / Kapa" });
            cmbMode.SelectedIndex = 0;
            cmbMode.SelectedIndexChanged += (s, e) => { _mode = cmbMode.SelectedIndex; };

            y += step;
            AddLabel("Tekrar aralığı (ms)", y);
            numInterval = AddNum(y, 10, 2000, 50);
            numInterval.ValueChanged += (s, e) => { repeatTimer.Interval = (int)numInterval.Value; };

            y += step;
            AddLabel("A → tık gecikmesi (ms)", y);
            numDelay = AddNum(y, 0, 500, 10);
            numDelay.ValueChanged += (s, e) => { _delayMs = (int)numDelay.Value; };

            y += step + 6;
            chkSuppress = AddCheck("Tetik tuşunu yut (uygulamaya gitmesin)", y);
            chkSuppress.CheckedChanged += (s, e) => { _suppressTrigger = chkSuppress.Checked; };

            y += 28;
            chkScan = AddCheck("Oyun modu (scan-code gönder)", y);
            chkScan.CheckedChanged += (s, e) => { _scanMode = chkScan.Checked; };

            // ---- Buton ----
            btnToggle = new PillButton();
            btnToggle.Size = new Size(346, 46);
            btnToggle.Location = new Point(18, y + 38);
            btnToggle.Text = "BAŞLAT   ·   F8";
            btnToggle.ForeColor = Color.White;
            btnToggle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            btnToggle.Accent = GREEN;
            btnToggle.Click += (s, e) => SetEnabled(!_enabled);
            Controls.Add(btnToggle);

            repeatTimer = new System.Windows.Forms.Timer();
            repeatTimer.Interval = 50;
            repeatTimer.Tick += (s, e) => QueueFire();

            FormClosing += (s, e) => { if (_hookID != IntPtr.Zero) UnhookWindowsHookEx(_hookID); };
        }

        private void AddLabel(string text, int y)
        {
            var l = new Label();
            l.Text = text; l.AutoSize = true;
            l.Location = new Point(20, y + 4);
            l.BackColor = BG; l.ForeColor = TXT;
            Controls.Add(l);
        }

        private ComboBox AddCombo(int y)
        {
            var c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.FlatStyle = FlatStyle.Flat;
            c.Size = new Size(162, 24);
            c.Location = new Point(202, y);
            c.BackColor = INPUTBG; c.ForeColor = TXT;
            Controls.Add(c);
            return c;
        }

        private NumericUpDown AddNum(int y, int min, int max, int val)
        {
            var n = new NumericUpDown();
            n.Minimum = min; n.Maximum = max; n.Value = val;
            n.Size = new Size(162, 24);
            n.Location = new Point(202, y);
            n.BorderStyle = BorderStyle.FixedSingle;
            n.BackColor = INPUTBG; n.ForeColor = TXT;
            Controls.Add(n);
            return n;
        }

        private CheckBox AddCheck(string text, int y)
        {
            var c = new CheckBox();
            c.Text = text; c.AutoSize = true;
            c.Location = new Point(20, y);
            c.BackColor = BG; c.ForeColor = TXT;
            Controls.Add(c);
            return c;
        }

        private void FillKeys(ComboBox c, string defaultName)
        {
            var items = new List<KeyItem>();
            for (int i = 0; i < 26; i++) items.Add(new KeyItem(((char)('A' + i)).ToString(), 0x41 + i));
            for (int i = 0; i < 10; i++) items.Add(new KeyItem(i.ToString(), 0x30 + i));
            for (int i = 0; i < 12; i++) items.Add(new KeyItem("F" + (i + 1), 0x70 + i));
            items.Add(new KeyItem("Space", 0x20));
            items.Add(new KeyItem("Shift", 0x10));
            items.Add(new KeyItem("Ctrl", 0x11));
            items.Add(new KeyItem("Alt", 0x12));
            items.Add(new KeyItem("Tab", 0x09));
            foreach (var it in items) c.Items.Add(it);
            for (int i = 0; i < items.Count; i++)
                if (items[i].Name == defaultName) { c.SelectedIndex = i; break; }
        }

        // ---- Etkinlestirme ----
        private void SetEnabled(bool on)
        {
            _enabled = on;
            _toggleActive = false;
            repeatTimer.Stop();
            if (on)
            {
                btnToggle.Text = "DURDUR   ·   F8";
                btnToggle.Accent = RED;
            }
            else
            {
                btnToggle.Text = "BAŞLAT   ·   F8";
                btnToggle.Accent = GREEN;
            }
            btnToggle.Invalidate();
            statusCard.Invalidate();
        }

        // ---- Klavye hook ----
        private IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (var curModule = System.Diagnostics.Process.GetCurrentProcess().MainModule)
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                var data = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                bool injected = (data.flags & LLKHF_INJECTED) != 0;
                if (!injected)
                {
                    int msg = wParam.ToInt32();
                    bool isDown = (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN);
                    bool isUp = (msg == WM_KEYUP || msg == WM_SYSKEYUP);
                    int vk = (int)data.vkCode;

                    if (vk == VK_F8 && isDown)
                    {
                        BeginInvoke(new Action(() => SetEnabled(!_enabled)));
                    }
                    else if (vk == _triggerVk)
                    {
                        if (isDown) OnTriggerDown();
                        else if (isUp) OnTriggerUp();
                        if (_enabled && _suppressTrigger) return (IntPtr)1; // tusu yut
                    }
                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        private void OnTriggerDown()
        {
            if (_triggerHeld) return; // otomatik tekrari yoksay
            _triggerHeld = true;
            if (!_enabled) return;

            if (_mode == 0) QueueFire();
            else if (_mode == 1)
            {
                QueueFire();
                BeginInvoke(new Action(() => { repeatTimer.Interval = (int)numInterval.Value; repeatTimer.Start(); }));
            }
            else if (_mode == 2)
            {
                _toggleActive = !_toggleActive;
                if (_toggleActive)
                    BeginInvoke(new Action(() => { repeatTimer.Interval = (int)numInterval.Value; repeatTimer.Start(); }));
                else
                    BeginInvoke(new Action(() => repeatTimer.Stop()));
            }
        }

        private void OnTriggerUp()
        {
            _triggerHeld = false;
            if (_mode == 1) BeginInvoke(new Action(() => repeatTimer.Stop()));
        }

        // ---- Tetikleme: tus + sol tik ----
        private void QueueFire() { ThreadPool.QueueUserWorkItem(delegate { Fire(); }); }

        private void Fire()
        {
            SendKey(_sendVk, false);
            SendKey(_sendVk, true);
            int d = _delayMs;
            if (d > 0) Thread.Sleep(d);
            SendMouseLeft();
        }

        private void SendKey(int vk, bool keyUp)
        {
            var inp = new INPUT();
            inp.type = INPUT_KEYBOARD;
            inp.U.ki = new KEYBDINPUT();
            uint flags = 0;
            if (_scanMode)
            {
                inp.U.ki.wVk = 0;
                inp.U.ki.wScan = (ushort)MapVirtualKey((uint)vk, 0);
                flags |= KEYEVENTF_SCANCODE;
            }
            else
            {
                inp.U.ki.wVk = (ushort)vk;
                inp.U.ki.wScan = (ushort)MapVirtualKey((uint)vk, 0);
            }
            if (keyUp) flags |= KEYEVENTF_KEYUP;
            inp.U.ki.dwFlags = flags;
            SendInput(1, new INPUT[] { inp }, Marshal.SizeOf(typeof(INPUT)));
        }

        private void SendMouseLeft()
        {
            var down = new INPUT(); down.type = INPUT_MOUSE; down.U.mi = new MOUSEINPUT(); down.U.mi.dwFlags = MOUSEEVENTF_LEFTDOWN;
            var up = new INPUT(); up.type = INPUT_MOUSE; up.U.mi = new MOUSEINPUT(); up.U.mi.dwFlags = MOUSEEVENTF_LEFTUP;
            SendInput(2, new INPUT[] { down, up }, Marshal.SizeOf(typeof(INPUT)));
        }
    }

    public class KeyItem
    {
        public string Name; public int Vk;
        public KeyItem(string name, int vk) { Name = name; Vk = vk; }
        public override string ToString() { return Name; }
    }
}
