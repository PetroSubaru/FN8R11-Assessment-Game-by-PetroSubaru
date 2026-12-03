-- Chosen route --
Survival arena
Core objective:
Remain alive while hazards move through the play area.
Necessary parts of code:
Hazard list, movement loops, spawning or waves, health and collectables.

-- Working title --
Title: Logistics Hell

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


-- Old idea --
The player must avoid the asteroids to score points before player health reaches zero,
which is reduced by asteroids that collide with them.
Once the player has lost all their health, the game will end. 
The player will see how many points they have scored and will be able to restart the game. 
During the next game, the player will be able to see their previous highest score

Controls:
WASD+Arrows - player movemen;
R - restart button;
Esc - Exit from the game.

Starting state: 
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