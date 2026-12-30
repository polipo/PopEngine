using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using GameEngine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace PitfallII
{
    /// <summary>Shows a game of Pitfall II, with its music.</summary>
    public class PlatformScreen : PlatformGameScreen
    {
        private const int BAR_HEIGHT = 24;
        private const int MARGIN = 8;
        private readonly PlatformWorld world;
        private readonly XElement file;
        private readonly XElement ready;
        private float readyTime;
        private SoundEffectInstance music;
        private WorldState? musicState;

        /// <summary>Creates the screen of a game.</summary>
        /// <param name="world">Game to show.</param>
        /// <param name="file">Root element of the game file.</param>
        public PlatformScreen(PlatformWorld world, XElement file)
        {
            this.world = world;
            this.file = file;
            ready = file.Element("Ready");
            readyTime = ready != null ? (float)ContentXml.Get(ready, "seconds") : 0f;
        }

        /// <summary>Stops the music when the screen is closed.</summary>
        public override void Unload()
        {
            StopMusic();
            base.Unload();
        }

        /// <summary>Waits while the start message is shown.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        /// <returns>True to go on waiting.</returns>
        protected override bool IsWaiting(float elapsed)
        {
            bool isWaiting = readyTime > 0;
            readyTime -= isWaiting ? elapsed : 0f;
            return isWaiting;
        }

        /// <summary>Moves the game forward and keeps the music in step with it.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="input">State of the keys, not used.</param>
        public override void HandleInput(GameTime gameTime, InputState input)
        {
            base.HandleInput(gameTime, input);
            if (IsExiting == false && ScreenManager.GetScreens().Contains(this))
            {
                UpdateMusic();
            }
        }

        /// <summary>Moves the game forward; at its end the jump key goes back to the title.</summary>
        /// <param name="input">What the player asks.</param>
        /// <returns>False if the title has been opened.</returns>
        protected override bool Step(PlatformInput input)
        {
            bool isRestartAsked = input.Jump && (world.State == WorldState.Lost || world.State == WorldState.Won);
            if (isRestartAsked && file.Element("Title") != null)
            {
                ScreenManager manager = ScreenManager;
                manager.RemoveScreen(this);
                manager.AddScreen(Pitfall.CreateTitle(file), null);
                return false;
            }

            if (isRestartAsked)
            {
                world.Restart();
            }
            else
            {
                world.Update(input);
            }

            return true;
        }

        /// <summary>Changes the music when the phase of the game changes.</summary>
        private void UpdateMusic()
        {
            if (world.Music == null || musicState == world.State)
            {
                return;
            }

            // The name of the attribute is the phase of the game; a phase without it is silent
            musicState = world.State;
            StopMusic();
            string name = (string)world.Music.Attribute(world.State.ToString().ToLowerInvariant());
            if (name != null)
            {
                music = ScreenManager.content.Load<SoundEffect>(SequenceContent.Sounds + name).CreateInstance();
                music.Volume = (float)ContentXml.Get(world.Music, "volume");
                music.IsLooped = world.State == WorldState.Playing;
                music.Play();
            }
        }

        /// <summary>Stops the music and releases it.</summary>
        private void StopMusic()
        {
            if (music != null)
            {
                music.Stop();
                music.Dispose();
                music = null;
            }
        }

        /// <summary>Draws the room, the hero and the status bar.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public override void Draw(GameTime gameTime)
        {
            SpriteBatch spriteBatch = ScreenManager.SpriteBatch;
            ScreenManager.GraphicsDevice.Clear(Color.Black);

            Vector2 camera = GetCamera(world.Room, world.Hero);
            DrawLayers(spriteBatch, world.Room, camera, false);
            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateTranslation(-camera.X, -camera.Y, 0f));
            DrawTiles(spriteBatch, world.Room);
            DrawVines(spriteBatch, world.Room);
            DrawObjects(spriteBatch, world.Room);
            DrawCharacter(spriteBatch, world.Hero);
            spriteBatch.End();
            DrawLayers(spriteBatch, world.Room, camera, true);

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            DrawStatus(spriteBatch);
            if (readyTime > 0)
            {
                Texture2D message = GetImage(ContentXml.Get(ready, "image").Value);
                spriteBatch.Draw(message, new Vector2((ScreenManager.GraphicsDevice.Viewport.Width - message.Width) / 2, (int)ContentXml.Get(ready, "y")), Color.White);
            }

            spriteBatch.End();
        }

        /// <summary>Gives the state of the game, the hero and the room.</summary>
        /// <returns>The lines of the debug panel.</returns>
        public override IEnumerable<string> GetDebugLines()
        {
            return new[] { "GAME " + world.State, Describe("HERO", world.Hero) }.Concat(Describe(world.Room));
        }

        /// <summary>Draws the vines of a room.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="room">Room to draw.</param>
        private void DrawVines(SpriteBatch spriteBatch, Room room)
        {
            foreach (Vine vine in room.Vines)
            {
                Texture2D image = GetImage(vine.Image);
                Vector2 rope = vine.Tip - vine.Anchor;
                float angle = MathF.Atan2(-rope.X, rope.Y);

                // Whole pixels: the length changes a little while the vine swings and would add a piece now and then
                int length = (int)MathF.Round(rope.Length());
                for (int distance = 0; distance < length; distance += image.Height)
                {
                    Vector2 place = vine.Anchor + Vector2.Normalize(rope) * distance;
                    Rectangle piece = new Rectangle(0, 0, image.Width, Math.Min(image.Height, length - distance));
                    spriteBatch.Draw(image, place, piece, Color.White, angle, new Vector2(image.Width / 2f, 0f), 1f, SpriteEffects.None, 0f);
                }
            }
        }

        /// <summary>Draws lives, points, treasures and time, and the final message.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        private void DrawStatus(SpriteBatch spriteBatch)
        {
            Viewport view = ScreenManager.GraphicsDevice.Viewport;
            int seconds = (int)MathF.Ceiling(world.SecondsLeft);
            string text = "LIVES " + world.Lives + "     POINTS " + world.Points + "     TREASURES " + world.TreasuresLeft + "     TIME " + seconds / 60 + ":" + (seconds % 60).ToString("00");
            spriteBatch.Draw(blank, new Rectangle(0, 0, view.Width, BAR_HEIGHT), Color.Black * 0.6f);
            DrawText(spriteBatch, text, new Vector2(MARGIN, 2));

            if (world.State == WorldState.Lost || world.State == WorldState.Won)
            {
                string message = (world.State == WorldState.Won ? "YOU WIN" : "GAME OVER") + "  -  PRESS " + ScreenManager.Actions.GetKeyName(PlatformControls.JUMP);
                spriteBatch.Draw(blank, new Rectangle(0, view.Height / 2 - BAR_HEIGHT, view.Width, BAR_HEIGHT * 2), Color.Black * 0.75f);
                DrawCenteredText(spriteBatch, message, view.Height / 2 - MARGIN);
            }
        }
    }
}
