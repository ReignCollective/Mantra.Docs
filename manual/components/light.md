# Light

A light source. Its position and direction come from its GameObject's Transform: directional and spot lights shine
along the object's +Z axis, the way a Camera looks.

To add one, right click in the Hierarchy > **Create Lighting** > **Directional Light**, **Point Light** or **Spot Light**.
Each is an object with just the Light component, at that type's default intensity. A new directional light comes tilted
down, like an afternoon sun, and a new spot light points straight down, so both light something right away.

Mantra's lighting is physical and starts **absolutely dark**: a new scene with no lights, no emissive surfaces and no
environment light renders exactly black. Light only comes from Lights, emissive materials, the scene's environment
(sky and ambient, in the Scene Lighting panel) and baked lighting.

## Units

Intensities are physical, the same units as glTF's lights:

- A **directional** light's `Intensity` is illuminance in **lux**: how much light falls on a surface facing it.
  Direct sunlight is about 100,000 lux; an overcast day about 1,000; a lit office about 500.
- A **point** or **spot** light's `Intensity` is luminous intensity in **candela**: how bright it is in a direction.
  A candle is about 1 cd; a 60 W bulb about 70 cd.

New lights start at real-world brightness: a directional light at 100,000 lux (the noon sun), a point or spot light
at 1,000 cd (a bright ceiling lamp). Changing a light's `Type` while its `Intensity` is still the old type's default
moves it to the new type's default; an intensity you chose stays.

Rest the pointer on **Intensity** in the Properties panel to see its unit for the light's type, with real-world
examples. The **Scene Lighting** panel's sky **Intensity** and a material's emissive
**Intensity** (in nits) have tooltips like it.

How bright that looks depends on the [Camera](camera.md)'s exposure. New cameras use [auto exposure](auto-exposure.md)
tuned for these values: sunlit scenes settle around EV 14, lamp-lit rooms around EV 6 to 8. With a Manual exposure
of EV100 0, a white surface facing a 3 lux light is close to display white; for a sunlit scene, use about 15.

