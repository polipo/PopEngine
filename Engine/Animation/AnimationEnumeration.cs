namespace GameEngine
{
    /// <summary>Values used by the sequences of every game; a game can inherit them to add its own.</summary>
    public abstract class AnimationEnumeration
    {
        public enum PriorityState
        {
            Normal,
            Force
        }

        public enum SequenceReverse
        {
            Normal,
            Reverse,
            //reverse all and reset frame to 0
            FixFrame
            //don't reset frame counter
        }

        public enum TileCollision
        {
            /// <summary>
            /// A passable tile is one which does not hinder player motion at all, like a space
            /// </summary>
            Passable = 0,

            /// <summary>
            /// An impassable tile is one which does not allow the player to move through
            /// it at all. It is completely solid, like a wall block
            /// </summary>
            Impassable = 1,

            /// <summary>
            /// Standard floor
            /// </summary>
            Platform = 2
        }
    }
}
