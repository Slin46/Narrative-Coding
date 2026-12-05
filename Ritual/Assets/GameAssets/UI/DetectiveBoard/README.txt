DETECTIVE BOARD

DetectiveBoard.prefab is the shared board used by Village, Act2Village,
GuestHouse, GuestRoom, ManagerRoom, RadioRoom, Farm, Basement, ButcherRoom,
Temple, and TempleHallway.

Hierarchy:
  DetectiveBoard        Board background, original 1681 x 950 canvas
    Clues              16 separate UI Image objects (Clue01-Clue16)
    Closeups           16 separate close-up UI Image objects, hidden until clicked

The PSD contains two top-level groups for each number. The first is the
small board layout (including its pins, notes, and connecting string);
the second is the enlarged version with readable notes. Both are exported
as independent transparent PNG sprites. Numbering matches the PSD.

Clue01 - Kai Invitation is hidden until the VillageOpening passage ends.
Clue02 - Guesthouse Owner is hidden until the first GuestHouseLady
conversation finishes, regardless of the player's dialogue choices.
Clue03 - Kai Notebook is hidden until the guestroom notebook is opened
and then closed with Escape. Opening it alone does not unlock the clue.
Clue04 - Manager Altar is hidden until the altar photo flies into the Clues
button. ManagerAltar.yarn waits at take_altar_photo until the shutter and
photo animation finish. The manager-room hiding sequence follows this.
Clue05 - Manager Room Conversation is hidden until the overheard
ManagerRoomConversation finishes, before returning to the guestroom.
Clue06 - Radio Room Conversation is hidden until the radio-room sneak
conversation RadioRoomConversation finishes.
Clue07 - Morse Code is hidden until the Morse puzzle is solved and the
entire CallersOtherVillage message finishes. Correct code entry alone does
not unlock clue 7.
Clue08 - Farm Figures is hidden until the player photographs the pigs at
the Farm midpoint. The thought prompt and camera glow give the player
10 seconds to take the photo. The deadline pauses while menus are open.
Missing the photo fades to black and restarts Farm from its beginning,
preserving earlier clues. PigPhotoTrigger exposes photoTime for timing changes.
Clue09 - Pig Feed is hidden until the feeding-trough photo arrives at the
Clues button. Its trigger sits at x = 9.5, after the clue 8 trigger at x = 0,
and waits for clue 8 and its animation to finish before starting. It uses
the same 10-second opportunity, pause behavior, death fade and restart.
The Farm exit requires both photos. A retry keeps any photo already taken.
Clue10 - Hanging Figures is hidden until the Basement pipes photo arrives
at the Clues button. Its trigger is at x = 11.5, just after the entrance at
x = 14.31 while travelling left. It uses the same 10-second opportunity,
pause behavior and death fade, restarting Basement and keeping earlier
clues on failure. This enables the girl's photo opportunity next.
Clue11 - Number 128 is hidden until the girl is photographed and the
entire GirlSacrificeNPC conversation finishes. Her clean photo pops up
and flies into the Clues button before the conversation begins, but the
clue itself stays hidden until her final line ends. The camera glow and
10-second deadline work like the other photos. Failure restarts Basement
and keeps clue 10. Finishing the conversation also unlocks the exit to
ButcherRoom. Continuing a completed clue 11 skips this photo and dialogue.
Clue12 - Butcher Conversation is hidden until the entire Butcher passage
finishes in ButcherRoom. It unlocks after his final line, before his exit
walk and the notebook-page search puzzle. No photo is required for clue 12.
Clue13 - Kai Death is hidden until the fridge photo arrives at the Clues
button. After the butcher conversation, click the far-left grey unit to
open an empty panel and play FridgeOpening.yarn. The camera stays disabled
until the placeholder dialogue finishes. The panel then waits for a photo,
which uses the shared flash, popup and board animation before closing.
The notebook-page search waits for this photo, so it cannot skip the fridge.
Clue14 - Meat Bucket Puzzle is hidden until the player photographs the
newly opened search puzzle in ButcherRoom. The camera glows and the blocks
stay locked until the photo popup flies into the Clues button. The glow
then switches off and the player can solve the puzzle. Closing and reopening
a photographed puzzle does not require another photo.
Clue15 - Kai Notes is the rest of Kai's notebook. It stays hidden while the
player photographs and solves the puzzle. Collecting PAGES opens the
placeholder notebook; Finish reading or Escape closes it and unlocks clue 15.
ButcherNotebookFound then leads into Temple, where both clues remain available.
The notebook artwork and two editable placeholder texts are under
HUD Canvas/Recovered Notebook Panel/Notebook. Replace Page 1 and Page 2
when the finished notebook content is available. The standalone hidden-key
test scene retains its original key pickup.
Clue16 - Village Picture is given at the start of TempleHallway, the hallway
with statues. FinalPuzzlePanel opens the placeholder puzzle panel and grants
the existing board clue immediately. No photo or camera glow is involved.
Close or Escape dismisses the panel and restores movement and HUD controls.
The panel is skipped on return visits and when continuing a save that already
has clue 16. Replace the contents of HUD Canvas/Final Puzzle/Panel/Frame/
Placeholder Content when the last puzzle is ready. The existing clue 16
board and close-up artwork remain unchanged.
ClueBoardUI keeps these clues unlocked across scene changes. GameSave
includes their unlock states when saving and continuing, and a new game
resets all 16 clues. Every clue starts hidden until its own condition is met.
Clicking an unlocked clue shows its
matching large picture. Clicking the same clue again, pressing Escape, or
closing the board hides it. Clicking another clue switches to that clue's
large picture. Escape closes the picture while leaving the board open.
The existing Tab key and board button still open and close the panel.
The Clues button starts without a glow. A newly unlocked clue activates
its yellow glow until the player opens the board. This unread notification
persists across scenes and save/continue, and resets with a new game.
Repeated unlock events for an already collected clue do not relight it.
Each newly unlocked clue also shows "New evidence added to your clue board."
for five real-time seconds. The native Unity UI prefab is
Assets/Resources/ClueNotification.prefab. The message survives scene changes,
stays independent of modal panels, and restarts its timer for another new clue.
Already collected clues do not repeat it, and a new game clears it.
During a modal interaction, the pending glow appears once the button becomes
available again. The camera glow remains separate and only signals a photo.

