# Skinned Mesh Renderer

Draws a mesh that bends with a skeleton: a character, a creature, a rope, anything rigged in a modeling program.
It is a [Mesh Renderer](mesh-renderer.md) with bones, so it has every Mesh Renderer property (material, tint,
shadows, reflections) plus the ones below.

Each vertex of a skinned mesh follows up to four bones, each by a weight. Bones are ordinary GameObjects under the
model, so you pose a character by turning its bone objects: in the Scene view, from the Properties panel, or from a
script. The mesh follows on the next frame.

## Getting a skinned model into a scene

1. Rig and skin the model in your modeling program, then export it as FBX with its armature (see
   [Exporting from Blender](#exporting-from-blender)).
2. Put the `.fbx` in the project's `Assets` folder. Select it: the **Rig** section of Model Info lists its bones and
   how many of its meshes are skinned. A model without bones says "No skeleton. The meshes are rigid."
3. Drag it into the Scene view or the Hierarchy. The model is built as GameObjects: its bones as a tree of objects
   (usually under an `Armature` object), and each skinned mesh as an object with a Skinned Mesh Renderer. Meshes that
   no bone moves get a plain Mesh Renderer.

Select the model, or any of its bones, and the Scene view draws its skeleton: a line from each joint to the next,
with a small diamond at each joint. The selected bone is drawn in orange. Bones are picked in the Hierarchy.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Skeleton` | `GameObject?` | the model's root | Where to look for the bones: the object at the top of the skeleton, usually the model's root. Bones are found by their path under it, then by name anywhere under it. Left empty, the renderer uses the top-most parent of its own object. |
| `Bones` | `IReadOnlyList<GameObject?>` | | The bone objects the mesh follows, in the skin's order; `null` where a bone was not found. Read only. |
| `BoneCount` | `int` | | How many bones the skin has. Read only. |
| `MissingBones` | `int` | | How many of them were not found under `Skeleton`. Read only. |

A mesh with [blend shapes](blend-shapes.md) also shows a **Blend Shapes** slider for each one. A mesh that has blend
shapes but no bones gets a Skinned Mesh Renderer too, with no bones ("Bones: none").

When a bone is missing (renamed or deleted), the vertices that follow it stay where they were bound and the rest of
the mesh still bends. The Properties panel shows the count, for example "Bones: 18 (2 not found under the
Skeleton: they keep their bind pose)". Put the bones back, or point **Skeleton** at the object that holds them.

## How it draws

- The mesh is bent on the GPU once per frame, and only when the pose changed. Moving, turning or scaling the whole
  character does not count as a change: only bones moving relative to the model do.
- Every pass draws the bent mesh: lit and shadows, the Scene view's picking, and
  [ray-traced reflections and shadows](../scripting/graphics.md#ray-traced-shadows).
- The object's box follows the pose, so a character is culled correctly when an arm reaches out.
- Shadow maps that a skinned mesh falls in are redrawn when it changes shape.
- A camera can hide some of the bones ([`Camera.HideObject`](camera.md#hiding-objects-from-one-camera) on a bone,
  such as a first-person player's head): that camera draws the mesh with the parts those bones move shrunk away,
  while shadows, reflections and other cameras draw it whole. It costs one more bent copy of the mesh, for that camera.
- A [Mesh Collider](colliders.md) on a skinned object takes the mesh's bind pose (the shape it was modeled in).
  For characters, use a [Character Controller](character-controller.md) or simple colliders on the bones instead.

Each skinned mesh keeps a bent copy of its vertices on the GPU. Hundreds of skinned characters are fine; when they
all move every frame, each costs a few microseconds of CPU and one compute dispatch.

## Exporting from Blender

- Select the mesh and its armature, then **File > Export > FBX**. Tick **Selected Objects**, and under **Object
  Types** keep **Armature** and **Mesh**.
- **Armature > Add Leaf Bones** can be off; Mantra does not need them.
- Keep **Apply Transform** off and the default **Forward** and **Up**: Mantra converts Blender's axes on import.
- Apply the mesh's scale and rotation in Blender (**Ctrl+A**) before export so the bind pose matches what you see.
- Up to four bones per vertex are used: the strongest four, rescaled to add up to one. Weights below 0.001 are
  dropped.

Animations in the file are imported as animation clips: see [Animator and animation clips](animator.md) for
exporting them and playing them. A model is placed in its bind pose (or the pose it was saved in) until its
Animator plays.

## Example: posing bones from a script

```csharp
using System.Numerics;
using Mantra.Engine;

// Waves a character's arm by turning one bone. Put it on the model's root and name the bone (as the Hierarchy shows it).
public class WaveArm : Component
{
    public string BoneName { get; set; } = "UpperArm.R";
    public float Degrees { get; set; } = 40f;
    public float Speed { get; set; } = 3f;

    private Transform? _bone;
    private Quaternion _rest;
    private float _time;

    protected override void Start()
    {
        _bone = Transform.FindDeep(BoneName);
        if (_bone is null)
        {
            Debug.LogWarning($"No bone named {BoneName} under {GameObject.Name}.");
            return;
        }

        _rest = _bone.LocalRotation;
    }

    protected override void Update()
    {
        if (_bone is null)
            return;

        _time += Time.DeltaTime;
        float angle = Degrees * MathF.PI / 180f * MathF.Sin(_time * Speed);
        _bone.LocalRotation = _rest * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, angle);
    }
}
```

## Example: checking a character's bones

```csharp
using Mantra.Engine;

// Logs each skinned mesh under this object, and warns about bones that went missing.
public class RigCheck : Component
{
    protected override void Start()
    {
        foreach (SkinnedMeshRenderer skinned in GameObject.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            Debug.Log($"{skinned.GameObject.Name}: {skinned.BoneCount} bones");
            if (skinned.MissingBones > 0)
                Debug.LogWarning($"{skinned.GameObject.Name} is missing {skinned.MissingBones} bones under {skinned.Skeleton?.Name ?? "its root"}.");
        }
    }
}
```
