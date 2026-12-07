# UI in the 3D world: Camera and World canvases

A canvas is usually drawn flat over the screen. Its **Render Mode** can also put it in the 3D world, so the scene's
objects can be in front of it and it can be seen at an angle: a sign or a shop screen in a level, a name tag over a
character, a cockpit display, or a menu that floats in front of the camera.

| Render Mode | Where the canvas is | Drawn |
| --- | --- | --- |
| **Screen** (default) | Over the whole screen. | On top of everything, after lighting and screen effects. |
| **Camera** | On a flat plane in front of the game's camera, at **Plane Distance**, sized so it just fills the view. It follows the camera. | In the world: closer objects cover it, and the camera's screen effects run over it. |
| **World** | Where its object is, like any object: move, turn and scale it with its Transform. | In the world, as above. A World canvas can be anywhere in the Hierarchy, also under an ordinary object so that it moves with it. |
| **Texture** | In a [render texture](render-textures.md#ui-on-a-screen) (**Target Texture**), laid out at its size. | Wherever a material shows that texture: a curved monitor, an arcade cabinet, a phone. Clicked through the collider of the object showing it. |

Camera and World canvases are not lit by the scene's lights: their colors show as you set them, at the scene's
exposure. The game's camera is the one the Game view shows (see [Camera](camera.md): the highest **Priority** wins).

## Making a World canvas

In the Hierarchy, right click > **Create UI** > **World Canvas**. You get a canvas 400 x 300 units in size, with a
**Scale** of 0.01: one UI unit is one centimeter, so the canvas is 4 m wide and 3 m tall, and a 24 unit label is 24 cm
tall. Add UI to it as usual (select it, then right click > **Create UI**).

A World canvas's Transform shows every field: **Width** and **Height** are its size in UI units, its **X**, **Y**
and **Position Z** place it, and **Rotation** and **Scale** turn and size it in the world. A World canvas has no use for
a [Canvas Scaler](ui.md#canvas-scaler): the scale is what sizes it.

To change an existing canvas, set **Render Mode** in its Canvas component.

## Canvas properties for the 3D world

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `RenderMode` | `CanvasRenderMode` | `Screen` | `Screen`, `Camera`, `World` or `Texture` (see above). |
| `TargetTexture` | `string` (a `.rtex` asset) | none | Texture mode: the render texture it draws into. A `RenderTexture` made in code can be assigned directly. |
| `PlaneDistance` | `float` | `1` | Camera mode: how far in front of the camera the canvas is, in meters. Objects closer to the camera than this cover it. |
| `FaceCamera` | `bool` | `false` | World mode: while the game runs, the canvas turns to face the same way as the camera every frame, after every script's `LateUpdate`. For name tags and markers that should always be readable. |

## Clicking and drawing order

The mouse works on Camera and World canvases like on screen ones: buttons, sliders, dragging, scrolling and text fields
all work, through the game's camera. A canvas facing away from the camera can still be clicked from behind, and a
canvas behind the camera never can.

- **Screen canvases** are always on top: the pointer reaches the 3D world's canvases only where no screen canvas is
  under it.
- **World and Camera canvases** are tried nearest first. 3D objects in front of a canvas do not block clicks on it.
- They are drawn farthest first, so a nearer canvas covers a farther one. Within one canvas, Hierarchy order decides as
  usual.

Keyboard and gamepad [navigation](ui-navigation.md) works too: moves pick the nearest control by where it is on the
game's screen.

## Example: a name tag over a character

Put this on a character. It makes a name tag half a meter above the character's head (here 2 m tall), always
facing the camera.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class NameTag : Component
{
    public string PlayerName = "Mira";

    protected override void Start()
    {
        GameObject tag = Scene.CreateUIObject("Name Tag", GameObject.Transform);
        Canvas canvas = tag.AddComponent<Canvas>();
        canvas.RenderMode = CanvasRenderMode.World;
        canvas.FaceCamera = true;

        RectTransform rect = tag.RectTransform!;
        rect.SizeDelta = new Vector2(200f, 40f);
        rect.LocalScale = new Vector3(0.01f);   // 1 unit = 1 cm: 2 m x 40 cm
        rect.LocalPosition = new Vector3(0f, 2.5f, 0f);

        GameObject label = Scene.CreateUIObject("Label", tag.Transform);
        label.RectTransform!.Set(Vector2.Zero, Vector2.One, new Vector2(0.5f), Vector2.Zero, Vector2.Zero);
        Text text = label.AddComponent<Text>();
        text.Value = PlayerName;
        text.Align = TextAlign.Center;
        text.VerticalAlign = TextVerticalAlign.Middle;
    }
}
```

For text alone, without controls, [Mesh Text](mesh-text.md) is lighter: it needs no canvas and is lit like other
objects.

## Not yet

3D objects don't block clicks on World canvases yet, and a canvas inside another canvas is still treated as part of the
outer one.
