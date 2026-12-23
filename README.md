# CS2 Insta Smokes

An offline lineup viewer for your second monitor. Keep two smoke sheets open during freeze time, match your spawn to the numbered aim point, and switch maps with a single key.

**[Download for Windows (.zip)](https://github.com/rokas-c/cs2-insta-smokes/archive/refs/heads/main.zip)** · [HTML only](https://github.com/rokas-c/cs2-insta-smokes/raw/refs/heads/main/Insta%20Smokes.html) · [Keyboard shortcuts](#keyboard-shortcuts)

![Mirage Top Mid sheet with five spawn positions and their matching aim points](images/mirage.jpg)

## Get started

1. Download the Windows ZIP, extract it, then double-click **Open Instas.exe**. Keep **Insta Smokes.html** beside the launcher. All 42 sheets are embedded in the HTML.
2. With Brave installed in its standard location, the launcher opens an app window and maximizes it on a secondary monitor when available. Otherwise, it opens the HTML in your default browser. Press **Q** to try the Mirage preset with Top Mid and Window.
3. Press **/** to search by map, destination or side. Try `ancient t`, `anubis ct` or `monster`. Press **Enter** to open the first result.

The library covers Ancient, Anubis, Cache, Dust II, Inferno, Mirage, Nuke and Overpass. Use **Add image** to bring in your own screenshots.

**Browser option** — The Windows launcher is unsigned. You can also download the HTML alone and open it directly in a desktop browser on any platform. The [launcher source](launcher/launcher.cs) is included for review.

## Set up a portrait monitor

<img src="images/split.jpg" alt="Mirage Top Mid and Window stacked on a portrait monitor" width="300" align="right">

Choose **Split** to stack two sheets vertically. Click the pane you want to change, then pick a thumbnail. A thin outline marks the active pane. Scroll to zoom and drag to pan.

### Save your usual pair

1. Open one or two sheets and adjust the zoom.
2. Click **Save preset** or press **P**.
3. Name the preset, choose a key and save it.

Right-click a preset to change its name, key or images. Drag presets to reorder them. Right-click a lineup image to open the preset picker near your cursor.

<img src="images/preset.jpg" alt="Preset editor with a name, keybind and two image selectors" width="400">

<br clear="all">

## Keyboard shortcuts

Shortcuts work while the viewer has keyboard focus.

| Key | Action |
| --- | --- |
| `/` | Search lineups |
| `1`–`9` | Open a numbered sheet |
| `←` / `→` | Previous or next sheet |
| `S` / `Space` | Toggle split view / switch active pane |
| `P` | Save the current view as a preset |
| `Shift` + `←` / `→` | Move a focused preset |
| `+` / `-` / `0` | Zoom in / zoom out / fit image |
| `B` / `F` | Toggle the library / fullscreen |
| `?` | Show all shortcuts |

## Local storage

Presets, edits and added images are saved in your browser profile. Keep the HTML file at the same path and use the same browser when updating. Clearing browser data can remove your changes.

## Lineup credits

The library includes community screenshots and guides from [setpos.gg](https://setpos.gg/) and [ismoke.to](https://ismoke.to/). Click a lineup title to find its original guide when available. The Mirage Top Mid sheet shown above is credited to [CS.MONEY](https://cs.money/).

Map updates can change throws. Check unfamiliar lineups in practice before relying on them in a match.
