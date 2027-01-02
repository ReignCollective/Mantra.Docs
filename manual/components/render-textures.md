# Render textures

A render texture is a texture a camera draws into. Put it on a material and the camera's picture shows on any object,
live: a TV, a wall of security monitors, a rear-view mirror, a window into another place. A UI Image shows one too:
a character portrait, a spinning item in an inventory, a minimap, a picture-in-picture camera. And a UI canvas can draw
into one, so a menu shows, and is clicked, on a computer screen in the level.

The quickest way to make one: select a Camera and press **Make Screen** in its section of the Properties panel. Mantra
makes a render texture called "*Camera* Feed.rtex" and a material called "*Camera* Screen.mat" (the
[Emissive Screen](materials.md#presets) preset showing the feed) in the Assets panel's current folder, and points the
camera at the texture. If other objects with a Mesh Renderer are selected too, they get the screen material;
otherwise a new screen (a thin box, 16:9) appears beside the camera. One undo step takes it all back.

To do the same by hand:

1. In the Assets panel, right click > **Create > Render Texture**. This makes a `.rtex` file.
2. On the Camera that should film, set **Target Texture** to it.
3. In a material, pick it in the **Base Map** or **Emissive Map** slot (render textures are listed with the images).

A camera with a target texture draws only into it, never to the screen, and the game never picks it as its main
camera, whatever its **Priority**. One camera draws into one texture; when two cameras name the same texture, the
first one draws and the Console says so.

## Settings

Select a `.rtex` file in the Assets panel to edit it in the Properties panel. Changes are saved to the file and show at
once in every view; Edit > Undo takes them back. The line under the fields gives the size it draws at and the memory it
takes.

| Setting | Default | What it does |
| --- | --- | --- |
| **Width**, **Height** | 1024, 1024 | The picture's size in pixels, 1 to 8192. Match the screen's shape (a 16:9 screen wants 1024 x 576) or the picture stretches. |
| **Match Screen** | off | Use the game window's size instead (times **Screen Scale**), following it when the window changes. For a texture that covers the screen. |
| **Screen Scale** | 1 | With Match Screen: the share of the window's size, 0.1 to 1. 0.5 is half as wide and half as tall, a quarter of the pixels. |
| **Kind** | Color | **Color**: a finished picture, made with its own camera's exposure, bloom and effects, 8 bits per channel. What TVs, monitors and minimaps show. **HDR**: light, not yet finished (16-bit floats, twice the memory): windows, portals and mirror-like surfaces that must be exactly as bright as what is around them. See [Color or HDR](#color-or-hdr). |
| **Background** | Camera | What shows where the camera sees nothing: **Camera** draws the scene's sky or background color, **Solid Color** draws **Background Color**, **Transparent** leaves those pixels see-through (alpha 0): glass, particles and soft edges over them stay as see-through as they look, and anything solid stays solid. For a 3D object over the UI. |
| **Background Color** | black | With Solid Color: the color, linear RGB. |
| **Anti-aliasing** | Game Setting | How edges are smoothed: the game's own setting (TAA becomes SMAA here, because TAA's history would smear a picture seen through another camera), **Off**, **FXAA** or **MSAA 4x**. |
| **Mipmaps** | on | Make smaller copies after each render, so the picture stays smooth on a far or tilted screen. Turn off for a texture only ever seen up close, to save a little time. |
| **Wrap**, **Filter** | Clamp, Smooth | As for [any texture](materials.md#texture-settings). Clamp stops the picture from repeating at the edges. |
| **Update** | Every Frame | When the camera draws: **Every Frame**, **Every N Frames** (one frame in **Every N Frames**, 2 to 600: a cheaper feed for something that need not move smoothly), or **When Asked** (only when a script calls `Render()`: photos, portraits, a map redrawn when it changes). |
| **Only When Seen** | on | Skip drawing on frames where nothing on screen shows the texture. Twenty monitors then cost nothing while none of them is in view. See [Only When Seen](#only-when-seen). |
| **Update In Edit Mode** | on | Draw while editing too, so screens show their feeds while you build the level. Off: the texture only draws in Play mode. |

## Color or HDR

A **Color** texture holds a finished picture: its camera's exposure, bloom and tonemapping are already applied, exactly
as that camera would show on screen. Shown on an [Emissive Screen](materials.md#presets) material, it glows like a real
screen, and the camera looking at the screen adds its own exposure on top, so a TV looks dim in sunlight and bright in
a dark room. That is what a TV, a monitor or a minimap should do.

An **HDR** texture holds the light the camera sees, before any of that. A material showing it (an Unlit material, or
the Emissive Map) gives back that light as it was, so the camera looking at it applies its exposure once, the same as
to everything around it. The camera that films ignores its own exposure. Use it for windows into other places,
portals, and screens that should look like an opening rather than a display.

## Using render textures in materials

- **Base Map** on an **Unlit** material: the picture as it is, with no shading. With **Ignore Exposure** on, it shows
  the same in every light: for a minimap in the world.
- **Emissive Map** (the Emissive Screen preset): a glossy black panel whose picture is its glow. It reflects the room
  and adds light to bloom like a real screen. Raise **Intensity** for scenes lit with real-world brightness.
- **Base Map** on a lit material: the picture as paint, shaded by the scene's lights. A poster, a painting that
  changes.

Tiling, Offset, Wrap and Filter work as for any texture, so one feed can be cropped or mirrored per material
(a negative Tiling mirrors it).

A screen is usually a thin box ([Make Screen](#render-textures) makes one): every face of the built-in Cube shows the
picture the right way up, seen from outside.

## In the UI

A UI [Image](ui.md#image)'s **Texture** takes a render texture like any picture (they are listed with the images), and
shows it live. Two items in the Hierarchy's right click > **Create UI** menu set one up:

- **Render Texture View**: an Image 320 x 180 showing a new 640 x 360 render texture (made in the Assets panel's
  current folder), keeping its shape. Set any camera's **Target Texture** to that file and it shows there: a
  rear-view mirror, a minimap, a second player's view.
- **3D Preview**: a 3D object shown in the UI with nothing around it, for a character or an item in a menu. It makes a
  512 x 512 render texture with a **Transparent** background, a small stage far below the scene (a cube as the
  subject, a camera and a point light), and a 300 x 300 Image showing it in the selected canvas (or the scene's first
  one, or a new one). The camera [shows only](camera.md#showing-only-some-objects) the stage and has
  [light of its own](camera.md#light-of-its-own), so the scene's time of day and weather don't change the picture. Swap the cube for your model, and spin it in a script.
  One undo step takes it all back.

Use a **Color** render texture in the UI. The UI is drawn after the picture is finished, so an HDR texture would show
its raw light values, too bright or too dark.

To show an object that is already in the scene, such as the player's own character, no stage is needed: put the
object in the camera's **Show Only** list, and the camera draws it where it stands, without the world around it. See
[Showing only some objects](camera.md#showing-only-some-objects).

An Image showing a render texture counts as seeing it for [Only When Seen](#only-when-seen), so a preview in a hidden
menu costs nothing.

## UI on a screen

A canvas whose **Render Mode** is **Texture** draws into its **Target Texture** instead of the game's screen, laid out
as a screen of the texture's size (a [Canvas Scaler](ui.md#canvas-scaler) scales it with the texture). Any material
showing the texture shows the UI: an in-game computer, an arcade cabinet, a phone in the player's hand, a curved
control panel that a flat World canvas couldn't follow.

Right click in the Hierarchy > **Create UI** > **Canvas on a Screen** sets one up: a 960 x 540 render texture, a 16:9
screen (a thin box with a Box Collider and an Emissive Screen material showing the texture), and a Texture canvas with
a dark background and a button. Select the canvas to add UI to it as usual; the screen shows changes at once, in Edit
mode too.

- **Clicking.** While the game plays, the pointer works on the screen like on any canvas: buttons, sliders, dragging,
  text fields. The game camera's ray through the pointer must hit a collider whose object shows the texture (in its
  material's Base Map or Emissive Map); the mesh's texture coordinate there (with the material's Tiling and Offset)
  says where on the canvas. So the screen needs a collider, and things in front of it block the pointer, as they
  would block a real finger. Screen canvases on top still come first.
- **Cost.** The UI is drawn into the texture only when something in it changed (or a script calls `Render()`): a
  screen whose UI stands still costs nothing per frame. One with an Image [painted by a shader](ui-image-shaders.md) is
  drawn at every update. **Update**, **Every N Frames** and **Only When Seen** apply
  as for cameras.
- **With a camera.** When a camera also draws into the texture, the canvas draws over its picture: a security feed
  with its time stamp, a viewfinder with its frame.
- One canvas draws into one texture; when two canvases name the same one, the first draws and the Console says so.
- Use a **Color** render texture: the UI is in screen colors.

## Windows and portals: UV Source Screen

A material's **UV Source** (in its Surface section) sets where it reads its maps. **Mesh** (the default) uses the
mesh's own texture coordinates. **Screen** uses where each pixel is on screen: the top-left of the view reads the
top-left of the texture, the bottom-right the bottom-right, whatever the mesh's shape and wherever it is.

That is what a portal needs. Give the far camera an **HDR** render texture with **Match Screen** on, keep that camera
where the player's camera would be if it stood at the other end (the example [A portal](#a-portal) does this), and
show the texture on the portal's surface with an **Unlit** material using UV Source Screen. Each pixel of the portal
then shows exactly what lies behind it at the other end, lined up with the view, at any angle. Tiling and Offset still
apply on top.

## Only When Seen

With Only When Seen on (the default), a render texture is drawn on a frame only when something on screen showed it the
frame before: an object using a material with the texture was drawn in view. So a camera filming a corridor costs
nothing until the player looks at its monitor, and then the monitor shows the live picture again from the next frame.

- A texture shown only on another render texture's picture (a monitor filmed by another camera) counts as seen while
  that one is seen.
- Cameras that only film each other's screens, with nobody watching any of them, stop after a few frames.
- A camera filming its own screen shows the previous frame's picture inside it, a hall of mirrors. Each texture keeps
  two pictures, so this is always safe.
- `Render()` draws on the next frame whether or not the texture is seen.
- Turn Only When Seen off for a texture the game uses in a way Mantra cannot see, so that it always draws.

The first frame a camera targets a texture, it always draws, so a screen never shows white once it has been on screen.
Until then, and after the texture is disposed, materials show white.

## Scripting

Make a render texture in code with `new RenderTexture(width, height)` and give it to a camera's `TargetTexture` and a
material's texture slot. A `RenderTexture` is a `Texture`, so it goes anywhere a texture reference does:

<!-- fragment -->
```csharp
var feed = new RenderTexture(512, 288) { Name = "Lobby Feed" };
lobbyCamera.TargetTexture = feed;
monitor.OwnMaterial().EmissiveTexture = feed;
```

| Member | Description |
| --- | --- |
| `new RenderTexture(int width = 1024, int height = 1024)` | A new render texture. One made while the game plays is let go at Stop. |
| `RenderTextures.Load(string path)` | The render texture a project file names (`"Screens/Lobby.rtex"` or an asset ID). Every camera and material naming the file shares this object, so changing it in code changes it for all of them, until Stop (which reads the file again). |
| `RenderTextures.Find(string reference)` | The render texture a reference names (a `.rtex` file, or one made in code that is not disposed), or `null`. |
| `RenderTextures.IsMadeByScript(string reference)` | True when the reference names one made in code (it is not saved with a scene). |
| `Width`, `Height`, `CurrentSize` | The size set, and the size it draws at now (the window's share with `MatchScreen`). |
| `Resize(int width, int height)` | A new size, 1 to 8192 each way. What it showed is lost until the next render. |
| `Kind`, `Background`, `BackgroundColor`, `AntiAliasing`, `Mipmaps`, `Wrap`, `Filter` | As in the inspector. |
| `MatchScreen`, `ScreenScale` | As in the inspector. |
| `Update`, `UpdateInterval`, `OnlyWhenSeen`, `UpdateInEditMode` | As in the inspector (`RenderUpdate.EveryFrame`, `EveryNFrames`, `WhenAsked`). |
| `Render()` | Draw on the next frame, whatever `Update` and `OnlyWhenSeen` say. |
| `ReadPixelsAsync()` | The picture, read back after the next frame it has one: a `Task<TexturePixels>` to `await`. See [Reading the pixels](#reading-the-pixels). |
| `Dispose()`, `IsDisposed` | Let it go now: its images are freed and materials showing it show white. |
| `Save(string path)` | Write its settings to a `.rtex` file. |
| `Camera.TargetTexture` | The render texture the camera draws into: a `.rtex` path or asset ID, or a render texture made in code. `""` (the default) draws to the screen. |
| `Camera.HasTargetTexture` | True when the camera draws into a render texture. |
| `Canvas.TargetTexture` | With `Canvas.RenderMode = CanvasRenderMode.Texture`: the render texture the canvas draws into. |
| `RaycastHit.TextureCoord` | The texture coordinate of the hit mesh there (see [Physics](../scripting/physics.md#raycasts-and-other-queries)). |

## Reading the pixels

`ReadPixelsAsync()` copies the picture back from the GPU at the end of the next frame the texture has one, for a photo
mode, a save slot's thumbnail, or a test of what a camera sees. Call `Render()` first for a fresh picture, and `await`
the result (waiting on it would stop the frame it needs):

<!-- fragment -->
```csharp
snapshot.Render();
TexturePixels pixels = await snapshot.ReadPixelsAsync();
pixels.SavePng(Path.Combine(Application.UserDataFolder, "Photos", "photo.png"));
```

| `TexturePixels` member | Description |
| --- | --- |
| `Width`, `Height` | The picture's size in pixels. |
| `Rgba` | Four bytes per pixel (red, green, blue, alpha), rows from the top, colors as shown on screen. An HDR texture's light is clamped to 0 to 1 first. |
| `GetPixel(x, y)` | One pixel, from the top-left, as `(R, G, B, A)` bytes. |
| `ToPng()`, `SavePng(path)` | The picture as a PNG file's bytes, or written to a file (folders made as needed). |

The task fails with `ObjectDisposedException` if the texture is disposed first. A read costs a copy and a short wait
on the GPU: fine for a photo, too much to do every frame.

## What it costs

Each render texture that draws is one more full view of the scene: its own culling, lighting and effects, at its own
size, drawn just before the main view in one more trip to the GPU. A 512 x 288 feed has a sixth of the pixels of a
1280 x 720 screen, but each view also has a fixed cost (collecting what it sees, lighting clusters, its picture's
smaller copies), so ten small feeds cost more than one big view. Sun shadows cost a feed almost nothing: their cascades
are kept from frame to frame and redrawn only when they need to be. To keep it cheap:

- Leave **Only When Seen** on. It is the biggest saving: screens out of view cost nothing.
- Use the smallest size that looks right. A screen a few hundred pixels tall on the player's screen needs no more.
- Use **Every N Frames** for feeds that need not be smooth (security cameras at 2 to 4 frames). Feeds updating every
  N frames take turns, so four security cameras at Every 4 Frames draw one per frame, not all four on the same one.
- Turn off effects the feed doesn't need on its camera (Ambient Occlusion, Contact Shadows, Bloom), and use
  **Anti-aliasing Off** or **FXAA**. A feed camera with ray-traced reflections builds its own ray scene each time it
  draws: **Screen Space** or **Probes** reflections skip that.
- When the picture is of a few objects, list them in the camera's
  [Show Only](camera.md#showing-only-some-objects): the rest of the scene then costs it nothing.

In the Profiler, `Render.RenderTextures` is the CPU time spent drawing them and `GPU.RenderTextures` their GPU time
(every feed's view, picture and smaller copies; it counts in GPU busy), and the counters
`Render.RenderTexturesDrawn` and `Render.RenderTexturesSkipped` say how many drew and how many Only When Seen skipped
each frame. The built-in test scene `rendertextures` (Debug menu, or `--profile-scene rendertextures`) has a wall of
monitors, an HDR window and a camera filming its own screen; its settings `monitors`, `size`, `on` and `seen` compare
the costs.

In the Editor, the Scene view and the Game view each draw their own copy of every render texture they show, while
both are on screen at once (a view in a hidden tab draws nothing). A game draws one.

## Not yet

- Clicking the UI on a screen works in the game, not yet in the editor's Scene view: select a Texture canvas's objects
  in the Hierarchy to edit them.
- Clicks on a screen showing a camera's picture can't reach a UI on the far side of that camera.

## Examples

### A security camera that films every fourth frame

```csharp
using Mantra.Engine;

// On the security camera's object: makes its feed in code and shows it on the monitor object named in the inspector.
public class SecurityCamera : Component
{
    public GameObject? Monitor;

    private RenderTexture? _feed;

    protected override void Start()
    {
        _feed = new RenderTexture(512, 288)
        {
            Name = "Security Feed",
            Update = RenderUpdate.EveryNFrames,
            UpdateInterval = 4,
            AntiAliasing = RenderTextureAntiAliasing.Off,
        };

        Camera camera = GameObject.GetComponent<Camera>()!;
        camera.AmbientOcclusion = false;
        camera.Bloom = false;
        camera.TargetTexture = _feed;

        if (Monitor?.GetComponent<MeshRenderer>() is { } screen)
        {
            Material material = screen.OwnMaterial();
            MaterialPresets.Apply(MaterialPresets.EmissiveScreen, material);
            material.EmissiveTexture = _feed;
        }
    }

    protected override void OnDestroy() => _feed?.Dispose();
}
```

### Take a photo when a key is pressed

```csharp
using Mantra.Engine;

// On a camera with Target Texture set to "Photos/Snapshot.rtex", whose Update is When Asked: a picture frame using
// the texture keeps the last photo until the next one.
public class PhotoCamera : Component
{
    protected override void Update()
    {
        if (Input.WasKeyPressed(KeyCode.P))
        {
            RenderTextures.Load("Photos/Snapshot.rtex").Render();
            Debug.Log("Click!");
        }
    }
}
```

### Switch one monitor between several cameras

```csharp
using Mantra.Engine;

// On a monitor: every few seconds, the next camera in the list draws into the monitor's feed and the others turn off.
public class CycleFeeds : Component
{
    public Camera[] Cameras = [];
    public float SecondsPerCamera = 4f;

    private RenderTexture? _feed;
    private int _current;
    private float _timer;

    protected override void Start()
    {
        _feed = new RenderTexture(640, 360) { Name = "Monitor Feed" };
        MeshRenderer screen = GameObject.GetComponent<MeshRenderer>()!;
        Material material = screen.OwnMaterial();
        MaterialPresets.Apply(MaterialPresets.EmissiveScreen, material);
        material.EmissiveTexture = _feed;
        Show(0);
    }

    protected override void Update()
    {
        _timer += Time.DeltaTime;
        if (_timer >= SecondsPerCamera && Cameras.Length > 0)
        {
            _timer = 0f;
            Show((_current + 1) % Cameras.Length);
        }
    }

    // Every camera draws into the same feed; only the one that is on does.
    private void Show(int index)
    {
        _current = index;
        for (int i = 0; i < Cameras.Length; i++)
        {
            Cameras[i].TargetTexture = _feed!;
            Cameras[i].Enabled = i == index;
        }
    }

    protected override void OnDestroy() => _feed?.Dispose();
}
```

### A spinning item in a menu

```csharp
using Mantra.Engine;

// On the Subject of a 3D Preview (Create UI > 3D Preview): turns it slowly, like an item on a shop counter.
public class PreviewSpinner : Component
{
    public float DegreesPerSecond = 40f;

    protected override void Update()
    {
        Transform.LocalEulerAngles += new System.Numerics.Vector3(0f, DegreesPerSecond * Time.DeltaTime, 0f);
    }
}
```

### A portal

```csharp
using Mantra.Engine;

// On the far camera of a portal. Its Target Texture is an HDR render texture with Match Screen on, shown on the
// portal's surface by an Unlit material with UV Source Screen. Each frame it stands where the viewer would stand
// relative to There if There were Here, looking the same way, so the portal shows what lies behind it at the far end.
public class PortalCamera : Component
{
    public Camera? Viewer;        // the player's camera
    public GameObject? Here;      // the portal the player looks through
    public GameObject? There;     // where it leads

    protected override void LateUpdate()
    {
        if (Viewer is null || Here is null || There is null)
            return;

        Camera camera = GameObject.GetComponent<Camera>()!;
        Transform.Position = There.Transform.Position + (Viewer.Transform.Position - Here.Transform.Position);
        Transform.Rotation = Viewer.Transform.Rotation;
        camera.FieldOfViewDegrees = Viewer.FieldOfViewDegrees;
    }
}
```

### Photo mode: save what a camera sees

```csharp
using Mantra.Engine;

// On a camera with Target Texture set to a render texture whose Update is When Asked: F12 takes a photo and saves it
// as a PNG in the game's user data folder.
public class PhotoMode : Component
{
    private int _taken;

    protected override async void Update()
    {
        if (!Input.WasKeyPressed(KeyCode.F12) || GameObject.GetComponent<Camera>() is not { HasTargetTexture: true } camera)
            return;

        RenderTexture photo = RenderTextures.Find(camera.TargetTexture)!;
        photo.Render();
        TexturePixels pixels = await photo.ReadPixelsAsync();
        string path = Path.Combine(Application.UserDataFolder, "Photos", $"photo-{++_taken}.png");
        pixels.SavePng(path);
        Debug.Log($"Saved {path} ({pixels.Width} x {pixels.Height})");
    }
}
```

### A terminal made in code

```csharp
using System.Numerics;
using Mantra.Engine;

// On an object with a Mesh Renderer and a collider: gives it a screen with a UI of its own and a button that counts
// presses. The same as Create UI > Canvas on a Screen, made while the game plays.
public class Terminal : Component
{
    private RenderTexture? _screen;
    private int _presses;

    protected override void Start()
    {
        _screen = new RenderTexture(640, 360) { Name = "Terminal Screen" };
        Material material = GameObject.GetComponent<MeshRenderer>()!.OwnMaterial();
        MaterialPresets.Apply(MaterialPresets.EmissiveScreen, material);
        material.EmissiveTexture = _screen;

        GameObject ui = Scene.CreateUIObject("Terminal UI");
        Canvas canvas = ui.AddComponent<Canvas>();
        canvas.RenderMode = CanvasRenderMode.Texture;
        canvas.TargetTexture = _screen;
        ui.AddComponent<CanvasScaler>().ReferenceResolution = new Vector2(640f, 360f);

        Button button = UIControls.CreateButton(ui.Transform, "Pressed 0 times");
        button.Clicked += () => button.GameObject.GetComponentInChildren<Text>()!.Value = $"Pressed {++_presses} times";
    }

    protected override void OnDestroy() => _screen?.Dispose();
}
```
