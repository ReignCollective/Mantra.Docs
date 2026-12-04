# Setting up your code editor

Mantra scripts are ordinary C#, so any editor that understands .NET projects gives you code completion, error
underlines as you type, go-to-definition and the engine's own descriptions when you hover over a name. Nothing needs
installing into Mantra: the editor writes the files a code editor needs into your project folder.

## What the editor writes

Whenever a project opens (and before every script build), the editor writes two files into the project folder,
named after the project:

```text
MyGame/
    Assets/
    ProjectSettings/
    Library/
    MyGame.csproj     which files are scripts, and where Mantra.Engine is
    MyGame.sln        a solution holding that one project, for editors that open solutions
    .gitignore        written once, if the project has none
```

- **`MyGame.csproj`** includes every `.cs` file under `Assets/`, so adding, moving or renaming a script needs nothing
  from you: the code editor sees the change by itself. It references `Mantra.Engine` (and the Mantra assemblies it
  uses) where Mantra is installed, together with their documentation files, which is where hover text comes from.
- **`MyGame.sln`** lets Visual Studio, Rider and VS Code open the project in one step.

Do not edit either file: the editor rewrites them whenever the project opens. They hold paths that only make sense on
your computer, so the `.gitignore` the editor makes leaves them out of source control (along with `Library/`, `bin/`
and `obj/`). Anyone who clones the project gets their own copies the first time they open it in Mantra.

## Opening the project

**File > Open in Code Editor** opens the whole project in your code editor. Double-clicking a script in the Assets
panel, or a message in the Console, opens that script at its line. Both use the same setting, described in
[Which code editor opens](logging.md#which-code-editor-opens).

Open the project folder or the solution rather than a single `.cs` file. A file opened on its own has no project
around it, so the editor cannot know what `Component` or `Transform` is.

## Visual Studio Code

1. Install the [.NET SDK](https://dotnet.microsoft.com/download) (Mantra needs it anyway, to build scripts).
2. In VS Code, install the **C# Dev Kit** extension. It brings the **C#** extension with it.
3. Use **File > Open in Code Editor** in Mantra, or open the project folder in VS Code yourself.

VS Code finds `MyGame.sln` in the folder and loads it; the Solution Explorer at the bottom of the Explorer view shows
it. The first load takes a few seconds. After that, typing `Time.` lists `DeltaTime`, `FixedDeltaTime` and the rest,
and hovering a name shows its description.

If completion does not appear, open the Command Palette and run **.NET: Open Solution**, then pick `MyGame.sln`.

## Rider

Open `MyGame.sln` (File > Open, or **File > Open in Code Editor** in Mantra when Rider is your script editor). Rider
needs no extra plugins.

## Visual Studio (Windows)

Double-click `MyGame.sln`, or use File > Open > Project/Solution. With no code editor set and neither VS Code nor
Rider installed, **File > Open in Code Editor** opens the solution with whatever program Windows uses for `.sln`
files, which is Visual Studio.

## Building from the code editor

The code editor can build the project too (`dotnet build MyGame.sln`), which is a quick way to check for errors.
The result goes to `Library/ScriptAssemblies/`, the same place the Mantra editor builds to, so there is no harm in it.
You never need to, though: the Mantra editor rebuilds the scripts whenever one is saved.

## Common problems

- **Everything is underlined, or `Mantra.Engine` is not found.** The project files point at the Mantra install that
  last opened the project. Open the project in Mantra once, and the files are rewritten for this computer.
- **`Debug` is ambiguous.** A script has both `using Mantra.Engine;` and `using System.Diagnostics;`. See
  [`Debug` and `System.Diagnostics`](logging.md#debug-and-systemdiagnostics).
- **A `.cs` file outside `Assets/` is ignored.** Only scripts under `Assets/` are part of the project.
