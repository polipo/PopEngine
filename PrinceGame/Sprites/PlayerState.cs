using Microsoft.Xna.Framework;

namespace PrinceGame
{
    /// <summary>States of a character.</summary>
    public class PlayerState : StateQueue<StatePlayerElement>, ICharacterStates
    {
        /// <summary>Goes to a new state.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="priority">Tells if it can stop the movement in progress.</param>
        /// <param name="stoppable">Tells if another movement can stop it, null to use the values of its frames.</param>
        /// <param name="reverse">Order of the frames.</param>
        /// <param name="offSet">Distance added to every frame.</param>
        public void Add(Enumeration.State state, Enumeration.PriorityState priority = Enumeration.PriorityState.Normal, bool? stoppable = null, Enumeration.SequenceReverse reverse = Enumeration.SequenceReverse.Normal, Vector2 offSet = default)
        {
            Add(new StatePlayerElement(state, priority, stoppable, reverse, offSet));
        }

        /// <summary>Goes to a new state with the condition of its commands.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="ifTrue">Condition of the command If.</param>
        public void Add(Enumeration.State state, bool ifTrue)
        {
            Add(new StatePlayerElement(state) { IfTrue = ifTrue });
        }

        /// <summary>Goes to a new state that moves the character.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="priority">Tells if it can stop the movement in progress.</param>
        /// <param name="offSet">Distance added to every frame.</param>
        public void Add(Enumeration.State state, Enumeration.PriorityState priority, Vector2 offSet)
        {
            Add(new StatePlayerElement(state, priority, offSet: offSet));
        }

        /// <summary>Condition of the current state.</summary>
        public bool IsTrue
        {
            get { return Value().IfTrue; }
        }

        /// <summary>Goes to the state written in a sequence.</summary>
        /// <param name="name">Name of the state.</param>
        public void AddState(string name)
        {
            Add(StatePlayerElement.Parse(name));
        }

        /// <summary>Goes to the state written in a sequence, with a distance.</summary>
        /// <param name="name">Name of the state.</param>
        /// <param name="offSet">Distance added to every frame.</param>
        public void AddState(string name, Vector2 offSet)
        {
            Add(StatePlayerElement.Parse(name), Enumeration.PriorityState.Normal, offSet);
        }

        /// <summary>Stores the name of the frame shown.</summary>
        /// <param name="name">Name of the frame, null if it has none.</param>
        public void SetFrameName(string name)
        {
            Value().Name = name;
        }

        /// <summary>Asks to remove the character.</summary>
        public void Delete()
        {
            Add(Enumeration.State.delete, Enumeration.PriorityState.Force);
        }
    }
}
