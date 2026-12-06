# Copying and pasting

## Objects

Select objects in the Hierarchy or the Scene view, then:

| Command | Shortcut | What it does |
| --- | --- | --- |
| Cut | Ctrl+X | Copies the objects and deletes them. |
| Copy | Ctrl+C | Copies the objects, with everything under them. |
| Paste | Ctrl+V | Puts the copies right after the selected object, under the same parent. With nothing selected, they go at the top level of the scene new objects go to. |
| Paste as Child | Ctrl+Shift+V | Puts the copies under the selected object. |
| Duplicate | Ctrl+D | Copies and pastes in one step, right after each original. |
| Delete | Delete | Deletes the objects, while the Hierarchy or the Scene view has the keyboard (as right-click > Delete). |

They are in the **Edit** menu and in the Hierarchy's right-click menu. On macOS, use Cmd instead of Ctrl. While you
type in a text field, these keys edit the text instead.

Copies go through the system clipboard, so they can be pasted:

- **into another scene**, including one opened beside the first (select an object in it, or its scene row, first);
- **after Stop**: copy objects while the game runs, press Stop, and paste them back into the scene you are editing;
- **into another Mantra editor** of the same project.

Each pasted object gets a new identity. References between the copied objects point to the new copies: a copied
door's script that points at its own handle points at the copy's handle. References to other objects are kept when
you paste into the same scene, and left empty in another scene, where those objects don't exist. Copies of a prefab
stay linked to it, with their changes. Paste and Cut are single steps that **Edit > Undo** takes back.

## Component values

The menu on each component's header in the Properties panel (the three dots) has:

| Command | What it does |
| --- | --- |
| Copy Component | Copies the component's values. For a Transform: its position, rotation and scale. |
| Paste Component Values | Sets this component's values to the copied ones. Only for a component of the same kind. |
| Paste *Kind* as New | Adds a new component of the copied kind to this object, with the copied values. |

Pasting values is one step that Undo takes back. Copy Component works while playing too, so you can tune a value in
the game, copy it, press Stop and paste it (or use **Keep Values After Stop**, see
[Playing your game in the editor](playing.md#keeping-values-after-stop)).
