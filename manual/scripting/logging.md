# Logging and the Console

Scripts write messages to the editor's **Console** panel with `Debug.Log` and its siblings. Each message remembers the
script and line it came from: **double-click it in the Console to open the script at that line**.

```csharp
using System.Numerics;
using Mantra.Engine;

// Logs a few messages when the game starts, and a warning when the object falls too far.
public class LoggingExample : Component
{
    public float LowestY { get; set; } = -10f;

    private bool _warned;

    protected override void Start()
    {
        Debug.Log($"{GameObject.Name} starts at {Transform.Position}.");
        Debug.Log("Ready.", this);   // "this" names the object in the message's details
    }

    protected override void Update()
    {
        if (!_warned && Transform.Position.Y < LowestY)
        {
            Debug.LogWarning($"{GameObject.Name} fell below {LowestY}.", this);
            _warned = true;
        }
    }
}
```

## The calls

| Call | What it does |
| --- | --- |
| `Debug.Log(message)` | An info message. Any value works: it is shown with `ToString()` (`null` shows as "null"). |
| `Debug.LogWarning(message)` | A warning, shown in yellow. |
| `Debug.LogError(message)` | An error, shown in red. |
| `Debug.LogException(exception)` | An exception you caught, as an error, with the stack trace of where it was thrown (and its inner exceptions). |
| `Debug.LogFormat(format, args...)` | `string.Format` then `Log`. String interpolation (`$"..."`) usually reads better. |
| `Debug.Assert(condition, message)` | An error ("Assertion failed: ...") when the condition is false. Unlike .NET's `Debug.Assert`, it also works in a built game. |

`Log`, `LogWarning`, `LogError` and `LogException` take an optional second argument, the object the message is about: a
`GameObject` or a component (usually `this`). The Console shows it in the message's details, for example
`Object: Player (PlayerController)`.

Any thread may log. Messages from other threads appear in the Console on the next frame.

To see what code does in the world rather than read it, draw lines, rays and shapes into the views with
`Debug.DrawLine` and its siblings: see [Drawing debug shapes](debug-drawing.md).

## The Console panel

- Each message is one row: an icon for its level, the time, and its first line (a message with more lines ends in
  `...`). Warnings are yellow and errors red.
- The toolbar has a toggle per level, with its count: click one to hide or show those messages. The search box shows
  only the messages that contain its text. **Clear** empties the log; with **Clear on Play** on, every Play starts with an
  empty log.
- Select a message to see it in full in the **details** box under the list: the whole message, when it was logged, the
  object it is about, and the stack trace. Drag the bar between the list and the details to make the details taller
  or shorter; the editor remembers the height.
- **Double-click** a message (or press Enter, or right click > **Open Script**) to open its script at its line. In the
  stack trace, click a file name such as `Assets/Scripts/Player.cs:12` to open that line instead.
- Right click > **Copy** copies the selected messages with their stack traces.

The same applies to messages the editor makes for you:

- **Compile errors and warnings** are listed with their file and line, so a double-click takes you to the mistake. When
  the scripts build again, the previous build's messages are removed.
- **Exceptions in your scripts** are errors such as `Player (PlayerController.Update) threw NullReferenceException: ...`.
  Double-click to go to the line that threw. See [The script lifecycle](lifecycle.md#exceptions).

## Which code editor opens

By default the editor uses Visual Studio Code if the `code` command is on your PATH, then Rider, and otherwise
the program your system uses for `.cs` files (which opens the file but cannot jump to the line). To choose another
one, set **Settings > Editor > Script Editor > Command** to its command line. `{file}`, `{line}`, `{column}`,
`{project}` (the project folder) and `{solution}` (the project's `.sln`) are filled in. For example:

<!-- fragment -->
```text
code {project} --goto {file}:{line}:{column}
rider --line {line} {file}
"C:\Program Files\Sublime Text\subl.exe" {file}:{line}:{column}
```

Put double quotes around a part that has spaces of its own, as in the last line. Double-clicking a script in the
Assets panel uses the same command.

**File > Open in Code Editor** uses it too, without the parts about a file: `code {project} --goto {file}:{line}:{column}`
becomes `code {project}`, and a command that names no folder or solution gets the solution added. See
[Setting up your code editor](code-editor.md).

## Performance

Every call records its stack trace, so that the Console knows the script and line. The file and line of each call
site are looked up once and remembered, so a message costs about 10 microseconds in the editor. A few hundred
messages a frame are fine; thousands a frame slow the game down, and the Console only keeps the newest 10,000 anyway.

For a burst of messages where you do not need to know where they came from, turn the stack traces off:

<!-- fragment -->
```csharp
Debug.CaptureStackTraces = false;   // about 1 microsecond a message, but no script and line
```

## In a built game

A built game has no Console panel: its messages go to the terminal it runs in. Warnings and errors go to the error
stream, with their stack traces.

## `Debug` and `System.Diagnostics`

.NET has its own `Debug` class in `System.Diagnostics`. If a script has `using System.Diagnostics;` (for `Stopwatch`,
say) as well as `using Mantra.Engine;`, the name `Debug` is ambiguous and the script does not compile. Leave out the `using` and write the full name for the other class (`System.Diagnostics.Stopwatch`), or
give one of them an alias:

```csharp
using System.Diagnostics;
using Mantra.Engine;
using Debug = Mantra.Engine.Debug;

// Times how long Start takes, and logs it.
public class StartTimer : Component
{
    protected override void Start()
    {
        var clock = Stopwatch.StartNew();
        // ... set things up ...
        Debug.Log($"Start took {clock.Elapsed.TotalMilliseconds:0.00} ms.");
    }
}
```
