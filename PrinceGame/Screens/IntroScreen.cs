using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Title and story of the DOS version, repeated until a key starts the game.</summary>
    public class IntroScreen : GameScreen
    {
        private const string TITLE = "title_background";
        private const string PRESENTS = "presents";
        private const string AUTHOR = "author";
        private const string GAME_NAME = "main_title";
        private const string COPYRIGHT = "orig_copyright";
        private const string STORY_ABSENCE = "text_0_background";
        private const string STORY_MARRY = "text_1_background";
        private const string CREDITS = "text_2_background";
        private const string STORY_HAIL = "text_3_background";
        private const float FADE_SECONDS = 1f;
        private const float WIPE_SECONDS = 1f;

        // Top left corner of the images that do not fill the screen
        private static readonly Dictionary<string, Vector2> POSITIONS = new Dictionary<string, Vector2>
        {
            { PRESENTS, new Vector2(192, 212) },
            { AUTHOR, new Vector2(192, 244) },
            { GAME_NAME, new Vector2(48, 214) },
            { COPYRIGHT, new Vector2(96, 368) }
        };

        private readonly RasterizerState scissorState = new RasterizerState { ScissorTestEnable = true };
        private readonly bool isEnding;
        private ContentManager content;
        private Texture2D blank;
        private SoundEffectInstance music;
        private PrincessRoom scene;
        private IEnumerator<float> script;
        private string[] page = new string[0];
        private string[] previousPage = new string[0];
        private float waitSeconds;
        private float darkness;
        private float revealed = 1f;
        private float lastSeconds;

        /// <summary>Creates the opening, or the last pages of the story when the game is won.</summary>
        /// <param name="isEnding">True to show the last pages of the story first.</param>
        public IntroScreen(bool isEnding)
        {
            this.isEnding = isEnding;
        }

        /// <summary>Loads the resources and starts the first page.</summary>
        /// <param name="instancePreserved">True if the screen was only suspended.</param>
        public override void Activate(bool instancePreserved)
        {
            if (instancePreserved)
            {
                return;
            }

            content = new StandardContentManager(ScreenManager.Game.Services, "Content");
            blank = new Texture2D(ScreenManager.GraphicsDevice, 1, 1);
            blank.SetData(new Color[] { Color.Black });
            Start(isEnding ? Ending() : Opening());
        }

        /// <summary>Stops the music and releases the resources.</summary>
        public override void Unload()
        {
            StopSounds();
            blank.Dispose();
            scissorState.Dispose();
            content.Unload();
        }

        /// <summary>Starts the game when any key is pressed; the last pages go back to the opening.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="input">Touches of the screen, not used.</param>
        public override void HandleInput(GameTime gameTime, InputState input)
        {
            if (IsExiting || ScreenManager.Actions.IsAnyPressed == false)
            {
                return;
            }

            if (isEnding)
            {
                LoadingScreen.Load(ScreenManager, false, null, new IntroScreen(false));
            }
            else
            {
                StopSounds();
                LoadingScreen.Load(ScreenManager, true, PlayerIndex.One, new PrinceScreen());
            }
        }

        /// <summary>Moves the story forward.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="otherScreenHasFocus">True if another screen receives the input.</param>
        /// <param name="coveredByOtherScreen">True if another screen covers this one.</param>
        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

            if (IsExiting)
            {
                return;
            }

            lastSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (scene != null)
            {
                scene.Update(gameTime);
            }

            waitSeconds -= lastSeconds;
            if (waitSeconds <= 0)
            {
                NextStep();
            }
        }

        /// <summary>Draws the current page or scene.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public override void Draw(GameTime gameTime)
        {
            SpriteBatch spriteBatch = ScreenManager.SpriteBatch;

            if (scene != null)
            {
                scene.Draw(spriteBatch);
                return;
            }

            Viewport viewport = ScreenManager.GraphicsDevice.Viewport;

            if (revealed < 1f)
            {
                DrawPage(spriteBatch, previousPage, viewport.Width);
            }

            DrawPage(spriteBatch, page, (int)(viewport.Width * revealed));

            spriteBatch.Begin();
            spriteBatch.Draw(blank, viewport.Bounds, Color.White * darkness);
            spriteBatch.End();
        }

        /// <summary>Draws the images of a page, up to the given column.</summary>
        /// <param name="spriteBatch">Sprite batch, not begun.</param>
        /// <param name="images">Names of the images, from back to front.</param>
        /// <param name="width">Width of the visible part, from the left side.</param>
        private void DrawPage(SpriteBatch spriteBatch, string[] images, int width)
        {
            ScreenManager.GraphicsDevice.ScissorRectangle = new Rectangle(0, 0, width, ScreenManager.GraphicsDevice.Viewport.Height);
            spriteBatch.Begin(rasterizerState: scissorState);

            foreach (string image in images)
            {
                Vector2 position = POSITIONS.ContainsKey(image) ? POSITIONS[image] : Vector2.Zero;
                spriteBatch.Draw(content.Load<Texture2D>("Backgrounds/" + image), position, Color.White);
            }

            spriteBatch.End();
        }

        /// <summary>Starts a sequence of pages from the beginning.</summary>
        /// <param name="pages">Script of the pages.</param>
        private void Start(IEnumerable<float> pages)
        {
            script = pages.GetEnumerator();
            NextStep();
        }

        /// <summary>Runs the script up to its next wait; the opening starts again at the end.</summary>
        private void NextStep()
        {
            if (script.MoveNext())
            {
                waitSeconds = script.Current;
            }
            else
            {
                Start(Opening());
            }
        }

        /// <summary>Pages and scene shown before the game, with the timing of the DOS version.</summary>
        /// <returns>Seconds to wait at each step.</returns>
        private IEnumerable<float> Opening()
        {
            page = new string[] { TITLE };
            foreach (float seconds in FadeIn()) { yield return seconds; }
            PlayMusic("main theme");
            yield return 2.2f;
            page = new string[] { TITLE, PRESENTS };
            yield return 3.4f;
            page = new string[] { TITLE };
            yield return 1.1f;
            page = new string[] { TITLE, AUTHOR };
            yield return 4.5f;
            page = new string[] { TITLE };
            yield return 3.9f;
            page = new string[] { TITLE, GAME_NAME, COPYRIGHT };
            foreach (float seconds in WaitMusic()) { yield return seconds; }

            PlayMusic("story1");
            foreach (float seconds in Wipe(STORY_ABSENCE)) { yield return seconds; }
            yield return 10f;
            foreach (float seconds in FadeOut()) { yield return seconds; }
            foreach (float seconds in WaitMusic()) { yield return seconds; }

            scene = PrincessRoom.Opening(content, ScreenManager.GraphicsDevice);
            while (scene.IsFinished == false)
            {
                yield return 0f;
            }

            // The music of the scene goes on over the next page
            music = scene.TakeMusic();
            scene = null;
            page = new string[] { STORY_MARRY };
            foreach (float seconds in FadeIn()) { yield return seconds; }
            foreach (float seconds in WaitMusic()) { yield return seconds; }
            foreach (float seconds in Wipe(TITLE, GAME_NAME, COPYRIGHT)) { yield return seconds; }
            yield return 2f;
            foreach (float seconds in Wipe(CREDITS)) { yield return seconds; }
            yield return 6f;
            foreach (float seconds in FadeOut()) { yield return seconds; }
        }

        /// <summary>Last pages of the story, shown when the game is won.</summary>
        /// <returns>Seconds to wait at each step.</returns>
        private IEnumerable<float> Ending()
        {
            PlayMusic("winning theme");
            page = new string[] { STORY_HAIL };
            foreach (float seconds in FadeIn()) { yield return seconds; }
            yield return 15f;
            foreach (float seconds in Wipe(TITLE)) { yield return seconds; }
            foreach (float seconds in WaitMusic()) { yield return seconds; }
            foreach (float seconds in FadeOut()) { yield return seconds; }
        }

        /// <summary>Uncovers a new page from left to right.</summary>
        /// <param name="images">Names of the images, from back to front.</param>
        /// <returns>Seconds to wait, for the script.</returns>
        private IEnumerable<float> Wipe(params string[] images)
        {
            previousPage = page;
            page = images;

            for (revealed = 0f; revealed < 1f; revealed = Math.Min(1f, revealed + lastSeconds / WIPE_SECONDS))
            {
                yield return 0f;
            }
        }

        /// <summary>Lights up the page.</summary>
        /// <returns>Seconds to wait, for the script.</returns>
        private IEnumerable<float> FadeIn()
        {
            for (darkness = 1f; darkness > 0f; darkness = Math.Max(0f, darkness - lastSeconds / FADE_SECONDS))
            {
                yield return 0f;
            }
        }

        /// <summary>Darkens the page.</summary>
        /// <returns>Seconds to wait, for the script.</returns>
        private IEnumerable<float> FadeOut()
        {
            for (darkness = 0f; darkness < 1f; darkness = Math.Min(1f, darkness + lastSeconds / FADE_SECONDS))
            {
                yield return 0f;
            }
        }

        /// <summary>Waits for the end of the music.</summary>
        /// <returns>Seconds to wait, for the script.</returns>
        private IEnumerable<float> WaitMusic()
        {
            while (music != null && music.State == SoundState.Playing)
            {
                yield return 0f;
            }
        }

        /// <summary>Plays a music in place of the one in progress.</summary>
        /// <param name="name">Name of the sound file.</param>
        private void PlayMusic(string name)
        {
            StopMusic();
            music = content.Load<SoundEffect>("Sounds/dos/" + name).CreateInstance();
            music.Play();
        }

        /// <summary>Stops the music of the pages.</summary>
        private void StopMusic()
        {
            if (music != null)
            {
                music.Stop();
                music.Dispose();
                music = null;
            }
        }

        /// <summary>Stops the music of the pages and the scene in progress.</summary>
        private void StopSounds()
        {
            StopMusic();

            if (scene != null)
            {
                scene.Stop();
                scene = null;
            }
        }
    }
}
