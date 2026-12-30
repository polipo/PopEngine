// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Character that fights with the sword, with the rules of the DOS version.</summary>
    /// <remarks>The names of the frames tell what the character is doing: they are written in the sequence files.</remarks>
    public abstract class Swordsman : Sprite
    {
        // Distances in units of the DOS version, where a tile is 14 units wide
        private const int SWORD_RANGE = 29;
        private const int ARMED_DISTANCE = 12;
        private const int UNARMED_DISTANCE = 8;
        private const int FACING_DISTANCE = 13;
        protected const int BEHIND_DISTANCE = -4;

        protected const string READY_FRAME = "READY";
        protected const string WALK_FRAME = "WALK";
        protected const string WINDUP_FRAME = "WINDUP";
        protected const string FIRST_STRIKE_FRAME = "STRIKE_1";
        protected const string SECOND_STRIKE_FRAME = "STRIKE_2";
        protected const string THRUST_FRAME = "THRUST";
        protected const string STRIKE_FRAME = "STRIKE";
        protected const string RECOVER_FRAME = "RECOVER";
        protected const string GUARD_UP_FRAME = "GUARDUP";
        protected const string PARRY_FRAME = "PARRY";
        protected const string RIPOSTE_FRAME = "RIPOSTE";
        protected const string BLOCKED_FRAME = "BLOCKED";

        // Sides of the body, from the left of the image
        protected const int BODY_LEFT = Tile.PERSPECTIVE + PLAYER_L_PENETRATION;
        protected const int BODY_RIGHT = SPRITE_SIZE_X - Tile.PERSPECTIVE - PLAYER_R_PENETRATION;

        /// <summary>True while the character holds the sword.</summary>
        public bool IsArmed
        {
            get
            {
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.engarde:
                    case Enumeration.State.guardengarde:
                    case Enumeration.State.ready:
                    case Enumeration.State.advance:
                    case Enumeration.State.retreat:
                    case Enumeration.State.strike:
                    case Enumeration.State.readyblock:
                    case Enumeration.State.strikeblock:
                    case Enumeration.State.blocktostrike:
                    case Enumeration.State.blockedstrike:
                    case Enumeration.State.stabbed:
                        return true;
                    default:
                        return false;
                }
            }
        }

        /// <summary>Name of the frame shown, empty if it has none.</summary>
        public string FrameName
        {
            get { return sprite.CurrentFrame.name != null ? sprite.CurrentFrame.name : string.Empty; }
        }

        /// <summary>Loads the sequences of the character.</summary>
        /// <param name="room">Room of the character.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="name">Name of the sequence file, without its suffix.</param>
        protected Swordsman(RoomNew room, GraphicsDevice graphicsDevice, string name) : base(room, graphicsDevice, name)
        {
        }

        /// <summary>Loses energy for a sword; without a sword in the hand it is death.</summary>
        public virtual void TakeHit()
        {
            Energy = IsArmed ? Energy - 1 : 0;
            ShowHit();
        }

        /// <summary>Shows the blood and the movement of who has been hit.</summary>
        protected void ShowHit()
        {
            Splash(this is Player, null);
            Play(IsAlive ? Enumeration.State.stabbed : Enumeration.State.dropdead);
        }

        /// <summary>Starts a movement at once; the frames then tell what can follow.</summary>
        /// <param name="state">Movement to start.</param>
        protected void Play(Enumeration.State state)
        {
            spriteState.Add(state, Enumeration.PriorityState.Force);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
            spriteState.Value().Priority = Enumeration.PriorityState.Normal;
        }

        /// <summary>Turns to the other side.</summary>
        protected void TurnAround()
        {
            flip = flip == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        }

        /// <summary>Turns with the sword in the hand, towards who is behind.</summary>
        protected void TurnWithSword()
        {
            TurnAround();
            Play(Enumeration.State.retreat);
        }

        /// <summary>Gets the distance from another character, in units of the DOS version.</summary>
        /// <param name="other">Other character, on the same row.</param>
        /// <returns>The distance, negative if the other is behind.</returns>
        public int GetDistance(Sprite other)
        {
            int distance = (int)Math.Round((other.BasePoint - BasePoint) / DOS_UNIT) * GetDirection();
            return distance >= 0 && other.flip != flip ? distance + FACING_DISTANCE : distance;
        }

        /// <summary>Strikes, if the frame shown allows it.</summary>
        /// <returns>True if the strike starts.</returns>
        protected bool StrikeSword()
        {
            switch (FrameName)
            {
                case READY_FRAME:
                case WALK_FRAME:
                case RECOVER_FRAME:
                    Play(Enumeration.State.strike);
                    return true;
                case PARRY_FRAME:
                    Play(Enumeration.State.blocktostrike);
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Goes one step ahead with the sword, if the frame shown allows it.</summary>
        /// <returns>True if the step starts.</returns>
        protected bool AdvanceSword()
        {
            if (FrameName != READY_FRAME)
            {
                return false;
            }

            Play(Enumeration.State.advance);
            return true;
        }

        /// <summary>Goes one step back with the sword, if the frame shown allows it.</summary>
        /// <returns>True if the step starts.</returns>
        protected bool RetreatSword()
        {
            if (FrameName != READY_FRAME)
            {
                return false;
            }

            Play(Enumeration.State.retreat);
            return true;
        }

        /// <summary>Strikes the opponent when the sword is out, unless he parries.</summary>
        /// <param name="opponent">Opponent in the same room.</param>
        protected void CheckStrike(Swordsman opponent)
        {
            // The name of the state is given only when the frame starts, so a strike hits once
            string frame = spriteState.Value().Name;
            if ((frame != THRUST_FRAME && frame != STRIKE_FRAME) || opponent.IsAlive == false || opponent.GetRow() != GetRow())
            {
                return;
            }

            int distance = GetDistance(opponent);
            if (distance >= 0 && distance < SWORD_RANGE && opponent.FrameName == PARRY_FRAME)
            {
                Play(Enumeration.State.blockedstrike);
                OnParried();
            }
            else if (frame == STRIKE_FRAME && distance >= (opponent.IsArmed ? ARMED_DISTANCE : UNARMED_DISTANCE) && distance < SWORD_RANGE)
            {
                opponent.TakeHit();
            }
        }

        /// <summary>Called when the opponent parries the strike.</summary>
        protected virtual void OnParried()
        {
        }

        /// <summary>Stops the steps of a fight at the walls.</summary>
        /// <param name="previousX">Horizontal position before the step.</param>
        protected void KeepOutOfWalls(float previousX)
        {
            if (IsArmed && (IsWall(Position.X + BODY_LEFT) || IsWall(Position.X + BODY_RIGHT)))
            {
                Position.X = previousX;
            }
        }

        /// <summary>Tells if a point of the row of the character is inside a wall.</summary>
        /// <param name="x">Horizontal position in the room.</param>
        /// <returns>True for a block, a mirror or a gate too low.</returns>
        private bool IsWall(float x)
        {
            Tile tile = SpriteRoom.GetTile((int)Math.Floor(x / Tile.WIDTH), GetRow());
            return tile.Type == Enumeration.TileType.block || tile.Type == Enumeration.TileType.mirror || (tile is Gate gate && gate.CanPass(STANDING_HEIGHT) == false);
        }
    }
}
