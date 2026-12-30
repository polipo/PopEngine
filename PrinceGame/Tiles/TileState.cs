namespace PrinceGame
{
    /// <summary>States of a tile or of an item.</summary>
    public class TileState : StateQueue<StateTileElement>, IAnimationStates
    {
        /// <summary>Goes to a new state.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="priority">Tells if it can stop the movement in progress.</param>
        /// <param name="reverse">Order of the frames.</param>
        public void Add(Enumeration.StateTile state, Enumeration.PriorityState priority = Enumeration.PriorityState.Normal, Enumeration.SequenceReverse reverse = Enumeration.SequenceReverse.Normal)
        {
            Add(new StateTileElement(state, priority, reverse));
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
            Add(StateTileElement.Parse(name));
        }
    }
}
