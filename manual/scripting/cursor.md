# The mouse cursor

The static `Cursor` class lets a script lock the mouse cursor in the game, keep it inside the game's view, or hide it.

| Member of `Cursor` | What it is |
| --- | --- |
| `LockMode` | What the game wants: `CursorLockMode.None` (free, the default), `Locked` or `Confined`. |
| `Visible` | Whether the game wants the cursor shown over the game. Default `true`. |
| `IsLocked` | True while the cursor really is locked right now. |
| `IsHeld` | True while the cursor really is held in the view (locked or confined). |
| `IsVisible` | False while the cursor really is hidden over the game. |

The lock modes:

| `CursorLockMode` | What happens |
| --- | --- |
| `None` | The cursor moves freely and can leave the game. |
| `Locked` | The cursor is hidden and held in the middle of the view. Only the movement counts: `Input.MouseDelta` (and the `Mouse/Delta` binding) keeps reporting it, with no screen edge to stop it. For mouse look. |
| `Confined` | The cursor moves and shows as usual, but cannot leave the game's view. For strategy games that scroll at the edges. |

`Locked` always hides the cursor, whatever `Visible` says. `Visible = false` on its own hides the cursor while it is over
the game, and it still moves and clicks as usual: draw your own pointer at `Input.MousePosition` if the game needs one.

## What you ask for, and what is in effect

`LockMode` and `Visible` are the game's wish. The player can always take the cursor back: by switching to another
window, or, in the editor, by pressing Escape or clicking another panel (both take [all input](../editor/playing.md#where-input-goes) away from the game). The wish stays set while they do, and it applies
again as soon as the game gets the cursor back. So:

- Set `LockMode` and `Visible` when the game's state changes (a menu opens, play resumes), not every frame.
- Read `IsLocked` when you need to know whether the mouse is really being used for looking right now, for example to
  show "Click to play" while it is not.

While the cursor is locked, `Input.MousePosition` is the middle of the view, and the [in-game UI](../components/ui.md)
ignores the pointer: nothing under the middle of the screen is hovered or clicked by mistake. Clicks still reach your
scripts (`Input.WasMouseButtonPressed`, the `Fire` action).

## Example: mouse look with a pause menu

```csharp
using System.Numerics;
using Mantra.Engine;

// First-person mouse look. The cursor is locked while playing; Cancel (Escape) opens the pause menu and frees the
// cursor, and Resume locks it again.
public class MouseLook : Component
{
    public float DegreesPerPixel { get; set; } = 0.15f;
    public GameObject? PauseMenu { get; set; }

    private float _yaw, _pitch;
    private bool _paused;

    protected override void Start()
    {
        Vector3 angles = Transform.EulerAngles;
        _pitch = angles.X;
        _yaw = angles.Y;
        SetPaused(false);
    }

    protected override void Update()
    {
        if (Input.Action("Cancel").WasPressedThisFrame)
            SetPaused(!_paused);

        // Only turn while the mouse really is the game's: not while the player has taken the cursor back.
        if (_paused || !Cursor.IsLocked)
            return;

        Vector2 delta = Input.MouseDelta;
        _yaw += delta.X * DegreesPerPixel;
        _pitch = Math.Clamp(_pitch + delta.Y * DegreesPerPixel, -89f, 89f);
        Transform.EulerAngles = new Vector3(_pitch, _yaw, 0f);
    }

    // A Resume button's On Click list can call this with false.
    public void SetPaused(bool paused)
    {
        _paused = paused;
        Cursor.LockMode = paused ? CursorLockMode.None : CursorLockMode.Locked;
        PauseMenu?.SetActive(paused);
    }
}
```

## Example: a custom pointer

```csharp
using System.Numerics;
using Mantra.Engine;

// Hides the system cursor over the game and keeps it inside the view; a UI Image follows the mouse instead.
// Put it on the pointer Image's object, under a Screen canvas, with the Image's Raycast Target off.
public class CustomPointer : Component
{
    protected override void OnEnable()
    {
        Cursor.Visible = false;
        Cursor.LockMode = CursorLockMode.Confined;
    }

    protected override void OnDisable()
    {
        Cursor.Visible = true;
        Cursor.LockMode = CursorLockMode.None;
    }

    protected override void Update()
    {
        if (GameObject.RectTransform is not { } rect || Transform.Parent?.GameObject.GetComponent<Canvas>() is not { } canvas)
            return;

        // The mouse is in pixels from the top-left; the canvas works from the bottom-left, +Y up, in its own units.
        Vector2 mouse = Input.MousePosition;
        rect.AnchorMin = Vector2.Zero;
        rect.AnchorMax = Vector2.Zero;
        rect.AnchoredPosition = canvas.ScreenToCanvasPoint(new Vector2(mouse.X, canvas.ScreenSize.Y - mouse.Y));
    }
}
```

## In the editor

The editor only lets a game hold or hide the cursor while it is playing and the Game view has focus:

- **Escape** lets go of the cursor and takes focus away from the Game view, so the keyboard, mouse and gamepad stop
  reaching the game until you click it again. The key still reaches the game too, so a game that opens its pause menu
  on Escape works the same in the editor and in a build.
- **Clicking the Game view** gives focus, and with it the cursor, back to the game. The game does not get that click,
  so taking the mouse back does not fire a shot.
- **Pause, Stop, or clicking another panel** let go of the cursor, and the game's wish applies again when you resume
  or click back into the Game view.
- **Every Play starts from a free, visible cursor**, and Stop puts it back, whatever a script left it as.

In a built game, the cursor is held while the game's window has focus. Switching to another window lets go of it, and
coming back holds it again.

## Moving the cursor

There is no way to move the cursor to a point from a script. Systems disagree too much about it: Wayland, the
default on many Linux desktops, lets a game move the pointer only through extensions that the desktop may ignore, and
on other systems the move can briefly drop or skip mouse input. Locking covers the common need (the cursor stays in
the middle of the view, and shows up there again when the lock ends), and `Confined` with `Visible = false` and your own pointer covers
the rest, including putting the pointer anywhere you like.
