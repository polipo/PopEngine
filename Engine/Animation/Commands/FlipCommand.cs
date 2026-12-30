using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Turns the thing to the other side.</summary>
    public class FlipCommand : SequenceCommand
    {
        /// <summary>Changes the side.</summary>
        /// <param name="animation">Animation that reached the command.</param>
        /// <param name="flip">Side the thing looks at.</param>
        /// <param name="states">States of the thing.</param>
        public override void Run(ref AnimationSequence animation, ref SpriteEffects flip, IAnimationStates states)
        {
            flip = flip == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        }
    }
}
