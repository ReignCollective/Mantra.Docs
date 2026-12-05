# Fog

Fog fills the air between the camera and what it sees, so things fade into haze with distance. It gives outdoor
scenes depth (far hills turn pale instead of staying as sharp as the ones in front), hides where the world ends, and
sets a mood: a swamp at dawn, a mountain valley, a crypt with a lantern.

Each scene has one fog, saved in its `.scene` file. Edit it in the **Fog** section of the **Scene Lighting** panel
(**Window > Scene Lighting**). With several scenes loaded, the cameras use the fog of the
[active scene](scenes.md), like its sky and ambient light. New scenes have no fog.

There are two kinds of fog, chosen with **Mode**:

- **Simple** (the default): a color that covers things more the further away they are. Pick the color and how
  quickly it closes in. It is drawn exactly as its color, whatever the lights and the camera's exposure.
- **Lit**: a fog lit by the scene's own lights, the way real fog is. It glows around lamps, shows the cone of a
  spot light and the shafts of light in its shadows, brightens toward the sun, and goes dark at night.

## Simple fog

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Enabled | `Enabled` | off | Turns the scene's fog on. |
| Mode | `Mode` | `Simple` | `FogMode.Simple` or `FogMode.Lit`. |
| Color | `Color` | light grey-blue | The fog's color, as it is drawn (linear RGB). |
| Falloff | `Falloff` | `Exponential` | How the fog thickens with distance (below). |
| Density | `Density` | `0.01` | How quickly exponential fog closes in, per meter. |
| Start Distance | `StartDistance` | `0` | No fog closer to the camera than this, in meters. |
| End Distance | `EndDistance` | `300` | Linear fog: where the fog is complete, in meters. |
| Max Opacity | `MaxOpacity` | `1` | The most the fog can hide, 0 to 1. Below 1, even the far distance and the sky show faintly through it. |
| Fog Background | `FogBackground` | on | Fogs the sky or background color too, as if it were at the camera's far clip. |

The three falloffs, for a distance *d* past the start distance:

| `FogFalloff` | How much it hides | Looks like |
| --- | --- | --- |
| `Linear` | rises evenly from none at Start Distance to all of it at End Distance | A clear edge to the world: easy to place exactly. |
| `Exponential` | `1 - e^(-Density × d)` | Thickens quickly near the camera, then more slowly: like real haze. |
| `ExponentialSquared` | `1 - e^(-(Density × d)²)` | Clear for longer, then closes in quickly. |

Because simple fog is drawn as its color, a scene that should stay absolutely dark needs black simple fog. The Scene
Lighting panel's darkness check lists simple fog that is not black as a source of light.

## Lit fog

Lit fog never gives off light of its own. Its **Color** says how much of the light that reaches it is scattered back
toward the camera, and that light comes from the scene:

- the **ambient** light set in the Scene Lighting panel (a color, a gradient, or the sky), averaged over every
  direction;
- every **directional** light (a sun or a moon);
- every **point** and **spot** light, out to **Light Distance** from the camera, with their shadows: a spot light
  shows as a cone of light in the fog, and objects in its way cast shafts of shadow through it.

So lit fog follows the scene's lighting by itself: it glows at noon, turns orange at sunset when the sun does, and
goes dark at night. In a scene with no light at all lit fog is black, and only hides things: the scene stays
absolutely dark. Directional lights light the fog evenly (their shadows do not reach into it).

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Color | `Color` | light grey-blue | How much light the fog scatters, per channel (linear RGB). White scatters all of it. |
| Intensity | `Intensity` | `1` | Multiplies the light the fog scatters. 1 is physically right; raise it for bright, milky fog. |
| Density | `Density` | `0.01` | How thick the fog is, per meter, at the base height. See the table below. |
| Height Falloff | `HeightFalloff` | `0` | How quickly the fog thins out going up (and thickens going down), per meter. 0 is the same everywhere. |
| Base Height | `BaseHeight` | `0` | The world height, in meters, where the fog has exactly its Density. Shown when Height Falloff is above 0. |
| Start Distance | `StartDistance` | `0` | No fog closer to the camera than this, in meters. |
| Max Opacity | `MaxOpacity` | `1` | The most the fog can hide, 0 to 1. |
| Light Glow | `LightGlow` | `0.3` | How much brighter the fog is when looking toward a light, 0 (the same in every direction) to 0.95 (a tight glow around it). Real haze is about 0.3 to 0.7. |
| Point & Spot | `LocalLights` | on | Point and spot lights light the fog. |
| Light Distance | `LocalLightDistance` | `100` | How far from the camera, in meters, point and spot lights light the fog (at most 500). |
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

### Height fog

With **Height Falloff** above 0, lit fog is thickest low down and thins out going up: valleys fill with mist, hill
tops poke out of it, and the sky overhead stays clear while the horizon fades away. The density halves every
`0.69 / HeightFalloff` meters of height: a falloff of `0.05` halves it every 14 m, `0.005` every 140 m. Put
**Base Height** at the valley floor or the water level.

With a falloff of 0 the fog is the same everywhere, so the whole sky is fogged too (or turn **Fog Background** off
to keep the sky clear).

### Point and spot lights in the fog

Point and spot lights are worked out in a grid of cells that covers the view out to **Light Distance**: 160 across,
90 down and 64 deep, with more of them near the camera. A shorter Light Distance packs the cells closer together, so
glows and shafts are sharper; a longer one reaches further but softens them. 100 m suits most scenes; an indoor scene
looks best at 30 to 50 m.

Lights further away than Light Distance still light surfaces, but not the fog. A light only lights the fog within its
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
| `Enabled`, `Mode`, `Color`, `Falloff`, `Density`, `StartDistance`, `EndDistance`, `MaxOpacity`, `FogBackground` | The simple fog settings above (lit fog uses all but `Falloff` and `EndDistance`). |
| `Intensity`, `HeightFalloff`, `BaseHeight`, `LightGlow`, `LocalLights`, `LocalLightDistance` | The lit fog settings above. |
| `IsVisible` | True when the fog is enabled and can be seen. |
| `GivesLight` | True for simple fog that shows and is not black (it adds its color to the image). |
| `Transmittance(from, to)` | How much of what is at `to` shows through the fog seen from `from`, 0 to 1. 1 when the fog is off. Useful for gameplay: whether an enemy is hidden in the fog. |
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
        fog.LocalLightDistance = 40f;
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

### Hidden in the fog

`Transmittance` works out the same fog the renderer draws, so a script can ask whether something can be seen
through it:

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
pass: a few dozen instructions per pixel. Point and spot lights in lit fog add two short passes over the grid of
cells (about 920,000 cells), each cell lighting itself with the lights of its part of the view, as surfaces do. They
run only when the view has a point or spot light and **Point & Spot** is on. A scene without fog pays nothing for it.
