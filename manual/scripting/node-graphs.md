# Node graphs

A **node graph** is a file of nodes joined by links: a quest's steps, a conversation, a skill tree. Mantra has one
graph system that every kind of graph builds on, and your scripts can make **graph kinds of their own**. Each kind
picks its file extension, its node types and the types of value its ports carry; the engine saves and loads the
graphs, checks every link, and tells you what is wrong with a graph.

Graphs are edited in the [Graph panel](../editor/graph-panel.md), made and read from scripts (below), and saved as
plain text you can read and edit by hand. How a kind's graphs run (walked step by step, worked out every frame, or
turned into code) is in [Running graphs](running-graphs.md).

## Making a graph kind

A kind is a class that extends `GraphKind`, marked with `[GraphKind]`. Its ID is saved in every graph file, and its
extension is the extension of its files:

```csharp
using System;
using Mantra.Engine;          // [ToolTip], [TextArea] and the other inspector attributes
using Mantra.Engine.Graphs;

[GraphKind("quest", Extension = ".quest", Name = "Quest")]
public sealed class QuestGraph : GraphKind
{
    // Quest graphs hold quest nodes (and the reroute points every kind may use).
    public override bool Allows(Type nodeType) => typeof(QuestNode).IsAssignableFrom(nodeType) || base.Allows(nodeType);

    // Every quest graph needs exactly one Start node; a new graph gets one.
    public override System.Collections.Generic.IReadOnlyList<string> RequiredNodes => ["quest.start"];

    protected override void DefinePortTypes(PortTypeTable types)
    {
        types.Add(PortTypes.Flow).Add(PortTypes.Bool).Add(PortTypes.Int).Add(PortTypes.Text);
        types.AddConversion(PortTypes.Int, PortTypes.Bool, v => (int)v! != 0);   // an int may feed a bool input
    }
}

public abstract class QuestNode : Node;

[NodeType("quest.start", "Quest/Start", Unique = true)]
public sealed class StartNode : QuestNode
{
    [Output("next")] public Flow Next;
}

[NodeType("quest.objective", "Quest/Objective")]
[ToolTip("Something the player must do.")]
public sealed class ObjectiveNode : QuestNode
{
    [Input("in")] public Flow In;
    [Output("next")] public Flow Next;
    [Input("count")] public int Count = 1;      // used while nothing is linked to it

    [TextArea, Inline] public string Text { get; set; } = "";

    public override string Title => Text.Length > 0 ? $"Objective: {Text}" : base.Title;

    public override void Validate(GraphDiagnostics diagnostics)
    {
        if (Text.Length == 0)
            diagnostics.Warning("The objective has no text.");
    }
}
```

Once the script compiles, the kind and its node types are known everywhere, and forgotten again when scripts reload.

## Node types

A node type is a class that extends `Node` (here through `QuestNode`), marked `[NodeType(id, menuPath)]`:

- **The ID is what files save**, never the class name, so you can rename or move the class freely. If you change the
  ID itself, keep the old one in `FormerIds = ["old.id"]` so older graphs still load.
- **Ports** are fields or properties marked `[Input]` or `[Output]`. The member's type picks the port's type:
  `Flow` for "go on from here", `bool`, `int`, `float`, `Vector2`/`Vector3`/`Vector4`, `string` (text). Give a port
  an ID (`[Input("count")]`) so renaming the member later doesn't break links; old port IDs go in `FormerIds` too.
- A data input's member holds the value it uses **while nothing is linked to it**, saved with the graph. An input
  that reads something else while unlinked (a shader graph's UV input reads the mesh's UVs) says so with
  `WhenUnlinked = "the material's UV"`: it has no value on the node, and its tooltip in the graph editor says what it
  reads. The node's code decides what that is.
- **Settings** are the node's other fields and properties, saved by the same rules as a component's (see
  [Inspector fields](inspector-fields.md)), with the same attributes: `[Range]`, `[ToolTip]`, `[TextArea]`, `[Asset]`...
  `[Inline]` also shows a setting on the node itself in the graph editor.
- `Unique = true` allows one such node per graph; `Required = true` on an input makes the graph invalid until it is
  linked.
- Override `Title` for a title that shows a setting, and `Validate` to report problems with the node's settings.

### Changing a node type later

When a node's settings change shape, raise its `Version` and bring older data up to date in `Upgrade`. It gets the
saved settings before they are read:

```csharp
using System.Text.Json.Nodes;
using Mantra.Engine.Graphs;

[NodeType("quest.reward", "Quest/Reward", Version = 2)]
public sealed class RewardNode : Node
{
    [Input("in")] public Flow In;

    public int Coins { get; set; }

    // Version 1 saved "Gold" as text.
    public override void Upgrade(JsonObject fields, int fromVersion)
    {
        if (fromVersion < 2 && fields["Gold"] is JsonValue gold && int.TryParse(gold.GetValue<string>(), out int coins))
        {
            fields.Remove("Gold");
            fields["Coins"] = coins;
        }
    }
}
```

