using System; using System.Diagnostics; using System.Drawing; using System.IO; using System.Reflection; using System.Windows.Forms; using Microsoft.Win32;
[assembly: AssemblyTitle("Speaker Pair Setup")] [assembly: AssemblyProduct("Speaker Pair")] [assembly: AssemblyVersion("1.1.0.0")]
// Installs for the current user only, so no administrator rights are needed.
static class Setup {
  const string Key = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\SpeakerPair";
  static string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\SpeakerPair");
  static string App = Path.Combine(Dir, "SpeakerPair.exe"), Un = Path.Combine(Dir, "Uninstall.exe");
  static string Desk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Speaker Pair.lnk");
  static string Menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Speaker Pair.lnk");
  static void CloseApp() {
    foreach (var p in Process.GetProcessesByName("SpeakerPair")) { p.CloseMainWindow(); if (!p.WaitForExit(8000)) throw new Exception("Speaker Pair is still open. Close it, then try again."); }
  }
  static void Link(string path) {
    var t = Type.GetTypeFromProgID("WScript.Shell"); var sh = Activator.CreateInstance(t);
    var l = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { path }); var lt = l.GetType();
    Action<string, string> set = (n, v) => lt.InvokeMember(n, BindingFlags.SetProperty, null, l, new object[] { v });
    set("TargetPath", App); set("WorkingDirectory", Dir); set("IconLocation", App + ",0"); set("Description", "Play sound on several speakers at once"); lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, l, null);
  }
  static void Install(bool desktop) {
    CloseApp(); Directory.CreateDirectory(Dir);
    using (var i = Assembly.GetExecutingAssembly().GetManifestResourceStream("app")) using (var o = File.Create(App)) i.CopyTo(o);
    string me = Assembly.GetExecutingAssembly().Location; if (!string.Equals(me, Un, StringComparison.OrdinalIgnoreCase)) File.Copy(me, Un, true);
    Link(Menu); if (desktop) Link(Desk);
    using (var k = Registry.CurrentUser.CreateSubKey(Key)) {
      k.SetValue("DisplayName", "Speaker Pair"); k.SetValue("DisplayVersion", "1.1"); k.SetValue("DisplayIcon", App); k.SetValue("InstallLocation", Dir);
      k.SetValue("UninstallString", "\"" + Un + "\" /uninstall"); k.SetValue("QuietUninstallString", "\"" + Un + "\" /uninstall /S"); k.SetValue("NoModify", 1); k.SetValue("NoRepair", 1);
    }
  }
  static void Uninstall() {
    CloseApp(); foreach (var f in new[] { App, Path.Combine(Dir, "settings.txt"), Desk, Menu }) if (File.Exists(f)) File.Delete(f);
    Registry.CurrentUser.DeleteSubKeyTree(Key, false);
    // This file can't delete itself while running; rmdir only removes the folder if it is empty
    Process.Start(new ProcessStartInfo("cmd.exe", "/c ping -n 4 127.0.0.1 >nul & del \"" + Un + "\" & rmdir \"" + Dir + "\"") { CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
  }
  [STAThread] static int Main(string[] a) {
    bool quiet = Array.IndexOf(a, "/S") >= 0; Application.EnableVisualStyles();
    try {
      if (Array.IndexOf(a, "/uninstall") >= 0) {
        if (!quiet && MessageBox.Show("Remove Speaker Pair from this PC?", "Speaker Pair", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return 1;
        Uninstall(); if (!quiet) MessageBox.Show("Speaker Pair was removed.", "Speaker Pair"); return 0;
      }
      if (quiet) { Install(true); return 0; }
    } catch (Exception x) { if (!quiet) MessageBox.Show(x.Message, "Speaker Pair", MessageBoxButtons.OK, MessageBoxIcon.Error); return 2; }
    var f = new Form { Text = "Speaker Pair Setup", Font = new Font("Segoe UI", 9.5f), BackColor = Color.White, ClientSize = new Size(440, 236), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, StartPosition = FormStartPosition.CenterScreen, Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) };
    var t = new Label { Text = "Speaker Pair", Font = new Font("Segoe UI Semibold", 16f), Bounds = new Rectangle(24, 18, 390, 36) };
    var d = new Label { Text = "Play your PC's sound on several speakers at once, with left, right, front and back.\n\nIt installs just for you. No administrator password is needed.", Bounds = new Rectangle(26, 60, 390, 80) };
    var c = new CheckBox { Text = "Add a desktop shortcut", Checked = true, Bounds = new Rectangle(28, 146, 300, 26) };
    var b = new Button { Text = "Install", Bounds = new Rectangle(296, 186, 120, 34) }; bool done = false;
    b.Click += (o, e) => {
      if (done) { Process.Start(new ProcessStartInfo(App) { WorkingDirectory = Dir }); f.Close(); return; }
      b.Enabled = false; try { Install(c.Checked); done = true; d.Text = "Installed. You can also find Speaker Pair in the Start menu."; c.Visible = false; b.Text = "Open"; } catch (Exception x) { MessageBox.Show(f, x.Message, "Speaker Pair", MessageBoxButtons.OK, MessageBoxIcon.Error); } b.Enabled = true;
    };
    f.Controls.AddRange(new Control[] { t, d, c, b }); f.AcceptButton = b; Application.Run(f); return 0;
  }
}
