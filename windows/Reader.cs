using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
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
   var bar = new DockPanel();
   var tip = new Button { Content = "Önkéntes támogatás · 2 €", IsEnabled = false };
   var row = new StackPanel { Orientation = Orientation.Horizontal };
   row.Children.Add(tip);
   row.Children.Add(new TextBlock { Text = "  Minden funkció ingyenes. Fizetés még nem elérhető.   Hexa Program ID " + Id, Margin = new Thickness(6) });
   DockPanel.SetDock(row,Dock.Bottom);
   bar.Children.Add(row);
   var view = new WebView2 { AllowExternalDrop = true };
   bar.Children.Add(view);
   Content = bar;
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
       bool pending = args.Length == 1;
       core.NavigationCompleted += async (_,e) => {
         try {
           if (!e.IsSuccess) throw new IOException(e.WebErrorStatus.ToString());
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