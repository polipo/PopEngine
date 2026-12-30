using System;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Fighter that walks up and down, goes towards the hero when it sees him and strikes him.</summary>
    public class EnemyFighter : Fighter
    {
        private const int STEP_AHEAD = 4;

        private int direction = -1;
        private float pause;

        /// <summary>Puts an enemy in a room.</summary>
        /// <param name="kind">Kind of fighter.</param>
        /// <param name="place">Middle of the feet.</param>
        public EnemyFighter(FighterKind kind, Vector2 place) : base(kind, place)
        {
        }

        /// <summary>Decides what to do and does it.</summary>
        /// <param name="hero">Hero to fight.</param>
        /// <param name="room">Room where both are.</param>
        /// <param name="elapsed">Seconds passed.</param>
        public void Update(Fighter hero, TileRoom room, float elapsed)
        {
            pause -= elapsed;
            Update(hero.IsAlive && IsSeen(hero) ? Fight(hero, room) : Patrol(room), room, elapsed);
        }

        /// <summary>Tells if the hero is near and at the same height.</summary>
        /// <param name="hero">Hero to look for.</param>
        /// <returns>True if the enemy sees him.</returns>
        private bool IsSeen(Fighter hero)
        {
            return Math.Abs(hero.Position.X - position.X) <= Kind.Sight && hero.Bounds.Bottom > Bounds.Top && hero.Bounds.Top < Bounds.Bottom;
        }

        /// <summary>Goes near the hero and strikes him.</summary>
        /// <param name="hero">Hero to fight.</param>
        /// <param name="room">Room where both are.</param>
        /// <returns>What to do.</returns>
        private PlatformInput Fight(Fighter hero, TileRoom room)
        {
            direction = hero.Position.X < position.X ? -1 : 1;
            float distance = Math.Abs(hero.Position.X - position.X) - (Bounds.Width + hero.Bounds.Width) / 2;
            bool isFacing = IsFacingLeft == (direction < 0);

            // A little nearer than the reach: at its very end the strike would miss
            if (distance >= Kind.Reach - STEP_AHEAD || isFacing == false)
            {
                return new PlatformInput { Horizontal = CanGo(room) || isFacing == false ? direction : 0 };
            }

            if (pause > 0)
            {
                return new PlatformInput();
            }

            pause = Kind.Pause;
            return new PlatformInput { Attack = true };
        }

        /// <summary>Walks until a wall or a hole, then goes back.</summary>
        /// <param name="room">Room where the enemy is.</param>
        /// <returns>What to do.</returns>
        private PlatformInput Patrol(TileRoom room)
        {
            if (isOnGround && CanGo(room) == false)
            {
                direction = -direction;
            }

            return new PlatformInput { Horizontal = isOnGround && CanGo(room) ? direction : 0 };
        }

        /// <summary>Tells if there is floor ahead, without walls and inside the room.</summary>
        /// <param name="room">Room where the enemy is.</param>
        /// <returns>True if it can walk on.</returns>
        private bool CanGo(TileRoom room)
        {
            float ahead = position.X + direction * (Bounds.Width / 2 + STEP_AHEAD);
            bool hasFloor = room.IsSolid(ahead, position.Y + 1) || room.IsLadder(room.GetIndex(ahead), room.GetIndex(position.Y + 1));
            return ahead >= 0 && ahead < room.Width && hasFloor && room.IsSolid(ahead, position.Y - 1) == false;
        }
    }
}
