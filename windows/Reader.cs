using System;
using System.IO;
using System.Windows;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

class Reader : Window {
 const string Url = "https://nyx.example/2/1/reader.html";
 const string Id = "232737a9916cd41f";
 [STAThread] static void Main(string[] args) {
   new Application().Run(new Reader(args));
 }
 Reader(string[] args) {
   Title = "Nyx Reader";
#if NYX_SCREENSHOTS
   WindowStyle = WindowStyle.None;
   Width = 1600; Height = 900;
#else
   Width = 1040; Height = 780;
#endif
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
       var support = new Support(this, core);
       using var script = new StreamReader(typeof(Reader).Assembly.GetManifestResourceStream("Support.js"));
       string inject = script.ReadToEnd().Replace("@PROGRAM@", Id);
       core.WebMessageReceived += (_,e) => {
         if (e.Source == Url && e.WebMessageAsJson == "\"nyx-support\"")
           support.Click();
       };
       bool pending = args.Length == 1;
       core.NavigationCompleted += async (_,e) => {
         try {
           if (!e.IsSuccess) throw new IOException(e.WebErrorStatus.ToString());
           await core.ExecuteScriptAsync(inject);
#if NYX_SCREENSHOTS
           await Capture.Run(core);
#endif
           _ = support.InitializeAsync();
           if (!pending) return;
           pending = false;
           string path = Path.GetFullPath(args[0]);
           if (!File.Exists(path) || !Array.Exists(".epub .pdf .mobi .azw .azw3 .prc .fb2 .txt .html .htm .xhtml .docx".Split(' '), x => x.Equals(Path.GetExtension(path),StringComparison.OrdinalIgnoreCase)))
             throw new IOException("The file is missing or its format is not supported.");
           async System.Threading.Tasks.Task<JsonElement> Call(string method,object p) =>
             JsonSerializer.Deserialize<JsonElement>(await core.CallDevToolsProtocolMethodAsync(method,JsonSerializer.Serialize(p)));
           for(int i=0; await core.ExecuteScriptAsync("typeof opening==='boolean' && !opening")!="true";i++){
             if(i>=600) throw new TimeoutException("The reader is not ready yet.");
             await System.Threading.Tasks.Task.Delay(100);
           }
           var root = (await Call("DOM.getDocument",new {})).GetProperty("root").GetProperty("nodeId").GetInt32();
           var input = (await Call("DOM.querySelector",new {nodeId=root,selector="#fileInput"})).GetProperty("nodeId").GetInt32();
           await Call("DOM.setFileInputFiles",new {nodeId=input, files=new[]{path}});
         } catch(Exception ex) {
#if NYX_SCREENSHOTS
           Capture.Fail(ex);
#endif
           MessageBox.Show(ex.Message,Title); }
       };
       core.Navigate(Url);
     } catch(Exception ex) {
#if NYX_SCREENSHOTS
           Capture.Fail(ex);
#endif
           MessageBox.Show(ex.Message,Title); Close(); }
   };
 }
}