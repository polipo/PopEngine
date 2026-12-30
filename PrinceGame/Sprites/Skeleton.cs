using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Skeleton that rises from its bones; it can be pushed back but not killed.</summary>
    public class Skeleton : Enemy
    {
        private const string SEQUENCES = "SKELETON";
        private const int SKILL = 2;

        // As in the DOS version, the energy of the skeleton is not shown
        public override bool IsEnergyShown
        {
            get { return false; }
        }

        protected override bool IsMortal
        {
            get { return false; }
        }

        // Its fall is an event of the level
        protected override bool CanFall
        {
            get { return false; }
        }

        /// <summary>Puts the enemy in a room.</summary>
        /// <param name="room">Room of the enemy.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the enemy looks at.</param>
        public Skeleton(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect) : base(room, position, graphicsDevice, spriteEffect, SEQUENCES, SKILL)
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
