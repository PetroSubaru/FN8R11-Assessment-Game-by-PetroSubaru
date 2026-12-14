# FN8R11-Assessment-Game-by-PetroSubaru
-- Chosen route --
Survival arena
Core objective:
Remain alive while hazards move through the play area.
Necessary parts of code:
Hazard list, movement loops, spawning or waves, health and collectables.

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
The player will see "Mission complete!"  message, the amount of collectables he has collected and will be able to restart the game.
If player get all collectables he will see the secret sprite. 

## Design
![In the centre of the screen is a road along which the player will move uphill. 
The player’s movement area is highlighted in red at the bottom of the screen. 
Hazards and collectable items move towards the player from above. 
On the left-hand side of the screen is a decorative forest. 
On the right-hand side is a field. ](Design\main-game-layout.png)

## Controls
W or Up Arrow - Move up
S or Down Arrow - Move down
A or Left Arrow - Move left
D or Right Arrow - Move right
R - Restart after the game ends
Esc - Exit from the game.

## Starting state
The player starts in the centre at the bottom of the screen;
Objects begin to spawn at the top of the screen and move towards the bottom edge;
Amount of collectables - 0 / 3;
At the start player has 3 / 3 healh points.

Normal rules: If a player bumps into moving enemy objects (czech hedgehogs, mines, drones, wrecked cars), 
they will lose 1 health point. There are also health points to collect, and 3 collectables.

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

Rule priority: A winning condition is a priority.

Restart: PlayerStartPosition, _healh = 3, _collectables = 0, _gameWin = false, _gameLose = false, _supplyDelivered = false

## Technical Evidence Plan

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

Scrolling background code source:
https://docs.monogame.net/articles/getting_to_know/howto/graphics/HowTo_Make_Scrolling_Background.html 