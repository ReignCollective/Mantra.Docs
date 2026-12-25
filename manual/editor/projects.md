# Projects and bringing in files

A Mantra project is a folder with an `Assets` folder (your scenes, models, textures, scripts and other assets) and a
`ProjectSettings` folder (input actions, graphics, physics and the other project settings). The editor opens the
project you used last.

## Opening a project

Choose **File > Open Project...**. Your system's own folder browser opens: the Explorer dialog on Windows, and your
desktop's file picker on Linux. Go to the project's folder (the one that holds `Assets` and `ProjectSettings`) and
click **Open**. The browser starts in the folder that holds the current project, so another project next to it is one
click away.

If the scene has unsaved changes, the editor asks whether to save them first. A folder that isn't a Mantra project is
not opened, and the editor says why.

## Which scene opens with a project

A project opens with the scene you had open last time, along with any scenes you had open alongside it. Saving a scene
or opening one counts; starting a new, unsaved scene doesn't, so the last saved scene still opens next time.

This is remembered for you alone, on your computer, in the project's `Library/LastScene.json` (never in the scene files
or `ProjectSettings`, so it doesn't change anything for others working on the project). Scenes are remembered by their
asset ID, so a scene you rename in the **Assets** panel still opens.

When nothing is remembered, for example in a project you just copied or cloned without its `Library` folder, the editor
opens the scene in `Assets/Scenes` that was saved most recently. A project with no saved scenes opens a new, unsaved
scene.

## How long opening takes

When you open a project, the editor appears and answers straight away while the scene you had open last loads in the
background. The Scene view says "Opening "Office"... 40%" and the window title "Opening Office...". Meanwhile the menus,
the Assets panel, the Console and Settings work, and you can open another scene or project instead (the wait stops
there). The Hierarchy, Properties, Scene Lighting and the Scene view wait, and so do Play and Save, because the scene
isn't in yet. Everything the scene uses is read and decoded on all your processor's cores and put on the graphics
card a part each frame; once it is all there, the scene's objects are made, which takes a moment, and it appears
complete, with nothing popping in. The scenes that were open alongside it come back with it.

If your scripts changed since the last start, they compile meanwhile. A big scene (1 MB of scene files or more) waits for
them, for up to 30 seconds, so its objects are only made once; the Scene view then says "compiling scripts". A smaller
scene appears right away and gets its scripts as soon as they are compiled.

When the scene is shown, the status bar says how long that took, for example "Ready in 4.2 s, the editor answered
from 1.3 s". The editor also writes each step to the project's `Library/Profiler/startup.txt`:

```text
Ready in 4.21 s (the editor drawn, with its scene)
The editor answered from 1.31 s, while the scene opened in the background
  .NET start                  0.06 s
  Window and UI               0.30 s
  Project and panels          0.35 s
  Scene renderer              0.40 s
  Scripts (last build)        0.02 s
  Open scene                  0.03 s
  Other setup                 0.02 s
  First frame                 0.13 s
  Loading the scene           1.40 s
  Making its objects          0.25 s
  First frame with it         1.25 s

GPU pipelines: 58 built, 4.10 s of work (on worker threads, several at once), the main thread waited 0.05 s for them; the cache kept from earlier runs had 3.1 MB
Textures: 33 decoded ahead on other cores, 0 decoded when first drawn; 33 read back from Library/ImportCache/Textures
Scripts: loaded the last build (no script changed since)
```

- The steps up to **First frame** come before the editor answers. **Loading the scene** is the wait while the scene's
  models, textures, sky and terrains are read, decoded and put on the graphics card, with the editor answering.
  **Waiting for scripts** is only listed when a big scene was loaded before the scripts were compiled.
  **Making its objects** builds the scene itself, and **First frame with it** is the first frame that draws it.
- **GPU pipelines** are the graphics driver compiling the engine's shaders for your graphics card. The editor starts
  them before it opens the scene and builds many at once on worker threads, using all your processor's cores, while
  the scene loads. The "of work" figure adds up every thread's time, so it can be longer than the whole start; what
  matters is how long the main thread **waited** for them, which shows up in the first frames. The driver keeps what it
  compiled, so later starts are much faster than the first one, and after a driver update or a new version of Mantra
  (whose shaders changed) it compiles them again. The "cache" part says whether a kept cache was found. In the Profiler,
  a frame that waited for one shows it as **Wait.Pipeline**.
- **Textures decoded when first drawn** should be 0 after a normal start. Each one there made the first frame wait.

The file is rewritten at every start (the scripts line is filled in once a build that was still running finishes). It
is a good thing to attach when you report that opening is slow.

### What is kept between starts

The editor keeps work that comes out the same every time in the project's `Library` folder, so the next start skips
it:

