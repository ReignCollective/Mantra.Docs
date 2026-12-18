# The game and its program

The `Application` class tells a script about the game that is running and the program running it: the game's name and
version, whether it runs in the editor or as a [built game](../editor/building.md), where it may keep save files, and
how to quit. It works the same in the editor's Play mode and in a built game.

```csharp
using System.IO;
using Mantra.Engine;

// Saves the best score in the game's user data folder, and quits when Escape is pressed.
public class BestScore : Component
{
    public int Best { get; private set; }

    private string SaveFile => Path.Combine(Application.UserDataFolder, "best-score.txt");

    protected override void Start()
    {
        if (File.Exists(SaveFile) && int.TryParse(File.ReadAllText(SaveFile), out int saved))
            Best = saved;

        Debug.Log($"{Application.GameName} {Application.Version}, best score {Best}.");
    }

    public void Record(int score)
    {
        if (score <= Best)
            return;

        Best = score;
        File.WriteAllText(SaveFile, Best.ToString());
    }

    protected override void Update()
    {
        if (Input.WasKeyPressed(KeyCode.Escape))
            Application.Quit();
    }
}
```

| Member | What it is |
| --- | --- |
| `Application.GameName` | The game's name, from **Settings > Project > Game Name** (or the project folder's name). |
| `Application.Version` | The game's version, from **Settings > Project > Version**. |
| `Application.Company` | Who makes the game, from **Settings > Project > Company**. May be empty. |
| `Application.UserDataFolder` | A folder that belongs to this game, for save files and players' settings. It exists by the time you ask for it. |
| `Application.IsEditor` | `true` in the editor's Play mode, `false` in a built game. |
| `Application.IsDevelopmentBuild` | `true` in the editor and in a Development build, `false` in a Release build. |
| `Application.CommandLine` | The arguments the game was started with. Empty in the editor. |
| `Application.IsHeadless` | `true` in a game started with `--headless`, such as a [dedicated server](networking.md#dedicated-servers): it has no window, graphics or sound. Always `false` in the editor. |
| `Application.IsFocused` | `true` while the game's window has the keyboard. Always `true` in the editor. See [The game's window](window.md#when-the-game-isnt-in-front). |
| `Application.FocusChanged` | Raised when `IsFocused` changes, with the new value. |
| `Application.RunInBackground` | Whether a built game keeps running while another window is in front. |
| `Application.Quit()` | Ends the game at the end of the frame. A built game closes; in the editor, Play mode stops. |

## Where save files go

`Application.UserDataFolder` is the place for anything the game writes: saves, high scores, the player's options.

| Where the game runs | Folder |
| --- | --- |
| Built game on Linux | `~/.local/share/<Company>/<Game Name>/` |
| Built game on Windows | `%APPDATA%\<Company>\<Game Name>\` |
| The editor | The project's `Library/UserData/` |

In the editor it is a folder of the project, so playing in the editor never touches the saves of a copy of the game
installed on the same computer. To start Play mode with no saves, delete `Library/UserData`.

For small choices, such as the options in a settings menu, use [Preferences](preferences.md) instead of a file of
your own.

Don't write into the game's own folder. On many systems players can't write there, and an update replaces it.

## Editor, Development and Release code

Scripts are compiled with a define symbol for where they run, so `#if` can keep code out of a build:

| Symbol | Defined |
| --- | --- |
| `MANTRA_EDITOR` | In the editor |
| `MANTRA_PLAYER` | In every built game |
| `MANTRA_DEVELOPMENT` | In Development builds, as well as `MANTRA_PLAYER` |

```csharp
using Mantra.Engine;

// A cheat key for testing: in the editor and Development builds only. A Release build doesn't contain it at all.
public class SkipLevel : Component
{
    protected override void Update()
    {
#if MANTRA_EDITOR || MANTRA_DEVELOPMENT
        if (Input.WasKeyPressed(KeyCode.F5))
            Debug.Log("Skipping the level (testing only).");
#endif
    }
}
```

To check at run time instead, use `Application.IsEditor` and `Application.IsDevelopmentBuild`.
