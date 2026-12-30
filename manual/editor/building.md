# Building your game

A build turns your project into a game that runs on its own: a folder with a program to start, which needs no editor,
no .NET SDK and none of your source files. You can zip it up and give it to anyone with a Linux or Windows PC.

Mantra builds for **Linux x64** and **Windows x64**, and either one can be built on either system.

## The Build panel

Open it with **File > Build...** (**Ctrl+Shift+B**). It sits with Properties and Settings, and like any panel it can be
dragged anywhere. Everything you set here is saved with the project in `ProjectSettings/Build.json`, so it travels with
the project and everyone working on it builds the same game.

The toolbar has three buttons:

| Button | What it does |
| --- | --- |
| **Build** | Builds the game for every ticked platform. |
| **Build and Run** (**Ctrl+B**) | Builds for the computer you're on, without packing an archive, and starts the game when it is done. |
| **Cancel** | Stops the build that is running. |

If a scene has unsaved changes, the editor asks whether to save it first, since a build uses the saved files. A build
runs in the background, so you can keep working while it does. The status bar shows each step and how far along it
is.

### Scenes

The game's scenes, in order. Drag scenes here from the Assets panel, and drag them up or down the list to change the
order. **Add Open Scenes** adds the scenes you have open in the editor.

The first ticked scene is the **start scene**, the one the game opens first. It says **Start** next to its name. Untick
a scene to leave it out of the build while keeping it in the list. Right-click a scene for **Make Start Scene**,
**Include in Build** or **Leave Out of Build**, **Show in Assets** and **Remove from List**. Double-click one to find it
in the Assets panel.

The list keeps each scene by its asset ID, so renaming or moving a scene doesn't break it. A scene that was deleted
shows in red.

