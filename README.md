# FN8R11-Assessment-Game-by-PetroSubaru

## Game Overview

# Logistics Hell

### Chosen route
Approved original concept
Core objective:
Remain alive while hazards move through the play area and reach the finish.
Necessary parts of code:
Hazard list, movement loops, hazard spawning, health, finish lane, finish lane spawn timer.

### Why scope is achievable
I am familiar with all the programming principles required to create this game.
I already have some ready-made code snippets that just need to be adapted to suit my idea.

### Game Test
The player must control unmanned ground vehicle and avoid the hazards(czech hedgehogs) to reach finish lane before players health reaches zero,
which is reduced by collision with objects(hazards).
Once the player has lost all their health, the game will end with message "Mission failed!" and restart button.
When the player reached the finish line, he will see "Mission complete!" message and will be able to restart the game.

## Controls

- W or Up Arrow - Move up
- S or Down Arrow - Move down
- A or Left Arrow - Move left
- D or Right Arrow - Move right
- R - Restart after the game ends
- P - Pause and resume game
- Enter - Start game or go to title screen after win or lose
- Esc - Exit from the game.

## Design

![Game design exapmle](Design/main-game-layout.png)

In the centre of the screen is a road along which the player will move uphill.
The player’s movement area is highlighted in red at the bottom of the screen.
Hazards and collectable items(Cuted from final current version of the game) move towards the player from above.
On the left-hand side of the screen is a decorative forest.
On the right-hand side is a field.

### Sample Graphics
| Player model | Hazard model | Background | Sprite Sheet |
|---|---|---|---|
| ![Player model](Design/Textures/player_model.png) | ![Hazard model](Design/Textures/hazard_model.png) | ![Background](Design/Textures/road_background.png) | ![Sprite Sheet](Design/Textures/logistics_hell_sprite_sheet.png) |

## How to Run

There are currently two ways to run the game: 
via the exe file from the archive(must be extracted), or via the Visual Studio project file.\

[Visual Studio "Logistics Hell.slnx" file](Logistics%20Hell/Logistics%20Hell.slnx)

[Archive with "Logistics Hell.exe" file](Release/Logistics_Hell_v0.1.3.zip)

## Technical Evidence

### Good Coding Practice
I ensured my code is readable, use meaningful names, and add indentation,
avoiding writing large chunks of code on a single line.
I also left informative comments, declare variables and constants at the start.

### Data Structure
I used one hazards list with one movement speed. I use it to add and remove hazards.

### Control Structure
if / else – I used these for control and to check the game’s state.
foreach – Draw hazards.
while — Generation hazards using SpawnHazard().
for - Moving hazards and removing them when they go off-screen

### Operator
== - Used to check the timer before creating the finish line.
<= - Check the player’s health.

### Graphics manipulation
_myBackground.Draw(
    _spriteBatch,       - It is used to draw the background.
    Color.White);
_myBackground.Update(deltaTime * BackgroundSpeed); - Inside of `UpdatePlaying` background moves at a speed equal to the specified `BackgroundSpeed` multiplied by `deltaTime`, so that its movement is independent of the number of frames in the game

[Open the main game source file](Logistics%20Hell/Logistics%20Hell/Game1.cs)

[Open the scrolling background source file](Logistics%20Hell/Logistics%20Hell/Content/ScrollingBackground.cs)

### Starting state
The player starts in the centre at the bottom of the screen;
Objects begin to spawn at the top of the screen and move towards the bottom edge;
At the start player has 3 / 3 healh points.

Normal rules: If a player bumps into moving hazard, they will lose 1 health point.

Success condition:
if (playerBounds.Intersects(finishBounds))
    {
        _gameWon = true;
        _gameState = GameState.GameOver;
    }

Failure condition:
if (_health <= 0)
    {
        _gameLose = true;
        _gameState = GameState.GameOver;
    }

Rule priority: A winning condition is a priority.

Restart:
_playerPosition = new Vector2(220f, 800f);
_finishPosition = new Vector2(89f, -20f);
_hazardPositions.Clear();
_health = 3;
_feedbackMessage = string.Empty;
_feedbackTimer = 0f;
_gameWon = false;
_gameLose = false;
_spawnTimer = 0f;
_timeRemaining = RemainingTime;

## Screenshots

| Movement boundaries | Hazard collision | Winning condition | Checking the pause state | Losing condition | Restart check |
|---|---|---|---|---|---|
| ![Movement boundaries](Evidence/Testing_Screenshots/Test_Movement_boundaries.jpg) | ![Hazard collision](Evidence/Testing_Screenshots/Test_Hazard_collision.jpg) | ![Winning condition](Evidence/Testing_Screenshots/Test_Winning_condition.jpg) | ![Checking the pause state](Evidence/Testing_Screenshots/Test_Checking_the_pause_state.jpg) | ![Losing condition](Evidence/Testing_Screenshots/Test_Losing_condition.jpg) | ![Restart check](Evidence/Testing_Screenshots/Test_Restart_check.jpg) |

