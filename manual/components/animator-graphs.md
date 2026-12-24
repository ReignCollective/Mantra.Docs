# Animator graphs

An **Animator graph** decides what a character plays. It holds the character's states (Idle, Walk, Jump, Attack),
the transitions between them, and the parameters your scripts set to move it along: set `Speed` to 1 and the
character blends from Idle into Walk; set the `Jump` trigger and it jumps. Your scripts never pick clips themselves.

An Animator graph is a `.animator` file. Give it to an [Animator](animator.md) in its **Controller** field, and the
Animator plays it.

## Making one

Right-click in the Assets panel, **Create > Animation > Animator**. Double-click the new file (or select it and press
Enter) to open it in the [Graph panel](../editor/graph-panel.md).

An Animator graph has three levels:

- **Layers**: the file itself. Each layer plays its own state machine, and the layers are mixed in order, the
  first at the bottom. A new graph has one, the **Base Layer**.
- **State machines**: each layer's graph of states and transitions.
- **Sub-state machines**: a state that holds a state machine of its own, to keep big graphs tidy (all of a
  character's attacks in one Combat state, for example).
- **Blend trees**: a state that mixes several clips by parameters (idle, walk and run by Speed). See
  [Blend trees](blend-trees.md).

The Graph panel shows one tab per layer above the graph, and a **Layers** tab for the list of layers. The tab with
a check mark is the one open. Double-click a sub-state machine to go into it; the path above the graph takes you back
out.

## States

Each state plays one clip (a **Blend Tree** state mixes several instead: see [Blend trees](blend-trees.md)). Add one with Space (or right-click > **Add Node...**) and pick **State**, then select it
to set its fields in Properties:

| Field | Default | Description |
| --- | --- | --- |
| Name | State | Its name: the one scripts and `Play` use. Names must be unique in a state machine. |
| Clip | none | The `.anim` it plays. A state with no clip holds the pose of the layers below it. |
| Speed | 1 | Plays its clip faster (2), slower (0.5) or backwards (-1). |
| Speed Parameter | none | A float parameter that multiplies Speed, so a walk can follow how fast the character goes. |
| Loop | As Clip | **As Clip** follows the clip's own Loop setting; **Loop** and **Once** override it. |
| Cycle Offset | 0 | Where in the clip it starts, as a fraction of its length (0.5 starts half way). |
| Behaviors | | Scripts told when the state starts, updates and ends (see [State behaviors](#state-behaviors)). |

Every state machine also has three nodes of its own:

- **Entry**: where the state machine starts. Link it to the first state. When it has several links, the first
  one whose conditions pass wins, and the last one with no conditions is the fallback.
- **Any State**: its transitions are checked from every state in the machine. Use it for things that can happen at
  any time, such as getting hit.
- **Exit**: leaves a sub-state machine, which goes on through the parent's transitions from the sub-state machine
  node. In a layer's own state machine, Exit starts it over from Entry.

## Transitions

Drag from the edge of one state to another to make a **transition**. Several transitions can go from one state to
the same other one (with different conditions). Select the arrow to set it up:

| Field | Default | Description |
| --- | --- | --- |
| Has Exit Time | on | Waits for the clip to reach Exit Time before it goes. |
| Exit Time | 0.75 | When it may go, as a fraction of the clip (1 is the end; 2.5 is half way through the third loop). A looping clip goes at the next time it passes this point. |
| Duration | 0.25 | How long the blend to the next state takes. |
| Fixed Duration | on | Duration is in seconds. Off makes it a fraction of the clip it leaves. |
| Offset | 0 | Where the next state's clip starts, as a fraction of its length. |
| Interruption | None | Which transitions may cut in while this one blends: from the state it leaves (**Source**), the state it goes to (**Destination**), or both in either order. |
| Ordered Interruption | on | With Source, only transitions ahead of this one in the state's order may cut in. |
| Can Transition To Self | off | For Any State transitions: whether it may start its own state again while that state plays. |
| Priority | 0 | Higher goes first when several transitions could go at once. Equal priorities keep the order they were made in. |
| Conditions | | All of them must pass for it to go. |

A transition goes when its conditions all pass and, if it has exit time, the clip has reached it. A transition with
no conditions needs exit time (otherwise it would go at once, every time). Any State transitions are checked before
the state's own.

Each condition tests one parameter:

| Parameter type | Tests |
| --- | --- |
| Float | Greater, Less |
| Int | Greater, Less, Equals, Not Equal |
| Bool | Is True, Is False |
| Trigger | Is set (a trigger is used up by the transition it starts) |

A state's clip can also be a [sprite animation](sprite-animation.md), so a 2D character's graph is made the same way.
Sprites don't blend, so transitions between sprite animations switch half way through; give them a Duration of 0.

## Parameters

Parameters are the values your scripts set. Open the **Layers** tab with nothing selected to see the graph's
parameters in Properties: add one, name it and give it a type and default value. Every layer and state machine in
the file shares the same parameters.

| Type | Use it for |
| --- | --- |
| Float | Amounts that change smoothly: speed, aim angle. |
| Int | Small numbers: a weapon slot, a combo step. |
| Bool | On or off for a while: crouching, on the ground. |
| Trigger | Something that happens once: jump, attack. It stays set until a transition uses it. |

Mark a parameter **Exposed** to show it on every Animator that plays the graph. Values you set there in the
inspector are saved with that object, so two guards can share one graph with different starting values.

## Layers

Select a layer in the **Layers** tab (or open its tab with nothing selected) to set it up:

| Field | Default | Description |
| --- | --- | --- |
| Name | | The layer's name, used by `GetLayerIndex` and `SetLayerWeight`. |
| Weight | 1 | How much it counts, from 0 to 1. Scripts can change it while the game runs. |
| Mask | none | An [avatar mask](retargeting.md#role-sets-and-masks) (`.mask`) that limits the layer to some bones: a wave that only moves the arms. |
| Blending | Override | **Override** replaces the layers below, by Weight. **Additive** adds its clips' motion on top of them (a breathing layer, a flinch). An additive clip's motion is how far it moves from its first frame. |
| Sync With | none | Plays another layer's states with this layer's own clips: a hurt layer that walks, runs and idles the same way as the base layer, with limping clips. A synced layer has no states of its own: select a state of the layer it follows, then set **Clip** for this layer. |

## State behaviors

A **state behavior** is a script that runs while a state plays. Make one by subclassing `StateBehavior`, then add it
to a state's **Behaviors** list in Properties.

```csharp
using Mantra.Engine;

// Plays footstep sounds while the walk state runs, and stops them when it ends.
public class Footsteps : StateBehavior
{
    public override void OnEnter(Animator animator, AnimatorStateInfo state) =>
        Debug.Log($"{animator.GameObject.Name} starts {state.Name}");

    public override void OnUpdate(Animator animator, AnimatorStateInfo state)
    {
        // state.NormalizedTime counts the clip's loops: 2.5 is half way through the third.
        if (state.LoopCount > 3)
            animator.SetBool("Tired", true);
    }

    public override void OnExit(Animator animator, AnimatorStateInfo state) =>
        Debug.Log($"{animator.GameObject.Name} leaves {state.Name}");
}
```

## Watching and previewing

**Preview** on the Graph panel's toolbar opens the **Animator Preview** beside the Console. It plays the graph on
the graph's preview model (set **Preview Model** with nothing selected in the Layers tab; without one it uses the
model of the first clip it finds). Its column has a row for each parameter, so you can drag Speed or set a trigger
and see the graph move. Edits to the graph take effect in the preview at once.

### Trying hands, feet and looking

Under **Inverse Kinematics** in the same column you can try out what [Limb IK](limb-ik.md), [Look At](look-at.md) and
[Foot Placement](foot-placement.md) do on top of the graph's animation:

- **Hands** and **Feet** give a hand or foot a yellow dot to reach for, and **Look** gives the head one. Drag the dots in
  the view. Dragging anywhere else still turns the view.
- **Floor** shows a floor that the feet stand on, and **Slope** tilts it.

This is only for trying: nothing is saved, and your characters need the components themselves. The model needs an
[avatar](retargeting.md).

### In Play mode

In Play mode, the Graph panel follows the selected object's Animator: the playing state glows, with a bar for how far
its clip has got, and the transition blending now pulses. Click **Watching** on the toolbar to pick another
Animator that plays the graph. Properties shows each layer's state and the Animator's parameters while the game plays, and you can
change them there.

## Animator variants

An **Animator variant** (`.animvariant`) plays an Animator graph with some clips swapped: one graph for every
character in a crowd, with each kind of character playing its own walk. Make one with **Create > Animation >
Animator Variant**, pick its **Animator**, then pick a replacement for any clip the graph uses. Clips you don't swap
play as they are. Give the variant to an Animator's **Controller** field like a graph. Changes to the graph reach
all its variants.

## Scripting

```csharp
using System.Numerics;
using Mantra.Engine;

// Drives an Animator graph that has a Speed float, a Grounded bool and a Jump trigger.
public class CharacterAnimation : Component
{
    private Animator? _animator;
    private Vector3 _last;

    protected override void Start()
    {
        _animator = GameObject.GetComponent<Animator>();
        _last = Transform.Position;
        if (_animator is not null)
            _animator.StateEntered += (layer, state) => Debug.Log($"Layer {layer} entered {state}");
    }

    protected override void Update()
    {
        if (_animator is null || Time.DeltaTime <= 0f)
            return;

        Vector3 moved = Transform.Position - _last;
        _last = Transform.Position;
        _animator.SetFloat("Speed", new Vector2(moved.X, moved.Z).Length() / Time.DeltaTime);
        _animator.SetBool("Grounded", Transform.Position.Y <= 0.01f);

        if (Input.Action("Jump").WasPressedThisFrame)
            _animator.SetTrigger("Jump");

        // Fade the upper-body layer in while aiming.
        int upper = _animator.GetLayerIndex("Upper Body");
        if (upper >= 0)
            _animator.SetLayerWeight(upper, Input.Action("Aim").IsPressed ? 1f : 0f);

        if (_animator.GetCurrentState().Is("Land") && _animator.GetCurrentState().NormalizedTime > 0.9f)
            Debug.Log("Landed");
    }
}
```

| Member | Description |
| --- | --- |
| `SetFloat`, `SetInt`, `SetBool` (and `Get...`) | Set or read a parameter by name. |
| `SetTrigger(name)`, `ResetTrigger(name)` | Set a trigger, or clear one no transition has used yet. |
| `Parameter(name)` | An `AnimatorParameter` to keep and set each frame without looking the name up again: `.Float`, `.Int`, `.Bool`, `.Trigger()`. |
| `HasParameter(name)` | Whether the graph has it. |
| `Play(state, time, layer)` | Goes straight to a state, by its name (or full name, `Combat.Slash`, for one in a sub-state machine). A `.anim` path plays that clip instead. |
| `CrossFade(state, duration, time, layer)` | Blends to a state over `duration` seconds. |
| `GetCurrentState(layer)`, `GetNextState(layer)` | An `AnimatorStateInfo`: `Name`, `FullName`, `NormalizedTime`, `Length`, `Speed`, `Loop`, `LoopCount`, and `Is(name)`. `GetNextState` is the state a transition blends to (not valid when none is). |
| `IsLayerInTransition(layer)`, `GetTransitionProgress(layer)` | Whether a layer is blending, and how far (0 to 1). |
| `LayerCount`, `GetLayerName`, `GetLayerIndex` | The graph's layers. |
| `GetLayerWeight`, `SetLayerWeight` | A layer's weight, by index or name. |
| `StateEntered`, `StateExited` | Events with the layer index and the state's full name. |

Scripts set parameters during `Update`; the Animator runs its graph after every `Update` and before `LateUpdate`,
like clips.

## Builds

A build takes the Animator graphs and variants your scenes and prefabs reference, and every clip they use.
