using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input.Touch;
using System.IO;

namespace PrinceGame
{
    public class PrinceScreen : GameScreen
    {
        // Resources for drawing.

        // Global content.
        private SpriteFont hudFont;
        private SpriteFont PoPFont;

        public static Texture2D player_livePoints;

        public static Texture2D player_energy;
        public static Texture2D enemy_livePoints;

        public static Texture2D enemy_energy;

        private Maze maze;

        private const string RESTART = "restart";

        // The pictures of the background go on below the room
        private const int BACKGROUND_WIDTH = 640;
        private const int BACKGROUND_HEIGHT = 480;
        private const int JAFFAR_LEVEL = 13;
        private const int STATUS_MARGIN = 1;

        // As in the DOS version, a fight is slower: 10 frames each second in place of 12
        private const float FIGHT_SLOWNESS = 6 / 5f;
        private const int LAST_LEVEL = 14;
        private const int PRINCESS_ROOM = 5;

        // Story scene in progress, null while playing
        private PrincessRoom scene;
        private bool isEnding;
        private bool isTimeOver;
        private bool sceneKeyWasDown;
        private int playedLevel = 1;
        private LevelEvents playedEvents;
        private Texture2D blank;
        public static int CONFIG_SCREEN_WIDTH = 640;
        public static int CONFIG_SCREEN_HEIGHT = 400;
        public static bool CONFIG_DEBUG = false;
        public static float CONFIG_FRAMERATE = 1 / 12f;
        public static string CONFIG_SPRITE_KID;
        public static string CONFIG_SPRITE_GUARD;
        public static string CONFIG_SPRITE_FAT;
        public static string CONFIG_SPRITE_SKELETON;
        public static string CONFIG_SPRITE_SERPENT;
        public static string CONFIG_SPRITE_EFFECTS;
        public static string CONFIG_SONGS;
        public static string CONFIG_SOUNDS;
        public static string[] CONFIG_TILES = new string[11];
        public static string CONFIG_ITEMS;

        private readonly Timer timer = new Timer();
        public static string CONFIG_PATH_CONTENT = System.AppDomain.CurrentDomain.BaseDirectory + "Content" + Path.DirectorySeparatorChar;
        public static string CONFIG_PATH_LEVELS = "Levels" + Path.DirectorySeparatorChar;
        public static string CONFIG_PATH_ROOMS = "Rooms" + Path.DirectorySeparatorChar;

        public static string CONFIG_PATH_SEQUENCES = "Sequences" + Path.DirectorySeparatorChar;

        public static int CONFIG_KID_START_ENERGY = 3;

        private ContentManager content;
        public SpriteBatch spriteBatch
        {
            get { return base.ScreenManager.SpriteBatch; }
        }

        public GraphicsDevice GraphicsDevice
        {
            get { return base.ScreenManager.GraphicsDevice; }
        }

        public PrinceScreen()
        {
            //READ APP.CONFIG for configuration settings
            bool.TryParse(System.Configuration.ConfigurationManager.AppSettings["CONFIG_debug"].ToString(), out CONFIG_DEBUG);

            // Comma and point are both accepted, whatever the language of the computer
            CONFIG_FRAMERATE = float.Parse(System.Configuration.ConfigurationManager.AppSettings["CONFIG_framerate"].Replace(',', '.'), CultureInfo.InvariantCulture);

            //READ CONTENT RESOURCES PATH
            CONFIG_SPRITE_KID = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sprite_kid"].ToString();
            CONFIG_SPRITE_GUARD = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sprite_guard"].ToString();
            CONFIG_SPRITE_FAT = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sprite_fat"].ToString();
            CONFIG_SPRITE_SKELETON = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sprite_skeleton"].ToString();
            CONFIG_SPRITE_SERPENT = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sprite_serpent"].ToString();
            CONFIG_SOUNDS = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sound"].ToString().ToUpper();
            CONFIG_SONGS = System.Configuration.ConfigurationManager.AppSettings["CONFIG_songs"].ToString().ToUpper();

            CONFIG_TILES[0] = ConfigurationManager.AppSettings["CONFIG_tiles"].ToString().ToUpper();

            CONFIG_ITEMS = System.Configuration.ConfigurationManager.AppSettings["CONFIG_items"].ToString().ToUpper();
            CONFIG_PATH_SEQUENCES = System.Configuration.ConfigurationManager.AppSettings["CONFIG_path_Sequences"].ToString();
            CONFIG_SPRITE_EFFECTS = System.Configuration.ConfigurationManager.AppSettings["CONFIG_sprite_effects"].ToString().ToUpper();

            CONFIG_KID_START_ENERGY = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CONFIG_kid_start_energy"].ToString());

            CONFIG_PATH_CONTENT = "Content" + Path.DirectorySeparatorChar;

            AnimationSequence.frameRate = CONFIG_FRAMERATE;
        }

