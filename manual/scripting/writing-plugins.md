# Writing a plugin

A [plugin](../editor/plugins.md) is code the engine loads only for projects that turn it on. Write one when the code
belongs to many projects but not every project needs it, such as networking, a weather system or a dialogue tool.
For code only one game needs, use ordinary [scripts](first-script.md).

A plugin is made of one or two C# projects:

- **The runtime part** (needed). It holds the components, the classes scripts use, and the code that runs in the
  editor's Play mode and in built games.
- **The Editor part** (optional). It adds settings pages, menus, gizmos and other tools to the editor. Games never
  load it.

## The folder

Mantra reads a plugin from a folder named after its id:

```
studio.weather/
  plugin.json               what the plugin is (below)
  Runtime/                  the runtime part's DLLs, and the packages they use
  Native/linux-x64/         native libraries for each platform (optional)
  Native/win-x64/
  Editor/                   the Editor part's DLLs (optional)
  LICENSE.txt, NOTICE.txt   copied into games with the plugin (optional)
```

You don't put this together by hand: building the plugin's projects lays it out (see
[the runtime project](#the-runtime-project)). To try a plugin, copy the folder into a project's `Plugins` folder and
turn it on in **Settings > Plugins**.

## plugin.json

```json
{
  "id": "studio.weather",
  "name": "Weather",
  "version": "1.0.0",
  "engine": "0.3",
  "description": "Rain, snow and wind.",
  "dependencies": []
}
```

| Field | What it is |
| --- | --- |
| `id` | The plugin's unique id. It starts with a lower-case letter and uses lower-case letters, digits, dots, dashes and underscores. Projects turn plugins on by id, and scripts get the define `MANTRA_PLUGIN_STUDIO_WEATHER` for this one. |
| `name` | The name people see. |
| `version` | The plugin's own version, as MAJOR.MINOR.PATCH. A built game remembers it and won't start with another version. |
| `engine` | The Mantra version it was made for, as MAJOR.MINOR. Before Mantra 1.0 it loads only into that exact MAJOR.MINOR. From 1.0 on, it loads into that version or a later one with the same MAJOR. |
| `description` | One sentence, shown on the Plugins page. |
| `dependencies` | Ids of plugins this one needs. They must be turned on too, and they load first. |

## The runtime project

A class library that references `Mantra.Engine.dll` from the Mantra program's folder and imports
`MantraPlugin.targets` from the same folder. Keep `plugin.json` next to the `.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <MantraPluginId>studio.weather</MantraPluginId>
    <!-- The folder Mantra's program is in. -->
    <MantraDir>/path/to/Mantra</MantraDir>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Mantra.Engine" HintPath="$(MantraDir)/Mantra.Engine.dll" Private="false" />
  </ItemGroup>
  <Import Project="$(MantraDir)/MantraPlugin.targets" />
</Project>
```

`Private="false"` matters: the program that loads the plugin already has Mantra's own DLLs. After each build,
`MantraPlugin.targets` lays the plugin out in `bin/<Configuration>/net10.0/plugin/<id>/`:

- `plugin.json`.
- The project's DLL, in `Runtime/`.
- The DLLs of the NuGet packages the project references itself, in `Runtime/`. A package used only through another
  package isn't copied: add its DLL as a `<MantraPluginShip Include="..." />` item.
- The project's `Native/` folder, if it has one.
- Any `LICENSE*` and `NOTICE*` files next to the `.csproj`.

### The Plugin class

A plugin can have one class that is told when it loads. Name it with an assembly attribute:

<!-- fragment -->
```csharp
using Mantra.Engine;

[assembly: MantraPlugin(typeof(Weather.WeatherPlugin))]

namespace Weather;

public sealed class WeatherSettings
{
    public float Wind { get; set; } = 2f;
}

public sealed class WeatherPlugin : Plugin
{
    public static WeatherSettings Settings { get; private set; } = new();

    protected override void Loaded()
    {
        // Read the settings again each time Play starts, so edits made in the editor apply at the next Play.
        EngineHooks.PlayStarting += _ => Settings = Context.Settings<WeatherSettings>();
    }

    protected override void Unloading()
    {
        // The program is closing.
    }
}
```

`Loaded` runs once, before the project's scripts load. If it throws, the plugin shows **Can't load** on the Plugins
page and the error goes to the Console. `Context` tells the plugin about itself:

| Member | What it is |
| --- | --- |
| `Manifest` | Its `plugin.json`. |
| `Folder` | Its folder (in a built game, `Data/Plugins/<id>`). |
| `Source` | `Official`, `Project` or `Game` (loaded by a built game). |
| `IsEditor` | True in the editor and its command-line tools, false in a built game. |
| `SettingsFolder` | The project's settings folder (`ProjectSettings` in the editor, `Data/Settings` in a game). In the editor it changes when another project that uses the plugin opens. |
| `Settings<T>(fileName)` | Its settings from `<fileName>` in that folder (by default the class name + `.json`), or new defaults when there's no file. Builds copy every settings file, so games read the same values. |

### Components and other types

Components, [data assets](data-assets.md) and [graph](node-graphs.md) kinds and nodes in a plugin are found the
same way as the engine's. Its components show in **Add Component**, under their
[`[ComponentMenu]`](component-menu.md) path, and save in scenes like any other. Scripts can use every public class in
the plugin.

### Running every frame

Code that isn't a component runs in the frame through `EngineHooks`. `Add` runs a callback at one stage of every
playing world's frame, until you dispose what it returns:

<!-- fragment -->
```csharp
IDisposable hook = EngineHooks.Add(FrameStage.BeforeFixedStep, world => ReadPackets(world));
// ...
hook.Dispose();   // stops it
```

| Stage | When |
| --- | --- |
| `BeforeFixedStep` | At the start of every fixed step, before `FixedUpdate`. Zero or more times a frame. |
| `AfterPhysics` | At the end of every fixed step, after `FixedUpdate` and the physics step. |
| `BeforeUpdate` | Once a frame, after the fixed steps and the UI's events, just before `Update`. |
| `AfterLateUpdate` | Once a frame, right after `LateUpdate`. |
| `EndOfFrame` | Once a frame, last: after destroyed objects are gone and every transform is in its final place. |

Callbacks run only while a world plays and isn't paused, on the main thread. At the same stage, a lower `order` (the
third argument) runs first, then they run in the order they were added. A callback that throws is reported to the
Console and the frame goes on. The editor's Play mode and a game each have their own world, so keep any state per
world, keyed by the `World` the callback gets.

`EngineHooks.PlayStarting` is raised when a world starts playing, before any component's `Awake`.
`EngineHooks.PlayStopped` is raised after it stopped, once every `OnDisable` and `OnDestroy` has run.

### The project's scripts

`ScriptAssembly.Loaded` is raised after the project's scripts load. In the editor that's after every build of the
scripts; in a game it's once, at startup. Use it to look through the scripts' types. `ScriptAssembly.Unloading` is
raised before a newer build replaces the scripts in the editor. Let go of anything that holds their types there (a
cache of them, a delegate to their methods), or the old scripts stay in memory.

### Native libraries

Put each platform's native libraries in `Native/<platform>/` next to the `.csproj`: `linux-x64`, `win-x64`. A
`[DllImport("weather")]` in the plugin then finds `libweather.so` on Linux and `weather.dll` on Windows in its own
platform's folder. A built game carries only its platform's folder.

## The Editor part

A second class library, which references `Mantra.Editor.Plugins.dll` (also in the Mantra program's folder) and the
runtime project. It sets `MantraPluginPart` and points `MantraPluginRuntimeProject` at the runtime project, and its
DLL is laid out in the runtime project's `plugin/<id>/Editor/` folder:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <MantraPluginId>studio.weather</MantraPluginId>
    <MantraPluginPart>Editor</MantraPluginPart>
    <MantraPluginRuntimeProject>../Weather/Weather.csproj</MantraPluginRuntimeProject>
    <MantraDir>/path/to/Mantra</MantraDir>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Mantra.Engine" HintPath="$(MantraDir)/Mantra.Engine.dll" Private="false" />
    <Reference Include="Mantra.UI" HintPath="$(MantraDir)/Mantra.UI.dll" Private="false" />
    <Reference Include="Mantra.Editor.Plugins" HintPath="$(MantraDir)/Mantra.Editor.Plugins.dll" Private="false" />
    <ProjectReference Include="../Weather/Weather.csproj" Private="false" />
  </ItemGroup>
  <Import Project="$(MantraDir)/MantraPlugin.targets" />
</Project>
```

Build the Editor project and both parts are laid out together. Its entry class derives from `EditorPlugin`. It's
named with `[assembly: MantraEditorPlugin]`, and it adds to the editor through `Editor`:

<!-- fragment -->
```csharp
using Mantra.Editor.Plugins;
using Mantra.UI.Elements;
using Weather;

[assembly: MantraEditorPlugin(typeof(Weather.Editor.WeatherEditor))]

namespace Weather.Editor;

public sealed class WeatherEditor : EditorPlugin
{
    protected override void Loaded()
    {
        IProjectSettings<WeatherSettings> settings = Editor.AddSettings<WeatherSettings>("Weather", "Wind");

        Editor.AddMenuItem("Weather/Calm Down", () =>
        {
            settings.Value.Wind = 0f;
            settings.Save();
            Editor.Notify("No more wind.");
        });

        var wind = new ToolbarButton("");
        wind.Clicked += _ => { settings.Value.Wind += 1f; settings.Save(); };
        Editor.AddGameViewControl(wind, () => wind.Text = $"Wind: {settings.Value.Wind}");
    }
}
```

The editor loads the Editor part after the runtime part, once its panels exist. What it adds stays until the editor
closes. What `Editor` has:

| Member | What it does |
| --- | --- |
| `AddSettings<T>(page, title, fileName)` | A section on a **Settings** page (made if needed, listed after the built-in pages) with one row per public field and property of `T`. It's saved as `ProjectSettings/<fileName>` (by default the class name + `.json`) whenever a row changes, the same file `Context.Settings<T>()` reads. It returns the settings: `Value` to read and change them, and `Save()` after a change made in code. The values a new `T` starts with are the defaults its rows [reset to](../editor/settings.md#going-back-to-the-defaults). |
| `AddSettingsSection(page, title, savedWhere, save)` | A section the plugin fills itself: `Toggle`, `Number`, `Text`, `Choice`, `Note`, or any element with `Add`. `save` runs after every edit. These rows have no reset buttons. |
| `AddMenuItem(path, run, enabled)` | `"Weather/Calm Down"` makes a **Weather** menu before Help, and longer paths make submenus. A path that starts with a built-in menu (`"Debug/Show Wind"`) adds the item to that menu, after a line. `enabled` is asked each time the menu opens. |
| `AddGizmos(draw)` | Draws in the Scene view every frame, with the other gizmos. It gets the list to add lines and shapes to, the selected objects, and the view's camera. |
| `AddGameViewControl(control, refresh)` | A control on the Game view's toolbar, after the built-in ones. `refresh` runs every frame. Use the toolbar's own element types (`ToolbarButton`, `Dropdown`) so it looks like the rest. |
| `AddGameViewStats(add)` | Lines in the Game view's **Stats** overlay, in a group named after the plugin that comes after the built-in groups (Rendering, Audio). `add` gets the list each frame while the overlay shows, to add (label, value) pairs to. |
| `StartPlayer(launch)` | Starts a player of the open project as a program of its own, such as a server with no window or another player's window. See below. |
| `SaveBeforePlay(needed, reason)` | While `needed()` returns true, **Play** first asks to save unsaved scene changes, giving `reason`. For a plugin whose Play starts players, which load the saved files. |
| `OpenScene(name)` | Opens a scene from `Assets/Scenes` by its name (without `.scene`), as double-clicking it does: unsaved changes are asked about first. Files the plugin just wrote are picked up first. Returns false while the game plays, or when there's no such scene. |
| `OpenTestScene(name, files)` | Opens a scene the plugin saved for a test, as `OpenScene` does, but only for as long as it stays open: the project never opens with it later, and when it closes (another scene or project opens, or the editor quits) its file and `files` are deleted, with their `.meta` files and the folders they leave empty. List only the files the plugin wrote for the test, inside `Assets`. If the editor ends without closing the scene, they're deleted the next time the project opens. |
| `EditWorld` | The world of the scenes open for editing (not the playing game's), to look at what they hold, such as `EditWorld.FindComponent<T>()`. |
| `EditScene` | The scene open for editing (the one **File > Save** writes), not the playing game's. |
| `Selection` | The objects selected in the Hierarchy and Scene view, the last one selected at the end. It's a copy, so it doesn't change under the plugin. |
| `BakeCard(source, folder, name, baked, failed, atlasSize)` | Bakes a [card](../components/level-of-detail.md#cards) of an object, as the LOD Group's **Bake Card Level** does, at the start of the editor's next frame. `baked` gets the card; give it to `Cards.AddCardLevel` to make it a LOD Group's last level. See below. |
| `RunWithRenderer(work)` | Runs `work` once with the editor's renderer at the start of its next frame, where the graphics card is free, for anything that draws offscreen (`Cards.Bake`, pictures of objects). |
| `AddComponentSection<T>(make)` | Rows in Properties under the fields of every `T` component. `make` builds them for one component and can return a refresh that runs every frame while they show. |
| `SceneOpened` | An event raised each time the editor makes a scene's objects for editing: a scene opened (also when the project opens), a new scene, one opened alongside, a prefab opened to edit, and a scene made again after the project's scripts are rebuilt. Where a generator builds its objects, see below. |
| `Log`, `LogWarning`, `LogError` | A line in the Console. |
| `Notify` | A short notice in the status bar. |
| `IsPlaying` | True while the game plays (or is paused) in the editor. |
| `IsBenchmarking` | True while a Profiler benchmark runs, from before its Play starts. Leave out what would make two runs differ, such as other players. |
| `Project`, `ProjectOpened` | The open project, and an event raised after another project that uses the plugin opens. Settings from `AddSettings` are read from the new project before it's raised. |
| `Plugin` | Its `plugin.json`. |

`StartPlayer` runs the project's folder with no build (the player's [`--project`](../editor/building.md#playing-a-project-without-a-build)),
with the plugins the project turns on. It returns at once; the player starts in the background:

<!-- fragment -->
```csharp
IPlayerProcess server = Editor.StartPlayer(new PlayerLaunch
{
    Name = "Server",                       // its lines show in the Console as "Server: ..."
    Headless = true,                       // no window, graphics or sound
    Arguments = ["--server", "--port", "7800"],
});
server.Output += line => { /* each line it prints */ };
server.Exited += code => Editor.Log($"The server ended ({code})."); // null: it never started
// Later: server.Stop() asks it to quit, then ends it after 3 seconds.
```

`PlayerLaunch.Scene` picks the scene it starts from; by default it's the scene open in the editor, as saved.
`ShowLog = false` keeps its lines out of the Console (they still reach `Output` and its log in `Library/Logs/`). The
events run on the editor's main thread. Players still running when the editor closes are stopped.

`BakeCard` and `RunWithRenderer` need the graphics card, which the editor lends between frames, so they return at once
and run their work at the start of the next frame (on the main thread). A plugin that makes objects with levels can
bake their card and add it in one click:

<!-- fragment -->
```csharp
Editor.AddMenuItem("Trees/Bake Card of Selection", () =>
{
    if (Editor.Selection.LastOrDefault()?.GetComponent<LodGroup>() is not { } group)
        return;
    // The files go to Assets/Cards/Trees as "<name> Card Color.png", "<name> Card Normals.png" and "<name> Card.mat";
    // baking again with the same folder and name replaces them.
    Editor.BakeCard(group.GameObject, "Cards/Trees", group.GameObject.Name, card =>
    {
        Cards.AddCardLevel(group, card);
        Editor.Notify($"Baked a card of {group.GameObject.Name}.");
    });
});
```

The folder is a full path or one from the project's `Assets` folder. The card it gives refers to its files by asset
ID, as everything in a scene does, so it can go straight into a prefab. If the bake fails (an object with no meshes,
or one deleted before the next frame), `failed` gets the reason, or the Console does when there is no `failed`. A
plugin that builds the object itself, such as a prefab it's about to save, can do the whole save in `RunWithRenderer`
and call `Cards.Bake(renderer, ...)` there.

### Objects a component builds in the editor

Components don't run in the editor: no `Awake`, `Start` or `Update` until **Play**. So a component that builds
objects from its settings, such as a house or tree generator, needs its plugin's Editor part to build them there.
Rows from `AddComponentSection` only run while the component shows in Properties, so building there alone leaves
every generator empty until someone selects it. Build them in `SceneOpened` too, and they show as soon as the scene
does:

<!-- fragment -->
```csharp
protected override void Loaded()
{
    Editor.SceneOpened += scene =>
    {
        foreach (HouseGenerator house in scene.FindComponents<HouseGenerator>(includeInactive: true))
            house.Build();
    };
}
```

Mark the objects it builds [`DontSave`](gameobjects.md#objects-a-script-makes-dontsave): they're made again every time
the scene opens or the game starts, so saving them only makes the scene file bigger. What's built in `SceneOpened`
doesn't count as an unsaved change. If a handler throws, the error goes to the Console and the other plugins are still
told.

`AddSettings` makes a checkbox for a `bool`, a number field for whole numbers, `float` and `double`, a text field for a
`string` and a dropdown for an enum. It uses the same [inspector attributes](inspector-fields.md) as components:
`[Range]` limits a number, `[Label]` names a row and `[ToolTip]` explains it. Members with `[Hidden]` or `[JsonIgnore]`,
read-only members and other types get no row, but they're still saved.

If a gizmo, a Game view control or rows in Properties throw, the error goes to the Console once and that one thing is
turned off until the editor restarts. A menu item that throws reports the error each time it's chosen. If `Loaded`
throws, the Plugins page says why, and the plugin's runtime part stays loaded.

## Versions

Give each release of a plugin a new `version`. Raise MAJOR when a change breaks projects that use it, MINOR for new
features and PATCH for fixes. A game is built with one version of each plugin and won't start with another, so ship
the plugin folder with the game build you made from it. When Mantra moves to a new MINOR version before 1.0 (or a new
MAJOR after it), rebuild the plugin against it and update `engine`.
