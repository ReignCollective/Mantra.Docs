# Blend shapes

A **blend shape** is another shape of a mesh, saved with the model: a smile, a closed eye, a puffed cheek, a dent in a
car door. Each one has a **weight**: at 0 the mesh keeps its own shape, at 1 it takes the blend shape fully, and in
between it is part way. Several shapes add up, so a face can smile and blink at once.

Blend shapes work on any mesh drawn by a [Skinned Mesh Renderer](skinned-mesh-renderer.md), with or without bones: a
character's face that follows its head bone and also smiles, or a rigid prop that only changes shape. The mesh takes
its shapes first and then follows its bones.

The built-in [Mannequin](mannequin.md#its-eye-shapes) has three, on its eye lights: `Blink`, `Wide` and `Happy`.

## Getting blend shapes from Blender

1. Add **Shape Keys** to the mesh in Blender (Object Data properties > Shape Keys) and shape each one. The first key,
   **Basis**, is the mesh's own shape.
2. Set every key's **Value** back to 0 before you export. The FBX exporter saves the value each key has at export time
   into every animation in the file, so a key left at 1 would be held at 1 by all of them.
3. Export as FBX as usual (see [Exporting from Blender](skinned-mesh-renderer.md#exporting-from-blender)). Shape keys
   are always exported with the mesh.

Select the `.fbx` in the Assets panel: Model Info lists each mesh's blend shapes under **Blend shapes**. A shape key's
**Vertex Group** in Blender is kept: the shape moves each vertex by that group's weight.

Animated shape key values (keyframes on a key's **Value**) come in with the file's animations, as part of each clip.

Mantra imports:

- Each shape's moves of the vertices it changes, and the normals' changes, so a shaped mesh is lit the way it looks.
- **In-between shapes** from files that have them (a shape reached in steps, such as a brow that rises, then
  arches). The weight goes through each step in turn. Blender doesn't write in-betweens; other modeling programs do.
- A mesh with blend shapes and no bones becomes a Skinned Mesh Renderer too, so it can change shape.

## Setting weights in the editor

Select an object with a Skinned Mesh Renderer whose mesh has blend shapes. Properties shows a **Blend Shapes** section
with a slider from 0 to 1 for each shape. The shape's weight is saved with the scene (or prefab), so a character can
start with a frown, and each copy of a prefab can have its own. Ctrl+Z undoes it like any other change.

In Play mode the sliders set the weights for that run only, which is useful to try shapes while a clip plays.

## Animating weights

A clip can change shape weights over time, as it moves bones. Shape tracks come from the FBX (animated shape keys),
or are written into the clip's `.anim` file, under `"shapes"`:

```json
"shapes": [
  {
    "path": "Mannequin",
    "shape": "Blink",
    "weight": { "times": [0, 1.4, 1.5, 1.6], "values": [0, 0, 1, 0] }
  }
]
```

| Key | What it is |
| --- | --- |
| `path` | The object with the Skinned Mesh Renderer, by its path under the model's root, as for bones. The renderer can be on that object or on one of its direct children (a Mantra model puts each of a mesh's materials on its own child). |
| `shape` | The blend shape's name. |
| `weight` | The weight at each time, in seconds: rising `times` and their `values`. Linear in between. |

Shape tracks take part in everything the [Animator](animator.md) does with bones: crossfades between states,
[layers](animator-graphs.md) (blended or added, and a layer's mask keeps a shape if it keeps the shape's object),
[blend trees](blend-trees.md), and additive clips (which add the change from their first frame). A face layer that only
blinks plays over a body layer that walks, without either touching the other's work.

A shape that a clip plays holds the weight the clip gives it. When no clip plays it any more, it goes back to the
weight it had when the Animator first played it (the one set in the editor, for example). To change a played shape
from a script, set it in `LateUpdate`, which runs after the Animator.

The clip's Properties preview and the Model Info player show shape tracks too.

## Clips from other characters

[Retargeting](retargeting.md) finds a clip's shapes by name: a blink clip made for one character blinks any
character with a shape of the same name, wherever its renderer is under the Animator.

When two characters name the same shape differently (`EyesClosed` on one, `Blink` on another), give the shape a
shared name in the character's avatar file. `"shapeNames"` maps the model's own shape names to shared ones:

```json
"shapeNames": { "EyesClosed": "Blink", "mouthSmile": "Smile" }
```

A clip made for a character whose avatar says `mouthSmile` is `Smile` then plays on a character whose mesh calls it
`Smile`, and the other way round. Shapes that are not listed go by their own name. Baked retargeted clips rename
their shape tracks the same way.

## Scripting

`SkinnedMeshRenderer` members:

| Member | Description |
| --- | --- |
| `BlendShapeCount` | How many blend shapes the mesh has. |
| `BlendShapeNames` | Their names, in the model's order. |
| `GetBlendShape(name)`, `GetBlendShape(index)` | A shape's weight; 0 when it was never set. |
| `SetBlendShape(name, weight)`, `SetBlendShape(index, weight)` | Sets a shape's weight. 0 to 1 goes from none to all of it; values past 1 go further, and below 0 the other way. A name the mesh doesn't have is kept and does nothing. |
| `ResetBlendShapes()` | Sets every shape back to 0. |

Changing a weight costs nothing until the frame is drawn. A mesh whose weights and bones didn't change since the last
frame is not reshaped.

`AnimationClip.Create` has an overload that takes `BlendShapeTrack`s, for clips made in code:

```csharp
using Mantra.Engine;

// Makes the character's eyes blink every few seconds, with a clip built in code.
public class Blinker : Component
{
    public float Every { get; set; } = 3f;

    protected override void Start()
    {
        var blink = new Curve<float>([0f, Every - 0.2f, Every - 0.1f, Every], [0f, 0f, 1f, 0f]);

        // The Mannequin's shapes are on its "Mannequin" object, under the model's root.
        AnimationClip clip = AnimationClip.Create("Blink", [], [], [new BlendShapeTrack("Mannequin", "Blink", blink)],
            length: Every);

        Animator animator = GameObject.GetComponent<Animator>() ?? GameObject.AddComponent<Animator>();
        animator.Play(clip);
    }
}
```

## Example: a face that reacts

```csharp
using Mantra.Engine;

// Smiles while the player is near, easing the shape in and out. Put it on the character's root.
public class SmileAtPlayer : Component
{
    public GameObject? Player { get; set; }
    public float Distance { get; set; } = 3f;
    public string Shape { get; set; } = "Happy";
    public float Speed { get; set; } = 4f;

    private SkinnedMeshRenderer[] _faces = [];
    private float _weight;

    protected override void Start()
    {
        // Every renderer under this object whose mesh has the shape.
        _faces = [.. GameObject.GetComponentsInChildren<SkinnedMeshRenderer>()
            .Where(r => r.BlendShapeNames.Contains(Shape))];
    }

    protected override void LateUpdate()
    {
        if (Player is null)
            return;

        bool near = (Player.Transform.Position - Transform.Position).Length() < Distance;
        float target = near ? 1f : 0f;
        _weight += (target - _weight) * MathF.Min(1f, Speed * Time.DeltaTime);

        foreach (SkinnedMeshRenderer face in _faces)
            face.SetBlendShape(Shape, _weight);
    }
}
```

## How it draws

Shapes are applied on the GPU, in the same compute pass that bends skinned meshes, before the bones. Each vertex
reads only the shapes that move it, so a face with fifty shapes costs little more than one with a few, and shapes at
weight 0 cost nothing. The object's box grows by as far as its shapes can move it, so a shaped mesh is never culled
while in view. Shadows, reflections, ray tracing and picking all see the shaped mesh.

A Mesh Collider takes the mesh's own shape, without blend shapes.

## Limits

- A [blend tree's Mirror](blend-trees.md) swaps left and right bones, not blend shapes: a left blink stays a left
  blink.
- Shared shape names are set in the avatar file; the Retarget view has no list for them yet.
