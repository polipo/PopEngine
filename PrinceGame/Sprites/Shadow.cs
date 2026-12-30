// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Shadow of the prince: it follows the events of the levels, and fights only in the tower.</summary>
    public class Shadow : Enemy
    {
        private const string SEQUENCES = "KID";
        private const int SKILL = 3;

        // Frames of the run where the shadow can stop
        private const string FIRST_STOP_FRAME = "RUNCYC1";
        private const string SECOND_STOP_FRAME = "RUNCYC5";

        /// <summary>True if the shadow fights the prince.</summary>
        public bool IsFighter { get; set; }

        public override bool IsEnergyShown
        {
            get { return IsFighter; }
        }

        protected override bool CanFall
        {
            get { return false; }
        }

        protected override Enumeration.State DrawState
        {
            get { return Enumeration.State.engarde; }
        }

        /// <summary>True if the shadow stands still, without the sword in its hand.</summary>
        public bool IsStanding
        {
            get { return spriteState.Value().state == Enumeration.State.stand; }
        }

        /// <summary>Puts the shadow in a room.</summary>
        /// <param name="room">Room of the shadow.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the shadow looks at.</param>
        public Shadow(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect) : base(room, position, graphicsDevice, spriteEffect, SEQUENCES, SKILL)
        {
            // A copy of its own: the prince uses the loaded sequences
            spriteSequence = SequenceFile.LoadCopy(GetSequencePath(SEQUENCES));
            room.maze.Painter.PaintShadow(spriteSequence);

            LivePoints = room.maze.player.LivePoints;
            Energy = LivePoints;
            Play(Enumeration.State.stand);
        }

        /// <summary>Goes on with the movement of the prince.</summary>
        /// <param name="player">The prince.</param>
        public void CopyMovement(Player player)
        {
            sprite = player.sprite;
            sprite.lsequence = spriteSequence;
            sprite.sequence = player.sprite.sequence.CloneFrames();
            Maze.Painter.PaintShadow(new List<Sequence> { sprite.sequence });
            spriteState.Add(player.spriteState.Value().state);
        }

        /// <summary>Starts a movement if the shadow stands still.</summary>
        /// <param name="state">Movement to start.</param>
        /// <returns>True if the movement starts.</returns>
        public bool Move(Enumeration.State state)
        {
            if (IsStanding == false)
            {
                return false;
            }

            if (state == Enumeration.State.turn)
            {
                TurnAround();
            }

            Play(state);
            return true;
        }

        /// <summary>Stops running, as soon as the step allows it.</summary>
        public void StopRunning()
        {
            if (FrameName == FIRST_STOP_FRAME || FrameName == SECOND_STOP_FRAME)
            {
                Play(Enumeration.State.runstop);
            }
        }

        /// <summary>Falls from above to the first row of the room.</summary>
        public void FallIn()
        {
            Play(Enumeration.State.freefall);
        }

        /// <summary>Gets what the shadow sees of the prince.</summary>
        /// <param name="player">The prince.</param>
        /// <returns>What it sees, nothing if it does not fight.</returns>
        public override Sight GetSight(Player player)
        {
            return IsFighter ? base.GetSight(player) : Sight.none;
        }

        /// <summary>Decides what to do in this frame: the shadow does not fight a prince without the sword in his hand.</summary>
        /// <param name="player">The prince.</param>
        protected override void Think(Player player)
        {
            if (IsFighter == false)
            {
                return;
            }

            if (spriteState.Value().state == Enumeration.State.freefall)
            {
                Land();
            }
            else if (spriteState.Value().state == Enumeration.State.crouch)
            {
                Play(Enumeration.State.standup);
            }
            else if (player.IsArmed)
            {
                base.Think(player);
            }
            else if (IsArmed && FrameName == READY_FRAME)
            {
                Play(Enumeration.State.fastsheathe);
            }
        }

        /// <summary>Ends the fall when the shadow reaches the floor.</summary>
        private void Land()
        {
            float ground = RoomNew.GetSpritePosition(0, 0).Y;
            if (Position.Y >= ground)
            {
                Position.Y = ground;
                Play(Enumeration.State.softland);
            }
        }
    }
}
