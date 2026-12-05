# Mesh Text

Text in the world, on any object, with no canvas: signs, labels over characters, floating damage numbers, in-world
screens, and the text of 2D games. It uses the same fonts, [rich text tags](ui.md#rich-text-tags) and effects as the
UI's [Text](ui.md#text), and like it stays sharp at any distance or angle. Things in front of it hide it.

Make one with right click in the Hierarchy > **Create 3D Object** > **Mesh Text**, or add the **Mesh Text** component
(Add Component > Rendering) to any object.

The text lies in the object's XY plane, centered on the object, read by a camera looking down the object's +Z (the
default camera's view). Move, turn and scale it with the Transform. Its colors are shown as they are: lights in the
scene do not change them.

| Field | Type | Default | What it does |
|---|---|---|---|
| `Value` | `string` | `Mesh Text` | The text. |
| `Font` | `string` (a font asset) | none | The font file (.ttf, .otf, .ttc or .otc): see [Fonts](fonts.md). Empty uses the built-in font. |
| `FontSize` | `float` | `0.5` | Height of an em, in world units (meters). |
| `Color` | `Vector4` | white | Linear RGB and alpha. |
| `Align` | `TextAlign` | `Center` | Lines left, centered or right; also which side of the object the text sits on. |
| `VerticalAlign` | `TextVerticalAlign` | `Middle` | Whether the object is at the text's top, middle or bottom. |
| `Width` | `float` | `0` | Wraps lines at this width, in world units. 0 never wraps. |
| `LineSpacing`, `CharacterSpacing`, `RichText`, `Bold`, `Italic` | | | As for Text. |
| `OutlineWidth`, `OutlineColor` | `float`, `Vector4` | `0`, black | An outline, in world units. |
| `Glow`, `GlowColor`, `GlowSize` | | off | A soft halo, in world units. |
| `FaceCamera` | `bool` | `false` | Always turns to face the camera. |

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class DamageNumber : Component
{
    private MeshText? _text;
    private float _age;

    protected override void Start()
    {
        _text = GameObject.AddComponent<MeshText>();
        _text.Value = "<b>-25</b>";
        _text.Color = new Vector4(1f, 0.2f, 0.1f, 1f);
        _text.FontSize = 0.4f;
        _text.FaceCamera = true;
    }

    protected override void Update()
    {
        _age += Scene.DeltaTime;
        Transform.Position += new Vector3(0f, Scene.DeltaTime, 0f);   // drift up
        if (_text is not null)
            _text.Color = _text.Color with { W = MathF.Max(0f, 1f - _age) };   // fade out over a second
    }
}
```

## Not yet

Mesh Text is not lit by the scene's lights and casts no shadows. Moving text can trail slightly with temporal
anti-aliasing on.
