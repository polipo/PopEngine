using System;
using System.Xml.Linq;
using Microsoft.Xna.Framework.Audio;

namespace GameEngine
{
    /// <summary>What happens when the hero touches an object.</summary>
    public enum TouchEffect
    {
        Collect,
        Hurt,
        Kill,
        Heal,
        Finish
    }

    /// <summary>Way an object moves between the two ends of its path.</summary>
    public enum PathMode
    {
        Return,
        Loop
    }

    /// <summary>Kind of object of a game: a treasure, a danger or an enemy.</summary>
    public class ObjectKind
    {
        /// <summary>Name of the sequence file.</summary>
        public string Sequence { get; private set; }

        public int Width { get; private set; }
        public int Height { get; private set; }
        public TouchEffect Effect { get; private set; }

        /// <summary>Points won or lost when the hero touches the object.</summary>
        public int Points { get; private set; }

        /// <summary>Energy given or taken when the hero touches the object.</summary>
        public int Energy { get; private set; }

        /// <summary>Speed in pixels per second, negative to start towards the left, 0 if still.</summary>
        public float Speed { get; private set; }

        public PathMode Path { get; private set; }
        public bool IsRolling { get; private set; }

        /// <summary>Sound played when the hero touches the object, null if it has none.</summary>
        public SoundEffect Sound { get; private set; }

        /// <summary>Reads a kind of object.</summary>
        /// <param name="element">Item or Sprite element of the game file.</param>
        public ObjectKind(XElement element)
        {
            Sequence = ContentXml.Get(element, "sequence").Value;
            Width = (int)ContentXml.Get(element, "width");
            Height = (int)ContentXml.Get(element, "height");
            Effect = Enum.Parse<TouchEffect>(ContentXml.Get(element, "effect").Value, true);
            Points = (int)ContentXml.Get(element, "points");
            Energy = element.Attribute("energy") != null ? (int)element.Attribute("energy") : 0;
            IsRolling = ContentXml.GetFlag(element, "rolling");

            // Without graphics and sounds the game can still be played, for example by a test
            if (element.Attribute("sound") != null && SequenceContent.Resources != null)
            {
                Sound = SequenceContent.Resources.Load<SoundEffect>(SequenceContent.Sounds + element.Attribute("sound").Value);
            }

            if (element.Attribute("speed") != null)
            {
                Speed = (float)element.Attribute("speed");
                Path = Enum.Parse<PathMode>(ContentXml.Get(element, "path").Value, true);
            }
        }
    }
}
