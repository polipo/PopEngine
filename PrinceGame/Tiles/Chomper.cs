namespace PrinceGame
{
    /// <summary>Blades that close on who goes through.</summary>
    public class Chomper : Trap
    {
        private const float OPEN_SECONDS = 2f;

        /// <summary>Creates the trap.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Chomper(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, state, nextTileType, OPEN_SECONDS)
        {
        }

        /// <summary>Closes the blades, and waits again before the next time.</summary>
        protected override void Close()
        {
            base.Close();
            elapsedTimeOpen = 0;
        }
    }
}
