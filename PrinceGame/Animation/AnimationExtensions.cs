using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Parts of the animation that depend on the size of the tiles of Prince.</summary>
    public static class AnimationExtensions
    {
        /// <summary>Draws the current frame of a character.</summary>
        /// <param name="animation">Animation of the character.</param>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="position">Position of the character in the room.</param>
        /// <param name="spriteEffects">Side the character looks at.</param>
        /// <param name="depth">Depth of the drawing.</param>
        public static void DrawSprite(this AnimationSequence animation, GameTime gameTime, SpriteBatch spriteBatch, Vector2 position, SpriteEffects spriteEffects, float depth)
        {
            Frame frame = animation.CurrentFrame;
            Rectangle source = new Rectangle(0, 0, frame.texture.Height, frame.texture.Height);
            float ahead = spriteEffects == SpriteEffects.FlipHorizontally ? frame.xDraw : -frame.xDraw;
            position = new Vector2(position.X + Tile.PERSPECTIVE + ahead, position.Y - Tile.GROUND + frame.yDraw);
            spriteBatch.Draw(frame.texture, position, source, Color.White, 0f, Vector2.Zero, 1f, spriteEffects, depth);
        }

        /// <summary>Gets the distance in tiles between two positions on the same row.</summary>
        /// <param name="position">First position.</param>
        /// <param name="other">Second position.</param>
        /// <returns>The distance, -1 if the rows are different.</returns>
        public static float CheckOnRowDistance(this Position position, Position other)
        {
            if (other.Y == position.Y)
            {
                float distance = Math.Abs(other.X - position.X);
                return Convert.ToInt32(Math.Truncate(distance)) / Tile.WIDTH;
            }

            return -1;
        }
    }
}