Point and spot light falls off with the inverse square of the distance, and is windowed to reach exactly 0 at
`Range`: nothing beyond it is lit.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Type` | `LightType` | `Directional` | `Directional` (parallel rays, like the sun; position does not matter), `Point` (every direction from its position) or `Spot` (a cone along +Z). |
| `Color` | `Vector3` (color) | `(1, 1, 1)` | Linear RGB, usually 0 to 1 per channel; brightness goes in `Intensity`. Never negative. |
| `Intensity` | `float` | `100000` (directional), `1000` (point, spot) | Lux for a directional light, candela for point and spot lights. 0 is off; never negative. |
| `Range` | `float` | `10` | Point and spot: the distance in meters at which the light reaches 0. At least 0.01. |
| `InnerAngle` | `float` | `30` | Spot: the full angle in degrees of the cone's bright core. 0 to 179. |
| `OuterAngle` | `float` | `45` | Spot: the full angle in degrees of the whole cone; nothing outside it is lit. 1 to 179. |
| `Shadows` | `LightShadows` | `None` | `None`, `Hard` (sharp, edge smoothed) or `Soft` (sharp near the caster, softer further away, from `SourceSize`). |
| `ShadowResolution` | `int` | `0` | Point and spot: the shadow map tile size in pixels, one of 128, 256, 512, 1024 or 2048 (the inspector shows a dropdown of these), or 0 for Auto (sized by how much of the view the light covers). A script that sets another value gets the nearest size (300 becomes 256), and an older scene with such a value loads onto it. A point light uses six tiles. Directional lights use the view's cascades instead. `Light.ShadowResolutions` lists the sizes. |
| `ShadowBias` | `float` | `1` | How far, in shadow map texels, a surface is moved toward the light before it is tested, against shadow "acne". 0 to 10. |
| `NormalBias` | `float` | `1.5` | How far, in texels, a surface is moved out along its normal before it is tested. 0 to 10. |
| `SourceSize` | `float` | `0.5` | How big the light is, which sets how soft `Soft` shadows get: the diameter in degrees as seen from the scene for a directional light (the sun is about 0.5), the radius in meters for point and spot lights. 0 to 20. |
| `ShadowDistance` | `float` | `100` | Directional: how far from the camera the light's shadows reach, in meters. 10 to 1000. Past it nothing is shadowed from this light. |
| `FogIntensity` | `float` | `1` | How strongly the light lights the scene's [lit fog](../scripting/fog.md#lit-fog): 1 is physical, 0 leaves the fog alone (the light still lights surfaces), above 1 strengthens its glow and light shafts. Never negative. |
| `Cookie` | texture | none | A picture the light shines through, multiplied into its light: see [Light cookies](#light-cookies). In a script it is the asset's path, such as `"Textures/Beam.png"`, or a built-in such as `BuiltinCookies.Flashlight`; `""` for none. |
| `CookieSize` | `float` | `10` | Directional, with a cookie: how many meters one copy of the picture covers. At least 0.01. |
| `OnlyForCamera` | `Camera?` | none | The one camera whose picture this light counts for. Empty: it lights the world, for every camera. See [Lights for one camera](#lights-for-one-camera). |

Values that cannot be right are kept in range by the setters: a negative intensity becomes 0, an inner angle is
clamped, and so on.

## Lights for one camera

A light whose **Only For Camera** names a camera is only in that camera's picture. It lights nothing for the other
cameras or in the Scene view, and it is left out of baked light. Use it for a lamp that belongs to a picture and
not to the world: the studio light on a character shown in the UI, or a light that helps only the player see.

It works together with the camera's **Light From**. On **Scene** the light is added to the scene's own; on **Own** the
camera has only the lights made for it: see [Light of its own](camera.md#light-of-its-own).

## Light cookies

A light cookie is a picture the light shines through, like a slide in a projector: the rings of a flashlight, the bars
of a window, the shade of leaves. Pick a texture in the light's **Cookie** slot. White lets all of the light through,
black and see-through parts let none through, and colors tint it. A cookie only takes light away, so a mostly dark
one may need a higher `Intensity`.

How the picture lies depends on the light's type:

- **Spot**: stretched across the whole cone (**Outer Angle**), upright as seen from the light. The cone is round, so the
  picture's corners are cut off. The cone still fades from **Inner Angle** to **Outer Angle** on top of the picture. To
  let the picture shape the beam's edge, set Inner Angle close to Outer Angle.
- **Point**: wrapped all the way around the light, like a sky picture. It should be twice as wide as it is tall. Its
  middle shines along the light's +Z axis, so turning the light turns the pattern.
- **Directional**: repeated over the world, one copy every **Cookie Size** meters. The pattern hangs from the light's
  position, so moving the light sideways moves it over the ground, as drifting clouds do. Set the texture's **Wrap** to
  Clamp to project it once.

Cookies work together with shadows, [Toon shading](toon-shading.md) and [Lit fog](../scripting/fog.md#lit-fog), where a
lamp's beam takes the picture's shape and colors. A directional light's cookie shows in the fog when the fog's **Light
Shafts** is on, as light and dark without its colors. [Baked lighting](probes.md) sees cookies too, as they were when
baked.

These come with Mantra, in the Assets panel's [built-in assets](../editor/built-in-assets.md) under **Light Cookies**:

| Cookie | In a script | Made for |
| --- | --- | --- |
| Flashlight | `BuiltinCookies.Flashlight` | Spot: a hot middle and the faint rings of a reflector |
| Window | `BuiltinCookies.Window` | Spot: the panes of a window |
| Blinds | `BuiltinCookies.Blinds` | Spot: slats |
| Leaves | `BuiltinCookies.Leaves` | Directional or spot: light through a tree |
| Clouds | `BuiltinCookies.Clouds` | Directional: soft cloud shadows, with a large Cookie Size |
| Lantern | `BuiltinCookies.Lantern` | Point: the frame of a lantern |

A [render texture](render-textures.md) works as a cookie as well, so a spot light can be a film projector.

**Debug > New Light Cookies Test** opens a room lit by a flashlight, a window and a lantern (`cookies` in the
[test scenes](../tools/test-scenes.md)).

## Notes

- Every property can be changed while playing and takes effect on the next frame.
- Shadows only ever take light away. Mesh Renderers choose whether they cast and receive them (`CastShadows`,
  `ReceiveShadows`).
- Many lights are cheap with Forward+ rendering, but every shadow-casting light costs shadow map draws. Give shadows to
  the lights that need them.
- A directional light's shadows are kept from frame to frame. Objects that stand still are drawn into them once; only
  objects that moved in the last 30 frames, and swaying plants, are drawn again every frame. They are drawn in full
  again while the sun turns or the camera moves, and once when an object starts or stops moving. When a quick camera
  move makes several cascades want a new place at once, the nearest moves at once and the far ones one a frame, as
  long as the place each has still covers its part of the view (so their shadows stay right while they wait). So a
  still camera with a still sun (a menu, a puzzle board, a cutscene shot) costs the least. A sun that turns every
  frame (a day and night cycle) redraws them every frame; turning it in small steps every few frames keeps most of the
  saving.
- A point or spot light whose whole reach is hidden from the camera (behind a wall, inside a closed room) is left out
  by [occlusion culling](occlusion-culling.md#what-it-covers): it costs nothing in the lit pass, and its shadow is
  not redrawn while it stays hidden.
- `Soft` shadows are sharp where the shadow touches its caster and grow softer the further they fall from it, as real
  shadows do (a pole's shadow is crisp at its foot and blurred at its tip). How soft they get depends on `SourceSize`:
  a sun of a few degrees, or a lamp with a big shade, gives broad soft shadows. The game-wide
  [Soft Shadows setting](../scripting/graphics.md#soft-shadows) decides how far the softening may go and what it costs:
  at **Low** it stops growing early, so big lights look less soft than they should, and at **Ray Traced** the soft
  shadows of the sun and of the four lamps that cover the most of the view are traced with rays. **Debug > New Soft Shadows Test**
  (`softshadows` in the [test scenes](../tools/test-scenes.md)) shows it on a pole, a table and a shelf.
- A directional light's shadows reach `ShadowDistance` meters from the camera, 100 by default: in every direction, or
  straight ahead for a camera whose [Far Clip Shape](camera.md#round-or-flat-far-end) is Flat. Past it the light is
  not shadowed at all, so the far end of a very large hall is lit as if it had no roof: set the distance to the
  longest view. The same four cascades cover the whole distance, so a longer one makes the shadows near the camera a
  little coarser.
- Baked lighting ([Probe Volume](probes.md)) records the lights as they were when baked; it does not follow lights that
  change while playing.

## Examples

### A day and night cycle

```csharp
using System.Numerics;
using Mantra.Engine;

