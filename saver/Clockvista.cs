// Clockvista: Windows screen saver. /s = poori screen, /p <hwnd> = chhota namoona, /c = chunne wala safha, /desktop = desktop ka nishan, /widget = desktop wali ghari (Meez.cs)
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.IO; using System.IO.Compression;
using System.Linq; using System.Reflection; using System.Runtime.InteropServices; using System.Text; using System.Threading.Tasks; using System.Windows.Forms;
using Microsoft.Web.WebView2.Core; using Microsoft.Web.WebView2.WinForms;
[assembly: AssemblyTitle("Clockvista")] [assembly: AssemblyProduct("Clockvista")] [assembly: AssemblyVersion("1.2.3.0")]
[assembly: AssemblyCompany("M. Husnan")] [assembly: AssemblyCopyright("Copyright (c) 2026 M. Husnan. MIT License.")] [assembly: AssemblyDescription("Clocks and living scenery for your screen")]

static class Program {
  public static string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Clockvista");
  public static string Web, Log;
  [STAThread] static void Main(string[] a) {
    AppDomain.CurrentDomain.AssemblyResolve += (s, e) => {
      using (var r = Assembly.GetExecutingAssembly().GetManifestResourceStream(new AssemblyName(e.Name).Name + ".dll")) {
        if (r == null) return null; var b = new byte[r.Length]; int n = 0; while (n < b.Length) n += r.Read(b, n, b.Length - n); return Assembly.Load(b); } };
    Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException); Application.ThreadException += (s, e) => Err(e.Exception);
    try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
    string m = a.Length > 0 ? a[0].ToLowerInvariant() : "/c", v = null;
    int c = m.IndexOf(':'); if (c > 0) { v = m.Substring(c + 1); m = m.Substring(0, c); } else if (a.Length > 1) v = a[1];
    m = m.TrimStart('/', '-');
    if (m == "widget") { try { Meez.Go(); } catch (Exception q) { Err(q); } return; }
    if (a.Length > 1 && a[a.Length - 1] == "log") Log = Path.Combine(Root, "raftaar.txt");
    try { Unpack(); } catch (Exception q) { Err(q); }
    try { Icon.Refresh(); if (m == "c") Naya.Clean(); } catch (Exception q) { Err(q); }
    Run.Go(m, v, a);
  }
  public static void Desk(WebView2 w) { try { Icon.Make(); w.CoreWebView2.PostWebMessageAsString("nishan"); } catch (Exception q) { Err(q); w.CoreWebView2.PostWebMessageAsString("nishanfail|" + q.Message); } }
  public static void Err(Exception q) { try { Directory.CreateDirectory(Root); File.WriteAllText(Path.Combine(Root, "ghalti.txt"), q.ToString()); } catch { } }
  // Windows chhota namoona aur safha ek sath kholta hai: files ek waqt mein ek hi nikale
  static void Unpack() {
    using (var x = new System.Threading.Mutex(false, "Clockvista-files")) {
      bool got; try { got = x.WaitOne(15000); } catch (System.Threading.AbandonedMutexException) { got = true; }
      try { Files(); } finally { if (got) x.ReleaseMutex(); } }
    // purane version ki files
    foreach (var d in Directory.GetDirectories(Root, "web-*")) if (d != Web && Directory.GetLastWriteTimeUtc(d) < DateTime.UtcNow.AddHours(-1)) try { Directory.Delete(d, true); } catch { }
  }
  static void Files() {
    var me = Assembly.GetExecutingAssembly(); string id = me.ManifestModule.ModuleVersionId.ToString("N").Substring(0, 12);
    Web = Path.Combine(Root, "web-" + id); if (File.Exists(Path.Combine(Web, "ok"))) return;
    Directory.CreateDirectory(Web);
    using (var z = new ZipArchive(me.GetManifestResourceStream("web.zip")))
      foreach (var e in z.Entries) { if (e.FullName.EndsWith("/")) continue; string f = Path.Combine(Web, e.FullName.Replace('/', '\\')); Directory.CreateDirectory(Path.GetDirectoryName(f)); e.ExtractToFile(f, true); }
    using (var r = me.GetManifestResourceStream("WebView2Loader.dll")) using (var o = File.Create(Path.Combine(Web, "WebView2Loader.dll"))) r.CopyTo(o);
    File.WriteAllText(Path.Combine(Web, "ok"), "");
  }
}

