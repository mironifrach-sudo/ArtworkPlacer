# ArtworkPlacer

Revit 2024 add-in that automatically places artwork on walls and TVs in meeting rooms, and lines up artwork heights.

## The Qbiq Tools tab

Two buttons: **Room Studio**, which does all the room dressing, and **Align Heights**, which fixes artwork that's already placed. (Place Artwork, Place TV and Place Logo are now steps inside Room Studio.)

## Room Studio, step by step

The steps bar under the title runs left to right; each step shows only its own options, and a click on a wall does what that step is about (the chip at the top left of the plan says what).

1. **Path & rooms**: load the Enscape camera path (.xml). It's drawn on the plan in purple, from Start to End, with a mark for where the camera looks at each keyframe, so you only detail what the video shows. It's saved with the project. Below it: where the rooms come from (Revit or the Qbiq design JSON). Creating a path here comes with the new path tool.
2. **Artwork**: pick a **section in the template** (Artwork_Qbiq, Artwork_HQ…) and its pieces show as a gallery of pictures; click a piece to take it out or put it back (All / None). The ticked pieces are shared out in a random order, the same each time until you click **Mix again**. A section also includes pieces just behind its far clip, and the note under the gallery lists pieces that can't go on a wall and why. Then amount, Suggest artwork; where artwork can go; the team's heights and spacing. With a camera path loaded, **Only suggest where the camera sees** (on by default) keeps suggestions to walls up to 12 m from the path that the camera faces (within 60° of where it looks), with no wall in between; doors and glass walls let it see through. Walls you click yourself always count.
3. **TVs**: TV types; click a TV for the next wall, or click a wall in the room to put the TV there. Size from the room depth.
4. **Accent walls**: behind the TV automatically, or click walls; paint or wall type. The paint list shows only materials with "accent wall" in the name (all materials if there are none).
5. **Plants**: **Suggest plants** puts plants in room corners (35 cm from the walls, 1.2 m from doors, 1.5 m apart, not on furniture): 1 in rooms up to 15 m², 2 up to 40 m², 3 in bigger ones, in meeting rooms, open spaces, lounges, reception, kitchens and corridors (closed offices only if allowed). Plants already in the model count, and with the camera filter on only corners the camera sees are used. Click inside a room to add a plant, click a plant to leave it out. Types are the Planting category or names with plant, planter, pot…; all the numbers and words are in the team file (`plants`).
6. **Logo**: click walls for the logo; choose the image.

**Back / Next** at the bottom of the panel; on the last step, Next places everything. Room choices (click a room → Nothing / Artwork / TV, or keys A / T / N) work in every step.

## Room Studio details

**Room Studio** (in the **Qbiq Tools** tab) opens a qbiq-styled window with a floor plan of the level, drawn from the model's rooms and walls.

- **Where things can go:**
  - **Never:** walls with windows (or an embedded curtain wall), and wall faces that look outside the building. "Outside" is detected from the rooms and floor slabs on the level.
  - **No artwork by default:** private offices, restrooms, storage, stairs, lifts and other service rooms. Tick **Allow artwork in private offices**, or choose **Artwork** for one room, to use them anyway.
  - **Core walls:** thick interior walls (18 cm or more) can hold artwork even when they aren't drywall.
  - **Blocked walls:** hover over one to see why it's blocked.
- **Suggestions on open:** it proposes artwork on the longest usable walls of corridors, lobbies, open spaces and similar rooms, plus long usable walls with no room behind them. It drops any suggestion where no piece fits. **Suggest artwork** adds more.
- **Walls:** every usable wall face is a dashed line. Click one to put artwork on it, including walls with no room. Click a blue wall to take it off. Hover for the room, length and wall type; red walls can't fit a piece, and hovering shows why.
- **Doors** are drawn on the plan (red, with their swing). Artwork and TVs keep clear of them.
- **Collections:** pick an `Artwork_*` section under **Artwork → Collection** to use its pieces for the whole plan. Select one room to give it its own collection, for example HQ pieces in reception and Qbiq pieces everywhere else.
- **Rooms:** click a room (Shift-click for more) and choose **Nothing**, **Artwork** or **TV**. Meeting rooms, conference rooms and boardrooms start with a TV. For one selected room, **Walls in this room** lists its walls: tick the ones for artwork, or pick the TV wall.
- **TVs:** click a TV to move it to the next wall that fits, or click a dashed wall in the room to move it there.
- **TVs** can go on any solid wall, including concrete, block and the inside of the facade; windows on the wall are always kept clear. A TV with no host is pushed back against the wall face, so it never floats in front of the wall or sinks into it. To keep TVs on drywall only, set `tv.drywallOnly` to `true` in the team file.
- **Drywall only** (on by default): artwork goes only on wall faces whose finish on that side is gypsum, drywall, plasterboard, GWB, sheetrock or גבס (or whose wall type name says so). Core walls are the exception.
- The plan updates live. **Place in model** places exactly what's shown, as a single Undo, and selects the new pieces.
- **Your plan is kept in the project:** walls you picked or took off, pieces you dragged or added with `+`, where you moved each TV, accent walls and logo walls. Room Studio reopens exactly as you left it instead of making new suggestions. It's saved when you close the window, or any time with **Save to project** (Ctrl+S). Save the Revit file afterwards, like any other change. **Start over** clears the plan and suggests again.
- **What's already in the model** shows in grey: TVs and artwork placed earlier, by Room Studio or by hand. A room that already has a TV doesn't get another one. Click a grey piece to delete it when you place (it turns into a red outline; click again to keep it). Delete a room's old TV and a new one is planned if the room is a TV room.
- After **Place in model**, the plan starts empty next time: what you placed is now in the model, so it shows in grey.

