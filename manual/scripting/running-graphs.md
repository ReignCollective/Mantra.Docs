# Running graphs

A graph kind decides what its graphs **do**: a conversation is walked one line at a time, a blend tree is worked out
every frame, a shader graph becomes shader code. Mantra gives every kind the same parts to build that from, so no
kind writes its own walking order, loop finding or hot reload:

| Part | For | What it does |
| --- | --- | --- |
| `GraphCompiler.Prepare` | every kind | Checks a graph and makes it ready to run (below) |
| `GraphWalker` | step-by-step graphs: dialogue, quests, sequences | Follows control links node by node; nodes can wait across frames |
| `GraphPlan` | every-frame values: blend trees, procedural values | Works out every value node in order, without allocating |
| `GraphCodeWriter` | graphs that become code: shaders | Asks each node for its line of code |
| `GraphAsset`, `GraphInstance` | games | A loaded graph file, and one running copy of it with its own parameter values |

Graphs themselves (kinds, node types, ports) are covered in [Node graphs](node-graphs.md).

## Nodes that run

A node runs by implementing one of three interfaces:

- `IFlowNode`: a walker **enters** it when control reaches it, and it answers what happens next:
  `WalkStep.Continue("port")` (carry on through that control output), `WalkStep.Wait` (stay, and be asked again on
  the next update), or `WalkStep.End`.
- `IDataNode`: it **works out** its outputs from its inputs (`Evaluate`).
- `ICodeNode`: it **writes** its code (`EmitCode`).

Nodes read inputs and write outputs through the `NodeContext` they are given, by the port's index among the node's
inputs or outputs (fastest) or by its ID. Keep no state in the node object: every running copy of the graph shares
it. A node's own fields are its settings.

Here is a small quest kind whose graphs can be walked: a Start node, an objective that waits until the game says it is
done, a branch on a parameter, and an Add node for values.

```csharp
using System;
using Mantra.Engine;
using Mantra.Engine.Graphs;

[GraphKind("quest", Extension = ".quest", Name = "Quest")]
public sealed class QuestGraph : GraphKind
{
    public override bool Allows(Type nodeType) => typeof(QuestNode).IsAssignableFrom(nodeType) || base.Allows(nodeType);
    public override System.Collections.Generic.IReadOnlyList<string> RequiredNodes => ["quest.start"];

    // Walkers start at the roots; preparing drops nodes the roots never reach.
    public override bool IsRoot(Node node) => node is StartNode;

    // Get Parameter and Set Parameter nodes, and subgraphs, in quest graphs.
    public override bool UsesParameterNodes => true;
    public override bool AllowsSubgraphs => true;

    protected override void DefinePortTypes(PortTypeTable types) =>
        types.Add(PortTypes.Flow).Add(PortTypes.Bool).Add(PortTypes.Float).Add(PortTypes.Text);
}

public abstract class QuestNode : Node;

[NodeType("quest.start", "Quest/Start", Unique = true)]
public sealed class StartNode : QuestNode, IFlowNode
{
    [Output("next")] public Flow Next;

    public WalkStep Enter(in NodeContext context) => WalkStep.Continue("next");
}

[NodeType("quest.objective", "Quest/Objective")]
public sealed class ObjectiveNode : QuestNode, IFlowNode
{
    [Input("in")] public Flow In;
    [Output("done")] public Flow Done;
    public string Text { get; set; } = "";

    // Waits here until the game calls instance.Continue(nodeId, "done").
    public WalkStep Enter(in NodeContext context) => WalkStep.Wait;
}

[NodeType("quest.branch", "Logic/Branch")]
public sealed class BranchNode : QuestNode, IFlowNode
{
    [Input("in")] public Flow In;
    [Input("if")] public bool If;
    [Output("yes")] public Flow Yes;
    [Output("no")] public Flow No;

    // "if" is worked out just before the walker enters this node.
    public WalkStep Enter(in NodeContext context) => WalkStep.Continue(context.In<bool>("if") ? "yes" : "no");
}

[NodeType("quest.add", "Math/Add")]
public sealed class AddNode : QuestNode, IDataNode
{
    [Input("a")] public float A;
    [Input("b")] public float B;
    [Output("sum")] public float Sum;

    // Inputs 0 and 1 are "a" and "b"; output 0 is "sum".
    public void Evaluate(in NodeContext context) => context.Out(0, context.In<float>(0) + context.In<float>(1));
}
```

