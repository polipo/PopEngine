namespace PrinceGame
{
    /// <summary>Blades that close again and again while the prince is on their row.</summary>
    public class Chomper : Tile
    {
        private const string CLOSED_IMAGE = "ChomperA_BITE_3";

        // Frames of the animation between two bites, and distance between the blades of a row
        private const int CYCLE_FRAMES = 15;
        private const int NEXT_FRAMES = 3;
        private const int MIN_FRAMES = 6;
        private const int RESTART_FRAMES = 10;

        private bool isWorking;
        private float frames;

        /// <summary>True while the blades cut who is between them.</summary>
        public bool IsBiting
        {
            get { return tileState.Value().state == Enumeration.StateTile.close && animation.CurrentFrame.value == CLOSED_IMAGE; }
        }

        /// <summary>Creates the trap.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Chomper(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, state, nextTileType)
        {
        }

        /// <summary>Closes the blades each time their cycle ends.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Act(float elapsed)
        {
            Player player = room.maze.player;
            if (player.SpriteRoom != room || player.GetRow() != (int)Coordinates.Y || player.IsAlive == false)
            {
                isWorking = false;
                return;
            }

            if (isWorking == false)
            {
                isWorking = true;
                frames = GetFirstFrame();
            }

            frames += elapsed / AnimationSequence.frameRate;
            if (frames >= CYCLE_FRAMES)
            {
                frames -= CYCLE_FRAMES;
                ChangeState(Enumeration.StateTile.close);
                SequenceContent.PlaySound("CHOPPER");
            }
        }

        /// <summary>Gets the frame where the cycle starts, so that the blades of a row do not close together.</summary>
        /// <returns>The frame.</returns>
        private int GetFirstFrame()
        {
            int first = CYCLE_FRAMES;
            for (int column = 0; column < (int)Coordinates.X; column++)
            {
                if (room.GetType(column, (int)Coordinates.Y) == Enumeration.TileType.chomper)
                {
                    first -= NEXT_FRAMES;
                    first += first < MIN_FRAMES ? RESTART_FRAMES : 0;
                }
            }

            return first;
        }
    }
}
