# Nyx Reader Windows

Fordítás előtt álló forrásvázlat az ae6820dc/7062 repó gyökeréhez. Az eredeti nyx/reader/2/1 könyvtár és a nyx/reader/icons szükséges. A HTML változatlan. A fizetés inaktív.

A kézi Actions-folyamat a NYX_FIXED_X64_URL és NYX_FIXED_X64_SHA256 változókból várja a Microsoft WebView2 Fixed Version x64 CAB címét és ellenőrzőösszegét. A kimenet aláíratlan. A helyi build.ps1 a NYX_CERT_SHA1 változóval aláírást is végezhet. A CN=Hexa és a csomagnév ideiglenes, kiadás előtt a tanúsítványhoz és a Store-azonosítóhoz igazítandó.

Windows alatt még ellenőrizendő az offline telepítés, az összes fájltípus megnyitása dupla kattintással és behúzással, majd a pozíció, könyvjelző és beállítások visszaállítása teljes bezárás után. Ellenőrizni kell a Start menü és a tálca ikonját is.
