# Fog

Fog fills the air between the camera and what it sees, so things fade into haze with distance. It gives outdoor
scenes depth (far hills turn pale instead of staying as sharp as the ones in front), hides where the world ends, and
sets a mood: a swamp at dawn, a mountain valley, a crypt with a lantern.

Each scene has one fog, saved in its `.scene` file. Edit it in the **Fog** section of the **Scene Lighting** panel
(**Window > Scene Lighting**). With several scenes loaded, the cameras use the fog of the
[active scene](scenes.md), like its sky and ambient light. New scenes have no fog.

There are two kinds of fog, chosen with **Mode**:

- **Simple** (the default): a color that covers things more the further away they are. Pick the color and how
  quickly it closes in. It is drawn exactly as its color, whatever the lights and the camera's exposure, unless it
  takes its [color from the sky](#fog-in-the-skys-color).
- **Lit**: a fog lit by the scene's own lights, the way real fog is. It glows around lamps, shows the cone of a
  spot light, lets sunlight fall through it in shafts between trees and through windows, brightens toward the sun,
  drifts in patches if you want, and goes dark at night.

Both can [thin out with height](#height-fog), so mist lies in the valleys and the hilltops stay clear.

## Simple fog

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Enabled | `Enabled` | off | Turns the scene's fog on. |
| Mode | `Mode` | `Simple` | `FogMode.Simple` or `FogMode.Lit`. |
| Color | `Color` | light grey-blue | The fog's color, as it is drawn (linear RGB). |
| Color From | `ColorSource` | `Color` | `FogColorSource.Color` draws the Color as it is. `FogColorSource.Sky` takes the sky's color, tinted by Color ([below](#fog-in-the-skys-color)). |
| Falloff | `Falloff` | `Exponential` | How the fog thickens with distance (below). |
| Density | `Density` | `0.01` | How quickly exponential fog closes in, per meter, at the base height. |
| Height Falloff | `HeightFalloff` | `0` | How quickly the fog thins out going up, per meter ([height fog](#height-fog)). 0 is the same everywhere. |
| Base Height | `BaseHeight` | `0` | The world height, in meters, where the fog is exactly as thick as set. Shown when Height Falloff is above 0. |
| Start Distance | `StartDistance` | `0` | No fog closer to the camera than this, in meters. |
| End Distance | `EndDistance` | `300` | Linear fog: where the fog is complete, in meters. |
| Max Opacity | `MaxOpacity` | `1` | The most the fog can hide, 0 to 1. Below 1, even the far distance and the sky show faintly through it. |
| Fog Background | `FogBackground` | on | Fogs the sky or background color too, as if it were at the camera's far clip. |
| Horizon Fade | `HorizonFade` | `0` | With Fog Background on: how far above the horizon, in degrees, the fog reaches into the sky. 0 fogs the whole sky. |

### Fog in the sky's color

Set **Color From** to **Sky** and the fog takes the color the sky has at the horizon, in the direction you look. Far
hills melt into the sky behind them: orange toward a sunset, blue-grey away from it. It works with every sky, and
with the [Atmosphere sky](sky.md) it follows the sun through the day and goes dark at night.

This fog has the sky's real brightness, so it obeys the camera's exposure like everything else. **Color** then tints
it: white leaves the sky's color as it is. In a scene without a sky it is black.

### Fog only at the horizon

With **Fog Background** on, simple fog normally covers the whole sky in its color. Set **Horizon Fade** to an angle
(10 to 20 degrees looks like haze) and the fog is as thick as it gets at the horizon and below it, then fades out up
to that angle, so the sky above stays clear while far hills melt into the haze.

This also matters when the camera is high up over a terrain: past the terrain's far edge it sees the lower half of
the sky, which is dark ground in the built-in sky. Horizon Fade covers that band in fog. Lit fog does the same with
its **Height Falloff**.

Simple fog can have both. Horizon Fade then takes care of the horizon, and the sky above it is hidden only by the fog
that really lies in front of it: a camera down in the mist sees no sky, one on a hilltop sees all of it.

The three falloffs, for a distance *d* past the start distance:

| `FogFalloff` | How much it hides | Looks like |
| --- | --- | --- |
| `Linear` | rises evenly from none at Start Distance to all of it at End Distance | A clear edge to the world: easy to place exactly. |
| `Exponential` | `1 - e^(-Density × d)` | Thickens quickly near the camera, then more slowly: like real haze. |
| `ExponentialSquared` | `1 - e^(-(Density × d)²)` | Clear for longer, then closes in quickly. |

Because simple fog is drawn as its color, a scene that should stay absolutely dark needs black simple fog. The Scene
Lighting panel's darkness check lists simple fog that is not black as a source of light.

## Height fog

With **Height Falloff** above 0, fog of either kind is thickest low down and thins out going up: valleys fill with
mist, hill tops poke out of it, and the sky overhead stays clear while the horizon fades away. The density halves
every `0.69 / HeightFalloff` meters of height: a falloff of `0.05` halves it every 14 m, `0.005` every 140 m. Put
**Base Height** at the valley floor or the water level. Below it the fog keeps getting thicker.

With a falloff of 0 the fog is the same everywhere, so the whole sky is fogged too. To keep the sky clear, give simple
fog a [Horizon Fade](#fog-only-at-the-horizon), or turn **Fog Background** off.

Linear fog thins out as well: End Distance is where it is complete at the base height, and higher up it takes longer.

### From haze to mist

A scene has one fog, and simple fog in the sky's color can be both the haze of a clear day and the mist of a cold
morning. These are good places to start, with **Color From** set to **Sky**, a white **Color**, **Fog Background** on
and a **Horizon Fade** of about 4:

| | Density | Height Falloff | Looks like |
| --- | --- | --- | --- |
| Clear day | `0.0001` to `0.0008` | `0` | Far hills turn pale and melt into the sky. |
| Morning mist | `0.01` to `0.02` | `0.03` to `0.05` | The valley floor disappears, trees fade within a hundred meters, hilltops stand clear. |

To go smoothly from one to the other, change the falloff evenly and the density by equal factors, as in the
[weather example](#morning-mist-that-burns-off) below. Then the fog at every height goes straight from the one to the
other. Changing the density evenly instead makes the fog swell up the hills halfway before it settles.

## Lit fog

Lit fog never gives off light of its own. Its **Color** says how much of the light that reaches it is scattered back
toward the camera, and that light comes from the scene:

- the **ambient** light set in the Scene Lighting panel (a color, a gradient, or the sky), averaged over every
  direction;
- every **directional** light (a sun or a moon), with its shadows: sunlight falls through gaps in shafts (see
  [Light shafts](#light-shafts));
- every **point** and **spot** light, out to **Volume Distance** from the camera, with their shadows: a spot light
  shows as a cone of light in the fog, and objects in its way cast shafts of shadow through it.

So lit fog follows the scene's lighting by itself: it glows at noon, turns orange at sunset when the sun does, and
goes dark at night. In a scene with no light at all lit fog is black, and only hides things: the scene stays
absolutely dark.

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Color | `Color` | light grey-blue | How much light the fog scatters, per channel (linear RGB). White scatters all of it. |
| Intensity | `Intensity` | `1` | Multiplies the light the fog scatters. 1 is physically right; raise it for bright, milky fog. |
| Density | `Density` | `0.01` | How thick the fog is, per meter, at the base height. See the table below. |
| Height Falloff | `HeightFalloff` | `0` | How quickly the fog thins out going up (and thickens going down), per meter ([height fog](#height-fog)). 0 is the same everywhere. |
| Base Height | `BaseHeight` | `0` | The world height, in meters, where the fog has exactly its Density. Shown when Height Falloff is above 0. |
| Start Distance | `StartDistance` | `0` | No fog closer to the camera than this, in meters. |
| Max Opacity | `MaxOpacity` | `1` | The most the fog can hide, 0 to 1. |
| Light Glow | `LightGlow` | `0.3` | How much brighter the fog is when looking toward a light, 0 (the same in every direction) to 0.95 (a tight glow around it). Real haze is about 0.3 to 0.7. |
| Point & Spot | `LocalLights` | on | Point and spot lights light the fog. |
| Light Shafts | `LightShafts` | on | The sun's shadows reach into the fog, so its light falls through gaps in shafts. Needs a directional light that casts shadows. |
| Noise | `Noise` | `0` | How patchy the fog is: 0 is smooth, 1 is thick banks with clear gaps between them. |
| Noise Size | `NoiseSize` | `30` | About how wide the patches are, in meters (at least 0.5). Shown when Noise is above 0. |
| Wind | `Wind` | `(2, 0, 1)` | Which way and how fast the patches drift, in meters per second. Shown when Noise is above 0. |
| Volume Distance | `VolumeDistance` | `100` | How far from the camera, in meters, point and spot light, light shafts and noise reach (at most 500). |
| Fog Background | `FogBackground` | on | Fogs the sky or background color too. With Height Falloff above 0 the sky high above stays clear. |

Each [Light](../components/light.md) also has a **Fog Intensity** (`Light.FogIntensity`, default 1): how strongly it
lights lit fog. 0 leaves the fog alone (the light still lights surfaces); above 1 strengthens its glow and shafts.

**Density** is easiest to choose by how far you want to see. After a distance *d*, exponential fog (simple or lit)
hides `1 - e^(-Density × d)` of what is behind it:

| Density | Hides 63% at | Hides 95% at | Feels like |
| --- | --- | --- | --- |
| `0.0003` | 3.3 km | 10 km | Light summer haze over a large landscape |
| `0.002` | 500 m | 1.5 km | A hazy day |
| `0.01` | 100 m | 300 m | Mist |
| `0.05` | 20 m | 60 m | Thick fog |
| `0.2` | 5 m | 15 m | Smoke, or a horror game's "can't see your hand" fog |

### Light shafts

With **Light Shafts** on, the shadow of the sun (the directional light that casts shadows) reaches into the fog:
the fog in a shadow is dark and the fog in sunlight glows, so light falls in visible shafts between trees, through
windows and past pillars. They look strongest looking toward the sun, with a high **Light Glow**, in fog that is not
too thick (around `0.01` to `0.05`).

Shafts reach as far as the sun's shadows do, and no further than **Volume Distance**. Beyond that the sun lights the
fog evenly. The light's **Shadows** must be on; with it off the fog is lit evenly, as with Light Shafts off.

A light's [cookie](../components/light.md#light-cookies) shapes its light in the fog too: a flashlight's beam takes the
picture's shape and colors, and the sun falls through a leaves cookie in shafts, even with its Shadows off. The sun's
cookie needs Light Shafts on, and only darkens the fog, without coloring it.

### Patchy fog

**Noise** breaks the fog into banks and gaps that drift with the **Wind**. The fog keeps the same thickness on
average, so the same Density still says roughly how far you can see. Noise shows best where there is something to
see through the gaps (trees, buildings, hills): in open space with nothing behind it, fog looks the same however it is
spread. Patches a bit smaller than the distance you can see through the fog (Noise Size around 5 to 30 m) look most
natural.

Noise only reaches **Volume Distance** from the camera; beyond it the fog is smooth. `Transmittance` (below) works
out the smooth fog, without the noise.

### The fog volume

Point and spot light, light shafts and noise are worked out in a grid of cells that covers the view out to **Volume
Distance**: 160 across, 90 down and 64 deep, with more of them near the camera. A shorter Volume Distance packs the
cells closer together, so glows and shafts are sharper; a longer one reaches further but softens them. 100 m suits
most scenes; an indoor scene looks best at 30 to 50 m.

Each frame looks at a slightly different point inside every cell and blends it with the last frames, so the grid
gives smooth glows and shafts instead of steps. A light that moves fast leaves a short trail in the fog for a few
frames.

Lights further away than Volume Distance still light surfaces, but not the fog. A light only lights the fog within its
own **Range**.

## Changing fog from a script

A scene's fog is `scene.Settings.Fog`, a `FogSettings`. Changes show the next frame. In play mode they last until
Stop, like any other change to the scene; they are not saved.

The fog the cameras show is the active scene's, so a script usually reaches it through `Scene.World.ActiveScene`:

<!-- fragment -->
```csharp
FogSettings fog = Scene.World.ActiveScene.Settings.Fog;
fog.Enabled = true;
fog.Mode = FogMode.Simple;
fog.Falloff = FogFalloff.Linear;
fog.Color = new Vector3(0.6f, 0.65f, 0.7f);
fog.StartDistance = 20f;
fog.EndDistance = 150f;
```

| Member of `FogSettings` | What it is |
| --- | --- |
| `Enabled`, `Mode`, `Color`, `ColorSource`, `Falloff`, `Density`, `HeightFalloff`, `BaseHeight`, `StartDistance`, `EndDistance`, `MaxOpacity`, `FogBackground`, `HorizonFade` | The simple fog settings above (lit fog uses all but `ColorSource`, `Falloff`, `EndDistance` and `HorizonFade`). |
| `Intensity`, `LightGlow`, `LocalLights`, `LightShafts`, `Noise`, `NoiseSize`, `Wind`, `VolumeDistance` | The lit fog settings above. |
| `IsVisible` | True when the fog is enabled and can be seen. |
| `GivesLight` | True for simple fog that shows and is not black (it adds its color to the image). |
| `Transmittance(from, to)` | How much of what is at `to` shows through the fog seen from `from`, 0 to 1. 1 when the fog is off. Useful for gameplay: whether an enemy is hidden in the fog. It works out the smooth fog, without Noise. |
| `CopyFrom(other)` | Copies every setting from another `FogSettings`. |

A value that makes no sense is stored as the nearest one that does: a negative density as 0, a max opacity of 4 as 1.

### Fog that rolls in

This component thickens the fog over a few seconds when the player walks into a trigger, and thins it again
when they leave. Put it on an object with a trigger collider (see [physics](physics.md)).

```csharp
using Mantra.Engine;

public class FogBank : Component
{
    public float ClearDensity = 0.001f;
    public float FoggyDensity = 0.05f;
    public float Seconds = 4f;

    private float _target;

    protected override void Start()
    {
        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;
        fog.Enabled = true;
        fog.Density = ClearDensity;
        _target = ClearDensity;
    }

    protected override void OnTriggerEnter(Collider other) => _target = FoggyDensity;

    protected override void OnTriggerExit(Collider other) => _target = ClearDensity;

    protected override void Update()
    {
        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;

        // Move the density toward the target smoothly, the same speed at any frame rate.
        float t = 1f - MathF.Exp(-Time.DeltaTime * 3f / Seconds);
        fog.Density += (_target - fog.Density) * t;
    }
}
```

### Morning mist that burns off

One fog that starts the day as mist in the valleys and clears to a light haze. Set **Mist** from your weather or time
of day: 1 is the mist, 0 the clear day, and anything between looks right too. Put it on any object in a scene with a sky.

```csharp
using System.Numerics;
using Mantra.Engine;

public class MorningMist : Component
{
    [Range(0f, 1f)] public float Mist = 1f;
    public float SecondsToClear = 120f;
    public float ValleyFloor = 0f;

    public float HazeDensity = 0.0003f;
    public float MistDensity = 0.015f;
    public float MistFalloff = 0.04f;

    protected override void Start()
    {
        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;
        fog.Enabled = true;
        fog.Mode = FogMode.Simple;
        fog.Falloff = FogFalloff.Exponential;
        fog.ColorSource = FogColorSource.Sky;
        fog.Color = Vector3.One;
        fog.FogBackground = true;
        fog.HorizonFade = 4f;
        fog.BaseHeight = ValleyFloor;
    }

    protected override void Update()
    {
        Mist = MathF.Max(Mist - Time.DeltaTime / SecondsToClear, 0f);

        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;
        fog.HeightFalloff = MistFalloff * Mist;
        fog.Density = HazeDensity * MathF.Pow(MistDensity / HazeDensity, Mist);   // equal factors, not equal steps
    }
}
```

### A lantern in the fog

Lit fog with a flickering point light: the glow around the lantern flickers with it. Put it on an object with a
point Light.

```csharp
using System.Numerics;
using Mantra.Engine;

public class FoggyLantern : Component
{
    public float Brightness = 20f;

    private Light? _light;

    protected override void Start()
    {
        _light = GameObject.GetComponent<Light>();

        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;
        fog.Enabled = true;
        fog.Mode = FogMode.Lit;
        fog.Color = new Vector3(1f, 1f, 1f);
        fog.Density = 0.08f;
        fog.VolumeDistance = 40f;
    }

    protected override void Update()
    {
        if (_light is null)
            return;

        float t = Time.ElapsedTime;
        float flicker = 0.85f + 0.15f * MathF.Sin(t * 13f) * MathF.Sin(t * 7.3f);
        _light.Intensity = Brightness * flicker;
    }
}
```

### A misty forest

Patchy fog drifting through trees, with sunlight falling between them. Put it on any object in a scene with a sun
that casts shadows.

```csharp
using System.Numerics;
using Mantra.Engine;

public class MistyForest : Component
{
    public float Density = 0.03f;

    protected override void Start()
    {
        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;
        fog.Enabled = true;
        fog.Mode = FogMode.Lit;
        fog.Color = new Vector3(1f, 1f, 1f);
        fog.Density = Density;
        fog.HeightFalloff = 0.02f;
        fog.LightGlow = 0.6f;
        fog.LightShafts = true;
        fog.Noise = 0.6f;
        fog.NoiseSize = 10f;
        fog.Wind = new Vector3(1.5f, 0f, 0.5f);
    }
}
```

### Hidden in the fog

`Transmittance` works out the same fog the renderer draws (without its noise), so a script can ask whether something
can be seen through it:

```csharp
using Mantra.Engine;

public class FogStealth : Component
{
    public GameObject? Watcher;

    protected override void Update()
    {
        if (Watcher is null)
            return;

        FogSettings fog = Scene.World.ActiveScene!.Settings.Fog;
        float seen = fog.Transmittance(Watcher.Transform.Position, Transform.Position);

        // Less than a tenth shows through: the watcher cannot see this object.
        if (seen < 0.1f)
            Debug.Log($"{GameObject.Name} is hidden in the fog");
    }
}
```

## Fog in the editor

- The **Scene** and **Game** views both show the fog, in the **Lit** and **Lit + Headlight** modes. **Unlit** and
  **Light Count** show the scene without it, and so does the Scene view's **2D** mode.
- Fog edits can be undone like any other change.
- Baked lighting (**Bake** in the Scene Lighting panel) ignores the fog, so changing the fog never needs a re-bake.

## Cost

Simple fog, and lit fog's ambient and directional light, are worked out for each pixel as it is lit, with no extra
pass: a few dozen instructions per pixel. The fog volume adds two short passes over its grid of cells (about
920,000 cells), each cell lighting itself with the lights of its part of the view, as surfaces do, plus one look at
the sun's shadow. It runs only when it has something to add: a point or spot light in view with **Point & Spot** on,
a sun casting shadows with **Light Shafts** on, or **Noise** above 0. It keeps about 44 MB of images per view while
in use. A scene without fog pays nothing for it.

