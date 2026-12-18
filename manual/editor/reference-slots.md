# Reference slots

A reference slot is a field in the Properties panel that holds something else: a Mesh Renderer's **Material**, a
material's **Base Map**, a script's `GameObject` or `Light` property, a font, a sound, a prefab in a foliage layer.
It shows the name of what it holds, or **None (Material)** when it is empty.

- **Click** the slot to pick from a list of everything that fits, with None first.
- **Drag** a file from the Assets panel, or an object from the Hierarchy, onto it.
- **Right-click** it for a menu about what it holds.

## The right-click menu

| Item | What it does |
| --- | --- |
| Properties | Shows what the slot holds in the Properties panel: the material, texture, sound, data asset or other file, or the object. A **prefab** opens on its own, as **Open** does, and **Back to Scene** returns. |
| Show in Assets | Selects the file (or built-in asset) in the Assets panel. For a file slot or a slot that holds a prefab. |
| Select in Hierarchy | Selects the object, as clicking its row would. For a slot that holds an object in the scene. |

The items are greyed out when the slot is empty, its file is missing, or the Properties panel can't show that kind of
file (a scene or a sky).

## Going back

**Properties** keeps your place. A **← Back to ...** bar appears at the top of the Properties panel, named after what
it showed before, and clicking it shows that again. You can keep following slots, say from an object to its material
and from there to the material's normal map, and each Back goes one step up. Selecting something else, in the
Hierarchy, the Scene view or the Assets panel, starts over and the bar goes away.

**Properties** on an object slot shows that object without selecting it, so the Scene view keeps the object you were
working on selected. Use **Select in Hierarchy** to select it instead.
