using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Screen of a game moved by the physics: steps of the same length, camera and drawing of the rooms.</summary>
    public abstract class PlatformGameScreen : GameScreen
    {
        private const float TEXT_SCALE = 1.5f;
        private const float MAX_DELAY = 0.25f;

        private readonly PlatformControls controls = new PlatformControls();
        protected Texture2D blank;
        private float delay;

        /// <summary>Moves the game forward by one step.</summary>
        /// <param name="input">What the player asks.</param>
        /// <returns>False if the screen has been closed.</returns>
        protected abstract bool Step(PlatformInput input);

        /// <summary>Tells if the game is still waiting to start.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        /// <returns>True to go on waiting.</returns>
        protected virtual bool IsWaiting(float elapsed)
        {
            return false;
        }

        /// <summary>Prepares the texture used for the bars.</summary>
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

        /// <summary>Reads the keys and the gamepad and moves the game forward in steps of the same length.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="input">State of the keys, not used.</param>
        public override void HandleInput(GameTime gameTime, InputState input)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            bool isWaiting = IsWaiting(elapsed);
            controls.Read(ScreenManager.Actions, isWaiting);
            if (isWaiting)
            {
                return;
            }

            delay = Math.Min(delay + elapsed, MAX_DELAY);
            bool isOpen = true;
            while (isOpen && delay >= Physics.STEP)
            {
                delay -= Physics.STEP;
                isOpen = Step(controls.Take());
            }
        }

        /// <summary>Gets the top left corner of the part of the room to show.</summary>
        /// <param name="room">Room where the hero is.</param>
        /// <param name="hero">Hero to follow.</param>
        /// <returns>The corner: it follows the hero in the rooms larger than the window.</returns>
        protected Vector2 GetCamera(TileRoom room, PlatformCharacter hero)
        {
            Viewport view = ScreenManager.GraphicsDevice.Viewport;
            float x = MathHelper.Clamp(hero.Position.X - view.Width / 2, 0, Math.Max(0, room.Width - view.Width));
            float y = MathHelper.Clamp(hero.Position.Y - view.Height / 2, 0, Math.Max(0, room.Height - view.Height));
            return new Vector2((int)x, (int)y);
        }

        /// <summary>Draws the pictures behind or in front of the room.</summary>
        /// <param name="spriteBatch">Sprite batch to use.</param>
        /// <param name="room">Room to draw.</param>
        /// <param name="camera">Top left corner of the part of the room to show.</param>
        /// <param name="isFront">True for the pictures in front of the hero.</param>
        protected void DrawLayers(SpriteBatch spriteBatch, TileRoom room, Vector2 camera, bool isFront)
        {
            int width = ScreenManager.GraphicsDevice.Viewport.Width;
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            foreach (BackgroundLayer layer in room.Layers.Where(item => item.IsFront == isFront))
            {
                Texture2D image = GetImage(layer.Image);
                int left = -((int)(camera.X * layer.Speed) % image.Width);
                for (int x = left; x < width; x += image.Width)
                {
                    spriteBatch.Draw(image, new Vector2(x, 0), Color.White);
                }
            }

            spriteBatch.End();
        }

        /// <summary>Describes a room and its objects for the debug panel.</summary>
        /// <param name="room">Room to describe.</param>
        /// <returns>A line for the room and one for each object still there.</returns>
        protected static IEnumerable<string> Describe(TileRoom room)
        {
            yield return "ROOM " + room.Name + "   TILES " + room.Columns + " x " + room.Rows;
            foreach (RoomObject item in room.Objects.Where(item => item.IsCollected == false))
            {
                yield return "OBJECT " + item.Effect + "   FRAME " + item.Frame.value + "   X " + item.Bounds.Center.X + " Y " + item.Bounds.Bottom;
            }
        }

        /// <summary>Describes a character for the debug panel.</summary>
        /// <param name="name">Name to show.</param>
        /// <param name="character">Character to describe.</param>
        /// <returns>State, frame and place.</returns>
        protected static string Describe(string name, PlatformCharacter character)
        {
            return name + "   STATE " + character.State + "   FRAME " + character.Frame.value + "   X " + (int)character.Position.X + " Y " + (int)character.Position.Y;
        }

        /// <summary>Draws the tiles of a room.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="room">Room to draw.</param>
        protected void DrawTiles(SpriteBatch spriteBatch, TileRoom room)
        {
            for (int row = 0; row < room.Rows; row++)
            {
                for (int column = 0; column < room.Columns; column++)
                {
                    TileKind tile = room.GetTile(column, row);
                    if (tile != null)
                    {
                        spriteBatch.Draw(GetImage(tile.Image), new Vector2(column, row) * room.TileSize, Color.White);
                    }
                }
            }
        }

        /// <summary>Draws the objects of a room.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="room">Room to draw.</param>
        protected void DrawObjects(SpriteBatch spriteBatch, TileRoom room)
        {
            foreach (RoomObject item in room.Objects)
            {
                if (item.IsCollected == false)
                {
                    Texture2D image = item.Frame.texture;
                    Vector2 place = item.Bounds.Center.ToVector2() + GetShift(item.Frame, item.IsFacingLeft);
                    spriteBatch.Draw(image, place, null, Color.White, item.Angle, new Vector2(image.Width, image.Height) / 2f, 1f, item.IsFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
                }
            }
        }

        /// <summary>Draws a character with its feet on its position.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="character">Character to draw.</param>
        protected void DrawCharacter(SpriteBatch spriteBatch, PlatformCharacter character)
        {
            Texture2D image = character.Frame.texture;
            Vector2 corner = new Vector2((int)character.Position.X - image.Width / 2, (int)character.Position.Y - image.Height) + GetShift(character.Frame, character.IsFacingLeft);
            spriteBatch.Draw(image, corner, null, Color.White, 0f, Vector2.Zero, 1f, character.IsFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }

        /// <summary>Gets the distance of a frame from the position of its owner.</summary>
        /// <param name="frame">Frame to draw.</param>
        /// <param name="isFacingLeft">True if the owner looks to the left.</param>
        /// <returns>The distance, written in the sequence as ahead and down.</returns>
        private static Vector2 GetShift(Frame frame, bool isFacingLeft)
        {
            return new Vector2(isFacingLeft ? -frame.xDraw : frame.xDraw, frame.yDraw);
        }

        /// <summary>Draws a text with the font of the game.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="text">Text to draw.</param>
        /// <param name="position">Top left corner.</param>
        protected void DrawText(SpriteBatch spriteBatch, string text, Vector2 position)
        {
            spriteBatch.DrawString(ScreenManager.Font, text, position, Color.White, 0f, Vector2.Zero, TEXT_SCALE, SpriteEffects.None, 0f);
        }

        /// <summary>Draws a text in the middle of a line.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="text">Text to draw.</param>
        /// <param name="top">Top of the text.</param>
        protected void DrawCenteredText(SpriteBatch spriteBatch, string text, int top)
        {
            float left = (ScreenManager.GraphicsDevice.Viewport.Width - ScreenManager.Font.MeasureString(text).X * TEXT_SCALE) / 2;
            DrawText(spriteBatch, text, new Vector2((int)left, top));
        }

        /// <summary>Loads an image of the game.</summary>
        /// <param name="name">Name of the image.</param>
        /// <returns>The image.</returns>
        protected Texture2D GetImage(string name)
        {
            return ScreenManager.content.Load<Texture2D>(name);
        }
    }
}