A node that waits can tell how long it has waited with `context.TimeInNode`, so a Delay node is
`context.TimeInNode >= Seconds ? WalkStep.Continue("next") : WalkStep.Wait`. A control output linked to several
nodes starts a walk down each, so a graph can do several things at once. A node that implements none of the
interfaces passes control on through its first control output.

## Running a graph from a script

Load the file as a `GraphAsset` (loaded once and shared), and make a `GraphInstance` for each thing that runs it.
Each instance has its own parameter values and its own place in the graph:

```csharp
using Mantra.Engine;
using Mantra.Engine.Graphs;

public class QuestGiver : Component
{
    public string QuestFile = "Quests/Lost Key.quest";   // an asset ID or a path under Assets

    private GraphInstance? _quest;

    protected override void Start()
    {
        GraphAsset? asset = GraphAsset.Load(QuestFile);
        if (asset is null || asset.Prepared is null)
        {
            Debug.LogWarning($"The quest can't run: {asset?.Diagnostics}");
            return;
        }

        _quest = asset.CreateInstance(GameObject);
        _quest.SetParameter("Gold", 25f);   // by the parameter's name
        _quest.NodeEntered += (_, node) => Debug.Log($"Quest step: {node.Node?.Title}");
        _quest.Finished += _ => Debug.Log("Quest finished");
        _quest.Start();                    // a walk at each Start node
    }

    protected override void Update()
    {
        _quest?.Update(Time.DeltaTime);    // walks move on; waiting nodes are asked again
    }

    // The game calls this when the player picks up the key.
    public void FoundKey(string objectiveNodeId)
    {
        _quest?.Continue(objectiveNodeId, "done");
    }
}
```

- `GetParameter<T>(name)` reads this instance's value, `HasParameter(name)` asks, and `instance.Parameters` lists
  them. Values are converted between number types (`SetParameter("Gold", 25)` sets a float parameter).
- `instance.Read<T>(nodeId, port)` gives the last value an output had.
- For every-frame graphs, call `instance.Evaluate()` instead of `Update`: it runs the asset's plan once.
- `instance.Walker.SavePositions()` gives the node IDs the walks are on (for a save game), and
  `Walker.Restore(positions)` puts them back.

## Preparing

`GraphCompiler.Prepare(graph)` is what every part above starts from. It:

1. **Checks** the graph (`graph.Validate()`). Errors stop it: the result has `IsValid` false and its `Diagnostics`
   say why.