## Place Artwork

When you click **Place Artwork** (in the **Qbiq Tools** tab):

1. Takes the walls you selected (or lets you pick them)
2. Lets you choose an artwork collection: one per `Artwork_*` section in the template (HQ, Qbiq, Instant, Empty frames…). Each type shows a thumbnail of its actual photo
3. Finds the free space on each wall, avoiding doors, windows, openings, joining walls and anything already hung there
4. Shows arrows on the face where each piece will go. Click a wall to switch it to the other face (or both)
5. Places the artwork centered on the free space at the chosen height (by center, bottom edge or top edge), rotating through the collection's types

On long walls it can place several pieces, evenly spaced. Everything it places gets `ArtworkPlacer` in **Comments**, and the whole run is a single Undo.

## Align Heights

Fixes artwork that is already placed so every piece sits at the same height. It only moves pieces up or down, never along the wall.

- With pieces selected, it aligns those
- With nothing selected, it aligns all the artwork visible in the active view (the sample pieces in the `Artwork_*` sections are left alone)
- Align by **center**, **bottom edge** or **top edge**, measured from each wall's level

Heights are measured from the visible artwork only, ignoring hidden lines and helper geometry inside the family.

## Place TV

When you click **Place TV** (in the **Qbiq Tools** tab):

1. Takes the walls you selected: all the walls of one or more meeting rooms
2. Finds the closed rooms those walls form. It doesn't use Revit rooms, so it works even when rooms are missing or badly drawn. Walls that don't close a room get one TV each
3. In each room, picks the **short wall farthest from the door**, so the TV faces down the length of the table. Walls with no room for a TV, glass/curtain walls and walls with a door come last
4. Picks the TV size from the room depth (bigger rooms get bigger TVs) and centers it on the room, avoiding doors, windows and corners
5. Shows an arrow and the TV type on each chosen wall. Click another wall of the room to move the TV there, or its own wall/arrow to remove it

Every TV it places gets `TvPlacer` in **Comments**. Rooms that already have a TV are skipped, so it's safe to run again. The whole run is a single Undo.

---

## Team rules and project memory

Settings come from three places, each one overriding the one before:

1. **Built-in defaults** in the code. Used only if the team file is missing or broken.
2. **Team rules**: `QbiqStudio.team.json`, installed next to the DLL. Artwork heights, clearance, gap, pieces per wall, TV height and sizing, logo size, core wall thickness, drywall words and all the room-name lists (meeting rooms, offices, service rooms, client board zones). In Room Studio these fields are shown but locked, so every project looks the same.
3. **Project memory**, saved inside the RVT: the design JSON, client, collection, what each room gets, checked types, logo image, accent walls, the artwork amount, and the per-project switches (drywall only, artwork in offices, logo, accent behind the TV). Whoever opens the project next gets the same setup. `projectDefaults` in the team file is only how a new project starts.

**To change a team rule:** edit `QbiqStudio.team.json` in the repo (lengths in cm; the `_help` lines explain each group), open a pull request, and publish a new release. Everyone gets it by running the new `Install.bat`. If the file can't be read, Room Studio says so once and uses the built-in defaults.

Saving the project memory adds one step to the Undo list ("Room Studio: remember project choices"), only when something changed.

---

## Installation

You need the install package (a folder with `Install.bat`, `ArtworkPlacer.dll`, `ArtworkPlacer.addin`, `QbiqStudio.team.json` and the button icons).

1. **Close Revit**
2. If you got the package as a `.zip`, extract it first (right-click → **Extract All**)
3. Double-click **`Install.bat`**
4. Open Revit: you'll see the **Qbiq Tools** tab with **Room Studio**, **Place Artwork**, **Align Heights** and **Place TV**

`Install.bat` copies the files to `%APPDATA%\Autodesk\Revit\Addins\2024` and unblocks them, so Windows doesn't block the DLL. To update, run the new package's `Install.bat` the same way. To remove the tools, run `Uninstall.bat`.

<details>
<summary>Manual install (without Install.bat)</summary>

1. Close Revit
2. Copy `ArtworkPlacer.dll`, `ArtworkPlacer.addin`, `QbiqStudio.team.json` and the `.png` icons to `%APPDATA%\Autodesk\Revit\Addins\2024` (paste that path in the Windows Explorer address bar)
3. Right-click `ArtworkPlacer.dll` → **Properties** → check **Unblock** → **OK**
4. Open Revit

</details>

---

## How to use Place Artwork

