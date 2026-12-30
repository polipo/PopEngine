using System;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Character moved by the physics: walks, jumps, falls and climbs the ladders.</summary>
    /// <remarks>The name of a state is also the name of its sequence; a game can add its own states.</remarks>
    public class PlatformCharacter
    {
        public const string STAND = "STAND";
        public const string RUN = "RUN";
        public const string JUMP = "JUMP";
        public const string FALL = "FALL";
        public const string CLIMB = "CLIMB";
        public const string DEAD = "DEAD";

        private const float EDGE = 0.01f;

        protected readonly Physics physics;
        private readonly SpriteAnimator animator;
        private readonly int width;
        protected readonly int height;
        protected Vector2 position;
        protected Vector2 velocity;
        protected bool isOnGround;
        private int airJumps;

        public string State { get; private set; }
        public bool IsFacingLeft { get; private set; }

        /// <summary>Middle of the feet.</summary>
        public Vector2 Position
        {
            get { return position; }
        }

        public Rectangle Bounds
        {
            get { return new Rectangle((int)position.X - width / 2, (int)position.Y - height, width, height); }
        }

        /// <summary>Frame to draw.</summary>
        public Frame Frame
        {
            get { return animator.Frame; }
        }

        /// <summary>State reached by the animation, that a command of the sequence can change.</summary>
        protected string AnimationState
        {
            get { return animator.StateName; }
        }

        /// <summary>Creates a character, still.</summary>
        /// <param name="sequence">Name of its sequence file.</param>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <param name="physics">Numbers that rule its movements.</param>
        public PlatformCharacter(string sequence, int width, int height, Physics physics)
        {
            this.physics = physics;
            this.width = width;
            this.height = height;
            State = STAND;
            animator = new SpriteAnimator(sequence, State);
        }

        /// <summary>Puts the character in a place, still.</summary>
        /// <param name="place">Middle of the feet.</param>
        public virtual void PlaceAt(Vector2 place)
        {
            position = place;
            velocity = Vector2.Zero;
            isOnGround = false;
            airJumps = 0;
            SetState(STAND);
        }

        /// <summary>Moves the character to the other side of the next room, without stopping it.</summary>
        /// <param name="place">Middle of the feet in the new room.</param>
        public virtual void EnterRoom(Vector2 place)
        {
            position = place;
        }

        /// <summary>Shows the character dead.</summary>
        public virtual void Die()
        {
            SetState(DEAD);
        }

        /// <summary>Moves only the animation forward, with its sounds.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        public void Animate(float elapsed)
        {
            animator.Update(elapsed);
        }

        /// <summary>Moves the character.</summary>
        /// <param name="input">What it is asked to do.</param>
        /// <param name="room">Room where it is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        public virtual void Update(PlatformInput input, TileRoom room, float elapsed)
        {
            // On a ladder the arms move only while climbing
            if (State != CLIMB || input.Vertical != 0)
            {
                Animate(elapsed);
            }

            Move(input, room, elapsed);
        }

        /// <summary>Climbs or walks.</summary>
        /// <param name="input">What the character is asked to do.</param>
        /// <param name="room">Room where it is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        protected virtual void Move(PlatformInput input, TileRoom room, float elapsed)
        {
            if (State == CLIMB || CanStartClimbing(input, room))
            {
                Climb(input, room, elapsed);
            }
            else
            {
                Walk(input, room, elapsed);
            }
        }

        /// <summary>Tells if the character is on a ladder and wants to use it.</summary>
        /// <param name="input">What the player asks.</param>
        /// <param name="room">Room where the character is.</param>
        /// <returns>True if he starts climbing.</returns>
        private bool CanStartClimbing(PlatformInput input, TileRoom room)
        {
            if (input.Vertical == 0)
            {
                return false;
            }

            // Going down, the ladder starts just below the feet
            float feet = input.Vertical > 0 ? position.Y : position.Y - 1;
            return room.IsLadder(room.GetIndex(position.X), room.GetIndex(feet));
        }

        /// <summary>Goes up and down a ladder.</summary>
        /// <param name="input">What the player asks.</param>
        /// <param name="room">Room where the character is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        private void Climb(PlatformInput input, TileRoom room, float elapsed)
        {
            int column = room.GetIndex(position.X);
            SetState(CLIMB);
            velocity = Vector2.Zero;
            isOnGround = false;
            airJumps = physics.Jumps - 1;
            position.X = column * room.TileSize + room.TileSize / 2;

            if (input.Vertical == 0)
            {
                return;
            }

            float step = input.Vertical * physics.ClimbSpeed * elapsed;
            position.Y += step;
            int row = room.GetIndex(position.Y - EDGE);
            TileKind tile = room.GetTile(column, row);

            // Above the first row the ladder can go on in the next room: the level decides
            if (step < 0 && row >= 0 && room.IsLadder(column, row) == false)
            {
                position.Y = (row + 1) * room.TileSize;
                SetState(STAND);
            }
            else if (step > 0 && tile != null && tile.IsSolid)
            {
                position.Y = row * room.TileSize;
                SetState(STAND);
            }
            else if (step > 0 && tile == null)
            {
                SetState(FALL);
            }
        }

        /// <summary>Walks, jumps and falls.</summary>
        /// <param name="input">What the character is asked to do.</param>
        /// <param name="room">Room where it is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        private void Walk(PlatformInput input, TileRoom room, float elapsed)
        {
            if (isOnGround || physics.HasAirControl)
            {
                velocity.X = input.Horizontal * physics.WalkSpeed;
                Turn(input.Horizontal);
            }

            if (input.Jump && (isOnGround || airJumps > 0))
            {
                velocity.Y = -physics.JumpSpeed;
                airJumps = isOnGround ? airJumps : airJumps - 1;
                isOnGround = false;
            }

            velocity.Y = Math.Min(velocity.Y + physics.Gravity * elapsed, physics.MaxFallSpeed);
            MoveSideways(velocity.X * elapsed, room);
            MoveVertically(velocity.Y * elapsed, room);
            ShowMovement(room);
        }

        /// <summary>Chooses the state that shows the movement.</summary>
        /// <param name="room">Room where the character is.</param>
        protected virtual void ShowMovement(TileRoom room)
        {
            if (isOnGround == false)
            {
                SetState(velocity.Y > 0 ? FALL : JUMP);
            }
            else
            {
                SetState(velocity.X != 0 ? RUN : STAND);
            }
        }

        /// <summary>Moves to a side, up to the first solid tile.</summary>
        /// <param name="distance">Distance, negative to the left.</param>
        /// <param name="room">Room where the character is.</param>
        protected void MoveSideways(float distance, TileRoom room)
        {
            position.X += distance;
            float side = distance > 0 ? position.X + width / 2f - EDGE : position.X - width / 2f;
            int column = room.GetIndex(side);

            for (int row = room.GetIndex(position.Y - height); row <= room.GetIndex(position.Y - EDGE); row++)
            {
                TileKind tile = room.GetTile(column, row);
                if (distance != 0 && tile != null && tile.IsSolid)
                {
                    position.X = distance > 0 ? column * room.TileSize - width / 2f : (column + 1) * room.TileSize + width / 2f;
                    // In the air she keeps pushing, so that she can climb over a step
                    velocity.X = isOnGround ? 0f : velocity.X;
                    return;
                }
            }
        }

        /// <summary>Moves up or down, up to the first solid tile.</summary>
        /// <param name="distance">Distance, negative upwards.</param>
        /// <param name="room">Room where the character is.</param>
        private void MoveVertically(float distance, TileRoom room)
        {
            float oldFeet = position.Y;
            position.Y += distance;
            isOnGround = false;
            int row = room.GetIndex(distance > 0 ? position.Y - EDGE : position.Y - height);

            for (int column = room.GetIndex(position.X - width / 2f); column <= room.GetIndex(position.X + width / 2f - EDGE); column++)
            {
                TileKind tile = room.GetTile(column, row);

                // The top of a ladder holds the character like a floor
                bool isLadderTop = distance > 0 && oldFeet <= row * room.TileSize && room.IsLadder(column, row) && room.IsLadder(column, row - 1) == false;
                if (isLadderTop || (tile != null && tile.IsSolid))
                {
                    position.Y = distance > 0 ? row * room.TileSize : (row + 1) * room.TileSize + height;
                    velocity.Y = 0f;
                    isOnGround = distance > 0;
                    airJumps = isOnGround ? physics.Jumps - 1 : airJumps;
                    return;
                }
            }
        }

        /// <summary>Turns the character towards the direction asked.</summary>
        /// <param name="direction">-1 for left, 1 for right, 0 to stay as he is.</param>
        protected void Turn(int direction)
        {
            if (direction != 0)
            {
                IsFacingLeft = direction < 0;
            }
        }

        /// <summary>Changes state and starts its animation.</summary>
        /// <param name="state">New state.</param>
        protected void SetState(string state)
        {
            if (State != state)
            {
                State = state;
                animator.Play(state);
            }
        }
    }
}
