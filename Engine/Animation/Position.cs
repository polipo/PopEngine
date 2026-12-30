using System;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    public class Position
    {
        public Vector2 _screenRealSize;
        public Vector2 _spriteRealSize;

        private Vector2 _vector2;

        public Position(Vector2 screenRealSize, Vector2 spriteRealSize)
        {
            _screenRealSize = screenRealSize;
            _spriteRealSize = spriteRealSize;
            _vector2 = Vector2.Zero;
        }

        /// <summary>
        /// The DrawValue is differtent coordinate position because the drawing routing
        /// draw sprite on the left upper corner and the real screen room screen begin to BOTTOM_BORDER
        /// 
        /// </summary>
        /// <returns></returns>

        public Vector2 Value
        {
            get { return _vector2; }
            set { _vector2 = value; }
        }

        //mask X and Y values of Vector2 structure 
        public float X
        {
            get { return _vector2.X; }
            set { _vector2.X = value; }
        }

        public float Y
        {
            get { return _vector2.Y; }
            set { _vector2.Y = value; }
        }

        public bool CheckOnRow(Position p)
        {
            if (p.Y == Y)
            {
                return true;
            }
            return false;
        }

        public float CheckOnRowDistancePixel(Position p)
        {
            if (p.Y == Y)
            {
                float distance = Math.Abs(p.X - X);
                return distance;
            }
            return -1;
        }

        //53 pix total
        public Rectangle Bounding
        {
            get { return new Rectangle(Convert.ToInt32(Math.Truncate(_vector2.X)), Convert.ToInt32(Math.Truncate(_vector2.Y)), Convert.ToInt32(Math.Truncate(_spriteRealSize.X)), Convert.ToInt32(Math.Truncate(_spriteRealSize.Y))); }
        }

        ////override the cast to Vector2
    }
}
