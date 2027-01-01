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
        // The hosted runner's physical desktop is only 1024 x 768.
        await core.CallDevToolsProtocolMethodAsync("Emulation.setDeviceMetricsOverride",
            """{"width":1600,"height":900,"deviceScaleFactor":1,"mobile":false}""");
        async Task Wait(string test) {
            for (int i=0; i<120; i++) {
                if (await core.ExecuteScriptAsync(test) == "true") return;
                await Task.Delay(150);
            }
            throw new Exception(test);
        }
        async Task Save(string name) {
            await Task.Delay(800);
            var result = await core.CallDevToolsProtocolMethodAsync("Page.captureScreenshot",
                """{"format":"png","fromSurface":true,"captureBeyondViewport":true,"clip":{"x":0,"y":0,"width":1600,"height":900,"scale":1}}""");
            using var json = System.Text.Json.JsonDocument.Parse(result);
            File.WriteAllBytes("screenshots/" + name + ".png", json.RootElement.GetProperty("data").GetBytesFromBase64());
        }
        await Wait("!!document.querySelector('#nyxInfo button') && !opening");
        await Wait("document.documentElement.lang === 'en' && document.getElementById('demoBtn').textContent === 'Sample book' && document.getElementById('startOpenBtn').innerText.trim() === 'Open book'");
        await Save("01-start");
        await core.ExecuteScriptAsync("document.getElementById('demoBtn').click()");
        await Wait("document.getElementById('progressText').textContent.includes('Chapter 1 / 3') && !opening");
        await Wait("document.getElementById('bookTitle').textContent.includes('The Night Map') && document.getElementById('content').textContent.includes('Hajnalköz')");
        await Wait("document.getElementById('tabBookmarks').textContent === 'Bookmarks' && document.getElementById('searchInput').placeholder === 'Enter a word or phrase…' && document.getElementById('nextBtn').innerText.includes('Next')");
        await Save("02-reading");
        await core.ExecuteScriptAsync("document.getElementById('settingsBtn').click()");
        await Wait("!!document.querySelector('#nyxInfo button').offsetWidth && document.getElementById('nyxMoon').hidden");
        await Wait("document.getElementById('nyxInfo').innerText.trim() === 'Support Nyx Reader · €1.99' && !document.body.innerText.includes('232737a9916cd41f')");
        await core.ExecuteScriptAsync("document.querySelector('#about summary').click()");
        await Wait("document.getElementById('about').open && document.body.innerText.includes('Program ID: 232737a9916cd41f')");
        await core.ExecuteScriptAsync("document.querySelector('#about summary').click()");
        await Wait("!document.getElementById('about').open && !document.body.innerText.includes('232737a9916cd41f')");
        Console.WriteLine("Verified support button and About ID");
        await Wait("document.querySelector('#about summary').innerText === 'About' && document.querySelector('#settingsPanel h2').innerText === 'Reading settings' && document.getElementById('speedOut').innerText.includes('words/min')");
        await Save("03-settings");
        // Test a positive license response only in the separate screenshot build.
        core.PostWebMessageAsJson("{\"owned\":true}");
        await Wait("!document.getElementById('nyxMoon').hidden");
        await core.ExecuteScriptAsync("document.getElementById('nyxMoon').click()");
        await Wait("document.body.classList.contains('nyx-midnight') && !document.querySelector('#nyxInfo .badge').hidden");
        await Wait("document.getElementById('nyxMoon').innerText.includes('Nyx Midnight Violet') && document.querySelector('#nyxInfo .badge').innerText.includes('Nyx Supporter')");
        await Save("04-midnight");
        core.PostWebMessageAsJson("{\"owned\":false}");
        await Wait("!document.body.classList.contains('nyx-midnight') && document.querySelector('#nyxInfo .badge').hidden");
        Environment.Exit(0);
    }
}
#endif
