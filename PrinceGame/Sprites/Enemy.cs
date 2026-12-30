using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>What an enemy sees of the prince.</summary>
    public enum Sight
    {
        /// <summary>The prince is hidden or on another row.</summary>
        none,

        /// <summary>The prince is seen, but he cannot be reached.</summary>
        blocked,

        /// <summary>Nothing stands between the two.</summary>
        clear
    }

    /// <summary>Enemy that fights the prince with the sword, as the guards of the DOS version do.</summary>
    /// <remarks>The enemy decides once for each frame of the animation. The chances are out of 255.</remarks>
    public abstract class Enemy : Swordsman
    {
        private const int CHANCES = 255;
        private const int ENERGY_FALL_ROWS = 2;
        private const int FALL_ACCELERATION = 3;
        private const int MAX_FALL_SPEED = 33;
        private const int FALL_FACTOR = 2;

        // Distances in units of the DOS version, where a tile is 14 units wide
        private const int HEARING_DISTANCE = -8;
        private const int CLOSE_DISTANCE = 12;
        private const int TOO_CLOSE_DISTANCE = 10;
        private const int STRIKE_DISTANCE = 29;
        private const int PARRY_DISTANCE = 32;
        private const int FIGHT_DISTANCE = 35;
        private const int RUNNER_DISTANCE = 40;
        private const int JUMPER_DISTANCE = 50;
        private const int BLOCKED_FRAMES = 4;

        // Places near the sides of the room, in pixels
        private const int FOLLOW_LEFT = 151;
        private const int FOLLOW_RIGHT = 489;

        // Tables of the DOS version: one value for each skill
        private static readonly int[] STRIKE_CHANCE = { 75, 100, 75, 75, 75, 50, 100, 220, 0, 60, 40, 60 };
        private static readonly int[] RIPOSTE_CHANCE = { 0, 0, 0, 5, 5, 175, 20, 10, 0, 255, 255, 150 };
        private static readonly int[] PARRY_CHANCE = { 0, 150, 150, 200, 200, 255, 200, 250, 0, 255, 255, 255 };
        private static readonly int[] SECOND_PARRY_CHANCE = { 0, 75, 75, 100, 100, 145, 100, 250, 0, 145, 255, 175 };
        private static readonly int[] ADVANCE_CHANCE = { 255, 200, 200, 200, 255, 255, 200, 0, 0, 255, 100, 100 };
        private static readonly int[] REST_FRAMES = { 20, 20, 20, 20, 10, 10, 10, 10, 0, 10, 0, 0 };
        private static readonly int[] EXTRA_ENERGY = { 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0 };

        // One value for each level, from 0
        private static readonly int[] LEVEL_ENERGY = { 4, 3, 3, 3, 3, 4, 5, 4, 4, 5, 5, 5, 4, 6, 1, 1 };

        private static readonly Random random = new Random();

        private int restFrames;
        private int blockedFrames;
        private int fallSpeed;
        private float fallStart;
        private float elapsedTime;

        /// <summary>Skill of the enemy, from 0 to 11.</summary>
        public int Skill { get; protected set; }

        /// <summary>True if the status line shows the energy of the enemy.</summary>
        public virtual bool IsEnergyShown
        {
            get { return true; }
        }

        /// <summary>True if the enemy falls where there is no floor.</summary>
        protected virtual bool CanFall
        {
            get { return true; }
        }

        /// <summary>True if the sword takes energy from the enemy.</summary>
        protected virtual bool IsMortal
        {
            get { return true; }
        }

        /// <summary>Movement that takes out the sword.</summary>
        protected virtual Enumeration.State DrawState
        {
            get { return Enumeration.State.guardengarde; }
        }

        /// <summary>Puts an enemy in a room.</summary>
        /// <param name="room">Room of the enemy.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the enemy looks at.</param>
        /// <param name="name">Name of the sequence file, without its suffix.</param>
        /// <param name="skill">Skill of the enemy, from 0 to 11.</param>
        protected Enemy(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect, string name, int skill) : base(room, graphicsDevice, name)
        {
            Skill = skill;
            LivePoints = LEVEL_ENERGY[room.maze.levelindex] + EXTRA_ENERGY[skill];
            Restart(position, spriteEffect, LivePoints);
            Play(Enumeration.State.stand);
        }

        /// <summary>Moves the enemy, which fights the prince if they are in the same room.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="actions">Actions of the player.</param>
        public override void Update(GameTime gameTime, GameKeys actions)
        {
            float previousX = Position.X;
            Animate(gameTime, spriteState);
            KeepOutOfWalls(previousX);

            if (IsAlive == false)
            {
                DropDead();
                return;
            }

            if (IsWaiting(gameTime))
            {
                return;
            }

            Player player = Maze.player;
            if (player.SpriteRoom == SpriteRoom)
            {
                CheckStrike(player);
            }

            elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
            while (elapsedTime >= AnimationSequence.frameRate && IsAlive)
            {
                elapsedTime -= AnimationSequence.frameRate;
                restFrames = Math.Max(0, restFrames - 1);
                blockedFrames = Math.Max(0, blockedFrames - 1);

                if (Fall() == false)
                {
                    Think(player);
                }
            }
        }

        /// <summary>Loses energy for a sword, then does not attack for a while.</summary>
        public override void TakeHit()
        {
            if (IsMortal)
            {
                base.TakeHit();
            }
            else
            {
                ShowHit();
            }

            restFrames = REST_FRAMES[Skill];
        }

        /// <summary>Does not attack for a while.</summary>
        /// <param name="frames">Frames of the animation to wait.</param>
        public void Rest(int frames)
        {
            restFrames = frames;
        }

        /// <summary>Gets what the enemy sees of the prince.</summary>
        /// <param name="player">The prince.</param>
        /// <returns>What the enemy sees.</returns>
        public virtual Sight GetSight(Player player)
        {
            int row = GetRow();
            if (player.SpriteRoom != SpriteRoom || player.IsAlive == false || IsAlive == false || player.GetRow() != row || player.spriteState.Value().state == Enumeration.State.climbstairs)
            {
                return Sight.none;
            }

            int left = Math.Min(GetColumn(), player.GetColumn());
            int right = Math.Max(GetColumn(), player.GetColumn());

            // The blades are on the left side of their tile and the gate on the right side
            left += SpriteRoom.GetType(left, row) == Enumeration.TileType.chomper ? 1 : 0;
            right -= SpriteRoom.GetType(right, row) == Enumeration.TileType.gate ? 1 : 0;

            Sight sight = Sight.clear;
            for (int column = left; column <= right; column++)
            {
                Tile tile = SpriteRoom.GetTile(column, row);
                if (tile.Type == Enumeration.TileType.block || tile.Type == Enumeration.TileType.panel || tile.Type == Enumeration.TileType.panelwof)
                {
                    return Sight.none;
                }

                bool isGateDown = tile is Gate gate && gate.CanPass(STANDING_HEIGHT) == false;
                if (isGateDown || tile is Loose || tile is Chomper || tile.collision == Enumeration.TileCollision.Passable)
                {
                    sight = Sight.blocked;
                }
            }

            return sight;
        }

        /// <summary>Tells if the enemy goes after the prince who leaves the room.</summary>
        /// <param name="isLeft">True if the prince leaves from the left side.</param>
        /// <returns>True if he is fighting near that side.</returns>
        public bool CanFollow(bool isLeft)
        {
            return IsAlive && IsArmed && (isLeft ? BasePoint < FOLLOW_LEFT : BasePoint >= FOLLOW_RIGHT);
        }

        /// <summary>Tells if the enemy is not ready to fight yet.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <returns>True if it must stay still.</returns>
        protected virtual bool IsWaiting(GameTime gameTime)
        {
            return false;
        }

        /// <summary>Decides what to do in this frame.</summary>
        /// <param name="player">The prince.</param>
        protected virtual void Think(Player player)
        {
            if (IsArmed)
            {
                Fight(player);
            }
            else if (player.SpriteRoom == SpriteRoom && spriteState.Value().state == Enumeration.State.stand)
            {
                Watch(player);
            }
        }

        /// <summary>Takes out the sword when the prince is in sight; a noise makes the enemy turn.</summary>
        /// <param name="player">The prince, in the same room.</param>
        private void Watch(Player player)
        {
            Sight sight = GetSight(player);
            int distance = GetDistance(player);
            bool isBehind = distance < 0;

            if (isBehind && distance < HEARING_DISTANCE && sight != Sight.none && player.IsNoisy)
            {
                TurnAround();
                return;
            }

            if (sight != Sight.none && (isBehind == false || distance >= HEARING_DISTANCE))
            {
                Play(DrawState);
            }
        }

        /// <summary>Fights the prince, or puts the sword away if he is gone.</summary>
        /// <param name="player">The prince.</param>
        protected void Fight(Player player)
        {
            Sight sight = GetSight(player);
            if (sight == Sight.none && FrameName == READY_FRAME)
            {
                Play(Enumeration.State.stand);
            }

            if (sight != Sight.clear)
            {
                return;
            }

            int distance = GetDistance(player);
            if (distance < BEHIND_DISTANCE)
            {
                if (FrameName == READY_FRAME)
                {
                    TurnWithSword();
                }
            }
            else if (distance < CLOSE_DISTANCE)
            {
                if (flip == player.flip)
                {
                    RetreatSword();
                }
                else
                {
                    AdvanceSword();
                }
            }
            else if (player.IsFalling)
            {
                return;
            }
            else if (distance >= FIGHT_DISTANCE)
            {
                Approach(player, distance);
            }
            else if (player.IsArmed == false)
            {
                Attack(distance);
            }
            else if (distance >= STRIKE_DISTANCE)
            {
                Press(player);
            }
            else
            {
                Defend(player, distance);
                if (restFrames == 0)
                {
                    StrikeByChance(player);
                }
            }
        }

        /// <summary>Goes towards a prince who is far, or strikes him if he runs against the sword.</summary>
        /// <param name="player">The prince.</param>
        /// <param name="distance">Distance from the prince.</param>
        private void Approach(Player player, int distance)
        {
            if (restFrames > 0)
            {
                return;
            }

            if (flip != player.flip && (player.IsRunning || player.IsRunJumping))
            {
                if (distance < (player.IsRunning ? RUNNER_DISTANCE : JUMPER_DISTANCE))
                {
                    StrikeSword();
                }

                return;
            }

            int ahead = GetColumn() + GetDirection();
            if (IsFloor(ahead) || IsFloor(ahead + GetDirection()))
            {
                AdvanceSword();
            }
            else
            {
                RetreatSword();
            }
        }

        /// <summary>Attacks a prince without the sword in his hand.</summary>
        /// <param name="distance">Distance from the prince.</param>
        private void Attack(int distance)
        {
            if (restFrames > 0)
            {
                return;
            }

            if (distance < STRIKE_DISTANCE)
            {
                StrikeSword();
            }
            else
            {
                AdvanceSword();
            }
        }

        /// <summary>Goes towards an armed prince, more or less often with the skill.</summary>
        /// <param name="player">The prince.</param>
        private void Press(Player player)
        {
            if ((Skill == 0 || player.HasJustStruck == false) && IsLucky(ADVANCE_CHANCE))
            {
                AdvanceSword();
            }
        }

        /// <summary>Parries the strike in progress, more or less often with the skill.</summary>
        /// <param name="player">The prince.</param>
        /// <param name="distance">Distance from the prince.</param>
        private void Defend(Player player, int distance)
        {
            string strike = player.FrameName;
            bool isStrike = strike == SECOND_STRIKE_FRAME || strike == THRUST_FRAME || strike == RIPOSTE_FRAME;
            if (isStrike == false || IsLucky(blockedFrames > 0 ? SECOND_PARRY_CHANCE : PARRY_CHANCE) == false)
            {
                return;
            }

            switch (FrameName)
            {
                case READY_FRAME:
                case WALK_FRAME:
                case WINDUP_FRAME:
                    if (distance >= PARRY_DISTANCE)
                    {
                        RetreatSword();
                    }
                    else if (strike == SECOND_STRIKE_FRAME)
                    {
                        Play(Enumeration.State.readyblock);
                    }

                    break;

                case BLOCKED_FRAME:
                    Play(Enumeration.State.strikeblock);
                    break;
            }
        }

        /// <summary>Strikes, more or less often with the skill.</summary>
        /// <param name="player">The prince.</param>
        private void StrikeByChance(Player player)
        {
            // Not while the prince is raising his sword
            if (player.FrameName == GUARD_UP_FRAME || player.FrameName == FIRST_STRIKE_FRAME)
            {
                return;
            }

            if (IsLucky(FrameName == PARRY_FRAME ? RIPOSTE_CHANCE : STRIKE_CHANCE))
            {
                StrikeSword();
            }
        }

        /// <summary>Remembers that the prince has just parried.</summary>
        protected override void OnParried()
        {
            blockedFrames = BLOCKED_FRAMES;
        }

        /// <summary>Tries a chance that depends on the skill.</summary>
        /// <param name="chances">Chances of each skill.</param>
        /// <returns>True if the enemy does it.</returns>
        private bool IsLucky(IReadOnlyList<int> chances)
        {
            return chances[Skill] > random.Next(CHANCES + 1);
        }

        /// <summary>Tells if there is a floor to walk on, on the row of the enemy.</summary>
        /// <param name="column">Column of the tile.</param>
        /// <returns>True for a floor.</returns>
        private bool IsFloor(int column)
        {
            return SpriteRoom.GetCollision(column, GetRow()) == Enumeration.TileCollision.Platform;
        }

        /// <summary>Falls by one step where there is no floor; a fall of two rows kills.</summary>
        /// <returns>True during the fall.</returns>
        private bool Fall()
        {
            if (CanFall == false || (fallSpeed == 0 && SpriteRoom.GetCollision(GetColumn(), GetRow()) != Enumeration.TileCollision.Passable))
            {
                return false;
            }

            if (fallSpeed == 0)
            {
                fallStart = Position.Y;
            }

            float previousY = Position.Y;
            fallSpeed = Math.Min(MAX_FALL_SPEED, fallSpeed + FALL_ACCELERATION);
            Position.Y += fallSpeed * FALL_FACTOR;

            if (Position.Y > RoomNew.BOTTOM_LIMIT)
            {
                // Who falls out of the room does not come back
                Energy = 0;
                spriteState.Delete();
                return true;
            }

            int row = GetRow();
            float ground = RoomNew.GetSpritePosition(0, row).Y;
            if (previousY <= ground && Position.Y >= ground && IsFloor(GetColumn()))
            {
                Position.Y = ground;
                fallSpeed = 0;
                if (Math.Round((ground - fallStart) / Tile.HEIGHT) >= ENERGY_FALL_ROWS)
                {
                    Energy = 0;
                    DropDead();
                }
            }

            return true;
        }
    }
}