// Turns a directional light around the sky over a day, dims it at night, and warms its color near the horizon.
// Put it on the sun (a directional light).
public class DayNightCycle : Component
{
    public float SecondsPerDay { get; set; } = 120f;
    public float NoonLux { get; set; } = 100_000f;
    public float StartHour { get; set; } = 8f;

    private Light? _sun;
    private float _time;

    protected override void Awake()
    {
        _sun = GameObject.GetComponent<Light>();
        _time = StartHour / 24f * SecondsPerDay;
    }

    protected override void Update()
    {
        if (_sun is null)
            return;

        _time = (_time + Time.DeltaTime) % SecondsPerDay;
        float dayFraction = _time / SecondsPerDay;              // 0 midnight, 0.25 sunrise, 0.5 noon

        // Elevation: 0 at sunrise (0.25) and sunset (0.75), 90 (shining straight down) at noon, below 0 at night.
        // The heading turns a full circle over the day.
        float elevationDegrees = MathF.Sin((dayFraction - 0.25f) * MathF.Tau) * 90f;
        Transform.EulerAngles = new Vector3(elevationDegrees, -90f + dayFraction * 360f, 0f);

        // Brightness follows the sun's height; nothing below the horizon.
        float height = MathF.Max(0f, MathF.Sin(elevationDegrees * MathF.PI / 180f));
        _sun.Intensity = NoonLux * height;

        // Warmer (more red, less blue) near the horizon.
        _sun.Color = Vector3.Lerp(new Vector3(1f, 0.5f, 0.25f), new Vector3(1f, 0.97f, 0.92f), MathF.Sqrt(height));
    }
}
```

Positive X Euler angles pitch an object's forward downward, so a positive elevation makes the sun shine down. Pair it
with a camera on auto exposure, so the image adapts from noon to dusk.

### A flickering fire

```csharp
using System.Numerics;
using Mantra.Engine;

// Makes a point light flicker like a fire: smooth noise on its intensity, and a small wobble in position.
public class FireLight : Component
{
    public float BaseCandela { get; set; } = 40f;
    public float FlickerAmount { get; set; } = 0.35f;     // fraction of the base
    public float FlickerSpeed { get; set; } = 8f;
    public float Wobble { get; set; } = 0.03f;            // meters