You only need to list the scenes that start things off. A scene that another scene points to through a scene field
(a [`SceneReference`](../scripting/scenes.md#scene-fields)) is added on its own, and the build's messages say why. For
example, a main scene that loads its levels by scene fields needs only itself in the list.

### Always Include

Assets that go in the build even if no scene uses them, such as files a script loads by name. Drag files or folders
here from the Assets panel. A folder includes everything in it.

A build looks for files and folders that only a script (or a text field of a component) names, and warns about the
ones it would leave out. For example, a script that plays `$"Sounds/{name}.wav"`, or a component whose Folder field
says `Sounds`, gives:

```
warning: Scripts/GameSounds.cs (line 60) names "Sounds/": the folder Sounds, but none of its 28 files are in the
build. Nothing in the game refers to them, so loading them by name will find nothing. Add the folder to Always
Include (Build panel), or refer to the files from a scene.
```

The warning is a hint: if the script never loads those files, ignore it.

### Platforms

**Linux x64**, **Windows x64**, or both. With none ticked, **Build** builds for the system you're on.

### Options

| Option | What it does |
| --- | --- |
| **Development** | Make a Development build instead of a Release build (see below). |
| **Server Build** | Make a dedicated server instead of the game: it starts with no window, graphics or sound, and serves players. Its folder ends in `-server`. See [Dedicated servers](../scripting/networking.md#dedicated-servers). |
| **Archive** | Also pack each build into one file to share: a `.tar.gz` for Linux and a `.zip` for Windows. |
| **Bake Modifiers** | Write the scenes' [Terrain Modifiers](../components/terrain-modifiers.md#in-a-game-build) into the game's copies of their terrains, so they cost nothing while playing. On by default. The project's terrains stay as they are. |
| **Output Folder** | Where builds go: a folder in the project (`Builds` by default) or anywhere else. New projects keep `Builds` out of source control. |
| **Clean Build** | Prepare every asset and the scripts again, ignoring what earlier builds kept. It is for the next build only, and turns itself off. |

### Last Build

After a build, the top of the panel shows how it went: how long it took, and for each platform the folder it made (click
it to open the folder) and how big the build is, by kind of content. Below are the build's messages. Errors and
warnings also go to the Console.

Double-click a message to see where it comes from: a script error opens the script at that line in your code editor,
and a warning about an asset shows the asset in the Assets panel. Hover a message to read all of it.

### The first build

The first build for a platform takes a minute or two longer, because the editor makes the **player** for that platform
first. The player is the Mantra runtime that runs every game: the engine, the .NET runtime, and the libraries for
graphics, sound, physics and input. It is made once per version of the engine and reused by every build after that,
so later builds take seconds.

## What a build holds

```text
Builds/
  MyGame-0.1.0-linux-x64/          the game: copy or share this whole folder
    MyGame                         the program to run (MyGame.exe on Windows)
    Data/                          your game's scenes, assets, settings and scripts
    ThirdPartyNotices.txt          the licenses of the libraries the game uses
    NOTICE.txt
    ...                            the Mantra runtime
  MyGame-0.1.0-linux-x64.tar.gz    the same folder packed into one file
  MyGame-0.1.0-linux-x64.report.txt
  MyGame-0.1.0-linux-x64.symbols/  Release builds only: for reading crash reports, don't ship it
```

The name and version come from **Settings > Project** (**Game Name** and **Version**).

Only the assets your game uses go in. The build starts from the scenes in the list and the **Always Include** entries,
and follows every reference from there: scenes to prefabs, prefabs to materials, materials to textures, and so on.
Test scenes and assets nothing uses stay out.

- Scripts are compiled into one file in `Data/Scripts`. Your `.cs` files aren't shipped.
- FBX models go in already imported, which loads faster.
- Sky images (`.hdr`) go in with their lighting already worked out, in a `.hdr.sky` file beside each one (about
  0.7 MB for a 1024x512 sky). Working it out takes a few hundred milliseconds per sky, which the game would otherwise
  spend when a scene with that sky loads. Builds keep the results in the project's `Library` and only work them out
  again when the sky image changes. The editor keeps the same in `Library/ImportCache`, so playing in the editor
  doesn't work them out every time either.
- Textures go in [compressed](../components/materials.md#compression), as their settings say, in a file beside each one
  such as `Crate.png.color.texture`. The picture itself is left out when only materials use it; a texture that a scene or a
  prefab names, or that no material uses, keeps its picture too. Builds use what the editor has already compressed.
- [Custom shaders](../components/custom-shaders.md) go in already compiled, in a `.shader.spirv` file beside each
  one (about 300 KB each), with the ray-traced reflection passes in `Data/Library/ShaderCache`; the `.shader` code
  isn't shipped. The engine's own sample shaders go in the same way, in `Data/Library/BuiltinCache/Shaders`, but only
  the ones the game uses. Compiling takes a few seconds per shader; builds keep the results in the project's `Library`
  and only compile a shader again when its file, a file it includes, or the engine changes. A shader with an error is
  an **error** that names its file and line (double-click it to open the code there), and nothing is built.
- Terrains go in with their scene's [Terrain Modifiers](../components/terrain-modifiers.md#in-a-game-build) written
  into them (unless **Bake Modifiers** is off). The project's own terrain files don't change.
- Terrains' [built-in surfaces](../components/terrain.md#built-in-surfaces) go in already made, in
  `Data/Library/BuiltinCache` (about 1 MB each), but only the ones the shipped terrains use.
- The project settings go in `Data/Settings`, so the game has the same graphics, audio, input, physics and UI settings
  as in the editor.
- The [plugins](plugins.md#plugins-in-a-build) the project turns on go in `Data/Plugins`, without their editor-only
  files. A plugin that is turned on but missing is an **error**.

A reference to a file that isn't in the project any more is a **warning**: the build is made, and the warning names the
file that has the reference. A scene in the list that doesn't exist, no scenes at all, or a script or shader that
doesn't compile is an **error**, and nothing is built.

A build that fails part way never leaves a folder that looks like a finished game: each platform's folder is put
together under a `.partial` name and gets its real name only when it is complete, and the next build clears anything
left over. When a build can't write its files, the error says why and what to do:

- **The disk is full.** Free some space, or set the output folder to another disk.
- **A file is in use.** The previous build's folder is replaced, so if the game is still running from it, close it.
- **The folder can't be written.** The output folder may be read-only.
- **The runtime is missing or incomplete.** Delete the runtime's folder that the error names, and build again to make it
  again.

## The build report

Each platform's build writes a report beside its folder, as text (`.report.txt`) and as JSON (`.report.json`) for
other tools. It shows:

- how long the build took, and how many assets were prepared and shaders compiled again,
- the size of the build by kind of content (runtime, models, audio, textures, shaders...),
- the scenes and which ones were added because another scene points to them,
- the largest assets,
- every warning and error.

The report is the quickest way to see what makes a build big.

## Building from the command line

The editor can also build without opening a window, for example on a build server. Give its program the project's
folder:

```text
Mantra.Editor --build ~/Documents/Mantra/MyGame
```

It builds what the Build panel is set to. Options change one build without changing the settings:

| Option | What it does |
| --- | --- |
| `--platform linux-x64,win-x64` | Build these platforms. |
| `--development` / `--release` | Make a Development or a Release build. |
| `--dedicated-server` / `--game` | Make a dedicated server, or the game players play. |
| `--out <folder>` | Put the builds in this folder. |
| `--no-archive` | Don't make the `.tar.gz` or `.zip`. |
| `--clean` | Prepare every asset and the scripts again, ignoring what earlier builds kept. |

The program prints each step and then the build report. It exits with `0` when the game was built, `1` when the build
failed (the errors say why), and `2` when it couldn't start, for example when the folder isn't a project.

A build uses the baked light already in the project. To bake a scene's light from the command line first, see
[Baking from the command line](../components/probes.md#baking-from-the-command-line).

### Build.json

The Build panel's settings are kept in `ProjectSettings/Build.json`, which you can also edit by hand or from a script:

```json
{
  "Scenes": [
    { "Scene": "060f39901c5b412ebec182dcad97647b", "Enabled": true }
  ],
  "AlwaysInclude": [],
  "Platforms": [ "linux-x64", "win-x64" ],
  "Development": false,
  "DedicatedServer": false,
  "BakeTerrainModifiers": true,
  "OutputFolder": "Builds",
  "Archive": true
}
```

A scene is named by its asset ID, which is in its `.meta` file (`Main.scene.meta`). **AlwaysInclude** takes asset IDs
or paths from the `Assets` folder. An empty **Platforms** list builds for the system you're on.

## Development and Release builds

| | Development | Release |
| --- | --- | --- |
| Use it for | Testing on another computer | Giving the game to players |
| Script errors in the log | With file and line numbers | Without line numbers |
| The log in the terminal | Shown as well | Only in the log file |
| The log on screen | A badge counts errors and warnings; the ` key shows the latest messages | None |
| Debugging symbols | In the build | In a `.symbols` folder beside the build, not shipped |
| `Application.IsDevelopmentBuild` | `true` | `false` |

Scripts can leave code out of one kind of build. See
[Editor, Development and Release code](../scripting/application.md#editor-development-and-release-code).

### The log on screen

A Development build shows its log on screen, so you can test on another computer without a terminal open. As soon as
something logs an error or a warning, a badge in the top-right corner counts them. Press the **`** key (left of **1**)
to open the log: the latest messages, newest last, each with the script file and line it came from, such as
`(BoardView.cs:87)`. Press it again to close it. The game doesn't see this key in a Development build.

The panel keeps the last 200 messages; `Player.log` keeps everything. The overlay draws over the game but is not part
of it: scripts can't find it, and it takes no clicks.

## The game's name, icon and window

**Settings > Project** holds what a build takes about the game itself:

| Setting | What it does |
| --- | --- |
| **Game Name**, **Version**, **Company** | Name the program and the build's folder, and set where players' files go. |
| **Icon** | A PNG image in your project, square and at least 256 x 256 pixels. Drag it from the Assets panel. It becomes the window's icon on every system, and on Windows the icon of the `.exe` in Explorer, the taskbar and shortcuts. Without one, the game has the system's default icon. |

### The window

The **Window** section, saved in `ProjectSettings/Window.json`, says how the game's window opens:

| Setting | What it does |
| --- | --- |
| **Start In** | **Windowed**, or **Full Screen** (covering the whole screen at its own resolution). |
| **Width**, **Height** | The window's size in windowed mode, in pixels (at least 320). A window that would be bigger than the screen is made to fit. |
| **Resizable** | Players can drag the window's edges. |
| **Alt+Enter / F11** | Players can switch between windowed and full screen with Alt+Enter or F11. |
| **Remember Window** | The game opens the next time as the player left it: full screen or windowed, and the window's size. |
| **Run in Background** | The game keeps running while another window is in front. Untick it to stop time and sound until the player comes back. |

Scripts can change the window too, for an options menu: see [The game's window](../scripting/window.md). In the
editor, Play mode shows the game in the Game view, whatever these settings say.

## When a built game runs

The game opens its window and shows the Mantra logo, then the [BRUTAL](#licenses) logo, about two seconds each, while
it loads its start scene, then plays it. The logo time isn't wasted: besides loading the scene, the game prepares the drawing setups (pipelines)
its anti-aliasing needs (MSAA in particular), and the ones for water and see-through materials if the game has any, so
the first frame of the game, and the first one to show water or glass, doesn't pause to make them. The graphics
driver's compiled form of them is kept in the game's user data folder (`Cache/PipelineCache.bin`), so later runs
prepare them faster. Deleting it is harmless. Each run writes a log, `Player.log`, in the game's user data folder:

| System | Folder |
| --- | --- |
| Linux | `~/.local/share/<Company>/<Game Name>/Logs/` |
| Windows | `%APPDATA%\<Company>\<Game Name>\Logs\` |

The log says how long the start scene took to load, how many drawing setups were prepared, and when the first frame
was drawn, which helps when a game is slow to start. The `<Company>` folder is left out when
**Settings > Project > Company** is empty. The last five runs are kept
(`Player-1.log` is the run before). When a player reports a problem, ask for this file.

When the game asks for a file by name that the build left out (an audio clip, a prefab, a model or a scene), the
log says so and how to fix it: `Audio clip "Sounds/hit.wav" was not found; the source stays silent. It is not in this
build: ... Add the file, or its folder, to Always Include.`

If the game can't start, for example when its `Data` folder is missing or no graphics card with Vulkan support can be
used, it shows a message saying why and where the log is. A build records which version of the Mantra runtime it was
made with, so a game whose files come from two different builds (a new `Data` folder copied over an old game, say)
says so at start, instead of failing later when a script calls something the program doesn't have. Unpacking the
whole game again, into an empty folder, fixes it. If it crashes, the details are saved to a `crash-....txt` file
beside the log. If the graphics card stops responding (the driver reports the device as lost), the game says so in a
message, saves the same crash file and exits with code 4, rather than hanging.

A few options help when testing a build from a terminal:

| Option | What it does |
| --- | --- |
| `--log <file>` | Write the log to this file. |
| `--data <folder>` | Play another build's `Data` folder. If it was made for another version of the runtime, the game still starts, with a warning in the log. |
| `--headless` | Run with no window, graphics or sound, for a server or a test player. See [Dedicated servers](../scripting/networking.md#dedicated-servers). |
| `--quit-after <frames>` or `--quit-after <seconds>s` | Quit by itself, for automated tests (`--quit-after 600`, `--quit-after 10s`). |
| `--quit-with-input` | Quit when its standard input closes. A program that starts the game through a pipe, such as a test tool, uses it so the game never outlives it, even after a crash. |
| `--profile-run [frames]` | Record the game with the profiler, then quit. See below. |
| `--capture <folder>`, `--screenshot <file>` | Save pictures of the game while it plays, or a single one. See [Frame Capture](frame-capture.md#from-the-command-line). |

A game made with [Networking](../scripting/networking.md#options) also takes the server options, such as `--server`,
`--connect` and `--port`.

### Playing a project without a build

While you work on a game, the player program can run the project's own folder, with no build. It is built with Mantra
(`src/Mantra.Player`); run it with `dotnet Mantra.Player.dll` from its build folder:

```text
dotnet Mantra.Player.dll --project ~/Documents/Mantra/MyGame
```

It plays the first ticked scene in the Build panel's **Scenes** as a Development game. It builds the project's scripts
first, or reuses them when nothing changed, and loads the plugins the project turns on. Its saves go in the project's
`Library/UserData` folder, away from any installed copy of the game. It takes the same options as a built game, so
`--project <folder> --headless --server` runs a server straight from the project.

Two more options are only for a project folder:

| Option | What it does |
| --- | --- |
| `--scene <scene>` | Start from this scene instead: an asset ID, or a path in `Assets` such as `Scenes/Arena.scene`. It needn't be in the Build panel. |
| `--plugins <folder>` | Where the official plugins are, when the player program isn't beside the editor. |

The editor uses them when [Networking](../scripting/networking.md#trying-it-in-the-editor) starts a server and player
windows for **Play**.

### Profiling a built game

The editor's Play mode shares the computer with the editor, so a built game is the truest measure of how fast your game
runs. `--profile-run` records it:

```
./MyGame --profile-run 600 --profile-warmup 120
```

The game starts as usual (splash included), lets the warm-up frames pass (default 120) so loading and first-frame
costs settle, collects the garbage once (so loading leftovers don't skew the run), records the given number of frames
(default 600), then quits. It prints the report and saves:

| File | What it is |
| --- | --- |
| `run_<date>.mprof` | The capture, for the editor's Profiler panel. |
| `run_<date>.mprof.report.txt`, `latest.txt` | The text report: frame times, CPU and GPU time, the busiest markers and passes. |
| `run_<date>.mprof.summary.json` | The same numbers for scripts and tools. |

They go in the `Profiler` folder of the game's user data folder, or wherever `--profile-out <folder>` says. To look
at a capture in the editor, put it in your project's `Library/Profiler` folder (or point `--profile-out` there): the
Profiler panel lists it under **Open**. Release and
Development builds can both be profiled; profile a Release build for numbers that match what players get.

## Licenses

A build ships `ThirdPartyNotices.txt` and `NOTICE.txt` with the license texts and notices of the libraries Mantra uses.
Keep them with your game. Some licenses ask for more than a file, so read `ThirdPartyNotices.txt` before you release a
game.

The engine's built-in fonts ship inside it, unmodified, and their license texts are in the build's `Fonts` folder:
Ubuntu (`UFL.txt`, the Ubuntu Font Licence), Noto Sans Symbols 2 (`NotoSansSymbols2-OFL.txt`, the SIL Open Font
License) and DejaVu Sans (`DejaVu-LICENSE.txt`, the Bitstream Vera license). None of them asks for more than keeping
those files with the game.

Mantra is built on the BRUTAL game development framework, whose license asks every game made with it to:

- show the BRUTAL logo before gameplay starts. Every built game does this by itself: the logo and BRUTAL's copyright
  line show on a black screen as the game starts, right after a Mantra logo of the same width, and it can't be turned
  off;
- credit BRUTAL in the game's credits. If your game has a credits screen, add this line to it:
  *BRUTAL game development framework is Copyright (c) 2024 Ahwoo Limited.*;
- ship its `NOTICE.txt`, which every build does.

## Coming later

- Smaller builds that load faster: an **Optimized** build that leaves out the parts of .NET and the engine that your
  game doesn't use. An Optimized build takes longer to make, so normal builds stay quick.
- macOS.
