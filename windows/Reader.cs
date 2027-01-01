using System;
using System.IO;
using System.Windows;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

class Reader : Window {
 const string Url = "https://nyx.example/2/1/sample1.html";
 const string Id = "232737a9916cd41f";
 [STAThread] static void Main(string[] args) {
   new Application().Run(new Reader(args));
 }
 Reader(string[] args) {
   Title = "Nyx Reader";
   Width = 1040; Height = 780;
   var view = new WebView2 { AllowExternalDrop = true };
   Content = view;
   Closed += (_,_) => view.Dispose();
   Loaded += async (_,_) => {
     try {
       var data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NyxReader",Id,"WebView2");
       var env = await CoreWebView2Environment.CreateAsync(Path.Combine(AppContext.BaseDirectory,"Runtime"), data);
       await view.EnsureCoreWebView2Async(env);
       var core = view.CoreWebView2;
       core.SetVirtualHostNameToFolderMapping("nyx.example",Path.Combine(AppContext.BaseDirectory,"web"),CoreWebView2HostResourceAccessKind.Deny);
       core.NavigationStarting += (_,e) => e.Cancel = !Uri.TryCreate(e.Uri,UriKind.Absolute,out var u) || u.GetLeftPart(UriPartial.Path) != Url;
       core.NewWindowRequested += (_,e) => e.Handled = true;
       core.PermissionRequested += (_,e) => e.State = CoreWebView2PermissionState.Deny;
       core.WebMessageReceived += (_,e) => {
         if (e.Source == Url && e.WebMessageAsJson == "\"nyx-support\"")
           Support.Click(this);
       };
       bool pending = args.Length == 1;
       core.NavigationCompleted += async (_,e) => {
         try {
           if (!e.IsSuccess) throw new IOException(e.WebErrorStatus.ToString());
           await core.ExecuteScriptAsync($$"""
             (() => {
               const panel = document.getElementById('settingsPanel');
               if (!panel || panel.querySelector('#nyxInfo')) return;
               const info = document.createElement('div');
               info.id = 'nyxInfo';
               info.style.cssText = 'margin-top:16px;font:11px/1.6 "Segoe UI",sans-serif;color:#777;text-align:center;white-space:pre-line';
               const button = document.createElement('button');
               button.type = 'button';
               button.className = 'nav-btn';
               button.textContent = 'Önkéntes támogatás · 2 €';
               button.style.cssText = 'font-size:13px;color:var(--ink);margin-bottom:5px';
               button.addEventListener('click', event => {
                 if (event.isTrusted) window.chrome.webview.postMessage('nyx-support');
               });
               info.append(button, '\nMinden funkció ingyenes. A támogatás önkéntes, semmit nem nyit meg.\nProgram ID : {{Id}}');
               panel.querySelector('#about')?.remove();
               panel.append(info);
               const style = document.createElement('style');
               style.textContent = `
                 body[data-theme="dark"] #nyxInfo { color:#9aa0a6 }
                 #bottombar { display:grid; grid-template-columns:1fr minmax(0,auto) 1fr }
                 #prevBtn { justify-self:start }
                 #nextBtn { justify-self:end }
               `;
               document.head.append(style);
             })();
             """);
           if (!pending) return;
           pending = false;
           string path = Path.GetFullPath(args[0]);
           if (!File.Exists(path) || !Array.Exists(".epub .pdf .mobi .azw .azw3 .prc .fb2 .txt .html .htm .xhtml .docx".Split(' '), x => x.Equals(Path.GetExtension(path),StringComparison.OrdinalIgnoreCase)))
             throw new IOException("Nem támogatott vagy hiányzó fájl.");
           async System.Threading.Tasks.Task<JsonElement> Call(string method,object p) =>
             JsonSerializer.Deserialize<JsonElement>(await core.CallDevToolsProtocolMethodAsync(method,JsonSerializer.Serialize(p)));
           for(int i=0; await core.ExecuteScriptAsync("typeof opening==='boolean' && !opening")!="true";i++){
             if(i>=600) throw new TimeoutException("Az olvasó még nem áll készen.");
             await System.Threading.Tasks.Task.Delay(100);
           }
           var root = (await Call("DOM.getDocument",new {})).GetProperty("root").GetProperty("nodeId").GetInt32();
           var input = (await Call("DOM.querySelector",new {nodeId=root,selector="#fileInput"})).GetProperty("nodeId").GetInt32();
           await Call("DOM.setFileInputFiles",new {nodeId=input, files=new[]{path}});
         } catch(Exception ex) { MessageBox.Show(ex.Message,Title); }
       };
       core.Navigate(Url);
     } catch(Exception ex) { MessageBox.Show(ex.Message,Title); Close(); }
   };
 }
}