# Nyx Reader • Microsoft Store • 1.0.4.0

A Partner Centerben a **9N8H9BKHR6B7** terméket használd. A csomag x64-es, magyar kezelőfelületű, Windows 10 2004 (19041) vagy újabb asztali Windowsra készült. A Store-azonosító eltér a Hexa.NyxReader tesztkiadásétól. A kettő külön alkalmazásként települhet, a mentések átvitele nincs tesztelve.

| Mező | Érték |
|---|---|
| Name | CD8000FE.NyxReader |
| Publisher | CN=98109D30-C69F-4664-A6AC-2E0E393CAD7E |
| PublisherDisplayName | CD8000FE |
| Alapár | Ingyenes |
| Kategória | Books & reference / E-reader, ha elérhető |
| Program ID | 232737a9916cd41f |

## Beküldés előtt

- A Nyx-Store-x64 artifact ZIP-ből az **aláíratlan Nyx-Reader-Store-1.0.4.0-x64.msix** fájlt kell kiválasztani. A Nyx-Setup.exe külön, helyi tesztkiadás. A Store-fájlhoz ne importálj tanúsítványt.
- A [magyar](listing-hu.md) és [angol](listing-en.md) szöveg a megfelelő nyelvi adatlaphoz készült. A képek a [screenshots](screenshots/) mappában vannak. Az angol leírás nem jelent angol kezelőfelületet.
- Ellenőrizd a beépített történet (T-X, Skynet), a képernyőképek, az ikon és a csomagolt összetevők terjesztési jogait. Ha a történet nem használható, cseréld a Windows-változatban, majd készíts új képeket és csomagot.
- Add meg a fejlesztő támogatási elérhetőségét. A [kétnyelvű adatvédelmi oldalt](privacy.html) tedd közzé bejelentkezés nélkül elérhető HTTPS-címen, és ezt add meg a Partner Centerben. Ellenőrizd a helyi adatok törlését a Store-telepítéssel is.
- Ellenőrizd a piaci beállításokat, a korhatárkérdéseket, az ikonokat, a csomagellenőrzés és a Windows App Certification Kit eredményét. A Store által aláírt próbakiadással teszteld a telepítést, a fájltársítást és a mentést.

## Támogatói csomag

A [Store szabályzat 10.8](https://learn.microsoft.com/en-us/windows/apps/publish/store-policies#108-financial-transactions) alapján az egyszeri vásárlás két digitális extrát ad. A világos, szépia és sötét téma, valamint minden olvasási funkció fizetés nélkül használható.

1. A 9N8H9BKHR6B7 alkalmazáshoz hozz létre **Durable** kiegészítőt lejárat nélkül. Az eurós célár **2 €**. Ellenőrizd a tényleges árszintet, adókat és elérhetőséget a célpiacokon. A megjelenő helyi árat a Store adja. Az alkalmazás alapára továbbra is nulla.
2. Az alábbi szövegekkel készítsd el az add-on adatlapját. A kiegészítő saját **Store ID** értékét másold a [Support.cs](../Support.cs) fájl AddOnStoreId konstansába. Ne a főalkalmazás azonosítóját, a SKU-t vagy a fejlesztő által választott terméknevet használd.
3. Az 1.0.4.0 előkészítő verzióban az azonosító még üres. A gomb csak tájékoztatást ad. Az azonosító megadása után emeld a verziót, állítsd elő újra a csomagot, és teszteld Store-fiókkal a vásárlást. A nyilvános adatlapok alább hivatkozott szövege az aktivált kiadásra készült.
4. Próbáld ki az elutasítást, a sikeres vásárlást, az újraindítást, a témák közti váltást, az újratelepítést azonos fiókkal, az offline használatot és a licenc visszavonását. Az állapot forrása a Store aktív licence. A mentett témaválasztás nem igazol jogosultságot.
5. A képek az olvasó WebView2 nézetéből készülnek. A negyedik kép az aktív licenc megjelenését mutatja szimulált jogosultsággal, külön tesztbuildből. Csak az add-on aktiválása után használd, a fizetős extra megjelölésével. A képernyőmentő kódot a terjesztett csomagok nem tartalmazzák.

### Add-on • magyar

**Nyx éjféli ibolyakék – támogatói csomag**

Egyszeri vásárlással megkapod a Holdat és csillagokat idéző éjféli ibolyakék témát és a Beállításokban látható támogatói jelvényt. Minden olvasási funkció ingyenes marad.

### Add-on • English

**Nyx Midnight Violet – Supporter Pack**

A one-time purchase adds a midnight violet theme with a crescent moon and stars, plus a supporter badge in Settings. All reading features remain free.

## Korhatárkérdőív • javasolt válaszok

A tényleges kérdéseket és a végső tartalmat a kiadó ellenőrizze. A besorolást az IARC számítja ki.

| Téma | Válasz ehhez a kiadáshoz |
|---|---|
| Alkalmazástípus | Egyéb alkalmazás, helyi e-könyv-olvasó. Nem játék. |
| Erőszak, vér, sérülés | Grafikus ábrázolás nincs. A történetben egy élettelen űrállomás megsemmisül. Ha a kérdés tárgyak pusztulására is vonatkozik, jelöld. |
| Félelem, fenyegetés | Enyhe sci-fi veszélyhelyzet szövegben, horrorábrázolás nélkül. Tág kérdésnél jelöld az enyhe veszélyt. |
| Szexualitás, meztelenség, trágárság, drog, alkohol, dohányzás | Nem a mellékelt tartalomban. |
| Szerencsejáték, szimulált fogadás, véletlenszerű fizetős jutalom | Nem |
| Kommunikáció más felhasználókkal, nyilvános tartalommegosztás | Nem. Saját fájlok helyi megnyitása lehetséges. |
| Korlátlan internetes böngészés, helymegosztás, hirdetések | Nem |
| Digitális vásárlás | Igen az aktivált kiadásban. Egyszeri, nem véletlenszerű digitális megjelenési csomag, előfizetés nélkül. |

## Notes for certification

Nyx Reader is a packaged WPF desktop application. It needs runFullTrust for the Win32 host, local file activation and its bundled WebView2 runtime. It does not require elevation. No login is needed. Choose “Mintakönyv” to open the built-in sample. Use “Következő” to advance or “Aa” to open reading settings. All reading features are free. The optional Durable add-on grants the “Nyx éjféli ibolyakék” theme and a supporter badge in Settings. Select “Önkéntes támogatás” for the Microsoft Store purchase flow. Once licensed, select the new theme under “Téma”. No subscription is required.
