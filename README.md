<p align="center">
  <img src="assets/icons/logo.png" alt="Icona MBStudio91 DAW" width="128" height="128">
</p>

<h1 align="center">MBStudio91 DAW</h1>

<p align="center">
  La DAW di MBStudio91 · Piedmont Electronic Sound<br>
  Versione modificata di <a href="https://github.com/nota-daw/nota">Nota</a> 0.63.1, per macOS, Windows e Linux.
</p>

## Cos'è

MBStudio91 DAW è Nota, la DAW open source di Egor Khindikaynen, con il nome, l'icona e
l'aspetto di MBStudio91. Il motore audio, gli strumenti, il mixer, il Session view, il
piano roll e tutto il resto sono quelli di Nota: il manuale di Nota vale anche qui
(<https://nota-daw.github.io/nota-docs/>).

## Cosa cambia rispetto a Nota

| Cosa | Dove |
|---|---|
| Nome "MBStudio91 DAW" in finestra, menu, About e testi | `src/managed/Nota.Application/Brand.cs`, `Localization/Loc.cs` |
| Icona MBStudio91 in stile hardware | `assets/icons/` |
| Tema "MBStudio91 Hardware" (telaio nero, scritte bianche, LED rosso, verde, ambra), predefinito | `src/managed/Nota.App/Theme/Themes/mbstudio91-hardware.json` |
| Aggiornamenti automatici dalle release di questo repository | `src/managed/Nota.Infrastructure/Update/AppUpdater.cs` |
| Installer con nome e identificativo propri (si installa accanto a Nota, non sopra) | `scripts/package-dmg.sh`, `scripts/nota.iss`, `scripts/package-linux.sh` |
| Sfondo della finestra di installazione macOS | `assets/macos/` |
| Cartella impostazioni propria, separata da quella di Nota | `NotaPaths.cs`, `PluginLoader.cpp`, `PluginScannerModule.cpp` |
| Compilazione su GitHub Actions, file pronti da scaricare; firma e notarizzazione Apple se ci sono i certificati | `.github/workflows/mbstudio91.yml`, `scripts/package-dmg.sh`, `scripts/mbstudio91.entitlements` |
| Nota nella finestra About che questa è una versione modificata di Nota | `src/managed/Nota.App/AboutWindow.cs` |

I nomi degli strumenti ed effetti interni (Nota Synth, Nota Mosaic, Nota Delay…) restano
uguali, perché i progetti li salvano per nome: così i file `.nota` si aprono sia qui sia in Nota.
Impostazioni, preset e temi hanno una cartella propria, separata da Nota:
`~/Library/Application Support/MBStudio91 DAW` su Mac, `%APPDATA%\MBStudio91 DAW` su Windows,
`~/.config/mbstudio91-daw` su Linux.

## Scaricare

1. Apri la scheda **Actions** del repository e scegli l'ultima esecuzione verde di
   "MBStudio91 DAW build".
2. In fondo, nel riquadro **Artifacts**, scarica il file del tuo sistema:
   - `MBStudio91-DAW-macos-x86_64`: Mac Intel (macOS 12 Monterey o successivo)
   - `MBStudio91-DAW-macos-arm64`: Mac Apple Silicon
   - `MBStudio91-DAW-windows-x64`: Windows 10/11
   - `MBStudio91-DAW-linux-x64`: Linux (AppImage)

Su Mac, finché non sono impostati i certificati (vedi sotto), l'app è firmata solo
"ad-hoc": la prima volta aprila con clic destro → Apri.

## Firma e notarizzazione Apple

Il workflow firma e notarizza il .dmg da solo quando trova questi secret in
Settings → Secrets and variables → Actions:

| Secret | Cosa contiene |
|---|---|
| `MACOS_CERT_P12` | il certificato "Developer ID Application" esportato da Accesso Portachiavi come .p12, in base64 (`base64 -i cert.p12 \| pbcopy`) |
| `MACOS_CERT_PASSWORD` | la password scelta quando hai esportato il .p12 |
| `NOTARY_APPLE_ID` | l'Apple ID dell'account sviluppatore |
| `NOTARY_PASSWORD` | una password specifica per app, creata su account.apple.com |
| `NOTARY_TEAM_ID` | il Team ID (10 caratteri) che trovi su developer.apple.com → Account |

Con i soli primi due l'app è firmata ma non notarizzata.

Con un tag `vX.Y.Z` lo stesso workflow prepara una release in **bozza**: resta privata
finché non premi Publish su GitHub.

## Aggiornarla da Nota

Il ramo `main` parte dal tag `v0.63.1` di Nota. Per portare dentro una versione nuova:

```bash
git remote add nota https://github.com/nota-daw/nota.git   # una volta sola
git fetch nota --tags
git merge v0.64.0                                           # il tag della nuova versione
```

Le modifiche MBStudio91 sono poche e segnate con il commento `MBStudio91`, quindi i
conflitti, se capitano, sono in quei punti.

## Licenza e crediti

- Nota © 2026 Egor Khindikaynen e collaboratori, licenza
  [GNU AGPL-3.0](LICENSES/AGPL-3.0-only.txt). Il README originale è in [README.nota.md](README.nota.md).
- Modifiche MBStudio91 © 2026 Mirco Baiocco, stessa licenza AGPL-3.0: chi riceve l'app
  ha diritto ai sorgenti, che sono in questo repository.
- Componenti di terze parti (JUCE, ASIO, VST3 e altri) e i loro marchi:
  [LICENSES/](LICENSES/).
- "Nota" è il nome del progetto originale; questa versione non è distribuita né
  supportata dagli autori di Nota.
