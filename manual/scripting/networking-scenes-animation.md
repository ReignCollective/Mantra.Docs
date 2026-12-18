# Scenes and animation

Once a [networked game](networking.md) has more than one level, the server needs to move every player to the next one
together. Its characters also need to look the same on every machine. This page covers both:

- [Changing scenes](#changing-scenes): the server loads and unloads scenes, and every client follows.
- [Animation](#animation): a **Network Animator** shows an [Animator](../components/animator.md) the same on every
  machine, in step with the object's movement.

## Changing scenes

The server decides which scenes are loaded. When it changes them, every client follows, and players who join later get
the same scenes. Only a running server can make these calls:

| Call | What happens |
| --- | --- |
| `Network.ChangeScene(scene)` | Unloads every scene except the [Network Manager's](#keep-the-network-manager-in-a-scene-of-its-own), on the server and every client. Then loads `scene` and makes it the active scene. |
| `Network.LoadScene(scene)` | Loads `scene` on top of the scenes already loaded, for everyone. |
| `Network.UnloadScene(scene)` | Unloads `scene`, for everyone. |

They take a `SceneReference`, so a script can have a scene dragged into its slot. Scenes load in the background on
every machine, so the game keeps running for everyone already there (see
[Loading scenes](loading-scenes.md)). `ChangeScene` and `LoadScene` return the server's own load, a `SceneLoad`, to
follow or `await`:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// On the server: moves everyone to the arena, then fills it.
public class Rounds : Component
{
    public SceneReference Arena { get; set; }   // drag the arena's scene in
    public GameObject? Crate { get; set; }      // a prefab in the Network Manager's Spawnable Prefabs

    public async void StartRound()
    {
        if (!Network.IsServer)
            return;

        SceneLoad load = Network.ChangeScene(Arena);
        await load;                             // the server's own copy is in, and is the active scene
        if (load.Error is not null || Crate is null)
            return;

        Network.Spawn(Crate, new Vector3(0, 1, 0), Quaternion.Identity);
    }
}
```

Spawn a level's objects after `await load`. Until then the old scene is still the active one, and objects spawned
there would go with it.

### Keep the Network Manager in a scene of its own

Mantra has no way to keep single objects alive across scene changes. Instead, `ChangeScene` keeps the scene the
**Network Manager** is in, and everything in it:

- **Put the Network Manager in a start scene of its own**, with your menus and anything else every level needs. Change
  levels with `ChangeScene`.
- **Players' objects are made in the Network Manager's scene**, so they stay when the level changes. Move them to the
  new level's start points after `await load`.
- **Other spawned objects are made in the active scene**, so they go with it. Every client puts its copy in the same
  scene as the server's.
- **If the Network Manager is in a level**, that level stays loaded when you change scene. With no Network Manager
  loaded at all, every scene is unloaded, and the Console warns: *Networking: changing to Arena with no Network
  Manager loaded, so every scene is unloaded, and clients unload all of theirs.*

### On clients

- A client loads the server's scenes in the background, so it keeps running and can show a loading screen.
  `Network.Session.IsLoadingScene` is `true` meanwhile, and `World.Loading` has the loads, with their progress.
- What the server sends meanwhile waits until the scenes are in, then plays in order. So the new scene's networked
  objects are there to be matched with the server's, and nothing arrives early.
- Objects that move don't send their movement to a loading client. Once it's done, it gets where everything is.
- Networked objects set to **Hide** in a new scene stay hidden until a player comes near (see
  [Coming into sight](networking-large-worlds.md#coming-into-sight-and-going-out-of-it)).

```csharp
using Mantra.Engine;
using Mantra.Networking;

// On a client: shows a loading screen while the server's scenes load.
public class NetworkLoadingScreen : Component
{
    public GameObject? Screen { get; set; }
    public Image? Bar { get; set; }   // a Filled image

    protected override void Update()
    {
        bool loading = Network.Session?.IsLoadingScene == true;
        Screen?.SetActive(loading);
        if (loading && Bar is not null && Scene.World.Loading.Count > 0)
            Bar.FillAmount = Scene.World.Loading[0].Progress;
    }
}
```

### Waiting for every player

On the server, `NetworkClient.IsLoadingScene` says whether a client is still loading, and the session's
`ClientLoadedScene` event runs each time one finishes. For example, start the round once everyone is in:

<!-- fragment -->
```csharp
session.ClientLoadedScene += client =>
{
    if (session.Clients.All(c => !c.IsLoadingScene))
        StartCountdown();
};
```

In the editor, the Game view's **Stats** show it too: *Server, 2 clients (1 loading)*, and on a client *Client 1,
loading a scene*.

### Players who join later

A client that joins after scenes changed gets the same scenes, in order, before anything else: the scene the server
changed to, then each scene it loaded on top. It loads them like any other client, and `ClientLoadedScene` runs when
it's done.

### Rules

- **One copy of each scene.** `LoadScene` refuses a scene that's already loaded, because the objects of two copies
  would have the same network ids. `ChangeScene` to the scene you're in reloads it.
- **The same build everywhere.** A client that doesn't have a scene the server loaded leaves, with the reason
  `ProtocolError` and the message *The server loaded the scene Scenes/Arena.scene, which this game doesn't have. Both
  need the same build of the game.*
- **The server is in charge.** A client can still load scenes of its own with `World.LoadScene`, such as a menu over
  the game. They aren't networked, and the server's next `ChangeScene` unloads them, so keep what a client needs
  through scene changes in the Network Manager's scene.

## Animation

Add **Networking > Network Animator** to a networked object with an **Animator**, and its animation plays the same on
every machine. The machine that drives the Animator (the server, or the player who owns the object) sets its
parameters as usual, and the others follow.

| Property | Default | What it does |
| --- | --- | --- |
| **Animator** | Empty | The Animator it sends. Empty: the one on this object, or else the first one under it. |
| **Authority** | Server | Who drives the Animator. **Server**: the server sets its parameters and clients show them. **Owner**: the client that [owns](networking.md#owners) the object does, and the server passes them on. While the server owns it, the server drives it. |

`HasAuthority` is `true` on the machine that drives the Animator. Every machine runs the same
[Animator graph](../components/animator-graphs.md): the one the prefab or the scene has.

### What travels

- **Parameters** (Float, Int and Bool) travel by themselves. Set them on the Animator, on the machine that drives it.
  Changes are sent once a network tick, and cost a few bytes each. Floats travel rounded to three decimal places.
- **Triggers** go through the Network Animator: `SetTrigger(name)` and `ResetTrigger(name)`. A trigger set on the
  Animator itself works only on that machine, because a transition can use it up before it would be sent.
- **States played from scripts** go through it too: `Play(state, layer)` and `CrossFade(state, duration, layer)`, by
  the state's name ("Slash") or full name ("Combat.Slash"). Only states of the Animator graph can be played this way,
  not clip files.

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// On a player prefab with a Network Object, a Network Transform and a Network Animator (both Authority: Owner).
public class HeroAnimation : NetworkBehaviour
{
    private Vector3 _last;

    protected override void Update()
    {
        if (!IsOwner)
            return;   // other players' animation comes through the Network Animator

        Animator? animator = GameObject.GetComponent<Animator>();
        NetworkAnimator? networked = GameObject.GetComponent<NetworkAnimator>();
        if (animator is null || networked is null || Time.DeltaTime <= 0f)
            return;

        float speed = Vector3.Distance(Transform.Position, _last) / Time.DeltaTime;
        _last = Transform.Position;
        animator.SetFloat("Speed", speed);           // a parameter: it travels by itself
        if (Input.Action("Jump").WasPressedThisFrame)
            networked.SetTrigger("Jump");            // a trigger: through the Network Animator
    }
}
```

Only the machine that drives the Animator can call `SetTrigger`, `ResetTrigger`, `Play` and `CrossFade`. Anywhere else
they throw an `InvalidOperationException`. The server is the exception: it can also trigger and play states on an
Animator an owner drives, such as **Die** when the player loses. Outside a session they just play here, so the same
script works in a single-player game.

### In step with movement

A client shows other machines' objects a little in the past (see
[Smooth on every machine](networking.md#smooth-on-every-machine)). Parameters, triggers and played states wait for the
same moment before they play. So animation and movement line up: a jump starts as the character leaves the ground, not
a tenth of a second before. An owner that drives its own Animator plays everything at once.

### Players who start seeing it

A client that joins, or that an object [comes into sight of](networking-large-worlds.md#who-gets-what), gets its
parameters and the state each layer is in. It plays each state part way through, as far as the server's was at the
moment the client shows. So a character that has been running for a while doesn't start from **Idle**, and a long
emote doesn't start over.

### Owner authority

With **Owner** authority, a player's own client drives its character's Animator, so its animation answers at once:

- The owner sends its parameters to the server when they change, at most once a network tick. Its triggers and
  played states go to the server as they happen.
- The server checks what arrives (the right number of parameters, real numbers, no triggers among them), sets its own
  Animator and passes it on to the other clients.
- What comes back to the owner is ignored, so its Animator isn't pulled back.

Use the same **Authority** on the object's Network Transform, so the player that moves a character also animates it.

### What isn't sent

- **Layer weights** set from scripts with `SetLayerWeight`.
- **Calls on the Animator itself**: its `Play`, `CrossFade` and `SetTrigger` work only where they're called. Use the
  Network Animator's.
- **A different Animator graph** set while the game plays. Every machine keeps the one it started with.
