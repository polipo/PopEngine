using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Serpent that fights like a guard.</summary>
    public class Serpent : Enemy
    {
        private const string SEQUENCES = "SERPENT";

        /// <summary>Puts the enemy in a room.</summary>
        /// <param name="room">Room of the enemy.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the enemy looks at.</param>
        public Serpent(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect) : base(room, position, graphicsDevice, spriteEffect, SEQUENCES, 0)
        {
        }
    }
}
