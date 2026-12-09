DETECTIVE BOARD

DetectiveBoard.prefab is shared by the gameplay scenes listed in BoardLayout.json.
The finished source is Downloads/复古软木调查板fixed.zip. The PSD is 1681 x 950.

The 16 children under Clues remain separate unlockable UI Images. The 16 children
under Closeups contain the enlarged artwork and readable notes. Each ClueClick
still points to its matching close-up. BoardBackground.png contains the revised
empty board. Each transparent sprite is cropped to its alpha bounds, and the
prefab restores its position from the PSD. BoardLayout.json records the source
hash, group indices, bounds, existing GUIDs and object IDs.

Existing story events control all 16 unlocks through ClueBoardUI. Replacing the
artwork does not change the story conditions, ending points, or saved clue flags.
Clicking a clue opens its close-up. Clicking it again or pressing Escape closes
the picture. The board button and Tab retain their existing behavior.

New evidence lights the Clues button and shows the gold notification below it.
Both remain until an individual clue is clicked, including across room changes.
Opening or closing the board alone does not mark the evidence read.

All seven camera previews use the same photographic layers as the finished
close-ups, without the pins or handwritten notes:
  Clue 04: Photos/ManagerAltarPhoto.png
  Clue 08: Photos/FarmPigsPhoto.png
  Clue 09: Photos/PigFeedPhoto.png
  Clue 10: Photos/PipesPhoto.png
  Clue 11: Photos/GirlPhoto.png
  Clue 13: Photos/FridgePhoto.png
  Clue 14: Photos/PuzzlePhoto.png

BoardLayout.json records the photo source layers. Camera images retain their
aspect ratio, pop up, and fly into the Clues button using PhotoClueAnimation.
Required-photo dialogue and movement locks remain in the scene scripts. The
girl's clue still unlocks after her conversation, following her photo.

The artwork includes the finished Kai fridge photograph, meat-bucket puzzle,
fanned notebook pages, and final ritual. The fridge inspection and interactive
puzzles remain separate scene content; their controls are unchanged.

Extraction uses psd-tools and the original visible layers. The source PSD in
Downloads is not modified. Unity sprite GUIDs are retained so existing scene
references and clue unlocks keep working. Board sprites remain readable for
alpha-based pointer hit testing. No generated art is used.
