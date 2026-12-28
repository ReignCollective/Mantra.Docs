# Camera

What the player sees. A Camera takes its position and direction from its GameObject's Transform and adds the lens
(projection, field of view or size, clip planes), the exposure and the screen-space effects.

A camera looks along its object's +Z axis, so an unrotated camera at `(0, 0, -3)` faces the origin. Scale on the
Transform is ignored.

To add one, right click in the Hierarchy > **Create Camera**: an object with just the Camera component.

**Which camera the game uses:** of the Cameras that are enabled, whose objects are active and that draw to the screen
(no **Target Texture**), in every open scene, the game shows the one with the highest **Priority**. When several have
the same priority, the active scene's camera wins, then the scene that was loaded first, then the first in hierarchy
order (top to bottom in the Hierarchy panel). So a level loaded on top of a menu scene can take over the view by
giving its camera a higher priority, with no script. To switch cameras from a script, change their priorities, or
enable one and disable the others (see the example below).

## Properties

### Lens

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Projection` | `CameraProjection` | `Perspective` | `Perspective`: things further away look smaller. `Orthographic`: parallel view, size does not change with distance. |
| `FieldOfViewDegrees` | `float` | `60` | Perspective only: the vertical field of view. The horizontal one follows from the aspect ratio. |
| `OrthographicSize` | `float` | `5` | Orthographic only: half the height of the view, in meters. |
| `NearClip` | `float` | `0.1` | Nothing closer than this is drawn, in meters. |
| `FarClip` | `float` | `1000` | Nothing further than this is drawn, in meters: in every direction, or straight ahead (see `FarClipShape`). |
| `FarClipShape` | `FarClipShape` | `Round` | Perspective only: `Round` ends the view `FarClip` from the camera in every direction, so the edges of the screen reach exactly as far as the middle and nothing appears or disappears as the camera turns. `Flat` ends it on a flat plane `FarClip` ahead, so the edges reach further than the middle. Sun shadows end at the light's Shadow Distance the same way. See [Round or flat far end](#round-or-flat-far-end). |
| `LodBias` | `float` | `1` | Scales how big objects with [levels of detail](level-of-detail.md) count as in this camera's view, times `Graphics.LodBias`: above 1 keeps detailed levels further away, below 1 switches sooner. Zooming in (a smaller field of view) already keeps detail. |
| `OcclusionCulling` | `bool` | `true` | Leaves out what is wholly hidden behind the terrain or other objects (a forest behind a hill, the rooms behind a wall), so it is not drawn. The picture is the same either way; only the time it takes changes. Shadows are not affected. See [Occlusion culling](occlusion-culling.md). |
| `Priority` | `int` | `0` | When several cameras are on, the game shows the one with the highest priority. |
| `TargetTexture` | `string` | `""` | A [render texture](render-textures.md) to draw into instead of the screen: a `.rtex` file, or one made in code. A camera with a target is never the game's camera. The **Make Screen** button under the camera makes a texture, a screen material and a screen in one step. |
| `ShownObjects` | `List<GameObject?>` | empty | **Show Only** in the inspector: the only objects this camera draws, each with everything under it. Empty draws everything. See [Showing only some objects](#showing-only-some-objects). |

### Exposure

Lights in Mantra use physical units, so the camera needs an exposure, like a real one. With **Exposure Mode** set to
`Auto`, the camera adapts to what it sees, like an eye: see [Auto exposure](auto-exposure.md) for how it works and
how to tune it. In the inspector these are under the **Exposure** foldout, by shorter names (**Mode**, **Min EV**,
**Brighten Speed**...), and the Auto settings show only on Auto.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Exposure` | `float` | `0` | Manual exposure as EV100. Higher is darker: about 15 for direct sunlight (~100,000 lux), 7 for a lit interior, 0 for lights of a few lux. No exposure makes a scene with no light anything but black. On Auto, where it starts and what `AutoExposureAmount` holds it toward. |
| `ExposureMode` | `ExposureMode` | `Auto` | `Manual` uses `Exposure`. `Auto` adapts to what the camera sees, starting from `Exposure`. |
| `AutoExposureMin` | `float` | `6` | Auto: the darkest scene it adapts to (EV100), the most it brightens. |
| `AutoExposureMax` | `float` | `14` | Auto: the brightest scene it adapts to (EV100), the most it darkens. |
| `AutoExposureBrightenSpeed` | `float` | `1.5` | Auto: how fast the picture brightens when the view gets darker (walking into a cave). 0 freezes it that way. |
| `AutoExposureDarkenSpeed` | `float` | `4` | Auto: how fast the picture darkens when the view gets brighter (walking out into the sun). 0 freezes it that way. |
| `AutoExposureAmount` | `float` | `1` | Auto: how far it corrects toward a normal brightness, 0 to 1. 1 always aims for middle grey, 0.5 goes half way from `Exposure`, 0 keeps `Exposure`. |
| `AutoExposureCompensation` | `float` | `0` | Auto: stops added to what it measures; positive is brighter. |
| `AutoExposureMetering` | `ExposureMetering` | `CenterWeighted` | Auto: which part of the view it looks at: `WholeView`, `CenterWeighted` or `Spot`. |
| `AutoExposureMeteringSize` | `float` | `0.5` | Auto, Center Weighted and Spot: the size of the middle area, as a share of the view's height. |
| `AutoExposureIgnoreDarkest` | `float` | `0.4` | Auto: the share of the darkest pixels left out. *Advanced.* |
| `AutoExposureIgnoreBrightest` | `float` | `0.05` | Auto: the share of the brightest pixels left out. *Advanced.* |
| `CurrentExposure` | `float` | | Read only: the exposure (EV100) the camera's last frame was drawn with. `Exposure` on Manual. |
| `TargetExposure` | `float` | | Read only: where auto exposure is heading, measured from the last frame. `Exposure` on Manual. |

