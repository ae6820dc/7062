using System;
using System.Windows;
using System.Windows.Interop;
using Windows.Services.Store;

static class Support {
    // 9N8H9BKHR6B7 identifies the app, not an add-on.
    const string AddOnStoreId = "";
    // Policy 10.8.2: no Store IAP for a donation with no digital consideration.
    static readonly bool StorePurchaseApproved = false;
    static bool busy;

    public static async void Click(Window owner) {
        if (busy) return;
        busy = true;
        void Tell(string text) => MessageBox.Show(owner, text, "Nyx Reader", MessageBoxButton.OK, MessageBoxImage.Information);
        const string unavailable = "A támogatás csak a Microsoft Store-verzióban érhető el, ha a szolgáltatás aktív. Minden funkció ingyenes.";
        try {
            if (Windows.ApplicationModel.Package.Current.Id.Name != "CD8000FE.NyxReader") {
                Tell(unavailable);
                return;
            }
            if (!StorePurchaseApproved || string.IsNullOrWhiteSpace(AddOnStoreId)) {
                Tell("Köszönjük a szándékot! A támogatás jelenleg nem érhető el. Minden funkció ingyenes.");
                return;
            }
            var store = StoreContext.GetDefault();
            WinRT.Interop.InitializeWithWindow.Initialize(store, new WindowInteropHelper(owner).Handle);
            var app = await store.GetStoreProductForCurrentAppAsync();
            if (app.Product?.StoreId != "9N8H9BKHR6B7") { Tell(unavailable); return; }
            var catalog = await store.GetAssociatedStoreProductsAsync(new[] { "Durable" });
            if (catalog.ExtendedError != null || !catalog.Products.TryGetValue(AddOnStoreId, out var item)) {
                Tell(unavailable);
                return;
            }
            if (MessageBox.Show(owner, $"Egyszeri vásárlás a Microsoft Store-ban ({item.Price.FormattedPrice}). Folytatja?",
                    "Nyx Reader", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            var result = await store.RequestPurchaseAsync(AddOnStoreId);
            switch (result.Status) {
                case StorePurchaseStatus.Succeeded: Tell("Köszönjük a támogatást!"); break;
                case StorePurchaseStatus.AlreadyPurchased: Tell("Ezt a tételt már megvásárolta."); break;
                case StorePurchaseStatus.NotPurchased: Tell("Nem történt vásárlás."); break;
                default: Tell("A Store nem igazolta a vásárlást. Ellenőrizze a rendelési előzményeket."); break;
            }
        } catch (Exception) { Tell(unavailable); }
        finally { busy = false; }
    }
}
