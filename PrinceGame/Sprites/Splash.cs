using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Splash shown for a moment where the sword hits.</summary>
    public class Splash : Sprite
    {
        private const string SEQUENCES = "SPLASH";

        /// <summary>Shows a splash.</summary>
        /// <param name="room">Room of the splash.</param>
        /// <param name="position">Left upper corner of the character hit.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side of the image.</param>
        /// <param name="isPlayer">True if the prince is hit, false for an enemy.</param>
        public Splash(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect, bool isPlayer) : base(room, graphicsDevice, SEQUENCES)
        {
            Restart(position + new Vector2(PLAYER_L_PENETRATION, PLAYER_STAND_FLOOR_PEN), spriteEffect, 0);
            spriteState.Add(isPlayer ? Enumeration.State.splash_player : Enumeration.State.splash_enemy, Enumeration.PriorityState.Normal);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        /// <summary>Moves the animation, which removes the splash at its end.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="actions">Actions of the player.</param>
        public override void Update(GameTime gameTime, GameKeys actions)
        {
            Animate(gameTime, spriteState);
        }
    }
}