1. Open a plan or 3D view and select the walls
2. Click **Place Artwork**
3. Pick a **Collection** (or click the thumbnails to choose types by hand; hover to see a piece larger), the height and the spacing options
4. Check the arrows. Click any wall (or its arrow) to cycle: other face → both faces → original face
5. Press **ESC** and choose **Place artwork**

Gray arrows mean there's no room on that face (or it already has artwork), so it will be skipped. A report at the end lists any skipped faces and why.

### Options

| Option | Default | What it does |
|---|---|---|
| Collection | All placeable types | Uses the artwork types shown in an `Artwork_*` section, in left-to-right order |
| Height | Center at 150 cm | **Center at** / **Bottom edge at** (110 cm) / **Top edge at** (200 cm), measured from the wall's level. **Family default height** uses the family's own Default Elevation |
| Min. clearance to doors/corners | 30 cm | Free space kept around doors, windows, openings and wall ends |
| Initial wall face | Auto | Auto picks the face toward a room (the larger room if both sides have one) |
| Multiple pieces on long walls | On | Fills long walls with evenly spaced pieces |
| Min. gap between pieces | 60 cm | Minimum space between neighboring pieces |
| Max. pieces per wall face | 3 | Upper limit per face |
| Preview faces with arrows | On | Shows the arrows so you can check and switch faces before placing |

---

## How to use Align Heights

1. Select the artwork pieces to fix, or select nothing to fix all the artwork in the active view
2. Click **Align Heights**
3. Choose **center**, **bottom edge** or **top edge** and the height
4. Click **Align heights**. A report says how many pieces moved

It's a single Undo, and it remembers the height for the next **Place Artwork**.

---

## How to use Place TV

1. Open a plan view and select **all the walls** of the meeting rooms (a window selection over the rooms works; extra walls are ignored if they don't close a room)
2. Click **Place TV**
3. Check the TV types to use (types with "TV" in the family name are checked the first time), the size mode and the height
4. Check the arrows. Click another wall of a room to move its TV there; click the TV's wall or arrow to remove it (click again to restore)
5. Press **ESC** and choose **Place TVs**

To put a TV on one specific wall, select just that wall: it gets one TV on the face toward a Revit room (or the interior face). Click it to switch faces.

### Options

| Option | Default | What it does |
|---|---|---|
| TV size | Auto | **Auto:** the size comes from the room depth (TV wall to the opposite wall), per `tv.sizeByRoomDepth` in the team file: up to 4.5 m → 55", up to 6 m → 75", up to 7.5 m → 85", bigger → 100". The TV is never more than 55% of its wall (`tv.maxWallShare`); if it would be, the next size down is used. Types are matched by the inches in their name. **Always the largest that fits:** ignores the room depth |
| Max. room depth = TV width × | 4.5 | A TV is used for rooms up to its width × this number deep. With 4.5, a 55" TV (1.24 m wide) covers rooms up to ~5.6 m, and a 100" (2.22 m) up to ~10 m |
| TV bottom edge height | 100 cm | Height of the bottom of the TV above the wall's level. Uncheck to use the family's own height |
| Min. clearance to doors/corners | 30 cm | Free space kept around doors, windows, openings and room corners |
| Preview with arrows | On | Shows the arrows so you can check and move TVs before placing |

---

## Requirements

- Revit 2024
- Qbiq template with the `Artwork_*` sections (to use collections; otherwise check types by hand)
- TV families loaded in the project (face-based, wall-hosted or unhosted all work)

---

## Troubleshooting

**The Qbiq Tools tab doesn't appear**
Make sure the files are in the Addins folder above and that Revit was restarted after copying them.

**"Could not load file or assembly" error on startup**
Windows blocked the DLL. Right-click `ArtworkPlacer.dll` → Properties → check **Unblock** → OK → restart Revit.

**Thumbnails show a gray frame or "no preview"**
The photo comes from the texture of the type's photo material, looked up in the same folders Revit uses for textures (Options → Rendering → Additional render appearance paths). If that folder isn't set up on your computer, you see the family preview instead. Placing still works the same.

**The Collection list is empty**
The project has no section views with "Artwork" in the name, or those sections don't show any artwork. Use **All placeable types** and check the types by hand.

**No arrows appear**
The preview only works in plan and 3D views. In sections or elevations, the tool offers to place without a preview.

**Curved or curtain walls are skipped**
Only straight basic walls are supported. For Place TV, glass/curtain walls still count as room walls; the TV just never goes on them.

**Place TV says "0 room(s) found"**
The selected walls don't close a room. Select every wall around the meeting room, including glass walls. Small gaps (up to ~30 cm) are bridged automatically.

**The TV went on the wrong wall**
Click the wall you want in the preview. Doors are found by their position, so a door that isn't modeled (just a gap) isn't taken into account.

---

## Building from source

```
dotnet build ArtworkPlacer.csproj -c Release
```

Uses the Revit 2024 API from `C:\Program Files\Autodesk\Revit 2024` when installed, or the `Nice3point.Revit.Api` NuGet packages otherwise (CI). Pushing a `v*` tag builds a GitHub release with the DLL, `.addin`, icons and the install scripts.