| Kept in | What it is |
| --- | --- |
| `Library/ImportCache` | Imported models, and skies worked out for lighting. Made again when the source file changes. |
| `Library/ImportCache/Textures` | Your textures, decoded. Reading one back is quicker than decoding its PNG or JPEG again. An entry is made the first time a texture is decoded, and is used only while the texture's file is unchanged: edit the file and it is decoded and kept again. Import settings such as Max Size apply after, so changing them needs no new entry. It takes roughly the size of the PNG files again (27 MB for 21 MB of PNGs). Entries of deleted textures stay until you delete the folder. The [compressed](../components/materials.md#compression) textures are kept here too (`.texture` files), at the size they take in graphics memory. |
| `Library/BuiltinCache` | The built-in terrain surfaces (rock, dirt, snow, grass), which take several seconds of processor time to make. |
| `Library/InteriorLight` | How much daylight reaches each spot in buildings with an [Interior Volume](../components/interior-volume.md). At most 256 MB. |
| `Library/ScriptAssemblies` | Your compiled scripts. If no script (and no Mantra assembly they use) changed since the last build, and that build had no errors or warnings, the editor loads it at once instead of building again, so **Play** works straight away. Any change builds them as before. |
| `Library/PlayerScripts` | The same scripts, compiled for a player that runs the project without a build, such as the server **Play as Client** starts. It is kept and reused in the same way. |

Deleting the `Library` folder is always safe: everything in it is made again, at the cost of a slower next start.

## Making a new project

Choose **File > New Project...** and fill in:

| Field | What it is |
| --- | --- |
| **Name** | The project's name. The project is made in a new folder with this name. |
| **Location** | The folder the project's folder goes in. Click **Browse...** to choose it with the system's folder browser, or type it. |

**Create** stays greyed out, with the reason shown, while the name can't be used or a non-empty folder with that name is
already there.

## Importing files

To copy files from elsewhere on your computer into the project, either:

- drag them from your file manager onto a folder in the **Assets** panel (or onto the Scene view or Hierarchy, for a
  model), or
- right-click in the **Assets** panel, choose **Import Files...**, and pick one or more files in the system's file
  browser. They are copied into the folder you right-clicked, or the folder the panel shows.

The next **Import Files...** starts in the folder you last imported from.

## Missing files

When a scene opens, the **Console** lists every asset slot that names a file the project doesn't have, with where it
is used, for example:

> Scene "World": Terrain > Data on "Surroundings" names a file that is not in the project (asset ID 53fe0198...).

The scene still opens; those slots just show **Missing** in **Properties**, and draw nothing. This usually means the
file is made by a tool or generator that hasn't been run yet in this copy of the project, or that it was never
committed.

### Projects that use Git LFS

Projects often keep big files (terrains, textures, models) in Git LFS. A copy cloned without Git LFS installed has a
small text "pointer" in place of each of those files, which can't be loaded. When a project opens, the editor looks for
them and says so in the **Console** ("... are only a Git LFS pointer, not the file itself"). Install Git LFS, then run
`git lfs pull` in the project's folder and reopen the scene.

## On Linux: which file browser opens

On Linux the editor asks the desktop for its file picker through the *XDG desktop portal*, so GNOME, KDE and most other
desktops show their own. Most desktop installs already have it. When no portal is running, the editor uses
[zenity](https://help.gnome.org/users/zenity/stable/) instead.

On a minimal system with neither (for example a bare window manager), no file browser can open. Then:

- **Open Project...** asks for the project's folder as a path you type, and the status bar says why.
- **Browse...** buttons leave the path to be typed in their field.
- **Import Files...** suggests dropping the files on the Assets panel instead.

To get the file browser, install `xdg-desktop-portal` with the portal for your desktop (such as
`xdg-desktop-portal-gtk` or `xdg-desktop-portal-kde`), or install `zenity`.

## If the graphics card stops responding

Rarely, the graphics driver reports that the graphics card was *lost*: the card hit a fault, the driver reset it, or one
frame took far too long. Nothing more can be drawn after that, so the editor closes at once instead of hanging:

- each scene with unsaved changes is saved beside it as `Name (recovered <date> <time>).scene`, so it shows in
  **File > Open** next time. Open it, check it, and save it under the scene's own name to keep the changes. The scene
  file itself is never overwritten;
- a short report (graphics card, graphics settings, whether the game was playing, and the error) is written to
  `Library/Recovery/device-lost <date> <time>.txt`. Include it when reporting the problem;
- a message box says what happened and where those files are. The editor exits with code 4.

A built game does the same: it shows a message, saves a `crash-....txt` file beside its log, and exits with code 4.
