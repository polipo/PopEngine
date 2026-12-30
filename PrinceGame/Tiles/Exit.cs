// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

namespace PrinceGame
{
    /// <summary>Door at the end of a level.</summary>
    public class Exit : Tile
    {
        public int switchButton = 0;
        public bool IsOpen = false;

        public Enumeration.StateTile State
        {
            get { return tileState.Value().state; }
        }

        /// <summary>Creates the door.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="switchButton">Number of its button.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Exit(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, int switchButton, Enumeration.TileType nextTileType) : base(room, tileType, GetDoorState(state), nextTileType)
        {
            this.switchButton = switchButton;
        }

        /// <summary>Opens the door and shows the stairs behind it.</summary>
        public void Open()
        {
            if (IsOpen)
            {
                return;
            }

            IsOpen = true;
            ChangeState(State == Enumeration.StateTile.exit_close_left ? Enumeration.StateTile.exit_open_left : Enumeration.StateTile.exit_open_right);
        }
    }
}
