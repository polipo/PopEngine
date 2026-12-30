using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Room of any size, read from a room file, for the games moved by the physics.</summary>
    public class TileRoom
    {
        private const string FOLDER = "Rooms/";
        private const string EMPTY_TILE = "space";
        private const string HERO = "hero";
        private const string LAYER = "Layer";
        private static readonly string[] VALUES = { "item", "spriteType", "fromColumn", "toColumn" };

        private readonly string name;
        private readonly TileKind[,] tiles;
        private readonly GameKinds kinds;

        /// <summary>Root element of the room file.</summary>
        protected XElement File { get; private set; }

        /// <summary>Name of the room file.</summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>Side of a tile in pixels.</summary>
        public int TileSize
        {
            get { return kinds.TileSize; }
        }

        /// <summary>Pictures behind and in front of the room, from the farthest.</summary>
        public List<BackgroundLayer> Layers { get; private set; }

        public List<RoomObject> Objects { get; } = new List<RoomObject>();

        /// <summary>Enemies that fight with the hero.</summary>
        public List<EnemyFighter> Fighters { get; } = new List<EnemyFighter>();


        /// <summary>Place where the hero starts, null if he starts in another room.</summary>
        public Vector2? HeroPlace { get; private set; }

        public int Columns
        {
            get { return tiles.GetLength(0); }
        }

        public int Rows
        {
            get { return tiles.GetLength(1); }
        }

        public int Width
        {
            get { return Columns * TileSize; }
        }

        public int Height
        {
            get { return Rows * TileSize; }
        }

        /// <summary>Loads a room.</summary>
        /// <param name="name">Name of the room file.</param>
        /// <param name="kinds">Kinds of tile, object and fighter of the game.</param>
        /// <param name="others">Names of the other elements of the file read by the game.</param>
        /// <exception cref="InvalidDataException">If a row has a wrong length or a type is unknown.</exception>
        public TileRoom(string name, GameKinds kinds, params string[] others)
        {
            this.name = name;
            this.kinds = kinds;
            File = ContentXml.Load(FOLDER + name);
            Layers = File.Elements(LAYER).Select(item => new BackgroundLayer(item)).ToList();

            RoomCell[,] cells = RoomFile.Read(File, name, VALUES, others.Append(LAYER).ToArray());
            tiles = new TileKind[cells.GetLength(0), cells.GetLength(1)];
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    ReadColumn(cells[column, row], column, row);
                }
            }
        }

        /// <summary>Reads a cell of the room.</summary>
        /// <param name="cell">Cell of the room file.</param>
        /// <param name="column">Column, from 0 on the left.</param>
        /// <param name="row">Row, from 0 at the top.</param>
        private void ReadColumn(RoomCell cell, int column, int row)
        {
            string type = cell.Tile;
            string item = cell.Get("item");
            string sprite = cell.Get("spriteType");
            Vector2 place = new Vector2(GetMiddle(column), (row + 1) * TileSize);

            tiles[column, row] = type != EMPTY_TILE ? Find(kinds.Tiles, type, column, row) : null;

            if (item != null)
            {
                Objects.Add(new RoomObject(Find(kinds.Objects, item, column, row), place, place.X, place.X));
            }

            if (sprite == HERO)
            {
                HeroPlace = place;
            }
            else if (sprite != null && kinds.Fighters.ContainsKey(sprite))
            {
                Fighters.Add(new EnemyFighter(kinds.Fighters[sprite], place));
            }
            else if (sprite != null)
            {
                ObjectKind kind = Find(kinds.Objects, sprite, column, row);
                bool isMoving = kind.Speed != 0;
                float from = isMoving ? GetMiddle((int)cell.GetNumber("fromColumn")) : place.X;
                float to = isMoving ? GetMiddle((int)cell.GetNumber("toColumn")) : place.X;
                Objects.Add(new RoomObject(kind, place, from, to));
            }
        }

        /// <summary>Finds a type among those of the game.</summary>
        /// <typeparam name="T">Kind of tile or of object.</typeparam>
        /// <param name="list">Kinds of the game.</param>
        /// <param name="type">Type to find.</param>
        /// <param name="column">Column of the cell, used in the error message.</param>
        /// <param name="row">Row of the cell, used in the error message.</param>
        /// <returns>The kind.</returns>
        /// <exception cref="InvalidDataException">If the type is unknown.</exception>
        private T Find<T>(Dictionary<string, T> list, string type, int column, int row)
        {
            if (list.ContainsKey(type) == false)
            {
                throw new InvalidDataException("Room " + name + ": unknown type '" + type + "' at row " + row + ", column " + column);
            }

            return list[type];
        }

        /// <summary>Gets the middle of a column.</summary>
        /// <param name="column">Column, from 0 on the left.</param>
        /// <returns>The coordinate, in pixels.</returns>
        private float GetMiddle(int column)
        {
            return column * TileSize + TileSize / 2;
        }

        /// <summary>Gets a tile.</summary>
        /// <param name="column">Column, from 0 on the left.</param>
        /// <param name="row">Row, from 0 at the top.</param>
        /// <returns>The kind of tile, null if it is empty or outside the room.</returns>
        public TileKind GetTile(int column, int row)
        {
            bool isInside = column >= 0 && column < Columns && row >= 0 && row < Rows;
            return isInside ? tiles[column, row] : null;
        }

        /// <summary>Gets the column or the row of a point.</summary>
        /// <param name="point">Coordinate in the room, in pixels.</param>
        /// <returns>The index of the tile.</returns>
        public int GetIndex(float point)
        {
            return (int)MathF.Floor(point / TileSize);
        }

        /// <summary>Tells if a point is inside a solid tile.</summary>
        /// <param name="x">Horizontal coordinate, in pixels.</param>
        /// <param name="y">Vertical coordinate, in pixels.</param>
        /// <returns>True for a wall or a floor.</returns>
        public bool IsSolid(float x, float y)
        {
            TileKind tile = GetTile(GetIndex(x), GetIndex(y));
            return tile != null && tile.IsSolid;
        }

        /// <summary>Tells if a tile is a ladder.</summary>
        /// <param name="column">Column, from 0 on the left.</param>
        /// <param name="row">Row, from 0 at the top.</param>
        /// <returns>True for a ladder.</returns>
        public bool IsLadder(int column, int row)
        {
            TileKind tile = GetTile(column, row);
            return tile != null && tile.IsLadder;
        }

        /// <summary>Moves the objects.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        public virtual void Update(float elapsed)
        {
            foreach (RoomObject item in Objects)
            {
                item.Update(elapsed);
            }
        }
    }
}
