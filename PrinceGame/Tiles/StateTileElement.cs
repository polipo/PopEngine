using System;

namespace PrinceGame
{
    /// <summary>State of a tile or of an item.</summary>
    public class StateTileElement : StateElement
    {
        public Enumeration.StateTile state { get; set; }

        public override string StateName
        {
            get { return state.ToString(); }
        }

        /// <summary>Creates the normal state.</summary>
        public StateTileElement() : this(Enumeration.StateTile.normal)
        {
        }

        /// <summary>Creates a state.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="priority">Tells if it can stop the movement in progress.</param>
        /// <param name="reverse">Order of the frames.</param>
        public StateTileElement(Enumeration.StateTile state, Enumeration.PriorityState priority = Enumeration.PriorityState.Normal, Enumeration.SequenceReverse reverse = Enumeration.SequenceReverse.Normal)
        {
            this.state = state;
            Priority = priority;
            Reverse = reverse;
        }

        /// <summary>Reads a state written in a sequence.</summary>
        /// <param name="name">Name of the state.</param>
        /// <returns>The state.</returns>
        public static Enumeration.StateTile Parse(string name)
        {
            return Enum.Parse<Enumeration.StateTile>(name.ToLower());
        }
    }
}
