# Auto exposure (eye adaptation)

A camera on auto exposure adapts to light the way an eye does. Walk from a sunny field into a cave and the picture
is dark for a moment, then slowly brightens. Walk back out and it is too bright for a moment, then settles. It is
part of the [Camera](camera.md): **Mode** under the camera's **Exposure** foldout. New cameras start on **Auto**;
set it to **Manual** to hold the exposure still.

The camera's own **Exposure** still matters. Auto exposure starts from it, and **Amount** decides how far it may
move away from it. So you still pick how a place should look, and auto exposure only adjusts from there.

## How it works

Each frame, the camera measures how bright the view is (a histogram of every pixel's brightness, before exposure).
It leaves out the darkest and brightest pixels, averages the rest, and works out the exposure that would show that
average as middle grey. That is the **measured** exposure. Then:

1. **Amount** moves the camera's **Exposure** toward the measured one: 1 goes all the way, 0.5 half way, 0 not at all.
2. **Compensation** is added (in stops; positive is brighter).
3. The result is kept between **Min** and **Max**. That is the **target**.
4. The exposure eases toward the target over the next frames, at **Brighten Speed** when the picture has to get
   brighter, and at **Darken Speed** when it has to get darker.

Pixels that are exactly black carry no light and are not counted. A view with no light at all says nothing, so the
exposure stays where it is: a pitch-black room stays black instead of being brightened into grey noise.

## Settings

The inspector shows them under the camera's **Exposure** foldout by short names; scripts use the property names.

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Min EV | `AutoExposureMin` | 6 | The darkest scene it adapts to, in EV100: the most it brightens. |
| Max EV | `AutoExposureMax` | 14 | The brightest scene it adapts to, in EV100: the most it darkens. |
| Brighten Speed | `AutoExposureBrightenSpeed` | 1.5 | How fast the picture brightens when the view gets darker. Roughly the share of the way it goes in 1/speed seconds: 1 gets about two thirds of the way in a second. |
| Darken Speed | `AutoExposureDarkenSpeed` | 4 | How fast the picture darkens when the view gets brighter. Eyes are quicker at this than at seeing in the dark, so the default is faster. |
| Amount | `AutoExposureAmount` | 1 | How far it corrects toward a normal brightness, from 0 to 1. |
| Compensation | `AutoExposureCompensation` | 0 | Stops added at the end. Positive is brighter. |
| Metering | `AutoExposureMetering` | Center Weighted | Which part of the view it looks at (see below). |
| Metering Size | `AutoExposureMeteringSize` | 0.5 | Center Weighted and Spot: the size of the middle area, as a share of the view's height. |
| Ignore Darkest | `AutoExposureIgnoreDarkest` | 0.4 | The share of the darkest pixels left out, so a black corner does not brighten everything. Under **Advanced**. |
| Ignore Brightest | `AutoExposureIgnoreBrightest` | 0.05 | The share of the brightest pixels left out, so a lamp or the sun does not darken everything. Under **Advanced**. |

### Amount

With Amount at 1, every place ends up about as bright as every other: a cave looks like an overcast day once the
eye has adjusted. That is rarely what a game wants. Lower Amount keeps some of the mood:

- Set the camera's **Exposure** to what suits the game's typical place, say 7 for lit interiors.
- With Amount 0.7, a dark corridor that would measure 2 gets 7 + (2 - 7) x 0.7 = 3.5: brighter than at 7, but
  still darker than the rooms.
- A sunlit courtyard that would measure 14 gets 11.9: bright, but no longer blinding.

### Metering

| Metering | Looks at | Good for |
| --- | --- | --- |
| Whole View | Every pixel the same. | Top-down and strategy views, where everything on screen matters. |
| Center Weighted | The middle of the view counts most (a circle Metering Size across), fading out to the edges, which still count a little. | First- and third-person games: what the player looks at sets the exposure, and a bright window at the edge of the view does not darken the room. |
| Spot | Only a circle in the middle of the view. | Aiming and close inspection. It can jump when the middle moves from a dark wall to a bright window. |

## The exposure meter

The **Meter** button in the Game view's toolbar (and in the Scene view's) draws the exposure meter over the picture:

