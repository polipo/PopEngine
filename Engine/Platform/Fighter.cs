using System;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Character with energy and a weapon, for the games moved by the physics.</summary>
    /// <remarks>
    /// The sequence ATTACK decides the times: the frames named STRIKE hit, those named PARRY stop a strike.
    /// ATTACK and HURT must end with a Goto to STAND.
    /// </remarks>
    public class Fighter : PlatformCharacter
    {
        public const string ATTACK = "ATTACK";
        public const string HURT = "HURT";

        private const string STRIKE_FRAME = "STRIKE";
        private const string PARRY_FRAME = "PARRY";
        private const float HURT_PAUSE = 0.8f;
        private const float PUSH_SPEED = 90f;

        private int energy;
        private bool hasHit;
        private float hurtPause;
        private float push;

        public FighterKind Kind { get; private set; }

        /// <summary>Energy left, from 0 to that of its kind.</summary>
        public int Energy
        {
            get { return energy; }
            set { energy = Math.Clamp(value, 0, Kind.Energy); }
        }

        public bool IsAlive
        {
            get { return energy > 0; }
        }

        /// <summary>True while the weapon can stop a strike.</summary>
        public bool IsParrying
        {
            get { return State == ATTACK && Frame.name == PARRY_FRAME; }
        }

        /// <summary>Space hit by the weapon, in front of the body.</summary>
        public Rectangle AttackArea
        {
            get { return new Rectangle(IsFacingLeft ? Bounds.Left - Kind.Reach : Bounds.Right, Bounds.Top, Kind.Reach, Bounds.Height); }
        }

        private bool IsStriking
        {
            get { return IsAlive && State == ATTACK && Frame.name == STRIKE_FRAME && hasHit == false; }
        }

        /// <summary>True until the end of an attack or of a wound.</summary>
        private bool IsBusy
        {
            get { return (State == ATTACK || State == HURT) && AnimationState == State; }
        }

        /// <summary>Puts a fighter in a place, with all its energy.</summary>
        /// <param name="kind">Kind of fighter.</param>
        /// <param name="place">Middle of the feet.</param>
        public Fighter(FighterKind kind, Vector2 place) : base(kind.Sequence, kind.Width, kind.Height, kind.Physics)
        {
            Kind = kind;
            energy = kind.Energy;
            PlaceAt(place);
        }

        /// <summary>Moves the fighter; once dead only its animation goes on.</summary>
        /// <param name="input">What it is asked to do.</param>
        /// <param name="room">Room where it is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        public override void Update(PlatformInput input, TileRoom room, float elapsed)
        {
            hurtPause -= elapsed;
            if (IsAlive)
            {
                base.Update(input, room, elapsed);
            }
            else
            {
                Animate(elapsed);
            }
        }

        /// <summary>Hits another fighter, once for each strike.</summary>
        /// <param name="target">Fighter to hit.</param>
        /// <returns>True if it has lost energy.</returns>
        public bool Hit(Fighter target)
        {
            if (IsStriking == false || target.IsAlive == false || AttackArea.Intersects(target.Bounds) == false)
            {
                return false;
            }

            hasHit = true;
            return target.Hurt(Kind.Damage, position.X);
        }

        /// <summary>Takes energy away, unless the fighter parries or has just been hurt.</summary>
        /// <param name="damage">Energy to take.</param>
        /// <param name="from">Horizontal place of the danger.</param>
        /// <returns>True if it has lost energy.</returns>
        public bool Hurt(int damage, float from)
        {
            bool isFacing = IsFacingLeft == (from < position.X);
            if (IsAlive == false || hurtPause > 0 || (IsParrying && isFacing))
            {
                return false;
            }

            Energy -= damage;
            hurtPause = HURT_PAUSE;
            if (IsAlive == false)
            {
                Die();
            }
            else if (Kind.IsSteady == false)
            {
                push = from < position.X ? PUSH_SPEED : -PUSH_SPEED;
                SetState(HURT);
            }

            return true;
        }

        /// <summary>Attacks, suffers a wound or moves as usual.</summary>
        /// <param name="input">What the fighter is asked to do.</param>
        /// <param name="room">Room where it is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Move(PlatformInput input, TileRoom room, float elapsed)
        {
            if ((State == ATTACK || State == HURT) && IsBusy == false)
            {
                SetState(STAND);
            }

            if (input.Attack && IsBusy == false && State != CLIMB)
            {
                hasHit = false;
                SetState(ATTACK);
            }

            if (State == HURT)
            {
                MoveSideways(push * elapsed, room);
            }

            // During an attack in the air the fighter still goes where it was going
            base.Move(IsBusy ? new PlatformInput { Horizontal = isOnGround || State == HURT ? 0 : input.Horizontal } : input, room, elapsed);
        }

        /// <summary>Shows the movement, but not over an attack or a wound.</summary>
        /// <param name="room">Room where the fighter is.</param>
        protected override void ShowMovement(TileRoom room)
        {
            if (IsBusy == false)
            {
                base.ShowMovement(room);
            }
        }
    }
}
