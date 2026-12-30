using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Asks to remove a character.</summary>
    public class DeleteCommand : SequenceCommand
    {
        /// <summary>Asks to remove the character; tiles and items ignore it.</summary>
        /// <param name="animation">Animation that reached the command.</param>
        /// <param name="flip">Side the thing looks at.</param>
        /// <param name="states">States of the thing.</param>
        public override void Run(ref AnimationSequence animation, ref SpriteEffects flip, IAnimationStates states)
        {
            ICharacterStates character = states as ICharacterStates;
            if (character != null)
            {
                character.Delete();
            }
        }
    }
}
