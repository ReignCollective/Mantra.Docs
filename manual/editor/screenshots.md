# Game view screenshots

Press **Ctrl+Print Screen** (Cmd+Print Screen on a Mac keyboard), or choose **Debug > Take Game Screenshot**, to save
a picture of what the **Game** view shows. It works while you play, which is when you usually want one, and while the
game is stopped. To save many pictures in a row while the game plays, see [Frame Capture](frame-capture.md).

The picture is exactly what the game draws:

- **At the game's resolution.** With the Game view's resolution set to a fixed size, such as 1920 x 1080, the file is
  that size even when the view shows it smaller. With **Free Aspect** it is the size of the view, in your display's
  real pixels.
- **Without the editor.** The Game view's own overlays (Stats, the exposure meter, Maximize on Play) are not in it.
  The game's UI (its canvases) is, because it is part of what the player sees.

When the **Game** tab is behind another tab, the screenshot brings it to the front first and waits a few frames so
exposure, anti-aliasing and reflections can settle before the picture is taken.

## Where screenshots go

Screenshots are saved in the **Screenshots** folder of your project, next to **Assets**. They are not inside Assets on
purpose: they are never imported as textures, and they are not part of a build. Each file is named after the open
scene and the time it was taken, for example `Atrium 2026-12-09 22-41-07.png`. Two in the same second get `2`, `3`
and so on added to the name.

The status bar at the bottom of the window shows the file's name when it has been saved. **Debug > Open Screenshots
Folder** opens the folder in your file manager. If the Screenshots folder is in your project's version control, you
may want to ignore it.

## PNG or JPEG

**Settings > Editor > Screenshots > Format** picks the file type. The setting is yours, saved on this computer, not
in the project.

| Format | What you get |
| --- | --- |
| PNG (the default) | Every pixel exactly as rendered. Best for sharing, for comparing two versions of a scene, and for anything you will edit further. About 1 to 4 MB at 1080p, depending on the scene. |
| JPEG | Quality 92, with color at full resolution, so thin lines and text stay sharp. Looks the same to the eye at about a fifth of the size. Good for a large collection of progress shots. |

## About the shortcut

Print Screen on its own is the operating system's: on Windows 11 it usually opens the Snipping Tool, and on Linux
desktops it opens the system's screenshot tool. Adding Ctrl leaves the system's own Print Screen shortcuts alone on
the usual setups:

- **Windows** sends the key to the editor when it comes back up, so the screenshot is taken as you let go of Print
  Screen, not as you press it.
- **GNOME** (Ubuntu, Fedora) uses Print Screen, Shift+Print Screen and Alt+Print Screen, and **KDE Plasma** uses
  Print Screen with Shift or Meta. Ctrl+Print Screen is free on both.

If a screenshot tool of your own (a game overlay, a capture program) has taken Ctrl+Print Screen, the editor never
sees the key. Use **Debug > Take Game Screenshot** instead, or change that tool's shortcut.

Some laptop keyboards have no Print Screen key, or put it behind the Fn key: press Fn as well, or use the Debug menu.
