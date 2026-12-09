# Editing several objects at once

Select several objects and the Properties panel edits all of them together: change a light's Intensity once and
every selected light takes it.

## Selecting several objects

In the Hierarchy:

| Click | What it does |
| --- | --- |
| Click | Selects one object. |
| Ctrl+click | Adds the object to the selection, or takes it out. |
| Shift+click | Selects every row from the last clicked one to this one. |
| Shift+Up / Shift+Down | Grows or shrinks the selection one row at a time. |

On macOS, use Cmd instead of Ctrl. The object clicked last is the *active* one: the Scene view frames it first, and
the Properties panel lists components in its order.

## What the Properties panel shows

- **Active, Static, the name, Layer and the Transform**: every object has them, so they always show.
- **Components**: only the ones every selected object has, matched by kind. Select ten lamps that all have a Light
  and the Light shows; a Mesh Renderer that only some of them have does not. An object with two components of the same
  kind (two Audio Sources) pairs them up in order.

A value that is the same on every object shows as usual. A value that differs shows a long dash, **—**:

| Field | Mixed look |
| --- | --- |
| Number, slider, X / Y / Z | **—** in the box, on each number that differs (Position X can be mixed while Y is not). |
| Checkbox | A dash in the box. |
| Dropdown | **—** as the choice. |
| Color | A grey swatch with **—**. |
| Text, name, file slot | **—** in place of the text or file name. |

## Changing a value

Change any field the usual way: type, drag the label, pick from the dropdown or the color picker. Every selected
object gets the new value, including fields that showed **—**:

- Typing in a mixed number box starts from an empty box. Dragging its label starts from the active object's value.
- In a row of X, Y and Z, only the number you change is set. Typing 5 in Position Y moves every object to height 5
  and leaves each one's X and Z where they were. The same goes for vector fields of scripts.
- A mixed checkbox becomes checked on the first click.
- Typing a name renames every selected object.

Each change is **one undo step** for all the objects ("Change Intensity on 11 Objects"), and a drag is one step from
start to end, as with a single object.

The menu on a component's header works on all of them too: **Remove Component**, **Paste Component Values** and
**Paste *Kind* as New** act on every selected object, and **Add Component** adds the component to each of them.
Moving components up and down works one object at a time.

## Edited one object at a time

Some fields show their value (or **—**) without letting you change it while several objects are selected:

- references to other objects and components, lists, and event lists (On Click and the like);
- a UI object's rectangle (anchors, position and size): Rotation and Scale still work for several;
- a prefab copy's bar (Open, Select, Changes) and the marks beside changed fields.

Select one object to edit those.
