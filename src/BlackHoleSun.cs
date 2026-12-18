// Black Hole Sun: a small Windows host that shows the ASTRA XI page (page\index.html) full screen.
//   /s          run            /p <hwnd>   picture in the settings dialog
//   /c          settings (there are none, so it says so)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly: AssemblyTitle("Black Hole Sun")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Program
{
    // The .scr can be started through a short 8.3 path, so ask for the real folder.
    public static readonly string Folder =
        Path.GetDirectoryName(Path.GetFullPath(Assembly.GetExecutingAssembly().Location));

    [STAThread]
    static void Main(string[] args)
    {
        Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); // per monitor, v2
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Windows passes "/s", "/p 1234", "/p:1234", "/c:1234" or nothing at all.
        string first = args.Length > 0 ? args[0].Trim().ToLowerInvariant() : "/c";
        string mode = first.Length >= 2 ? first.Substring(0, 2).Replace('-', '/') : "/c";

        if (mode == "/s") Application.Run(new SaverContext());
        else if (mode == "/p")
        {
            string handle = first.Length > 3 ? first.Substring(3) : args.Length > 1 ? args[1] : "";
            long parent;
            if (long.TryParse(handle, out parent))
                using (var preview = new Preview(new IntPtr(parent))) { preview.CreateControl(); Application.Run(); }
        }
        else MessageBox.Show(
            "This screen saver has no settings.\n\nIt plays a camera tour of a black hole on your main screen and leaves any others black.\n\nThe black hole is ASTRA XI: https://astra-11.astra-11-worker.workers.dev/",
            "Black Hole Sun", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

// Opens the windows and closes everything at the first sign of the user.
class SaverContext : ApplicationContext
{
    const int MoveLimit = 12; // pixels, so a nudged desk doesn't end it
    readonly List<Form> forms = new List<Form>();
    readonly Timer watch = new Timer { Interval = 50 };
    readonly Point start = Cursor.Position;
    Point last;
    uint lastInput;

    public SaverContext()
    {
        foreach (Screen screen in Screen.AllScreens)
        {
            Form form = screen.Primary ? new BlackHoleForm() : new Form();
            form.FormBorderStyle = FormBorderStyle.None;
            form.StartPosition = FormStartPosition.Manual;
            form.BackColor = Color.Black;
            form.ShowInTaskbar = false;
            form.TopMost = true;
            form.Bounds = screen.Bounds;
            form.FormClosed += delegate { ExitThread(); };
            forms.Add(form);
            form.Show();
        }
        Cursor.Hide();
        last = start;
        lastInput = Native.LastInput();
        watch.Tick += Watch;
        watch.Start();
    }

    // The web view is a separate process and takes the mouse and keyboard itself,
    // so ask Windows about input instead of waiting for messages.
    void Watch(object sender, EventArgs e)
    {
        Point now = Cursor.Position;
        uint input = Native.LastInput();
        bool moved = Math.Abs(now.X - start.X) > MoveLimit || Math.Abs(now.Y - start.Y) > MoveLimit;
        bool pressed = input != lastInput && now == last; // a key, a click or the wheel
        last = now;
        lastInput = input;
        if (!moved && !pressed) return;
        watch.Stop();
        Cursor.Show();
        ExitThread();
    }

    protected override void ExitThreadCore()
    {
        foreach (Form form in forms.ToArray()) form.Dispose();
        base.ExitThreadCore();
    }
}

class BlackHoleForm : Form
{
    const string Host = "black-hole-sun.example"; // a made-up name for the local folder; nothing goes online
    readonly WebView2 view = new WebView2();

    public BlackHoleForm()
    {
        view.Dock = DockStyle.Fill;
        view.DefaultBackgroundColor = Color.Black;
        Controls.Add(view);
        Load += Start;
    }

    async void Start(object sender, EventArgs e)
    {
        try
        {
            string data = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BlackHoleSun");
            var options = new CoreWebView2EnvironmentOptions("--force_high_performance_gpu");
            var environment = await CoreWebView2Environment.CreateAsync(null, data, options);
            if (IsDisposed) return;
            await view.EnsureCoreWebView2Async(environment);
            if (IsDisposed) return;

            CoreWebView2 core = view.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.IsMuted = true;
            string page = Path.Combine(Program.Folder, "page");
            core.SetVirtualHostNameToFolderMapping(Host, page, CoreWebView2HostResourceAccessKind.DenyCors);
            await core.AddScriptToExecuteOnDocumentCreatedAsync(File.ReadAllText(Path.Combine(page, "saver.js")));
            if (IsDisposed) return;
            core.Navigate("https://" + Host + "/index.html");
        }
        catch (Exception error)
        {
            if (IsDisposed) return; // closed while it was still starting
            view.Visible = false;
            Controls.Add(new Label {
                Text = "The black hole could not start.\n\n" + error.Message,
                ForeColor = Color.FromArgb(120, 100, 85), BackColor = Color.Black,
                Font = new Font("Segoe UI", 12f), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter });
        }
    }
}

// A still picture inside the small monitor in the Windows settings dialog.
// Not a Form: WinForms gives forms an owner of its own, which takes them out of the dialog.
class Preview : Control
{
    readonly IntPtr parent;
    readonly Image picture;

    public Preview(IntPtr parent)
    {
        this.parent = parent;
        BackColor = Color.Black;
        DoubleBuffered = true;
        string file = Path.Combine(Program.Folder, "page", "preview.jpg");
        if (File.Exists(file)) picture = Image.FromFile(file);
        var alive = new Timer { Interval = 500 };
        alive.Tick += delegate { if (!Native.IsWindow(parent)) Application.ExitThread(); };
        alive.Start();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams p = base.CreateParams;
            Native.Rect r;
            Native.GetClientRect(parent, out r);
            p.Parent = parent;
            p.Style = 0x50000000; // WS_CHILD | WS_VISIBLE
            p.X = p.Y = 0;
            p.Width = r.Right;
            p.Height = r.Bottom;
            return p;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (picture == null) return;
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        double k = Math.Max((double)ClientSize.Width / picture.Width, (double)ClientSize.Height / picture.Height);
        int w = (int)Math.Ceiling(picture.Width * k), h = (int)Math.Ceiling(picture.Height * k);
        e.Graphics.DrawImage(picture, (ClientSize.Width - w) / 2, (ClientSize.Height - h) / 2, w, h);
    }
}

static class Native
{
    [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct LastInputInfo { public uint Size, Time; }

    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr window);
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInputInfo info);

    public static uint LastInput()
    {
        var info = new LastInputInfo { Size = 8 };
        GetLastInputInfo(ref info);
        return info.Time;
    }
}
