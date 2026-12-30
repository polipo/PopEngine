using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Picture repeated sideways that scrolls at its own speed, to give depth to a room.</summary>
    public class BackgroundLayer
    {
        public string Image { get; private set; }

        /// <summary>Speed compared to the room: 0 is still, 1 moves with the room, more than 1 is nearer.</summary>
        public float Speed { get; private set; }

        /// <summary>True if the layer covers the hero.</summary>
        public bool IsFront { get; private set; }

        /// <summary>Reads a layer.</summary>
        /// <param name="element">Layer element of a room file.</param>
        public BackgroundLayer(XElement element)
        {
            Image = ContentXml.Get(element, "image").Value;
            Speed = (float)ContentXml.Get(element, "speed");
            IsFront = ContentXml.GetFlag(element, "front");
        }
    }
}