using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Guard of the dungeon and of the palace, or Jaffar.</summary>
    public class Guard : Enemy
    {
        private const string SEQUENCES = "GUARD";

        /// <summary>Seconds to wait before the guard moves.</summary>
        public float WaitSeconds;

        /// <summary>Puts the enemy in a room.</summary>
        /// <param name="room">Room of the enemy.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the enemy looks at.</param>
        public Guard(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect) : base(room, position, graphicsDevice, spriteEffect, SEQUENCES)
        {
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
            // A copy of his own: the other guards share the loaded sequences
            spriteSequence = SequenceFile.Read(GetSequencePath(SEQUENCES));
            foreach (Sequence s in spriteSequence)
            {
                s.config_type = "CONFIG_sprite_jaffar";
                s.Initialize(SpriteRoom.content);
            }

            Stand(Enumeration.PriorityState.Force, null);
        }
    }
}