// Desktop ka nishan. Windows .scr ko do click par seedha chala deta hai, is liye nishan program ki .exe naqal kholta hai: wo chunne wala safha dikhati hai
static class Icon {
  public static readonly string Exe = Path.Combine(Program.Root, "Clockvista.exe");
  [ComImport, Guid("00021401-0000-0000-C000-000000000046")] class Link { }
  [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")] interface ILink {
    void GetPath(IntPtr f, int n, IntPtr d, int x); void GetIDList(out IntPtr p); void SetIDList(IntPtr p); void GetDescription(IntPtr s, int n); void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string s);
    void GetWorkingDirectory(IntPtr s, int n); void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string s); void GetArguments(IntPtr s, int n); void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string s);
    void GetHotkey(out short k); void SetHotkey(short k); void GetShowCmd(out int c); void SetShowCmd(int c); void GetIconLocation(IntPtr s, int n, out int i); void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string s, int i);
    void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string s, int r); void Resolve(IntPtr h, int f); void SetPath([MarshalAs(UnmanagedType.LPWStr)] string s); }
  static bool Mine { get { return string.Equals(Application.ExecutablePath, Exe, StringComparison.OrdinalIgnoreCase); } }
  static readonly string Lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Clockvista.lnk");
  public static bool There { get { return File.Exists(Exe) && File.Exists(Lnk); } }
  // purana program naye ki jagah na le
  static bool Newer() { try { return AssemblyName.GetAssemblyName(Exe).Version > Assembly.GetExecutingAssembly().GetName().Version; } catch { return false; } }
  // naqal khuli hui ho to jo mojood hai wahi rehne do
  public static void Copy() {
    if (Mine || Newer()) return; Directory.CreateDirectory(Program.Root);
    try { File.Copy(Application.ExecutablePath, Exe, true); } catch (Exception q) { if (!File.Exists(Exe) || !(q is IOException || q is UnauthorizedAccessException)) throw; }
  }
  // naya version aaye to naqal bhi nayi
  public static void Refresh() {
    if (Mine || !File.Exists(Exe)) return; FileInfo a = new FileInfo(Application.ExecutablePath), b = new FileInfo(Exe);
    if (a.Length == b.Length && a.LastWriteTimeUtc == b.LastWriteTimeUtc || Newer()) return;
    bool clock = Meez.Pause(); try { Copy(); } finally { if (clock) Meez.Resume(); }
  }
  public static void Make() {
    if (!Path.IsPathRooted(Lnk)) throw new DirectoryNotFoundException("Windows did not give a Desktop folder."); Copy(); var l = (ILink)new Link(); l.SetPath(Exe); l.SetWorkingDirectory(Program.Root); l.SetIconLocation(Exe, 0); l.SetDescription("Choose your Clockvista designs");
    ((System.Runtime.InteropServices.ComTypes.IPersistFile)l).Save(Lnk, true);
  }
}

