
namespace GameEngine
{
    /// <summary>What the player, or the mind of an enemy, asks a character to do.</summary>
    public struct PlatformInput
    {
        /// <summary>-1 to go left, 1 to go right, 0 to stop.</summary>
        public int Horizontal { get; set; }

        /// <summary>-1 to go up, 1 to go down, 0 to stop.</summary>
        public int Vertical { get; set; }

        /// <summary>True only when the jump key has just been pressed.</summary>
        public bool Jump { get; set; }

        /// <summary>True only when the attack key has just been pressed.</summary>
        public bool Attack { get; set; }
    }
}
