using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Command of a sequence, run when the animation reaches it.</summary>
    /// <remarks>A new command needs its class and its name in the two lists of CommandList and IfCommand.</remarks>
    public abstract class SequenceCommand
    {
        /// <summary>Runs the command.</summary>
        /// <param name="animation">Animation that reached the command.</param>
        /// <param name="flip">Side the thing looks at.</param>
        /// <param name="states">States of the thing.</param>
        public abstract void Run(ref AnimationSequence animation, ref SpriteEffects flip, IAnimationStates states);

        /// <summary>Looks for a name that does not exist.</summary>
        /// <param name="sequence">Sequence that holds the command.</param>
        /// <param name="sequences">All the sequences of the file.</param>
        /// <returns>The description of the error, null if the command is right.</returns>
        public virtual string FindError(Sequence sequence, List<Sequence> sequences)
        {
            return null;
        }
    }
}