// Har monitor ki apni pehchan (model aur jagah se), taake nikaal kar dobara lagane par bhi wahi design aaye
static class Mon {
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct DEV { public int Size; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Text; public int Flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key; }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevices(string dev, uint i, ref DEV d, uint f);
  static string Id(Screen s) {
    string k = s.DeviceName; for (uint i = 0; i < 16; i++) { var d = new DEV { Size = Marshal.SizeOf(typeof(DEV)) }; if (!EnumDisplayDevices(s.DeviceName, i, ref d, 1)) break; if ((d.Flags & 1) != 0 && !string.IsNullOrEmpty(d.Id)) { k = d.Id; break; } }
    uint h = 2166136261; foreach (char c in k.ToUpperInvariant()) h = unchecked((h ^ c) * 16777619); return "m" + h.ToString("x8");
  }
  public static string At(Rectangle r) { foreach (var s in Screen.AllScreens) if (s.Bounds == r) return Id(s); return ""; }
  public static string Json() { return "[" + string.Join(",", Array.ConvertAll(Screen.AllScreens, s => "{\"id\":\"" + Id(s) + "\",\"x\":" + s.Bounds.X + ",\"y\":" + s.Bounds.Y + ",\"w\":" + s.Bounds.Width + ",\"h\":" + s.Bounds.Height + ",\"main\":" + (s.Primary ? "true" : "false") + "}")) + "]"; }
  // "m1=#5-app&...;m2=#9-app&..." mein se is screen ka design
  public static string Pick(string all, string id) { if (all != null && id != "") foreach (var q in all.Split(';')) if (q.StartsWith(id + "=#")) return q.Substring(id.Length + 1); return null; }
}

static class Run {
  static string Cfg { get {
    string c = Path.Combine(Program.Root, "chunao.txt"), old = Path.Combine(Path.GetDirectoryName(Program.Root), "ApniGhari", "chunao.txt"); // purane naam ki pasand
    if (!File.Exists(c) && File.Exists(old)) try { Directory.CreateDirectory(Program.Root); File.Copy(old, c); } catch { }
    return c; } }
  // 1: hash, 2: halki ghari 0/1, 3: safhe ki JSON, 4: har screen ka apna design (ho to)
  public static string[] Read() { try { var l = File.ReadAllLines(Cfg, Encoding.UTF8); if (l.Length >= 3 && l[0].StartsWith("#")) return l; } catch { } return new[] { "#1-app", "1", "null" }; }
  public static void Save(string h, string light, string per, string json) { Directory.CreateDirectory(Program.Root); string t = Cfg + ".tmp"; File.WriteAllLines(t, new[] { h, light, json, per }, Encoding.UTF8); if (File.Exists(Cfg)) File.Replace(t, Cfg, null); else File.Move(t, Cfg); }
  public static void Go(string m, string v, string[] a) {
    if (m == "p") { long h; if (long.TryParse(v, out h) && h != 0) Application.Run(new Shell(new IntPtr(h))); return; }
    if (m == "t") { Program.Log = Path.Combine(Program.Root, "raftaar.txt"); // jaanch: screen se bahar; "/t #hash 1920x1080,1080x1920" = kai screens
      // "A,B;A;A,B,C" = har 5 second baad screens ka naya set, jaise monitor lage ya nikle
      if (a.Length > 2) {
        var sets = Array.ConvertAll(a[2].Split(';'), q => { int at = 0; return Array.ConvertAll(q.Split(','), k => { var d = k.Split('x'); var b = new Rectangle(at, 0, int.Parse(d[0]), int.Parse(d[1])); at += b.Width + 20; return b; }); });
        var from = DateTime.Now; int made = 0; Watch(() => sets[Math.Min(sets.Length - 1, (int)((DateTime.Now - from).TotalSeconds / 5))], (b, n) => new Shell(v, b, n, a.Length > 3 ? Mon.Pick(a[3], "t" + ++made) : null)); return; }
      var pb = Screen.PrimaryScreen.Bounds; Application.Run(new Shell(v, new Rectangle(0, 0, pb.Width, pb.Height), 1)); return; }
    if (m == "s") {
      string h = v != null && v.StartsWith("#") ? v : null;
      Watch(() => Array.ConvertAll(Screen.AllScreens, x => x.Bounds), (b, n) => new Shell(b, h == null ? null : Mon.Pick(a.Length > 2 ? a[2] : null, Mon.At(b)) ?? h, n)); return; }
    if (m == "desktop") { try { Icon.Make(); } catch (Exception q) { Program.Err(q); MessageBox.Show("Could not add the icon: " + q.Message, "Clockvista"); } return; }
    Application.Run(new Setup());
  }
  // har screen par apni khirki; chalte mein screen lage, nikle ya ghoome to dobara
  static void Watch(Func<Rectangle[]> screens, Func<Rectangle, int, Form> make) {
    Rectangle[] now = null;
    Action fill = () => {
      var r = screens(); if (r.Length == 0 || now != null && System.Linq.Enumerable.SequenceEqual(r, now)) return;
      var old = new List<Form>(System.Linq.Enumerable.Cast<Form>(Application.OpenForms)); now = r;
      foreach (var b in r) make(b, r.Length).Show(); foreach (var f in old) f.Close();
      if (Program.Log != null) File.AppendAllText(Program.Log, "screens " + r.Length + ", khirkiyan " + Application.OpenForms.Count + "\r\n"); };
    fill(); var t = new Timer { Interval = 1000 }; t.Tick += (o, e) => fill(); t.Start(); Application.Run(); GC.KeepAlive(t);
  }
  static Task<CoreWebView2Environment> engine;
  public static async Task<bool> Start(WebView2 w, bool test = false, string place = "wv") {
    // sab screens ek hi engine baantti hain
    if (engine == null) { CoreWebView2Environment.SetLoaderDllFolderPath(Program.Web); engine = CoreWebView2Environment.CreateAsync(null, Path.Combine(Program.Root, test ? "wv-jaanch" : place), new CoreWebView2EnvironmentOptions(test ? "--disable-features=CalculateNativeWinOcclusion" : "") { IsCustomCrashReportingEnabled = true }); }
    var env = await engine;
    await w.EnsureCoreWebView2Async(env);
    var s = w.CoreWebView2.Settings; s.AreDefaultContextMenusEnabled = false; s.IsStatusBarEnabled = false; s.AreDevToolsEnabled = false; s.IsZoomControlEnabled = false; s.AreBrowserAcceleratorKeysEnabled = false; s.IsReputationCheckingRequired = false;
    // safha sirf apni files kholay, internet nahi
    w.CoreWebView2.AddWebResourceRequestedFilter("http*", CoreWebView2WebResourceContext.All);
    w.CoreWebView2.WebResourceRequested += (o, e) => { e.Response = env.CreateWebResourceResponse(null, 403, "Blocked", ""); };
    return true;
  }
  public static string Url(string page, string hash) { return new Uri(Path.Combine(Program.Web, page)).AbsoluteUri + hash; }
}

