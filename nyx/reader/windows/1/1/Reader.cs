using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

partial class Desktop
{
    const string Title = "Nyx Reader", ProgramId = "dd2cbb9b09cc1a00", StorageKey = "4428ae72df291886";
    const string Host = "nyx-" + ProgramId + ".example";
    void LayoutBar() {}
    bool AppKey(Keys key) => false;
    void Popup(string url, bool secret)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var u) && u.Scheme is "https" or "http" && u.Host != Host)
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(u.AbsoluteUri) { UseShellExecute = true });
    }

    async Task Start()
    {
        var view = new WebView2 { Dock = DockStyle.Fill };
        Controls.Add(view);
        var core = await Init(view);
        core.Settings.IsWebMessageEnabled = false;
        core.SetVirtualHostNameToFolderMapping(Host, Path.Combine(AppContext.BaseDirectory,"web"),
            CoreWebView2HostResourceAccessKind.Deny);
        core.NavigationStarting += (_, e) =>
        {
            var uri = new Uri(e.Uri);
            if (uri.Scheme == "https" && uri.Host == Host && uri.IsDefaultPort) return;
            e.Cancel = true;
            if (e.IsUserInitiated) Popup(e.Uri, false);
        };
        core.Navigate($"https://{Host}/1/1/sample1.html");
        view.Focus();
    }
}
