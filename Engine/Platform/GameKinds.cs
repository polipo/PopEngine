using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Kinds of tile, object and fighter written in the file of a game.</summary>
    public class GameKinds
    {
        private const int DEFAULT_TILE_SIZE = 32;

        /// <summary>Side of a tile in pixels.</summary>
        public int TileSize { get; private set; }

        public Dictionary<string, TileKind> Tiles { get; private set; }
        public Dictionary<string, ObjectKind> Objects { get; private set; }
        public Dictionary<string, FighterKind> Fighters { get; private set; }

        /// <summary>Reads the kinds of a game.</summary>
        /// <param name="file">Root element of the game file.</param>
        public GameKinds(XElement file)
        {
            TileSize = file.Attribute("tileSize") != null ? (int)file.Attribute("tileSize") : DEFAULT_TILE_SIZE;
            Tiles = file.Elements("Tile").ToDictionary(item => ContentXml.Get(item, "type").Value, item => new TileKind(item));
            Objects = file.Elements("Item").Concat(file.Elements("Sprite")).ToDictionary(item => ContentXml.Get(item, "type").Value, item => new ObjectKind(item));
            Physics physics = new Physics(ContentXml.GetElement(file, "Physics"));
            Fighters = file.Elements("Fighter").ToDictionary(item => ContentXml.Get(item, "type").Value, item => new FighterKind(item, physics));
        }
    }
}
