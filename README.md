# Clockvista

**76 clocks and living scenes in one free Windows screen saver.** Flip clocks, dials, a nixie tube clock, a gear clock, northern lights, a koi pond, and 33 space scenes from Saturn to a flight over the Moon. It can also keep a small two-city clock on your desktop.

**[Download the latest version](https://github.com/Husnexa/Clockvista/releases/latest)** · **[Try it in your browser](https://husnexa.pk/apps/clockvista/try/)** · Windows 10 and 11 · free, MIT license

![Clockvista in motion: three screens with a design each, then the station board, sky lanterns, a flight over the Moon, Saturn's rings and gears](docs/clockvista.gif)

## Screenshots

<table>
<tr>
<td width="33%"><a href="docs/screenshots/moon-flight.jpg"><img src="docs/screenshots/moon-flight.jpg" alt="Moon flight"></a><br>Moon flight</td>
<td width="33%"><a href="docs/screenshots/jupiter.jpg"><img src="docs/screenshots/jupiter.jpg" alt="Jupiter"></a><br>Jupiter</td>
<td width="33%"><a href="docs/screenshots/space-dome.jpg"><img src="docs/screenshots/space-dome.jpg" alt="Space dome"></a><br>Space dome</td>
</tr>
<tr>
<td width="33%"><a href="docs/screenshots/saturn.jpg"><img src="docs/screenshots/saturn.jpg" alt="Saturn"></a><br>Saturn</td>
<td width="33%"><a href="docs/screenshots/alien-shore.jpg"><img src="docs/screenshots/alien-shore.jpg" alt="Alien shore"></a><br>Alien shore</td>
<td width="33%"><a href="docs/screenshots/warp-tunnel.jpg"><img src="docs/screenshots/warp-tunnel.jpg" alt="Warp tunnel"></a><br>Warp tunnel</td>
</tr>
<tr>
<td width="33%"><a href="docs/screenshots/station-board.jpg"><img src="docs/screenshots/station-board.jpg" alt="Station board"></a><br>Station board</td>
<td width="33%"><a href="docs/screenshots/brass-flip.jpg"><img src="docs/screenshots/brass-flip.jpg" alt="Brass flip"></a><br>Brass flip</td>
<td width="33%"><a href="docs/screenshots/gears.jpg"><img src="docs/screenshots/gears.jpg" alt="Gears"></a><br>Gears</td>
</tr>
<tr>
<td width="33%"><a href="docs/screenshots/koi-pond.jpg"><img src="docs/screenshots/koi-pond.jpg" alt="Koi pond"></a><br>Koi pond</td>
<td width="33%"><a href="docs/screenshots/sky-lanterns.jpg"><img src="docs/screenshots/sky-lanterns.jpg" alt="Sky lanterns"></a><br>Sky lanterns</td>
<td width="33%"><a href="docs/screenshots/jellyfish.jpg"><img src="docs/screenshots/jellyfish.jpg" alt="Jellyfish"></a><br>Jellyfish</td>
</tr>
<tr>
<td width="33%"><a href="docs/screenshots/black-hole.jpg"><img src="docs/screenshots/black-hole.jpg" alt="Black hole"></a><br>Black hole</td>
<td width="33%"><a href="docs/screenshots/northern-lights.jpg"><img src="docs/screenshots/northern-lights.jpg" alt="Northern lights"></a><br>Northern lights</td>
<td width="33%"><a href="docs/screenshots/two-city-board.jpg"><img src="docs/screenshots/two-city-board.jpg" alt="Two-city board"></a><br>Two-city board</td>
</tr>
<tr>
<td width="33%"><a href="docs/screenshots/retro-desk-clock.jpg"><img src="docs/screenshots/retro-desk-clock.jpg" alt="Retro desk clock"></a><br>Retro desk clock</td>
<td width="33%"><a href="docs/screenshots/neon-weekday.jpg"><img src="docs/screenshots/neon-weekday.jpg" alt="Neon weekday"></a><br>Neon weekday</td>
<td width="33%"><a href="docs/screenshots/word-clock-urdu.jpg"><img src="docs/screenshots/word-clock-urdu.jpg" alt="Word clock, here in Urdu"></a><br>Word clock, here in Urdu</td>
</tr>
</table>

<details>
<summary>See all 76 designs</summary>

![All 76 designs](docs/designs.jpg)

</details>

## What it does

- **76 designs.** Use one, or let several take turns every few minutes.
- **A clock on every scene.** Small in the corner, large, flip, dial, or none.
- **Your speed.** Scenes can move slower or faster, in five steps.
- **A design for each screen.** With two or more monitors, choose **Each screen** in the settings, click a screen on the small map, and pick its design. Clockvista remembers it when you unplug that monitor and connect it again. Wide and portrait both work.
- **12 or 24 hours**, seconds on or off.
- **11 clock languages**: English (the default), Urdu, Roman Urdu, Spanish, Arabic, Punjabi, Hindi, Turkish, French, German and Chinese. A second language can take turns with the first. The Word clock spells out the time in all of them.
- **Two cities** side by side, from a list of 50.
- **A clock on the desktop**, if you turn it on: your time and a second city, in one clock or two, in view while you work.
- **Light on the PC.** The scenes run only while the screen saver is showing. Flip clocks sleep until the time changes, and heavy scenes give way to a simple clock on battery or while the PC is busy.

## A clock on your desktop

![The desktop clock: London and Tokyo in one clock, and as two separate clocks](docs/screenshots/desktop-clock.jpg)

Working with people in another country? Open the settings, set **Clock on the desktop** to both times in one, two separate clocks, or only the second city, and press **Save**. Drag the clock to where you want it, and it stays there. Right-click it to change its size, let other windows cover it, or close it. **Start with Windows** is off until you turn it on.

It draws once a minute, without the browser engine the scenes use.

## Install

1. Download `Clockvista.scr` from [Releases](https://github.com/Husnexa/Clockvista/releases/latest) and keep it in a folder that will stay there.
2. Right-click the file and choose **Install**.
3. In the Windows screen saver window, press **Settings** to choose your designs, then **Save**.
4. To change designs later without going through Windows, press **Add** next to **Desktop icon**. A double-click on that icon opens the settings. **Add** also puts a copy of the program in `%LOCALAPPDATA%\Clockvista`, which the icon starts.

Windows may show "Windows protected your PC", because the file is new and not signed. You can compare its SHA-256 with the one in the release notes before you choose **More info → Run anyway**. The desktop icon may show a similar "publisher could not be verified" question for the same reason. If you trust the file, clear **Always ask before opening this file** and Windows will not ask again.

**Needs:** 64-bit Windows 10 or 11, and the Microsoft Edge WebView2 Runtime (already part of Windows 11 and most Windows 10 PCs).

**Uninstall:** turn off **Clock on the desktop** if you use it, choose another screen saver in Windows, then delete `Clockvista.scr`, the folder `%LOCALAPPDATA%\Clockvista` and the desktop icon, if you added one.

## Settings

Pick one design, several in turn, or a different one for each screen, and see it move before you save. **Each screen** appears when more than one monitor is connected. The settings page is in English and Roman Urdu.

![The settings page showing the space designs, with a design chosen for each of three screens](docs/settings.png)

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
| `namoona.html` | All 76 designs. Open it in a browser to try them. |
| `saver/Clockvista.cs` | The Windows program |
| `saver/Meez.cs` | The desktop clock |
| `saver/web/index.html` | The settings page |
| `saver/build.ps1` | The build script |

Comments in the code are in Roman Urdu.

## Support

Questions or problems: support@husnexa.pk

Website: **[husnexa.pk/apps/clockvista](https://husnexa.pk/apps/clockvista/)**

Made by M. Husnan.

## License

[MIT](LICENSE). Parts by others are listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
