using System;
using Microsoft.Xna.Framework;

namespace PrinceGame
{
    /// <summary>State of a character.</summary>
    public class StatePlayerElement : StateElement
    {
        public Enumeration.State state { get; set; }

        public override string StateName
        {
            get { return state.ToString(); }
        }

        public override bool IsCharacter
        {
            get { return true; }
        }

        /// <summary>Creates the state of a character that does nothing.</summary>
        public StatePlayerElement() : this(Enumeration.State.none)
        {
        }

        /// <summary>Creates a state.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="priority">Tells if it can stop the movement in progress.</param>
        /// <param name="stoppable">Tells if another movement can stop it, null to use the values of its frames.</param>
        /// <param name="reverse">Order of the frames.</param>
        /// <param name="offSet">Distance added to every frame.</param>
        public StatePlayerElement(Enumeration.State state, Enumeration.PriorityState priority = Enumeration.PriorityState.Normal, bool? stoppable = null, Enumeration.SequenceReverse reverse = Enumeration.SequenceReverse.Normal, Vector2 offSet = default)
        {
            this.state = state;
            Priority = priority;
            Stoppable = stoppable;
            Reverse = reverse;
            OffSet = offSet;
        }

        /// <summary>Reads a state written in a sequence.</summary>
        /// <param name="name">Name of the state.</param>
        /// <returns>The state.</returns>
        public static Enumeration.State Parse(string name)
        {
            return Enum.Parse<Enumeration.State>(name.ToLower());
        }
    }
}
