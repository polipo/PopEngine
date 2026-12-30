using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Thing of a room animated by a sequence file, such as a trap or an item.</summary>
    public abstract class AnimatedObject
    {
        private readonly List<Sequence> sequences;
        private SpriteEffects flip = SpriteEffects.None;
        protected Position _position;
        public AnimationSequence animation;

        /// <summary>Loads the sequences of the thing.</summary>
        /// <param name="path">Path of the sequence file, from the folder of the game.</param>
        protected AnimatedObject(string path)
        {
            sequences = SequenceFile.Load(path);
        }

        public Position Position
        {
            get { return _position; }
            set { _position = value; }
        }

        /// <summary>First image of the starting state.</summary>
        public Texture2D Texture { get; private set; }

        /// <summary>Shows the thing in its starting state.</summary>
        /// <param name="state">Starting state.</param>
        /// <returns>The sequence of the state, null if the file does not have it.</returns>
        protected Sequence Start(IAnimationState state)
        {
            Sequence first = sequences.Find(sequence => sequence.name == state.StateName.ToUpper());
            if (first != null)
            {
                Texture = first.frames[0].texture;
            }

            Play(state);
            return first;
        }

        /// <summary>Starts the sequence of a state.</summary>
        /// <param name="state">State to show.</param>
        protected void Play(IAnimationState state)
        {
            animation.PlayAnimation(sequences, state);
        }

        /// <summary>Moves the animation, and the thing with it.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="states">States of the thing.</param>
        protected void Animate(GameTime gameTime, IAnimationStates states)
        {
            animation.UpdateFrame((float)gameTime.ElapsedGameTime.TotalSeconds, ref _position, ref flip, states);
        }
    }
}
