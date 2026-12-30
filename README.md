# Clockvista

**48 clocks and living scenes in one free Windows screen saver.** Flip clocks, dials, a nixie tube clock, a gear clock, northern lights, a koi pond, a black hole, and more.

![Clockvista in motion](docs/clockvista.gif)

## What it does

- **48 designs.** Use one, or let several take turns every few minutes.
- **A clock on every scene.** Small in the corner, large, flip, dial, or none.
- **Every screen.** Each monitor gets its own window, wide or portrait.
- **12 or 24 hours**, seconds on or off.
- **11 clock languages**: English, Urdu, Roman Urdu, Spanish, Arabic, Punjabi, Hindi, Turkish, French, German and Chinese. A second language can take turns with the first. The Word clock spells out the time in all of them.
- **Two cities** side by side, from a list of 50.
- **Light on the PC.** Flip clocks redraw only when the time changes, and heavy scenes give way to a simple clock on battery or while the PC is busy.

![All 48 designs](docs/designs.jpg)

## Install

1. Download `Clockvista.scr` from **Releases** and keep it in a folder that will stay there.
2. Right-click the file and choose **Install**.
3. In the Windows screen saver window, press **Settings** to choose your designs, then **Save**.

Windows may show "Windows protected your PC", because the file is new and not signed. You can compare its SHA-256 with the one in the release notes before you choose **More info → Run anyway**.

**Needs:** 64-bit Windows 10 or 11, and the Microsoft Edge WebView2 Runtime (already part of Windows 11 and most Windows 10 PCs).

**Uninstall:** choose another screen saver in Windows, then delete `Clockvista.scr` and the folder `%LOCALAPPDATA%\Clockvista`.

![Settings](docs/settings.png)

## Privacy

Clockvista has no account, ads or tracking, and its pages are blocked from loading anything from the internet. It draws with Microsoft WebView2, a part of Windows made by Microsoft. Clockvista turns off WebView2's SmartScreen check for its own pages and does not let it send crash reports, but WebView2 may still send Microsoft its own diagnostic data, depending on your Windows privacy settings.

## Build it yourself

Nothing to install; Windows already has the compiler.

```powershell
powershell -ExecutionPolicy Bypass -File saver\build.ps1
```

The first build downloads Microsoft's WebView2 package from nuget.org and checks its SHA-256.

| File | What it is |
|---|---|
| `namoona.html` | All 48 designs. Open it in a browser to try them. |
| `saver/Clockvista.cs` | The Windows program |
| `saver/web/index.html` | The settings page |
| `saver/build.ps1` | The build script |

Comments in the code are in Roman Urdu.

## Support

Questions or problems: support@husnexa.pk

## License

[MIT](LICENSE). Parts by others are listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
