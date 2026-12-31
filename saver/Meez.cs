// Desktop par rehne wali chhoti ghari: apna waqt aur doosre shehar ka. /widget
// Is mein WebView2 nahi chalta; tasveer minute mein sirf ek dafa banti hai
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging; using System.Drawing.Text;
using System.Globalization; using System.IO; using System.Runtime.InteropServices; using System.Text; using System.Windows.Forms;

// Settings aur ghari ke darmiyan: pasand ki file, chalana, band karna
static class Meez {
  const string Title = "Clockvista desktop clock", RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run", RunName = "Clockvista desktop clock";
  static readonly string Cfg = Path.Combine(Program.Root, "meez.txt"), Spots = Path.Combine(Program.Root, "meez-jagah.txt");
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  public const int Again = 0x8001, Quit = 0x8002;

  // Windows apne naam rakhta hai. Vancouver 2026 se sara saal UTC-7 hai
  static readonly Dictionary<string, string> Win = new Dictionary<string, string> {
    {"Pacific/Honolulu","Hawaiian"},{"America/Anchorage","Alaskan"},{"America/Los_Angeles","Pacific"},{"America/Vancouver","US Mountain"},{"America/Denver","Mountain"},{"America/Phoenix","US Mountain"},{"America/Mexico_City","Central Standard Time (Mexico)"},{"America/Chicago","Central"},{"America/New_York","Eastern"},{"America/Toronto","Eastern"},{"America/Bogota","SA Pacific"},{"America/Lima","SA Pacific"},{"America/Caracas","Venezuela"},{"America/Santiago","Pacific SA"},{"America/Argentina/Buenos_Aires","Argentina"},{"America/Sao_Paulo","E. South America"},
    {"Europe/London","GMT"},{"Europe/Dublin","GMT"},{"Europe/Lisbon","GMT"},{"Europe/Madrid","Romance"},{"Europe/Paris","Romance"},{"Europe/Berlin","W. Europe"},{"Europe/Rome","W. Europe"},{"Europe/Amsterdam","W. Europe"},{"Europe/Stockholm","W. Europe"},{"Europe/Athens","GTB"},{"Europe/Istanbul","Turkey"},{"Europe/Moscow","Russian"},{"Africa/Lagos","W. Central Africa"},{"Africa/Cairo","Egypt"},{"Africa/Johannesburg","South Africa"},{"Africa/Nairobi","E. Africa"},
    {"Asia/Riyadh","Arab"},{"Asia/Dubai","Arabian"},{"Asia/Tehran","Iran"},{"Asia/Kabul","Afghanistan"},{"Asia/Karachi","Pakistan"},{"Asia/Kolkata","India"},{"Asia/Dhaka","Bangladesh"},{"Asia/Bangkok","SE Asia"},{"Asia/Jakarta","SE Asia"},{"Asia/Singapore","Singapore"},{"Asia/Manila","Singapore"},{"Asia/Hong_Kong","China"},{"Asia/Shanghai","China"},{"Asia/Seoul","Korea"},{"Asia/Tokyo","Tokyo"},{"Australia/Perth","W. Australia"},{"Australia/Sydney","AUS Eastern"},{"Pacific/Auckland","New Zealand"} };
  public static TimeZoneInfo Zone(string z) { string w = Win[z]; return TimeZoneInfo.FindSystemTimeZoneById(w.Contains("Time") ? w : w + " Standard Time"); }

