using System.Collections.Generic;
using System.Xml.Serialization;

namespace PrinceGame
{
    /// <summary>Level of Prince, with its graphics and the links between plates and gates.</summary>
    public class Level : LevelFile
    {
        public string levelName;
        public int levelIndex;
        public string tileset = "dos";
        public string background = "0";
        [XmlArrayItem("Link")]
        public List<PlateLink> links = new List<PlateLink>();
    }
}