Scenes saved before Brighten Speed, Darken Speed, Amount and Metering existed keep working as they did: their one
Speed becomes both speeds, Amount is 1 and Metering is Whole View.
Scenes saved before Mode existed stay on Manual. Cameras in saved scenes keep the values they were saved with; only
new cameras get the defaults above.
The defaults are tuned for real-world light, like a new [Light](light.md)'s: Min EV 6 keeps rooms darker than a
dim lamp-lit lounge dark, and Max EV 14 leaves a clear sky above a noon sun a little over-exposed but still blue.
A new scene starts in that daylight: a 100,000 lux sun, the built-in sky lighting the shade, and a Main Camera on
these defaults, 5 m back from a 1 m cube that rests on a 50 x 50 m floor (both in the
[Default Material](mesh-renderer.md#default-material); the floor has a Box Collider and its top at Y 0).

### Lighting

Whose light is in the camera's picture. The rows after the first show, and count, only with **Light From** set to
**Own**: see [Light of its own](#light-of-its-own).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Lighting` | `CameraLighting` | `Scene` | **Light From** in the inspector. `Scene`: lit like everything else, by the scene's lights, sky, baked light, fog and rain. `Own`: lit only by the lights whose [Only For Camera](light.md#lights-for-one-camera) is this camera, and by the settings below. |
| `AmbientSource` | `AmbientSource` | `None` | Where its ambient light comes from: `None`, `Color`, `Gradient` or `Sky`. |
| `AmbientColor` | `Vector3` (color) | `(0, 0, 0)` | With `Color`: the ambient light, linear RGB. |
| `AmbientSkyColor`, `AmbientEquatorColor`, `AmbientGroundColor` | `Vector3` (color) | `(0, 0, 0)` | With `Gradient`: the ambient light from above, from the sides and from below. |
| `AmbientIntensity` | `float` | `1` | Multiplies the ambient light. Never negative. |
| `ReflectionSource` | `ReflectionSource` | `None` | What smooth surfaces reflect besides the lights: `None`, or `Sky`. Bare metal looks almost black with nothing to reflect. |
| `ReflectionIntensity` | `float` | `1` | With `Sky`: multiplies the reflections. Never negative. |
| `Sky` | `string` | the built-in sky | The sky picture (`.hdr`, or a built-in sky) that ambient light and reflections use when they are set to `Sky`. It is never seen itself. |
| `SkyIntensity` | `float` | `1` | Multiplies the sky. Never negative. |
| `SkyRotation` | `float` | `0` | Turns the sky around the vertical axis, in degrees. |

### Effects

In the inspector these are under the **Effects** foldout, with ambient occlusion and contact shadows in the
**Advanced** foldout inside it; their sizes show only while they are on. None of these ever adds light: a scene that is absolutely dark stays black with every
effect on. Anti-aliasing and [render scale](../scripting/graphics.md#render-scale)
(the size the game is drawn at, 50% to 200%) are not camera properties: they are settings for the whole game, in
**Settings > Graphics** (see [Graphics settings](../scripting/graphics.md)).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AmbientOcclusion` | `bool` | `true` | Darkens ambient light in creases and corners (GTAO). Never direct light. *Advanced.* |
| `AmbientOcclusionRadius` | `float` | `0.6` | How far, in meters, it looks for what blocks ambient light. *Advanced.* |
| `AmbientOcclusionIntensity` | `float` | `1` | 0 none, 1 as measured, above 1 darker. *Advanced.* |
| `ContactShadows` | `bool` | `true` | Small sharp shadows where things touch, for every shadow-casting light. *Advanced.* |
| `ContactShadowLength` | `float` | `0.25` | How far contact shadows reach, in meters. *Advanced.* |
| `Reflections` | `ReflectionMethod` | `Hybrid` | How smooth surfaces find what they reflect: `ProbesAndSky`, `ScreenSpace`, `Hybrid` (screen space on mirror-smooth surfaces, then rays where it finds nothing; rays only on glossy ones) or `RayTraced`. Capped for the whole game by `Graphics.Reflections`. See [Reflections](reflections.md). |
| `Bloom` | `bool` | `true` | Bright light glows. It spreads light, never adds any. |
| `BloomIntensity` | `float` | `0.04` | How much of the image's light goes into the glow (0 to 1). |
| `Dithering` | `bool` | `true` | Hides banding in dark gradients. Never touches black pixels. |
| `InkOutlines` | `bool` | `false` | Ink lines along outlines and creases, for a comic book or toon look. Its settings (`InkWidth`, `InkColor`, `InkBoldWidth`, `InkCreases`, `InkCreaseAngle`, `InkDepthSensitivity`, `InkFadeStart`, `InkFadeEnd`) show while it is on. See [Ink outlines](ink-outlines.md). |

## Methods

| Method | Description |
| --- | --- |
| `GetView()` | The camera's current world position, rotation, lens, exposure and effects as a `CameraView`, the value the renderer draws from. |
| `GetEffects()` | Just the effect settings, as a `CameraEffects` record. |
| `ScreenPointToRay(Vector2 screenPoint)` | The ray from the camera through a point on the game's screen, in pixels from the top-left. Pass `Input.MousePosition` to find what the mouse is over. |
| `WorldToScreenPoint(Vector3 worldPoint)` | Where a world point shows on the screen, in the same pixels, or `null` when it is behind the camera. For name tags and markers. |
| `ScreenToWorldPoint(Vector2 screenPoint, float z = 0)` | The world point under a point on the screen (pixels from the top-left), on the flat plane at depth `z`. With an orthographic 2D camera, `ScreenToWorldPoint(Input.MousePosition)` is the mouse's position in the world. |
| `SpriteAtScreenPoint(Vector2 screenPoint, Func<SpriteRenderer, bool>? accept = null)` | The [sprite](sprite-renderer.md#clicking-sprites) drawn on top under a point on the screen, or `null`. `accept` skips sprites (the ray goes on through them). |
| `ViewportPointToRay(Vector2 viewportPoint)` | The ray through a point given as a fraction of the screen: `(0.5, 0.5)` is the middle. |
| `ResetExposure()` | Auto exposure jumps straight to what it measures at the next frame instead of easing there: call it after a teleport or a cut. Switching the game to another camera does this by itself. |
| `HideObject(GameObject gameObject)` | This camera stops drawing the object and everything under it, while its shadows and reflections stay. See [Hiding objects from one camera](#hiding-objects-from-one-camera). |
| `UnhideObject(GameObject gameObject)` | Draws an object hidden with `HideObject` again. `false` when it was not hidden. |
| `UnhideAllObjects()` | Draws every hidden object again. |
| `HiddenObjects` | The objects this camera doesn't draw (read only). |
| `ShowOnly(params GameObject[] objects)` | This camera draws these objects, with everything under them, and nothing else. It replaces `ShownObjects`. With no objects it draws nothing. See [Showing only some objects](#showing-only-some-objects). |
| `ShowEverything()` | Draws the whole scene again after `ShowOnly`. |
| `ShowsOnlySome` | Whether the camera draws only some objects (read only). |

## Round or flat far end

A camera's view is a pyramid that widens away from it. Where it ends decides how far you see at the edges of the
screen compared to the middle:

- **Round** (the default): the view ends on a sphere `FarClip` from the camera. Everything closer than that is drawn,
  wherever it is on screen, and nothing further is. Turning the camera never makes something appear or disappear,
  and on flat ground the far end shows as a gentle arc.
- **Flat**: the view ends on a flat plane `FarClip` ahead. Things off to the sides can be further away than that and
  still be drawn: at a 60 degree field of view on a 16:9 screen, about 1.4 times `FarClip` at the left and right
  edges and 1.5 times in the corners. Turn toward something at the edge and it can disappear.

The middle of the screen reaches `FarClip` either way, so switching a camera to Round only shortens what it sees
at the edges. To see as far at the edges as before, raise `FarClip`.

The sun's shadows follow the camera's shape: with Round they end at the light's
[Shadow Distance](light.md) from the camera in every direction, with Flat at that depth straight ahead.

Cameras in scenes saved before this setting existed are Round. An orthographic camera always ends flat. The Scene
view's camera is Round. Round costs next to nothing: objects wholly past the far end are left out before they are
drawn, and only the few that cross it are drawn with a cut.

## Hiding objects from one camera

`HideObject` leaves an object, and everything under it, out of one camera's picture and nothing else. It still
casts its shadows, it still shows in ray-traced reflections and in water's planar reflections, and every other
camera still draws it. The usual use is a first-person player: their camera sits inside their own head, so it hides
the head, and looking down shows the rest of the body, while the shadow on the ground and the player in a mirror
keep their head.

- Hide the head **bone** of a character's skeleton (for the [Mannequin](mannequin.md), the bone called
  `Head`). The body is usually one skinned mesh, so it is still drawn, with the parts the head bone moves shrunk away
  to nothing, as if the head had been scaled to zero. A hat, hair or helmet placed under the head bone goes too.
- Hide an ordinary object (a hat on its own, a weapon model) and its mesh renderers are not drawn by that camera.
- Each machine decides for itself: in a networked game the player's own camera hides their head while everyone else
  sees it.
- The list is not saved with the scene: a script fills it at run time. Hiding an object twice does nothing.
- Screen-space effects can only use what the camera drew, so the hidden parts leave no ambient occlusion or contact
  shadows, and no screen-space reflection. Ray-traced and planar reflections show them.

## Showing only some objects

`ShowOnly` makes a camera draw the objects you give it, each with everything under it, and nothing else. The rest of the
scene is not in its picture and costs it nothing, however big the world is. In the inspector, the same list is the
camera's **Show Only**.

The usual use is a live picture of a character or an item in the UI: give the camera a
[render texture](render-textures.md) with a **Transparent** background, and show that in an Image. The camera can film
the real character, where they stand in the world, wearing what they wear. No copy of them hidden away somewhere is
needed. The example [A live portrait of the player](#a-live-portrait-of-the-player) does this.

- Objects put under a shown one later (a hat, a held item) are drawn too, and ones taken out from under it are not.
- The rest of the scene casts no shadow on the shown objects, isn't reflected in them and doesn't stand in front of
  them, since this camera draws as if it weren't there. Its lights still light them, unless the camera has
  [light of its own](#light-of-its-own).
- Other cameras, and the Scene view, draw everything as before.
- Terrain, water, decals, particles, sprites, World canvases and mesh texts are drawn only when they are, or are under, a shown object.
- When every shown object is destroyed, the camera draws nothing. It doesn't go back to the whole scene until
  `ShowEverything()`. Empty slots in the list don't count.
- `HideObject` still works: it hides parts of what is shown.
- The list is saved with the scene.

## Light of its own

With **Light From** set to **Own**, nothing of the scene's light is in the camera's picture: no sun, lamps, sky, baked
light, fog or rain. The picture looks the same at noon, at midnight and in a cellar. It is lit by:

- the lights whose **Only For Camera** is this camera, which light nothing in the world
  (see [Lights for one camera](light.md#lights-for-one-camera)),
- the camera's own ambient light and reflections, set under **Lighting**,
- glowing materials, as always.

With none of these the picture is black. Where the camera sees nothing it is black too, or what its render texture's
**Background** says. The scene's shading style (such as toon shading) still applies, so a character looks like
themselves.

Set the camera's **Exposure** to suit its lights, on **Manual** so that the brightness never changes. At EV100 0, a lamp of
about 20 to 30 cd two or three meters away is bright.

The built-in [test scene](../tools/test-scenes.md) `portrait` (**Debug > New Portrait Test**) shows all of this: a
character in a yard, and a picture of them in the UI with three lamps of its own.

## Notes

- Changing any property while playing takes effect on the next frame.
- A [Motion Path](motion-path.md) can fly a camera along a path and animate its field of view.
- The screen is the game's window (the Game view in the Editor): `Display.WindowWidth` x `Display.WindowHeight`
  pixels, also `Display.WindowSize`. `Input.MousePosition` is in the same pixels, with (0, 0) at the top-left.

## Examples

### Zooming with the mouse wheel

```csharp
using Mantra.Engine;

// Scroll to zoom: narrows or widens the field of view, or the orthographic size, within limits.
public class ScrollZoom : Component
{
    public float MinFieldOfView { get; set; } = 20f;
    public float MaxFieldOfView { get; set; } = 80f;
    public float DegreesPerStep { get; set; } = 5f;
    public float MinOrthographicSize { get; set; } = 1f;
    public float MaxOrthographicSize { get; set; } = 20f;

    private Camera? _camera;

    protected override void Awake() => _camera = GameObject.GetComponent<Camera>();

    protected override void Update()
    {
        float steps = Input.MouseScroll.Y;
        if (_camera is null || steps == 0f)
            return;

        if (_camera.Projection == CameraProjection.Perspective)
        {
            _camera.FieldOfViewDegrees = Math.Clamp(_camera.FieldOfViewDegrees - steps * DegreesPerStep,
                MinFieldOfView, MaxFieldOfView);
        }
        else
        {
            _camera.OrthographicSize = Math.Clamp(_camera.OrthographicSize * MathF.Pow(0.9f, steps),
                MinOrthographicSize, MaxOrthographicSize);
        }
    }
}
```

### Switching between cameras

```csharp
using Mantra.Engine;

// Cycles through a list of cameras with the Interact action: exactly one is enabled at a time.
// Put it anywhere, and pick the cameras in the inspector.
public class CameraSwitcher : Component
{
    public Camera? First { get; set; }
    public Camera? Second { get; set; }
    public Camera? Third { get; set; }

    private int _current;

    protected override void Start() => Show(0);

    protected override void Update()
    {
        if (Input.Action("Interact").WasPressedThisFrame)
            Show((_current + 1) % 3);
    }

    private void Show(int index)
    {
        Camera?[] cameras = [First, Second, Third];
        if (cameras[index] is null)
            index = 0;

        _current = index;
        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] is { } camera)
                camera.Enabled = i == index;
        }
    }
}
```

The inspector does not edit lists yet, so the cameras are three separate slots here.

### Screen shake

```csharp
using System.Numerics;
using Mantra.Engine;

// Shakes the camera for a moment when Shake() is called (from an explosion script, say).
// Put it on the camera. It shakes around wherever other scripts put the camera this frame.
public class CameraShake : Component
{
    public float Strength { get; set; } = 0.15f;      // meters at the start of a shake
    public float Duration { get; set; } = 0.4f;

    private float _timeLeft;
    private Vector3 _applied;
    private readonly Random _random = new();

    public void Shake() => _timeLeft = Duration;

    protected override void Update()
    {
        // Debug: Fire shakes it.
        if (Input.Action("Fire").WasPressedThisFrame)
            Shake();
    }

    protected override void LateUpdate()
    {
        // Undo last frame's offset, then add this frame's.
        Transform.LocalPosition -= _applied;
        _applied = Vector3.Zero;

        if (_timeLeft <= 0f)
            return;

        _timeLeft -= Time.DeltaTime;
        float amount = Strength * MathF.Max(0f, _timeLeft / Duration);   // fades out
        _applied = new Vector3(_random.NextSingle() - 0.5f, _random.NextSingle() - 0.5f, 0f) * 2f * amount;
        Transform.LocalPosition += _applied;
    }
}
```

### Exposure for day and night

```csharp
using Mantra.Engine;

// Lets the camera adapt to light automatically, and Interact toggles back to a fixed exposure for comparison.
public class ExposureToggle : Component
{
    public float ManualExposure { get; set; } = 12f;   // EV100: a bright overcast day

    private Camera? _camera;

    protected override void Awake()
    {
        _camera = GameObject.GetComponent<Camera>();
        if (_camera is null)
            return;

        _camera.Exposure = ManualExposure;   // Auto starts from here, and Amount holds it toward this
        _camera.ExposureMode = ExposureMode.Auto;
        _camera.AutoExposureBrightenSpeed = 0.5f;   // slow into the dark
        _camera.AutoExposureDarkenSpeed = 2f;       // quicker into the light
    }

    protected override void Update()
    {
        if (_camera is not null && Input.Action("Interact").WasPressedThisFrame)
        {
            _camera.ExposureMode = _camera.ExposureMode == ExposureMode.Auto ? ExposureMode.Manual : ExposureMode.Auto;
        }
    }
}
```

### First person: hiding your own head

```csharp
using Mantra.Engine;

// On the player. In first person the player's camera skips their head (the head bone and what is under it), so
// looking down shows their body; its shadow and reflections keep the head, and other cameras see it whole.
public class HideOwnHead : Component
{
    public Camera? Camera { get; set; }
    public GameObject? Head { get; set; }   // the head bone of the body's skeleton
    public bool FirstPerson { get; set; } = true;

    protected override void LateUpdate()
    {
        if (Camera is null || Head is null)
            return;

        bool hidden = Camera.HiddenObjects.Contains(Head);
        if (FirstPerson && !hidden)
            Camera.HideObject(Head);
        else if (!FirstPerson && hidden)
            Camera.UnhideObject(Head);
    }
}
```

### A live portrait of the player

```csharp
using System.Numerics;
using Mantra.Engine;

// On a UI Image, such as in an inventory screen: shows the character live, on their own, in a studio light that the
// world doesn't see. The camera hangs in front of the character and follows them wherever they go.
public class CharacterPortrait : Component
{
    public GameObject? Character;
    public Vector3 CameraOffset = new(0f, 1.1f, 4f);   // from the character: in front of them, at chest height

    private RenderTexture? _picture;
    private GameObject? _studio;

    protected override void Start()
    {
        if (Character is null || GameObject.GetComponent<Image>() is not { } image)
            return;

        _picture = new RenderTexture(512, 768) { Name = "Portrait", Background = RenderBackground.Transparent };
        image.Texture = _picture;
        image.PreserveAspect = true;

        _studio = Scene.CreateGameObject("Portrait Studio");
        GameObject eye = Scene.CreateGameObject("Portrait Camera", _studio.Transform);
        eye.Transform.LocalPosition = CameraOffset;
        eye.Transform.LocalEulerAngles = new Vector3(0f, 180f, 0f);   // looking back at them

        Camera camera = eye.AddComponent<Camera>();
        camera.TargetTexture = _picture;
        camera.FieldOfViewDegrees = 30f;
        camera.ExposureMode = ExposureMode.Manual;
        camera.Exposure = 0f;
        camera.Reflections = ReflectionMethod.ProbesAndSky;

        camera.ShowOnly(Character);
        camera.Lighting = CameraLighting.Own;
        camera.AmbientSource = AmbientSource.Color;
        camera.AmbientColor = new Vector3(0.06f, 0.07f, 0.09f);

        AddLamp(camera, new Vector3(1.6f, 2.4f, 2.6f), 24f);    // the main one, from the front
        AddLamp(camera, new Vector3(-1.5f, 2.6f, -2f), 28f);    // one from behind, for a bright edge
    }

    private void AddLamp(Camera camera, Vector3 position, float candela)
    {
        GameObject lamp = Scene.CreateGameObject("Portrait Lamp", _studio!.Transform);
        lamp.Transform.LocalPosition = position;
        Light light = lamp.AddComponent<Light>();
        light.Type = LightType.Point;
        light.Intensity = candela;
        light.OnlyForCamera = camera;
    }

    protected override void LateUpdate()
    {
        if (_studio is null || Character is null)
            return;

        _studio.Transform.Position = Character.Transform.Position;
        _studio.Transform.Rotation = Character.Transform.Rotation;
    }

    protected override void OnDestroy()
    {
        _picture?.Dispose();
        _studio?.Destroy();
    }
}
```

While the inventory is closed nothing shows the texture, so the camera doesn't draw and costs nothing.

### Clicking on things in the world

```csharp
using System.Numerics;
using Mantra.Engine;

// Left click: whatever is under the mouse gets a little hop. Needs colliders on the objects to click.
public class ClickToHop : Component
{
    public Camera? Camera { get; set; }

    protected override void Update()
    {
        if (Camera is null || !Input.WasMouseButtonPressed(MouseButton.Left))
            return;

        Ray ray = Camera.ScreenPointToRay(Input.MousePosition);
        if (Scene.Physics.Raycast(ray.Origin, ray.Direction, out RaycastHit hit, 100f))
        {
            Transform target = hit.Collider.Transform;
            Vector3 start = target.Position;
            Tween.Move(target, start + Vector3.UnitY * 0.5f, 0.15f, Ease.OutQuad)
                .Then(Tween.Move(target, start, 0.3f, Ease.OutBounce));
        }
    }
}
```
