# The Graph panel

Node graph files (see [Node graphs](../scripting/node-graphs.md)) open in the **Graph panel**. Each graph file is a
tab of its own, so you can have several open and dock them anywhere, like any panel. The editor remembers the open
graphs with the layout and opens them again next time.

## Making and opening a graph

- **Create**: right-click in the Assets panel, **Create > Graph**, then the kind (each graph kind your scripts define
  is listed there). The new graph starts with the nodes its kind needs, such as a Start node.
- **Open**: double-click a graph file in the Assets panel, or right-click it and choose **Open**. The first time, it
  opens as a tab beside the Scene view.

A graph is **saved as you edit it**, after each change (one drag, one link, one field). There is no unsaved state to
lose, and a graph changed by another program (a text editor, a git checkout) is read again as soon as the editor
notices.

If the scripts that define a graph's kind have not loaded yet (they are still compiling, or have errors), its tab
says it is waiting for them and opens the graph once they load.

## Moving around

| To | Do |
| --- | --- |
| Pan | Drag with the middle mouse button, or right-drag on empty space |
| Zoom | Scroll, at the pointer (10% to 200%) |
| Frame the selection | F |
| Frame the whole graph | A, or **Frame All** on the toolbar |
| Show or hide the minimap | **Minimap** on the toolbar. Click or drag in the minimap to go there |

Zoomed out below 50%, nodes show only their titles, so big graphs stay readable.

## Nodes and links

| To | Do |
| --- | --- |
| Add a node | Space, or right-click on empty space > **Add Node...**, then search or browse the list. Search also finds nodes by the types they give: type `vector3` to list every node that gives a Vector3, after the nodes named that way |
| Link two ports | Drag from one port to the other. The wire turns green where the link is allowed, and red with the reason where it isn't (another type, a loop, a node linked to itself) |
| Add a linked node | Drag a wire from a port and let go on empty space: the list shows only nodes that can link to that port |
| Cut a wire | Alt+click it, or select it and press Delete |
| Cut all of a port's wires | Alt+click the port, or right-click it > **Cut Links** |
| Add a reroute point | Double-click a wire, or right-click it > **Add Reroute** |
| Put a node into a wire | Drag a node with no links of its own onto a wire |
| Put a new node into a wire | Point at a wire and press Space, or right-click it > **Insert Node...**. The list shows only nodes that can take the wire's value and give what its end needs; the new node goes between the wire's ends, in one undo step |
| Select | Click; Shift or Ctrl+click adds and removes; drag on empty space for a box; Ctrl+A for all |
| Move | Drag a node, or any of the selected ones. **Snap** on the toolbar snaps to the grid |
| Collapse a node | Right-click > **Collapse or Expand** |
| Delete | Delete or Backspace. Nodes a graph must have (such as its Start) stay |

Nodes with problems show a badge: red for errors, yellow for warnings. Hover the node for the message. The toolbar
counts the graph's errors and warnings; hover the count for the list.

## Groups and comments

- **Group** (Ctrl+G, or right-click > **Group Selection**): a frame around the selected nodes, or an empty one at
  the pointer. Dragging a group's title bar moves it with the nodes inside it. Drag its bottom-right corner to
  resize it, and double-click its title to rename it.
- **Comment** (right-click on empty space > **Add Comment**): a note on the graph. Double-click it to edit the text.

## Copy, paste and duplicate

| Command | Shortcut |
| --- | --- |
| Copy | Ctrl+C |
| Cut | Ctrl+X |
| Paste | Ctrl+V (at the pointer) |
| Duplicate | Ctrl+D |

A copy takes the selected nodes, the links between them, and the selected groups and comments. It goes to the
system clipboard as graph text, so you can paste it into another graph of the same kind, into another Mantra editor,
or into a text file and back. Pasted nodes get new IDs. Pasting into a graph of another kind keeps only the nodes
that kind allows, and the status bar says what was left out.

Copied **Get Parameter** and **Set Parameter** nodes bring their parameters with them. Pasted into another graph,
they use its parameter of the same name and type, or the graph gets a copy of the parameter (with its value, range
and tooltip; named "Speed 2" when a parameter of another type already has the name). The status bar names the
parameters that were added, and one undo takes the nodes and those parameters away.

## Editing a node's values

Select a node, and the **Properties** panel shows its fields, then a row for each input that has no link: the value
the input uses when nothing is linked to it. Select several nodes of one type to set a value on all of them at once.
A selected link is named by the nodes and ports it joins ("Link Smoothstep to Lerp (T)") and shows the link's own
fields (in graph kinds whose links have settings). With nothing selected, Properties shows the graph's settings.

## Lists of rows

