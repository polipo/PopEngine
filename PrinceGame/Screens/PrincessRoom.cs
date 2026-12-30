using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Story scenes in the room of the princess, with positions and timing of the DOS version.</summary>
    public class PrincessRoom
    {
        private const int DOS_WIDTH = 320;
        private const int SCALE = 2;
        private const float TICKS_PER_SECOND = 60f;
        private const int FRAME_TICKS = 6;
        private const int FADE_FRAMES = 20;
        private const int TORCH_FRAMES = 9;
        private const int SAND_FRAMES = 3;
        private const int SCREEN_HEIGHT = 200;
        private const string SOUNDS = "Sounds/dos/";
        private const string IMAGES = "Scenes/";
        private const string SCENE_LIST = "SCENES";
        private const string AUTO_HOURGLASS = "auto";

        private static readonly Point[] STARS = { new Point(20, 97), new Point(16, 104), new Point(23, 110), new Point(17, 116), new Point(24, 120), new Point(18, 128) };
        private static readonly Color[] STAR_COLORS = { new Color(84, 84, 84), new Color(168, 168, 168), Color.White, Color.White, new Color(168, 168, 168) };

        // Minutes left that change the sand in the hourglass
        private static readonly int[] HOURGLASS_MINUTES = { 6, 17, 33, 65 };

        private readonly ContentManager content;
        private readonly Texture2D blank;
        private readonly Random random = new Random();
        private readonly int[] starColors = { 0, 1, 2, 3, 4, 0 };
        private readonly int[] torchFrames = { 1, 6 };
        private readonly IEnumerator<int> script;

        private readonly List<SceneActor> actors = new List<SceneActor>();
        private readonly int minutesLeft;
        private SoundEffectInstance music;
        private int hourglass;
        private int sand = -1;
        private int flash;
        private int waitFrames;
        private int frameTicks = FRAME_TICKS;
        private float elapsedTicks;
        private float darkness = 1f;

        public bool IsFinished { get; private set; }

        /// <summary>Prepares a scene, ready to be updated and drawn.</summary>
        /// <param name="content">Content manager that loads images and sounds.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="entry">Line of the scene list that names the scene file.</param>
        /// <param name="minutesLeft">Minutes left to save the princess.</param>
        private PrincessRoom(ContentManager content, GraphicsDevice graphicsDevice, XElement entry, int minutesLeft)
        {
            this.content = content;
            this.minutesLeft = minutesLeft;
            blank = new Texture2D(graphicsDevice, 1, 1);
            blank.SetData(new Color[] { Color.White });
            script = RunScene(LoadFile(ContentXml.Get(entry, "scene").Value)).GetEnumerator();
            NextScriptStep();
        }

        /// <summary>Creates the scene shown before a level.</summary>
        /// <param name="content">Content manager that loads images and sounds.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="level">Level about to start.</param>
        /// <param name="minutesLeft">Minutes left to save the princess.</param>
        /// <returns>The scene, or null if the level has none.</returns>
        public static PrincessRoom BeforeLevel(ContentManager content, GraphicsDevice graphicsDevice, int level, int minutesLeft)
        {
            foreach (XElement entry in LoadFile(SCENE_LIST).Elements("Level"))
            {
                XAttribute maxMinutes = entry.Attribute("maxMinutes");

                if ((int)ContentXml.Get(entry, "number") == level && (maxMinutes == null || minutesLeft <= (int)maxMinutes))
                {
                    return new PrincessRoom(content, graphicsDevice, entry, minutesLeft);
                }
            }

            return null;
        }

        /// <summary>Creates the opening scene, where Jaffar gives the princess one hour.</summary>
        /// <param name="content">Content manager that loads images and sounds.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <returns>The scene.</returns>
        public static PrincessRoom Opening(ContentManager content, GraphicsDevice graphicsDevice)
        {
            return new PrincessRoom(content, graphicsDevice, LoadFile(SCENE_LIST).Element("Opening"), 0);
        }

        /// <summary>Creates the final scene, where the prince reaches the princess.</summary>
        /// <param name="content">Content manager that loads images and sounds.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <returns>The scene.</returns>
        public static PrincessRoom Ending(ContentManager content, GraphicsDevice graphicsDevice)
        {
            return new PrincessRoom(content, graphicsDevice, LoadFile(SCENE_LIST).Element("Ending"), 0);
        }

        /// <summary>Creates the scene shown when the hour is over.</summary>
        /// <param name="content">Content manager that loads images and sounds.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <returns>The scene.</returns>
        public static PrincessRoom TimeExpired(ContentManager content, GraphicsDevice graphicsDevice)
        {
            return new PrincessRoom(content, graphicsDevice, LoadFile(SCENE_LIST).Element("TimeExpired"), 0);
        }
        /// <summary>Gets the hourglass image for the time left.</summary>
        /// <param name="minutesLeft">Minutes left to save the princess.</param>
        /// <returns>Number of the hourglass image, from 2 (full) to 6 (almost empty).</returns>
        public static int GetHourglassState(int minutesLeft)
        {
            int index = 0;
            while (index < HOURGLASS_MINUTES.Length && HOURGLASS_MINUTES[index] <= minutesLeft)
            {
                index++;
            }

            return 6 - index;
        }

        /// <summary>Moves the scene forward.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public void Update(GameTime gameTime)
        {
            elapsedTicks += (float)gameTime.ElapsedGameTime.TotalSeconds * TICKS_PER_SECOND;

            while (IsFinished == false && elapsedTicks >= frameTicks)
            {
                elapsedTicks -= frameTicks;
                NextFrame();
            }
        }

        /// <summary>Ends the scene at once and stops its music.</summary>
        public void Stop()
        {
            if (music != null)
            {
                music.Stop();
                music.Dispose();
                music = null;
            }

            if (IsFinished == false)
            {
                blank.Dispose();
                IsFinished = true;
            }
        }

        /// <summary>Hands over the music in progress, so that it goes on after the scene.</summary>
        /// <returns>The music, or null if there is none.</returns>
        public SoundEffectInstance TakeMusic()
        {
            SoundEffectInstance result = music;
            music = null;
            return result;
        }

        /// <summary>Draws the scene over the whole window.</summary>
        /// <param name="spriteBatch">Sprite batch, not begun.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (IsFinished)
            {
                return;
            }

            spriteBatch.Begin();
            spriteBatch.Draw(GetImage("room"), Vector2.Zero, Color.White);

            for (int i = 0; i < STARS.Length; i++)
            {
                spriteBatch.Draw(blank, new Rectangle(STARS[i].X * SCALE, STARS[i].Y * SCALE, SCALE, SCALE), STAR_COLORS[starColors[i]]);
            }

            DrawObject(spriteBatch, content.Load<Texture2D>("Sprites/fire/frame" + (torchFrames[0] + 1)), 93, 116);
            DrawObject(spriteBatch, content.Load<Texture2D>("Sprites/fire/frame" + (torchFrames[1] + 1)), 211, 116);

            // The first actor to enter is drawn in front of the others
            for (int i = actors.Count - 1; i >= 0; i--)
            {
                actors[i].Draw(spriteBatch, content);
            }

            if (hourglass > 0)
            {
                DrawObject(spriteBatch, GetImage("hourglass_LEVEL_" + hourglass), 152, 168);
            }

            DrawObject(spriteBatch, GetImage("pillar"), 240, 167);

            if (sand >= 0)
            {
                DrawObject(spriteBatch, GetImage("sand_FALL_" + sand), 160, 164);
            }

            Rectangle screen = new Rectangle(0, 0, DOS_WIDTH * SCALE, SCREEN_HEIGHT * SCALE);

            // In the DOS version the flash changes the black of the palette: here it covers the whole room
            if (flash % 2 == 1)
            {
                spriteBatch.Draw(blank, screen, Color.White * 0.6f);
            }

            spriteBatch.Draw(blank, screen, Color.Black * darkness);
            spriteBatch.End();
        }

        /// <summary>Shows the next animation frame and runs the script when its wait is over.</summary>
        private void NextFrame()
        {
            foreach (SceneActor actor in actors)
            {
                actor.Advance();
            }

            if (sand >= 0)
            {
                sand = (sand + 1) % SAND_FRAMES;
            }

            if (flash > 0)
            {
                flash--;
            }

            int star = random.Next(STARS.Length);
            starColors[star] = (starColors[star] + 1) % STAR_COLORS.Length;

            for (int i = 0; i < torchFrames.Length; i++)
            {
                torchFrames[i] = (torchFrames[i] + 1) % TORCH_FRAMES;
            }

            waitFrames--;
            if (waitFrames <= 0)
            {
                NextScriptStep();
            }
        }

        /// <summary>Runs the script up to its next wait, or ends the scene.</summary>
        private void NextScriptStep()
        {
            if (script.MoveNext())
            {
                waitFrames = script.Current;
            }
            else
            {
                blank.Dispose();
                IsFinished = true;
            }
        }

        /// <summary>Plays a sound in place of the one in progress.</summary>
        /// <param name="name">Name of the sound file.</param>
        private void PlayMusic(string name)
        {
            if (music != null)
            {
                music.Stop();
                music.Dispose();
            }

            music = content.Load<SoundEffect>(SOUNDS + name).CreateInstance();
            music.Play();
        }

        /// <summary>Tells if the last sound is still playing.</summary>
        /// <returns>True until the sound ends.</returns>
        private bool IsMusicPlaying()
        {
            return music != null && music.State == SoundState.Playing;
        }

        /// <summary>Waits for the end of the music.</summary>
        /// <returns>Frames to wait, for the script.</returns>
        private IEnumerable<int> WaitMusic()
        {
            while (IsMusicPlaying())
            {
                yield return 1;
            }
        }

        /// <summary>Lights up the room.</summary>
        /// <returns>Frames to wait, for the script.</returns>
        private IEnumerable<int> FadeIn()
        {
            for (int i = 1; i <= FADE_FRAMES; i++)
            {
                darkness = 1f - (float)i / FADE_FRAMES;
                yield return 1;
            }
        }

        /// <summary>Darkens the room.</summary>
        /// <returns>Frames to wait, for the script.</returns>
        private IEnumerable<int> FadeOut()
        {
            for (int i = 1; i <= FADE_FRAMES; i++)
            {
                darkness = (float)i / FADE_FRAMES;
                yield return 1;
            }
        }

        /// <summary>Runs the steps of a scene file from top to bottom.</summary>
        /// <param name="file">Root element of the scene file.</param>
        /// <returns>Frames to wait at each step.</returns>
        private IEnumerable<int> RunScene(XElement file)
        {
            foreach (XElement step in file.Elements())
            {
                foreach (int frames in RunStep(step))
                {
                    yield return frames;
                }
            }
        }

        /// <summary>Runs one step of a scene.</summary>
        /// <param name="step">Step to run.</param>
        /// <returns>Frames to wait, empty if the next step follows at once.</returns>
        /// <exception cref="InvalidDataException">If the step is unknown.</exception>
        private IEnumerable<int> RunStep(XElement step)
        {
            switch (step.Name.LocalName)
            {
                case "Wait":
                    return new int[] { (int)ContentXml.Get(step, "frames") };
                case "WaitMusic":
                    return WaitMusic();
                case "FadeIn":
                    return FadeIn();
                case "FadeOut":
                    return FadeOut();
                case "LightsOn":
                    darkness = 0f;
                    break;
                case "Music":
                    PlayMusic(ContentXml.Get(step, "name").Value);
                    break;
                case "Enter":
                    actors.Add(new SceneActor(ContentXml.Get(step, "actor").Value, (int)ContentXml.Get(step, "x"), (int)ContentXml.Get(step, "y"), ContentXml.Get(step, "facing").Value == "right", ContentXml.Get(step, "sequence").Value));
                    break;
                case "Play":
                    FindActor(step).Play(ContentXml.Get(step, "sequence").Value);
                    break;
                case "Leave":
                    actors.Remove(FindActor(step));
                    break;
                case "Hourglass":
                    string state = ContentXml.Get(step, "state").Value;
                    hourglass = state == AUTO_HOURGLASS ? GetHourglassState(minutesLeft) : int.Parse(state);
                    break;
                case "Sand":
                    sand = (bool)ContentXml.Get(step, "on") ? 0 : -1;
                    break;
                case "Flash":
                    flash = (int)ContentXml.Get(step, "frames");
                    break;
                case "Speed":
                    frameTicks = (int)ContentXml.Get(step, "ticks");
                    break;
                default:
                    throw new InvalidDataException("Unknown step of a scene: " + step);
            }

            return new int[0];
        }

        /// <summary>Finds the character named by a step.</summary>
        /// <param name="step">Step with the name of the character.</param>
        /// <returns>The character.</returns>
        /// <exception cref="InvalidDataException">If the character is not in the scene.</exception>
        private SceneActor FindActor(XElement step)
        {
            string name = ContentXml.Get(step, "actor").Value;
            SceneActor actor = actors.FirstOrDefault(item => item.Name == name);

            if (actor == null)
            {
                throw new InvalidDataException("Actor '" + name + "' is not in the scene: " + step);
            }

            return actor;
        }

        /// <summary>Loads a file of the scenes.</summary>
        /// <param name="name">Name of the file, without extension.</param>
        /// <returns>The root element.</returns>
        private static XElement LoadFile(string name)
        {
            return ContentXml.Load(IMAGES + name + ".xml");
        }
        /// <summary>Loads an image of the scenes.</summary>
        /// <param name="name">Name of the image.</param>
        /// <returns>The image.</returns>
        private Texture2D GetImage(string name)
        {
            return content.Load<Texture2D>(IMAGES + name);
        }

        /// <summary>Draws an object given its left side and its bottom line.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="image">Image to draw.</param>
        /// <param name="x">Left side, in DOS pixels.</param>
        /// <param name="bottom">Bottom line, in DOS pixels.</param>
        private void DrawObject(SpriteBatch spriteBatch, Texture2D image, int x, int bottom)
        {
            spriteBatch.Draw(image, new Vector2(x * SCALE, (bottom + 1) * SCALE - image.Height), Color.White);
        }
    }
}
