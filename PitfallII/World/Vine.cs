using System;
using System.Xml.Linq;
using GameEngine;
using Microsoft.Xna.Framework;

namespace PitfallII
{
    /// <summary>Rope that swings and can carry the hero.</summary>
    public class Vine
    {
        private const float GRAB_DISTANCE = 22f;

        private readonly float length;
        private readonly float maxAngle;
        private readonly float seconds;
        private float time;

        public string Image { get; private set; }
        public Vector2 Anchor { get; private set; }
        public Vector2 Tip { get; private set; }

        /// <summary>Reads a vine.</summary>
        /// <param name="element">Vine element of a room file.</param>
        public Vine(XElement element)
        {
            Anchor = new Vector2((float)ContentXml.Get(element, "x"), (float)ContentXml.Get(element, "y"));
            Image = ContentXml.Get(element, "image").Value;
            length = (float)ContentXml.Get(element, "length");
            maxAngle = MathHelper.ToRadians((float)ContentXml.Get(element, "angle"));
            seconds = (float)ContentXml.Get(element, "seconds");
            Update(0f);
        }

        /// <summary>Swings the vine.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        public void Update(float elapsed)
        {
            time += elapsed;
            float angle = maxAngle * MathF.Sin(MathHelper.TwoPi * time / seconds);
            Tip = Anchor + new Vector2(MathF.Sin(angle), MathF.Cos(angle)) * length;
        }

        /// <summary>Tells if the vine can be grabbed from a point.</summary>
        /// <param name="hands">Position of the hands.</param>
        /// <returns>True if the tip is within reach.</returns>
        public bool CanBeGrabbed(Vector2 hands)
        {
            return Vector2.Distance(hands, Tip) <= GRAB_DISTANCE;
        }
    }
}
