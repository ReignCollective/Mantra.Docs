# Clouds

The [Atmosphere sky](sky.md) can have clouds, from a few white ones on a summer day to a closed grey sky before a storm.
They are lit by the sun and the moon: white at noon, red at sunset, silver around a full moon and black on a night
without one. They cover the sun, the moon and the stars as they pass.

The light on the ground goes with them. Their soft shadows drift over the land, a closed sky leaves no sharp shadows,
and the ambient light, the reflections and [fog in the sky's color](fog.md#fog-in-the-skys-color)
turn grey with the sky.

## Turning them on

Pick the Atmosphere sky in the **Scene Lighting** panel, then raise **Cover** under **Clouds**. At 0, the default, there
are none and they cost nothing. They drift while the game plays. **High Clouds** adds thin streaks far above them, or on
their own.

To look at them right away, open **Debug > New Day and Night Test** and raise its **Cover**.

## Settings

They are in the **Scene Lighting** panel. In a script they are on `scene.Settings.Atmosphere`, and all of them can change
every frame.

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Cover | `CloudCover` | `0` | How much of the sky they cover: 0 none, 0.3 fair weather, 0.6 mostly cloudy, 1 a closed sky. |
| Thickness | `CloudThickness` | `0.3` | 0 is low and white, 1 is towering with dark undersides. A storm is a Cover of 1 with a Thickness near 1. |
| High Clouds | `HighClouds` | `0` | How much of the sky has thin, wispy [clouds of ice](#high-clouds) far above the others: 0 none, 0.4 a few large patches with clear sky between, 1 most of the sky. |
| Height | `CloudHeight` | `1400` | How high their undersides are, in meters above the world's zero height, 300 to 8,000. |
| Drift X, Drift Z | `CloudDrift` | `(8, 0)` | How fast they move along the world's X and Z while playing, in meters per second. |
| Offset X, Offset Z | `CloudOffset` | `(0, 0)` | How far they have moved, in meters. Another number is another part of the sky. |
| Age | `CloudAge` | `0` | How long they have been changing shape, in seconds. Clouds build up in one place and melt away in another. |
| Shade Light | `CloudsShadeLight` | on | The clouds throw soft shadows from the scene's directional lights. |

While playing, the engine moves `CloudOffset` and `CloudAge` along at the start of every frame.

Clouds are made to be seen from below. A camera near them or above them sees them as if it were 300 m under them.

## High clouds

On many days the only clouds are thin white streaks very high up. **High Clouds** draws those, with or without **Cover**.
They come in large patches with clear sky between. The higher the setting, the larger the patches, until they meet. Raise it
slowly and the first ones grow from nothing. As they drift, a patch may take a while to come by at a low setting.

They move with the same Drift, Offset and Age as the others, and light up in color at sunset. The sun shines through them, so
they throw no shadows and `CloudsLetThrough` doesn't count them.

## Changing the weather

Cover and thickness can change slowly or quickly; the sky follows within a fraction of a second. This component goes from
fair weather to a storm.

```csharp
using System.Numerics;
using Mantra.Engine;

public class StormComing : Component
{
    [ToolTip("How long the storm takes to arrive, in seconds.")]
    public float Seconds = 120f;

    private float _storm;

    protected override void Update()
    {
        _storm = MathF.Min(_storm + Time.DeltaTime / Seconds, 1f);

        AtmosphereSettings sky = Scene.World.ActiveScene!.Settings.Atmosphere;
        sky.CloudCover = 0.25f + 0.75f * _storm;
        sky.CloudThickness = 0.2f + 0.75f * _storm;
        sky.CloudDrift = new Vector2(8f + 12f * _storm, 0f);
    }
}
```

## The same clouds for every player

Where the clouds are follows only from their settings. Players see the same clouds in the same places when their
`CloudCover`, `CloudThickness`, `CloudHeight`, `CloudOffset` and `CloudAge` are the same. So in a multiplayer game, work out the
last two from a time all of them share, and set them every frame. What a script sets wins over the engine's own drift.

```csharp
using System.Numerics;
using Mantra.Engine;

public class SharedClouds : Component
{
    public Vector2 Wind = new(8f, 3f);

    /// <summary>The time of the server's world, in seconds.</summary>
    public double ServerTime { get; set; }

    protected override void Update()
    {
        AtmosphereSettings sky = Scene.World.ActiveScene!.Settings.Atmosphere;

        // The clouds repeat every 64 km, so the offset can stay small however long the server runs.
        const double Repeat = 64_000.0;
        sky.CloudOffset = new Vector2((float)(ServerTime * Wind.X % Repeat), (float)(ServerTime * Wind.Y % Repeat));
        sky.CloudAge = (float)(ServerTime % 16_000.0);   // their shapes repeat after this long
    }
}
```

This works for a steady wind. When the wind changes, add up the offset on the server and send it.

## Asking how much light gets through

`CloudsLetThrough` tells how much of the sun or the moon gets past the clouds to a place, from 0 to 1. It changes softly.
It works on a server without a graphics card and gives every player the same answer.

<!-- fragment -->
```csharp
float sun = sky.CloudsLetThrough(Scene.World.Origin.ToAbsolute(Transform.Position), sky.SunDirection);
```

The clouds' shadows are made from the same numbers: a place where this returns 0.3 gets 0.3 of the sunlight. A script that
wants to dim the light itself turns `CloudsShadeLight` off and multiplies the light's intensity by this number.

## Shadows on the ground

Every place is shaded by the cloud between it and the light, so shadows cross the land with the wind, lie further from
their clouds as the sun sinks and show on far hills. They are a few hundred meters soft at the edge and follow the weather,
not every wisp of a cloud. They cost one look at a small picture for each light, and are the same with every quality.

[Fog](fog.md) and light through [water](../components/water.md) dim evenly instead, by the light at the camera.

## Quality

How clouds are drawn is the player's choice: **Settings > Graphics > Sky > Clouds** in the editor, `Graphics.CloudQuality` in a
script or a game's settings menu. It can change while the game runs.

| `CloudQuality` | What it draws |
| --- | --- |
| `Off` | No clouds. |
| `Flat` | One flat layer, shaded on its sunny side, and the high clouds. For slow graphics cards. |
| `Volumetric` | Clouds with real depth. The default. It takes about 100 MB of graphics memory. |

The choice changes only the picture. The clouds are in the same places with either quality, and the light on the ground is
the same with all three, `Off` included, so no player sees further in the dark than another.

Volumetric clouds are drawn a little at a time, into a picture of the whole sky that takes about 64 frames. In between,
the picture is moved with the wind and the camera. After a big change of the weather it takes 16 frames.

## Baked light

Clouds come and go, so [Light Probe Volumes and Reflection Probes](../components/probes.md) are baked under a clear sky.
Changing the clouds never asks for a new bake.
