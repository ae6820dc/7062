# Nyx Reader 1.0.3.0 – Windows x64

1. A **Nyx Windows** sikeres GitHub Actions-futásából töltsd le a **Nyx-Windows-x64** ZIP-et, és bontsd ki.
2. Kattints duplán a **Nyx-Setup.exe** fájlra. A telepítő önálló, a Windows beépített .NET Framework és Windows PowerShell összetevőit használja. Nem kell parancsot beírnod vagy házirendet módosítanod.
3. Hagyd jóvá a Windows rendszergazdai kérését. A sikerüzenet után a Start menüből indíthatod a Nyx Readert.

Az EXE nincs aláírva. Ha a SmartScreen figyelmeztet, csak ellenőrzött forrás esetén válaszd a **További információ → Futtatás mindenképpen** lehetőséget. Ha ezt a házirend tiltja, fordulj a rendszergazdához. Hibánál jegyezd fel a teljes üzenetet és a hibakódot.

Az EXE ellenőrzi a beágyazott fájlok SHA-256 értékét. A rendszergazdai segédfolyamat kizárólag a saját beágyazott, önaláírt CN=Hexa tanúsítványát importálja a helyi gép Megbízható személyek (TrustedPeople) tárolójába. Ez a gép összes felhasználójára érvényes bizalmi döntés. Az aláírás ellenőrzése és az MSIX telepítése az indító felhasználó fiókjában történik.

Eltávolításhoz a **Gépház → Alkalmazások → Telepített alkalmazások** alatt válaszd a Nyx Reader eltávolítását. A tanúsítvány megmarad sikertelen telepítés vagy eltávolítás után is. Ha már senki nem használja, rendszergazdaként a számítógép tanúsítványkezelőjében a Megbízható személyek alatt törölheted a futás naplójában szereplő ujjlenyomat (Thumbprint) alapján.

## Teszt

A windows-2025 futtató a build után a Nyx-Setup.exe --test kapcsolójával elnyomja az üzenetablakokat. Ellenőrzi a kezdeti állapotot, a gépszintű bizalmat, a csomag kiadóját, verzióját és állapotát, majd az eltávolítást. A futtató rendszergazdai környezete miatt az interaktív UAC-ablak külön kézi ellenőrzést igényel.
Amíg a korábbi artifact elérhető, a teszt az eredeti 1.0.1.0 telepítő ellenőrzése és futtatása után eltávolítás nélkül frissít 1.0.3.0-ra.