- The part of the view auto exposure looks at: one circle for Spot; for Center Weighted, the circle that counts fully
  and a fainter one where the weight has faded to its least. Nothing is drawn for Whole View.
- In the bottom-left corner, the histogram of the view's brightness, with an EV scale under it: each bar is how much
  of the picture is that bright, placed at the exposure that would show it as middle grey. The shares that
  **Ignore Darkest** and **Ignore Brightest** leave out are dimmed, so you can see what is being averaged.
- Three markers: white where the exposure is now, teal where it is heading, and a dashed orange line at the
  camera's own **Exposure** (where **Amount** pulls back toward).

On a camera set to **Manual**, the meter still measures and shows what Auto *would* pick with the camera's settings,
without changing the picture: a quick way to find a good fixed Exposure for a place. The meter costs one small pass
per frame while it is on, and nothing while it is off. It is an editor tool: games never show it.

## From a script

`Camera.CurrentExposure` is the exposure the last frame was drawn with, and `Camera.TargetExposure` where auto
exposure is heading. On Manual both are just `Exposure`, so a script can always ask how bright the camera's
picture is set without caring how.

After a teleport or a cut to another place, call `Camera.ResetExposure()`: the next measurement is taken at once
instead of eased into, so the player does not watch the picture adjust. When the game switches to another camera,
that camera starts from its own Exposure and jumps to what it measures by itself.

### Teleporting without a slow adjustment

```csharp
using System.Numerics;
using Mantra.Engine;

// Interact teleports the player to the destination, and the camera's exposure jumps there with them.
// Put it on the player; pick the destination and the player's camera in the inspector.
public class Teleporter : Component
{
    public GameObject? Destination { get; set; }
    public Camera? Camera { get; set; }

    protected override void Update()
    {
        if (Destination is null || !Input.Action("Interact").WasPressedThisFrame)
            return;

        Transform.Position = Destination.Transform.Position;
        Camera?.ResetExposure();
    }
}
```

### Reacting to the light

```csharp
using Mantra.Engine;

// Logs when the player's eyes are still adjusting: the picture is more than a stop away from where it is heading.
// A game could fade in a "your eyes adjust" hint, or slow the player down, the same way.
public class AdjustingEyes : Component
{
    private Camera? _camera;
    private bool _adjusting;

    protected override void Awake() => _camera = GameObject.GetComponent<Camera>();

    protected override void Update()
    {
        if (_camera is null)
            return;

        bool adjusting = MathF.Abs(_camera.TargetExposure - _camera.CurrentExposure) > 1f;
        if (adjusting != _adjusting)
        {
            _adjusting = adjusting;
            Debug.Log(adjusting ? "Eyes adjusting..." : "Eyes adjusted.");
        }
    }
}
```

## Notes

- Auto exposure costs very little: one small pass over the finished picture and a few numbers on the CPU.
- A camera that draws into a [render texture](render-textures.md) adapts on its own, to what it sees.
- Water's planar reflections use the exposure of the view they are seen in.
- The Scene view copies the game camera's exposure settings, so it adapts the same way; its **Exposure: Fixed**
  setting holds it still instead (see [The Scene view](../editor/scene-view.md#exposure)).
- Scenes saved before Brighten Speed, Darken Speed, Amount and Metering existed keep working as they did: their one
  Speed becomes both speeds, Amount is 1 and Metering is Whole View.
  Scenes saved before Mode existed stay on Manual. Cameras in saved scenes keep the values they were saved with; only
  new cameras get the defaults above.
  The defaults are tuned for real-world light, like a new [Light](light.md)'s: Min EV 6 keeps rooms darker than a
  dim lamp-lit lounge dark, and Max EV 14 leaves a clear sky above a noon sun a little over-exposed but still blue.
  A new scene starts in that daylight: a 100,000 lux sun, the built-in sky lighting the shade, and a Main Camera on
  these defaults, looking at a white cube on a white floor.
