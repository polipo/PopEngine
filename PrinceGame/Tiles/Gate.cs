// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System;

namespace PrinceGame
{
    /// <summary>Gate moved by the plates, that closes by itself after a while.</summary>
    public class Gate : Tile
    {
        private const float OPEN_SECONDS = 8f;

        public int switchButton = 0;
        private float elapsedTimeOpen = 0;
        private float timeOpen;

        public Enumeration.StateTile State
        {
            get { return tileState.Value().state; }
        }

        /// <summary>Creates a gate.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="switchButton">Number of its button.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        /// <param name="timeOpen">Seconds before it closes, 0 to stay open.</param>
        public Gate(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, int switchButton, Enumeration.TileType nextTileType, float timeOpen) : base(room, tileType, GetDoorState(state), nextTileType)
        {
            this.switchButton = switchButton;
            this.timeOpen = timeOpen;
        }

        /// <summary>Closes the gate when its time ends.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Act(float elapsed)
        {
            elapsedTimeOpen += elapsed;
            if (timeOpen == 0 && State == Enumeration.StateTile.opened)
            {
                elapsedTimeOpen = 0;
                Play(tileState.Value());
            }
            else if (elapsedTimeOpen > timeOpen)
            {
                Close();
            }
        }

        /// <summary>Closes the gate slowly.</summary>
        public void Close()
        {
            elapsedTimeOpen = timeOpen;
            if (tileState.Value().state == Enumeration.StateTile.close)
            {
                return;
            }
            if (tileState.Value().state == Enumeration.StateTile.closed)
            {
                return;
            }

            if (tileState.Value().state == Enumeration.StateTile.open)
            {
                tileState.Add(Enumeration.StateTile.close, Enumeration.PriorityState.Normal, Enumeration.SequenceReverse.Reverse);
            }
            else
            {
                tileState.Add(Enumeration.StateTile.close);
            }

            Play(tileState.Value());
        }

        /// <summary>Lets the gate fall.</summary>
        public void CloseFast()
        {
            // A gate that starts open stays open only until a plate closes it
            timeOpen = Math.Min(timeOpen, OPEN_SECONDS);
            elapsedTimeOpen = timeOpen;
            if (tileState.Value().state == Enumeration.StateTile.close)
            {
                return;
            }
            if (tileState.Value().state == Enumeration.StateTile.closed)
            {
                return;
            }

            if (tileState.Value().state == Enumeration.StateTile.open)
            {
                tileState.Add(Enumeration.StateTile.closefast, Enumeration.PriorityState.Normal, Enumeration.SequenceReverse.Normal);
            }
            else
            {
                tileState.Add(Enumeration.StateTile.closefast);
            }

            Play(tileState.Value());
        }

        /// <summary>Opens the gate, or keeps it open.</summary>
        public void Open()
        {
            elapsedTimeOpen = 0;
            if (tileState.Value().state == Enumeration.StateTile.open)
            {
                return;
            }
            if (tileState.Value().state == Enumeration.StateTile.opened)
            {
                return;
            }
            if (tileState.Value().state == Enumeration.StateTile.closefast)
            {
                return;
            }
            if (tileState.Value().state == Enumeration.StateTile.close)
            {
                tileState.Add(Enumeration.StateTile.open, Enumeration.PriorityState.Normal, Enumeration.SequenceReverse.FixFrame);
            }
            else
            {
                tileState.Add(Enumeration.StateTile.open);
            }

            Play(tileState.Value());
        }
    }
}
