using System;
using Microsoft.Xna.Framework;

namespace PrinceGame
{
    public abstract class StateElement : IAnimationState
    {
        private Enumeration.PriorityState _priorityState;
        private System.Nullable<bool> _stoppable;
        private Enumeration.SequenceReverse _reverse;
        private Vector2 _offset;
        private bool _ifTrue = false;

        private string _name = string.Empty;
        public string Name
        {
            get { return _name; }
            set
            {
                if (value == null)
                {
                    _name = string.Empty;
                }
                else
                {
                    _name = value;
                }
            }
        }

        public bool IfTrue
        {
            get { return _ifTrue; }
            set { _ifTrue = value; }
        }

        public Vector2 OffSet
        {
            get { return _offset; }
            set { _offset = value; }
        }

        public Enumeration.SequenceReverse Reverse
        {
            get { return _reverse; }
            set { _reverse = value; }
        }

        public System.Nullable<bool> Stoppable
        {
            get { return _stoppable; }
            set { _stoppable = value; }
        }

        /// <summary>Name of the sequence to play.</summary>
        public abstract string StateName { get; }

        /// <summary>True for the characters.</summary>
        public virtual bool IsCharacter
        {
            get { return false; }
        }

        public Enumeration.PriorityState Priority
        {
            get { return _priorityState; }
            set { _priorityState = value; }
        }

        public StateElement()
        {
            _priorityState = Enumeration.PriorityState.Normal;
            _reverse = Enumeration.SequenceReverse.Normal;
            _offset = Vector2.Zero;
        }
    }
}
