using System.Collections.Generic;
using System.Linq;

namespace GameEngine
{
    /// <summary>Current state of a thing and the one before.</summary>
    /// <typeparam name="T">Class of the states of the game.</typeparam>
    public abstract class StateQueue<T> where T : class, new()
    {
        private const int MAX_STATES = 2;

        private readonly Queue<T> states = new Queue<T>(MAX_STATES);

        /// <summary>Creates the queue with the starting state.</summary>
        protected StateQueue()
        {
            AddFirst();
        }

        /// <summary>Goes to a new state and forgets the oldest one.</summary>
        /// <param name="state">New state.</param>
        public void Add(T state)
        {
            if (states.Count == MAX_STATES)
            {
                states.Dequeue();
            }

            states.Enqueue(state);
        }

        /// <summary>Gets the current state.</summary>
        /// <returns>The last state added, a new one if there is none.</returns>
        public T Value()
        {
            AddFirst();
            return states.Last();
        }

        /// <summary>Gets the state before the current one.</summary>
        /// <returns>The state before, or the current one if it is the only one.</returns>
        public T Previous()
        {
            AddFirst();
            return states.First();
        }

        /// <summary>Forgets all the states.</summary>
        public void Clear()
        {
            states.Clear();
        }

        /// <summary>Adds the starting state if there is none.</summary>
        private void AddFirst()
        {
            if (states.Count == 0)
            {
                states.Enqueue(new T());
            }
        }
    }
}
