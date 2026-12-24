# Day, dusk and night

The built-in **Atmosphere** sky follows the sun. Move the sun and the blue of noon turns into a red sunset, a purple
dusk and a night with a moon and stars. The light and the reflections the scene takes from the sky follow at the same
moment, so nothing has to be baked or swapped.

A picture sky (**Default Sky**, or an `.hdr` file) always shows the same moment. Use one of those when the time of day
never changes.

## Turning it on

Open the **Scene Lighting** panel (**Window > Scene Lighting**), click the **Sky** slot and pick **Atmosphere**. Then
set **Ambient**, **Reflections** and **Background** to **Sky**, as for any other sky.

**Follow Light** is on at first: the sun in the sky stands where the scene's directional light shines from. Turn the
light and the sky turns with it.

The sky draws the sun and lights the scene from all around, but it doesn't replace the directional light. That is
still what shines on things and casts shadows.

**Debug > New Day and Night Test** in the editor opens a scene that passes a whole day in a minute when you press Play.

## Brightness

The sky works in real units, so it goes with a sun of about 100,000 lux and a camera [exposure](../components/auto-exposure.md)
to match: about 14 EV at noon, 8 at sunset and -2 under a full moon. A camera on **Auto** follows by itself if its
**Min EV** and **Max EV** reach that far. Raise **Min EV** to keep nights dark.

The background's **Sky Intensity** and **Rotation** are for pictures and don't apply here. If the shade looks too
dark next to the sun, raise the sky's **Brightness** (`SkyBrightness`): the Default Sky is about four times brighter
next to its sun than a real sky is, so a scene tuned for it may want 2 or more.

## Settings

They are in the **Scene Lighting** panel while the sky is Atmosphere. In a script they are
`scene.Settings.Atmosphere`, an `AtmosphereSettings`.

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| **Sun** | | | |
| Follow Light | `SunFollowsLight` | on | The sun is where the scene's directional light shines from: the first one that casts shadows, or the first one. |
| Sun Height, Sun Bearing | `SunDirection` | 35 degrees up | Toward the sun. Setting it turns Follow Light off. |
| Color | `SunColor` | white | The sunlight's color above the air. The air makes a low sun red by itself. |
| Intensity | `SunIntensity` | `128000` | The sunlight above the air, in lux. |
| Size | `SunSize` | `0.53` | How wide the disc is, in degrees. 0 hides it. |
| Glare | `SunGlare` | `200` | The brightest the disc may be in the picture, where 1 is white. More makes Bloom glow wider around it. |
| **Moon** | | | |
| Moon Height, Moon Bearing | `MoonDirection` | below the horizon | Toward the moon. |
| Color | `MoonColor` | white | The moonlight's color above the air. |
| Intensity | `MoonIntensity` | `0.3` | The moonlight above the air, in lux. It lights the night sky. It doesn't change with the phase. |
| Size | `MoonSize` | `0.52` | How wide the disc is, in degrees. Games often use 1 to 3. |
| Glare | `MoonGlare` | `1.2` | The brightest the disc may be in the picture, where 1 is white. |
| Picture | `MoonPicture` | the built-in moon | A square picture of the full moon, edge to edge. |
| Phase From Sun | `MoonPhaseFollowsSun` | on | The lit part follows from where the sun is, as in the real sky. |
| Phase | `MoonPhase` | `0.5` | With Phase From Sun off: 0 is new, 0.25 half, 0.5 full and 0.75 half again. |
| **Stars** | | | |
| Brightness | `StarBrightness` | `5` | How bright the stars are, next to real ones (1). 0 hides them. |
| Picture | `StarPicture` | none | A panorama behind the stars, such as the Milky Way: twice as wide as it is high. |
| Picture Light | `StarPictureBrightness` | `0.002` | How bright white in that picture is, in candela per square meter. |
| | `StarRotation` | none | Turns the stars and their picture. Scripts only. |
| **Clouds** | | | See [Clouds](clouds.md). |
| **Air** | | | |
| Brightness | `SkyBrightness` | `1` | Multiplies the light of the sky, and so its ambient light and reflections. |
| Haze | `Haze` | `1` | Dust and moisture, 0 to 20: 0 is the deepest blue, 1 a clear day, 5 and up milky. |
| Ground Color | `GroundColor` | dark grey | The ground below the horizon, seen where the scene's own ground ends. |
| Night Glow | `NightGlow` | `0` | An even light over the whole sky, in candela per square meter, for nights without a moon. The real one is about 0.0002. |
| Glow Color | `NightGlowColor` | pale blue | The color of Night Glow. |

