# Root motion and animation events

Two things a clip can do besides posing a character:

- **Root motion**: the clip moves the character itself. A walk whose hips go forward 1.2 m a second walks the
  character forward at exactly that speed, so its feet never slide.
- **Animation events**: the clip calls a method of the character's scripts at a moment you pick. A footstep sound at
  each foot's plant, a hit that lands on the frame the sword swings through.

Both are saved in the clip's `.anim` file and edited in its Properties. This page also covers what keeps many
animated characters cheap: [culling characters no camera sees](#culling-off-screen-characters), posing them on
several threads, and packed clips.

## Root motion

The **root** of a clip is the highest object it moves: the hips of a character (not the character's own object). Its
movement has three parts, and each clip says, for each part, whether it stays in the animation or moves the character:

| Part | What it is |
| --- | --- |
| Horizontal | Moving across the ground: the root's X and Z. |
| Height | Moving up and down: a jump, climbing a step. |
| Rotation | Turning about the up axis. |

| Mode | What it does |
| --- | --- |
| **Bake Into Pose** (default) | The movement stays in the animation. The body moves; the character's object stays where it is. |
| **Extract** | The movement leaves the animation and moves the character's object instead. The root holds the place it has on the clip's first frame, and the object goes where the root would have gone. |

Set them under **Root Motion** in the clip's Properties (select the `.anim` file in the Assets panel). For a walk or a
run, extract Horizontal and Rotation and keep Height in the pose (the hips bob, the character's object stays on the
ground).

Then turn on **Apply Root Motion** on the character's [Animator](animator.md#the-animator). It moves the object:

- through its **Character Controller**, if it has one: the controller walks at the clip's speed, so walls stop it and
  it climbs slopes and steps as when a script moves it. Gravity keeps it on the ground: a clip's height does not lift
  it. The clip's turns turn the object.
- else through its **Rigidbody**: a dynamic body gets the clip's speed across the ground (and keeps its falling speed,
  unless the clip extracts its height); a kinematic body is moved and turned to where the clip takes it.
- else by its **Transform**.

With Apply Root Motion off, clips play as made, extracted parts included: the body walks away from the object and
jumps back when the clip loops.

The movement is measured in the character's own space and follows it: a character turned to face east walks east,
and a character scaled up twice takes twice as long strides. Root motion goes on through loops, crossfades (blended
from one state's to the next's), [blend trees](blend-trees.md) (each clip's movement mixed by how much it counts) and
[retargeting](retargeting.md) (the hips' movement is scaled to the character like the rest of the pose). Clips played
backwards walk backwards.

### Taking the movement in a script

A script on the Animator's object with an `OnAnimatorMove` method gets the movement instead (whether Apply Root Motion
is on or not), to use as it likes:

```csharp
using System.Numerics;
using Mantra.Engine;

// Moves the character by its animation, but only half as far while it is carrying something.
public class CarefulMover : Component
{
    public bool Carrying { get; set; }

    public void OnAnimatorMove(Vector3 deltaPosition, Quaternion deltaRotation)
    {
        float share = Carrying ? 0.5f : 1f;
        Transform.Position += deltaPosition * share;
        Transform.Rotation = Quaternion.Slerp(Quaternion.Identity, deltaRotation, share) * Transform.Rotation;
    }
}
```

`deltaPosition` is the frame's movement in world space; `deltaRotation` the frame's turn, in world space (the new
rotation is `deltaRotation * rotation`). The Animator's `DeltaPosition` and `DeltaRotation` hold the last frame's,
for any script that wants to know how fast the animation walks.

## Animation events

An event is a moment of a clip with the name of a method. When the clip plays past it, the Animator calls the public
method with that name on every component of its object (the object the Animator is on), and raises its `EventFired`
event. The method can take:

- nothing,
- the value the event passes: a `float`, an `int` or a `string` (a word, or an asset path such as a sound),
- or the `AnimationEvent` itself (its `Time`, `Function` and values).

```csharp
using Mantra.Engine;

// Plays a footstep sound at each event named "Footstep" (the event passes the sound's path).
public class Footsteps : Component
{
    public void Footstep(string sound)
    {
        if (GameObject.GetComponent<AudioSource>() is { } source)
        {
            source.Clip = sound;
            source.Play();
        }
    }
}
```

The method does not have to be a script's own: an event named `Emit` that passes the int 16 calls a Particle System's
`Emit(16)` on the character, a puff of dust at the step, with no code at all.

### Editing events

Select the clip in the Assets panel. Under the player's timeline, a strip shows each event as a mark:

- **Double-click** the strip to add an event there (or click **Add Event** to add one at the time the player shows).
- **Drag** a mark to move its event.
- **Click** a mark to pick it: the player jumps to it, and the **Events** fields above show it: **Time**, **Method**
  (the method's name), **Passes** (None, Float, Int or String) and **Value**. **Remove Event** takes it out.

Every change is one undo step. An imported clip keeps its events when you export its FBX again.

### When events fire

- Once each time the clip plays past them: every loop, in the order of their times, even when a slow frame jumps
  over several (each is called once), and backwards when the clip plays backwards.
- An event at the very start fires when the clip starts; one at the very end of a clip that does not loop fires once,
  when the clip gets there.
- During a crossfade, only the state that counts more fires its events (the one being left for the first half, the
  new one for the second), so a footstep doesn't play twice. Turn on the Animator's **Both States Fire Events** to have
  both fire.
- A [blend tree](blend-trees.md) fires the events of the clip in it that counts most now.
- After the frame's pose is set, before `LateUpdate`.

An event whose method no component has is skipped, with one warning in the Console (none when a script listens to
`EventFired`).

```csharp
using Mantra.Engine;

// Counts the steps of the character's clips, whatever their events call.
public class StepCounter : Component
{
    public int Steps { get; private set; }

    protected override void Start()
    {
        if (GameObject.GetComponent<Animator>() is { } animator)
            animator.EventFired += fired =>
            {
                if (fired.Event.Function == "Footstep")
                    Steps++;
            };
    }
}
```

## Culling off-screen characters

Set the Animator's **Culling** to **Cull When Offscreen** and, while no camera sees the character, it stops posing its
bones: the costly part of animating it. Its time, states, transitions, events and root motion all go on, so when a
camera sees it again it is exactly where it should be, in the pose it should have. Its skinned meshes are not bent
again either while their bones stand still.

The Animator counts the character as seen when a sphere around its bones is inside any camera's view (or, in the
editor, the Scene view's while playing). The sphere leaves room for poses that reach out, but a character just out of
view may still cast a shadow into it: keep **Always Animate** (the default) for characters whose shadows matter.

## Many characters

- **Several threads**: each frame, every Animator first moves its states and fires its events, one by one; then the
  poses of all those that need posing are sampled and blended at once, on all the processor's cores; then they are
  written to the bones, one by one. Scripts (state behaviors, event methods, `OnAnimatorMove`) only ever run on the
  main thread. Nothing to set up: it starts at 8 Animators. The profiler shows the shared part as
  `Scene.Animation.Poses` inside `Scene.Animation`.
- **Packed clips**: a clip's frames are kept packed in memory, a rotation in 8 bytes instead of 16 and a position or
  scale in 8 instead of 12, within a millionth of a turn or of the distance it covers. Values that never change are
  kept once. The Mannequin's clips take about 55 to 65% of the memory they took.

## Scripting

| Property of `Animator` | Type | Default | Description |
| --- | --- | --- | --- |
| `ApplyRootMotion` | `bool` | `false` | Whether the clips' extracted root motion moves the object. |
| `Culling` | `AnimatorCulling` | `AlwaysAnimate` | `CullWhenOffscreen` stops posing bones while no camera sees the character. |
| `BothStatesFireEvents` | `bool` | `false` | During a crossfade, both states fire their events (otherwise the one that counts more). |
| `DeltaPosition` | `Vector3` | | The last frame's root motion, world space. Read only. |
| `DeltaRotation` | `Quaternion` | | The last frame's turn, world space. Read only. |
| `IsCulled` | `bool` | | Whether the last frame skipped posing because no camera saw it. Read only. |
| `EventFired` | `event Action<AnimationEventFired>` | | Raised for each event, with the event, its clip and its layer. |
| `AdditionalViews` (static) | `List<CameraView>` | | Views that count as seeing characters besides the cameras (the editor adds the Scene view). |

| Property of `AnimationClip` | Type | Description |
| --- | --- | --- |
| `RootMotion` | `RootMotionSettings` | `Horizontal`, `Height` and `Rotation`, each `RootMotionMode.Bake` or `Extract`. `RootMotionSettings.Walk` extracts Horizontal and Rotation. |
| `Events` | `IReadOnlyList<AnimationEvent>` | The clip's events, in time order. |

Both can be set on clips made in code:

```csharp
using System.Numerics;
using Mantra.Engine;

// A clip made in code that slides its "Body" child forward 2 m a second, walking the character by root motion,
// with a "Step" event half way through each second.
public class Glider : Component
{
    protected override void Start()
    {
        AnimationClip slide = AnimationClip.Create("Slide",
        [
            new AnimationTrack("Body", new Curve<Vector3>([0f, 1f], [Vector3.Zero, new Vector3(0f, 0f, 2f)]), null, null),
        ]);
        slide.RootMotion = RootMotionSettings.Walk;
        slide.Events = [new AnimationEvent { Time = 0.5f, Function = "Step" }];

        if (GameObject.GetComponent<Animator>() is { } animator)
        {
            animator.ApplyRootMotion = true;
            animator.Play(slide);
        }
    }

    public void Step() => Debug.Log("step");
}
```

In the `.anim` file they are saved as:

```json
"rootMotion": { "horizontal": "extract", "height": "bake", "rotation": "extract" },
"events": [ { "time": 0.42, "function": "Footstep", "string": "Sounds/Step.wav" } ]
```
