using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Object of a room: a treasure, a danger or an enemy that follows a path.</summary>
    public class RoomObject
    {
        private const string FIRST_SEQUENCE = "NORMAL";

        private readonly ObjectKind kind;
        private readonly SpriteAnimator animator;
        private readonly float from;
        private readonly float to;
        private Vector2 position;
        private float speed;

        public TouchEffect Effect
        {
            get { return kind.Effect; }
        }

        public int Points
        {
            get { return kind.Points; }
        }

        public int Energy
        {
            get { return kind.Energy; }
        }

        /// <summary>Frame to draw.</summary>
        public Frame Frame
        {
            get { return animator.Frame; }
        }

        /// <summary>Rotation of the image, in radians.</summary>
        public float Angle { get; private set; }

        public bool IsCollected { get; set; }

        public bool IsFacingLeft
        {
            get { return speed < 0; }
        }

        public Rectangle Bounds
        {
            get { return new Rectangle((int)position.X - kind.Width / 2, (int)position.Y - kind.Height, kind.Width, kind.Height); }
        }

        /// <summary>Puts an object in a room.</summary>
        /// <param name="kind">Kind of object.</param>
        /// <param name="place">Middle of its bottom line.</param>
        /// <param name="from">Left end of its path.</param>
        /// <param name="to">Right end of its path.</param>
        public RoomObject(ObjectKind kind, Vector2 place, float from, float to)
        {
            this.kind = kind;
            this.from = from;
            this.to = to;
            position = place;
            speed = kind.Speed;
            animator = new SpriteAnimator(kind.Sequence, FIRST_SEQUENCE);
        }

        /// <summary>Plays the sound of the object, if it has one.</summary>
        public void PlaySound()
        {
            if (kind.Sound != null)
            {
                kind.Sound.Play();
            }
        }

        /// <summary>Animates the object and moves it along its path.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        public void Update(float elapsed)
        {
            animator.Update(elapsed);
            if (speed == 0)
            {
                return;
            }

            position.X += speed * elapsed;

            if (kind.IsRolling)
            {
                Angle += speed * elapsed / (kind.Height / 2f);
            }

            bool isAtEnd = speed > 0 ? position.X >= to : position.X <= from;
            if (isAtEnd && kind.Path == PathMode.Return)
            {
                position.X = speed > 0 ? to : from;
                speed = -speed;
            }
            else if (isAtEnd)
            {
                position.X = speed > 0 ? from : to;
            }
        }
    }
}