    private Light? _light;
    private Vector3 _home;
    private float _seed;

    protected override void Awake()
    {
        _light = GameObject.GetComponent<Light>();
        _home = Transform.LocalPosition;
        _seed = Random.Shared.NextSingle() * 100f;        // fires next to each other do not flicker in step
    }

    protected override void Update()
    {
        if (_light is null)
            return;

        float t = Time.ElapsedTime * FlickerSpeed + _seed;
        float noise = (MathF.Sin(t) + MathF.Sin(t * 2.3f + 1.7f) * 0.5f + MathF.Sin(t * 5.1f + 4.2f) * 0.25f) / 1.75f;

        _light.Intensity = BaseCandela * (1f + noise * FlickerAmount);
        Transform.LocalPosition = _home + new Vector3(MathF.Sin(t * 1.3f), MathF.Sin(t * 1.7f), 0f) * Wobble;
    }
}
```

### A flashlight

```csharp
using Mantra.Engine;

// A spot light that the Interact action switches on and off, with a battery that runs down.
// Put it on a child of the camera, with a Light set to Spot.
public class Flashlight : Component
{
    public float FullCandela { get; set; } = 300f;
    public float BatterySeconds { get; set; } = 60f;

    public float Battery { get; set; } = 1f;     // 0 to 1, shown in the inspector while playing

    private Light? _light;
    private bool _on = true;

    protected override void Awake()
    {
        _light = GameObject.GetComponent<Light>();
        if (_light is null)
            return;

        _light.Type = LightType.Spot;
        _light.InnerAngle = 36f;     // close to the outer angle: the cookie draws the beam's edge
        _light.OuterAngle = 40f;
        _light.Range = 25f;
        _light.Cookie = BuiltinCookies.Flashlight;
        _light.Shadows = LightShadows.Soft;
        _light.SourceSize = 0.05f;   // a small bulb: crisp shadows
    }

    protected override void Update()
    {
        if (_light is null)
            return;

        if (Input.Action("Interact").WasPressedThisFrame)
            _on = !_on;

        if (_on)
            Battery = MathF.Max(0f, Battery - Time.DeltaTime / BatterySeconds);

        // Dims as the battery gets low (below 20%).
        float strength = Math.Clamp(Battery / 0.2f, 0f, 1f);
        _light.Intensity = _on ? FullCandela * strength : 0f;
    }
}
```

### Drifting cloud shadows

```csharp
using System.Numerics;
using Mantra.Engine;

// Moves a directional light sideways, so the cloud shadows of its cookie drift over the ground.
// Put it on the sun.
public class DriftingClouds : Component
{
    public float Speed { get; set; } = 3f;            // meters per second
    public float CloudSize { get; set; } = 200f;      // meters covered by one copy of the picture

    private Vector3 _home;
    private float _moved;

    protected override void Awake()
    {
        _home = Transform.LocalPosition;
        if (GameObject.GetComponent<Light>() is not { } sun)
            return;

        sun.Cookie = BuiltinCookies.Clouds;
        sun.CookieSize = CloudSize;
    }

    protected override void Update()
    {
        // The picture repeats every CloudSize meters, so starting over there does not show.
        _moved = (_moved + Speed * Time.DeltaTime) % CloudSize;
        Transform.LocalPosition = _home + Vector3.Transform(Vector3.UnitX, Transform.LocalRotation) * _moved;
    }
}
```

### Lights from code

```csharp
using System.Numerics;
using Mantra.Engine;

// Lines a corridor with point lights when the game starts, alternating two colors.
public class CorridorLights : Component
{
    public int Count { get; set; } = 8;
    public float Spacing { get; set; } = 4f;
    public float Height { get; set; } = 2.5f;
    [Color] public Vector3 ColorA { get; set; } = new(1f, 0.85f, 0.6f);
    [Color] public Vector3 ColorB { get; set; } = new(0.6f, 0.8f, 1f);

    protected override void Start()
    {
        for (int i = 0; i < Count; i++)
        {
            GameObject lamp = Scene.CreateGameObject($"Lamp {i + 1}", Transform);
            lamp.Transform.LocalPosition = new Vector3(0f, Height, i * Spacing);

            Light light = lamp.AddComponent<Light>();
            light.Type = LightType.Point;
            light.Intensity = 60f;
            light.Range = Spacing * 1.5f;
            light.Color = i % 2 == 0 ? ColorA : ColorB;
        }
    }
}
```
