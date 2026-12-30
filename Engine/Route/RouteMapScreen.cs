using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Shows a route: the directions choose the next stop, the jump key goes there.</summary>
    public class RouteMapScreen : GameScreen
    {
        private const float BLINK_SECONDS = 0.3f;
        private const float TEXT_SCALE = 1.5f;
        private const int LINE_WIDTH = 4;
        private const int TEXT_TOP = 16;
        private const int MARKER_GAP = 4;

        private readonly RouteMap map;
        private readonly PlatformControls controls = new PlatformControls();
        private readonly string marker;
        private readonly Action<RouteStop> choose;
        private Texture2D blank;
        private int selected;
        private int lastDirection;
        private float time;

        /// <summary>Creates the screen of a route.</summary>
        /// <param name="map">Route to show.</param>
        /// <param name="marker">Picture of the player.</param>
        /// <param name="choose">Called when a stop is chosen, after this screen is closed.</param>
        public RouteMapScreen(RouteMap map, string marker, Action<RouteStop> choose)
        {
            this.map = map;
            this.marker = marker;
            this.choose = choose;
        }

        /// <summary>Prepares the texture used for the paths.</summary>
        /// <param name="instancePreserved">Not used.</param>
        public override void Activate(bool instancePreserved)
        {
            blank = new Texture2D(ScreenManager.GraphicsDevice, 1, 1);
            blank.SetData(new Color[] { Color.White });
        }

        /// <summary>Releases the texture created by the screen.</summary>
        public override void Unload()
        {
            blank.Dispose();
        }

        /// <summary>Changes the stop selected, or goes there.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="input">State of the keys, not used.</param>
        public override void HandleInput(GameTime gameTime, InputState input)
        {
            time += (float)gameTime.ElapsedGameTime.TotalSeconds;
            controls.Read(ScreenManager.Actions, false);
            PlatformInput asked = controls.Take();
            List<RouteStop> choices = map.Choices;
            int direction = Math.Sign(asked.Horizontal + asked.Vertical);

            if (direction != 0 && direction != lastDirection)
            {
                selected = (selected + direction + choices.Count) % choices.Count;
            }

            lastDirection = direction;
            if (asked.Jump)
            {
                ScreenManager.RemoveScreen(this);
                choose(choices[selected]);
            }
        }

        /// <summary>Draws paths, stops and player.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public override void Draw(GameTime gameTime)
        {
            SpriteBatch spriteBatch = ScreenManager.SpriteBatch;
            RouteStop choice = map.Choices[selected];
            bool isShown = time % (BLINK_SECONDS * 2) < BLINK_SECONDS;

            ScreenManager.GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            foreach (RouteStop stop in map.Stops)
            {
                foreach (string next in stop.Next)
                {
                    bool isSelected = stop == map.Current && next == choice.Id;
                    DrawPath(spriteBatch, stop.Position, map.Get(next).Position, isSelected && isShown ? Color.Gold : Color.DimGray);
                }
            }

            foreach (RouteStop stop in map.Stops)
            {
                Texture2D image = GetImage(stop.Image);
                spriteBatch.Draw(image, stop.Position - new Vector2(image.Width / 2, image.Height / 2), stop == choice && isShown == false ? Color.Gray : Color.White);
            }

            Texture2D player = GetImage(marker);
            Texture2D place = GetImage(map.Current.Image);
            spriteBatch.Draw(player, map.Current.Position - new Vector2(player.Width / 2, place.Height / 2 + player.Height + MARKER_GAP), Color.White);

            float width = ScreenManager.Font.MeasureString(choice.Name).X * TEXT_SCALE;
            spriteBatch.DrawString(ScreenManager.Font, choice.Name, new Vector2((int)(ScreenManager.GraphicsDevice.Viewport.Width - width) / 2, TEXT_TOP), Color.White, 0f, Vector2.Zero, TEXT_SCALE, SpriteEffects.None, 0f);
            spriteBatch.End();
        }

        /// <summary>Draws the path between two stops.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="from">First stop.</param>
        /// <param name="to">Second stop.</param>
        /// <param name="color">Colour of the path.</param>
        private void DrawPath(SpriteBatch spriteBatch, Vector2 from, Vector2 to, Color color)
        {
            Vector2 distance = to - from;
            spriteBatch.Draw(blank, from, null, color, MathF.Atan2(distance.Y, distance.X), new Vector2(0f, 0.5f), new Vector2(distance.Length(), LINE_WIDTH), SpriteEffects.None, 0f);
        }

        /// <summary>Loads an image of the map.</summary>
        /// <param name="name">Name of the image.</param>
        /// <returns>The image.</returns>
        private Texture2D GetImage(string name)
        {
            return ScreenManager.content.Load<Texture2D>(name);
        }
    }
}
