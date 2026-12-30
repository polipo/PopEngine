namespace PrinceGame
{
    /// <summary>Plate of the floor that goes down under a weight and moves the gates linked to its button.</summary>
    public abstract class Plate : Tile
    {
        private const float DOWN_SECONDS = 5 / 12f;

        private readonly Enumeration.StateTile upState;
        private readonly Enumeration.StateTile downState;
        protected readonly int switchButton;
        private float elapsedTime;

        /// <summary>Creates a plate.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="switchButton">Number of its button.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        /// <param name="upState">State of the plate without weight.</param>
        /// <param name="downState">State of the plate pressed.</param>
        protected Plate(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, int switchButton, Enumeration.TileType nextTileType, Enumeration.StateTile upState, Enumeration.StateTile downState) : base(room, tileType, state, nextTileType)
        {
            this.switchButton = switchButton;
            this.upState = upState;
            this.downState = downState;
        }

        /// <summary>Presses the plate, or keeps it down.</summary>
        public void Press()
        {
            elapsedTime = 0;
            if (tileState.Value().state != downState)
            {
                tileState.Value().state = downState;
                Play(tileState.Value());
            }

            MoveGates();
        }

        /// <summary>Lets the plate go up when nobody has been on it for a while.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Act(float elapsed)
        {
            elapsedTime += elapsed;
            if (elapsedTime > DOWN_SECONDS && tileState.Value().state == downState)
            {
                ChangeState(upState);
            }
        }

        /// <summary>Moves the gates linked to the button.</summary>
        protected abstract void MoveGates();
    }
}
