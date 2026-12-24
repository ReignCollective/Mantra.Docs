# Wet surfaces and puddles

Rain makes a scene darker and shinier: soaked roads, wet bark, puddles that mirror the sky. Three settings do that for
everything in a scene at once, without changing its materials.

They are saved in the `.scene` file, in the **Weather** section of the **Scene Lighting** panel (**Window > Scene
Lighting**). With several scenes loaded, the cameras use the weather of the [active scene](scenes.md). New scenes are dry.

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Wetness | `Wetness` | `0` | How soaked surfaces are, from 0 (dry) to 1. |
| Puddles | `Puddles` | `0` | How much of the level ground stands under water, from 0 (none) to 1 (nearly all of it). |
| Rain Ripples | `RainRipples` | `0` | The rings raindrops make in the puddles, from 0 (still water) to 1 (heavy rain). They move while playing. |

The scene does not get wet or dry by itself. A script decides [when it rains](#a-shower) and how long things take to dry.
The falling rain itself is up to you too, for example with a [particle system](../components/particle-system.md).

**Debug > New Rain Test** (`rain` in the [test scenes](../tools/test-scenes.md)) shows a street with a house, a dirt path
and a row of different materials. Press Play for sliders, and the space key for a shower.

## What gets wet

Meshes, [custom shaders](../components/custom-shaders.md), [terrain](../components/terrain.md) and
[painted plants](../components/foliage.md) all get wet. How much a surface changes comes from its material:

- **Rough surfaces** such as soil, wood, stone, asphalt and cloth soak up water. They get darker, with deeper colors, and
  smoother.
- **Metal, glass and gloss paint** change very little, as they do in real rain.
- The ground gets wetter than walls, and undersides stay dry.
- Leaves and grass get a little darker and shinier. They never hold puddles.

Rooms inside an [Interior Volume](../components/interior-volume.md) stay dry, and so does what is deep under the building's
porch or overhanging roof. A volume knows where the sky is open from how the light falls, so the edge between wet and dry
is soft, about a meter wide, and a floor under a glass roof gets wet. Without a volume, things under a roof get wet like
everything else.

## Puddles

Puddles gather on ground that is level or nearly so, always in the same places, and grow and shrink from their edges as
**Puddles** changes. On a slope of more than about 10 degrees there are none. Bumps in a normal map, such as pebbles, stick
out of the water, and the ground right around a puddle is wet even when **Wetness** is 0. Far from the camera there are
fewer of them, so a wide plain does not turn into a lake.

Puddles mirror what the camera's [Reflections](../components/reflections.md) setting finds: the house across the street
too with Screen Space, Hybrid (the default) and Ray Traced, and only the sky and the reflection probes with Probes and Sky.

## Materials

Two settings of a [material](../components/materials.md) change what the rain does to it. Terrain layers use those of their
material.

| Field | Property | Default | What it does |
| --- | --- | --- | --- |
| Gets Wet | `GetsWet` | `1` | How much of the scene's Wetness and Puddles shows on it. 0 never gets wet. |
| Puddles | `Puddles` | `1` | How much of its level parts puddles may cover. Lower it for ground that water sinks into, such as gravel, and set it to 0 for table tops and other things raised off the ground. |

The built-in grass grounds let puddles cover half as much as a road does, and snow has none.

## From scripts

The settings are on `scene.Settings.Weather`. Change them as often as you like, every frame if you need to.

### A shower

Everything gets wet soon after the rain starts. The puddles take longer to fill, and are the last to dry.

```csharp
using System;
using Mantra.Engine;

public class Shower : Component
{
    public bool Raining { get; set; } = true;

    protected override void Update()
    {
        WeatherSettings weather = GameObject.Scene.Settings.Weather;
        weather.Wetness = Toward(weather.Wetness, Raining ? 1f : 0f, Raining ? 20f : 120f);
        weather.Puddles = Toward(weather.Puddles, Raining ? 0.6f : 0f, Raining ? 90f : 300f);
        weather.RainRipples = Toward(weather.RainRipples, Raining ? 0.7f : 0f, 5f);
    }

    // Moves a value from 0 to 1 (or back) in this many seconds.
    private static float Toward(float value, float target, float seconds)
    {
        float step = Time.DeltaTime / seconds;
        return value < target ? MathF.Min(value + step, target) : MathF.Max(value - step, target);
    }
}
```

### Keep one thing dry

```csharp
using Mantra.Engine;

public class NeverWet : Component
{
    protected override void Start()
    {
        GameObject.GetComponent<MeshRenderer>()!.OwnMaterial().GetsWet = 0f;
    }
}
```

## Good to know

- It costs nothing while all three settings are 0.
- Wet surfaces never give off light. A dark scene stays dark.
- Damp surfaces are kept too rough for ray-traced reflections at Medium quality, so only the puddles cost rays.
- Things seen in ray-traced reflections are darkened by the rain too, but their puddles do not show there.
- [Light Probe Volumes and Reflection Probes](../components/probes.md) are always baked dry, so changing the weather never
  needs a new bake.
- [Decals](../components/decals.md) get wet with the surface they lie on. Unlit materials do not change.
- Water does not run down walls or windows, and moving things do not splash.
