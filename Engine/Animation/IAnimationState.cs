using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>State that chooses the sequence to play.</summary>
    public interface IAnimationState
    {
        /// <summary>Name of the state, equal to the name of its sequence.</summary>
        string StateName { get; }

        /// <summary>True for the characters: a new movement starts from the full time of its first frame.</summary>
        bool IsCharacter { get; }

        bool? Stoppable { get; }
        AnimationEnumeration.PriorityState Priority { get; }
        AnimationEnumeration.SequenceReverse Reverse { get; }
        Vector2 OffSet { get; }
    }
}
