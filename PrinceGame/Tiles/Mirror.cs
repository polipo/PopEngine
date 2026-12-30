// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

namespace PrinceGame
{
    /// <summary>Mirror of the level of the shadow.</summary>
    public class Mirror : Tile
    {
        public Enumeration.StateTile State
        {
            get { return tileState.Value().state; }
        }

        /// <summary>Creates the mirror.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Mirror(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, GetDoorState(state), nextTileType)
        {
        }

        /// <summary>Opens the mirror; the image does not change.</summary>
        public void Open()
        {
            if (State == Enumeration.StateTile.open || State == Enumeration.StateTile.opened)
            {
                return;
            }

            tileState.Add(Enumeration.StateTile.open, Enumeration.PriorityState.Normal, State == Enumeration.StateTile.close ? Enumeration.SequenceReverse.FixFrame : Enumeration.SequenceReverse.Normal);
        }
    }
}
