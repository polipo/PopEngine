using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Kind of fighter of a game: the hero or an enemy.</summary>
    public class FighterKind
    {
        /// <summary>Name of the sequence file.</summary>
        public string Sequence { get; private set; }

        public int Width { get; private set; }
        public int Height { get; private set; }
        public int Energy { get; private set; }

        /// <summary>Energy taken by a strike.</summary>
        public int Damage { get; private set; }

        /// <summary>Distance reached by a strike, from the side of the body.</summary>
        public int Reach { get; private set; }

        /// <summary>Distance from which an enemy sees the hero.</summary>
        public int Sight { get; private set; }

        /// <summary>Seconds an enemy waits between two strikes.</summary>
        public float Pause { get; private set; }

        /// <summary>Points won when it dies.</summary>
        public int Points { get; private set; }

        /// <summary>True if a strike does not stop it.</summary>
        public bool IsSteady { get; private set; }

        /// <summary>Numbers that rule its movements.</summary>
        public Physics Physics { get; private set; }

        /// <summary>Reads a kind of fighter; what concerns only the enemies is optional.</summary>
        /// <param name="element">Fighter element of the game file.</param>
        /// <param name="physics">Numbers that rule the movements of the game.</param>
        public FighterKind(XElement element, Physics physics)
        {
            Sequence = ContentXml.Get(element, "sequence").Value;
            Width = (int)ContentXml.Get(element, "width");
            Height = (int)ContentXml.Get(element, "height");
            Energy = (int)ContentXml.Get(element, "energy");
            Damage = (int)ContentXml.Get(element, "damage");
            Reach = (int)ContentXml.Get(element, "reach");
            Sight = element.Attribute("sight") != null ? (int)element.Attribute("sight") : 0;
            Pause = element.Attribute("pause") != null ? (float)element.Attribute("pause") : 0f;
            Points = element.Attribute("points") != null ? (int)element.Attribute("points") : 0;
            IsSteady = ContentXml.GetFlag(element, "steady");
            Physics = element.Attribute("walkSpeed") != null ? physics.WithWalkSpeed((float)element.Attribute("walkSpeed")) : physics;
        }
    }
}