  // 0: "" | dono | alag | ek, 1: "1" har app ke upar, "0" sirf desktop par, 2: safhe ki zaban, 3: 12/24, 4: yahan ka naam, 5: doosra shehar, 6: us ka naam, 7: waqt ka farq 1/0 (1.2.4 se)
  public static string[] Read() { try { var p = File.ReadAllText(Cfg, Encoding.UTF8).Split('|'); if (p.Length == 7) p = new List<string>(p) { "1" }.ToArray(); if (p.Length == 8 && Win.ContainsKey(p[5])) return p; } catch { } return new[] { "", "1", "en", "12", "", "Europe/London", "London", "1" }; }
  static void Write(string[] p) { Directory.CreateDirectory(Program.Root); File.WriteAllText(Cfg, string.Join("|", p), Encoding.UTF8); }
  public static string Json() { var p = Read(); return "{\"d\":\"" + p[0] + "\",\"dt\":" + (p[1] == "1" ? "true" : "false") + ",\"db\":" + (Boot() ? "true" : "false") + "}"; }
  static bool Boot() { using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && k.GetValue(RunName) != null; }
  static void Boot(bool on) {
    if (on == Boot()) return;
    using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKey)) if (on) k.SetValue(RunName, "\"" + Icon.Exe + "\" /widget"); else k.DeleteValue(RunName, false);
  }
  static bool Tell(int m) { var h = FindWindow(null, Title); return h != IntPtr.Zero && PostMessage(h, m, IntPtr.Zero, IntPtr.Zero); }
  static void Start() { Process.Start(new ProcessStartInfo(Icon.Exe, "/widget") { UseShellExecute = false }); }

  // settings ne mehfooz kiya
  public static void Save(string[] p, bool boot) {
    if (p.Length != 8 || !Win.ContainsKey(p[5])) throw new ArgumentException("Unknown city.");
    Write(p); bool on = p[0] != ""; if (on) Icon.Copy(); Boot(on && boot); if (!Tell(Again) && on) Start();
  }
  // ghari ke apne menu se
  public static void Front(bool on) { var p = Read(); p[1] = on ? "1" : "0"; Write(p); }
  public static void Off() { var p = Read(); p[0] = ""; Write(p); Boot(false); }
  // naya version aaye to chalti ghari ruk kar naye se chale
  public static bool Pause() { if (!Tell(Quit)) return false; for (int i = 0; i < 30 && FindWindow(null, Title) != IntPtr.Zero; i++) System.Threading.Thread.Sleep(100); System.Threading.Thread.Sleep(200); return true; }
  public static void Resume() { Start(); }

  public static Dictionary<string, string> Spot() { var d = new Dictionary<string, string>(); try { foreach (var l in File.ReadAllLines(Spots)) { int i = l.IndexOf('='); if (i > 0) d[l.Substring(0, i)] = l.Substring(i + 1); } } catch { } return d; }
  public static void Spot(string k, string v) { var d = Spot(); d[k] = v; try { Directory.CreateDirectory(Program.Root); File.WriteAllLines(Spots, System.Linq.Enumerable.Select(d, x => x.Key + "=" + x.Value)); } catch (Exception q) { Program.Err(q); } }

  public static void Go() {
    bool first; using (var x = new System.Threading.Mutex(true, "Clockvista-meez", out first)) { if (!first || Read()[0] == "") return; using (var h = new Hub(Title)) Application.Run(); GC.KeepAlive(x); }
  }
}

// Chhupi khirki: minute ginti hai aur settings ki baat sunti hai
class Hub : Form {
  readonly Timer beat = new Timer(), look = new Timer(); readonly List<Tile> tiles = new List<Tile>(); int looks; IntPtr hook; readonly Seen seen;
  delegate void Seen(IntPtr k, uint e, IntPtr h, int o, int c, uint t, uint ms);
  [DllImport("user32.dll")] static extern IntPtr SetWinEventHook(uint a, uint z, IntPtr mod, Seen f, uint pid, uint tid, uint flags); [DllImport("user32.dll")] static extern bool UnhookWinEvent(IntPtr k);
  public Hub(string title) { Text = title; ShowInTaskbar = false; var h = Handle; beat.Tick += (s, e) => Beat();
    // "sirf desktop par": Win+D desktop ko sab se upar le aata hai; samne wali khirki badle to do dafa dekho ke ghari us ke peeche to nahi chhupi
    seen = (k, e, w, o, c, t, ms) => { looks = 2; look.Stop(); look.Interval = 120; look.Start(); };
    look.Tick += (s, e) => { foreach (var t in tiles) t.Settle(); if (--looks > 0) look.Interval = 500; else look.Stop(); }; Build(); }
  void Build() {
    if (hook != IntPtr.Zero) { UnhookWinEvent(hook); hook = IntPtr.Zero; } look.Stop(); foreach (var t in tiles) t.Close(); tiles.Clear(); var p = Meez.Read(); if (p[0] == "") { Application.Exit(); return; }
    var here = new Face { Name = p[4] }; var far = new Face { Name = p[6], Zone = Meez.Zone(p[5]) };
    if (p[0] == "dono") tiles.Add(new Tile(this, "dono", 0, p, here, far));
    else if (p[0] == "alag") { tiles.Add(new Tile(this, "yahan", 0, p, here)); tiles.Add(new Tile(this, "wahan", 1, p, far)); }
    else tiles.Add(new Tile(this, "wahan", 0, p, far));
    foreach (var t in tiles) t.Show(); if (p[1] != "1") { hook = SetWinEventHook(3, 3, IntPtr.Zero, seen, 0, 0, 0); seen(hook, 3, IntPtr.Zero, 0, 0, 0, 0); } Beat();
  }
  public void Rebuild() { BeginInvoke((Action)Build); }
  void Beat() { beat.Stop(); foreach (var t in tiles) t.Draw(); var n = DateTime.Now; beat.Interval = Math.Max(50, 60000 - n.Second * 1000 - n.Millisecond + 30); beat.Start(); }
  protected override void WndProc(ref Message m) {
    base.WndProc(ref m);
    if (m.Msg == Meez.Again) Build(); else if (m.Msg == Meez.Quit) Application.Exit();
    // waqt badla, PC neend se jaga, ya screen lagi/nikli
    else if (m.Msg == 0x1E || m.Msg == 0x218) { TimeZoneInfo.ClearCachedData(); if (beat.Enabled) Beat(); }
    else if (m.Msg == 0x7E) foreach (var t in tiles) t.Place();
  }
}

