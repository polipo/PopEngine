// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

namespace PrinceGame
{
    /// <summary>Spikes that come out of the floor.</summary>
    public class Spikes : Trap
    {
        private const float OPEN_SECONDS = 20 / 12f;

        /// <summary>Creates the trap.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Spikes(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, state, nextTileType, OPEN_SECONDS)
        {
        }
    }
}
