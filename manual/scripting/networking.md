# Networking

**Networking** lets players play together over a network. One program is the **server**: it runs the game and is in
charge of it. Players' games are **clients** that join the server. Networking is an
[official plugin](../editor/plugins.md), so a single-player game doesn't carry any of it.

It is being built in steps. Today a game can start a server, let players join it, choose who gets in, learn why a
connection ended, keep [networked objects](#networked-objects) and their values in step on every client, make
[calls between scripts](#calls-between-scripts), [move objects](#moving-objects) smoothly on every machine, and run as
a [dedicated server](#dedicated-servers) with no window. One player's game can also be the server while that player
plays, and players can find games on their local network: see [Hosting and finding games](networking-hosting.md).
Pressing **Play** in the editor can [start a whole session](#trying-it-in-the-editor): a server and up to four players. For big worlds and many players,
each player gets only what's near it: see [Large worlds and many players](networking-large-worlds.md). To move every
player to a new level, and show animation the same on every machine, see [Scenes and animation](networking-scenes-animation.md).
For a player's own movement that answers at once on a slow connection, and shots checked where the shooter saw their
target, see [Prediction and lag compensation](networking-prediction.md). To save a character for each player and know
them when they come back, see [Who a player is](networking-players.md).

## Turning it on

Open **Settings > Plugins**, tick **Networking**, and press **Reopen Project**. Then:

- Your scripts can use the `Mantra.Networking` namespace.
- The editor has a **Networking** menu, and **Settings > Networking** holds its settings.
- Builds carry it. They also carry its library, LiteNetLib, and its license notice.

Code that should compile only while Networking is on goes inside `#if MANTRA_PLUGIN_MANTRA_NETWORKING`.

## Trying it in the editor

With Networking on, the Game view has three more controls, after **Maximize on Play**:

| Control | Choices | What **Play** does |
| --- | --- | --- |
| **Play As** | **Play as Client** (the default), **Play as Server**, **Play as Host**, **Networking Off** | **Client:** starts your game's server in the background, with no window, and the editor joins it. **Server:** the editor is the server. **Host:** the editor is the server and a player too, as in a game a player [hosts](networking-hosting.md). **Off:** nothing; start a session from the [Networking menu](#starting-a-session-by-hand) or a script. |
| **Players** | 1 to 4 | **Client** and **Host:** the editor is player 1, and each other player gets a window. **Server:** each player gets a window. |
| **Lag** | Off, Wi-Fi, Mobile, Bad, Custom | Pretend network trouble on every player's connection. See [Trying a bad connection](#trying-a-bad-connection). |

To try two players:

1. Leave **Play as Client**, choose **2 Players** and press **Play**. The server and the window load your scene as it is
   saved, so Play asks to save it first when it has changes.
2. The Console shows the server's lines, marked `Server:`, such as
   `Server: Networking: server started on port 7777.` Then the editor joins: `Networking: joined 127.0.0.1:7777 as
   client 1.`
3. A window opens for player 2 and joins as client 2. Its lines are marked `Player 2:`.
4. Press **Stop**. The server stops and the window closes. Closing the editor does the same, and if the editor ever
   crashes, they close by themselves within a few seconds.

The players are your game as it would run from the project folder (see [Without a build](#without-a-build)), with the
plugins the project turns on. The first time, and after an engine update, the editor may first prepare the player
program, which takes a minute or two; the Console says so.

- **Logs:** warnings and errors from the server and the windows show in the Console at their own level. Each one also
  writes its whole log to `Library/Logs/` in the project: `Server.log`, `Player-2.log` and so on.
- **Port:** the server uses the project's **Port**, or another free one when something on this computer already uses
  it, such as a server you started yourself.
- **Changing them:** the three controls can't change while the game plays. They are saved with the project's
  **Settings > Networking > Testing in the Editor**.
- **Scenes without networking:** Play only starts a session in a scene that has a **Network Manager** or a
  **Network Object**. Other scenes, such as the Debug menu's test scenes, just play, with no server and no windows.
- **Benchmarks:** the Profiler's [benchmarks](../components/motion-path.md) never start a session, so there is no need
  to set **Play As** to **Off** first.

### The Network Test

**Debug > New Network Test** makes a ready-made scene to try this with, and opens it:

- A floor, a camera above it, and a **Network Manager** with two prefabs.
- **Network Test Player** is the Player Prefab. You move it with WASD or the arrow keys and shoot with Space or the
  left mouse button. It's tinted in its owner's color and flashes white when it's hit. Left alone for 3 seconds
  (**Idle (s)**), it walks a circle and shoots by itself, so a window you don't touch still plays. It's
  [predicted](networking-prediction.md), so it answers at once even with a **Lag** preset.
- Its shots are checked on the server with [lag compensation](networking-prediction.md#lag-compensation), against the
  other players' hitboxes where the shooter saw them, and a hit is logged:
  `Server: Network Test: client 1 hit client 2 (1 hit).`
- **Network Test Shot** is a Spawnable Prefab: a tracer that flies along the shot and stops at what it hit.

The server and the windows load saved files, so the scene is saved in `Assets/Scenes` as "Network Test" (or
"Network Test 2" and so on, when the name is taken), and its prefabs in `Assets/Network Test`. They are only there
while the test is open: when you open another scene, open another project or close the editor, they are deleted, and
the project never opens with the test scene next time. To keep it, save it under another name with
**File > Save As**. The two components aren't in the Add Component menu.

### Stats

The Game view's **Stats** button also shows the session, in its **Networking** group (click the group's name to fold
it):

| Line | What it shows |
| --- | --- |
| **Session** | `Server, 2 clients`, `Host (client 1), 2 clients`, `Client 1`, or `Connecting`. While clients load a [scene change](networking-scenes-animation.md#changing-scenes): `Server, 2 clients (1 loading)` or `Client 1, loading a scene`. |
| **Round trip** | Milliseconds a message takes to get there and back. On a server it's the slowest client's. |
| **Received**, **Sent** | Kilobytes a second, packet headers included. On a server it's all clients added up. |
| **Packet loss** | The share of packets lost on the way. |
| **Network objects** | How many networked objects this machine has. On a client, only those [relevant](networking-large-worlds.md#who-gets-what) to it. |

With [predicted](networking-prediction.md) objects, more lines show how far ahead a player runs and how often the
server corrects it. See [Stats](networking-prediction.md#stats).

### Owners in the Scene view

While the game plays, a selected networked object gets a ring in the Scene view in its owner's color: white for the
server, and a color of its own for each client. Its **Network Object** section in Properties says its network id, who
owns it, whether it's a player and, on a server, how many clients have it.

### Starting a session by hand

With **Networking Off**, press **Play**, then use the **Networking** menu:

1. Choose **Networking > Start Server**. The Console says `Networking: server started on port 7777.` and the
   server's [fingerprint](#your-own-servers).
2. In a second copy of the editor, or in a built copy of your game, press **Play** and choose
   **Networking > Start Client**. It joins the address in **Settings > Networking > Testing in the Editor > Connect To**
   (`127.0.0.1`, this computer, by default).
3. The server's Console says `Networking: Client 1 (127.0.0.1:...) joined.`, and the client's says
   `Networking: joined 127.0.0.1 as client 1.`
4. **Networking > Stop** ends the session. Stopping Play ends it too.

**Networking > Start Host** starts a [host](networking-hosting.md) instead of a server, and **Networking > Join LAN
Game** joins the first game of the project [found on the local network](networking-hosting.md#finding-games-on-the-local-network).

Two programs are the same game when they have the same **Game Name** (Settings > Project) and the same version. If the
Game Name is empty, it is the project folder's name, so a copy of a project in another folder counts as another game
until you set one.

## Starting from a script

`Network.StartServer()` and `Network.StartClient(address)` start a session in the world of the script that calls them,
using the project's Networking settings. `Network.StartHost()` starts a [host](networking-hosting.md): a server that is
also a player. Each playing world can have one session at a time. The address can be an IP
address or a host name, with `:port` at the end to use another port than the project's.

```csharp
using Mantra.Engine;
using Mantra.Networking;

// The buttons of a main menu: Host starts a server, Join joins one, Leave ends either.
public class MultiplayerMenu : Component
{
    public string Address { get; set; } = "127.0.0.1";

    public void Host()
    {
        NetworkSession server = Network.StartServer();
        server.ClientJoined += client => Debug.Log($"{client} joined.");
        server.ClientLeft += (client, info) => Debug.Log($"{client} left: {info.Message}");
    }

    public void Join()
    {
        NetworkSession session = Network.StartClient(Address);
        session.Connected += () => Debug.Log($"Joined as client {session.LocalClientId}.");
        session.Stopped += info => Debug.Log($"Not playing online any more: {info.Message}");
    }

    public void Leave()
    {
        Network.Stop();
    }
}
```

A client is connecting until the server lets it in. Then `Connected` runs. If it doesn't get in, `Stopped` runs instead
and says why. Every event runs on the main thread, inside the session's world, like `Update`.

| `Network` member | What it does |
| --- | --- |
| `StartServer(options)` | Starts a server. Clients can join from the next frame. Throws `NetworkException` if the port is in use. |
| `StartClient(address, options)` | Starts joining the server at `address`. |
| `Stop()` | Ends this world's session, if it has one. |
| `Session` | This world's session, or `null`. |
| `LocalClientId` | On a client: its id on the server. Otherwise 0. |
| `Spawn(...)`, `Despawn(gameObject)` | On a server: adds or removes a networked object everywhere. See [Spawning](#spawning). |
| `IsServer`, `IsClient`, `IsConnected` | Whether this world is a server, a client (joining or joined), or a client that has joined. |

`StartServer` and `StartClient` throw `InvalidOperationException` if the world already has a session, or if no world
is playing.

## The session

`NetworkSession` is one running server or client.

| Member | What it is |
| --- | --- |
| `IsServer`, `IsClient`, `IsHost` | Which one it is. A [host](networking-hosting.md#scripts-on-a-host) is both a server and a client. |
| `State` | `Connecting` (a client that hasn't been let in yet), `Running` or `Stopped`. |
| `Clients` | On a server: the clients that have joined, in the order they joined. Each has an `Id` (1, 2, 3...), its [`PlayerId`](networking-players.md), its `Address`, its `ConnectionData`, its `RoundTripTime`, its `PlayerObject` and `Kick(reason)`. |
| `MaxPlayers` | On a server or host: how many players can be in the game at once (**Max Players**), for a line such as "12 / 48 players". 0 on a client. |
| `LocalClientId` | On a client: its id on the server. |
| `LocalPlayerId` | On a client or host: [who its own player is](networking-players.md) to the server. |
| `ServerFingerprint` | What players' games [know the server by](#your-own-servers). |
| `Port` | The port it listens on or connects to. |
| `TickRate` | How many times a second the server sends the game's state. A client learns it from the server when it joins. |
| `Time` | The session's clock: the server's tick and time, also on clients. See [Smooth on every machine](#smooth-on-every-machine). |
| `PositionPrecision` | The step positions travel in, in meters. A client learns it from the server when it joins. |
| `Statistics` | Round trip time in milliseconds, bytes and packets sent and received, and packet loss. |
| `SpawnedObjects`, `FindObject(networkId)` | Its [networked objects](#networked-objects). |
| `LocalPlayer` | On a client: its own [player](#players), once it has arrived. |
| `StopReason` | Why it stopped, once it has. |
| `Stop()` | Ends it. A server's clients learn that the server stopped. A client's server learns that the client left. |

| Event | When it runs |
| --- | --- |
| `ClientJoining(request)` | On a server: someone asks to join and has passed the built-in checks. See [Choosing who gets in](#choosing-who-gets-in). |
| `ClientJoined(client)` | On a server: a client has joined. |
| `ClientLeft(client, info)` | On a server: a client has left, and why. |
| `Connected()` | On a client: the server has let it in. |
| `Stopped(info)` | The session has stopped, and why. It runs once. |

## Settings

**Settings > Networking** is saved in `ProjectSettings/NetworkSettings.json` and copied into builds.

| Setting | Default | What it does |
| --- | --- | --- |
| **Port** | 7777 | The UDP port a server listens on and clients connect to. |
| **Max Players** | 16 | How many clients a server lets in at once. |
| **Same Player** | Replace | What a server does when somebody joins who is already playing on it. See [The same player twice](networking-players.md#the-same-player-twice). |
| **Tick Rate** | 30 | How many times a second the server sends the game's state (1 to 128). Fast games use more, slow or very large ones less. |
| **Timeout (s)** | 10 | Seconds without hearing from the other side before a connection counts as lost. |
| **Message Limit** | 64 | The largest message, in kilobytes, a server takes from a client. A client that sends a larger one is disconnected. |
| **Call Limit** | 300 | How many calls a second a server takes from each client. A client that makes more is disconnected. See [The call limit](#the-call-limit). |
| **Position Precision (mm)** | 1 | The step [moving objects](#how-movement-travels) travel in. Larger steps send a little less, but objects can't show finer movement. The server's value counts. |
| **Interpolation (ticks)** | 2 | How many network ticks behind the newest state clients show objects that others move (0 to 10). More rides out worse networks, but shows things later. See [Smooth on every machine](#smooth-on-every-machine). |
| **Relevance** | On | Send each player only the objects relevant to it, such as those near it. See [Who gets what](networking-large-worlds.md#who-gets-what). |
| **Relevance Range (m)** | 400 | How near a player must be to get an object, for Network Objects whose own **Range** is 0. |
| **Grid Cell (m)** | 64 | The size of the squares the server sorts objects into, to find what's near each player quickly. |
| **Bandwidth Budget (KB/s)** | 64 | The most the server sends each player a second. 0: no limit. See [The bandwidth budget](networking-large-worlds.md#the-bandwidth-budget). |
| **Half Rate Beyond (m)**, **Quarter Rate Beyond (m)** | 100, 200 | Moving objects farther than these from a player go to it every 2nd or every 4th network tick. See [Far objects update less often](networking-large-worlds.md#far-objects-update-less-often). |
| **Transform History (s)** | 1 | How much of the past the server keeps for each Network Transform, for your own checks. See [Where things were](networking-large-worlds.md#where-things-were). |
| **Input Redundancy**, **Input Buffer (steps)**, **Correction Smoothing (s)** | 4, 2, 0.1 | How [predicted](networking-prediction.md) objects' inputs travel, and how corrections are smoothed. See [Settings](networking-prediction.md#settings). |
| **Max Rewind (s)** | 0.2 | How far back the server checks a shot, for [lag compensation](networking-prediction.md#max-rewind). |
| **LAN Discovery** | On | Servers and hosts answer players searching the local network. See [Finding games on the local network](networking-hosting.md#finding-games-on-the-local-network). |
| **LAN Port** | 7776 | The UDP port those searches use. It must differ from **Port**. |

To change them for one session, start from `NetworkOptions.FromSettings()` and pass the options to `StartServer` or
`StartClient`. The options also hold what isn't a setting:

| Option | What it does |
| --- | --- |
| `Password` | On a server: the password clients need to join (empty: anyone can join). On a client: the password it sends. The password itself is never sent, only proof of knowing it (see [Encryption](#encryption)). It's never a project setting, because project settings ship inside every copy of the game. |
| `ConnectionData` | On a client: up to 512 bytes the server reads before it lets the client in, such as a player name. It travels encrypted. |
| `ServerName` | On a server or host: its name in [searches of the local network](networking-hosting.md#naming-a-game) (empty: the computer's name). |
| `Conditions` | Pretend network trouble. See [Trying a bad connection](#trying-a-bad-connection). |
| `Transport` | How messages travel. By default this is UDP. |

## Choosing who gets in

A server checks each client before letting it in, and turns it away with a message when:

- it runs another game: *This server runs another game (Sky Raiders).*
- it runs another version of the game (the Version in Settings > Project), or a game made with another version of
  Mantra;
- the password is missing or wrong: *This server needs a password.* or *Wrong password.*
- the server is full: *The server is full (16 players).*
- its networked objects differ from the server's (see [When the session ends](#when-the-session-ends)).

Then `ClientJoining` runs, and your game can turn the client away too, with a message the player sees:

```csharp
using System.Text;
using Mantra.Engine;
using Mantra.Networking;

// Players join with a name. The server turns away empty, long and taken names.
public class PlayerNames : Component
{
    private readonly Dictionary<int, string> _names = new();

    public void Host()
    {
        NetworkSession server = Network.StartServer();

        server.ClientJoining += request =>
        {
            string name = Encoding.UTF8.GetString(request.ConnectionData.Span);
            if (name.Length is 0 or > 20)
                request.Refuse("Pick a name of 1 to 20 letters.");
            else if (_names.ContainsValue(name))
                request.Refuse($"Someone called {name} is already playing.");
        };

        server.ClientJoined += client => _names[client.Id] = Encoding.UTF8.GetString(client.ConnectionData.Span);
        server.ClientLeft += (client, info) => _names.Remove(client.Id);
    }

    public void Join(string address, string name)
    {
        NetworkOptions options = NetworkOptions.FromSettings();
        options.ConnectionData = Encoding.UTF8.GetBytes(name);
        Network.StartClient(address, options);
    }
}
```

A client already in can be sent away with `client.Kick("reason")`. The client's session stops with that reason.

## Encryption

Everything a server and its clients send each other is encrypted, from the password and `ConnectionData` to every call
and movement. There is nothing to turn on, and it can't be turned off.

- **Nobody on the way can read it**, such as others on the same Wi-Fi. Each connection has its own keys, which are
  thrown away when it ends, so a recording can't be read later either.
- **Nobody on the way can change it.** A message that was changed, made up or sent a second time is never delivered. If
  it was a reliable one, the connection ends with `ProtocolError`.
- **The password never leaves the player's computer.** The client only proves that it knows it.

It costs little: 16 to 19 bytes a message. In a test with 48 players on a 12 km map, each player received about 1 KB/s
more and sent about half a KB/s more, and the server's time per tick didn't change measurably.

What it doesn't do:

- **It doesn't know the right server on the first visit.** After that, players' games notice when
  [another server takes its place](#the-same-server-as-before). But the first time, somebody who controls the network, or gives
  a player a wrong address, can put their own server in the way. Such a server can also try to guess the password from the
  client's proof, so choose a long one if it matters.
- **It doesn't keep a connection alive.** Somebody who controls the network can still cut it.
- **It doesn't stop cheating.** Players can still change their own game, so let the server
  [check what clients ask for](#who-can-call-the-server).
- **It doesn't hide that somebody is playing**, or how much is sent. Searches of the
  [local network](networking-hosting.md#finding-games-on-the-local-network) aren't encrypted either.

Every player and the server need the game built with the same networking version. A game from before encryption can't
join a newer server, or the other way round: the player is told which of the two needs an update.

## The same server as before

A server has a key too, which stays the same after a restart. The first time a player joins a server, their game remembers
which one it was. If another one answers at that address later, the game doesn't join, and doesn't even tell it who the player
is. The session stops with `ServerChanged`: *This isn't the server you joined before at this address, so your game didn't
join. It may have been set up anew, or somebody may be pretending to be it.*

You don't have to set anything up for this. But a server's owner can lose its key, or an address can go to another server, and
then players need a way to join anyway. Ask them, and trust the new server if they say yes:

```csharp
using Mantra.Engine;
using Mantra.Networking;

public class JoinMenu : Component
{
    private NetworkSession? _session;

    // The text to show, or null.
    public string? Message { get; private set; }

    // Whether to show a "Join anyway" button under it.
    public bool CanJoinAnyway { get; private set; }

    public void Join(string address)
    {
        (Message, CanJoinAnyway) = (null, false);
        _session = Network.StartClient(address);
        _session.Stopped += info => (Message, CanJoinAnyway) = (info.Message, info.Reason == DisconnectReason.ServerChanged);
    }

    // The button's click. Only for a player who knows why the server changed.
    public void JoinAnyway()
    {
        string address = _session!.ServerAddress!;
        KnownServers.Trust(address, _session.ServerFingerprint, _session.Port);
        Join(address);
    }
}
```

- `KnownServers.Trust` trusts only the server the player was told about. `KnownServers.Forget(address)` forgets the old one and
  trusts whichever answers next.
- **Local addresses aren't remembered**, such as `localhost`, `192.168.1.20` or a computer's name, because they often go from
  one computer to another. Nor are addresses without a dot that a transport of your own uses. `ExpectedServer`, below, checks
  those too.
- **The list is in `known-servers.json`**, in [Application.UserDataFolder](application.md). Each address and port is a server of
  its own.

### Keep a copy of the server's key

A dedicated server or a host makes its key the first time it starts, in `server.key` in its user data folder. **Back this file
up, and don't share it.** Without it, every player who joined before is told that the server changed. Whoever has it can
pretend to be your server.

If that folder is wiped with every update, as in many containers, keep the key somewhere else with `--server-key <file>`,
`"ServerKey"` in [server.json](#serverjson) or `NetworkOptions.ServerKeyFile`. The server makes the file if there is none. It
doesn't start with a damaged one.

### Your own servers

A server's log says its **fingerprint** when it starts, such as `server-syyx1dny0xyqnzmd7z6skktyzg10n1pa`. It isn't a secret. A
game that comes with the addresses of its own servers can also bring their fingerprints. Then the first visit is checked too:

<!-- fragment -->
```csharp
NetworkOptions options = NetworkOptions.FromSettings();
options.ExpectedServer = "server-syyx1dny0xyqnzmd7z6skktyzg10n1pa";
Network.StartClient("play.example.com", options);
```

Scripts can read the fingerprint in `NetworkSession.ServerFingerprint`, on the server and on its clients.

## When a connection ends

`Stopped` and `ClientLeft` come with a `DisconnectInfo`. Its `Reason` says what happened, and its `Message` says it in
a sentence you can show the player.

| Reason | What happened |
| --- | --- |
| `Stopped` | This side stopped: `Stop()` was called, or its world stopped playing. |
| `Left` | On a server: the client left. |
| `ServerStopped` | On a client: the server stopped. |
| `Kicked` | The server sent the client away. The message is the reason it gave. |
| `Refused` | On a client: the server didn't let it in. The message says why. |
| `ConnectionFailed` | On a client: the server couldn't be reached (a wrong address, no server running there, no network). |
| `TimedOut` | Nothing arrived from the other side for longer than the timeout. |
| `ProtocolError` | A message couldn't be read or was too large, or the client made too many calls, so the connection was closed. Also when messages were changed on the way. |
| `ConnectionLost` | The connection closed for another reason, such as a network error. |
| `ServerChanged` | On a client: another server than before answered, so the game didn't join. See [The same server as before](#the-same-server-as-before). |

When a server stops, its clients' sessions stop with `ServerStopped`. The server doesn't get `ClientLeft` for them.

## Networked objects

A **networked object** is on the server and on every client, and the server is in charge of it. It can be an object
placed in a scene, such as a door or a scoreboard, or a prefab the server spawns while the game plays, such as a
player, a crate or a bullet. Its scripts' `[Synced]` values travel from the server to every client.

The steps:

1. Add a **Network Manager** to an object in the start scene, and list the prefabs the server will spawn.
2. Add a **Network Object** to each networked object: the top object of each of those prefabs, and each networked
   object placed in a scene.
3. Write its scripts as [Network Behaviours](#network-behaviour-scripts), with `[Synced]` on the values clients need.
4. On the server, spawn prefabs with `Network.Spawn`.

### The Network Manager

**Add Component > Networking > Network Manager**. Spawning needs one, in a scene that is loaded.

| Setting | What it does |
| --- | --- |
| **Spawnable Prefabs** | The prefabs the server can spawn. Clients make their copies from the same list, so builds include these prefabs. |
| **Player Prefab** | Optional. The server spawns one for each client that joins, owned by that client, where the prefab is placed. See [Players](#players). |
| **Address** | The address `StartClient()` joins. |

Its `StartServer()`, `StartHost()`, `StartClient()`, `StartClient(address)` and `Stop()` start and end its world's session, like the
`Network` methods, so a menu can call them.

### The Network Object

**Add Component > Networking > Network Object** gives an object a network id and an owner. Scripts on the object, and
on the objects under it, belong to it.

| Setting | What it does |
| --- | --- |
| **Owner Leaves** | What happens when the client that owns it leaves. **Despawn** removes it everywhere, and **Server Keeps** leaves it in the game, owned by the server (for example, a car the player was driving). |
| **Relevance** | Which clients get it: **Distance** (those near it, the default), **Always**, **Owner Only** or **Custom**. See [Who gets what](networking-large-worlds.md#who-gets-what). |
| **Range (m)** | With **Distance**: how near a player must be to get it. 0 uses the project's **Relevance Range**. |
| **When Not Relevant** | For an object placed in a scene: whether a client keeps showing it (**Stay**) or switches it off (**Hide**) while it isn't relevant there. |
| **Priority** | How much its movement matters next to other objects at the same distance, when a player's [bandwidth budget](networking-large-worlds.md#the-bandwidth-budget) is tight. 1 by default. |

| Member | What it is |
| --- | --- |
| `NetworkId` | Its id in the session, the same on the server and every client. 0 until it is spawned. |
| `IsSpawned` | Whether it is in a session. |
| `OwnerId` | The client that owns it, or 0 when the server does. |
| `IsOwner` | Whether this machine owns it: the owning client, or the server when no client does. |
| `IsSceneObject` | Whether it was placed in a scene, rather than spawned. |
| `IsPlayerObject` | Whether it is a client's [player](#players). |
| `Session` | The session it is in. |
| `Observers`, `IsObservedBy(clientId)` | On the server: the ids of the clients that have it, which are those it's [relevant](networking-large-worlds.md#who-gets-what) to. |
| `ChangeOwner(clientId)`, `RemoveOwner()` | On the server: gives it to a client, or back to the server. |
| `Despawn()` | On the server: removes it from the server and every client. |

While the game plays, **Properties** shows what it is in the session, such as
*Network id 1, scene object, owned by the server.* Before that, it says which clients will get it.

Objects placed in a scene need no spawning. When the server starts, each one with a Network Object gets a network id.
A client finds its own copy by the object's id, which is the same in every copy of the build, and sets the server's
values on it. If the server removed one before the client joined, the client removes its copy too.

### Network Behaviour scripts

A script for a networked object derives from `NetworkBehaviour` instead of `Component`:

```csharp
using Mantra.Engine;
using Mantra.Networking;

// A crate that breaks after enough hits. The server keeps its health, and every client shows it.
public class Crate : NetworkBehaviour
{
    [Synced] public int Health { get; set; } = 100;

    // The server's game code calls this when a shot hits.
    public void Hit(int damage)
    {
        if (!IsServer)
            return;
        Health -= damage;
        if (Health <= 0)
            NetworkObject?.Despawn();
    }

    protected override void OnNetworkSpawn()
    {
        Debug.Log($"A crate with {Health} health.");
    }

    protected override void OnSyncedChanged(string name)
    {
        if (name == nameof(Health))
            Debug.Log($"The crate has {Health} health left.");
    }
}
```

| Member | What it is |
| --- | --- |
| `IsServer`, `IsClient` | Whether it runs on the server or on a client. |
| `IsSpawned` | Whether its object is in a session. |
| `IsOwner`, `OwnerId` | Its object's owner, as on the [Network Object](#the-network-object). |
| `NetworkObject` | The Network Object it belongs to: on its own object, or the nearest above it. |
| `Session` | The session it is in. |

| Method to override | When it runs |
| --- | --- |
| `OnNetworkSpawn()` | The object is spawned: on the server when it is spawned (or, for a scene object, when the server starts); on a client when it arrives, with the server's synced values already set. |
| `OnNetworkDespawn()` | The object is despawned, or the session ended. On a client, `OnDestroy` follows for a spawned object. |
| `OnOwnerChanged(previousOwner)` | The object has a new owner. `previousOwner` is 0 when the server had it. |
| `OnSyncedChanged(name)` | On a client: a new value of the synced member `name` arrived. |

Without a session, `IsSpawned` is `false` and the script runs like any component, so the same scene also works in a
single-player game.

### Synced values

`[Synced]` goes on a field or a property (with `get` and `set`) of a Network Behaviour, public or not.

- The server checks each synced value once per network tick (the **Tick Rate**), and sends only the ones that changed.
  If a value changes several times in one tick, clients get the last one.
- Values arrive reliably and in order.
- Only the server's changes travel. A client that changes a synced value changes only its own copy, until the
  server's next change.
- Arrays and lists are copied when they are sent, so changing one in place counts as a change. When a few of their
  items change, only those items travel.
- A client that joins late gets every current value.

A synced value can hold:

| Type | Notes |
| --- | --- |
| `bool`, `byte`, `sbyte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong` | Whole numbers take fewer bytes when they are small: from -64 to 63, one byte. |
| `float`, `double`, `string` | A `null` string arrives as an empty one. |
| An enum | |
| `Vector2`, `Vector3`, `Vector4`, `Quaternion` | |
| `GameObject`, `NetworkObject` | A networked object, sent as its network id. A client gets its own copy of it, or `null` if it doesn't have one. |
| An array or `List<T>` of these | `null` stays `null`. |
| A struct that implements `INetworkSerializable` | See [Your own types](#your-own-types). |

A member that can't be sent is left out, and the Console says why when the game starts using it:
*Networking: [Synced] Inventory.Slots isn't synced. Dictionary<Int32, String> can't be sent. Synced values can be
numbers, bool, string, ...*

### Your own types

A struct that implements `INetworkSerializable` writes its fields to a `NetworkWriter`, and reads them back from a
`NetworkReader` in the same order:

```csharp
using Mantra.Engine;
using Mantra.Networking;

public struct Loadout : INetworkSerializable
{
    public int Weapon;
    public int Ammo;
    public string? Skin;

    public void Write(NetworkWriter writer)
    {
        writer.WriteInt(Weapon);
        writer.WriteInt(Ammo);
        writer.WriteString(Skin);
    }

    public void Read(ref NetworkReader reader)
    {
        Weapon = reader.ReadInt();
        Ammo = reader.ReadInt();
        Skin = reader.ReadString();
    }
}

public class Soldier : NetworkBehaviour
{
    [Synced] public Loadout Loadout { get; set; }
}
```

A value of such a struct counts as changed when what it writes changes. The writer has a `Write` method for each type
above (`WriteBool`, `WriteInt`, `WriteFloat`, `WriteVector3`, `WriteObject` and so on), and `Write<T>(value)` for any
of them, such as a list. The reader has the matching `Read` methods.

### Spawning

Only the server spawns and despawns. The prefab must be in the Network Manager's **Spawnable Prefabs**, with a
Network Object on its top object.

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// On the server: a crate every second, keeping the newest eight.
public class CrateDropper : Component
{
    private readonly Queue<GameObject> _crates = new();
    private float _wait;

    public GameObject? Crate { get; set; }

    protected override void Update()
    {
        if (!Network.IsServer || Crate is null)
            return;
        _wait -= Time.DeltaTime;
        if (_wait > 0)
            return;
        _wait = 1f;

        GameObject made = Network.Spawn(Crate, new Vector3(0, 5, 0), Quaternion.Identity);
        Debug.Log($"Spawned {made.GetComponent<NetworkObject>()}.");
        _crates.Enqueue(made);
        if (_crates.Count > 8)
            Network.Despawn(_crates.Dequeue());
    }
}
```

| `Network` member | What it does |
| --- | --- |
| `Spawn(prefab, position, rotation, owner)` | Makes a copy of the prefab on the server and on every client. `owner` is a client id, or 0 (the default) for the server. It returns the server's copy, whose `OnNetworkSpawn` has run. |
| `Spawn(prefab, owner)` | The same, where the prefab is placed. |
| `Despawn(gameObject)` | Removes a networked object from the server and every client. |
| `LocalClientId` | On a client: its id. On a server: 0. |

Clients get a spawned object with the next network tick, together with the values set on it before then. On the
server, `Destroy` on a networked object despawns it too. A client that calls `Spawn` or `Despawn` gets an
`InvalidOperationException`: *Only the server can spawn objects.* An object with a Network Object that the server makes
with `Instantiate` stays on the server only, and the Console warns about it.

The session also has `SpawnedObjects`, every networked object in it, and `FindObject(networkId)`.

#### Reusing objects

Games that spawn many short-lived objects, such as bullets, can reuse them instead of making new ones. Give the
Network Manager a spawn handler for the prefab, on the server and on clients:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// Keeps despawned bullets to use again.
public class BulletPool(Scene scene) : INetworkSpawnHandler
{
    private readonly Stack<GameObject> _spare = new();

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!_spare.TryPop(out GameObject? bullet))
            return scene.Instantiate(prefab, position, rotation);
        bullet.Transform.Position = position;
        bullet.Transform.Rotation = rotation;
        bullet.SetActive(true);
        return bullet;
    }

    public void Despawn(GameObject instance)
    {
        instance.SetActive(false);
        _spare.Push(instance);
    }
}

public class Bullets : Component
{
    public GameObject? BulletPrefab { get; set; }

    protected override void Awake()
    {
        if (BulletPrefab is not null)
            GameObject.GetComponent<NetworkManager>()?.SetSpawnHandler(BulletPrefab, new BulletPool(Scene));
    }
}
```

### Owners

Each networked object has an owner: the server (`OwnerId` 0) or one client. The server gives an object to a client by
spawning it with that owner, or with `ChangeOwner(clientId)`, and takes it back with `RemoveOwner()`. Each change runs
`OnOwnerChanged` on the server and every client.

Owning an object lets a client run its `[ServerRpc]` methods (see [Who can call the server](#who-can-call-the-server)).
It doesn't let the client change the object's synced values: the server still decides them. With a
[Network Transform](#moving-objects) set to **Owner** authority, the owner moves the object itself.

### Players

With a **Player Prefab** on the Network Manager, the server spawns one for each client as it joins, owned by that client,
where the prefab is placed. Its `IsPlayerObject` is `true`.

- On the server, `client.PlayerObject` is that client's player.
- On a client, `Network.Session.LocalPlayer` is its own player, once it has arrived. A player's scripts can check
  `IsOwner` to tell the local player from the others.
- When the client leaves, its player is despawned, unless its **Owner Leaves** is **Server Keeps**.

### When the session ends

When a session stops, spawned copies are removed (after `OnNetworkDespawn`), and objects placed in the scene stay where
they are.

The server and its clients need the same networked objects: the same Spawnable Prefabs, the same `[Synced]` members
and the same [calls](#calls-between-scripts). A client built from another version of the project is turned away:
*This server's networked objects differ from your game's (its Spawnable Prefabs, [Synced] values or RPCs). Both need
the same build of the game.*

## Calls between scripts

A script can run one of its methods on the other side: a client on the server, or the server on clients. Such a call
is often named an **RPC** (remote procedure call). Mark the method, then call it by its name:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// A player's blaster. The player pulls the trigger on their own machine, and the server decides what happens.
public class Blaster : NetworkBehaviour
{
    [Synced] public int Ammo { get; set; } = 10;

    // The player's own input code calls this.
    public void PullTrigger()
    {
        if (IsOwner)
            CallOnServer(Fire, Transform.Forward);
    }

    [ServerRpc]
    private void Fire(Vector3 direction)
    {
        if (Ammo == 0)
            return;
        Ammo--;
        CallOnClients(Flash, Transform.Position + direction);
    }

    [ClientRpc(Delivery.Unreliable)]
    private void Flash(Vector3 where)
    {
        Debug.Log($"A flash at {where}.");
    }
}
```

| Call | Runs the method | Who calls it |
| --- | --- | --- |
| `CallOnServer(method, ...)` | On the server. | A client, or the server itself. |
| `CallOnClients(method, ...)` | On every client that has the object. | The server. |
| `CallOnOwner(method, ...)` | On the client that owns the object. Nobody gets it while the server owns it. | The server. |
| `CallOnClient(clientId, method, ...)` | On one client, if it has the object. | The server. |

- Pass the method's name, then its values: up to six, of the [types a synced value can hold](#synced-values). Since
  the method is named in code, renaming it renames the calls too.
- `CallOnServer` needs a method marked `[ServerRpc]`, and the others a method marked `[ClientRpc]`. Calling any other
  method throws an exception that says what to add, so a client can only ever run the methods you marked.
- The methods can be private. They can't return a value, because they run later, on another machine. To answer, call
  back the other way.
- Without networking, every call runs straight away. On the server, `CallOnServer` runs straight away too. So the same
  scripts work in a single-player game.
- If the method throws an exception, it is logged on the machine that ran it, and the session goes on.

### Who can call the server

By default, only the client that owns the object can run its `[ServerRpc]` methods: a player can fire their own
blaster, but not someone else's. A client that tries gets an exception. If a call does reach the server from a client
that doesn't own the object (ownership can move while a call travels), the server ignores it and logs a warning.

`[ServerRpc(RequireOwner = false)]` lets any client that has the object call the method, for something anyone can use,
such as a door. To learn who called, give the method an `RpcInfo` as its last parameter. Leave it out of the call,
because it is filled in when the call arrives:

```csharp
using Mantra.Engine;
using Mantra.Networking;

// A door any player can open. The server tells the player who used it.
public class Door : NetworkBehaviour
{
    [Synced] public bool Open { get; set; }

    public void Use() => CallOnServer(Toggle);

    [ServerRpc(RequireOwner = false)]
    private void Toggle(RpcInfo info)
    {
        Open = !Open;
        CallOnClient(info.Sender, Used, Open);
    }

    [ClientRpc]
    private void Used(bool open) => Debug.Log(open ? "You opened the door." : "You closed the door.");
}
```

`RpcInfo.Sender` is the id of the client that called (0 when the server did), and `RpcInfo.Client` is that client on
the server. `RpcInfo.ViewTime` is the server time the caller's screen showed, for checking a shot where the shooter
saw its target (see [Lag compensation](networking-prediction.md#checking-a-shot)). Only a `[ServerRpc]` takes an
`RpcInfo`: calls to clients always come from the server.

### How calls travel

A call is **reliable** by default: it always arrives, in the order the calls were made. Give the mark another
`Delivery` for calls that don't need that:

| Delivery | What it does |
| --- | --- |
| `Reliable` | Always arrives, in order with the other reliable calls. The default. |
| `ReliableUnordered` | Always arrives, but maybe out of order. |
| `UnreliableSequenced` | May be lost, and one that arrives after a newer one is dropped. |
| `Unreliable` | May be lost, and may arrive out of order. For effects nobody misses, such as a sound or a spark. |

- A client's calls go to the server at once.
- The server's calls to clients go with the next network tick, together with the game's state. They come after that
  tick's spawns and synced values, and before its despawns. So:
  - a call on an object spawned in the same frame arrives after the object;
  - a call made after changing a synced value sees the new value;
  - a call made just before `Despawn` still runs on the clients.
- An unreliable call travels in a message of its own, and must fit in one network packet. One that doesn't is refused
  with a message that says to make it reliable.

### The call limit

**Call Limit** in **Settings > Networking** (300 by default) is how many calls a second a server takes from each
client. A client that makes more is disconnected: *It made more than 300 calls a second, the most this server takes.*
This stops a broken or cheating client from flooding the server. Raise it if your game sends input as calls many times
a frame.

### Methods that can't be calls

A marked method that can't be called is left out, and the Console says why when the game first uses its script. A
method can't be a call when it:

- returns a value;
- takes more than six values (put them in a struct that implements `INetworkSerializable`);
- has a `ref`, `out` or `in` parameter;
- takes a type that can't be sent;
- has `RpcInfo` anywhere but last, or is a `[ClientRpc]` that takes `RpcInfo`;
- has both `[ServerRpc]` and `[ClientRpc]`.

An override of a marked method is the same call, and the override is what runs.

## Moving objects

Add **Networking > Network Transform** to a networked object, and its movement reaches every client. The server moves
the object as usual (from a script, an animation or physics), and clients show it moving smoothly. Nothing else is
needed. It works on the object with the Network Object, or on a child under it. For its animation, add a
[Network Animator](networking-scenes-animation.md#animation).

| Property | Default | What it does |
| --- | --- | --- |
| **Authority** | Server | Who moves it. **Server**: the server moves it and clients show it. **Owner**: the client that [owns](#owners) it moves it, and the server passes the movement on. While the server owns it, the server moves it. |
| **Sync Position** | On | Send its position. |
| **Sync Rotation** | On | Send its rotation. |
| **Sync Scale** | Off | Send its own scale. |
| **Interpolate** | On | Blend between the states that arrive. Off: jump to each one. |
| **Max Speed (m/s)** | 0 | With **Owner** authority: the fastest the owner may move it. 0 means no limit. See [Players that move themselves](#players-that-move-themselves). |

`HasAuthority` is `true` on the machine that moves it. While a Network Transform is disabled, it neither sends nor shows
movement.

### Players that move themselves

With **Owner** authority, a player's own client moves its player, so the controls answer at once, without waiting for
the server. The owner's script moves it, and the other machines leave it alone:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// On a player prefab with a Network Object and a Network Transform (Authority: Owner, Max Speed: 8).
public class Walker : NetworkBehaviour
{
    public float Speed { get; set; } = 5f;

    protected override void Update()
    {
        if (!IsOwner)
            return;   // the Network Transform shows other players' movement
        Vector2 move = Input.Action("Move").ReadVec2();
        Transform.Position += new Vector3(move.X, 0, move.Y) * Speed * Time.DeltaTime;
    }
}
```

For a player that answers at once but stays under the server's control, so it can't cheat, make it
[predicted](networking-prediction.md) instead.

A client could cheat by sending any position it likes, so give such objects a **Max Speed**. The server refuses
movement faster than that (after a short reserve of half a second at full speed), puts the object back where it was,
and logs a warning once: *Networking: Client 3 (...) moved Player faster than its Max Speed (8 m/s), so the server put it back.*
Every machine then sees the object where the server has it. Give the limit some room above the game's real top speed.

### Teleporting

Moving an object far in one step looks like it slides there on other machines. For a respawn, a portal or a reset,
call `Teleport(position)` or `Teleport(position, rotation)` instead, and every machine jumps:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

public class Respawner : NetworkBehaviour
{
    // On the server, when the player falls out of the world.
    public void Respawn()
    {
        if (IsServer)
            GameObject.GetComponent<NetworkTransform>()!.Teleport(new Vector3(0, 1, 0), Quaternion.Identity);
    }
}
```

- The server can teleport any object, including one that its owner moves. The owner's copy goes there too, and
  movement the owner sent before it heard about the teleport is ignored.
- An owner can teleport what it moves. That goes through the speed limit.
- Other clients can't teleport it, and get an exception that says who can.

### How movement travels

- Once each network tick, the machine that moves an object sends where it is, if it has moved. Only the parts that
  changed go.
- A position travels in steps of **Position Precision** (1 mm by default), so a movement smaller than that isn't sent.
  Near the middle of the world a position takes about 6 bytes, a rotation 4, and a moving object about 14 bytes a tick
  in all. Any world size works: far positions just take a few bytes more.
- While an object moves, its movement goes unreliably, and each part is sent again for the next 3 ticks. So a lost
  packet loses nothing.
- Where it stops, teleports to or first appears always arrives. So clients end exactly where the server has it, even
  on a bad connection.
- An object that is still sends nothing at all.
- Each player gets only the objects near it. Objects far from a player reach it every 2nd or 4th tick, and the most
  important go first when a crowd moves at once. See [Large worlds and many players](networking-large-worlds.md).

For example, 32 objects moving all the time near a player cost that player about 13 KB a second at a tick rate of 30.

### Smooth on every machine

A client shows other machines' objects a little in the past, so it always has two states to blend between: the
**Interpolation (ticks)** setting (2 ticks by default, about 67 ms at 30 ticks a second), plus a little more when the
network's timing is uneven, up to a quarter of a second. When the next state is late, an object keeps going at its last
speed for up to 3 ticks, then waits for it. An owner shows its own objects with no delay.

`Network.Session.Time` is the session's clock:

| Member | What it is |
| --- | --- |
| `Tick` | The server's network tick: counted on the server, estimated on a client. |
| `Time` | The server's time in seconds since it started, estimated on a client. |
| `InterpolationTime` | On a client: the server time other machines' objects are shown at. |
| `InterpolationDelay` | On a client: how far behind the newest state they are shown, in seconds. |
| `RoundTripTime` | On a client: seconds a message takes to reach the server and come back. |
| `TickRate`, `TickInterval` | Ticks a second, and seconds between them. |

### Physics objects

Add **Networking > Network Rigidbody** beside a **Rigidbody** and a **Network Transform**. Only the machine that moves
the object simulates it. Everywhere else its body is made **Kinematic**, so it follows the network and still pushes
other bodies out of its way. It switches when the object changes owner, and its own type comes back when it despawns.
`IsSimulated` says whether this machine simulates it.

## Dedicated servers

A **dedicated server** is a copy of your game that runs on a host machine with no window, graphics or sound, and only
serves players. It needs no graphics card and starts in a moment.

### Making one

Tick **Server Build** under **Options** in the [Build panel](../editor/building.md#options) and build. Or, from the
command line:

```text
Mantra.Editor --build ~/Documents/Mantra/MyGame --dedicated-server
```

The build goes in its own folder, ending in `-server` (`MyGame-1.0.0-linux-x64-server`), so it sits beside the build
players get. Started with no arguments (`./MyGame`), it serves on the port in **Settings > Networking**, and its
terminal says `Networking: server started on port 7777.` and `Running headless at 60 updates a second.`

It runs the start scene, so the server's scripts and physics run as they do in the game. It updates at the physics rate
(60 times a second by default) and sleeps between updates. If the project doesn't turn Networking on, the build log
warns you, since such a server would serve nobody. Linux x64 servers have been tried; Windows x64 ones haven't been
tested yet.

Any build can also run as a server or a test player without a window: start it with `--headless`, and `--server` or
`--connect`.

### Options

The command line sets up one run of the server, so one build can run many servers:

```text
./MyGame --port 7800 --max-players 64 --tick-rate 20 --password "night owls"
```

| Option | What it does |
| --- | --- |
| `--server` | Start a server when the game starts. A Server Build always has it. |
| `--host` | Start a [host](networking-hosting.md) when the game starts: a server that is also a player. |
| `--connect <address>` | Join the server at the address when the game starts. With `--headless`, this makes a test player with no window (a bot). |
| `--port <n>` | The port a server listens on, or a client connects to when its address names none. |
| `--max-players <n>` | How many players the server lets in at once. |
| `--tick-rate <n>` | How many times a second the server sends the game's state (1 to 128). |
| `--profile <name>` | Play as another player than usual. See [Several players on one computer](networking-players.md#several-players-on-one-computer). |
| `--password <text>` | The password the server asks for, or a client sends. |
| `--relevance-range <m>`, `--no-relevance` | Change the **Relevance Range**, or turn relevance off. See [Who gets what](networking-large-worlds.md#who-gets-what). |
| `--bandwidth-budget <KB/s>` | The most the server sends each player a second (0: no limit). |
| `--server-name <text>`, `--no-lan`, `--lan-port <n>` | The name players searching the local network see, don't answer them, or search on another port. See [Finding games on the local network](networking-hosting.md#finding-games-on-the-local-network). |
| `--server-key <file>` | Where the server keeps [its key](#keep-a-copy-of-the-servers-key). |
| `--server-config <file>` | Read this file instead of the `server.json` beside the program. |
| `--headless` | Run with no window, graphics or sound. A Server Build always has it. |
| `--net-lag <ms>`, `--net-jitter <ms>`, `--net-loss <percent>` | Pretend network trouble, as in [Trying a bad connection](#trying-a-bad-connection). Development builds only; a release build ignores them. |
| `--net-bots <count>`, `--net-bot-range <m>` | With `--connect` and `--headless`: join with this many test players instead of one. See [Bots](networking-large-worlds.md#bots). |

`--server`, `--host` and `--connect` start the session as the start scene begins playing, before any `Awake`, so your scripts
see `Network.IsServer` from the start. The other options also apply when a script starts a session itself, with no
options or with `NetworkOptions.FromSettings()`.

### server.json

A `server.json` beside the program holds the same values, so you can keep a server's setup with it:

```json
{
  // Comments and trailing commas are fine.
  "Port": 7800,
  "MaxPlayers": 64,
  "TickRate": 30,
  "Timeout": 10,       // seconds
  "MessageLimit": 64,  // kilobytes
  "CallLimit": 300,    // calls a second from each client
  "Password": "night owls",
  "Relevance": true,
  "RelevanceRange": 400,       // meters
  "GridCell": 64,              // meters
  "BandwidthBudget": 64,       // kilobytes a second for each player
  "HalfRateDistance": 100,     // meters
  "QuarterRateDistance": 200,  // meters
  "TransformHistory": 1,       // seconds
  "MaxRewind": 200,            // milliseconds
  "ServerKey": "server.key",   // a file, beside this one unless it names a folder
  "ServerName": "Harbor test server",
  "LanDiscovery": true,
  "LanPort": 7776,
}
```

Every value is optional. The command line wins over `server.json`, which wins over the project's Networking settings.
The editor ignores both. A name the server doesn't know, or a value out of range, is an error that says which:
*"MaxPlayer" isn't a server setting. The file may hold Port, MaxPlayers, TickRate, Timeout, MessageLimit, CallLimit,
Password, Relevance, ...*

### Running it

- The log goes to the terminal and to `Player.log` (see [When a built game runs](../editor/building.md#when-a-built-game-runs)).
- **Ctrl+C**, or **SIGTERM** (what `systemctl stop` and `docker stop` send), stops the server at the end of the frame.
  Its scripts see the scene stop, and its players are told *The server stopped.* A second Ctrl+C ends it at once.
- A headless game quits when its session ends. A bot quits when its server stops.
- It exits with `0` when it stopped as asked, `1` when the session couldn't start (for example, the port is in use),
  and `2` when its options or `server.json` are wrong. So a service manager can see a failed start.

To try a server on your own computer, run it, then press **Play** in the editor and choose
**Networking > Start Client**.

### Scripts on a server

`Application.IsHeadless` is `true` in a game started with `--headless`, so scripts can skip what nobody will see:

```csharp
using Mantra.Engine;
using Mantra.Networking;

// A dedicated server has no one to show the main menu to.
public class MainMenu : Component
{
    public GameObject? Menu { get; set; }

    protected override void Start()
    {
        if (Application.IsHeadless)
        {
            Menu?.SetActive(false);
            Debug.Log(Network.IsServer ? "Serving players." : "A test player with no window.");
        }
    }
}
```

It is never `true` in the editor.

### Without a build

While you work on a game, the player program can run the project's own folder, with no build:

```text
dotnet Mantra.Player.dll --project ~/Documents/Mantra/MyGame --headless --server
```

See [Playing a project without a build](../editor/building.md#playing-a-project-without-a-build). Pass a
`server.json` there with `--server-config`.

## Trying a bad connection

Players don't all have a fast network. The Game view's **Lag** control makes every player's connection act as though
the network were worse:

| Lag | Latency | Jitter | Packet loss |
| --- | --- | --- | --- |
| **Wi-Fi** | 40 ms | 5 ms | 0% |
| **Mobile** | 120 ms | 20 ms | 2% |
| **Bad** | 250 ms | 40 ms | 8% |

It sets the values in **Settings > Networking > Testing in the Editor**. Other values show as **Custom**.

| Setting | What it does |
| --- | --- |
| **Play As**, **Players** | The Game view's controls. See [Trying it in the editor](#trying-it-in-the-editor). |
| **Connect To** | The address **Networking > Start Client** joins. Add `:port` to use another port. |
| **Latency (ms)** | Milliseconds added to every round trip. |
| **Jitter (ms)** | Up to this many milliseconds more or less for each message, so the lag isn't even. |
| **Packet Loss (%)** | The share of messages lost each way. Reliable messages still arrive, a round trip late. |
| **Duplicates (%)** | The share of unreliable messages that arrive twice. Only on the editor's own connection, not in player windows. |

The trouble is pretended once for each player, on the player's side:

- **Play as Client:** the editor's connection and each window's. The background server has none.
- **Play as Server:** each window's. The editor's server has none.
- **Sessions started by hand** in the editor, from the Networking menu or a script, use the settings on the server and
  the client alike. When both sides are editors with added latency, the two add up.

Because it's pretended inside each player, a server's **Round trip** in Stats doesn't show it; the player's does.

These settings stay with the project and never reach a build. A development build takes the same as command-line
options, which is how the editor passes them to the windows:

```text
./MyGame --connect 127.0.0.1 --net-lag 120 --net-jitter 20 --net-loss 2
```

In a development build, a script can also set `options.Conditions`:

<!-- fragment -->
```csharp
NetworkOptions options = NetworkOptions.FromSettings();
options.Conditions = new NetworkConditions { AddedLatency = 150, Jitter = 30, PacketLoss = 2 };
Network.StartClient("127.0.0.1", options);
```

A release build ignores `Conditions`.

## What's coming

- **Relays**, so friends can join a host over the internet without setting up their router.