// poori screen wali khirki aur Windows ka chhota namoona
class Shell : Form {
  [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
  [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr c, IntPtr p);
  [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
  [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
  struct RECT { public int L, T, R, B; }
  struct LASTINPUT { public uint Size, Tick; }
  [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUT l);
  uint lastInput;
  readonly WebView2 web = new WebView2(); readonly Timer watch = new Timer { Interval = 40 }, power = new Timer { Interval = 30000 };
  readonly IntPtr host; readonly string force; readonly Rectangle area; bool failed; readonly bool test; static Shell lead; int again; string now; Point at; DateTime born; readonly bool[] stuck = new bool[256];
  readonly int count = 1; string mon = "";
  public Shell(Rectangle r, string hash, int n) { count = n; area = r; force = hash; mon = Mon.At(r); Init(); TopMost = true; }
  public Shell(string t, Rectangle r, int n, string own = null) { test = true; count = n; force = own ?? t; r.X += Screen.PrimaryScreen.Bounds.Right + 4000; area = r; Init(); }
  protected override bool ShowWithoutActivation { get { return test; } }
  public Shell(IntPtr h) { host = h; Init(); }
  void Init() {
    FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; BackColor = Color.Black; StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None; DoubleBuffered = true;
    if (host == IntPtr.Zero) Bounds = area;
    web.Dock = DockStyle.Fill; web.DefaultBackgroundColor = Color.Black; web.Visible = false; Controls.Add(web);
    watch.Tick += Watch; power.Tick += (s, e) => Pick();
  }
  protected override CreateParams CreateParams { get { var c = base.CreateParams; c.ExStyle |= 0x80; return c; } }
  protected override async void OnLoad(EventArgs e) {
    base.OnLoad(e);
    if (host == IntPtr.Zero) { Bounds = area; if (!test) { Cursor.Hide(); Activate(); } } else { SetWindowLong(Handle, -16, 0x50000000); SetParent(Handle, host); Fit(); }
    at = Cursor.Position; born = DateTime.Now; for (int k = 1; k < 255; k++) GetAsyncKeyState(k); watch.Start();
    try {
      await Run.Start(web, test, host == IntPtr.Zero ? "wv-poori" : "wv-chhoti");
      if (IsDisposed || web.CoreWebView2 == null) return;
      // graphics ya madadgar hissa khud wapas aa jata hai; safha gir jaye to 3 dafa dobara, phir sada waqt
      web.CoreWebView2.ProcessFailed += (o, x) => {
        var k = x.ProcessFailedKind;
        if (k == CoreWebView2ProcessFailedKind.BrowserProcessExited) Fail();
        else if (k == CoreWebView2ProcessFailedKind.RenderProcessExited || k == CoreWebView2ProcessFailedKind.RenderProcessUnresponsive) { if (++again > 3) Fail(); else try { web.CoreWebView2.Reload(); } catch { Fail(); } } };
      web.CoreWebView2.NavigationCompleted += (o, x) => { if (x.IsSuccess) web.Visible = true; else if (x.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled) Fail(); };
      if (Program.Log != null) web.CoreWebView2.WebMessageReceived += (o, x) => { try { File.AppendAllText(Program.Log, x.TryGetWebMessageAsString() + "\r\n"); } catch { } };
      Pick(); if (host == IntPtr.Zero) power.Start();
    } catch (Exception q) { if (IsDisposed) return; Fail(); Program.Err(q); }
  }
  void Fail() { failed = true; web.Visible = false; Invalidate(); }
  protected override void OnFormClosed(FormClosedEventArgs e) { watch.Dispose(); power.Dispose(); if (lead == this) lead = null; base.OnFormClosed(e); }
  // battery par, ya jab PC masroof ho (video ban rahi ho): halki ghari. Sab screens ek hi jawab baantti hain
  [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
  static bool busy; static DateTime asked; static long i0, t0;
  static readonly string[] heavy = { "ffmpeg", "HandBrakeCLI", "HandBrake.Worker", "chrome-headless-shell" };
  static bool Busy() {
    if ((DateTime.Now - asked).TotalSeconds < 25) return busy; asked = DateTime.Now;
    long i, k, u; double load = 0; if (GetSystemTimes(out i, out k, out u)) { if (t0 != 0 && k + u > t0) load = 1 - (double)(i - i0) / (k + u - t0); i0 = i; t0 = k + u; }
    bool b = SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Offline || load > (busy ? .4 : .6);
    if (!b) foreach (var q in Process.GetProcesses()) { if (Array.Exists(heavy, n => string.Equals(n, q.ProcessName, StringComparison.OrdinalIgnoreCase))) b = true; q.Dispose(); }
    return busy = b;
  }
  void Pick() {
    if (failed || IsDisposed || web.CoreWebView2 == null) return; var c = Run.Read(); string h = force ?? Mon.Pick(c.Length > 3 ? c[3] : null, mon) ?? c[0];
    if (force == null && host == IntPtr.Zero && c[1] == "1" && Busy()) { int j = h.IndexOf("&list="); if (j > 0) h = h.Substring(0, j); int i = h.IndexOf("-app"); h = "#1" + (i > 0 ? h.Substring(i) : "-app"); }
    if (count > 1) h += "&n=" + count; if (h == now) return; now = h; web.CoreWebView2.Navigate(Run.Url("ghari.html", h));
  }
  // screen band ho jaye to kaam bhi band
  [DllImport("user32.dll")] static extern IntPtr RegisterPowerSettingNotification(IntPtr h, ref Guid g, int f);
  protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); if (host == IntPtr.Zero && !test) { var g = new Guid("6fe69556-704a-47a0-8f24-c28d936fda47"); RegisterPowerSettingNotification(Handle, ref g, 0); } }
  protected override void WndProc(ref Message m) {
    if (m.Msg == 0x218 && (int)m.WParam == 0x8013 && m.LParam != IntPtr.Zero && web.CoreWebView2 != null && now != null && !failed) web.Visible = Marshal.ReadInt32(m.LParam, 20) != 0;
    base.WndProc(ref m);
    if (m.Msg == 0x24) { Marshal.WriteInt32(m.LParam, 32, 20000); Marshal.WriteInt32(m.LParam, 36, 20000); }
  }
  [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr h, int x, int y, int w, int t, bool p);
  void Fit() { RECT r; if (GetClientRect(host, out r) && (r.R != ClientSize.Width || r.B != ClientSize.Height)) MoveWindow(Handle, 0, 0, r.R, r.B, true); }
  void Watch(object s, EventArgs e) {
    if (test) return;
    if (host != IntPtr.Zero) { if (!IsWindow(host)) Application.Exit(); else Fit(); return; }
    // haath aur mouse sirf ek khirki dekhti hai, baqi second mein ek dafa apni jagah
    if (lead == null) lead = this; int w = lead == this ? 40 : 1000; if (watch.Interval != w) watch.Interval = w;
    if (failed && now != (now = DateTime.Now.ToString("t"))) Invalidate(); if (!TopMost) TopMost = true; if (Bounds != area) Bounds = area;
    if (lead != this) return;
    // kisi ne haath na lagaya ho to 255 button dekhne ki zaroorat nahi
    bool young = (DateTime.Now - born).TotalMilliseconds < 1100; var li = new LASTINPUT { Size = 8 }; if (GetLastInputInfo(ref li) && !young && li.Tick == lastInput) return; lastInput = young ? 0 : li.Tick;
    var p = Cursor.Position; int key = 0;
    // jo button shuru se daba nazar aaye usay tab tak na gino jab tak chhoota na ho
    for (int k = 1; k < 255; k++) { int g = GetAsyncKeyState(k); bool down = (g & 0x8000) != 0; if (young) { stuck[k] = down; continue; } if (stuck[k]) { if (!down) stuck[k] = false; continue; } if (down || (g & 1) != 0) key = k; }
    if (young) { at = p; return; }
    if (key != 0 || Math.Abs(p.X - at.X) > 12 || Math.Abs(p.Y - at.Y) > 12) { watch.Stop(); foreach (Form f in new List<Form>(System.Linq.Enumerable.Cast<Form>(Application.OpenForms))) f.Hide(); Application.Exit(); }
  }
  // WebView2 na chale to bhi waqt nazar aaye
  protected override void OnPaint(PaintEventArgs e) {
    e.Graphics.Clear(Color.Black); if (!failed) return;
    using (var f = new Font("Bahnschrift", Math.Max(8, ClientSize.Height / 5), GraphicsUnit.Pixel)) using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
      e.Graphics.DrawString(DateTime.Now.ToString(Run.Read()[0].Contains("&t=24") ? "HH:mm" : "h:mm"), f, Brushes.Gainsboro, ClientRectangle, sf);
  }
}

// chunne wala safha
class Setup : Form {
  readonly WebView2 web = new WebView2();
  public Setup() {
    Text = "Clockvista"; BackColor = Color.FromArgb(23, 25, 27); AutoScaleMode = AutoScaleMode.Dpi; StartPosition = FormStartPosition.Manual;
    var w = Screen.FromPoint(Cursor.Position).WorkingArea; ClientSize = new Size(Math.Min(1900, w.Width * 8 / 10), Math.Min(1250, w.Height * 85 / 100)); MinimumSize = new Size(620, 520); Location = new Point(w.X + (w.Width - Width) / 2, w.Y + (w.Height - Height) / 2);
    try { Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
    web.Dock = DockStyle.Fill; web.DefaultBackgroundColor = BackColor; Controls.Add(web);
  }
  bool busy;
  async void Update_() {
    if (busy) return; busy = true; int last = -1; var say = new Progress<int>(n => { if (n != last && !IsDisposed) web.CoreWebView2.PostWebMessageAsString("nayapct|" + (last = n)); });
    try { await Naya.Update(((IProgress<int>)say).Report); Process.Start(new ProcessStartInfo(Application.ExecutablePath, "/c") { UseShellExecute = false }); Close(); }
    catch (Exception q) { Program.Err(q); if (!IsDisposed) web.CoreWebView2.PostWebMessageAsString("nayafail|" + q.Message); } finally { busy = false; }
  }
  // screen lage ya nikle to safhe ko batao
  protected override void WndProc(ref Message m) { base.WndProc(ref m); if (m.Msg == 0x7E && web.CoreWebView2 != null) try { web.CoreWebView2.PostWebMessageAsString("screens|" + Mon.Json()); } catch (Exception q) { Program.Err(q); } }
  protected override async void OnLoad(EventArgs e) {
    base.OnLoad(e);
    try {
      await Run.Start(web);
      await web.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("window.SAVED=" + Run.Read()[2] + ";window.NISHAN=" + (global::Icon.There ? "true" : "false") + ";window.MEEZ=" + Meez.Json() + ";window.NAYA=" + Naya.Json() + ";window.SCREENS=" + Mon.Json());
      web.CoreWebView2.WebMessageReceived += (o, x) => { var p = x.TryGetWebMessageAsString().Split(new[] { '|' }, 5);
        try { if (p[0] == "save") { Run.Save(p[1], p[2], p[3], p[4]); web.CoreWebView2.PostWebMessageAsString("saved"); } else if (p[0] == "meez") { var q = x.TryGetWebMessageAsString().Substring(5).Split('|'); Meez.Save(new ArraySegment<string>(q, 1, 7).ToArray(), q[0] == "1"); } else if (p[0] == "nishan") { Program.Desk(web); } else if (p[0] == "jaanch") Naya.On(p[1] == "1"); else if (p[0] == "nayasafha") Naya.Open(); else if (p[0] == "naya") Update_(); else if (p[0] == "dekho") Process.Start(new ProcessStartInfo(Application.ExecutablePath, "/s \"" + p[1] + "\" \"" + p[2] + "\"") { UseShellExecute = false }); }
        catch (Exception q) { Program.Err(q); web.CoreWebView2.PostWebMessageAsString("fail|" + q.Message); } };
      bool asked = false; web.CoreWebView2.NavigationCompleted += async (o, x) => { if (asked) return; asked = true; string v = await Naya.Ask(); if (v != "" && !IsDisposed) web.CoreWebView2.PostWebMessageAsString("naya|" + v); };
      web.CoreWebView2.Navigate(Run.Url("index.html", ""));
    } catch (WebView2RuntimeNotFoundException) {
      if (MessageBox.Show(this, "Clockvista needs the Microsoft Edge WebView2 Runtime, which is missing on this PC.\n\nOpen Microsoft's download page?", Text, MessageBoxButtons.YesNo) == DialogResult.Yes) Process.Start(new ProcessStartInfo("https://developer.microsoft.com/microsoft-edge/webview2/") { UseShellExecute = true }); Close();
    } catch (Exception q) { Program.Err(q); if (!IsDisposed) { MessageBox.Show(this, "Clockvista could not open its settings page: " + q.Message, Text); Close(); } }
  }
}
