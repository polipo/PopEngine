// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System;

namespace PrinceGame
{
    /// <summary>Gate moved by the plates, that closes by itself after a while.</summary>
    /// <remarks>Heights and speeds are those of the DOS version, for each frame of the animation.</remarks>
    public class Gate : Tile
    {
        private const int OPEN_HEIGHT = 188;

        // Above the open height the gate does not move: it is the time it stays open
        private const int WAIT_HEIGHT = 238;
        private const int OPEN_STEP = 4;
        private const int IMAGES = 13;

        // Part of the gate that hangs in the passage, compared with the height of the prince
        private const int HEIGHT_FACTOR = 4;
        private const int GATE_MARGIN = 6;
        private static readonly int[] FALL_STEPS = { 20, 40, 60, 80, 100, 120 };

        public int switchButton = 0;
        private int height;
        private int fallFrames;
        private bool isMoving;
        private float elapsedTime;

        public Enumeration.StateTile State
        {
            get { return tileState.Value().state; }
        }

        /// <summary>Height of the gate, from 0 when it is closed.</summary>
        public int Height
        {
            get { return height; }
        }

        /// <summary>Creates a gate.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="switchButton">Number of the button that moves it.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Gate(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, int switchButton, Enumeration.TileType nextTileType) : base(room, tileType, GetDoorState(state), nextTileType)
        {
            this.switchButton = switchButton;
            height = State == Enumeration.StateTile.opened ? OPEN_HEIGHT : 0;
        }

        /// <summary>Tells if a character can go under the gate.</summary>
        /// <param name="characterHeight">Height of the character, in lines of the DOS version.</param>
        /// <returns>True if the gate is high enough.</returns>
        public bool CanPass(int characterHeight)
        {
            return Math.Min(height, OPEN_HEIGHT) / HEIGHT_FACTOR + GATE_MARGIN >= characterHeight;
        }

        /// <summary>Opens the gate, or keeps it open.</summary>
        public void Open()
        {
            isMoving = true;
            if (height >= OPEN_HEIGHT)
            {
                height = WAIT_HEIGHT;
            }
            else
            {
                Show(Enumeration.StateTile.open);
            }
        }

        /// <summary>Lets the gate fall.</summary>
        public void CloseFast()
        {
            if (height == 0 || State == Enumeration.StateTile.closefast)
            {
                return;
            }

            height = Math.Min(height, OPEN_HEIGHT);
            fallFrames = 0;
            isMoving = true;
            Show(Enumeration.StateTile.closefast);
        }

        /// <summary>Moves the gate once for each frame of the animation.</summary>
        /// <param name="elapsed">Seconds since the last update.</param>
        protected override void Act(float elapsed)
        {
            elapsedTime += elapsed;
            while (elapsedTime >= AnimationSequence.frameRate)
            {
                elapsedTime -= AnimationSequence.frameRate;
                if (isMoving)
                {
                    Move();
                }
            }
        }

        /// <summary>Moves the gate by one step.</summary>
        private void Move()
        {
            switch (State)
            {
                case Enumeration.StateTile.open:
                    height += OPEN_STEP;
                    if (height >= OPEN_HEIGHT)
                    {
                        height = WAIT_HEIGHT;
                        Show(Enumeration.StateTile.opened);
                        return;
                    }

                    break;

                case Enumeration.StateTile.closefast:
                    height -= FALL_STEPS[Math.Min(fallFrames, FALL_STEPS.Length - 1)];
                    fallFrames++;
                    break;

                default:
                    height--;
                    if (height >= OPEN_HEIGHT)
                    {
                        return;
                    }

                    break;
            }

            if (height <= 0)
            {
                height = 0;
                isMoving = false;
                SequenceContent.PlaySound("DOOR GATE CLOSING FAST");
                Show(Enumeration.StateTile.closed);
            }
            else
            {
                Show(State == Enumeration.StateTile.opened ? Enumeration.StateTile.close : State);
            }
        }

        /// <summary>Shows the image of the gate at its height.</summary>
        /// <param name="state">State of the gate.</param>
        private void Show(Enumeration.StateTile state)
        {
            if (State != state)
            {
                ChangeState(state);
            }

            if (state != Enumeration.StateTile.opened && state != Enumeration.StateTile.closed)
            {
                // The images go from 1, open, to the last, closed
                int image = IMAGES - Math.Min(height, OPEN_HEIGHT) * (IMAGES - 1) / OPEN_HEIGHT;
                animation.GoToFrame(image.ToString());
                animation.CurrentFrame.PlaySound();
            }
        }
    }
}
