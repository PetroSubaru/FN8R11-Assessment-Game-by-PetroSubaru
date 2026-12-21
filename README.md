# FN8R11-Assessment-Game-by-PetroSubaru

## Game Overview

<!-- Project choice, summary, objective and rules -->
67
-- Chosen route --
Other
Core objective:
Remain alive while hazards move through the play area and reach the finish.
Necessary parts of code:
Hazard list, movement loops, hazard spawning, health, finish lane, finish lane spawn timer.

-- Working title --
# Logistics Hell

-- Why scope is achievable --
I am familiar with all the programming principles required to create this game.
I already have some ready-made code snippets that just need to be adapted to suit my idea.
The only mechanic I need to try and implement myself is the movement of the background.

-- Game Test --
The player must avoid the dangerous and enemies to reach finish before player health reaches zero,
which is reduced by collision with objects.
Once the player has lost all their health, the game will end with message "Mission failed!" and restart button.
The player will see "Mission complete!" message and will be able to restart the game.

## Controls

<!-- Every player input and its action -->

W or Up Arrow - Move up
S or Down Arrow - Move down
A or Left Arrow - Move left
D or Right Arrow - Move right
R - Restart after the game ends
P - Pause game
Enter - Start game or go to title screen after winning
Esc - Exit from the game.

## Design

<!-- Embedded game layout and sample graphics -->

![Game design exapmle](Design/main-game-layout)

In the centre of the screen is a road along which the player will move uphill.
The player’s movement area is highlighted in red at the bottom of the screen.
Hazards and collectable items move towards the player from above.
On the left-hand side of the screen is a decorative forest.
On the right-hand side is a field. 

## How to Run

<!-- Source-project and release instructions -->

## Technical Evidence

<!-- Good practice, data structure, control structure, operator and graphics manipulation with source links -->

### Good Coding Practice
I will ensure my code is readable, use meaningful names, and add indentation,
avoiding writing large chunks of code on a single line.
I will also include informative comments, declare variables and constants at the start.

### Data Structure
I will use two lists. One hazards list with one movement speed, the other for hazards with a different speed,
and the array to store collectable items, as there will only be three of them

### Control Structure
if / else – I’ll use these for control and to check the game’s state; Generating a dynamic background;
foreach – I’ll use this to generate hazards and collectible items.

### Starting state
The player starts in the centre at the bottom of the screen;
Objects begin to spawn at the top of the screen and move towards the bottom edge;
At the start player has 3 / 3 healh points.

Normal rules: If a player bumps into moving hazard, they will lose 1 health point.

Success condition:
if(_supplyDelivered = true)
{
_gameWin = true
}

Failure condition:
else if(_health == 0)
{
_gameLose = true
}
![Game design exapmle](Evidence/Testing S/main-game-layout)
Rule priority: A winning condition is a priority.

Restart: PlayerStartPosition, _healh = 3, _gameWin = false, _gameLose = false, _supplyDelivered = false

## Screenshots

<!-- Embedded evidence of working gameplay and result states -->

| Movement boundaries | Hazard collision | Winning condition | Checking the pause state | Losing condition | Restart check |
|---|---|---|---|---|---|
| ![Movement boundaries](Evidence/Testing_Screenshots/Test_Movement_boundaries.jpg) | ![Hazard collision](Evidence/Testing_Screenshots/Test_Hazard_collision.jpg) | ![Winning condition](Evidence/Testing_Screenshots/Test_Winning_condition.jpg) | ![Checking the pause state](Evidence/Testing_Screenshots/Test_Checking_the_pause_state.jpg) | ![Losing condition](Evidence/Testing_Screenshots/Test_Losing_condition.jpg) | ![Restart check](Evidence/Testing_Screenshots/Test_Restart_check.jpg) |

## Development and Problem Solving

<!-- Important stages, issues, decisions and solutions -->

## Testing

<!-- Expected and actual results, defects, repairs and retesting -->

| Test | Action | Expected Result | Actual Result | Repair and Retest |
|---|---|---|---|---|
| Movement boundaries | Hold D at the edge | Player remains in the movement zone | Passed | No repair required |
| Hazard collision | Touch one hazard | Health - 1, confirming message appears | Passed | No repair required |
| Winning condition | Reach the finish line | Game stops, message appears "Mission Complete" | Passed | No repair required |
| Checking the pause state | Press P, press D, press P again | Game paused; movement is disabled; resume game | Passed | No repair required |
| Losing condition | Crash into 3 objects, reducing HP to 0 | Health reaches 0, message appears "Mission Failed" | Passed | No repair required |
| Restart check | Press R, after winning(losing) | Game restarts and resets to its initial values | Passed | No repair required |

## Evaluation

<!-- Issues overcome, improvements, future recommendations and lessons learned -->

## Sources and Attribution

<!-- Lecturer-provided, researched and original code; all asset creators and licences -->

[MonoGame documentation. How To Make Scrolling Background](https://docs.monogame.net/articles/getting_to_know/howto/graphics/HowTo_Make_Scrolling_Background.html) 

## Release and Known Issues

<!-- Release link, version tag, known limitations and final status -->


