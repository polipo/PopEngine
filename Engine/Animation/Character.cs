using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Character moved by its sequences: place, side, animation and energy.</summary>
    public abstract class Character
    {
        private const int START_ENERGY = 3;

        protected List<Sequence> spriteSequence;
        protected Position _position;
        public SpriteEffects flip = SpriteEffects.None;
        public AnimationSequence sprite;

        private int energy = START_ENERGY;

        public Position Position
        {
            get { return _position; }
        }

        public Vector2 Velocity { get; set; }

        /// <summary>Most energy the character can have.</summary>
        public int LivePoints { get; set; } = START_ENERGY;

        /// <summary>Energy left, never more than the live points.</summary>
        public int Energy
        {
            get { return energy; }
            set { energy = value > LivePoints ? LivePoints : value; }
        }

        public bool IsAlive
        {
            get { return energy > 0; }
        }

        /// <summary>Puts the character in a place, still.</summary>
        /// <param name="place">Left upper corner.</param>
        /// <param name="side">Side the character looks at.</param>
        /// <param name="screenSize">Size of the screen.</param>
        /// <param name="size">Size of the character.</param>
        protected void Place(Vector2 place, SpriteEffects side, Vector2 screenSize, Vector2 size)
        {
            _position = new Position(screenSize, size);
            _position.Value = place;
            Velocity = Vector2.Zero;
            flip = side;
        }

        /// <summary>Moves the animation, and the character with it.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="states">States of the character.</param>
        protected void Animate(GameTime gameTime, ICharacterStates states)
        {
            sprite.UpdateFrame((float)gameTime.ElapsedGameTime.TotalSeconds, ref _position, ref flip, states);
        }
    }
}