2. **Copies in subgraphs** the kind inlines (see [Subgraphs](node-graphs.md#subgraphs-and-nested-graphs)); their
   nodes get paths like `n1a2b/n77f0` (the Subgraph node's ID, then theirs).
3. **Drops** reroutes (links through them go straight), groups and comments, and, when the kind has roots
   (`IsRoot`), every node the roots don't reach through control links or read values from.
4. **Adds conversions** where a link joins two types (an int into a float input), as nodes of their own.
5. **Orders** the nodes so each comes after every node it reads from, and numbers every value: each output,
   parameter and unlinked input gets a slot in a `ValueStore`.

The `PreparedGraph` it gives never changes. Kinds with a runnable form of their own turn it into that in
`GraphKind.Compile`. `GraphCompiler.PrepareEveryNode(graph)` is the same but keeps the nodes no root uses: for
editors that show every node's value (a shader graph's previews), not for running.

## Every-frame graphs: GraphPlan

`GraphPlan.Build(prepared)` lists the value nodes in order. `plan.Run(values)` runs them: a tight loop over
preallocated slots that allocates nothing (a 10,000-step plan included) and looks nothing up by name. One plan serves
every instance; each has its own `ValueStore`. When a kind's nodes only read inputs and write outputs
(`NodesArePure`), a plan skips steps whose inputs didn't change since they last ran.

## Graphs that become code: GraphCodeWriter

`new GraphCodeWriter(prepared, typeName, literal).Write()` asks each `ICodeNode`, in order, for its code. A node reads
its inputs as expressions (`code.Input(0)`) and gives each output an expression (`code.Output(0, "a + b")`), which
becomes a variable; two nodes that write the same expression share one variable. The result's `NodeAtLine(line)`
names the node that wrote a line, so a compiler error can be shown on the node, and `ExpressionOf(slot)` names the
variable (or expression) a node's output was written as, for code added after the nodes'. Compiling the code is the
kind's job.

A few writer settings help languages with rules of their own: `ReservedNames` (names no variable may take, such as
the language's keywords), `InlineConversions` (write a type conversion inside the expression that uses it instead of
as its own variable), `Data` (any object the kind wants its nodes to reach, as `code.Data`), and `OtherNode` (writes
nodes that aren't `ICodeNode`s, such as a subgraph's Subgraph Input when the subgraph is written alone). Shader graphs
use all four.

## Hot reload

Graph files loaded with `GraphAsset.Load` are read again when they change while the editor runs (a save in the Graph
panel, or another program). The asset prepares the new version, and each instance moves to it the next time it is
used: walks stay on the same nodes and values stay where the same node is still there, so a conversation goes on
from the same line. A kind can start its instances over instead (`RestartInstancesOnReload`). When the new version
has errors, the last good one keeps running and the errors go to the Console. A graph that uses a subgraph is
rebuilt when the subgraph changes.

## Debugging and the profiler

The Graph panel's live view ([Watching a graph run](../editor/graph-panel.md#watching-a-graph-run)) and
**Pause Here** use `GraphDebugger`, which tools of your own can use too. It only works in the editor and Development
builds, and only while `GraphDebugger.Enabled` is on (the editor turns it on during Play). Otherwise a running graph
checks one flag per step and records nothing.

- `GraphDebugger.Instances` lists the graph instances that are alive, and `InstancesOf(file)` lists those that run a
  file or use it as a subgraph.
- `GraphDebugger.Watch(instance)` gives a `GraphWatch`. Its `ActiveNodes` are the nodes the walks are on now, and
  `PassedSince(time)` lists the wires control passed along, with when (times are `GraphDebugger.Now`).
- `GraphDebugger.TryPeek(instance, key, port, output, out value)` reads the last value of a data port.
- `GraphDebugger.SetBreakpoint(key, true)` makes a walk that enters the node wait there for one update and raises
  `BreakpointHit`; the next update goes on from the node.

Nodes are named by a key, `GraphDebugger.KeyOf(node)`: the graph file's full path, then the IDs of any nested
graph nodes holding the node, then its own ID. The editor and the running game load the same file separately, so the
key, not the node object, is what they share.

Graphs show in the Profiler panel (**Window > Profiler**) and in `--profile-run` reports under a marker per kind, `Graphs.<Kind name>` (in Scripts),
around each walker update and plan run. The `Graphs.Steps` counter is how many nodes ran in the frame, and
`Graphs.Instances` how many graph instances there are (editor and Development builds).

## Checking every graph from the command line

```bash
Mantra.Editor --validate-graphs ~/Documents/Mantra/MyGame
```

compiles the project's scripts (where the graph kinds are), then checks and prepares every graph file in its Assets
folder, the way a game would, and prints each problem with its file and node. It exits with 0 when no graph has
errors (warnings are listed), 1 when one has, and 2 when it can't start (no such project, scripts that don't compile).
Add `--no-build` to use the scripts as last built. Use it in a build script or CI to stop a broken graph from
shipping.
