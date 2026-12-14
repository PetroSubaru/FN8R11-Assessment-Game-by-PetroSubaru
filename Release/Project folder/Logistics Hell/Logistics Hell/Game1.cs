using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Logistics_Hell
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D _pixel;
        private ScrollingBackground _myBackground;
        private Texture2D _spriteSheet;
        private SpriteFont _font;

        private SoundEffect _menuSound;
        private SoundEffect _collectSound;
        private SoundEffect _damageSound;

        private string _feedbackMessage = string.Empty;
        private Color _feedbackColour = Color.White;
        private float _feedbackTimer;
        private float _animationTime;

        private const string GameVersion = "Prototype 0.1.0";
        private const string CreditsText = "Assets: Ayrshire College FN8R 11 teaching assets";

        private readonly Rectangle _asteroidSource =
            new Rectangle(208, 0, 48, 48);
        private readonly Rectangle _shipSource =
            new Rectangle(0, 0, 96, 64);
        private readonly Rectangle _podSource =
            new Rectangle(96, 0, 48, 48);

        private readonly List<GameItem> _asteroids =
            new List<GameItem>();
        private readonly List<GameItem> _pods =
            new List<GameItem>();

        private enum GameState
        {
            Title,
            Playing,
            Paused,
            GameOver
        }

        private GameState _gameState = GameState.Title;

        private bool WasPressed(
            Keys key, KeyboardState currentKeyboard)
        {
            return currentKeyboard.IsKeyDown(key) &&
                _previousKeyboard.IsKeyUp(key);
        }

        private const int ScreenWidth = 520;
        private const int ScreenHeight = 920;
        private const int HazardSize = 60;
        private const int PodSize = 48;

        private Vector2 _playerPosition;
        private int _health;
        private bool _gameWon = false;
        private bool _gameLose = false;

        private const int PlayerWidth = 40;
        private const int PlayerHeight = 60;

        private const float PlayAreaLeft = 85f;
        private const float PlayAreaRight = 445f;
        private const float PlayAreaTop = 620f;
        private const float PlayAreaBottom = 920f;
        private const float NormalSpeed = 280f;
        private const float BackgroundSpeed = 200f;


        // Enemyes
        private readonly float[] _laneXPositions =
        {
            85f,
            145f,
            205f,
            265f,
            325f,
            385f
        };
        private readonly Random _random = new Random();
        private const float HazardSpeed = 200f;
        private const float SpawnInterval = 0.8f;
        private float _spawnTimer = 0f;
        private readonly List<Vector2> _hazardPositions =
    new List<Vector2>();

        private KeyboardState _previousKeyboard;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = ScreenWidth;
            _graphics.PreferredBackBufferHeight = ScreenHeight;
            _graphics.ApplyChanges();
            Window.Title = "Logistics Hell";
            _previousKeyboard = Keyboard.GetState();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _myBackground = new ScrollingBackground();
            Texture2D background = Content.Load<Texture2D>("Textures/space_background");
            _myBackground.Load(GraphicsDevice, background);

            _spriteSheet = Content.Load<Texture2D>("Textures/space_rescue_sprites");

            _menuSound = Content.Load<SoundEffect>("Sounds/menu_select");
            _collectSound = Content.Load<SoundEffect>("Sounds/collect");
            _damageSound = Content.Load<SoundEffect>("Sounds/damage");

            _font = Content.Load<SpriteFont>("Fonts/HudFont");

            ResetGame();
        }

        private void SpawnHazard()
        {
            int laneIndex = _random.Next(_laneXPositions.Length);
            float laneX = _laneXPositions[laneIndex];
            _hazardPositions.Add(new Vector2(laneX, -60));
        }

        private void ResetGame()
        {
            _playerPosition = new Vector2(220f, 800f);

            _hazardPositions.Clear();
            _pods.Add(new GameItem(
                new Vector2(420f, 700f),
                _podSource,
                PodSize,
                PodSize
                ));


            _asteroids.Clear();
            _asteroids.Add(new GameItem(
                new Vector2(410f, 670f),
                _asteroidSource,
                HazardSize,
                HazardSize
                ));
            _asteroids.Add(new GameItem(
                new Vector2(420f, 700f),
                _asteroidSource,
                HazardSize,
                HazardSize
                ));
            _asteroids.Add(new GameItem(
                new Vector2(285f, 600f),
                _asteroidSource,
                HazardSize,
                HazardSize
                ));

            _health = 3;
            _feedbackMessage = string.Empty;
            _feedbackTimer = 0f;
            _gameWon = false;
            _gameLose = false;
            _previousKeyboard = Keyboard.GetState();

        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState currentKeyboard = Keyboard.GetState();

            if (currentKeyboard.IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            GameStateUpdater(currentKeyboard, deltaTime);

            _previousKeyboard = currentKeyboard;
            base.Update(gameTime);
        }

        private void GameStateUpdater(KeyboardState currentKeyboard, float deltaTime)
        {
            // Game state updater
            switch (_gameState)
            {
                case GameState.Title:
                    _animationTime += deltaTime;

                    if (WasPressed(Keys.Enter, currentKeyboard))
                    {
                        ResetGame();
                        _menuSound.Play();
                        _gameState = GameState.Playing;
                    }
                    break;

                case GameState.Playing:
                    if (WasPressed(Keys.P, currentKeyboard))
                    {
                        _menuSound.Play();
                        _gameState = GameState.Paused;
                    }
                    else
                    {
                        UpdatePlaying(currentKeyboard, deltaTime);
                    }
                    break;

                case GameState.Paused:
                    if (WasPressed(Keys.P, currentKeyboard))
                    {
                        _menuSound.Play();
                        _gameState = GameState.Playing;
                    }
                    break;

                case GameState.GameOver:
                    if (WasPressed(Keys.R, currentKeyboard))
                    {
                        ResetGame();
                        _menuSound.Play();
                        _gameState = GameState.Playing;
                    }
                    else if (WasPressed(Keys.Enter, currentKeyboard))
                    {
                        _menuSound.Play();
                        _gameState = GameState.Title;
                    }
                    break;
            }
        }

        private void ShowFeedback(string message, Color colour)
        {
            _feedbackMessage = message;
            _feedbackColour = colour;
            _feedbackTimer = 1.5f;
        }

        private void UpdateFeedback(float deltaTime)
        {
            if (_feedbackTimer > 0f)
            {
                _feedbackTimer -= deltaTime;

                if (_feedbackTimer < 0f)
                {
                    _feedbackTimer = 0f;
                }
            }
        }

        private void UpdatePlaying(KeyboardState currentKeyboard, float deltaTime)
        {
            Vector2 direction = ReadMovement(currentKeyboard);

            _myBackground.Update(deltaTime * BackgroundSpeed);

            MovePlayer(direction, deltaTime);

            HazardsSpawnerAndRemover(deltaTime);

            Rectangle playerBounds = GetPlayerBounds();
            PodsHitBox(playerBounds);
            HazardsHitBox(playerBounds);

            UpdateFeedback(deltaTime);
            UpdateTimerAndResult(deltaTime);
        }

        private void HazardsSpawnerAndRemover(float deltaTime)
        {
            _spawnTimer += deltaTime;

            while (_spawnTimer >= SpawnInterval)
            {
                SpawnHazard();
                _spawnTimer -= SpawnInterval;
            }

            for (int index = 0;
                index < _hazardPositions.Count;
                index++)
            {
                Vector2 position = _hazardPositions[index];
                position.Y += HazardSpeed * deltaTime;
                _hazardPositions[index] = position;
            }

            for (int index = _hazardPositions.Count - 1;
                index >= 0;
                index--)
            {

                //Сheck whether the asteroid has moved off-screen before removing it
                if (_hazardPositions[index].Y > ScreenHeight)
                {
                    _hazardPositions.RemoveAt(index);
                }
            }
        }

        private void UpdateTimerAndResult(float deltaTime)
        {
            /*
            // Timer
            _timeRemaining -= deltaTime;
            if (_timeRemaining < 0f)
            {
                _timeRemaining = 0f;
            }
            */

            // Game state check
            if (_pods.Count == 0)
            {
                _gameWon = true;
                _gameState = GameState.GameOver;

            }
            else if (_health <= 0)
            {
                _gameLose = true;
                _gameState = GameState.GameOver;
            }
        }

        private Rectangle GetPlayerBounds()
        {
            // The ship hit box
            return new Rectangle(
                (int)_playerPosition.X,
                (int)_playerPosition.Y,
                PlayerWidth,
                PlayerHeight
                );
        }

        private Rectangle PodsHitBox(Rectangle shipBounds)
        {
            // The pod hit box and hit detecion
            for (int index = _pods.Count - 1;
                 index >= 0;
                 index--)
            {
                if (shipBounds.Intersects(_pods[index].Bounds))
                {
                    _collectSound.Play();
                    ShowFeedback("Item collected", Color.LimeGreen);
                    _pods.RemoveAt(index);
                }
            }

            return shipBounds;
        }

        private void HazardsHitBox(Rectangle shipBounds)
        {
            // The asteroid hit box and hit detecion
            for (int index = _hazardPositions.Count - 1;
                 index >= 0;
                 index--)
            {
                Vector2 hazardPosition = _hazardPositions[index];

                Rectangle hazardBounds = new Rectangle(
                    (int)hazardPosition.X,
                    (int)hazardPosition.Y,
                    HazardSize,
                    HazardSize
 );

                if ((shipBounds.Intersects(hazardBounds)) && _health > 0)
                {
                    _health--;
                    _damageSound.Play();
                    ShowFeedback("Hull damagel: -1 health", Color.OrangeRed);
                    _hazardPositions.RemoveAt(index);
                }
                else if (hazardPosition.Y > ScreenHeight)
                {
                    _hazardPositions.RemoveAt(index);
                }
            }
        }

        private void DrawFeedback()
        {
            if (_feedbackTimer <= 0f)
            {
                return;
            }

            float scale = 1f + _feedbackTimer * 0.12f;
            Vector2 textSize =
                _font.MeasureString(_feedbackMessage);
            Vector2 position = new Vector2(
                ScreenWidth / 2f, 82f);

            _spriteBatch.DrawString(
                _font,
                _feedbackMessage,
                position,
                _feedbackColour,
                0f,
                textSize / 2f,
                scale,
                SpriteEffects.None,
                0f);
        }

        private void DrawTitleScreen()
        {
            string title = "Logistic Hell";
            Vector2 titleSize = _font.MeasureString(title);
            float scale = 1f + (float)Math.Sin(_animationTime * 4f) * 0.05f;

            _spriteBatch.DrawString(
                _font,
                title,
                new Vector2(ScreenWidth / 2f, 190f),
                Color.White,
                0f,
                titleSize / 2f,
                scale,
                SpriteEffects.None,
                0f);

            _spriteBatch.DrawString(
                _font,
                "Press ENTER to start",
                new Vector2(ScreenWidth / 7f, 240f),
                Color.LimeGreen);
            _spriteBatch.DrawString(
                _font,
                "Move: WASD or arrow keys | Pause: P",
                new Vector2(ScreenWidth / 7f, 270f),
                Color.LightGray);
            _spriteBatch.DrawString(
                _font,
                $"Version {GameVersion}",
                new Vector2(24f, ScreenHeight - 62f),
                Color.Gray);
            _spriteBatch.DrawString(
                _font,
                CreditsText,
                new Vector2(24f, ScreenHeight - 34f),
                Color.Gray);
        }

        private void DrawOverlay(string heading, string instruction)
        {
            _spriteBatch.Draw(
                _pixel,
                new Rectangle(0, 0, ScreenWidth, ScreenHeight),
                Color.Black * 0.7f);

            Vector2 headingSize = _font.MeasureString(heading);
            Vector2 instructionSize =
                _font.MeasureString(instruction);

            _spriteBatch.DrawString(
                _font,
                heading,
                new Vector2(ScreenWidth / 2f, 270f),
                Color.White,
                0f,
                headingSize / 2f,
                1.2f,
                SpriteEffects.None,
                0f);
            _spriteBatch.DrawString(
                _font,
                instruction,
                new Vector2(ScreenWidth / 2f, 330f),
                Color.LimeGreen,
                0f,
                instructionSize / 2f,
                1f,
                SpriteEffects.None,
                0f);
        }

        private void DrawGameOverOverlay()
        {
            string heading = _gameWon
                ? "ALL PODS RESCUED"
                : "MISSION FAILED";

            DrawOverlay(
                heading,
                "Press R to restart or ENTER for title");
        }

        private void MovePlayer(Vector2 direction, float deltaTime)
        {
            _playerPosition += direction * NormalSpeed * deltaTime;

            _playerPosition.X = MathHelper.Clamp(
                _playerPosition.X,
                PlayAreaLeft,
                PlayAreaRight - PlayerWidth);

            _playerPosition.Y = MathHelper.Clamp(
                _playerPosition.Y,
                PlayAreaTop,
                PlayAreaBottom - PlayerHeight);
        }

        private static Vector2 ReadMovement(KeyboardState currentKeyboard)
        {
            Vector2 direction = Vector2.Zero;

            if (currentKeyboard.IsKeyDown(Keys.Left) ||
                currentKeyboard.IsKeyDown(Keys.A))
            {
                direction.X -= 1f;
            }

            if (currentKeyboard.IsKeyDown(Keys.Right) ||
                currentKeyboard.IsKeyDown(Keys.D))
            {
                direction.X += 1f;
            }
            if (currentKeyboard.IsKeyDown(Keys.Up) ||
                currentKeyboard.IsKeyDown(Keys.W))
            {
                direction.Y -= 1f;
            }
            if (currentKeyboard.IsKeyDown(Keys.Down) ||
                currentKeyboard.IsKeyDown(Keys.S))
            {
                direction.Y += 1f;
            }

            /* If the ship is moving and is not in a stationary state,
            the direction vector remains the same provided it is moving 
            in any direction, including diagonally */
            if (direction != Vector2.Zero)
            {
                direction.Normalize();
            }

            return direction;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();

            if (_gameState == GameState.Title)
            {
                DrawTitleScreen();
            }
            else
            {
                DrawWorld();
                DrawFeedback();

                if (_gameState == GameState.Paused)
                {
                    DrawOverlay("PAUSED", "Press P to resume");
                }
                else if (_gameState == GameState.GameOver)
                {
                    DrawGameOverOverlay();
                }
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void DrawWorld()
        {
            _myBackground.Draw(
                _spriteBatch,
                Color.White);

            DrawItem(_pods);
            DrawItem(_asteroids);

            foreach (Vector2 asteroidPosition in _hazardPositions)
            {
                _spriteBatch.Draw(
                    _spriteSheet,
                    new Rectangle(
                        (int)asteroidPosition.X,
                        (int)asteroidPosition.Y,
                        HazardSize,
                        HazardSize),
                    _asteroidSource,
                    Color.Black);
            }

            _spriteBatch.Draw(
                _spriteSheet,
                new Rectangle(
                    (int)_playerPosition.X,
                    (int)_playerPosition.Y,
                    PlayerWidth,
                    PlayerHeight),
                _shipSource,
                Color.White
                );

            string hud = "Health: " + _health;

            _spriteBatch.Draw(
                _pixel,
                new Rectangle(0, 0, 520, 60),
                new Color(120, 120, 120));

            _spriteBatch.DrawString(
                _font,
                hud,
                new Vector2(16f, 14f),
                Color.Black
                );

            Color statusColour = Color.White;
        }

        private void DrawItem(List<GameItem> items)
        {
            foreach (GameItem item in items)
            {
                _spriteBatch.Draw(
                    _spriteSheet,
                    item.Bounds,
                    item.SourceRectangle,
                    Color.White
                    );
            }
        }
    }
}