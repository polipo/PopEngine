// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

namespace PrinceGame
{
    /// <summary>Plate that closes the gates.</summary>
    public class ClosePlate : Plate
    {
        /// <summary>Creates the plate.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="switchButton">Number of its button.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public ClosePlate(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, int switchButton, Enumeration.TileType nextTileType) : base(room, tileType, state, switchButton, nextTileType, Enumeration.StateTile.closeplate, Enumeration.StateTile.dcloseplate)
        {
        }

        /// <summary>Closes the gates linked to the button.</summary>
        protected override void MoveGates()
        {
            room.maze.CloseTargets(switchButton);
        }
    }
}
