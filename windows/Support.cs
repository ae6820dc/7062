using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using Microsoft.Web.WebView2.Core;
using Windows.Services.Store;

sealed class Support(Window owner, CoreWebView2 web) {
    // Durable product nyx_supporter_pack (Available but hidden).
    const string AddOnStoreId = "9N34NRX8N6CD";
    bool busy;
    StoreContext context;

    StoreContext Context() {
        if (string.IsNullOrWhiteSpace(AddOnStoreId) ||
            Windows.ApplicationModel.Package.Current.Id.Name != "CD8000FE.NyxReader") return null;
        if (context == null) {
            var store = StoreContext.GetDefault();
            WinRT.Interop.InitializeWithWindow.Initialize(store, new WindowInteropHelper(owner).Handle);
            context = store;
        }
        return context;
    }

    async Task<bool> RefreshLicense(StoreContext store) {
        var app = await store.GetAppLicenseAsync();
        bool owned = app.IsActive && app.AddOnLicenses.Values.Any(x => x.IsActive &&
            string.Equals(x.SkuStoreId.Split('/')[0], AddOnStoreId, StringComparison.OrdinalIgnoreCase));
        web.PostWebMessageAsJson(owned ? "{\"owned\":true}" : "{\"owned\":false}");
        return owned;
    }

    async Task<StoreProduct> FindProduct(StoreContext store) {
        var app = await store.GetStoreProductForCurrentAppAsync();
        if (app.Product?.StoreId != "9N8H9BKHR6B7") return null;
        var catalog = await store.GetStoreProductsAsync(new[] { "Durable" }, new[] { AddOnStoreId });
        if (catalog.ExtendedError != null || !catalog.Products.TryGetValue(AddOnStoreId, out var item)) return null;
        web.PostWebMessageAsJson(System.Text.Json.JsonSerializer.Serialize(new { price = item.Price.FormattedPrice }));
        return item;
    }

    public async Task InitializeAsync() {
        try {
            var store = Context();
            if (store != null && !await RefreshLicense(store)) await FindProduct(store);
        } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.HResult); }
    }

    public async void Click() {
        if (busy) return;
        busy = true;
        void Tell(string text) {
            if (owner.IsVisible) MessageBox.Show(owner, text, "Nyx Reader", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        const string unavailable = "Thank you for your interest! The Supporter Pack is available through the Microsoft Store edition when the Store is online. All reading features are free.";
        bool started = false;
        try {
            var store = Context();
            if (store == null) { Tell(unavailable); return; }
            if (await RefreshLicense(store)) { Tell("You already have the supporter theme and badge."); return; }
            var item = await FindProduct(store);
            if (item == null) { Tell(unavailable); return; }
            if (!owner.IsVisible || MessageBox.Show(owner,
                $"Get the Nyx Midnight Violet theme and supporter badge for {item.Price.FormattedPrice}. This is a one-time Microsoft Store purchase. Continue?",
                "Nyx Reader", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            started = true;
            var result = await store.RequestPurchaseAsync(AddOnStoreId);
            switch (result.Status) {
                case StorePurchaseStatus.Succeeded:
                case StorePurchaseStatus.AlreadyPurchased:
                    Tell(await RefreshLicense(store) ? "Thank you for your support! Choose your new theme in Settings."
                        : "Your license has not updated yet. Restart Nyx Reader. Do not purchase again.");
                    break;
                case StorePurchaseStatus.NotPurchased: Tell("No purchase was made."); break;
                default: Tell("The Store did not confirm the purchase. Check your order history."); break;
            }
        } catch (Exception) { Tell(started ? "Could not verify the license. Check your order history and restart Nyx Reader." : unavailable); }
        finally { busy = false; }
    }
}
