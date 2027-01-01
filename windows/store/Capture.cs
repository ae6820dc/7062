#if NYX_SCREENSHOTS
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

static class Capture {
    public static void Fail(Exception ex) {
        File.WriteAllText("capture-error.txt", ex.ToString());
        Environment.Exit(1);
    }
    public static async Task Run(CoreWebView2 core) {
        Directory.CreateDirectory("screenshots");
        async Task Wait(string test) {
            for (int i=0; i<120; i++) {
                if (await core.ExecuteScriptAsync(test) == "true") return;
                await Task.Delay(150);
            }
            throw new Exception(test);
        }
        async Task Save(string name) {
            await Task.Delay(800);
            using var file = File.Create("screenshots/" + name + ".png");
            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, file);
        }
        await Wait("!!document.querySelector('#nyxInfo button') && !opening");
        await Save("01-start");
        await core.ExecuteScriptAsync("document.getElementById('demoBtn').click()");
        await Wait("document.getElementById('progressText').textContent.includes('fejezet') && !opening");
        await Save("02-reading");
        await core.ExecuteScriptAsync("document.getElementById('settingsBtn').click()");
        await Wait("!!document.querySelector('#nyxInfo button').offsetWidth && document.getElementById('nyxMoon').hidden");
        await Save("03-settings");
        // Test a positive license response only in the separate screenshot build.
        core.PostWebMessageAsJson("{\"owned\":true}");
        await Wait("!document.getElementById('nyxMoon').hidden");
        await core.ExecuteScriptAsync("document.getElementById('nyxMoon').click()");
        await Wait("document.body.classList.contains('nyx-midnight') && !document.querySelector('#nyxInfo .badge').hidden");
        await Save("04-midnight");
        core.PostWebMessageAsJson("{\"owned\":false}");
        await Wait("!document.body.classList.contains('nyx-midnight') && document.querySelector('#nyxInfo .badge').hidden");
        Environment.Exit(0);
    }
}
#endif