With both intensities, Night Glow and the stars at 0, the sky is exactly black and lights nothing.

Daylight and a bright moon hide the stars, and the air dims them near the horizon. The stars never light the scene.

## Passing the day from a script

Set the directions every frame. This component turns the sun, the moon and the stars around the pole star and gives
the scene's directional light the color and strength that get through the air. Once the sun is down, the same light
stands for the moon.

Put it on an object in a scene with the Atmosphere sky, and drag the directional light into its slot.

```csharp
using System.Numerics;
using Mantra.Engine;

public class DayAndNight : Component
{
    public Light? Light;
    public float Hour = 9f;
    public float MinutesPerDay = 20f;

    [ToolTip("0.5 is a full moon, opposite the sun.")]
    public float MoonPhase = 0.5f;

    // Toward the pole star: 40 degrees up in the north (+Z).
    private static readonly Vector3 Pole = new(0f, MathF.Sin(0.7f), MathF.Cos(0.7f));

    protected override void Update()
    {
        Hour = (Hour + Time.DeltaTime * 24f / (MinutesPerDay * 60f)) % 24f;

        AtmosphereSettings sky = Scene.World.ActiveScene!.Settings.Atmosphere;
        sky.SunDirection = SkyAt(Hour);
        sky.MoonDirection = SkyAt(Hour - MoonPhase * 24f);
        sky.StarRotation = Turn(Hour);

        if (Light is null)
            return;

        // The light stands for the sun, and for the moon once the sun is down.
        Vector3 toward = sky.SunDirection;
        Vector3 lux = sky.SunlightAt(toward);
        if (lux.X < 0.05f)
        {
            toward = sky.MoonDirection;
            lux = sky.MoonlightAt(toward);
        }

        float strongest = MathF.Max(lux.X, MathF.Max(lux.Y, lux.Z));
        Light.Intensity = strongest;
        Light.Color = strongest > 0f ? lux / strongest : Vector3.One;
        Light.Transform.LookAt(Light.Transform.Position - toward);
    }

    // Where something that is highest at noon stands at an hour. The sun rises at 6 in the east (+X).
    private static Vector3 SkyAt(float hour) =>
        Vector3.Transform(new Vector3(0f, Pole.Z, -Pole.Y), Turn(hour));

    private static Quaternion Turn(float hour) =>
        Quaternion.CreateFromAxisAngle(Pole, (hour - 12f) * MathF.Tau / 24f);
}
```

| Member of `AtmosphereSettings` | What it is |
| --- | --- |
| `SunlightAt(direction)` | The sunlight that reaches the ground from a direction, in lux per color. It reddens and fades as the sun sets and is 0 once it is down. |
| `MoonlightAt(direction)` | The same for the moon. |
| `SetStars(stars)` | Replaces the stars with your own list, such as a real star catalog. `null` puts the built-in ones back. Not saved in the scene. |
| `CopyFrom(other)` | Copies every setting from another `AtmosphereSettings`. |

### Your own stars

A `SkyStar` has a direction, a magnitude (0 is very bright and 6 the dimmest the eye can see) and a color. Set the list
once, not every frame.

```csharp
using System.Numerics;
using Mantra.Engine;

public class TwoStars : Component
{
    protected override void Start()
    {
        Scene.World.ActiveScene!.Settings.Atmosphere.SetStars(
        [
            new SkyStar(new Vector3(0f, 0.6f, 0.8f), 1.9f, Vector3.One),
            new SkyStar(new Vector3(0.5f, 0.7f, -0.5f), 0.4f, new Vector3(1f, 0.6f, 0.4f)),
        ]);
    }
}
```

## Clouds

Raise **Cover** under **Clouds** for a sky with [clouds](clouds.md), lit by the same sun and moon.

## Fog that matches

Give [simple fog](fog.md#fog-in-the-skys-color) its color from the sky, and far hills melt into the sunset and go dark
at night. The same fog can also lie as [mist in the valleys](fog.md#from-haze-to-mist) in the morning.

## Baked light

[Light Probe Volumes and Reflection Probes](../components/probes.md) are baked for the sky as it is at that moment and
don't follow the sun. Outdoors, leave the light to **Ambient: Sky** and **Reflections: Sky**.

## Cost

The sky is drawn again only in frames in which the sun, the moon or the air changed, in two small steps on the graphics
card. A sky that stands still costs about as much as a picture. Changing **Haze** or **Ground Color** also makes the
engine work out the air again in the background, so the sky follows those a few frames later. Animate the sun as you
like, but change those two now and then rather than every frame.
