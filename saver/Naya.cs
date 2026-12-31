// Naya version: din mein ek dafa GitHub se sirf version number poochna, aur safhe par Update dabane se khud ko badalna
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Net; using System.Reflection; using System.Runtime.Serialization; using System.Runtime.Serialization.Json;
using System.Security.Cryptography; using System.Text; using System.Text.RegularExpressions; using System.Threading.Tasks; using System.Windows.Forms;

static class Naya {
  const string Api = "https://api.github.com/repos/Husnexa/Clockvista/releases/latest", Page = "https://github.com/Husnexa/Clockvista/releases/", Name = "Clockvista.scr", Old = ".update-old";
  const int Most = 50 << 20;
  static readonly string Cfg = Path.Combine(Program.Root, "naya.txt");
  [DataContract] class Rel { [DataMember] public string tag_name = null; [DataMember] public Asset[] assets = null; }
  [DataContract] class Asset { [DataMember] public string name = null; [DataMember] public string digest = null; [DataMember] public string browser_download_url = null; }

  static Version Short(Version v) { return new Version(v.Major, v.Minor, Math.Max(0, v.Build)); }
  static readonly Version Me = Short(Assembly.GetExecutingAssembly().GetName().Version);
  static Version Parse(string s) { return s != null && Regex.IsMatch(s, @"^\d{1,4}\.\d{1,4}\.\d{1,4}$") ? new Version(s) : null; }

  // 0: jaanch 1/0, 1: aakhri jaanch, 2: GitHub par sab se naya, 3: "1" = abhi abhi update hua
  static string[] Read() { try { var p = File.ReadAllText(Cfg).Trim().Split('|'); if (p.Length == 4) return p; } catch { } return new[] { "1", "0", "", "" }; }
  static void Write(string[] p) { Directory.CreateDirectory(Program.Root); File.WriteAllText(Cfg, string.Join("|", p)); }
  static string Newer(string[] p) { var v = Parse(p[2]); return p[0] == "1" && v != null && v > Me ? v.ToString() : ""; }
  public static string Json() {
    var p = Read(); bool now = p[3] == "1"; if (now) { p[3] = ""; try { Write(p); } catch { } }
    return "{\"on\":" + (p[0] == "1" ? "true" : "false") + ",\"v\":\"" + Me + "\",\"naya\":\"" + Newer(p) + "\",\"ab\":" + (now ? "true" : "false") + "}";
  }
  public static void On(bool on) { var p = Read(); p[0] = on ? "1" : "0"; Write(p); }

  static byte[] Get(string url, Action<int> done) {
    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
    var q = (HttpWebRequest)WebRequest.Create(url); q.UserAgent = "Clockvista"; q.Timeout = q.ReadWriteTimeout = 15000;
    using (var r = q.GetResponse()) using (var s = r.GetResponseStream()) using (var m = new MemoryStream()) {
      var b = new byte[65536]; int n; while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > Most) throw new InvalidDataException("The file is too large."); if (done != null && r.ContentLength > 0) done((int)(m.Length * 100 / r.ContentLength)); }
      return m.ToArray(); }
  }
  static Version Latest(out Asset a) {
    Rel r; using (var m = new MemoryStream(Get(Api, null))) r = (Rel)new DataContractJsonSerializer(typeof(Rel)).ReadObject(m);
    a = r.assets == null ? null : r.assets.FirstOrDefault(x => x.name == Name && x.digest != null && Regex.IsMatch(x.digest, "^sha256:[0-9a-f]{64}$") && x.browser_download_url != null && x.browser_download_url.StartsWith(Page + "download/", StringComparison.Ordinal));
    return a == null ? null : Parse((r.tag_name ?? "").TrimStart('v'));
  }
  // safha khulne par; internet na ho to khamoshi
  public static Task<string> Ask() {
    return Task.Run(() => {
      try {
        var p = Read(); long t; if (p[0] != "1") return ""; if (long.TryParse(p[1], out t) && Math.Abs(DateTime.UtcNow.Ticks - t) < TimeSpan.FromHours(20).Ticks) return "";
        Asset a; var v = Latest(out a); p = Read(); p[1] = DateTime.UtcNow.Ticks.ToString(); if (v != null) p[2] = v.ToString(); Write(p); return Newer(p);
      } catch { return ""; } });
  }
  public static void Open() { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Page + "latest") { UseShellExecute = true }); }

  static AssemblyName Id(string f) { try { return AssemblyName.GetAssemblyName(f); } catch { return null; } }
  static bool Ours(string f) { var n = File.Exists(f) ? Id(f) : null; return n != null && n.Name == "Clockvista"; }
  // yahi program, desktop ke nishan wali naqal, aur jo Windows ne screen saver chuna hua hai
  static List<string> Places() {
    var l = new List<string> { Application.ExecutablePath, Icon.Exe }; string s = null;
    try { using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop")) s = k == null ? null : k.GetValue("SCRNSAVE.EXE") as string; if (!string.IsNullOrEmpty(s)) l.Add(Path.GetFullPath(s.Trim('"'))); } catch { }
    return l.Distinct(StringComparer.OrdinalIgnoreCase).Where(Ours).ToList();
  }
  public static Task Update(Action<int> done) {
    return Task.Run(() => {
      Asset a; var v = Latest(out a); if (v == null || v <= Me) throw new InvalidDataException("No newer version was found.");
      var b = Get(a.browser_download_url, done); string h; using (var s = SHA256.Create()) h = string.Concat(s.ComputeHash(b).Select(x => x.ToString("x2")));
      if ("sha256:" + h != a.digest) throw new InvalidDataException("The downloaded file does not match GitHub's SHA-256.");
      Directory.CreateDirectory(Program.Root); string f = Path.Combine(Program.Root, "update.tmp");
      try {
        File.WriteAllBytes(f, b); var n = Id(f); if (n == null || n.Name != "Clockvista" || Short(n.Version) != v) throw new InvalidDataException("The downloaded file is not this version of Clockvista.");
        Swap(f, v);
      } finally { try { File.Delete(f); } catch { } }
      var p = Read(); p[2] = v.ToString(); p[3] = "1"; try { Write(p); } catch { }
    });
  }
  // chalti file mitai nahi ja sakti magar us ka naam badal sakta hai. Kahin bhi atke to sab wapas
  static void Swap(string f, Version v) {
    var moved = new List<string>(); bool clock = Meez.Pause();
    try {
      foreach (var t in Places()) { if (Short(Id(t).Version) >= v) continue; File.Delete(t + Old); File.Move(t, t + Old); moved.Add(t); File.Copy(f, t); }
    } catch { foreach (var t in moved) try { File.Delete(t); File.Move(t + Old, t); } catch (Exception q) { Program.Err(q); } throw; }
    finally { if (clock) Meez.Resume(); }
  }
  public static void Clean() { foreach (var t in Places()) try { if (File.Exists(t + Old)) File.Delete(t + Old); } catch { } }
}
