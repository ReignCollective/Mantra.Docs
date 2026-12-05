# Menus and screens

A game's menus are a set of screens: a main menu, a settings screen, credits, the HUD while playing, a pause menu.
One shows at a time, buttons move between them, and Back (or Escape) returns to where the player came from. The
**Menu Screens** component does this without code, and **Sample Menus** gives you a working set to start from.

## The sample menus

In the Hierarchy, right click > **Create UI** > **Sample Menus**. You get a **Sample Menus** canvas (drawn over the
scene's other UI, with a **Sort Order** of 100) holding five screens:

| Screen | What's on it |
| --- | --- |
| **Main Menu** | The game's title, and **Play**, **Settings** and **Credits** buttons. |
| **Settings** | Player Name (a [Text Field](ui-text-input.md#text-field)), Master and Music Volume sliders, a Difficulty [Dropdown](ui-text-input.md#dropdown), a Show Hints toggle, and **Back**. |
| **Credits** | A few lines of text, and **Back**. |
| **HUD** | The player's name and a health bar top-left, the score top-right, and a hint at the bottom. |
| **Pause Menu** | **Resume**, **Settings** and **Quit to Menu**, over the game. |

Press Play in the editor and try it: **Play** shows the HUD, Escape there opens the pause menu, **Settings** from the
pause menu goes back to it, and Escape goes back from any screen. It works with the mouse, the keyboard and a gamepad.

Everything is wired in the Properties panel, so you can see how it works and change it:

- Each button's **On Click** list calls the canvas's Menu Screens: `Switch` to the HUD for Play, `Open` for Settings
  and Credits, `Back` for Back and Resume, `Switch` to the main menu for Quit to Menu.
- The Player Name field's **On Value Changed** sets the HUD's name label, and Show Hints switches the hint on and off.
- The volume sliders and the difficulty aren't connected to anything: connect them to your game's audio and settings.

Replace the title, restyle the buttons, add screens, or turn a screen into a [prefab](../scripting/prefabs.md) to reuse it.

## Menu Screens

Add it to a canvas (Add Component > UI > Menu Screens). Each child of its object is a screen, and one shows at a time.
When the game starts, only the **Start Screen** shows, and its first control is selected and highlighted for keyboard and
gamepad players (as a canvas's [First Selected](ui-navigation.md) is).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `StartScreen` | `GameObject` | none | The screen shown when the game starts. None: the first child that is switched on. |
| `GameScreen` | `GameObject` | none | The screen shown while playing (the HUD). Cancel there opens the Pause Screen. |
| `PauseScreen` | `GameObject` | none | Opened by Cancel from the Game Screen. Going back from it returns to the game. |
| `CancelGoesBack` | `bool` | `true` | Cancel (Escape, or the gamepad's east button) goes back to the previous screen. |

| Method or member | Description |
| --- | --- |
| `Open(GameObject screen)` | Shows the screen in place of the current one, which `Back` returns to. |
| `Back()` | Goes back to the previous screen, and selects the control that opened the one being left. Does nothing on the first screen. |
| `Switch(GameObject screen)` | Shows the screen and forgets the way back: Play from a main menu, Quit to Menu from a pause menu. |
| `Current` | The screen being shown. |
| `HistoryCount` | How many screens `Back` can go back through. |
| `Shown` | An event raised with each screen that is shown. |

A newly shown screen selects its first control that can be used (moving onto a text field only selects it). Cancel only
goes back when the UI has no other use for it: an open dropdown list closes first, and Escape while typing in a text
field only stops typing (see `UIInput.WasCancelUnused` in [UI navigation](ui-navigation.md#in-scripts)).

## Example: stopping the game while paused

Mantra has no game-wide time scale yet, so a script decides what pausing means. This one keeps a flag your game's
scripts can check, using the `Shown` event:

```csharp
using Mantra.Engine;

public sealed class PauseWhenMenuShows : Component
{
    public MenuScreens Screens = null!;
    public static bool Paused { get; private set; }

    protected override void Start() => Screens.Shown += screen => Paused = screen != Screens.GameScreen;

    protected override void OnDestroy() => Paused = false;
}
```

Your game's scripts then skip their Update work while `PauseWhenMenuShows.Paused` is true.
