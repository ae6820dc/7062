Nyx Reader 1.0.1.0 – Windows x64, önaláírt tesztkiadás

1. Bontsd ki a ZIP-et új mappába. Ellenőrizd a gép óráját. A régi tanúsítványt nem kell törölni. Ne keverd a kiadások fájljait.
2. A mappában nyiss Windows PowerShellt. Ellenőrizd az ujjlenyomatot az eredeti GitHub Actions naplóban és ezzel a paranccsal.
certutil -dump .\Nyx.cer
SHA1 (Thumbprint) @THUMB@
Nyx.cer SHA256 @CER@
Nyx.msix SHA256 @HASH@
Get-FileHash .\Nyx.cer, .\Nyx.msix | Format-List
Eltérés esetén állj meg.
3. Rendszergazdai Windows PowerShellben lépj ugyanebbe a mappába, majd futtasd
Import-Certificate -FilePath .\Nyx.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople
Get-Item Cert:\LocalMachine\TrustedPeople\@THUMB@
Ez a Helyi számítógép / Megbízható személyek tároló. Ne használd a gyökértárolót. A gép a tanúsítvánnyal aláírt kódot megbízhatónak tekinti.
4. Saját felhasználóként, normál Windows PowerShellben ugyanott futtasd
.\Install.ps1
Ha a szkript futtatását házirend tiltja, az ellenőrzés után használd a Windows saját parancsát
Add-AppxPackage -Path .\Nyx.msix
5. Ellenőrizd a regisztrációt, majd indítsd a Start menüből.
Get-AppxPackage Hexa.NyxReader | Format-List Version,Publisher,Status
Hiba esetén jegyezd fel az ActivityId értékét és a hibakódot. Felügyelt gépen a rendszergazda külön engedélye szükséges lehet.