        /// <summary>
        /// Load graphics content for the game.
        /// </summary>
        public override void Activate(bool instancePreserved)
        {
            if (instancePreserved == false)
            {
                if (content == null)
                {
                    content = new StandardContentManager(ScreenManager.Game.Services, "Content");
                }

                LoadContent();

                //LOAD MAZE
                maze = new Maze(GraphicsDevice, content);
                //NOW START
                maze.RestartLevel();
                ScreenManager.Debug.IsShown = ScreenManager.Debug.IsShown || CONFIG_DEBUG;

                // once the load has finished, we use ResetElapsedTime to tell the game's
                // timing mechanism that we have just finished a very long frame, and that
                // it should not try to catch up.
                ScreenManager.Game.ResetElapsedTime();
            }
        }

        public override void Deactivate()
        {
            base.Deactivate();
        }

        /// <summary>
        /// Unload graphics content used by the game.
        /// </summary>
        public override void Unload()
        {
            content.Unload();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>

        protected void LoadContent()
        {
            // Load fonts
            hudFont = content.Load<SpriteFont>("Fonts/Hud");
            PoPFont = content.Load<SpriteFont>("Fonts/Pop");

            //energy...
            player_energy = content.Load<Texture2D>("Sprites/bottom/player_live_full");
            player_livePoints = content.Load<Texture2D>("Sprites/bottom/player_live_empty");
            enemy_energy = content.Load<Texture2D>("Sprites/bottom/enemy_live_full");
            enemy_livePoints = content.Load<Texture2D>("Sprites/bottom/enemy_live_empty");
            blank = new Texture2D(GraphicsDevice, 1, 1);
            blank.SetData(new Color[] { Color.White });
            //Splash
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            if (scene != null)
            {
                UpdateScene(gameTime, otherScreenHasFocus);
                base.Update(gameTime, otherScreenHasFocus, false);
                return;
            }

            // The game waits while its window is not active
            if (otherScreenHasFocus)
            {
                base.Update(gameTime, otherScreenHasFocus, false);
                return;
            }

            AnimationSequence.frameRate = maze.player.IsArmed ? CONFIG_FRAMERATE * FIGHT_SLOWNESS : CONFIG_FRAMERATE;

            bool wasJaffarDead = maze.Events.IsJaffarDead;
            maze.Events.Update(gameTime);
            timer.Update(gameTime, IsTimeRunning());

            if (maze.Events.IsJaffarDead && wasJaffarDead == false)
            {
                timer.ShowTime();
            }

            HandleInput(gameTime, null);

            foreach (RoomNew r in maze.rooms)
            {
                r.Update(gameTime);
            }
            maze.player.Update(gameTime, ScreenManager.Actions);

            //Other sprites update

            foreach (Sprite s in maze.player.SpriteRoom.SpritesInRoom())
            {
                if (s != maze.player)
                {
                    s.Update(gameTime, ScreenManager.Actions);
                }

                //delete object in state == delete
                if (s.spriteState.Value().state == Enumeration.State.delete)
                {
                    maze.sprites.Remove(s);
                }
            }

            ShowLevelNumber();
            StartScene();
            base.Update(gameTime, otherScreenHasFocus, false);
        }

        /// <summary>Tells if the hour is passing: it stops when the prince or Jaffar is dead.</summary>
        /// <returns>True if the time is running.</returns>
        private bool IsTimeRunning()
        {
            return maze.player.IsAlive && maze.levelindex <= JAFFAR_LEVEL && maze.Events.IsJaffarDead == false;
        }

        /// <summary>Shows the number of the level each time a level starts.</summary>
        private void ShowLevelNumber()
        {
            if (maze.Events == playedEvents)
            {
                return;
            }

            playedEvents = maze.Events;

            if (maze.levelindex < JAFFAR_LEVEL)
            {
                timer.ShowLevel(maze.levelindex);
            }
            else if (maze.levelindex == JAFFAR_LEVEL && maze.levelindex == playedLevel)
            {
                // The level of Jaffar counts as part of the one before
                timer.ShowLevel(JAFFAR_LEVEL - 1);
            }
        }

        /// <summary>Starts the story scene when the level changes or the prince reaches the princess.</summary>
        private void StartScene()
        {
            if (timer.MinutesLeft == 0 && maze.levelindex < JAFFAR_LEVEL)
            {
                isTimeOver = true;
                scene = PrincessRoom.TimeExpired(content, GraphicsDevice);
            }
            else if (maze.levelindex != playedLevel)
            {
                playedLevel = maze.levelindex;
                scene = PrincessRoom.BeforeLevel(content, GraphicsDevice, playedLevel, timer.MinutesLeft);

                // The level of Jaffar goes on from the one before, without a break
                if (scene == null && playedLevel != JAFFAR_LEVEL)
                {
                    maze.PlayStartMusic();
                }
            }
            else if (playedLevel == LAST_LEVEL && maze.player.SpriteRoom.roomIndex == PRINCESS_ROOM)
            {
                isEnding = true;
                scene = PrincessRoom.Ending(content, GraphicsDevice);
            }

            sceneKeyWasDown = true;
        }

        /// <summary>Moves the scene forward; a key ends it, then the level or the last pages start.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="otherScreenHasFocus">True if the game window is not active.</param>
        private void UpdateScene(GameTime gameTime, bool otherScreenHasFocus)
        {
            bool keyDown = ScreenManager.Actions.IsAnyDown;

            // The keys held while leaving the level must be released before a new one ends the scene
            if (keyDown && sceneKeyWasDown == false && otherScreenHasFocus == false && isEnding == false)
            {
                scene.Stop();
            }

            sceneKeyWasDown = keyDown;
            scene.Update(gameTime);

            if (scene.IsFinished == false || IsExiting)
            {
                return;
            }

            if (isEnding || isTimeOver)
            {
                LoadingScreen.Load(ScreenManager, false, null, new IntroScreen(isEnding));
                return;
            }

            scene = null;
            maze.PlayStartMusic();
        }

        public override void HandleInput(GameTime gameTime, InputState input)
        {
            if (maze.player.IsAlive == false && (ScreenManager.Actions.IsDown(RESTART) || TouchPanel.GetState().Any()))
            {
                maze.RestartLevel();
            }
        }

        /// <summary>
        /// Draws the game from background to foreground.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        public override void Draw(GameTime gameTime)
	{
		if (scene != null)
		{
			scene.Draw(spriteBatch);
			return;
		}

		BeginRoom();

		DrawBackground();

		maze.player.SpriteRoom.Draw(gameTime, spriteBatch);
		maze.player.Draw(gameTime, spriteBatch);

		//now drow sprites
		maze.player.SpriteRoom.DrawSprites(gameTime, spriteBatch);
		maze.Events.Draw(spriteBatch);

		//now drow the mask
		maze.player.SpriteRoom.DrawMask(gameTime, spriteBatch);

		// The status line is never upside down
		spriteBatch.End();
		spriteBatch.Begin();
		DrawBottom();

		base.Draw(gameTime);

		base.ScreenManager.SpriteBatch.End();
	}

        /// <summary>Starts to draw the room, upside down if the prince has drunk the potion that does it.</summary>
        private void BeginRoom()
        {
            if (maze.player.IsUpsideDown)
            {
                // The images turned over show their back, that is not drawn by default
                Matrix turn = Matrix.CreateScale(1, -1, 1) * Matrix.CreateTranslation(0, CONFIG_SCREEN_HEIGHT - RoomNew.BOTTOM_BORDER, 0);
                spriteBatch.Begin(rasterizerState: RasterizerState.CullNone, transformMatrix: turn);
            }
            else
            {
                spriteBatch.Begin();
            }
        }

        /// <summary>Draws the status line: lives of the prince, message, lives of the guard.</summary>
        private void DrawBottom()
        {
            float top = CONFIG_SCREEN_HEIGHT - RoomNew.BOTTOM_BORDER;
            spriteBatch.Draw(blank, new Rectangle(0, (int)top, CONFIG_SCREEN_WIDTH, CONFIG_SCREEN_HEIGHT), Color.Black);

            for (int i = 0; i < maze.player.LivePoints; i++)
            {
                Texture2D image = i < maze.player.Energy ? player_energy : player_livePoints;
                spriteBatch.Draw(image, new Vector2(STATUS_MARGIN + i * (image.Width + STATUS_MARGIN), top), Color.White);
            }

            // As in the DOS version, the lives of the skeleton are not shown
            Sprite guard = maze.player.SpriteRoom.SpritesInRoom().Find(sprite => sprite is Enemy enemy && enemy.IsEnergyShown && enemy.IsAlive);

            if (guard != null)
            {
                for (int i = 0; i < guard.LivePoints; i++)
                {
                    Texture2D image = i < guard.Energy ? enemy_energy : enemy_livePoints;
                    spriteBatch.Draw(image, new Vector2(CONFIG_SCREEN_WIDTH - (i + 1) * (image.Width + STATUS_MARGIN), top), Color.White);
                }
            }

            string message = maze.player.IsAlive ? timer.Message : "Press Space to Continue";
            float left = (CONFIG_SCREEN_WIDTH - hudFont.MeasureString(message).X) / 2;
            DrawShadowedString(hudFont, message, new Vector2((int)left, top), Color.White);
        }
        private void DrawBackground()
        {
            Rectangle rectangle = new Rectangle(0, 0, BACKGROUND_WIDTH, BACKGROUND_HEIGHT);

            spriteBatch.Draw(content.Load<Texture2D>("Backgrounds/" + maze.CurrentLevel().background), rectangle, Color.White);

            if (maze.Events.IsFlashing)
            {
                spriteBatch.Draw(blank, rectangle, Color.White);
            }
        }

        /// <summary>Gives the state of the level, the prince and the others in the room.</summary>
        /// <returns>The lines of the debug panel.</returns>
        public override IEnumerable<string> GetDebugLines()
        {
            // During a story scene there is no level to describe
            if (scene != null)
            {
                yield break;
            }

            Player player = maze.player;
            Level level = maze.CurrentLevel();
            Vector2 depth = RectangleExtensions.GetIntersectionDepth(player.Position.Bounding, player.SpriteRoom.GetBounds(player.RealPosition.X, player.RealPosition.Y));

            yield return "LEVEL " + level.levelIndex + " " + level.levelName + "   ROOM " + player.SpriteRoom.roomName;
            yield return Describe(player);
            yield return "TILE " + player.SpriteRoom.GetTile(player.RoomCoord.X, player.RoomCoord.Y).Type + "   DISTANCE X " + (int)depth.X + " Y " + (int)depth.Y;
            foreach (Sprite sprite in player.SpriteRoom.SpritesInRoom().Where(item => item != player))
            {
                yield return Describe(sprite);
            }
        }

        /// <summary>Describes a character for the debug panel.</summary>
        /// <param name="sprite">Character to describe.</param>
        /// <returns>State, frame, offset, place and energy.</returns>
        private static string Describe(Sprite sprite)
        {
            string frame = sprite.sprite.sequence != null ? "   FRAME " + sprite.sprite.CurrentFrame.value + "   OFFSET " + sprite.sprite.sequence.CountOffSet : string.Empty;
            return sprite.GetType().Name.ToUpperInvariant() + "   STATE " + sprite.spriteState.Value().state + frame + "   X " + (int)sprite.Position.X + " Y " + (int)sprite.Position.Y + "   ENERGY " + sprite.Energy;
        }

        private void DrawShadowedString(SpriteFont font, string value, Vector2 position, Color color__1)
        {
            if (value == null)
            {
                value = "MAP_blockroom.xml";
            }
            spriteBatch.DrawString(font, value, position + new Vector2(1f, 1f), Color.Black);
            spriteBatch.DrawString(font, value, position, color__1);
        }
    }
}
