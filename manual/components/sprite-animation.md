# Sprite animation

A **sprite animation** flips a sprite through pictures, like the pages of a flipbook: a robot's walk cycle, a coin
spinning, a torch flickering. It is an [animation clip](animator.md) (a `.anim` file) whose frames are sprites cut from
a [sprite sheet](../editor/sprite-editor.md) instead of moving bones, so the [Animator](animator.md) plays it like any clip:
on its own, or as a state of an [Animator graph](animator-graphs.md) with parameters and transitions, exactly as a 3D
character's clips are.

## Making one

There are three ways to start one. Each makes a `.anim` file at 12 frames a second, which you can change afterwards.

- **From the Sprite Editor.** Select one sprite of a run of frames and click **Make Animation**. It takes that sprite
  and every sprite named like it apart from a number at the end, in the sheet's order: selecting `Walk 2` makes
  `Walk.anim` from `Walk 1` to `Walk 4`. A sheet cut with **Slice** names its sprites this way already; rename them in
  the Sprite Editor to group them (`Idle 1`, `Idle 2`, `Walk 1`...). The new clip goes beside the picture.
- **From the Assets panel.** Right-click a picture and choose **Create > Animation > Sprite Animation**: the clip has
  every sprite of the picture, in order (or the whole picture, when it isn't cut). Select several pictures first to
  make one frame of each, in the order of their names (`Jump 1.png`, `Jump 2.png` ... `Jump 10.png`), for frames that
  were exported as separate files.
- **From a script**, with `AnimationClip.Flipbook` (see [Scripting](#scripting)).

## Editing one

Select a sprite animation in the Assets panel. Properties shows a preview that plays it (Pause stops it on a frame),
then its settings and its frames:

| Setting | Description |
| --- | --- |
| Frame Rate | Frames shown each second. Changing it keeps the frames and makes the clip longer or shorter. |
| Loop | Whether it starts over at the end. Off holds its last frame (a death, a door opening). |
| Speed | Plays it faster (2), slower (0.5) or backwards (-1), on top of the frame rate. |
| Object | Which object's sprite it flips, from the object with the Animator: empty for that object itself, a child's name, or a path such as `Body/Head`. |
| Frames | The frames in order. Each row shows its sprite and lets you pick another, move it up or down, show it twice (**+**, to hold it longer) or remove it (**x**). **Add Frame** adds the sprite after the last one; **Use Whole Sheet** replaces the frames with every sprite of the picture. |

Frames are shown for the same time each, one frame at the frame rate. To hold a frame longer, repeat it. Every change
is saved at once and can be undone.

A frame can come from any picture, so frames exported as separate pictures work as well as a sheet. When the frames
don't all share one picture, each row shows its picture too.

## Playing it

Give the object with the **Sprite Renderer** an **Animator** (**Add Component > Animation > Animator**) and pick the
clip as its **Clip**. It plays when the game starts. A UI **Image** plays sprite animations the same way, for
animated icons and buttons.

For a character with several animations, make an [Animator graph](animator-graphs.md): **Create > Animation >
Animator**, add a state for each sprite animation, link them with transitions, and drive them with parameters from
your scripts (a `Speed` float that switches Idle and Walk, an `Attack` trigger...). Put the graph in the Animator's
**Controller**. Everything on the Animator graphs page works for sprites: sub-state machines, Any State, exit times,
layers, and variants that swap one character's animations for another's. Click **Preview** in the graph's toolbar to
watch it on the sprite in the Animator Preview, with its parameters beside it, without entering Play.

Sprites don't blend, so a transition between two sprite animations switches at its half-way point. Most 2D games use
transitions of no time: set the transition's **Duration** to 0.

On a graph with [layers](animator-graphs.md#layers), a layer's frames show where the layer counts for at least half
(its weight, times its mask's weight for that object); later layers are on top. An upper layer can play a blink on a
`Face` child while the base layer walks the body.

One clip can also move objects and flip sprites at once (a hop that rises and changes frame), when it is built in a
script with both kinds of tracks.

## Builds

A sprite animation names its pictures by asset ID, so a build that takes the clip takes its pictures too.

## Scripting

| Member | Description |
| --- | --- |
| `AnimationClip.Flipbook(name, texture, sprites, frameRate = 12, loop = true)` | A clip that shows `sprites` (sprite names of `texture`) one after another on the animated object. |
| `AnimationClip.Create(name, tracks, spriteTracks, length = null, loop = true, frameRate = 30, speed = 1)` | A clip that moves objects (`tracks`) and flips sprites (`spriteTracks`). Either list may be empty. |
| `clip.SpriteTracks` | The clip's sprite tracks (none for a clip from a model). |
| `clip.FindSpriteTrack(path)` | Which sprite track flips the object at `path`, or -1. |
| `clip.SampleSprite(track, time, out frame)` | The frame a sprite track shows at `time` seconds, wrapped or held like the clip. |
| `new SpriteTrack(path, frames)` | A track of `SpriteFrame`s for the object at `path` (`""` for the animated object). |
| `SpriteTrack.Flipbook(texture, sprites, frameRate, path = "")` | A track showing `sprites` one after another, each for one frame. |
| `track.Frames`, `track.IndexAt(time)`, `track.TryGetFrame(time, out frame)` | Its frames in time order, and which one shows at a time. |
| `SpriteFrame(Time, Texture, Sprite)` | From `Time` seconds, show sprite `Sprite` of picture `Texture` (`""` sprite: the whole picture). |

The Animator writes the frame to the object's `SpriteRenderer` (or `Image`) `Texture` and `Sprite` after every
script's `Update`, so a script that sets `Sprite` itself is overridden while a clip flips that object.

## Example: a robot that walks and idles

The robot has a Sprite Renderer, an Animator whose Controller is a graph with an `Idle` and a `Walk` state, and a
float parameter `Speed`: Idle goes to Walk when `Speed` is over 0.1, and back when it is under.

```csharp
using System.Numerics;
using Mantra.Engine;

// Moves left and right with the Move action, tells the Animator how fast, and faces the way it walks.
public class RobotWalker : Component
{
    public float WalkSpeed { get; set; } = 3f;

    private Animator? _animator;
    private SpriteRenderer? _sprite;

    protected override void Start()
    {
        _animator = GameObject.GetComponent<Animator>();
        _sprite = GameObject.GetComponent<SpriteRenderer>();
    }

    protected override void Update()
    {
        float move = Input.Action("Move").ReadVec2().X;   // -1 (left) to 1 (right)
        Transform.Position += new Vector3(move * WalkSpeed * Time.DeltaTime, 0f, 0f);

        _animator?.SetFloat("Speed", MathF.Abs(move));
        if (MathF.Abs(move) > 0.1f && _sprite is not null)
            _sprite.FlipX = move < 0f;   // the frames face right; flip them to face left
    }
}
```

## Example: a coin that spins, then bursts once when collected

```csharp
using Mantra.Engine;

// Spins while waiting; when collected, plays a burst that does not loop, then removes the coin.
public class Coin : Component
{
    [Asset(".anim")] public string Spin { get; set; } = "";
    [Asset(".anim")] public string Burst { get; set; } = "";

    private Animator? _animator;
    private bool _collected;

    protected override void Start()
    {
        _animator = GameObject.GetComponent<Animator>();
        _animator?.Play(Spin);
    }

    public void Collect()
    {
        if (_collected || _animator is null)
            return;
        _collected = true;
        _animator.Play(Burst);
    }

    protected override void Update()
    {
        if (_collected && _animator is { IsFinished: true })
            GameObject.Destroy();
    }
}
```

## Example: a flipbook made in code

```csharp
using Mantra.Engine;

// Flickers a torch through the sprites of its sheet, with no .anim file: "Torch 1" to "Torch 4", six a second.
public class TorchFlicker : Component
{
    [Asset(".png")] public string Sheet { get; set; } = "";

    protected override void Start()
    {
        AnimationClip clip = AnimationClip.Flipbook("Flicker", Sheet, ["Torch 1", "Torch 2", "Torch 3", "Torch 4"], frameRate: 6f);
        Animator animator = GameObject.GetComponent<Animator>() ?? GameObject.AddComponent<Animator>();
        animator.Play(clip, time: System.Random.Shared.NextSingle() * clip.Length);   // torches side by side don't flicker together
    }
}
```
