using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Kind of tile, with the properties that rule how the hero meets it.</summary>
    public class TileKind
    {
        public string Image { get; private set; }
        public bool IsSolid { get; private set; }
        public bool IsDeadly { get; private set; }
        public bool IsLadder { get; private set; }

        /// <summary>Reads a kind of tile.</summary>
        /// <param name="element">Tile element of the game file.</param>
        public TileKind(XElement element)
        {
            Image = ContentXml.Get(element, "image").Value;
            IsSolid = ContentXml.GetFlag(element, "solid");
            IsDeadly = ContentXml.GetFlag(element, "deadly");
            IsLadder = ContentXml.GetFlag(element, "ladder");
        }
    }
}
