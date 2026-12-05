# Players' choices (Preferences)

`Preferences` keeps small values between runs of the game: what a player picked in your options menu, such as the music
volume, the difficulty or the last level they played. Each value has a key (any text you like) and is a whole number,
a number, true or false, or text.

```csharp
using Mantra.Engine;

// Remembers the music volume the player chose, and sets it again the next time the game starts.
public class MusicVolume : Component
{
    private const string Key = "Music Volume";

    protected override void Start()
    {
        Audio.SetGroupVolume(AudioGroup.Music, Preferences.GetFloat(Key, 0.8f));
    }

    // Called by the options menu's slider.
    public void Choose(float volume)
    {
        Audio.SetGroupVolume(AudioGroup.Music, volume);
        Preferences.SetFloat(Key, volume);
    }

    // Called when the options menu closes.
    public void Close()
    {
        Preferences.Save();
    }
}
```

| Member | What it does |
| --- | --- |
| `GetInt`, `GetFloat`, `GetBool`, `GetString` | The value kept under a key, or the default you give (`0`, `0`, `false` or `""` if you give none). |
| `SetInt`, `SetFloat`, `SetBool`, `SetString` | Keeps a value under a key. You can read it back straight away. |
| `HasKey(key)` | `true` if a value is kept under the key. |
| `DeleteKey(key)` | Removes one key. |
| `DeleteAll()` | Removes every key, for a "reset settings" button. |
| `Keys` | Every key kept. |
| `Save()` | Writes the changes to the file. Returns `false`, with a warning in the Console, if it can't. |
| `HasUnsavedChanges` | `true` when there are changes `Save()` hasn't written yet. |
| `FilePath` | Where the file is. |

A value keeps its kind: `GetInt` of a key set with `SetString` gives the default. A whole number set with `SetInt` can
be read with `GetFloat` too.

## When they are saved

Call `Save()` when it makes sense for your game, for example when the options menu closes. A built game also saves
when it quits, and the editor saves when Play mode stops, so a forgotten `Save()` only loses the changes if the game
crashes.

## Where they are kept

Everything is kept in one file, `Preferences.json`, in [`Application.UserDataFolder`](application.md#where-save-files-go):
one for each player on the computer. In the editor that is the project's `Library/UserData/`, so playing in the editor
never changes the choices of a copy of the game installed on the same computer.

The file is plain JSON you can open and read. If it gets damaged, the game starts with no preferences, says so in the
log, and keeps the damaged file beside it as `Preferences.json.bad`.

Keys that start with `Mantra.` belong to the engine: a built game keeps the player's window there (see
[The game's window](window.md)). Use your own names for your keys.

## Preferences or a save file?

Preferences are for small choices. Anything bigger, such as a save game, a level the player made or a list of high
scores, belongs in its own file in `Application.UserDataFolder`, written with the usual .NET file calls. See
[The game and its program](application.md#where-save-files-go).
