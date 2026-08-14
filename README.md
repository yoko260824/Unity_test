# Unity intern test

## New Gameplay

Completed:
- Tap an item on the board to move it to the bottom cells area.
- In normal mode, an item moved to the bottom cells cannot be moved back to the board.
- When the bottom cells contain exactly 3 identical items, those 3 items are cleared.
- Clearing all items from the board makes the player win.
- Filling all bottom cells in normal mode makes the player lose.
- The bottom area contains 5 cells.

Knowledge used:
- `MonoBehaviour.Update` to handle input every frame.
- `Input.GetMouseButtonDown(0)` to detect tap/click actions.
- `Physics2D.Raycast` to identify the cell tapped by the player.
- `Cell.Assign`, `Cell.Free`, `Cell.IsEmpty` to manage items inside cells.
- `List<Cell>` to manage the list of bottom cells.
- Enum and game state to control the gameplay flow.

## Initial Board Generation

Completed:
- The initial board generates items in groups of 3.
- The number of identical items on the initial board is always divisible by 3.
- The initial board contains the fish types from `NormalItem.eNormalType`.
- After creating the item list, item positions are shuffled.

Knowledge used:
- `Enum.GetValues` to get all fish types from the enum.
- `List<NormalItem.eNormalType>` to create the item type list before spawning.
- `for` loops to generate items in groups of 3.
- `UnityEngine.Random.Range` to shuffle item positions.
- Runtime item creation using `new NormalItem()`, `SetType`, `SetView`, `SetViewRoot`.

## Item Movement

Completed:
- Items move from the board to a bottom cell with animation.
- In Time Attack, an item in a bottom cell can return to its original position on the board.

Knowledge used:
- DOTween `DOMove` to create movement animation.
- `OnComplete` callback to handle logic after the animation finishes.
- `Dictionary<Item, Cell>` to store each item's original position.
- Checking whether a cell belongs to the board or the bottom area with `IsBoardCell` and `IsBottomCell`.

## Clearing Identical Items

Completed:
- When the bottom cells contain exactly 3 identical items, those 3 items are cleared.
- The clear animation scales the item to `0`.

Knowledge used:
- `Item.IsSameType` to compare item types.
- LINQ `Where`, `Count`, `FirstOrDefault` to find identical items.
- `Cell.ExplodeItem` to remove an item from a cell.
- DOTween `DOScale` to create the scale-to-`0` animation.

## Win/Lose Screen

Completed:
- When the player wins, the end screen shows `LEVEL WIN`.
- When the player loses, the end screen shows `GAME OVER!`.

Knowledge used:
- Store the game result with the `LastGameWon` variable.
- Pass the result through `GameManager.GameOver(bool isWin)`.
- Change UI text using `UnityEngine.UI.Text`.
- Find Text inside a panel using `GetComponentsInChildren<Text>()`.

## Autoplay

Completed:
- The game automatically plays until it wins.
- Each action has a `0.5s` delay.
- Autoplay prioritizes choosing items that can create a set of 3 in the bottom cells.

Knowledge used:
- Coroutine with `IEnumerator`.
- `WaitForSeconds(0.5f)` to create a delay between actions.
- LINQ `GroupBy`, `Where`, `Select`, `FirstOrDefault` to choose a suitable item.
- Separate autoplay behavior using the `eAutoMode` enum.

## Auto Lose

Completed:
- The game automatically plays with the goal of losing.
- Each action has a `0.5s` delay.
- Auto Lose tries to fill the bottom cells without clearing items.

Knowledge used:
- Count items of the same type in the bottom cells.
- Choose an item on the board by condition using LINQ.
- Coroutine to repeat automatic actions with delay.
- Use the `IsBusy` state to prevent actions while an animation is not finished.

## Time Attack Mode

Completed:
- Added a separate Time Attack mode.
- The play time is 60 seconds.
- The player does not lose when the bottom cells are full.
- The player can tap an item in a bottom cell to move it back to its original position on the board.
- Clearing the board before time runs out makes the player win.
- Failing to clear the board within 60 seconds makes the player lose.
- The timer is displayed on the game UI.

Knowledge used:
- Coroutine timer with `Time.deltaTime`.
- `Mathf.Max` to display a timer that does not go below zero.
- `GameSettings.LevelTime` to configure the mode duration.
- Handle input differently by mode using the `eAutoMode.TIME_ATTACK` enum value.
- `Dictionary<Item, Cell>` to return items to their original cells.

## Home Screen Buttons

Completed:
- Added a function for the Autoplay button.
- Added a function for the Auto Lose button.
- Added a function for the Time Attack button.

Knowledge used:
- `Button.onClick` in Unity UI.
- Public methods so the Unity Inspector can assign them to OnClick.
- Separate UI functions:
  - `OnClickAutoplay`
  - `OnClickAutoLose`
  - `OnClickTimeAttack`

