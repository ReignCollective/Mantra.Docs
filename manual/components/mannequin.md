# The Mannequin

Every project comes with the **Mannequin**: a jointed figure with a person's proportions and a full skeleton, ready
to animate. It is made to look built, not human: light shells over a dark frame, ball joints at the shoulders, elbows,
hips and knees, and a visor with two lights for eyes. Use it as a stand-in player or crowd while your own characters
are being made, to try out clips and Animator graphs, or as the character itself.

To add one, open **Create 3D Object > Mannequin** in the Hierarchy's Create menu (or its right-click menu). It comes
with an [Animator](animator.md) playing its Idle clip. You can also drag **Mannequin** from the Assets panel's
**Built-in > Characters** folder into the Scene view or the Hierarchy.

## What it is

| | |
| --- | --- |
| Height | 1.75 m, standing on its origin |
| Facing | -Z, toward the **Front** view, like any character exported from Blender with the default settings |
| Mesh | About 17,600 triangles in three skinned meshes, one for each material |
| Materials | **Mannequin Shell** (the light shells), **Mannequin Frame** (the dark frame, joints and visor) and **Mannequin Light** (the glow of its eyes and chest), all built in |
| Rest pose | T-pose, arms straight out |
| Avatar | **Mannequin Avatar**: every Humanoid role mapped |

It is a built-in asset: it ships with the engine, can't be changed or deleted, and a game build always has it.

In the Hierarchy, a Mannequin holds its skeleton and three objects with a
[Skinned Mesh Renderer](skinned-mesh-renderer.md) each: its shells, its frame and its lights. To give one a different
look, give those renderers materials of your own, for example another shell color for each team, or another color
for the lights.

Its body is made of rigid parts, and each part follows one bone, so nothing stretches or pinches when a joint turns:
the body bends in the gaps between the shells, where the frame and the ball joints show. Only the waist is soft: its
bands bend along the spine.

A script that turns its object to face where it walks (like the third-person example in
[Character Controller](character-controller.md)) points the object's **Forward**, +Z, the way it goes. Put the Mannequin
on a child object turned 180° about Y, so it walks face first. Your own characters from Blender need the same, so
swapping the Mannequin for one of them changes nothing else.

## The skeleton

62 bones, named the way Blender names bones (`.L` and `.R` for the sides):

| Part | Bones |
| --- | --- |
| Body | `Root` (on the ground, under everything), `Hips`, `Spine`, `Chest`, `UpperChest`, `Neck`, `Head` |
| Face | `Jaw`, `Eye.L`, `Eye.R` |
| Each arm | `Shoulder`, `UpperArm`, `UpperArmTwist`, `Forearm`, `ForearmTwist`, `Hand` |
| Each hand | `Thumb.1` to `Thumb.3`, `Index.1` to `Index.3`, `Middle.1` to `Middle.3`, `Ring.1` to `Ring.3`, `Little.1` to `Little.3` |
| Each leg | `Thigh`, `ThighTwist`, `Shin`, `Foot`, `Toes` |

The **twist bones** sit along the second half of the upper arm, forearm and thigh. Each carries the cuff at that end
of the limb (above the elbow, at the wrist and above the knee), so turning one about its length turns its cuff, the
way a forearm turns the wrist. Clips that don't move them leave them following their parent bone.

Each eye bone carries its eye light, so turning the eye bones moves the lights across the visor. The jaw carries
nothing (the Mannequin has no mouth); it is there so face animations made for a humanoid have a bone to play on, and
so you can attach things to it.

## Its eye shapes

The Mannequin's eye lights have three [blend shapes](blend-shapes.md):

| Shape | What it does |
| --- | --- |
| `Blink` | Closes the lights to a thin line. |
| `Wide` | Makes them bigger and rounder: surprise. |
| `Happy` | Lifts them into upward arcs. |

Set them with the sliders under **Blend Shapes** in Properties (select its **Mannequin (Mannequin Light)** object), in
a clip (with the path `Mannequin`), or from a script with `SetBlendShape`. Its own clips leave them alone, so a face layer can blink
over any of them.

## Its clips

Seven clips are built in, in **Built-in > Characters**. They play in place: the character doesn't travel, so move it
with your own script or a Character Controller.

| Clip | Length | Loops | What it does |
| --- | --- | --- | --- |
| Mannequin Idle | 4 s | yes | Breathing and slowly shifting weight. |
| Mannequin Walk | 1 s | yes | A relaxed walk, about 1.4 m/s when moved along. |
| Mannequin Run | 0.7 s | yes | A run with arms bent, about 3.5 m/s when moved along. |
| Mannequin Jump | 1.6 s | no | Crouches, jumps about 30 cm, tucks at the top, lands and stands up. |
| Mannequin Wave | 2.6 s | no | Raises the right hand, waves, and lowers it. |
| Mannequin Sit | 3 s | yes | Sitting on a seat about 45 cm high, hands on the thighs. |
| Mannequin T-Pose | one frame | no | The rest pose. |

Through [retargeting](retargeting.md), these clips play on **any humanoid character** with an avatar, and the
Mannequin plays any humanoid character's clips: set them on its Animator, or use them in an
[Animator graph](animator-graphs.md) or [blend tree](blend-trees.md) like your own.

```csharp
using Mantra.Engine;

public class Greeter : Component
{
    protected override void Start()
    {
        // The Mannequin's own clips go by their built-in names.
        GameObject.GetComponent<Animator>()?.Play(BuiltinModels.MannequinWave);
    }
}
```

`BuiltinModels` names them all (`Mannequin`, `MannequinAvatar`, `MannequinIdle`, `MannequinWalk` and so on).

## Making animations for it in Blender

Mantra doesn't edit poses or keyframes itself: animations are made in Blender and imported. Download
[Mannequin.blend](../../downloads/Mannequin.blend) to animate the Mannequin there. It has the same body and skeleton,
its seven clips as actions, and controls for posing:

- `IK Hand.L` / `IK Hand.R` and `IK Foot.L` / `IK Foot.R`: targets the hands and feet reach for.
- `Pole Elbow` and `Pole Knee` bones: which way the elbows and knees point.

The IK constraints on the forearms and shins (and the Copy Rotation on the hands and feet) start with their
**Influence** at 0, so the included actions play as they were keyed. Turn an influence up to 1 to pose that limb with
its target.

FBX files carry bones and their animation, not Blender's bone constraints (IK, Limit Rotation, Copy Rotation...).
That's fine: when you export with **Bake Animation** on, Blender writes what the constraints did into the keys of
every frame, and the clip plays exactly as it looked in Blender. Export with:

| Blender FBX export setting | Value |
| --- | --- |
| Object Types | Armature (and Mesh, if you changed the body) |
| Forward / Up | -Z Forward, Y Up (the defaults) |
| Only Deform Bones | on (leaves the IK and pole bones out) |
| Add Leaf Bones | off |
| Bake Animation | on |

Put the FBX in your project. Its clips are made for its own avatar, which maps the same roles, so they play on the
built-in Mannequin (and on every other humanoid) straight away.

The Blender file is made by a script in the engine's repository (`tools/mannequin`), which also builds the
Mannequin the engine ships: change the body, the skeleton or the clips there and build it again.
