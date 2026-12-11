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
| Add a node | Space, or right-click on empty space > **Add Node...**, then search or browse the list |
| Link two ports | Drag from one port to the other. The wire turns green where the link is allowed, and red with the reason where it isn't (another type, a loop, a node linked to itself) |
| Add a linked node | Drag a wire from a port and let go on empty space: the list shows only nodes that can link to that port |
| Cut a wire | Alt+click it, or select it and press Delete |
| Cut all of a port's wires | Alt+click the port, or right-click it > **Cut Links** |
| Add a reroute point | Double-click a wire, or right-click it > **Add Reroute** |
| Put a node into a wire | Drag a node with no links of its own onto a wire |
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

## Editing a node's values

Select a node, and the **Properties** panel shows its fields, then a row for each input that has no link: the value
the input uses when nothing is linked to it. Select several nodes of one type to set a value on all of them at once.
A selected link shows the link's own fields (in graph kinds whose links have settings), and with nothing selected
Properties shows the graph's settings.

## Undo

Every change in a graph is a step of **Edit > Undo** (Ctrl+Z), like a change in the scene: a drag, a link, a paste,
a value (a number dragged in Properties is one step). Undoing brings the graph's tab to the front (opening it again
if you closed it) and selects what changed. Each step keeps only the parts of the graph it changed, so even very big
graphs keep a long history.
