using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>States of a thing, changed by the commands of its sequences.</summary>
    public interface IAnimationStates
    {
        /// <summary>Condition of the command If.</summary>
        bool IsTrue { get; }

        /// <summary>Goes to a new state.</summary>
        /// <param name="name">Name of the state.</param>
        void AddState(string name);
    }

    /// <summary>States of a character.</summary>
    public interface ICharacterStates : IAnimationStates
    {
        /// <summary>Goes to a new state that moves the character.</summary>
        /// <param name="name">Name of the state.</param>
        /// <param name="offSet">Distance added to every frame.</param>
        void AddState(string name, Vector2 offSet);

        /// <summary>Stores the name of the frame shown.</summary>
        /// <param name="name">Name of the frame, null if it has none.</param>
        void SetFrameName(string name);

        /// <summary>Asks to remove the character.</summary>
        void Delete();
    }
}