## Ports made from a list

A node can add ports from its own settings by overriding `DefinePorts`: one output per choice, one per case. Make the
list's items extend `GraphListItem`: each item keeps a hidden ID, and the port made from it uses that ID, so deleting
the second choice keeps the links of the third.

```csharp
using System.Collections.Generic;
using Mantra.Engine.Graphs;

public sealed class Answer : GraphListItem
{
    public string Text { get; set; } = "";
}

[NodeType("quest.ask", "Quest/Ask")]
public sealed class AskNode : Node
{
    [Input("in")] public Flow In;

    public List<Answer> Answers { get; set; } = new();

    protected override void DefinePorts(PortBuilder ports)
    {
        foreach (Answer answer in Answers)
            ports.Output(answer.ItemId, PortTypes.Flow, answer.Text);
    }
}
```

After changing the list from a script, call `graph.RefreshNode(node)` so new items get IDs and the ports are built
again.

## Node previews

A node can show a small preview under its ports in the Graph panel: a flat color, a curve, or an image. Give its size
with `PreviewSize` and say what to show in `Preview`:

```csharp
using System.Numerics;
using Mantra.Engine.Graphs;

[NodeType("talk.mood", "Talk/Mood")]
public sealed class MoodNode : Node
{
    [Output("mood")] public float Mood;

    public Vector4 Color { get; set; } = new(0.9f, 0.5f, 0.2f, 1f);

    public override Vector2 PreviewSize => new(120f, 24f);

    public override NodePreview? Preview() => new NodePreview.Swatch(Color);
}
```