Some nodes have a list of rows that each make a port: a choice's answers, a subgraph's inputs. With one such node
selected, Properties shows each row's fields with a **Remove** button, and **Add to ...** at the end. Removing a row
removes the links to its port.

## Parameters

With nothing selected, Properties lists the graph's **Parameters**: values of the whole graph, such as a quest's
gold or a character's speed, that each running copy of the graph can set (see [Running graphs](../scripting/running-graphs.md)).
Each has a name, a type, a starting value and **Exposed** (shown where the graph is used, to set per use). **Add
Parameter** adds one; **Remove Parameter** removes it.

In [shader graphs](../components/shader-graphs.md#parameters), a parameter also has a **Range** (two numbers, `0, 1`;
leave it empty for none), a **Tooltip** and a **Header**, which the material's field uses.

In graph kinds that use them, a **Get Parameter** node gives a parameter's value and a **Set Parameter** node sets it
when control reaches it. A new one reads the first parameter; pick another in Properties. The **Add Node** list has
a **Parameters** folder with a **Get** entry for each parameter (and a **Set** entry, in kinds that have Set
Parameter nodes), so searching `get speed` adds a Get Parameter that already reads Speed. While you drag a wire
from an input, it lists only the parameters of a type that fits.

## Subgraphs

A **subgraph** is a graph file used as one node in other graphs of the same kind (in kinds that allow them).

- **Make Subgraph**: select some nodes, right-click > **Make Subgraph**. They move to a new graph file in the same
  folder ("Talk Part"), and a Subgraph node using it takes their place, linked as they were. Rename the file in the
  Assets panel if you like; the Subgraph node follows it.
- **Open a subgraph**: double-click the Subgraph node's title (or right-click > **Open Subgraph**). It opens in its own
  tab.
- **Make one by hand**: add a **Subgraph Input** and a **Subgraph Output** node to a graph, and give them rows: each
  row is a port of the Subgraph nodes that use the file. Then add a **Subgraph** node to another graph and pick the
  file in its **Asset** field.

When a subgraph's rows change, every graph using it shows the new ports at once; links to rows that are still there
stay.

## Nested graphs

Some node types hold a graph of their own, saved inside the node (a state machine inside a state). Double-click the
node's title, or right-click > **Open Nested Graph**, to go in: the same tab shows the graph inside, and the toolbar
shows where you are ("Talk > Scene"). Click a name there to go back out. Everything works the same inside, Undo
included: undoing a change made inside goes back inside to show it.

## Watching a graph run

While the game plays, the toolbar of each open graph shows **Watching:** and the running copy it shows, named by
the object that runs it ("Guard > Talk"). Click it to pick another copy when several objects run the same graph.
For the copy you watch:

- **The nodes its walks are on now** have a blue outline. A node inside a subgraph also lights up the Subgraph node
  that leads to it.
- **Wires glow** for a moment as control passes along them, with a dot running from one end to the other.
- **Hover over a data port** to see the value it last had ("Now: 12.5") under its type. Values refresh a few
  times a second.

When Play stops, the marks go away.

## Pause Here

Right-click a node that control reaches (one with flow ports) and pick **Pause Here** to put a breakpoint on it: a
red dot shows left of the node. When a running graph enters that node, Play pauses before the node does anything.
The node's inputs are already worked out, so you can hover over them to see their values. The status bar says where
it stopped ("Paused at Branch in Guard > Talk"), and the graph's tab comes forward with the node framed and that copy
watched. Press Pause again to go on; the graph carries on from the node without stopping there again.
Right-click > **Don't Pause Here** takes the breakpoint off. Breakpoints are kept until you close the editor, and
they apply to every copy of the graph, and to every graph that uses it as a subgraph.

## Previews

Some node types show a small preview under their ports: a color, a curve or an image (see
[Node previews](../scripting/node-graphs.md#node-previews)). Previews are only updated for nodes on screen, a few
each frame, so a big graph stays fast.

To keep a node small, right-click it and pick **Hide Preview**; **Show Preview** brings the preview back. Hidden
previews are saved with the graph. [Shader graphs](../components/shader-graphs.md#previews) preview every node's value.

## Big graphs

A graph of 1,000 nodes stays smooth. When you zoom out far (below half size), nodes draw as plain boxes without text,
and wires use fewer points; zoom back in to read them.

## Undo

Every change in a graph is a step of **Edit > Undo** (Ctrl+Z), like a change in the scene: a drag, a link, a paste,
a value (a number dragged in Properties is one step). Undoing brings the graph's tab to the front (opening it again
if you closed it) and selects what changed. Each step keeps only the parts of the graph it changed, so even very big
graphs keep a long history.
