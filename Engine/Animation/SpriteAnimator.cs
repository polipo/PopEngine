using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Plays the sequences of a hero, an enemy or an object, read from its sequence file.</summary>
    /// <remarks>The offsets of the frames are not used: the game moves the thing by itself.</remarks>
    public class SpriteAnimator : IAnimationState, IAnimationStates
    {
        private const string FOLDER = "Content/Sequences/";
        private const string SUFFIX = "_sequence.xml";

        private readonly string file;
        private readonly List<Sequence> sequences;
        private AnimationSequence animation;
        private Position position = new Position(Vector2.Zero, Vector2.Zero);
        private SpriteEffects flip;

        public string StateName { get; private set; }
        public bool IsTrue { get; set; }

        public bool IsCharacter
        {
            get { return true; }
        }

        public bool? Stoppable
        {
            get { return null; }
        }

        public AnimationEnumeration.PriorityState Priority
        {
            get { return AnimationEnumeration.PriorityState.Force; }
        }

        public AnimationEnumeration.SequenceReverse Reverse
        {
            get { return AnimationEnumeration.SequenceReverse.Normal; }
        }

        public Vector2 OffSet
        {
            get { return Vector2.Zero; }
        }

        /// <summary>Frame to draw.</summary>
        public Frame Frame
        {
            get { return animation.CurrentFrame; }
        }

        /// <summary>Reads a sequence file and starts a sequence.</summary>
        /// <param name="name">Name of the file, without its suffix.</param>
        /// <param name="state">Name of the first sequence.</param>
        /// <exception cref="InvalidDataException">If an image is missing or a command is wrong.</exception>
        public SpriteAnimator(string name, string state)
        {
            file = name + SUFFIX;
            sequences = SequenceFile.Load(FOLDER + file);

            // Without graphics the game can still be played, for example by a test
            if (SequenceContent.Resources != null)
            {
                foreach (Sequence sequence in sequences)
                {
                    Frame missing = sequence.frames.Find(frame => frame.IsCommand == false && frame.texture == null);
                    if (missing != null)
                    {
                        throw new InvalidDataException(file + ": image '" + missing.value + "' of " + sequence.name + " not found");
                    }
                }
            }

            Play(state);
        }

        /// <summary>Starts a sequence, if it is not already playing.</summary>
        /// <param name="state">Name of the sequence.</param>
        /// <exception cref="InvalidDataException">If the file has no such sequence.</exception>
        public void Play(string state)
        {
            if (state == StateName)
            {
                return;
            }

            if (sequences.Any(sequence => sequence.name == state) == false)
            {
                throw new InvalidDataException(file + " has no sequence " + state);
            }

            StateName = state;
            animation.PlayAnimation(sequences, this);
        }

        /// <summary>Moves the animation forward.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        public void Update(float elapsed)
        {
            animation.UpdateFrame(elapsed, ref position, ref flip, this);
        }

        /// <summary>Stores the state reached by a command of the sequence.</summary>
        /// <param name="name">Name of the state.</param>
        public void AddState(string name)
        {
            StateName = name;
        }
    }
}