class Face { public string Name; public TimeZoneInfo Zone; }

class Tile : Form {
  [StructLayout(LayoutKind.Sequential)] struct PT { public int X, Y; public PT(int x, int y) { X = x; Y = y; } }
  [StructLayout(LayoutKind.Sequential, Pack = 1)] struct BLEND { public byte Op, Flags, Alpha, Format; }
  [DllImport("user32.dll", SetLastError = true)] static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref PT at, ref PT size, IntPtr src, ref PT from, int key, ref BLEND b, int f);
  [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h); [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr d);
  [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr d); [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr d);
  [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr d, IntPtr o); [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
  [DllImport("user32.dll")] static extern bool ReleaseCapture(); [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr h); [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint f); [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint c);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h); [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr p, IntPtr a, string c, string t);
  readonly bool low; bool up;
  readonly Hub hub; readonly string key; readonly int nth; readonly Face[] faces; readonly bool h24; readonly string[] cfg; float dpi = 1; Point at; Size size;
  static readonly string[] Sizes = { "0.8", "1", "1.35" };
  public Tile(Hub h, string k, int n, string[] c, params Face[] f) {
    hub = h; key = k; nth = n; cfg = c; faces = f; h24 = c[3] == "24"; Text = "Clockvista " + k; FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None; low = c[1] != "1"; TopMost = !low; Cursor = Cursors.SizeAll;
    MouseDown += (s, e) => { if (e.Button != MouseButtons.Left) return; ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); };
    MouseUp += (s, e) => { if (e.Button == MouseButtons.Right) Menu_(); };
  }
  // sirf desktop par: sab khirkiyon ke peeche; desktop khud upar aa jaye (Win+D) to us ke upar
  bool Covered() { for (var w = GetWindow(Handle, 3); w != IntPtr.Zero; w = GetWindow(w, 3)) if (IsWindowVisible(w) && FindWindowEx(w, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero) return true; return false; }
  // desktop ke theek upar wali jagah
  IntPtr Spot_() {
    foreach (var c in new[] { "Progman", "WorkerW" }) for (var w = FindWindowEx(IntPtr.Zero, IntPtr.Zero, c, null); w != IntPtr.Zero; w = FindWindowEx(IntPtr.Zero, w, c, null))
      if (IsWindowVisible(w) && FindWindowEx(w, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero) { var p = GetWindow(w, 3); return p == Handle ? GetWindow(p, 3) : p; }
    return (IntPtr)1;
  }
  void Level(bool top) { up = top; SetWindowPos(Handle, top ? (IntPtr)(-1) : (IntPtr)(-2), 0, 0, 0, 0, 0x13); if (!top) SetWindowPos(Handle, (IntPtr)1, 0, 0, 0, 0, 0x13); }
  public void Settle() { if (!low || !IsHandleCreated) return; Level(false); if (Covered()) Level(true); }
  protected override bool ShowWithoutActivation { get { return true; } }
  // alag tehon wali, taskbar se bahar, likhte waqt focus na le
  protected override CreateParams CreateParams { get { var c = base.CreateParams; c.ExStyle |= 0x80000 | 0x80 | 0x8000000; return c; } }
  float Scale_ { get { string s; float f; return Meez.Spot().TryGetValue("size", out s) && float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f) && f > .3f && f < 4 ? f : 1; } }
  protected override void OnLoad(EventArgs e) { base.OnLoad(e); Place(); }

  // yaad rakhi jagah; screen nikal gayi ho to jo mojood hai us ke andar
  public void Place() {
    string s; int x, y; var w = Screen.PrimaryScreen.WorkingArea; dpi = Math.Max(1, GetDpiForWindow(Handle) / 96f); Measure();
    var g = (int)(18 * dpi); at = new Point(w.Right - size.Width - g, w.Bottom - size.Height - g - nth * (size.Height + g / 2));
    if (Meez.Spot().TryGetValue(key, out s)) { var q = s.Split(','); if (q.Length == 2 && int.TryParse(q[0], out x) && int.TryParse(q[1], out y)) at = new Point(x, y); }
    var a = Screen.FromRectangle(new Rectangle(at, size)).WorkingArea; at = new Point(Math.Max(a.Left, Math.Min(at.X, a.Right - size.Width)), Math.Max(a.Top, Math.Min(at.Y, a.Bottom - size.Height)));
    Draw();
  }
  bool Diff { get { return cfg[7] == "1" && faces[faces.Length - 1].Zone != null; } }
  void Measure() { float k = dpi * Scale_; size = new Size((int)(faces.Length * 158 * k), (int)((Diff ? 116 : 92) * k)); }

  public void Draw() {
    if (!IsHandleCreated || size.IsEmpty) return; float k = dpi * Scale_; var utc = DateTime.UtcNow; var en = CultureInfo.InvariantCulture;
    using (var b = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb)) {
      using (var g = Graphics.FromImage(b)) using (var box = Round(new RectangleF(.5f, .5f, size.Width - 1, size.Height - 1), 12 * k))
      using (var back = new SolidBrush(Color.FromArgb(250, 21, 23, 26))) using (var line = new Pen(Color.FromArgb(38, 255, 255, 255)))
      using (var white = new SolidBrush(Color.FromArgb(245, 244, 240))) using (var grey = new SolidBrush(Color.FromArgb(176, 182, 187))) using (var gold = new SolidBrush(Color.FromArgb(242, 181, 68)))
      using (var small = new Font("Bahnschrift", 12.5f * k, GraphicsUnit.Pixel)) using (var big = new Font("Bahnschrift", 36 * k, GraphicsUnit.Pixel)) using (var fmt = new StringFormat(StringFormat.GenericTypographic) { FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter }) {
        g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAlias; g.FillPath(back, box); g.DrawPath(line, box);
        for (int i = 0; i < faces.Length; i++) {
          var f = faces[i]; float x = (16 + i * 158) * k, w = 134 * k; var t = f.Zone == null ? utc.ToLocalTime() : TimeZoneInfo.ConvertTimeFromUtc(utc, f.Zone);
          if (i > 0) g.DrawLine(line, x - 16 * k, 16 * k, x - 16 * k, 76 * k);
          g.DrawString(f.Name, small, f.Zone == null ? grey : gold, new RectangleF(x, 11 * k, w, 18 * k), fmt);
          string h = t.ToString(h24 ? "HH:mm" : "h:mm", en); g.DrawString(h, big, white, x - 1 * k, 26 * k, fmt);
          if (!h24) g.DrawString(t.ToString("tt", en), small, grey, x + g.MeasureString(h, big, 999, fmt).Width + 5 * k, 47 * k, fmt);
          g.DrawString(t.ToString("ddd d MMM", en), small, grey, new RectangleF(x, 68 * k, w, 18 * k), fmt);
        }
        if (Diff) {
          var f = faces[faces.Length - 1]; bool two = faces.Length > 1; string s = Gap(TimeZoneInfo.ConvertTimeFromUtc(utc, f.Zone) - utc.ToLocalTime(), two ? f.Name : null, cfg[2] == "ur");
          g.DrawLine(line, 14 * k, 89 * k, size.Width - 14 * k, 89 * k); if (two) fmt.Alignment = StringAlignment.Center;
          g.DrawString(s, small, gold, new RectangleF(16 * k, 94 * k, size.Width - 32 * k, 18 * k), fmt);
        }
      }
      IntPtr scr = GetDC(IntPtr.Zero), dc = CreateCompatibleDC(scr), bmp = b.GetHbitmap(Color.FromArgb(0)), old = SelectObject(dc, bmp);
      try { var p = new PT(at.X, at.Y); var z = new PT(size.Width, size.Height); var o = new PT(0, 0); var bl = new BLEND { Alpha = 255, Format = 1 }; UpdateLayeredWindow(Handle, scr, ref p, ref z, dc, ref o, 0, ref bl, 2); }
      finally { SelectObject(dc, old); DeleteObject(bmp); DeleteDC(dc); ReleaseDC(IntPtr.Zero, scr); }
    }
  }
  // doosra shehar kitna aage ya peeche: "Tokyo is 9 h ahead"
  static string Gap(TimeSpan d, string city, bool ur) {
    int m = (int)Math.Round(d.TotalMinutes / 15) * 15, q = Math.Abs(m), h = q / 60, r = q % 60;
    string s = m == 0 ? (ur ? "waqt barabar" : city == null ? "Same time" : "on the same time") : ((h > 0 ? h + (ur ? (h == 1 ? " ghanta " : " ghante ") : " h ") : "") + (r > 0 ? r + (ur ? " minute " : " min ") : "") + (m < 0 ? (ur ? "peeche" : "behind") : (ur ? "aage" : "ahead")));
    return city == null ? s : city + (ur ? ": " : " is ") + s;
  }
  static GraphicsPath Round(RectangleF r, float q) { var p = new GraphicsPath(); q *= 2; p.AddArc(r.X, r.Y, q, q, 180, 90); p.AddArc(r.Right - q, r.Y, q, q, 270, 90); p.AddArc(r.Right - q, r.Bottom - q, q, q, 0, 90); p.AddArc(r.X, r.Bottom - q, q, q, 90, 90); p.CloseFigure(); return p; }

  void Menu_() {
    bool ur = cfg[2] == "ur"; var m = new ContextMenuStrip(); 
    foreach (bool front in new[] { true, false }) { bool v = front; var q = new ToolStripMenuItem(v ? (ur ? "Har app ke upar" : "In front of every app") : (ur ? "Sirf desktop par" : "On the desktop only")) { Checked = low != v }; q.Click += (s, e) => { Meez.Front(v); hub.Rebuild(); }; m.Items.Add(q); } m.Items.Add(new ToolStripSeparator());
    var z = new ToolStripMenuItem(ur ? "Size" : "Size"); string[] n = ur ? new[] { "Chhoti", "Darmiyani", "Bari" } : new[] { "Small", "Medium", "Large" };
    for (int i = 0; i < 3; i++) { string v = Sizes[i]; var q = new ToolStripMenuItem(n[i]) { Checked = Math.Abs(Scale_ - float.Parse(v, CultureInfo.InvariantCulture)) < .01 }; q.Click += (s, e) => { Meez.Spot("size", v); hub.Rebuild(); }; z.DropDownItems.Add(q); } m.Items.Add(z);
    m.Items.Add(ur ? "Settings kholein" : "Open settings", null, (s, e) => Process.Start(new ProcessStartInfo(Application.ExecutablePath, "/c") { UseShellExecute = false })); m.Items.Add(new ToolStripSeparator());
    m.Items.Add(ur ? "Ghari band karein" : "Close the clock", null, (s, e) => { Meez.Off(); Application.Exit(); });
    m.Closed += (s, e) => BeginInvoke((Action)m.Dispose); SetForegroundWindow(Handle); m.Show(Cursor.Position);
  }
  protected override void WndProc(ref Message m) {
    if (m.Msg == 0x21) { m.Result = (IntPtr)3; return; }
    if (m.Msg == 0x46 && low && !up) { int f = IntPtr.Size * 2 + 16; Marshal.WriteIntPtr(m.LParam, IntPtr.Size, Spot_()); Marshal.WriteInt32(m.LParam, f, Marshal.ReadInt32(m.LParam, f) & ~4); }
    base.WndProc(ref m);
    if (m.Msg == 0x232) { at = Location; Meez.Spot(key, at.X + "," + at.Y); Place(); }
    else if (m.Msg == 0x2E0) { dpi = ((int)m.WParam & 0xFFFF) / 96f; at = Location; Measure(); Draw(); }
  }
}
