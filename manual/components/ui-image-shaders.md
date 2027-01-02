# Painting UI Images with a shader

An [Image](ui.md#image) can have a **Material** whose shader paints it: a shine that runs across a button, a card with a
rainbow foil, a health bar that ripples, a picture that burns away. The shader gets the color the Image shows by itself
at each pixel, and changes it. The Image keeps its place, its rounded corners, its border, its fill and its masks.

It works on every kind of canvas: on the screen, in front of the camera, [in the world](ui-world.md) and on
[render textures](render-textures.md#ui-on-a-screen).

## Making one

1. In the Assets panel, right-click a folder and pick **Create > Shader**. Select it and click **Edit Code**.
2. Replace its `Surface` function with an `Image` function, and its properties with your own. The shine below is a
   complete example.
3. Click **Create Material** in the shader's Properties.
4. Select the Image and pick the material in its **Material** slot.

Saving the shader changes every Image using it a moment later, as for any [custom shader](custom-shaders.md).

## A first example: a shine

A band of light that runs across the Image every few seconds.

```glsl
#include "Mantra/Surface.glsl"

[Color] vec3 ShineColor = vec3(1.0, 1.0, 1.0);

[Range(0, 1)] [ToolTip("How bright the shine is")]
float Strength = 0.4;

[Range(0.02, 0.5)] [ToolTip("How wide it is, as a share of the Image's width")]
float Width = 0.12;

[Range(0.5, 10)] [ToolTip("Seconds from one shine to the next")]
float Every = 3.0;

void Image(ImageInput i, inout vec4 color)
{
    vec2 p = i.position / i.size + 0.5;               // 0 to 1 from the bottom left, whatever the picture
    float middle = fract(i.time / Every) * 3.0 - 1.0; // from left of the Image to right of it
    float shine = 1.0 - smoothstep(0.0, Width, abs(p.x + p.y * 0.2 - middle));
    color.rgb += ShineColor * shine * Strength;
}
```

The shader only adds light to `color`, so it works the same on a plain colored button and on one with a picture. Its
properties are fields of the material, so a slow golden shine and a quick white one are two materials with one shader.

## The Image function

`void Image(ImageInput i, inout vec4 color)` runs for every pixel of the Image. Mantra runs it when the shader has one
with exactly these types.

`color` starts as what the Image shows by itself: its picture times its **Color**, with the tint of a [button's
state](ui-controls.md#looks-and-states-selectable) already in it. It is linear, with how solid the pixel is in `color.a`.
[Canvas Group](ui.md#canvas-group) fades come after the shader, so a painted Image fades with its menu whatever the shader does.

`i` says where the pixel is:

| Field | Type | What it is |
| --- | --- | --- |
| `uv` | `vec2` | Where the pixel is in the Image's picture: (0, 0) top-left, (1, 1) bottom-right. With a [sprite](../editor/sprite-editor.md) cut from a bigger picture, only the sprite's part of that range. |
| `position` | `vec2` | From the Image's middle, in UI units: x to the right, y up. |
| `size` | `vec2` | How large the Image is, in UI units. |
| `screenUv` | `vec2` | Where the pixel is on the screen, or on the render texture drawn into: (0, 0) top-left, (1, 1) bottom-right. |
| `screenSize` | `vec2` | How large that screen or render texture is, in pixels. |
| `time` | `float` | Seconds: the game's time while playing. In the editor it keeps running, so moving shaders move. |

Things to know:

- **On a button, change `color.rgb` rather than replace it.** The pressed and highlighted tint is in it, so a shader that
  sets a color of its own hides them.
- **For a place on the Image, use `i.position / i.size + 0.5`**, which runs from 0 to 1 from the bottom left. `i.uv` is for
  reading pictures: on a sprite it covers only part of the sheet, and on a Sliced Image it stretches with the slices.
- **Keep sizes in UI units** (`i.position`) for patterns that should look the same on Images of any size.
- **The shader can't draw outside the Image's rectangle.** For a glow around a button, use a larger Image behind it.
- **Colors end at white.** Values over 1 are cut off, also on a canvas in the world.
- **Time stops with the game.** In a menu that pauses it with a time scale of 0, `i.time` stands still. To keep a shader
  moving there, give it a `float` property and set it from a script with `Time.UnscaledElapsedTime`.

[Properties](custom-shaders.md#properties), [helpers](custom-shaders.md#helpers) such as `Sample` and `FractalNoise`, and
[`#include` files](custom-shaders.md#shared-code) work as in every custom shader. Helpers that ask about the 3D scene, such as
`DepthBehind`, `RainStopsAt` and `SunShadowAt`, have nothing to read in a UI.

## What counts of the material

Only the shader and the values of its properties. No light falls on a UI, so Metallic, Roughness, Alpha Mode and the other
standard fields change nothing on an Image.

A shader can have a `Surface` function, an `Image` function, or both:

| The shader has | On an object in the scene | On an Image |
| --- | --- | --- |
| `Surface` only | The shader's surface. | The Image as it is without a material. |
| `Image` only | The material's standard look. | The shader paints it. |
| Both | The shader's surface. | The shader paints it. |

While its shader compiles for the first time, which takes a moment in the editor, the Image isn't drawn yet. When the shader
has an error from the start, the Image shows as it is without a material; the error is in the Console and in the shader's
Properties.

## Example: a foil card that follows the mouse

A rainbow that slides over a card as it is tilted. A black and white picture in **Foil Mask** can keep the foil off parts of
the card, such as its text box.

```glsl
#include "Mantra/Surface.glsl"

[Range(0, 1)] [ToolTip("How strong the foil is over the card's own picture")]
float Foil = 0.6;

[ToolTip("Where the foil shows: white is foil, black is plain card (none: everywhere)")]
texture2D FoilMask;

[ToolTip("How the card is held, -1 to 1 each way: a script sets it")]
vec2 Tilt = vec2(0.0, 0.0);

vec3 Rainbow(float t)
{
    return 0.5 + 0.5 * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67)));
}

void Image(ImageInput i, inout vec4 color)
{
    vec2 p = i.position / i.size;
    float across = p.x + p.y * 0.6 + dot(Tilt, vec2(0.8, 0.5));
    float streaks = ValueNoise(vec2(across * 14.0, 0.5));

    vec3 foil = Rainbow(across * 1.5) * streaks * streaks;
    color.rgb += foil * Foil * Sample(FoilMask, i.uv).r;
}
```

This script tilts one card by where the mouse is from its middle. Put it on the card's Image, and drag the Canvas into the
slot.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class CardTilt : Component
{
    public Canvas Canvas = null!;   // the canvas the card is on

    private Material _foil = null!;

    // This card's own copy of the foil material, so the other cards keep their tilt.
    protected override void Start() => _foil = GameObject.GetComponent<Image>()!.OwnMaterial();

    protected override void Update()
    {
        // -1 to 1 from one side of the screen to the other, both ways, and 0 with the mouse over the card's middle.
        Vector2 card = new(Transform.Position.X, Transform.Position.Y);
        Vector2 tilt = (Input.MousePosition - card) / Canvas.ScreenSize * 2f;
        _foil.SetVector("Tilt", new Vector4(Vector2.Clamp(tilt, -Vector2.One, Vector2.One), 0f, 0f));
    }
}
```

There are three ways to change a material from a script, the same as for a Mesh Renderer:

- **`image.OwnMaterial()`** copies the Image's material the first time it is called, and returns the same copy after that. Only
  this Image changes.
- **`Materials.Load("Cards/Foil.mat")`** gives the material that every Image using that file shares, so all of them change.
  Stop puts it back as its file says.
- **`image.SetMaterial(material)`** paints the Image with a material made in code, which several Images can share, or with one
  from `Materials.Load`.

See [Setting values from scripts](custom-shaders.md#setting-values-from-scripts) for how to set each type of property.

## What it costs

- An Image without a material costs what it always did: a whole canvas of them is drawn in one go.
- Images with a material are drawn separately, in their place in the order. Neighbors with the same material go
  together, as long as nothing else, such as a Text, is drawn between them. Use a material where it shows, not on every
  panel.
- The shader runs for every pixel the Image covers, so a full-screen one costs far more than an icon. Select the shader to
  see its **Cost per pixel of a UI's Image** (see [How costly is a shader?](custom-shaders.md#how-costly-is-a-shader)).
- A canvas on a [render texture](render-textures.md#ui-on-a-screen) is normally redrawn only when something in it changes. With
  a painted Image in it, it is redrawn every time the texture updates.

Built games ship the shader compiled, like every custom shader.

## Not yet

- Only Images take a material, not Text.
- [Shader graphs](shader-graphs.md) can't paint Images: write the `Image` function in a `.shader` file.