## Development and Problem Solving

The only mechanic I had to implement myself was the background movement. 
The official MonoGame documentation helped me with this. 
I adapted the code and integrated it into my game, and created a separate texture for the looping background.

## Testing

| Test | Action | Expected Result | Actual Result | Repair and Retest |
|---|---|---|---|---|
| Movement boundaries | Hold D at the edge | Player remains in the movement zone | Passed | No repair required |
| Hazard collision | Touch one hazard | Health - 1, confirming message appears | Passed | No repair required |
| Winning condition | Reach the finish line | Game stops, message appears "Mission Complete" | Passed | No repair required |
| Checking the pause state | Press P, press D, press P again | Game paused; movement is disabled; resume game | Passed | No repair required |
| Losing condition | Crash into 3 objects, reducing HP to 0 | Health reaches 0, message appears "Mission Failed" | Passed | No repair required |
| Restart check | Press R, after winning(losing) | Game restarts and resets to its initial values | Passed | No repair required |

## Evaluation

### Issues overcome
The main challenge in developing the game was creating an endless moving road. 
MonoGame’s official documentation helped me solve this problem. 
I adapted the example provided in the documentation for my game and added a road texture I had created myself.
I also tried to create a separate spawner for the finish line. 
In the end, I implemented the home straight using a timer and by moving a single object.

### Improvements
However, I don’t consider the game to be fully complete, but this is a minimal working version. 
I would improve the readability of the code and work more on the difficulty balance, as the game is currently quite easy to complete.

### Future recommendations
In the future, I would add additional hazards, such as mines that are smaller than the current ones and destroyed vehicles that are twice as large.
In addition, I’d improve the interface, replace the HP display with heart icons, add collectable items (extra health) and supply crates as an optional challenge that unlocks an Easter egg.

### Lessons learned
I learnt a great deal, such as how to use lists of items, the difference between ‘for’, ‘foreach’ and ‘while’, and the importance of using ‘deltaTime’.
My programming skills and understanding of code have improved, particularly after completing my own project.
The most important skill I have learnt whilst working on this project is the ability to realistically assess the scope of a project in relation to my own programming skills and the amount of time available. 
I will now be able to better gauge my own capabilities, and to plan and adjust the development of any given project more effectively.

## Sources and Attribution
road_background.png, hazard_model.png, player_model.png, logistics_hell_sprite_sheet.png
Creator: Zakhar Sukovoi
Permission: May be used and modified for this course.
Modifications to supplied version: None.
No external source or third-party artwork was used.

FN8R 11 Games Programming - Week 7 Asset Sources
==================================================
Files
-----
HudFont.spritefont
Creator: Gordon Stirling
Source: Supplied directly with the Week 7 learning materials.
Permission: May be used and modified for this course.
Modifications to supplied version: None.
Font reference: Arial, a system font installed on the campus Windows computers.

Source and permission
---------------------
These files may be copied, modified and redistributed for Ayrshire College
teaching, student practice and assessment preparation.

FN8R 11 Games Programming - Week 12 Sound Assets
==================================================
Files
-----
menu_select.wav - short interface confirmation sound
collect.wav     - ascending collectible sound
damage.wav      - descending damage sound

Source and permission
---------------------
These original sound effects were generated procedurally for the Ayrshire College
FN8R 11 Games Programming teaching materials. They do not contain recordings or
samples taken from an external source.

Students may use and adapt these files in class exercises and in their FN8R 11
assessment game. If they are used in an assessment project, the README credits or
asset table should identify them as "Ayrshire College FN8R 11 teaching assets".

The filenames may be changed after they have been added to the MonoGame Content
Pipeline, but the project README should still record the original source.


I used and adapted code from the teaching materials and challenges for weeks 7, 8, 9, 10 and 12.
I used them to implement player movement, graphics, obstacle generation, collisions, game states and sound effects.

[MonoGame documentation. How To Make Scrolling Background](https://docs.monogame.net/articles/getting_to_know/howto/graphics/HowTo_Make_Scrolling_Background.html) 

[How to link to a file with spaces in the filename in github README.md](https://stackoverflow.com/questions/47050129/how-to-link-to-a-file-with-spaces-in-the-filename-in-github-readme-md) 

[Complete code listing .pdf](Evidence/Logistics_Hell_Code_Listing.pdf) 

[MonoGame documentation. Package games for distribution](https://docs.monogame.net/articles/getting_started/packaging_games.html?tabs=windows) 

## Release and Known Issues

### Release Link
[Download complete Logistics Hell archive](Release/Logistics_Hell_v0.1.3.zip) 

### Version tag
Version v0.1.3

### Platform
Windows x64

### Known Issues
If you start the game and then change the audio output device,
the sound will not play through the newly selected device

### Final Status
Working game, but it could be further developed