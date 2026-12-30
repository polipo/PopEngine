using System;

namespace PitfallII
{
    /// <summary>Starts the game.</summary>
    public static class Program
    {
        /// <summary>Runs the game until its window is closed.</summary>
        [STAThread]
        public static void Main()
        {
            using (Pitfall game = new Pitfall())
            {
                game.Run();
            }
        }
    }
}
