using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Guard of the dungeon and of the palace, or Jaffar.</summary>
    public class Guard : Enemy
    {
        private const string SEQUENCES = "GUARD";
        private const string GUARD_IMAGES = "CONFIG_sprite_guard";
        private const string FAT_IMAGES = "CONFIG_sprite_fat";
        private const string JAFFAR_IMAGES = "CONFIG_sprite_jaffar";
        private const int FAT_LEVEL = 6;

        /// <summary>Seconds to wait before the guard moves.</summary>
        public float WaitSeconds;

        /// <summary>Puts the guard in a room.</summary>
        /// <param name="room">Room of the guard.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the guard looks at.</param>
        /// <param name="skill">Skill of the guard, from 0 to 11.</param>
        /// <param name="color">Number of his clothes, 0 for those of his images.</param>
        public Guard(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect, int skill, int color) : base(room, position, graphicsDevice, spriteEffect, SEQUENCES, skill)
        {
            if (room.maze.levelindex == FAT_LEVEL)
            {
                Dress(FAT_IMAGES);
            }
            else if (color > 0)
            {
                Dress(GUARD_IMAGES);
                room.maze.Painter.PaintGuard(spriteSequence, color);
                Play(Enumeration.State.stand);
            }
        }

        /// <summary>Lets the seconds of waiting pass.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <returns>True if the guard must stay still.</returns>
        protected override bool IsWaiting(GameTime gameTime)
        {
            if (WaitSeconds <= 0)
            {
                return false;
            }

            WaitSeconds -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            return true;
        }

        /// <summary>Gives the guard the look of Jaffar.</summary>
        public void DressAsJaffar()
        {
            Dress(JAFFAR_IMAGES);
        }

        /// <summary>Gives the guard other images.</summary>
        /// <param name="images">Name of the folder of the images.</param>
        private void Dress(string images)
        {
            // A copy of his own: the other guards share the loaded sequences
            spriteSequence = SequenceFile.LoadCopy(GetSequencePath(SEQUENCES), images);
            Play(Enumeration.State.stand);
        }
    }
}
