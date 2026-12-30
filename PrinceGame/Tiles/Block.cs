// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

namespace PrinceGame
{
    /// <summary>Solid wall.</summary>
    public class Block : Tile
    {
        //seed 8x8
        public static int[,] seed_graystone = new int[,] { { 2, 5, 14, 17, 56, 32, 35, 50 }, { 0, 0, 0, 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0, 0, 0, 0 } };
        public static int[,] seed_left_top = new int[,] { { 37, 0, 0, 0, 0, 0, 0, 0 }, { 9, 10, 0, 0, 0, 0, 0, 0 }, { 16, 0, 0, 0, 0, 0, 0, 0 } };

        /// <summary>Creates the wall.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Block(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, state, nextTileType)
        {
        }
    }
}
