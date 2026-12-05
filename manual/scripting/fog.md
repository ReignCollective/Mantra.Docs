# Fog

Fog fills the air between the camera and what it sees, so things fade into haze with distance. It gives outdoor
scenes depth (far hills turn pale and blue instead of staying as sharp as the ones in front), hides where the world
ends, and sets a mood: a swamp at dawn, a mountain valley, a crypt.

Each scene has one fog, saved in its `.scene` file. Edit it in the **Fog** section of the **Scene Lighting** panel
(**Window > Scene Lighting**). With several scenes loaded, the cameras use the fog of the
[active scene](scenes.md), like its sky and ambient light. New scenes have no fog.

## How the fog is lit

Fog never gives off light of its own. Its **Color** says how much of the light that reaches it is scattered back
toward the camera, and that light comes from the scene:

- the **ambient** light set in the Scene Lighting panel (a color, a gradient, or the sky), averaged over every
  direction;
- every **directional** light (a sun or a moon), brighter when the camera looks toward it (see **Sun Glow**).

So fog follows the scene's lighting by itself: it glows at noon, turns orange at sunset when the sun does, and
goes dark at night. In a scene with no light at all the fog is black, and only hides things: the scene stays
absolutely dark. Point and spot lights do not light the fog, and fog is not shadowed (no light shafts yet).

## Settings

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Enabled | `Enabled` | off | Turns the scene's fog on. |
| Color | `Color` | white | How much light the fog scatters, per channel (linear RGB). White scatters all of it; a blue-grey gives a cool haze. |
| Intensity | `Intensity` | `1` | Multiplies the light the fog scatters. 1 is physically right; raise it for bright, milky fog. |
| Density | `Density` | `0.01` | How thick the fog is, per meter, at the base height. See the table below. |
| Height Falloff | `HeightFalloff` | `0` | How quickly the fog thins out going up (and thickens going down), per meter. 0 is the same everywhere. |
| Base Height | `BaseHeight` | `0` | The world height, in meters, where the fog has exactly its Density. Shown when Height Falloff is above 0. |
| Start Distance | `StartDistance` | `0` | No fog closer to the camera than this, in meters. |
| Max Opacity | `MaxOpacity` | `1` | The most the fog can hide, 0 to 1. Below 1, even the far distance and the sky show faintly through it. |
| Sun Glow | `SunGlow` | `0.3` | How much brighter the fog is toward a directional light, 0 (the same in every direction) to 0.95 (a tight glow around the sun). Real haze is about 0.3 to 0.7. |
| Fog Background | `FogBackground` | on | Fogs the sky or background color too, as if it were at the camera's far clip. |

**Density** is easiest to choose by how far you want to see. After a distance *d*, fog hides `1 - e^(-Density × d)`
of what is behind it:

| Density | Hides 63% at | Hides 95% at | Feels like |
| --- | --- | --- | --- |
| `0.0003` | 3.3 km | 10 km | Light summer haze over a large landscape |
| `0.002` | 500 m | 1.5 km | A hazy day |
| `0.01` | 100 m | 300 m | Mist |
| `0.05` | 20 m | 60 m | Thick fog |
| `0.2` | 5 m | 15 m | Smoke, or a horror game's "can't see your hand" fog |

### Height fog

With **Height Falloff** above 0, the fog is thickest low down and thins out going up: valleys fill with mist, hill
tops poke out of it, and the sky overhead stays clear while the horizon fades away. The density halves every
`0.69 / HeightFalloff` meters of height: a falloff of `0.05` halves it every 14 m, `0.005` every 140 m. Put
**Base Height** at the valley floor or the water level.

With a falloff of 0 the fog is the same everywhere, so the whole sky is fogged too (or turn **Fog Background** off
to keep the sky clear).

## Changing fog from a script

A scene's fog is `scene.Settings.Fog`, a `FogSettings`. Changes show the next frame. In play mode they last until
Stop, like any other change to the scene; they are not saved.

The fog the cameras show is the active scene's, so a script usually reaches it through `Scene.World.ActiveScene`:

<!-- fragment -->
```csharp
FogSettings fog = Scene.World.ActiveScene.Settings.Fog;
fog.Enabled = true;
fog.Density = 0.02f;
fog.Color = new Vector3(0.8f, 0.85f, 0.9f);
```

| Member of `FogSettings` | What it is |
| --- | --- |
| `Enabled`, `Color`, `Intensity`, `Density`, `HeightFalloff`, `BaseHeight`, `StartDistance`, `MaxOpacity`, `SunGlow`, `FogBackground` | The settings in the table above. A value that makes no sense is stored as the nearest one that does: a negative density as 0, a max opacity of 4 as 1. |
| `IsVisible` | True when the fog is enabled and can be seen (its density and max opacity are above 0). |
| `Transmittance(from, to)` | How much of what is at `to` shows through the fog seen from `from`, 0 to 1. 1 when the fog is off. Useful for gameplay: whether an enemy is hidden in the fog. |
| `CopyFrom(other)` | Copies every setting from another `FogSettings`. |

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

Fog is worked out for each pixel as it is lit, with no extra pass: a few dozen instructions per pixel, plus a little
for each directional light. A scene without fog pays nothing for it.
