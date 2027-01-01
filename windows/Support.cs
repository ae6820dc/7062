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
        const string unavailable = "Köszönjük az érdeklődést! A támogatói csomag a Microsoft Store-verzióban vásárolható meg, amint elérhető. Minden olvasási funkció ingyenes.";
        bool started = false;
        try {
            var store = Context();
            if (store == null) { Tell(unavailable); return; }
            if (await RefreshLicense(store)) { Tell("A támogatói téma és a jelvény már elérhető."); return; }
            var item = await FindProduct(store);
            if (item == null) { Tell(unavailable); return; }
            if (!owner.IsVisible || MessageBox.Show(owner,
                $"Nyx éjféli ibolyakék téma és támogatói jelvény. Egyszeri vásárlás a Microsoft Store-ban ({item.Price.FormattedPrice}). Folytatja?",
                "Nyx Reader", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            started = true;
            var result = await store.RequestPurchaseAsync(AddOnStoreId);
            switch (result.Status) {
                case StorePurchaseStatus.Succeeded:
                case StorePurchaseStatus.AlreadyPurchased:
                    Tell(await RefreshLicense(store) ? "Köszönjük a támogatást! A témát a Beállításokban választhatja ki."
                        : "A licenc még nem frissült. Indítsa újra az olvasót. Ne vásárolja meg újra.");
                    break;
                case StorePurchaseStatus.NotPurchased: Tell("Nem történt vásárlás."); break;
                default: Tell("A Store nem igazolta a vásárlást. Ellenőrizze a rendelési előzményeket."); break;
            }
        } catch (Exception) { Tell(started ? "A licencet nem sikerült ellenőrizni. Ellenőrizze a rendelési előzményeket, majd indítsa újra az olvasót." : unavailable); }
        finally { busy = false; }
    }
}
