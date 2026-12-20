# Plugins

A **plugin** adds an optional part to the engine, such as networking. A project carries only the plugins it turns on.
Their code is in the editor, in your scripts and in the built game only then, so a single-player game never carries
networking code.

A plugin can add components (they show in **Add Component** like the engine's own), classes your scripts use, settings
pages, menus, Scene view gizmos, controls on the Game view's toolbar and rows in Properties. To write one, see
[Writing a plugin](../scripting/writing-plugins.md).

## Where plugins come from

| Kind | Where it is | Who it's for |
| --- | --- | --- |
| **Official** | The `Plugins` folder beside the Mantra program | Comes with Mantra, for every project: **Networking** (`mantra.networking`), for multiplayer games. See [Networking](../scripting/networking.md). |
| **Project** | `<your project>/Plugins/<id>/` | One project. It's kept with the project, so everyone who opens the project has it. |

A plugin is a folder with a `plugin.json` file in it (see [the folder](../scripting/writing-plugins.md#the-folder)).
To add a project plugin, copy its folder into your project's `Plugins` folder, then turn it on. If a project plugin has
the same id as an official one, the project's copy is used instead of the official one.

## Turning plugins on

Open **Settings > Plugins**. It lists every plugin Mantra found, with a checkbox to turn each one on for this project,
what it does, and where it comes from. The list is saved with the project in `ProjectSettings/Plugins.json`:

```json
{ "Enabled": ["mantra.networking"] }
```

- A plugin that can't load says why under its name (**Can't load:** ...). For example, it was made for another
  version of Mantra, it needs another plugin that is off or missing, or its files are broken. The rest of the project
  opens without it.
- A plugin that is turned on but missing from both folders shows with **Turn Off**, which takes it off the list.
  When the plugin's code lives in the project itself (built with `dotnet build` into `Plugins/<id>/`), a fresh copy of
  the project doesn't have it until it is built, since Mantra doesn't build plugins: build it, then **Look Again**. To
  spare others that step, commit the built `Plugins/<id>/` folder too.
- **Look Again** looks for plugins again, after you copy one into the project's `Plugins` folder.

### Why the project reopens

A plugin's code can't be taken out of a running program. So turning a plugin on or off applies when the project opens
next. After a change, the page shows **Reopen Project**. It asks about unsaved changes in the scene, then restarts the
editor with the same project.

Opening another project works the same way:

- If the other project uses the same plugins, or only adds some, it opens as usual, and the new plugins load.
- If it leaves out a plugin that is loaded now, the editor asks to restart and opens it in a new editor.

## Plugins and your scripts

Your scripts compile against the plugins that are turned on, so they can use the plugins' classes like the engine's
own. Each plugin that is on also gives your scripts a define: `MANTRA_PLUGIN_` and the plugin's id in capitals, with
dots and dashes as underscores. Use it for code that should work with or without a plugin:

<!-- fragment -->
```csharp
#if MANTRA_PLUGIN_MANTRA_NETWORKING
    // Only compiled while the Networking plugin is turned on.
#endif
```

## Components from a plugin that is off

A scene keeps the data of components whose plugin isn't loaded, so turning a plugin off doesn't lose anything. The
scene's warning says which plugin the component comes from when an installed plugin has it, for example: *It comes
from the plugin "Networking", which is not loaded: turn it on in Settings > Plugins.* Turn it back on and the
components work again.

## Plugins in a build

A [build](building.md) carries the plugins the project turns on, in the game's `Data/Plugins/<id>/` folder:

- A plugin's editor-only files (its `Editor` folder) are left out.
- Each platform's build gets only that platform's native libraries.
- A plugin's license and notice files go with it.
- If a plugin is turned on but missing or can't load, the build fails and says why.

The build's `Game.json` lists each plugin's id and version. The game loads them before its scripts, and refuses to
start if one is missing or has a different version than the build listed.

The command-line tools load the project's plugins too: `--build`, `--bake`, `--validate-graphs` and
[`mrender`](../tools/render.md).

## Plugins and Mantra versions

A plugin says which version of Mantra it was made for. Before Mantra 1.0, a plugin loads only into that exact
version's MAJOR.MINOR (a plugin made for 0.3 loads into 0.3.0, 0.3.1 and so on, but not 0.4). From 1.0 on, it loads into
that version or any later one with the same MAJOR. A plugin that doesn't match says so on the Plugins page, and a
newer version of the plugin fixes it.
