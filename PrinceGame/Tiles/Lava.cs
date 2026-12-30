namespace PrinceGame
{
    /// <summary>Lava that comes out of the floor.</summary>
    public class Lava : Trap
    {
        private const float OPEN_SECONDS = 6f;

        /// <summary>Creates the trap.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Lava(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, state, nextTileType, OPEN_SECONDS)
        {
        }
    }
}
