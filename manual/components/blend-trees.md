# Blend trees

A **blend tree** mixes several clips by parameters, so one state can cover a range of motion: idle, walk and run
mixed by `Speed`, or eight strafing directions mixed by forward and sideways speed. As `Speed` rises from 0 to 5, the
character goes smoothly from standing to walking to running, with no transitions to set up between them.

A blend tree lives in a **Blend Tree** state of an [Animator graph](animator-graphs.md). The state works like any
other state: transitions go to and from it, and it has a speed, a loop setting and behaviors.

## Making one

1. In a state machine, press Space (or right-click > **Add Node...**) and pick **Blend Tree**. Name it in Properties
   and link transitions to it like any state.
2. Double-click it to open its tree. A new tree has one node, **Output**: the pose linked into it is what the state
   plays.
3. Add **Clip** nodes for the clips, and a blend node to mix them, and link their **Pose** outputs into the blend
   node's inputs. Link the blend node into Output.

The path above the graph takes you back out to the state machine. With nothing selected inside the tree, Properties
shows the Blend Tree state's own settings.

## Nodes

| Node | What it does |
| --- | --- |
| **Clip** | Plays a clip. **Speed** multiplies its speed. With **In Step** on (the default), it plays in step with the other clips of the tree (see [Clips in step](#clips-in-step)); off, it plays at its own speed and length, counted from when the state began. |
| **Blend 1D** | Mixes poses along one parameter. Each pose has a **Threshold**: the parameter value where it plays alone. Between two thresholds, the two poses there mix; below the lowest or above the highest, that pose plays alone. |
| **Blend 2D** | Mixes poses placed on a plane of two parameters (**Parameter X** and **Parameter Y**). Each pose has a point where it plays alone. |
| **Additive** | Adds how far the **Add** pose moves from its first frame (a lean, breathing, an aim offset) onto the **Base** pose. **Weight** (times the **Weight Parameter**, if set) says how much of it shows. |
| **Mirror** | Plays its pose mirrored: left bones move as the right ones did, and the other way round. A wave with the right hand becomes a wave with the left. |
| **Mask Blend** | Plays the **Over** pose on the bones an [avatar mask](retargeting.md#role-sets-and-masks) names, and the **Base** pose on the rest (a wave on the arms over a walk). **Weight** and **Weight Parameter** as for Additive. |
| **Output** | The tree's result. |

Nodes can be nested as deep as you like: a Blend 2D of Blend 1Ds, a Mask Blend over a Mirror. An input with nothing
linked to it plays the pose the character had to begin with (its rest pose).

Blend parameters are Float (or Int) parameters of the Animator graph; pick them from the lists in Properties. Weight
parameters are Floats from 0 to 1.

### Blend 2D modes

| Mode | Use it for |
| --- | --- |
| **Directional** | A direction and a speed, such as strafing: forward, back, left and right walks (and runs further out), with an idle at 0, 0. Poses are compared by angle and by distance from the centre, so poses for neighbouring directions mix with each other, and the idle only counts near the centre. |
| **Freeform** | Any two values, such as aim up/down and left/right, or speed and turn. Poses can be anywhere; each one counts less the closer the value is to another pose. |

Both modes only ever mix the poses around the value, and each pose plays alone exactly at its point.

## The blend space

Select a Blend 1D or Blend 2D node to see its **blend space** in Properties: its poses as dots where they play
alone, named after the clip linked to each, and a marker where the parameters are now. Each dot grows and brightens
with how much it counts there.

- **Drag a dot** to move its pose (one undo step per drag).
- **Press anywhere else** to move the parameters there. In the [Animator Preview](animator-graphs.md#watching-and-previewing)
  (or in the game, while it plays) the character mixes its poses for that value at once, so you can feel the blend
  out without writing a script.

A Blend 1D also has **Thresholds From Clip Speeds**: it sets each pose's threshold to how fast its clip travels, in
meters per second (from how far the clip's hips or root move over it). Drive the blend with the character's real
speed, and each clip then plays alone at the speed it was animated for, so feet don't slide. Clips that stay in place
(an idle, or walks exported in place) keep their thresholds.

## Clips in step

Clips mixed in a tree play **in step**: they all start their cycle together, and the tree's cycle is as long as
their lengths mixed by their weights. A 1 second walk mixed half and half with a 0.6 second run gives a 0.8 second
cycle, in which the walk plays a little faster and the run a little slower. Left foot meets left foot, so mixing a
walk into a run never shows two strides at once. When the mix changes, the tree goes on from the same point in its
cycle.

For this to look right, make the cycles of clips you mix start on the same step (for example, the left foot down on
the first frame of each).

Turn **In Step** off for a clip that should keep its own time, such as a wave over a walk.

The state's **Exit Time** and `GetCurrentState().NormalizedTime` count the tree's cycles, as they count a clip's
loops in a clip state.

## Mirroring

Mirror finds each bone's partner on the other side by its name:

- **Left** and **Right** swapped anywhere in the name (`LeftArm` and `RightArm`, `mixamorig:LeftHand`).
- Otherwise a lone **L** or **R** (either case) next to a dot, underscore, space or the end: `Thigh.L` and `Thigh.R`,
  `hand_l` and `hand_r`, `Bip01 L Foot` and `Bip01 R Foot`.

A bone without a partner (the spine, the head) mirrors onto itself. Mirroring happens across the character's own
left-right axis, so it works whichever way the character faces. Each bone takes its partner's movement away from the
partner's rest pose, so rigs whose left and right bones point their axes different ways mirror correctly.

## Watching

While a blend tree plays (in the Animator Preview, or the game in Play mode), open it in the Graph panel: each node
glows by how much it counts, with a bar of its weight at the bottom.

## Scripting

Scripts set the parameters a tree reads, as for any Animator graph:

```csharp
using System.Numerics;
using Mantra.Engine;

// Feeds a strafing blend tree: forward and sideways speed, in the character's own space.
public class StrafeAnimation : Component
{
    private Animator? _animator;
    private Vector3 _last;

    protected override void Start()
    {
        _animator = GameObject.GetComponent<Animator>();
        _last = Transform.Position;
    }

    protected override void Update()
    {
        if (_animator is null || Time.DeltaTime <= 0f)
            return;

        Vector3 velocity = (Transform.Position - _last) / Time.DeltaTime;
        _last = Transform.Position;

        // Into the character's space: how fast it goes forward, and to its side.
        Quaternion toLocal = Quaternion.Inverse(Transform.Rotation);
        Vector3 local = Vector3.Transform(velocity, toLocal);
        _animator.SetFloat("Sideways", local.X);
        _animator.SetFloat("Forward", -local.Z);
    }
}
```

| Member | Description |
| --- | --- |
| `GetBlendWeight(layer, treeState, node)` | How much a node of a blend tree counts now, 0 to 1 (by the Blend Tree state's node ID and the node's ID in its tree), or -1 when that tree is not playing on the layer. For tools. |
| `BlendWeights.OneD`, `BlendWeights.Directional`, `BlendWeights.Freeform` | The weights a blend gives its poses for a value, the same way the Animator works them out. |
| `BlendTrees.TravelSpeed(clip)` | How fast a clip travels, in meters per second (what **Thresholds From Clip Speeds** uses). |

## Builds

Clips used in blend trees ship with the Animator graph, like the clips of its states. [Animator
variants](animator-graphs.md#animator-variants) swap clips inside blend trees too.