- `NodePreview.Swatch(color)` fills the area with a color (red, green, blue, alpha from 0 to 1).
- `NodePreview.Curve(values, min, max)` draws a line through evenly spaced values.
- `NodePreview.Image(texture, uv)` shows a texture from the editor's UI textures, for kinds that render their own
  previews (a shader graph's node preview, a pose). `uv` (x, y, width, height, from 0 to 1) picks one part of it,
  so many nodes can share one picture with a tile each.

`Preview` is only called for nodes on screen, a few per frame, so it may do some work. A preview that throws shows
nothing. `node.PreviewHidden` is true when someone hid the node's preview in the editor (Hide Preview).

## Port types and links

`PortTypes` holds the shared types: `Flow`, `Bool`, `Int`, `Float`, `Vector2`, `Vector3`, `Vector4`, `Color`,
`Text`, `Object` and `Any`. A kind lists the ones it uses, can add its own (`new PortType("pose", "Pose", typeof(Pose))`),
and says which may feed which with `AddConversion`. A type whose values only come through links (a shader graph's
Texture, picked on a parameter) sets `InlineOnNodes = false`, so its unlinked inputs have no value on the node.

A link always goes from an output to an input, and the engine checks each one:

- The types must match or have a conversion ("Text can't connect to Float.").
- A data input takes one link, and so does a flow output: linking another replaces the old one. Data outputs and
  flow inputs take many.
- Data links may not form a loop (a value can't depend on itself). Flow links may: a quest can go back to an
  earlier step.

**Generic ports** take their type from what is linked: mark them `Dynamic = "T"` and list the types they may become
with `[DynamicType("T", "float", "vector3")]` on the node. An Add node fed a float and a vector3 works in vector3
(float converts to vector3), and is a float while nothing is linked.
By default a generic node also takes a type from what its outputs feed; a kind with
`GenericTypesFollowInputs => true` (shader graphs) looks only at the inputs while any is linked, so an Add of two
floats stays a float and converts where it's used.

## Making, saving and loading graphs from a script

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Engine.Graphs;

public class QuestTools : Component
{
    public void MakeExample(string path)
    {
        // GraphRegistry.Kind<QuestGraph>() works too, in the same script as the kind.
        GraphKind quest = GraphRegistry.FindKind("quest")!;
        Graph graph = quest.CreateGraph();   // with its Start node
        Node start = graph.Nodes[0];

        Node find = graph.CreateNode(GraphRegistry.FindNodeType("quest.objective")!, new Vector2(240, 0));
        graph.Connect(new PortRef(start.Id, "next"), new PortRef(find.Id, "in"));

        if (!graph.TryConnect(new PortRef(find.Id, "next"), new PortRef(start.Id, "next"), out _, out string? why))
            Debug.Log($"Not linked: {why}");   // "Both ports are outputs: link an output to an input."

        GraphSerializer.Save(graph, path);
    }

    public void Check(string path)
    {
        Graph graph = GraphSerializer.Load(path, warning => Debug.LogWarning(warning));
        foreach (GraphDiagnostic problem in graph.Validate().Items)
            Debug.Log(problem.ToString());
    }
}
```

`graph.Validate()` lists every problem: wrong link types, inputs that need a link, loops, a missing Start node, and
what each node's and kind's own `Validate` reports. Each problem names the node, port or link it is about.

## The file

Graph files are JSON with one line per node and per link, so a change shows as a small diff and merges well:

<!-- fragment -->
```json
{
  "format": "mantra.graph",
  "version": 1,
  "kind": "quest",
  "nodes": [
    {"id":"n3fa1","type":"quest.start","pos":[0,0]},
    {"id":"n7b20","type":"quest.objective","pos":[240,0],"fields":{"Text":"Find the key"},"inputs":{"count":1}}
  ],
  "links": [
    {"id":"l01c3","from":"n3fa1.next","to":"n7b20.in"}
  ]
}
```

Every node, link, group, comment and parameter has a short ID that never changes. Loading never throws data away: a
node whose type is gone (a deleted script, or one that doesn't compile) loads as a **Missing** node that keeps its
settings and links and is written back as it was, and entries the engine doesn't know are kept too.

## Subgraphs and nested graphs

There are two ways to put a graph inside a graph:

- **Subgraphs** are graph files used by other graphs of the same kind, like a function: a "Greet the player" graph
  used in many conversations. A kind allows them with `AllowsSubgraphs => true`. The subgraph's **Subgraph Input**
  and **Subgraph Output** nodes list its ports (each row has a name and a type), and a **Subgraph** node using the
  file shows those rows as its ports. Rows are linked by their IDs, so renaming one keeps every link. A subgraph that
  uses itself, directly or through others, is an error. When a graph is prepared to run, the subgraph's nodes are
  copied in (`InlinesSubgraphs`, the default), or kept as one node for kinds that call subgraphs themselves. A graph
  with a Subgraph Input or Output node is a subgraph (`graph.IsSubgraph`). By default a subgraph also needs the kind's
  `RequiredNodes`; a kind whose subgraphs do without them (a shader subgraph has no Surface Output) says
  `SubgraphsHaveRequiredNodes => false`, and **Make Subgraph** then leaves them out.
- **Nested graphs** belong to one node and are saved inside it, in the same file: a state machine inside a state.
  Make a node type that extends `NestedGraphNode` and names its child's kind:

```csharp
using System;
using Mantra.Engine.Graphs;

[GraphKind("machine", Extension = ".machine", Name = "State Machine")]
public sealed class MachineGraph : GraphKind
{
    public override bool Allows(Type nodeType) => nodeType == typeof(StateNode) || nodeType == typeof(SubMachineNode) || base.Allows(nodeType);

    protected override void DefinePortTypes(PortTypeTable types) => types.Add(PortTypes.Flow);
}

[NodeType("machine.state", "State", PortLayout = PortLayout.Anywhere)]
public sealed class StateNode : Node
{
    public string Clip { get; set; } = "";
}

// A state that is a whole state machine of its own.
[NodeType("machine.sub", "Sub-Machine", PortLayout = PortLayout.Anywhere)]
public sealed class SubMachineNode : NestedGraphNode
{
    public override GraphKind ChildKind => GraphRegistry.Kind<MachineGraph>();
}
```

`node.Child` is the graph inside (made, with its kind's required nodes, the first time it is used), and
`graph.Owner` is the node holding a nested graph. In the file the child is written out in full under the node,
indented, so an edit inside it still changes only a line or two. Problems inside show on the node.

To make a subgraph from part of a graph in a script, `Subgraphs.Cut(graph, nodeIds)` copies the nodes into a new
graph (links that crossed the cut become its Input and Output rows); save that file, then `Subgraphs.Replace(cut,
reference)` puts a Subgraph node using it where the nodes were. The Graph panel's **Make Subgraph** does both.

## Also in a graph

- **Parameters** (`graph.AddParameter`): named, typed values of the whole graph, such as a quest's variables. Kinds
  with `UsesParameterNodes => true` get **Get Parameter** and **Set Parameter** nodes, which name a parameter by its
  ID (so renaming it keeps them working). Each running copy of a graph has its own values
  ([Running graphs](running-graphs.md)).
  Kinds with `ParameterHints => true` also show a parameter's `Range`, `ToolTip` and `Header` in Properties (saved
  with the graph, for the kind to use). `parameter.Rename(name)` renames one and remembers the old name in
  `FormerNames` (saved with the graph), for kinds whose values are kept elsewhere under the name: renaming an exposed
  shader graph parameter in the graph editor does this, so materials keep their values.
- **Groups** and **comments**: frames and notes for the graph editor.
- **Graph settings**: a kind can name a `GraphSettings` class (`SettingsType`) for values of the whole graph.
- **Links with settings**: a kind can name its own `Link` class (`LinkType`) whose fields are saved with each link,
  and nodes marked `PortLayout = PortLayout.Anywhere` link from anywhere on their border: the pieces a state machine
  needs.
