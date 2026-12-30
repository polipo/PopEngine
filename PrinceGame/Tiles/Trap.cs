namespace PrinceGame
{
    /// <summary>Trap that opens when someone comes near and closes after a while.</summary>
    public abstract class Trap : Tile
    {
        private readonly float openSeconds;
        protected float elapsedTimeOpen;

        /// <summary>Creates a trap.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        /// <param name="openSeconds">Seconds before it closes.</param>
        protected Trap(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType, float openSeconds) : base(room, tileType, state, nextTileType)
        {
            this.openSeconds = openSeconds;
        }

        /// <summary>Opens the trap, or keeps it open.</summary>
        public void Open()
        {
            elapsedTimeOpen = 0;
            if (tileState.Value().state != Enumeration.StateTile.open && tileState.Value().state != Enumeration.StateTile.opened)
            {
                ChangeState(Enumeration.StateTile.open);
            }
        }

        /// <summary>Closes the trap when its time ends.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Act(float elapsed)
        {
            elapsedTimeOpen += elapsed;
            if (elapsedTimeOpen > openSeconds)
            {
                Close();
            }
        }

        /// <summary>Closes the trap.</summary>
        protected virtual void Close()
        {
            elapsedTimeOpen = openSeconds;
            if (tileState.Value().state != Enumeration.StateTile.close)
            {
                ChangeState(Enumeration.StateTile.close);
            }
        }
    }
}
