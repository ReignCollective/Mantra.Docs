# The game's window

A built game opens a window the way **Settings > Project > Window** says (see
[Window settings](../editor/building.md#the-window)). After that, players can change it themselves (Alt+Enter, dragging
its edges), and scripts can change it through `Display`.

```csharp
using Mantra.Engine;

// An options menu's window choices: full screen or not, and a few window sizes.
public class WindowOptions : Component
{
    protected override void Start()
    {
        Display.WindowChanged += OnWindowChanged;
    }

    protected override void OnDestroy()
    {
        Display.WindowChanged -= OnWindowChanged;
    }

    public void ToggleFullscreen()
    {
        Display.WindowMode = Display.WindowMode == WindowMode.Fullscreen ? WindowMode.Windowed : WindowMode.Fullscreen;
    }

    public void UseSmallWindow() => Display.SetWindowSize(1280, 720);

    public void UseLargeWindow() => Display.SetWindowSize(1920, 1080);

    private void OnWindowChanged()
    {
        Debug.Log($"{Display.WindowMode}: {Display.WindowWidth} x {Display.WindowHeight} on a {Display.ScreenWidth} x {Display.ScreenHeight} screen");
    }
}
```

| Member | What it is |
| --- | --- |
| `Display.WindowMode` | `WindowMode.Windowed` or `WindowMode.Fullscreen`. Set it to switch; the window changes at the end of the frame. |
| `Display.SetWindowSize(width, height)` | The window's size in windowed mode, in pixels. Never smaller than 320 x 320, and never bigger than the screen. In full screen the size is kept for when the window goes back to windowed. |
| `Display.WindowWidth`, `Display.WindowHeight` | The size of what the game draws, in pixels. |
| `Display.ScreenWidth`, `Display.ScreenHeight` | The size of the screen the window is on, in pixels. `0` when the system can't say. |
| `Display.WindowChanged` | Raised when any of the above changes: the player pressed Alt+Enter, dragged the window's edges, or moved it to another screen. |

Full screen covers the whole screen at the screen's own resolution (a borderless window), so switching is quick and
other windows can still pop up over the game.

## What the player can do

- **Alt+Enter** (or **F11**) switches between windowed and full screen, unless **Alt+Enter / F11** is unticked in the
  project's window settings. The game doesn't see these keys, so the Enter of Alt+Enter never presses a button in your
  menus.
- Dragging the window's edges resizes it, when **Resizable** is ticked.
- With **Remember Window** ticked, the game opens the next time as the player left it: full screen or windowed, and the
  window's size. It is kept in the player's [Preferences](preferences.md).

## When the game isn't in front

`Application.IsFocused` is `true` while the game's window has the keyboard, and `Application.FocusChanged` is raised when
that changes, for example when the player switches to another program.

```csharp
using Mantra.Engine;

// Opens the pause menu when the player switches to another program.
public class PauseWhenAway : Component
{
    public GameObject? PauseMenu { get; set; }

    protected override void Start()
    {
        Application.FocusChanged += OnFocusChanged;
    }

    protected override void OnDestroy()
    {
        Application.FocusChanged -= OnFocusChanged;
    }

    private void OnFocusChanged(bool focused)
    {
        if (!focused)
            PauseMenu?.SetActive(true);
    }
}
```

`Application.RunInBackground` says what a built game does while another window is in front. It starts as the project's
**Run in Background** setting, and scripts can change it.

| `RunInBackground` | While another window is in front |
| --- | --- |
| `true` | The game keeps running and drawing, with sound. |
| `false` | Time stops, sound pauses and nothing is drawn, so the game uses no power. It goes on when the player comes back. |

## In the editor

In Play mode the game is drawn in the Game view, so the editor's own window doesn't change: setting
`Display.WindowMode` is remembered and reported, `Display.SetWindowSize` does nothing, and `WindowWidth`/`WindowHeight`
are the Game view's size, and `ScreenWidth`/`ScreenHeight` are `0`. `Application.IsFocused` is always `true`, so the game never stops while you click around the
editor.
