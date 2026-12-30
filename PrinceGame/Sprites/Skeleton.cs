using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Skeleton that rises from its bones; it can be pushed back but not killed.</summary>
    public class Skeleton : Enemy
    {
        private const string SEQUENCES = "SKELETON";

        /// <summary>Puts the enemy in a room.</summary>
        /// <param name="room">Room of the enemy.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the enemy looks at.</param>
        public Skeleton(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect) : base(room, position, graphicsDevice, spriteEffect, SEQUENCES)
        {
        }

        /// <summary>Makes the skeleton rise from its bones.</summary>
        public void Arise()
        {
            spriteState.Add(Enumeration.State.arise, Enumeration.PriorityState.Force);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }
    }
}
