using System.Xml.Serialization;

namespace PrinceGame
{
    /// <summary>Connects a plate to one gate or exit of the same level.</summary>
    public class PlateLink
    {
        [XmlAttribute("action")]
        public LinkAction Action { get; set; }

        public TilePlace Plate { get; set; }

        public LinkTarget Target { get; set; }
    }

    /// <summary>Effect of a plate on the gate or exit linked to it.</summary>
    public enum LinkAction
    {
        open,
        close
    }

    /// <summary>Place of a tile in a level.</summary>
    public class TilePlace
    {
        private const int ROOM_FACTOR = 100;
        private const int ROW_FACTOR = 10;

        [XmlAttribute("room")]
        public int Room { get; set; }

        [XmlAttribute("row")]
        public int Row { get; set; }

        [XmlAttribute("column")]
        public int Column { get; set; }

        /// <summary>Number that identifies the tile in the room files (switchButton).</summary>
        public int Number
        {
            get { return Room * ROOM_FACTOR + Row * ROW_FACTOR + Column; }
        }
    }

    /// <summary>Gate or exit moved by a plate.</summary>
    public class LinkTarget : TilePlace
    {
        [XmlAttribute("type")]
        public Enumeration.TileType Type { get; set; }
    }
}