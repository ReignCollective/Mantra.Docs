# Networking

**Networking** lets players play together over a network. One program is the **server**: it runs the game and is in
charge of it. Players' games are **clients** that join the server. Networking is an
[official plugin](../editor/plugins.md), so a single-player game doesn't carry any of it.

It is being built in steps. Today a game can start a server, let players join it, choose who gets in, learn why a
connection ended, and run as a [dedicated server](#dedicated-servers) with no window. Networked objects, synced values
and messages between scripts come next (see [What's coming](#whats-coming)).

## Turning it on

Open **Settings > Plugins**, tick **Networking**, and press **Reopen Project**. Then:

- Your scripts can use the `Mantra.Networking` namespace.
- The editor has a **Networking** menu, and **Settings > Networking** holds its settings.
- Builds carry it. They also carry its library, LiteNetLib, and its license notice.

Code that should compile only while Networking is on goes inside `#if MANTRA_PLUGIN_MANTRA_NETWORKING`.

## Trying it in the editor

1. Press **Play**, then choose **Networking > Start Server**. The Console says `Networking: server started on port 7777.`
2. In a second copy of the editor, or in a built copy of your game, press **Play** and choose
   **Networking > Start Client**. It joins the address in **Settings > Networking > Connect To** (`127.0.0.1`, this
   computer, by default).
3. The server's Console says `Networking: Client 1 (127.0.0.1:...) joined.`, and the client's says
   `Networking: joined 127.0.0.1 as client 1.`
4. **Networking > Stop** ends the session. Stopping Play ends it too.

Two programs are the same game when they have the same **Game Name** (Settings > Project) and the same version. If the
Game Name is empty, it is the project folder's name, so a copy of a project in another folder counts as another game
until you set one.

## Starting from a script

`Network.StartServer()` and `Network.StartClient(address)` start a session in the world of the script that calls them,
using the project's Networking settings. Each playing world can have one session at a time. The address can be an IP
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
| `IsServer`, `IsClient`, `IsConnected` | Whether this world is a server, a client (joining or joined), or a client that has joined. |

`StartServer` and `StartClient` throw `InvalidOperationException` if the world already has a session, or if no world
is playing.

## The session

`NetworkSession` is one running server or client.

| Member | What it is |
| --- | --- |
| `IsServer`, `IsClient` | Which one it is. |
| `State` | `Connecting` (a client that hasn't been let in yet), `Running` or `Stopped`. |
| `Clients` | On a server: the clients that have joined, in the order they joined. Each has an `Id` (1, 2, 3...), its `Address`, its `ConnectionData`, its `RoundTripTime` and `Kick(reason)`. |
| `LocalClientId` | On a client: its id on the server. |
| `Port` | The port it listens on or connects to. |
| `TickRate` | How many times a second the server sends the game's state. A client learns it from the server when it joins. |
| `Statistics` | Round trip time in milliseconds, bytes and packets sent and received, and packet loss. |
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
| **Tick Rate** | 30 | How many times a second the server sends the game's state (1 to 128). Fast games use more, slow or very large ones less. |
| **Timeout (s)** | 10 | Seconds without hearing from the other side before a connection counts as lost. |
| **Message Limit** | 64 | The largest message, in kilobytes, a server takes from a client. A client that sends a larger one is disconnected. |

To change them for one session, start from `NetworkOptions.FromSettings()` and pass the options to `StartServer` or
`StartClient`. The options also hold what isn't a setting:

| Option | What it does |
| --- | --- |
| `Password` | On a server: the password clients need to join (empty: anyone can join). On a client: the password it sends. It isn't encrypted, so it keeps strangers out of a private game but shouldn't protect anything valuable. It's never a project setting, because project settings ship inside every copy of the game. |
| `ConnectionData` | On a client: up to 512 bytes the server reads before it lets the client in, such as a player name. |
| `Conditions` | Pretend network trouble. See [Trying a bad connection](#trying-a-bad-connection). |
| `Transport` | How messages travel. By default this is UDP. |

## Choosing who gets in

A server checks each client before letting it in, and turns it away with a message when:

- it runs another game: *This server runs another game (Sky Raiders).*
- it runs another version of the game (the Version in Settings > Project), or a game made with another version of
  Mantra;
- the password is missing or wrong: *This server needs a password.* or *Wrong password.*
- the server is full: *The server is full (16 players).*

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
| `ProtocolError` | A message couldn't be read or was too large, so the connection was closed. |
| `ConnectionLost` | The connection closed for another reason, such as a network error. |

When a server stops, its clients' sessions stop with `ServerStopped`. The server doesn't get `ClientLeft` for them.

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
| `--connect <address>` | Join the server at the address when the game starts. With `--headless`, this makes a test player with no window (a bot). |
| `--port <n>` | The port a server listens on, or a client connects to when its address names none. |
| `--max-players <n>` | How many players the server lets in at once. |
| `--tick-rate <n>` | How many times a second the server sends the game's state (1 to 128). |
| `--password <text>` | The password the server asks for, or a client sends. |
| `--server-config <file>` | Read this file instead of the `server.json` beside the program. |
| `--headless` | Run with no window, graphics or sound. A Server Build always has it. |

`--server` and `--connect` start the session as the start scene begins playing, before any `Awake`, so your scripts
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
  "Password": "night owls",
}
```

Every value is optional. The command line wins over `server.json`, which wins over the project's Networking settings.
The editor ignores both. A name the server doesn't know, or a value out of range, is an error that says which:
*"MaxPlayer" isn't a server setting. The file may hold Port, MaxPlayers, TickRate, Timeout, MessageLimit and Password.*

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

Players don't all have a fast network. **Settings > Networking > Testing in the Editor** makes sessions started while
playing in the editor act as though the network were worse. They apply to the server and the client alike, so when
both sides are editors with added latency, the two add up.

| Setting | What it does |
| --- | --- |
| **Connect To** | The address **Networking > Start Client** joins. Add `:port` to use another port. |
| **Latency (ms)** | Milliseconds added to every round trip. |
| **Jitter (ms)** | Up to this many milliseconds more or less for each message, so the lag isn't even. |
| **Packet Loss (%)** | The share of messages lost each way. Reliable messages still arrive, a round trip late. |
| **Duplicates (%)** | The share of unreliable messages that arrive twice. |

These settings stay with the project and never reach a build. In a development build, a script can set
`options.Conditions` to try the same thing:

<!-- fragment -->
```csharp
NetworkOptions options = NetworkOptions.FromSettings();
options.Conditions = new NetworkConditions { AddedLatency = 150, Jitter = 30, PacketLoss = 2 };
Network.StartClient("127.0.0.1", options);
```

A release build ignores `Conditions`.

## What's coming

- **Networked objects and synced values**: objects the server spawns on every client, with values kept in step.
- **Messages between scripts**: methods a client calls on the server, and the server on clients.
- **Smooth movement**, **testing several players from one editor**, **large worlds** with many players, and
  **player-hosted games**.
