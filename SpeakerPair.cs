using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceEnumerator {
  [PreserveSig] int EnumAudioEndpoints(int flow, int mask, out IMMDeviceCollection col);
  [PreserveSig] int GetDefaultAudioEndpoint(int flow, int role, out IMMDevice dev);
  [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice dev);
}
[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDevice {
  [PreserveSig] int Activate(ref Guid iid, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o);
  [PreserveSig] int OpenPropertyStore(int a, out IPropertyStore s);
  [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
  [PreserveSig] int GetState(out int state);
}
[ComImport, Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioClient {
  [PreserveSig] int Initialize(int share, uint flags, long buf, long per, IntPtr fmt, IntPtr session);
  [PreserveSig] int GetBufferSize(out int frames);
  [PreserveSig] int GetStreamLatency(out long l);
  [PreserveSig] int GetCurrentPadding(out int frames);
  [PreserveSig] int IsFormatSupported(int share, IntPtr fmt, out IntPtr closest);
  [PreserveSig] int GetMixFormat(out IntPtr fmt);
  [PreserveSig] int GetDevicePeriod(out long a, out long b);
  [PreserveSig] int Start();
  [PreserveSig] int Stop();
  [PreserveSig] int Reset();
  [PreserveSig] int SetEventHandle(IntPtr h);
  [PreserveSig] int GetService(ref Guid iid, [MarshalAs(UnmanagedType.IUnknown)] out object o);
}
[ComImport, Guid("C8ADBD64-E71E-48A0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioCaptureClient {
  [PreserveSig] int GetBuffer(out IntPtr data, out int frames, out int flags, out long pos, out long qpc);
  [PreserveSig] int ReleaseBuffer(int frames);
  [PreserveSig] int GetNextPacketSize(out int frames);
}
[ComImport, Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioRenderClient {
  [PreserveSig] int GetBuffer(int frames, out IntPtr data);
  [PreserveSig] int ReleaseBuffer(int frames, int flags);
}
[ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioMeterInformation { [PreserveSig] int GetPeakValue(out float p); }

[ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioEndpointVolume {
  [PreserveSig] int Reg(IntPtr p);
  [PreserveSig] int Unreg(IntPtr p);
  [PreserveSig] int GetChannelCount(out int n);
  [PreserveSig] int SetMasterVolumeLevel(float db, IntPtr ctx);
  [PreserveSig] int SetMasterVolumeLevelScalar(float v, IntPtr ctx);
  [PreserveSig] int GetMasterVolumeLevel(out float db);
  [PreserveSig] int GetMasterVolumeLevelScalar(out float v);
  [PreserveSig] int SetChannelVolumeLevel(int c, float db, IntPtr ctx);
  [PreserveSig] int SetChannelVolumeLevelScalar(int c, float v, IntPtr ctx);
  [PreserveSig] int GetChannelVolumeLevel(int c, out float db);
  [PreserveSig] int GetChannelVolumeLevelScalar(int c, out float v);
  [PreserveSig] int SetMute(int m, IntPtr ctx);
  [PreserveSig] int GetMute(out int m);
  [PreserveSig] int GetVolumeStepInfo(out int step, out int count);
  [PreserveSig] int VolumeStepUp(IntPtr ctx);
  [PreserveSig] int VolumeStepDown(IntPtr ctx);
  [PreserveSig] int QueryHardwareSupport(out int mask);
}
[ComImport, Guid("F8679F50-850A-41CF-9C72-430F290290C8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPolicyConfig {
  void a1(); void a2(); void a3(); void a4(); void a5(); void a6(); void a7(); void a8(); void a9(); void a10();
  [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string id, int role);
}

[ComImport, Guid("2A07407E-6497-4A18-9787-32F79BD0D98F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IDeviceTopology {
  [PreserveSig] int GetConnectorCount(out int n);
  [PreserveSig] int GetConnector(int i, out IConnector c);
}
[ComImport, Guid("9C2C4058-23F5-41DE-877A-DF3AF236A09E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IConnector {
  [PreserveSig] int GetType(out int t);
  [PreserveSig] int GetDataFlow(out int f);
  [PreserveSig] int ConnectTo(IConnector c);
  [PreserveSig] int Disconnect();
  [PreserveSig] int IsConnected(out int b);
  [PreserveSig] int GetConnectedTo(out IConnector c);
  [PreserveSig] int GetConnectorIdConnectedTo([MarshalAs(UnmanagedType.LPWStr)] out string id);
  [PreserveSig] int GetDeviceIdConnectedTo([MarshalAs(UnmanagedType.LPWStr)] out string id);
}
[StructLayout(LayoutKind.Sequential)] struct KSPROPERTY { public Guid Set; public int Id; public int Flags; }
[ComImport, Guid("28F54685-06FD-11D2-B27A-00A0C9223196"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IKsControl {
  [PreserveSig] int KsProperty(ref KSPROPERTY p, int len, IntPtr data, int dataLen, out int ret);
}
[ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceCollection {
  [PreserveSig] int GetCount(out int n);
  [PreserveSig] int Item(int i, out IMMDevice d);
}
[StructLayout(LayoutKind.Sequential)] struct PKEY { public Guid F; public int Id; }
[StructLayout(LayoutKind.Sequential)] struct PVAR { public short Vt; public short a, b, c; public IntPtr P; public IntPtr Q; }
[ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPropertyStore {
  [PreserveSig] int GetCount(out int n);
  [PreserveSig] int GetAt(int i, out PKEY k);
  [PreserveSig] int GetValue(ref PKEY k, out PVAR v);
}

class Spk {
  public string Id, Name; public bool On, HandsFree, Bt;
  public override string ToString() { return Name + (On ? "" : "  (not connected)"); }
}

static class Au {
  [DllImport("ole32.dll")] static extern int PropVariantClear(ref PVAR v);
  public static IMMDeviceEnumerator Enum() { return (IMMDeviceEnumerator)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E"))); }
  public static void Ck(string w, int hr) {
    if (hr >= 0) return;
    if ((uint)hr == 0x88890004) throw new Exception("A speaker disconnected.");
    throw new Exception(w + " failed (0x" + hr.ToString("X8") + ")");
  }
  public static T Act<T>(IMMDevice d) { object o; Guid g = typeof(T).GUID; Ck("Opening the audio device", d.Activate(ref g, 23, IntPtr.Zero, out o)); return (T)o; }
  public static T Svc<T>(IAudioClient c) { object o; Guid g = typeof(T).GUID; Ck("Opening the audio stream", c.GetService(ref g, out o)); return (T)o; }
  public static List<Spk> List(int flow) {
    var res = new List<Spk>(); IMMDeviceCollection col; int n;
    Ck("Listing speakers", Enum().EnumAudioEndpoints(flow, flow == 0 ? 1 | 8 : 1, out col)); col.GetCount(out n);
    for (int i = 0; i < n; i++) {
      IMMDevice d; if (col.Item(i, out d) < 0) continue;
      string id; int st; d.GetId(out id); d.GetState(out st);
      IPropertyStore ps; if (d.OpenPropertyStore(0, out ps) < 0) continue;
      var k = new PKEY { F = new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), Id = 14 }; PVAR v;
      if (ps.GetValue(ref k, out v) < 0) continue;
      string nm = v.Vt == 31 ? Marshal.PtrToStringUni(v.P) : "Unknown"; PropVariantClear(ref v);
      bool hf = nm.Contains("Hands-Free"); // the driver name shows Bluetooth call audio even when the friendly name doesn't
      k = new PKEY { F = new Guid("B3F8FA53-0004-438E-9003-51A46E139BFC"), Id = 6 };
      if (ps.GetValue(ref k, out v) >= 0) { if (v.Vt == 31) hf |= Marshal.PtrToStringUni(v.P).Contains("Hands-Free"); PropVariantClear(ref v); }
      bool bt = false; k = new PKEY { F = new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), Id = 24 }; // which bus the device is on
      if (ps.GetValue(ref k, out v) >= 0) { if (v.Vt == 31) bt = Marshal.PtrToStringUni(v.P).ToUpper().StartsWith("BTH"); PropVariantClear(ref v); }
      foreach (var pre in new[] { "Speakers (", "Headphones (", "Microphone (", "Headset Microphone (" }) if (nm.StartsWith(pre) && nm.EndsWith(")")) nm = nm.Substring(pre.Length, nm.Length - pre.Length - 1);
      res.Add(new Spk { Id = id, Name = nm, On = st == 1, HandsFree = hf, Bt = bt });
    }
    return res;
  }
  // The device's own Windows volume, 0-100 (muted reads as 0)
  public static int GetVol(string id) {
    IMMDevice d; float v; int m; Ck("Reading the volume", Enum().GetDevice(id, out d)); var x = Act<IAudioEndpointVolume>(d);
    Ck("Reading the volume", x.GetMasterVolumeLevelScalar(out v)); x.GetMute(out m); return m != 0 ? 0 : (int)Math.Round(v * 100);
  }
  public static void SetVol(string id, int pct) {
    IMMDevice d; Ck("Changing the volume", Enum().GetDevice(id, out d)); var x = Act<IAudioEndpointVolume>(d);
    Ck("Changing the volume", x.SetMasterVolumeLevelScalar(pct / 100f, IntPtr.Zero)); x.SetMute(0, IntPtr.Zero);
  }
  public static bool IsVirtual(Spk s) { return s.Name.Contains("Steam Streaming Speakers") || s.Name.Contains("VB-Audio Virtual Cable"); }
  // Where PC sound is sent so it can be split: a silent virtual output if there is one, otherwise a spare wired output that gets muted
  public static Spk FindCapture(List<Spk> all, Predicate<Spk> used) {
    if (Environment.GetEnvironmentVariable("SPEAKERPAIR_NOVIRTUAL") == null) { var v = all.Find(s => IsVirtual(s) && s.On); if (v != null) return v; } // variable is for testing
    var l = all.FindAll(s => s.On && !s.Bt && !s.HandsFree && !IsVirtual(s) && !used(s));
    return l.Find(s => !s.Name.Contains("NVIDIA") && !s.Name.Contains("Display Audio") && !s.Name.Contains("AMD High") && !s.Name.Contains("HDMI")) ?? (l.Count > 0 ? l[0] : null); // screens can go to sleep
  }
  public static void RestoreSpare(string saved) { // id|volume|mute
    var p = saved.Split('|'); IMMDevice d; if (p.Length != 3 || Enum().GetDevice(p[0], out d) < 0) return;
    var x = Act<IAudioEndpointVolume>(d); x.SetMasterVolumeLevelScalar(float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture), IntPtr.Zero); x.SetMute(int.Parse(p[2]), IntPtr.Zero);
  }
  public static bool Active(string id) { IMMDevice d; int s; return Enum().GetDevice(id, out d) >= 0 && d.GetState(out s) >= 0 && s == 1; }
  public static string Default(int flow = 0) { IMMDevice d; string id; if (Enum().GetDefaultAudioEndpoint(flow, 1, out d) < 0) return null; d.GetId(out id); return id; }
  public static void SetDefault(string id) {
    var p = (IPolicyConfig)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")));
    Ck("Changing the default output", p.SetDefaultEndpoint(id, 0)); Ck("Changing the default output", p.SetDefaultEndpoint(id, 1));
  }
  // Same as pressing Connect in Windows Bluetooth settings
  public static void Reconnect(string id) {
    IMMDevice d, k; IConnector c; string ks; int r;
    Ck("Finding the speaker", Enum().GetDevice(id, out d));
    Ck("Connecting", Act<IDeviceTopology>(d).GetConnector(0, out c)); Ck("Connecting", c.GetDeviceIdConnectedTo(out ks));
    Ck("Connecting", Enum().GetDevice(ks, out k));
    var p = new KSPROPERTY { Set = new Guid("7FA06C40-B8F6-4C7E-8556-E8C33A12E54D"), Id = 0, Flags = 1 };
    Ck("Connecting", Act<IKsControl>(k).KsProperty(ref p, Marshal.SizeOf(p), IntPtr.Zero, 0, out r));
  }
}

// Delay line that also follows each speaker's own clock. It resamples by tiny amounts with a windowed-sinc filter,
// so speakers stay lined up without dropped or repeated samples.
class Ring {
  const int Len = Engine.Rate * 4, Taps = 32, Phases = 512; static readonly float[] Fir = MakeFir();
  float[] a = new float[Len], b = new float[Len]; long w, rd, old; int fade; double frac, step = 1, avg; const int Fade = Engine.Rate / 20; int target = -1; bool priming = true;
  public int Slack = Engine.Rate * 120 / 1000, Under, Trims;
  static float[] MakeFir() {
    var t = new float[(Phases + 1) * Taps];
    for (int p = 0; p <= Phases; p++) {
      double sum = 0; var h = new double[Taps];
      for (int k = 0; k < Taps; k++) {
        double x = k - (Taps / 2 - 1) - p / (double)Phases, u = x / (Taps / 2); if (Math.Abs(u) >= 1) continue;
        h[k] = (Math.Abs(x) < 1e-9 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x)) * (0.42 + 0.5 * Math.Cos(Math.PI * u) + 0.08 * Math.Cos(2 * Math.PI * u)); sum += h[k];
      }
      for (int k = 0; k < Taps; k++) t[p * Taps + k] = (float)(h[k] / sum);
    }
    return t;
  }
  public int Queued { get { return (int)(w - rd); } }
  public void Push(float l, float r) { int i = (int)(w++ % Len); a[i] = l; b[i] = r; }
  public void Clear() { rd = w; frac = 0; priming = true; }
  public void Ready(int ms) {
    int t = Engine.Rate * ms / 1000;
    if (priming) avg = t; else avg += (w - rd - avg) * 0.01; // smoothed queue length
    if (t != target) { target = t; avg = t; if (!priming) { old = rd; fade = Fade; rd = Math.Max(0, w - t); frac = 0; } }
    if (w - rd > target + Slack) { rd = w - target; frac = 0; avg = target; Trims++; }
    if (priming && w - rd >= target) priming = false;
    step = 1 + Math.Max(-0.001, Math.Min(0.001, (avg - target) / Engine.Rate * 0.1)); // at most 0.1%, far too small to hear as pitch
  }
  public void Next(out float l, out float r) {
    l = r = 0; if (priming) return;
    if (rd + Taps / 2 >= w) { priming = true; Under++; return; }
    double ph = frac * Phases; int p = (int)ph; float m = (float)(ph - p); int c = p * Taps, i = (int)((rd - (Taps / 2 - 1) + Len) % Len);
    for (int k = 0; k < Taps; k++) { float h = Fir[c + k] + (Fir[c + k + Taps] - Fir[c + k]) * m; l += a[i] * h; r += b[i] * h; if (++i == Len) i = 0; }
    if (fade > 0) { // blend from the old position to the new one so the change doesn't click
      float g = fade-- / (float)Fade; if (old < w) { int q = (int)(old++ % Len); l = l * (1 - g) + a[q] * g; r = r * (1 - g) + b[q] * g; }
    }
    frac += step; if (frac >= 1) { int n = (int)frac; rd += n; frac -= n; }
  }
}

class Out {
  string name; IAudioClient c; IAudioRenderClient r; IAudioMeterInformation m; int keep, tone; public bool Fast; public int KeepMs;
  public Ring Music = new Ring(); public volatile int WantTone; public volatile float Level; public double DeviceMs;
  public Out(IMMDevice d, string n, IntPtr fmt, int keepMs) {
    name = n; KeepMs = keepMs; Fast = keepMs < 40; if (Fast) Music.Slack = Engine.Rate * 30 / 1000;
    c = Au.Act<IAudioClient>(d);
    Au.Ck("Starting " + name, c.Initialize(0, 0x88000000, 2000000, 0, fmt, IntPtr.Zero));
    r = Au.Svc<IAudioRenderClient>(c); m = Au.Act<IAudioMeterInformation>(d);
    int buf; Au.Ck("Starting " + name, c.GetBufferSize(out buf)); keep = Math.Min(buf, Engine.Rate * keepMs / 1000);
    long lat; if (c.GetStreamLatency(out lat) >= 0) DeviceMs = lat / 10000.0;
  }
  // Auto-sync fingerprint: noise unique to this speaker, about 26 dB below the music's own treble so the music hides it
  public const int SentLen = Engine.Rate * 20; public readonly float[] Sent = new float[SentLen]; public long Frames; public readonly List<double[]> Marks = new List<double[]>();
  public volatile bool Pilot; public float[] Noise; float low, env; const float PilotGain = 0.05f;
  float Print(float l, float r) {
    float x = (Math.Abs(l) > Math.Abs(r) ? l : r); low += 0.23f * (x - low); float h = x - low, e = h * h; env += (e - env) * (e > env ? 0.02f : 0.002f);
    float p = Pilot && Noise != null ? Noise[(int)(Frames % Noise.Length)] * (float)Math.Sqrt(env) * PilotGain : 0; Sent[(int)(Frames++ % SentLen)] = p; return p;
  }
  public void Start() { Au.Ck("Starting " + name, c.Start()); }
  public void Stop() { c.Stop(); Marshal.ReleaseComObject(r); Marshal.ReleaseComObject(c); }
  public static int BufferMs(bool bt) { return bt ? 60 + 40 : 22 + 20; } // what Pump and the ring add on top of the device
  public void Pump(float music, int musicMs) {
    Music.Ready(musicMs);
    if (WantTone == 1) { WantTone = 0; tone = Engine.Rate; }
    int pad; Au.Ck(name, c.GetCurrentPadding(out pad)); int n = keep - pad;
    if (n > 0) {
      lock (Marks) { Marks.Add(new[] { Frames, Tuner.Now() + pad * 1000.0 / Engine.Rate }); if (Marks.Count > 8000) Marks.RemoveRange(0, 2000); }
      var o = new float[n * 2];
      for (int i = 0; i < n; i++) {
        float ml, mr; Music.Next(out ml, out mr);
        ml *= music; mr *= music;
        if (tone > 0) { float t = 0.2f * music * (float)Math.Sin(2 * Math.PI * 660 * tone / Engine.Rate) * Math.Min(1f, Math.Min(tone, Engine.Rate - tone) / 1000f); ml = ml * 0.2f + t; mr = mr * 0.2f + t; tone--; }
        float fp = Print(ml, mr); o[2 * i] = ml + fp; o[2 * i + 1] = mr + fp;
      }
      IntPtr p; Au.Ck(name, r.GetBuffer(n, out p)); Marshal.Copy(o, 0, p, o.Length); Au.Ck(name, r.ReleaseBuffer(n, 0));
    }
    float k; m.GetPeakValue(out k); Level = Math.Max(k, Level * 0.97f);
  }
}

class Engine {
  public const int Rate = 48000;
  [DllImport("winmm.dll")] static extern int timeBeginPeriod(int ms);
  [DllImport("winmm.dll")] static extern int timeEndPeriod(int ms);
  [DllImport("avrt.dll", CharSet = CharSet.Unicode)] static extern IntPtr AvSetMmThreadCharacteristics(string t, ref int i);
  [DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
  [DllImport("kernel32.dll")] static extern bool SetProcessInformation(IntPtr h, int cls, int[] info, int size);
  // Sides: 0 left, 1 right, 2 front, 3 back
  public readonly bool[] On = { true, true, false, false }; public readonly int[] Delay = new int[4]; public readonly Out[] Outs = new Out[4]; public readonly Spk[] Sp = new Spk[4];
  public volatile bool Live, Quiet, Auto; public double Goal = double.NaN; /* total delay at which everything last lined up */ public Action<int, string> SideFailed;
  public volatile bool Running;
  volatile bool stop; Thread th; public Action<string> Ended; // null = stopped normally
  public Action<string> SaveRestore, SaveSpare; public volatile Spk Cap;
  public bool AnyOn { get { return On[0] || On[1] || On[2] || On[3]; } }
  public void Start(Spk virt) {
    stop = false; Running = true; Cap = virt;
    th = new Thread(() => { string err = null; try { Run(virt); } catch (Exception x) { err = x.Message; } Array.Clear(Outs, 0, 4); Live = false; Running = false; Ended(err); });
    th.SetApartmentState(ApartmentState.MTA); th.IsBackground = true; th.Start();
  }
  public void Stop() { stop = true; }
  public void StopWait() { stop = true; if (th != null) th.Join(3000); }
  public static bool Connect(Spk s, Func<bool> cancel) {
    if (Au.Active(s.Id)) return true;
    try { Au.Reconnect(s.Id); } catch { }
    for (int i = 0; i < 60 && !Au.Active(s.Id) && !cancel(); i++) Thread.Sleep(250);
    return Au.Active(s.Id);
  }
  static Out Open(Spk s, IntPtr fmt) {
    IMMDevice d; Au.Ck(s.Name, Au.Enum().GetDevice(s.Id, out d)); var o = new Out(d, s.Name, fmt, s.Bt ? 60 : 22);
    try { o.Start(); } catch { try { o.Stop(); } catch { } throw; } return o;
  }
  void Close(int k) { var x = Outs[k]; Outs[k] = null; if (x != null) try { x.Stop(); } catch { } }
  // One speaker dropping out shouldn't stop the others
  void Side(int k, IntPtr fmt, Action<Out> work) {
    if (!On[k]) { if (Outs[k] != null) Close(k); return; }
    try { if (Outs[k] == null) { var made = Open(Sp[k], fmt); made.Noise = AutoSync.Noise[k]; Outs[k] = made; } Outs[k].Pilot = Auto && !Quiet; work(Outs[k]); }
    catch (Exception x) {
      On[k] = false; Close(k); if (!AnyOn) throw;
      SideFailed(k, Sp[k].Name + " dropped out, so it was turned off. The rest keep playing. (" + x.Message + ")");
    }
  }
  void Run(Spk virt) {
    for (int k = 0; k < 4; k++) if (On[k] && !Connect(Sp[k], () => stop)) {
      if (stop) return; throw new Exception(Sp[k].Name + " isn't connected. Turn it on, connect it in Windows Bluetooth settings, or press Turn off to play without it.");
    }
    var e = Au.Enum(); IMMDevice v; Au.Ck("Opening the virtual output", e.GetDevice(virt.Id, out v));
    IntPtr fmt = Marshal.AllocHGlobal(18); // 32-bit float stereo
    Marshal.WriteInt16(fmt, 0, 3); Marshal.WriteInt16(fmt, 2, 2); Marshal.WriteInt32(fmt, 4, Rate); Marshal.WriteInt32(fmt, 8, Rate * 8);
    Marshal.WriteInt16(fmt, 12, 8); Marshal.WriteInt16(fmt, 14, 32); Marshal.WriteInt16(fmt, 16, 0);
    IAudioClient cc = null; string restore = null, spare = null; bool userMute = false; float lastVol = -1;
    // Keep 1 ms timing even when the window is minimized
    timeBeginPeriod(1); try { SetProcessInformation(GetCurrentProcess(), 4, new[] { 1, 4, 0 }, 12); int ti = 0; AvSetMmThreadCharacteristics("Pro Audio", ref ti); } catch { }
    try {
      cc = Au.Act<IAudioClient>(v); Au.Ck("Capturing PC audio", cc.Initialize(0, 0x88020000, 2000000, 0, fmt, IntPtr.Zero));
      var cap = Au.Svc<IAudioCaptureClient>(cc); var vol = Au.Act<IAudioEndpointVolume>(v);
      int hw; bool hwVol = vol.QueryHardwareSupport(out hw) >= 0 && (hw & 1) != 0; // otherwise Windows has already applied the volume to what we capture
      if (!Au.IsVirtual(virt)) {
        float v0; int m0; vol.GetMasterVolumeLevelScalar(out v0); vol.GetMute(out m0); spare = virt.Id + "|" + v0.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + m0; SaveSpare(spare);
        Au.Ck("Muting " + virt.Name, vol.SetMute(1, IntPtr.Zero)); vol.SetMasterVolumeLevelScalar(0.9f, IntPtr.Zero); lastVol = 0.9f;
      }
      for (int k = 0; k < 4; k++) Side(k, fmt, o => { });
      Au.Ck("Capturing PC audio", cc.Start());
      string old = Au.Default(); restore = old == null || old == virt.Id ? Sp[On[1] ? 1 : On[0] ? 0 : On[2] ? 2 : 3].Id : old; SaveRestore(restore);
      Au.SetDefault(virt.Id); Live = true;
      while (!stop) {
        int n; Au.Ck("Capture", cap.GetNextPacketSize(out n));
        while (n > 0) {
          IntPtr p; int f, fl; long x, y; Au.Ck("Capture", cap.GetBuffer(out p, out f, out fl, out x, out y));
          var b = new float[f * 2]; if ((fl & 2) == 0) Marshal.Copy(p, b, 0, b.Length);
          Au.Ck("Capture", cap.ReleaseBuffer(f));
          Out ol = Outs[0], or = Outs[1], of = Outs[2], ob = Outs[3]; bool split = ol != null && or != null; // left and right split the song; every other speaker gets it in full stereo
          for (int i = 0; i < f; i++) {
            float a = b[2 * i], z = b[2 * i + 1], lr = split ? a : z, rl = split ? z : a;
            if (ol != null) ol.Music.Push(a, lr); if (or != null) or.Music.Push(rl, z); if (of != null) of.Music.Push(a, z); if (ob != null) ob.Music.Push(a, z);
          }
          Au.Ck("Capture", cap.GetNextPacketSize(out n));
        }
        float db, sc; int mute; vol.GetMasterVolumeLevel(out db); vol.GetMute(out mute);
        if (spare != null) { // keep the spare output silent, but still obey the PC's volume and mute keys
          vol.GetMasterVolumeLevelScalar(out sc); bool moved = Math.Abs(sc - lastVol) > 0.001f; lastVol = sc;
          if (mute == 0) { vol.SetMute(1, IntPtr.Zero); userMute = !moved && sc < 0.999f && !userMute; } else if (moved) userMute = false;
          mute = userMute ? 1 : 0;
        }
        float g = mute != 0 || Quiet ? 0 : hwVol ? (float)Math.Pow(10, db / 20) : 1f;
        for (int k = 0; k < 4; k++) { int d = Delay[k]; Side(k, fmt, o => o.Pump(g, (o.Fast ? 20 : 40) + d)); }
        Thread.Sleep(2);
      }
    } finally {
      timeEndPeriod(1);
      if (restore != null) try {
        if (!Au.Active(restore)) foreach (var s in Sp) if (s != null && Au.Active(s.Id)) { restore = s.Id; break; }
        Au.SetDefault(restore); SaveRestore("");
      } catch { }
      if (spare != null) try { Thread.Sleep(400); Au.RestoreSpare(spare); SaveSpare(""); } catch { } // after apps have moved off it
      for (int k = 0; k < 4; k++) Close(k);
      try { if (cc != null) { cc.Stop(); Marshal.ReleaseComObject(cc); } } catch { }
      Marshal.FreeHGlobal(fmt);
    }
  }
}

// Times each speaker by playing chirps and listening with a microphone
class Tuner {
  const int R = Engine.Rate, N = R * 3 / 10, Shots = 3;
  IntPtr fmt; IAudioClient mc; IAudioCaptureClient cap; List<float> rec = new List<float>(); List<double[]> marks = new List<double[]>(); float[] ch = new float[N];
  public static double Now() { return System.Diagnostics.Stopwatch.GetTimestamp() * 1000.0 / System.Diagnostics.Stopwatch.Frequency; }
  public static Spk FindMic() { // Bluetooth call mics would drop their speaker to phone quality, so skip them
    var l = Au.List(1).FindAll(m => m.On && !m.HandsFree && !m.Bt && !Au.IsVirtual(m)); string d = Au.Default(1); return l.Find(m => m.Id == d) ?? (l.Count > 0 ? l[0] : null);
  }
  public Tuner(Spk mic) {
    fmt = Marshal.AllocHGlobal(18); Marshal.WriteInt16(fmt, 0, 3); Marshal.WriteInt16(fmt, 2, 2); Marshal.WriteInt32(fmt, 4, R); Marshal.WriteInt32(fmt, 8, R * 8); Marshal.WriteInt16(fmt, 12, 8); Marshal.WriteInt16(fmt, 14, 32); Marshal.WriteInt16(fmt, 16, 0);
    for (int i = 0; i < N; i++) { double t = i / (double)R; ch[i] = (float)(0.35 * Math.Sin(2 * Math.PI * (800 * t + 4200 / 0.6 * t * t)) * Math.Sin(Math.PI * i / N)); }
    IMMDevice d; Au.Ck("Opening the microphone", Au.Enum().GetDevice(mic.Id, out d)); mc = Au.Act<IAudioClient>(d);
    int hr = mc.Initialize(0, 0x88000000, 5000000, 0, fmt, IntPtr.Zero);
    if ((uint)hr == 0x80070005) throw new Exception("Windows is blocking the microphone. Allow desktop apps in Settings > Privacy & security > Microphone.");
    Au.Ck("Opening the microphone", hr); cap = Au.Svc<IAudioCaptureClient>(mc); Au.Ck("Opening the microphone", mc.Start());
  }
  public void Close() { if (mc != null) { mc.Stop(); Marshal.ReleaseComObject(cap); Marshal.ReleaseComObject(mc); mc = null; } Marshal.FreeHGlobal(fmt); }
  void Drain() {
    int n; Au.Ck("Listening", cap.GetNextPacketSize(out n));
    while (n > 0) {
      IntPtr p; int f, fl; long x, q; Au.Ck("Listening", cap.GetBuffer(out p, out f, out fl, out x, out q));
      var b = new float[f * 2]; if ((fl & 2) == 0) Marshal.Copy(p, b, 0, b.Length); Au.Ck("Listening", cap.ReleaseBuffer(f));
      marks.Add(new[] { q / 10000.0, rec.Count }); for (int i = 0; i < f; i++) rec.Add(b[2 * i]);
      Au.Ck("Listening", cap.GetNextPacketSize(out n));
    }
  }
  // Milliseconds from handing sound to this speaker until the mic hears it
  public double Measure(Spk s) {
    IMMDevice d; Au.Ck(s.Name, Au.Enum().GetDevice(s.Id, out d)); var c = Au.Act<IAudioClient>(d); Au.Ck(s.Name, c.Initialize(0, 0x88000000, 2000000, 0, fmt, IntPtr.Zero));
    var r = Au.Svc<IAudioRenderClient>(c); var due = new double[Shots]; rec.Clear(); marks.Clear(); int keep = R * 60 / 1000, warm = R * 12 / 10; long pos = 0;
    try {
      Au.Ck(s.Name, c.Start());
      while (pos < warm + (long)R * Shots + R / 10) {
        int pad; Au.Ck(s.Name, c.GetCurrentPadding(out pad)); int n = keep - pad;
        if (n > 0) {
          double t0 = Now(); var o = new float[n * 2];
          for (int i = 0; i < n; i++, pos++) { long q = pos - warm; if (q < 0) continue; int k = (int)(q / R), m = (int)(q % R); if (k >= Shots) continue; if (m == 0) due[k] = t0 + (pad + i) * 1000.0 / R; if (m < N) o[2 * i] = o[2 * i + 1] = ch[m]; }
          IntPtr p; Au.Ck(s.Name, r.GetBuffer(n, out p)); Marshal.Copy(o, 0, p, o.Length); Au.Ck(s.Name, r.ReleaseBuffer(n, 0));
        }
        Drain(); Thread.Sleep(3);
      }
    } finally { c.Stop(); Marshal.ReleaseComObject(r); Marshal.ReleaseComObject(c); }
    var x = rec.ToArray(); var ok = new List<double>();
    for (int k = 0; k < Shots; k++) {
      var mk = marks.FindLast(z => z[0] <= due[k]); if (mk == null) continue;
      int st = (int)(mk[1] + (due[k] - mk[0]) * R / 1000), at = 0, cnt = 0; double best = 0, sum = 0;
      for (int lag = 0; lag < R * 65 / 100 && st + lag + N < x.Length; lag += 2) { double v = 0; for (int i = 0; i < N; i += 4) v += x[st + lag + i] * ch[i]; v = Math.Abs(v); sum += v; cnt++; if (v > best) { best = v; at = lag; } }
      if (cnt > 0 && best > 7 * sum / cnt) ok.Add(at * 1000.0 / R);
    }
    ok.Sort(); // need two chirps that agree
    for (int i = 0; i + 1 < ok.Count; i++) if (ok[i + 1] - ok[i] < 15) return ok.Count == 3 && ok[2] - ok[0] < 30 ? ok[1] : (ok[i] + ok[i + 1]) / 2;
    throw new Exception("Couldn't hear " + s.Name + " clearly. Turn it up or move the microphone closer, then press Sync again.");
  }
}

// Keeps speakers lined up while music plays, by finding each speaker's fingerprint in what the microphone hears
class AutoSync {
  const int R = Engine.Rate, N = 65536, MaxLag = R * 8 / 10, B = N - MaxLag, Blocks = 22, Need = B * Blocks + MaxLag + R / 2;
  public static readonly float[][] Noise = MakeNoise();
  static double[] cs, sn;
  readonly Engine en; readonly Spk mic; volatile bool stop; readonly float[] rec = new float[R * 20]; long got; readonly List<double[]> marks = new List<double[]>();
  public Action<string> Status, Failed; public Action<int[]> Apply; double[] last; volatile bool busy; readonly double[][] memory = new double[4][]; readonly double[] seen = new double[4];
  public AutoSync(Engine e, Spk m) { en = e; mic = m; }
  public void Start() { var t = new Thread(Listen); t.SetApartmentState(ApartmentState.MTA); t.IsBackground = true; t.Start(); }
  public void Stop() { stop = true; en.Auto = false; }

  static void Fft(double[] re, double[] im, bool inv) {
    int n = re.Length; if (cs == null) { var c = new double[n / 2]; var q = new double[n / 2]; for (int i = 0; i < n / 2; i++) { c[i] = Math.Cos(2 * Math.PI * i / n); q[i] = Math.Sin(2 * Math.PI * i / n); } sn = q; cs = c; }
    for (int i = 1, j = 0; i < n; i++) { int b = n >> 1; for (; (j & b) != 0; b >>= 1) j ^= b; j ^= b; if (i < j) { double t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; } }
    for (int len = 2; len <= n; len <<= 1) {
      int h = len / 2, st = n / len;
      for (int i = 0; i < n; i += len) for (int k = 0, t = 0; k < h; k++, t += st) {
        double c = cs[t], d = inv ? sn[t] : -sn[t]; int a = i + k, b = a + h; double x = re[b] * c - im[b] * d, y = re[b] * d + im[b] * c;
        re[b] = re[a] - x; im[b] = im[a] - y; re[a] += x; im[a] += y;
      }
    }
  }
  const int Lo = (int)(2000L * N / R), Hi = (int)(8000L * N / R);
  static float[][] MakeNoise() { // four unrelated 2-8 kHz noise loops
    var all = new float[4][];
    for (int k = 0; k < 4; k++) {
      var rnd = new Random(7001 + 97 * k); var re = new double[N]; var im = new double[N];
      for (int i = Lo; i < Hi; i++) { double p = rnd.NextDouble() * 2 * Math.PI; re[i] = Math.Cos(p); im[i] = Math.Sin(p); re[N - i] = re[i]; im[N - i] = -im[i]; }
      Fft(re, im, true); double e = 0; foreach (var v in re) e += v * v; e = Math.Sqrt(e / N); all[k] = new float[N]; for (int i = 0; i < N; i++) all[k][i] = (float)(re[i] / e);
    }
    return all;
  }
  // Straight-line fit of time against sample number; smooths out the 10 ms steps Windows reports in
  static double[] Fit(List<double[]> m) {
    double n = m.Count, x0 = m[0][0], y0 = m[0][1], sx = 0, sy = 0, xx = 0, xy = 0; foreach (var p in m) { double x = p[0] - x0, y = p[1] - y0; sx += x; sy += y; xx += x * x; xy += x * y; }
    double k = (n * xy - sx * sy) / (n * xx - sx * sx); return new[] { x0, y0 + (sy - k * sx) / n, k };
  }
  static double At(double[] f, double ms) { return f[0] + (ms - f[1]) / f[2]; }

  void Listen() {
    IAudioClient mc = null; IAudioCaptureClient cap = null; IntPtr fmt = Marshal.AllocHGlobal(18);
    try {
      Marshal.WriteInt16(fmt, 0, 3); Marshal.WriteInt16(fmt, 2, 2); Marshal.WriteInt32(fmt, 4, R); Marshal.WriteInt32(fmt, 8, R * 8); Marshal.WriteInt16(fmt, 12, 8); Marshal.WriteInt16(fmt, 14, 32); Marshal.WriteInt16(fmt, 16, 0);
      IMMDevice d; Au.Ck("Opening the microphone", Au.Enum().GetDevice(mic.Id, out d)); mc = Au.Act<IAudioClient>(d);
      int hr = mc.Initialize(0, 0x88000000, 10000000, 0, fmt, IntPtr.Zero);
      if ((uint)hr == 0x80070005) throw new Exception("Windows is blocking the microphone. Allow desktop apps in Settings > Privacy & security > Microphone.");
      Au.Ck("Opening the microphone", hr); cap = Au.Svc<IAudioCaptureClient>(mc); Au.Ck("Opening the microphone", mc.Start());
      long from = 0; string sides = "";
      while (!stop) {
        int n; Au.Ck("The microphone", cap.GetNextPacketSize(out n));
        while (n > 0) {
          IntPtr p; int f, fl; long x, q; Au.Ck("The microphone", cap.GetBuffer(out p, out f, out fl, out x, out q)); var b = new float[f * 2]; if ((fl & 2) == 0) Marshal.Copy(p, b, 0, b.Length); Au.Ck("The microphone", cap.ReleaseBuffer(f));
          marks.Add(new[] { got, q / 10000.0 }); if (marks.Count > 3000) marks.RemoveRange(0, 800); for (int i = 0; i < f; i++) rec[(int)(got++ % rec.Length)] = b[2 * i];
          Au.Ck("The microphone", cap.GetNextPacketSize(out n));
        }
        string now = ""; for (int k = 0; k < 4; k++) now += en.Outs[k] == null ? "-" : en.Outs[k].GetHashCode() + ",";
        bool ready = en.Live && !en.Quiet; en.Auto = ready;
        if (now != sides && sides != "" && en.Live && !en.Quiet) en.Goal = double.NaN;
        if (!ready || now != sides) { sides = now; from = got; last = null; if (!busy) Array.Clear(memory, 0, 4); Status(en.Live ? "Listening..." : "Waiting for Start"); } // start over after any change
        if (ready && !busy && got - from >= Need + R / 2) {
          from = got - MaxLag; busy = true; var snap = Snap(); var t = new Thread(() => { try { Analyse(snap); } catch (Exception x) { Log("error " + x); } busy = false; }); t.Priority = ThreadPriority.BelowNormal; t.IsBackground = true; t.Start();
        }
        Thread.Sleep(20);
      }
    } catch (Exception x) { if (!stop) Failed(x.Message); }
    finally { en.Auto = false; try { if (mc != null) { mc.Stop(); Marshal.ReleaseComObject(mc); } } catch { } Marshal.FreeHGlobal(fmt); }
  }
  class Shot { public float[] Mic; public double T0; public double[] MicFit; public long MicFrom; public float[][] Ref = new float[4][]; public bool[] On = new bool[4]; }
  Shot Snap() {
    var s = new Shot(); long a = got - Need; var mm = marks.FindAll(m => m[0] >= a); s.MicFit = Fit(mm); s.MicFrom = a; s.Mic = new float[Need]; for (int i = 0; i < Need; i++) s.Mic[i] = rec[(int)((a + i) % rec.Length)];
    s.T0 = s.MicFit[1] + (a - s.MicFit[0]) * s.MicFit[2] + 5;
    for (int k = 0; k < 4; k++) {
      var o = en.Outs[k]; if (o == null) continue; List<double[]> om; lock (o.Marks) om = o.Marks.FindAll(m => m[1] >= s.T0 - 500); if (om.Count < 50) continue;
      var f = Fit(om); long st = (long)Math.Round(At(f, s.T0)); if (st < 0 || o.Frames - st > Out.SentLen - R || o.Frames - st < B * Blocks) continue;
      s.On[k] = true; s.Ref[k] = new float[B * Blocks]; for (int b = 0; b < Blocks; b++) { long q = (long)Math.Round(At(f, s.T0 + b * (B * 1000.0 / R))); for (int i = 0; i < B; i++, q++) s.Ref[k][b * B + i] = Math.Abs(o.Sent[(int)(q % Out.SentLen)]) > 1e-7f ? Noise[k][(int)(q % N)] : 0; }
    }
    return s;
  }
  static void Log(string t) { string f = Environment.GetEnvironmentVariable("SPEAKERPAIR_LOG"); if (f != null) try { File.AppendAllText(f, DateTime.Now.ToString("T") + " " + t + Environment.NewLine); } catch { } }
  void Analyse(Shot s) {
    var sum = new double[4][]; var energy = new double[4]; for (int k = 0; k < 4; k++) sum[k] = new double[MaxLag];
    double[] mr = new double[N], mi = new double[N], rr = new double[N], ri = new double[N], mag = new double[N / 2 + 1], mag2 = new double[N];
    for (int b = 0; b < Blocks && !stop; b++) {
      int at = (int)Math.Round(At(s.MicFit, s.T0 + b * (B * 1000.0 / R)) - s.MicFrom); if (at < 0 || at + N > s.Mic.Length) continue;
      for (int i = 0; i < N; i++) { mr[i] = s.Mic[at + i]; mi[i] = 0; } Fft(mr, mi, false);
      // flatten the spectrum so loud notes don't swamp the fingerprints
      for (int i = 0; i <= N / 2; i++) mag[i] = mr[i] * mr[i] + mi[i] * mi[i]; double run = 0; const int W = 24; for (int i = Lo - W; i < Lo + W; i++) run += mag[i];
      var wt = new double[Hi - Lo]; for (int i = Lo; i < Hi; i++) { run += mag[i + W] - mag[i - W]; wt[i - Lo] = 1 / Math.Sqrt(run / (2 * W) + 1e-15); }
      for (int i = 0; i < N; i++) { if (i >= Lo && i < Hi) { mr[i] *= 2 * wt[i - Lo]; mi[i] *= 2 * wt[i - Lo]; } else mr[i] = mi[i] = 0; } Fft(mr, mi, true);
      const int E = 120; run = 0; for (int i = 0; i < N; i++) mag2[i] = mr[i] * mr[i] + mi[i] * mi[i]; for (int i = 0; i < E; i++) run += mag2[i]; double all = 0; foreach (var v in mag2) all += v; all /= N;
      for (int i = 0; i < N; i++) { if (i + E < N) run += mag2[i + E]; if (i - E - 1 >= 0) run -= mag2[i - E - 1]; mr[i] /= Math.Sqrt(Math.Max(run, 0) / (2 * E + 1) + all * 1e-3); mi[i] = 0; } Fft(mr, mi, false);
      for (int k = 0; k < 4; k++) {
        if (!s.On[k]) continue; double e = 0; for (int i = 0; i < N; i++) { rr[i] = i < B ? s.Ref[k][b * B + i] : 0; ri[i] = 0; e += rr[i] * rr[i]; } energy[k] += e; if (e < 1e-9) continue;
        Fft(rr, ri, false);
        for (int i = 0; i <= N / 2; i++) { if (i < Lo || i >= Hi) { rr[i] = ri[i] = 0; } else { double x = mr[i] * rr[i] + mi[i] * ri[i], y = mi[i] * rr[i] - mr[i] * ri[i]; rr[i] = x; ri[i] = y; } }
        for (int i = N / 2 + 1; i < N; i++) rr[i] = ri[i] = 0; // one-sided, so the result's size is the envelope
        Fft(rr, ri, true); for (int i = 0; i < MaxLag; i++) sum[k][i] += (rr[i] * rr[i] + ri[i] * ri[i]) / e;
      }
    }
    var lat = new double[4]; var before = (double[])seen.Clone(); int heard = 0, on = 0; bool music = false; string log = "";
    for (int k = 0; k < 4; k++) {
      lat[k] = double.NaN; if (!s.On[k]) continue; on++; if (energy[k] > B * 2) music = true;
      double peak = 0; foreach (var v in sum[k]) peak += v; peak /= MaxLag; var now = new double[MaxLag]; if (peak <= 0) continue;
      for (int i = 0; i < MaxLag; i++) now[i] = sum[k][i] / peak + (memory[k] != null ? 0.6 * memory[k][i] : 0); memory[k] = now;
      const int H = 24, V = 960; var cum = new double[MaxLag + 1]; for (int i = 0; i < MaxLag; i++) cum[i + 1] = cum[i] + now[i];
      double mean = 0, sq = 0, best = -1e9; int pos = 0, c = 0;
      for (int i = H; i + H < MaxLag; i++) { int a = Math.Max(0, i - V), z0 = Math.Min(MaxLag, i + V); double q = (cum[i + H] - cum[i - H]) / (2 * H) - (cum[z0] - cum[a]) / (z0 - a); mean += q; sq += q * q; c++; if (q > best) { best = q; pos = i; } }
      mean /= c; double z = (best - mean) / Math.Sqrt(Math.Max(1e-30, sq / c - mean * mean)), ms = pos * 1000.0 / R; log += "  " + k + ": " + ms.ToString("F1") + "ms z=" + z.ToString("F1");
      if (z > 9 || (z > 6.5 && Math.Abs(seen[k] - ms) < 4) || (z > 5 && Math.Abs(seen[k] - ms) < 1.5)) { lat[k] = ms; heard++; } seen[k] = ms;
    }
    Log(log); if (stop || en.Quiet) return;
    if (!music) { Status("Waiting for music"); last = null; return; }
    bool known = !double.IsNaN(en.Goal); if (heard < (known ? 1 : 2)) { Status("Can't hear enough speakers"); return; }
    var prev = last; last = lat; double lo = 1e9, hi = -1e9, top = 0; bool agree = prev != null; var total = new double[4];
    for (int k = 0; k < 4; k++) if (!double.IsNaN(lat[k])) {
      var sp = en.Sp[k]; total[k] = lat[k] + Out.BufferMs(sp.Bt); double arr = total[k] + en.Delay[k]; lo = Math.Min(lo, arr); hi = Math.Max(hi, arr); top = Math.Max(top, total[k]);
      if (Math.Abs(before[k] - lat[k]) > 8) agree = false; // "before" also remembers speakers that were only just too faint to count
    }
    string some = heard < on ? " (" + heard + " of " + on + " heard)" : "";
    bool together = hi - lo <= 15;
    if (together && (heard > 1 || Math.Abs(hi - en.Goal) <= 15)) { if (heard == on || heard > 2) en.Goal = (lo + hi) / 2; Status("In sync" + some); return; }
    if (!agree) { Status("Checking a slip..."); return; } // act only when two checks in a row agree
    var set = new int[4]; for (int k = 0; k < 4; k++) set[k] = -1;
    if (heard == on) { for (int k = 0; k < 4; k++) if (s.On[k]) set[k] = (int)Math.Min(800, Math.Round(top - total[k])); en.Goal = top; } // smallest possible delays
    else { // some can't be heard: only bring stragglers back to where most of the others are
      var arr = new List<double>(); for (int k = 0; k < 4; k++) if (!double.IsNaN(lat[k])) arr.Add(total[k] + en.Delay[k]); arr.Sort(); double goal = 0; int most = 0;
      foreach (double x in arr) { var near = arr.FindAll(y => Math.Abs(y - x) <= 15); if (near.Count > most) { most = near.Count; goal = near[near.Count / 2]; } }
      if (known) goal = en.Goal; // we know where the others are even if they are hard to hear
      else if (most < 2 || most * 2 <= on - 1) { Status("Slip found, but can't hear" + Environment.NewLine + "enough speakers to fix it"); return; }
      double lift = 0; for (int k = 0; k < 4; k++) if (!double.IsNaN(lat[k])) lift = Math.Max(lift, total[k] - goal); // slower than the rest: everyone else has to wait
      if (lift < 2) lift = 0; en.Goal = goal + lift;
      for (int k = 0; k < 4; k++) if (s.On[k]) { bool off = !double.IsNaN(lat[k]) && Math.Abs(total[k] + en.Delay[k] - goal) > 5; set[k] = (int)Math.Max(0, Math.Min(800, Math.Round(off ? goal + lift - total[k] : en.Delay[k] + lift))); }
    }
    Log("adjust " + string.Join(",", Array.ConvertAll(set, v => v.ToString()))); Apply(set); Status("Corrected " + DateTime.Now.ToString("t") + some);
  }
}

class Main : Form {
  static string cfgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.txt");
  Dictionary<string, string> cfg = new Dictionary<string, string>();
  Engine en = new Engine(); List<Spk> all = new List<Spk>(); string sig = ""; bool filling;
  ComboBox[] box = new ComboBox[4]; Label[] st = new Label[4], dl = new Label[4]; ProgressBar[] lv = new ProgressBar[4]; TrackBar[] tb = new TrackBar[4]; Button[] test = new Button[4], pw = new Button[4]; bool[] busy = new bool[4];
  static string[] Side = { "Left", "Right", "Front", "Back" };
  TrackBar[] vb = new TrackBar[4]; Label[] vl = new Label[4]; DateTime[] touched = new DateTime[4]; bool syncing;
  Button go, swap, sync; bool tuning; CheckBox au; Label aus; AutoSync auto; Label msg; System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer(); int n;
  string G(string k) { string v; return cfg.TryGetValue(k, out v) ? v : ""; }
  void Save() { lock (cfg) { var o = new List<string>(); foreach (var p in cfg) o.Add(p.Key + "=" + p.Value); File.WriteAllLines(cfgPath, o.ToArray()); } }
  T Add<T>(T c, int x, int y, int w, int h, string text) where T : Control { c.SetBounds(x, y, w, h); if (text != null) c.Text = text; Controls.Add(c); return c; }
  public Main() {
    Text = "Speaker Pair"; Font = new Font("Segoe UI", 9.5f); BackColor = Color.White; ClientSize = new Size(1260, 436);
    FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
    AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
    var bmp = new Bitmap(32, 32); using (var g = Graphics.FromImage(bmp)) { g.FillRectangle(Brushes.SteelBlue, 1, 3, 14, 26); g.FillRectangle(Brushes.DarkOrange, 17, 3, 14, 26); g.FillEllipse(Brushes.White, 3, 14, 10, 10); g.FillEllipse(Brushes.White, 19, 14, 10, 10); }
    Icon = Icon.FromHandle(bmp.GetHicon());
    if (File.Exists(cfgPath)) foreach (var s in File.ReadAllLines(cfgPath)) { int i = s.IndexOf('='); if (i > 0) cfg[s.Substring(0, i)] = s.Substring(i + 1); }
    for (int i = 0; i < 4; i++) {
      int k = i, x = new[] { 20, 660, 340, 980 }[i]; string side = Side[i];
      Add(new Label(), x, 16, 260, 28, side + " speaker").Font = new Font("Segoe UI Semibold", 13f);
      box[i] = Add(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = side + " speaker" }, x, 50, 260, 28, null);
      box[i].SelectedIndexChanged += (o, e) => { if (!filling) { Remember(k); ShowState(); } };
      st[i] = Add(new Label(), x, 84, 160, 22, "");
      pw[i] = Add(new Button { AccessibleName = side + " on or off" }, x + 164, 80, 97, 28, "");
      pw[i].Click += (o, e) => Power(k); SetOn(k, k >= 2 ? G("on" + k) == "1" : G("on" + i) != "0");
      lv[i] = Add(new ProgressBar { Maximum = 100, Style = ProgressBarStyle.Continuous, AccessibleName = side + " level" }, x, 112, 260, 12, null);
      test[i] = Add(new Button { Enabled = false }, x, 136, 260, 32, "Test " + side.ToLower());
      test[i].Click += (o, e) => { var t = en.Outs[k]; if (t != null) t.WantTone = 1; };
      vl[i] = Add(new Label(), x, 182, 260, 22, "");
      vb[i] = Add(new TrackBar { Maximum = 100, TickFrequency = 10, SmallChange = 2, LargeChange = 10, Enabled = false, AccessibleName = side + " volume" }, x, 204, 260, 45, null);
      vb[i].ValueChanged += (o, e) => {
        vl[k].Text = "Volume: " + vb[k].Value + "%"; var s = box[k].SelectedItem as Spk; if (syncing || s == null || !s.On) return;
        touched[k] = DateTime.Now; try { Au.SetVol(s.Id, vb[k].Value); } catch (Exception x2) { msg.ForeColor = Color.Firebrick; msg.Text = s.Name + ": " + x2.Message; }
      };
      dl[i] = Add(new Label(), x, 246, 260, 22, "");
      tb[i] = Add(new TrackBar { Maximum = 800, TickFrequency = 50, SmallChange = 5, LargeChange = 20, AccessibleName = side + " delay" }, x, 268, 260, 45, null);
      int d; int.TryParse(G("delay" + i), out d); tb[i].Value = Math.Max(0, Math.Min(800, d));
      tb[i].ValueChanged += (o, e) => { Delays(); cfg["delay" + k] = tb[k].Value.ToString(); Save(); };
    }
    swap = Add(new Button(), 1060, 326, 180, 46, "Swap left and right");
    swap.Click += (o, e) => { filling = true; var a = box[0].SelectedItem; box[0].SelectedItem = box[1].SelectedItem; box[1].SelectedItem = a; filling = false;
      bool w = en.On[0]; SetOn(0, en.On[1]); SetOn(1, w); int t = tb[0].Value; tb[0].Value = tb[1].Value; tb[1].Value = t; Remember(0); Remember(1); ShowState(); };
    go = Add(new Button(), 20, 326, 828, 46, "Start"); go.Font = new Font("Segoe UI Semibold", 12f);
    go.Click += (o, e) => Toggle();
    sync = Add(new Button(), 864, 326, 180, 46, "Sync"); sync.Font = go.Font; sync.Click += (o, e) => Tune();
    msg = Add(new Label(), 20, 382, 1010, 44, "Pick your speakers, then press Start."); msg.ForeColor = Color.Black;
    en.SideFailed = (k, t) => { try { BeginInvoke((Action)(() => { SetOn(k, false); msg.ForeColor = Color.Firebrick; msg.Text = t; ShowState(); })); } catch { } };
    au = Add(new CheckBox(), 1062, 380, 178, 26, "Auto-sync"); aus = Add(new Label { ForeColor = Color.DimGray }, 1060, 406, 190, 24, "");
    au.CheckedChanged += (o, e) => AutoToggle();
    en.SaveRestore = s => { lock (cfg) cfg["restore"] = s; Save(); };
    en.SaveSpare = s => { lock (cfg) cfg["spare"] = s; Save(); };
    en.Ended = err => { try { BeginInvoke((Action)(() => { msg.ForeColor = err == null ? Color.Black : Color.Firebrick; msg.Text = err ?? "Stopped. Sound is back on your normal output."; ShowState(); })); } catch { } };
    Delays(); Reload();
    // If the app was killed last time, put the normal output back
    try { if (G("restore") != "" && (Au.Default() == G("cap") || all.Exists(t => Au.IsVirtual(t) && t.Id == Au.Default())) && Au.Active(G("restore"))) Au.SetDefault(G("restore")); } catch { }
    try { if (G("spare") != "") { Au.RestoreSpare(G("spare")); en.SaveSpare(""); } } catch { }
    tick.Interval = 50; tick.Tick += (o, e) => {
      for (int i = 0; i < 4; i++) { var x = en.Outs[i]; lv[i].Value = x == null ? 0 : (int)Math.Min(100, x.Level * 100); }
      if (++n % 40 == 0 && !box[0].DroppedDown && !box[1].DroppedDown && !box[2].DroppedDown && !box[3].DroppedDown) Reload();
      if (n % 5 == 0) ShowState(); if (n % 10 == 0) Volumes();
    }; tick.Start();
    FormClosing += (o, e) => { if (auto != null) auto.Stop(); tick.Stop(); en.StopWait(); };
  }
  bool On(int k) { return en.On[k]; }
  void SetOn(int k, bool v) { en.On[k] = v; string t = v ? "1" : "0"; if (G("on" + k) != t) { lock (cfg) cfg["on" + k] = t; Save(); } }
  string Clash(int k, Spk s) {
    if (en.Running && en.Cap != null && en.Cap.Id == s.Id) return s.Name + " is being used silently to split the sound. Press Stop, turn this side on, then press Start.";
    for (int j = 0; j < 4; j++) { var o = box[j].SelectedItem as Spk; if (j != k && (On(j) || busy[j]) && o != null && o.Id == s.Id) return s.Name + " is already used for " + Side[j].ToLower() + ". Pick a different speaker."; }
    return null;
  }
  void Power(int k) {
    if (On(k)) {
      if (!On((k + 1) % 4) && !On((k + 2) % 4) && !On((k + 3) % 4)) { msg.ForeColor = Color.Firebrick; msg.Text = "This is the only speaker on. Press Stop to turn everything off."; return; }
      SetOn(k, false); msg.Text = ""; ShowState(); return;
    }
    var s = box[k].SelectedItem as Spk; msg.ForeColor = Color.Black;
    if (!en.Running) { SetOn(k, true); ShowState(); return; }
    string bad = s == null ? "Pick a speaker for " + Side[k].ToLower() + " first, then press Turn on." : Clash(k, s);
    if (bad != null) { msg.ForeColor = Color.Firebrick; msg.Text = bad; return; }
    busy[k] = true; ShowState(); // connecting can take a while, so keep the other speaker playing meanwhile
    var th = new Thread(() => { bool ok = false; try { ok = Engine.Connect(s, () => !en.Running); } catch { }
      try { BeginInvoke((Action)(() => { busy[k] = false; if (ok) { en.Sp[k] = s; SetOn(k, true); msg.Text = ""; } else { msg.ForeColor = Color.Firebrick; msg.Text = s.Name + " isn't connected. Check that it's on, then try again."; } ShowState(); })); } catch { } });
    th.SetApartmentState(ApartmentState.MTA); th.IsBackground = true; th.Start();
  }
  // Follow volume changes made in Windows or on the speaker itself, but not while the slider is being moved
  void Volumes() {
    for (int i = 0; i < 4; i++) {
      var s = box[i].SelectedItem as Spk; bool ok = s != null && s.On;
      if (ok && !vb[i].Capture && (DateTime.Now - touched[i]).TotalSeconds > 1) try {
        int v = Math.Max(0, Math.Min(100, Au.GetVol(s.Id))); syncing = true; vb[i].Value = v; vl[i].Text = "Volume: " + v + "%";
      } catch { ok = false; } finally { syncing = false; }
      if (!ok) vl[i].Text = "Volume"; if (vb[i].Enabled != ok) vb[i].Enabled = ok;
    }
  }
  void Delays() {
    for (int i = 0; i < 4; i++) if (tb[i] != null) en.Delay[i] = tb[i].Value;
    for (int i = 0; i < 4; i++) dl[i].Text = "Delay: " + tb[i].Value + " ms";
  }
  void Remember(int i) { var s = box[i].SelectedItem as Spk; if (s != null) { cfg["id" + i] = s.Id; cfg["name" + i] = s.Name; Save(); } }
  void Reload() {
    List<Spk> a; try { a = Au.List(0); } catch (Exception x) { msg.Text = x.Message; return; }
    string g = ""; foreach (var s in a) g += s.Id + s.Name + s.On + ";"; if (g == sig) return; sig = g; all = a;
    filling = true;
    for (int i = 0; i < 4; i++) {
      box[i].Items.Clear(); Spk pick = null;
      foreach (var s in a) { if (Au.IsVirtual(s) || s.HandsFree) continue; box[i].Items.Add(s); if (s.Id == G("id" + i)) pick = s; }
      if (pick == null) foreach (Spk s in box[i].Items) if (s.Name == G("name" + i)) pick = s; // re-pairing changes the id
      box[i].SelectedItem = pick;
    }
    filling = false;
    ShowState();
  }
  void ShowState() {
    bool run = en.Running, live = en.Live;
    for (int i = 0; i < 4; i++) {
      var s = box[i].SelectedItem as Spk; string t = busy[i] ? "Connecting..." : !On(i) ? "Off" : s == null ? "No speaker chosen" : s.On ? "\u25CF Connected" : "\u25CB Not connected";
      if (st[i].Text != t) st[i].Text = t; st[i].ForeColor = !On(i) ? Color.Gray : s != null && s.On ? Color.ForestGreen : Color.Firebrick;
      tb[i].Enabled = !tuning && !au.Checked; box[i].Enabled = !tuning && !busy[i] && (!run || !On(i)); // a side that is off can be changed while playing
       test[i].Enabled = live && On(i) && !tuning; string q = On(i) ? "Turn off" : "Turn on"; if (pw[i].Text != q) pw[i].Text = q; pw[i].Enabled = !busy[i] && !tuning;
    }
    go.Enabled = !tuning; sync.Enabled = !tuning && !busy[0] && !busy[1] && !busy[2] && !busy[3]; string sy = tuning ? "Syncing..." : "Sync"; if (sync.Text != sy) sync.Text = sy;
    swap.Enabled = !tuning && !run && !busy[0] && !busy[1] && !busy[2] && !busy[3]; string b = live ? "Stop" : run ? "Connecting... (click to cancel)" : "Start"; if (go.Text != b) go.Text = b;
    string pl = On(0) && On(1) ? "Playing in stereo" + (On(2) && On(3) ? ", with the whole song in stereo in front and back" : On(2) ? ", with the whole song in stereo in front" : On(3) ? ", with the whole song in stereo at the back" : "") + ". If one speaker sounds early, press Sync." : "Playing the whole song in stereo on every speaker that is on.";
    pl += " Closing this window stops it.";
    if (live && !tuning && msg.ForeColor == Color.Black && msg.Text != pl) msg.Text = pl;
  }
  void AutoToggle() {
    if (auto != null) { auto.Stop(); auto = null; } aus.Text = ""; ShowState(); if (!au.Checked) return;
    Spk m = null; try { m = Tuner.FindMic(); } catch { }
    if (m == null) { au.Checked = false; msg.ForeColor = Color.Firebrick; msg.Text = "Auto-sync needs a wired microphone to listen with. Plug in your headset, then try again."; return; }
    var a = new AutoSync(en, m); auto = a; Action<Action> ui = f => { try { BeginInvoke((Action)(() => { if (auto == a) f(); })); } catch { } };
    a.Status = t => ui(() => aus.Text = t); a.Failed = t => ui(() => { au.Checked = false; msg.ForeColor = Color.Firebrick; msg.Text = "Auto-sync stopped. " + t; });
    a.Apply = v => ui(() => { for (int k = 0; k < 4; k++) if (v[k] >= 0 && On(k)) tb[k].Value = v[k]; }); a.Start();
  }
  void Tune() {
    var sides = new List<int>(); var sp = new Spk[4]; string bad = null;
    for (int k = 0; k < 4; k++) if (On(k)) { sp[k] = box[k].SelectedItem as Spk; if (sp[k] != null && sp[k].On) { sides.Add(k); bad = bad ?? Clash(k, sp[k]); } }
    Spk mic = null; try { mic = Tuner.FindMic(); } catch { }
    if (bad == null && sides.Count < 2) bad = "Turn on at least two connected speakers to sync them.";
    if (bad == null && mic == null) bad = "Sync needs a wired microphone to listen with. Plug in your headset, then try again.";
    if (bad != null) { msg.ForeColor = Color.Firebrick; msg.Text = bad; return; }
    tuning = true; en.Quiet = true; msg.ForeColor = Color.SteelBlue; msg.Text = "Getting ready..."; ShowState();
    var th = new Thread(() => {
      string err = null; var total = new double[4]; double max = 0; Tuner t = null;
      try {
        t = new Tuner(mic);
        foreach (int k in sides) { string m = "Listening to " + sp[k].Name + " with the " + mic.Name + " mic. Please keep quiet..."; BeginInvoke((Action)(() => msg.Text = m)); total[k] = t.Measure(sp[k]) + Out.BufferMs(sp[k].Bt); max = Math.Max(max, total[k]); }
      } catch (Exception x) { err = x.Message; } finally { try { if (t != null) t.Close(); } catch { } en.Quiet = false; }
      try { BeginInvoke((Action)(() => {
        tuning = false; msg.ForeColor = err == null ? Color.ForestGreen : Color.Firebrick;
        if (err == null) { en.Goal = max; string res = ""; foreach (int k in sides) { tb[k].Value = (int)Math.Min(800, Math.Round(max - total[k])); res += (res == "" ? "" : ", ") + Side[k].ToLower() + " " + tb[k].Value + " ms"; } msg.Text = "Synced: " + res + ". You can still fine-tune the sliders by hand."; }
        else msg.Text = err + " Delays were not changed."; ShowState(); })); } catch { }
    });
    th.SetApartmentState(ApartmentState.MTA); th.IsBackground = true; th.Start();
  }
  void Toggle() {
    if (en.Running) { en.Stop(); return; }
    string bad = null;
    for (int k = 0; k < 4 && bad == null; k++) { en.Sp[k] = box[k].SelectedItem as Spk; if (On(k)) bad = en.Sp[k] == null ? "Pick a speaker for " + Side[k].ToLower() + ", or turn it off." : Clash(k, en.Sp[k]); }
    Spk v = bad != null ? null : Au.FindCapture(all, s => { for (int k = 0; k < 4; k++) if (On(k) && en.Sp[k].Id == s.Id) return true; return false; });
    if (bad == null && v == null) {
      bad = "Speaker Pair needs one wired output that isn't picked as a speaker. Turn one off, or install VB-CABLE and restart the PC.";
      if (MessageBox.Show(this, "Speaker Pair needs one extra output to work through, such as your laptop speakers or a monitor. It keeps that output silent.\n\nEvery wired output is in use, so either turn one off, or install VB-CABLE, a free virtual output made by VB-Audio.\n\nOpen the VB-CABLE download page?", "One more output needed", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        try { System.Diagnostics.Process.Start("https://vb-audio.com/Cable/"); } catch { }
    }
    if (bad != null) { msg.ForeColor = Color.Firebrick; msg.Text = bad; return; }
    msg.ForeColor = Color.Black; msg.Text = "Starting..."; cfg["cap"] = v.Id; en.Start(v); ShowState();
  }
  [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  public static void Go() {
    bool first; using (new Mutex(true, "SpeakerPairApp", out first)) {
      if (!first) { var h = FindWindow(null, "Speaker Pair"); if (h != IntPtr.Zero) { ShowWindow(h, 9); SetForegroundWindow(h); } return; }
      SetProcessDPIAware(); Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Main());
    }
  }
}
static class Entry { [STAThread] static void Main() { global::Main.Go(); } }