Each clue has a ClueClick component with its largePicture assigned. The
Closeups collection is active; its individual pictures start inactive.
The large pictures do not intercept mouse input. Transparent space around
the small clues does not accept clicks, so their textures have Read/Write
enabled. To inspect a close-up in Prefab Mode, enable just that one child.

Edit the shared prefab to change the board in all eleven scenes. Each scene
fits it uniformly inside the previous 1540 x 865 board area. Toggle or edit
individual children under Clues to control them separately later.

Sprites/Board contains the 16 board groups.
Sprites/Closeups contains the 16 enlarged groups.
Sprites/BoardBackground.png contains the background alone.
BoardLayout.json records original group indices, pixel bounds, source PSD
hash, asset GUIDs, and object IDs. All original placeholder drawings and
wording are preserved. Hidden loose template layers are not board clues.

Photos/ManagerAltarPhoto.png is the clean Inserted Image layer from the
large PSD group 4 (top-level index 10, child index 1), trimmed to its alpha
bounds. It includes the original photo border, without pins or notes.
Photos/FarmPigsPhoto.png is the clean Inserted Image layer from the large
PSD group 8 (top-level index 19, child index 1), trimmed the same way.
Photos/PigFeedPhoto.png is the clean photo group from large PSD group 9
(top-level index 21, child index 1), without its pin or handwritten note.
Photos/PipesPhoto.png is the clean bordered photo from large PSD group 10
(top-level index 23, child index 1), without its pin or handwritten note.
Photos/GirlPhoto.png is the clean bordered photo from large PSD group 11
(top-level index 25, child index 1), without its pin or handwritten note.
Photos/FridgePhotoPlaceholder.png is the original "Dead Kai Pic" placeholder
from large PSD group 13 (top-level index 29, child index 0). The empty fridge
interior is under HUD Canvas/Fridge Panel/Frame/Empty Interior. Replace its
art, the photo sprite and FridgeOpening.yarn when finished materials exist.
Photos/PuzzlePhotoPlaceholder.png is the original puzzle placeholder from
large PSD group 14 (top-level index 31, child index 0), without its pinned
note. Its UI preview has a cream backing so the drawing remains readable.
PhotoClueAnimation supplies the shared popup and flight into the Clues
button for all seven photographs. The girl photo defers its clue unlock
until her conversation finishes.
Camera ButtonGlow components start with glowEnabled off in every scene.
The photo triggers enable it only while waiting for their photo.

Source: Downloads/复古软木调查板.psd
Extraction: psd-tools 1.27.0; each group composited independently, then
trimmed to its alpha bounds. Unity positions restore the source layout.
The original PSD in Downloads has not been modified.
