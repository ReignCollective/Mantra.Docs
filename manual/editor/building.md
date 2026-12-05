# Building your game

A build turns your project into a game that runs on its own: a folder with a program to start, which needs no editor,
no .NET SDK and none of your source files. You can zip it up and give it to anyone with a Linux or Windows PC.

Mantra builds for **Linux x64** and **Windows x64**, and either one can be built on either system.

> [!NOTE]
> Builds are new. For now you set them up in a small settings file and start them from the command line. A **Build**
> panel in the editor, with **Build and Run**, comes next.

## Setting up a build

A project's build settings are in `ProjectSettings/Build.json`. They travel with the project, so everyone working on it
builds the same game.

```json
{
  "Scenes": [
    { "Scene": "060f39901c5b412ebec182dcad97647b", "Enabled": true }
  ],
  "AlwaysInclude": [],
  "Platforms": [ "linux-x64", "win-x64" ],
  "Development": false,
  "OutputFolder": "Builds",
  "Archive": true
}
```

| Setting | What it does |
| --- | --- |
| **Scenes** | The game's scenes, in order. The first one that is enabled is the **start scene**, the one the game opens first. A scene is named by its asset ID, which is in its `.meta` file (`Main.scene.meta`), so renaming or moving the scene doesn't break the list. |
| **AlwaysInclude** | Assets that go in the build even if no scene uses them, by asset ID or by path from the `Assets` folder. A folder includes everything in it. Use it for files that a script loads by name. |
| **Platforms** | `linux-x64`, `win-x64`, or both. Leave it empty to build for the system you're on. |
| **Development** | `true` for a Development build, `false` for a Release build (see below). |
| **OutputFolder** | Where builds go: a folder in the project (`Builds` by default) or a full path. New projects keep `Builds` out of source control. |
| **Archive** | Also pack each build into one file to share: a `.tar.gz` for Linux and a `.zip` for Windows. |

You only need to list the scenes that start things off. A scene that another scene points to through a scene field
(a [`SceneReference`](../scripting/scenes.md#scene-fields)) is added on its own, and the build report says why. For example, a
main scene that loads its levels by scene fields needs only itself in the list.

## Building

Build from a terminal with the editor's program and the project's folder:

```text
Mantra.Editor --build ~/Documents/Mantra/MyGame
```

Builds don't open a window, so they also work on a build server. Options change one build without changing
`Build.json`:

| Option | What it does |
| --- | --- |
| `--platform linux-x64,win-x64` | Build these platforms. |
| `--development` / `--release` | Make a Development or a Release build. |
| `--out <folder>` | Put the builds in this folder. |
| `--no-archive` | Don't make the `.tar.gz` or `.zip`. |
| `--clean` | Prepare every asset and the scripts again, ignoring what earlier builds kept. |

The program prints each step and then the build report. It exits with `0` when the game was built, `1` when the build
failed (the errors say why), and `2` when it couldn't start, for example when the folder isn't a project.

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

Only the assets your game uses go in. The build starts from the scenes in the list and the **AlwaysInclude** entries,
and follows every reference from there: scenes to prefabs, prefabs to materials, materials to textures, and so on.
Test scenes and assets nothing uses stay out.

- Scripts are compiled into one file in `Data/Scripts`. Your `.cs` files aren't shipped.
- FBX models go in already imported, which loads faster.
- The project settings go in `Data/Settings`, so the game has the same graphics, audio, input, physics and UI settings
  as in the editor.

A reference to a file that isn't in the project any more is a **warning**: the build is made, and the warning names the
file that has the reference. A scene in the list that doesn't exist, no scenes at all, or a script that doesn't compile
is an **error**, and nothing is built.

## The build report

Each platform's build writes a report beside its folder, as text (`.report.txt`) and as JSON (`.report.json`) for
other tools. It shows:

- how long the build took,
- the size of the build by kind of content (runtime, models, audio, textures...),
- the scenes and which ones were added because another scene points to them,
- the largest assets,
- every warning and error.

The report is the quickest way to see what makes a build big.

## Development and Release builds

| | Development | Release |
| --- | --- | --- |
| Use it for | Testing on another computer | Giving the game to players |
| Script errors in the log | With file and line numbers | Without line numbers |
| The log in the terminal | Shown as well | Only in the log file |
| Debugging symbols | In the build | In a `.symbols` folder beside the build, not shipped |
| `Application.IsDevelopmentBuild` | `true` | `false` |

Scripts can leave code out of one kind of build. See
[Editor, Development and Release code](../scripting/application.md#editor-development-and-release-code).

## When a built game runs

The game opens its window, loads its start scene and plays it. Each run writes a log, `Player.log`, in the game's user
data folder:

| System | Folder |
| --- | --- |
| Linux | `~/.local/share/<Company>/<Game Name>/Logs/` |
| Windows | `%APPDATA%\<Company>\<Game Name>\Logs\` |

The `<Company>` folder is left out when **Settings > Project > Company** is empty. The last five runs are kept
(`Player-1.log` is the run before). When a player reports a problem, ask for this file.

If the game can't start, for example when its `Data` folder is missing or no graphics card with Vulkan support can be
used, it shows a message saying why and where the log is. If it crashes, the details are saved to a `crash-....txt` file
beside the log.

A few options help when testing a build from a terminal:

| Option | What it does |
| --- | --- |
| `--log <file>` | Write the log to this file. |
| `--data <folder>` | Play another build's `Data` folder. |
| `--quit-after <frames>` or `--quit-after <seconds>s` | Quit by itself, for automated tests (`--quit-after 600`, `--quit-after 10s`). |

## Licenses

A build ships `ThirdPartyNotices.txt` and `NOTICE.txt` with the license texts and notices of the libraries Mantra uses.
Keep them with your game. Some licenses ask for more than a file, so read `ThirdPartyNotices.txt` before you release a
game.

## Coming later

- The **Build** panel in the editor, with the scene list, **Build and Run**, progress and the report.
- Window settings (fullscreen, window size), a game icon, and saving players' own settings.
- Smaller builds that load faster: compressed textures, and an **Optimized** build that leaves out the parts of .NET
  and the engine that your game doesn't use. An Optimized build takes longer to make, so normal builds stay quick.
- macOS.
