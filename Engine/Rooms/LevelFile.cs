using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Level written in a file: its rooms, side by side. A game can add its own values.</summary>
    [XmlRoot("Level")]
    public class LevelFile
    {
        public RoomRow[] rows = Array.Empty<RoomRow>();

        /// <summary>Index of the room where the level starts.</summary>
        public int startroom;

        /// <summary>Reads a level.</summary>
        /// <typeparam name="T">Class of the levels of the game.</typeparam>
        /// <param name="path">Path of the file, from the folder of the game.</param>
        /// <returns>The level.</returns>
        public static T Load<T>(string path) where T : LevelFile
        {
            using (Stream stream = TitleContainer.OpenStream(path))
            {
                return (T)new XmlSerializer(typeof(T)).Deserialize(stream);
            }
        }

        /// <summary>Creates the rooms of the level, by rows, and puts them in a grid.</summary>
        /// <typeparam name="T">Class of the rooms of the game.</typeparam>
        /// <param name="grid">Grid to fill.</param>
        /// <param name="create">Creates a room, or gives null to leave its place empty.</param>
        /// <returns>The rooms created.</returns>
        public List<T> CreateRooms<T>(RoomGrid<T> grid, Func<RoomColumn, T> create) where T : class
        {
            List<T> rooms = new List<T>();
            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].columns.Length; x++)
                {
                    RoomColumn column = rows[y].columns[x];
                    T room = string.IsNullOrEmpty(column.FilePath) ? null : create(column);
                    if (room != null)
                    {
                        rooms.Add(room);
                        grid.Add(room, x, y);
                    }
                }
            }

            return rooms;
        }
    }

    /// <summary>Row of rooms of a level.</summary>
    public class RoomRow
    {
        public RoomColumn[] columns = Array.Empty<RoomColumn>();
    }

    /// <summary>Place of a room in a level.</summary>
    public class RoomColumn
    {
        public int RoomIndex = 1;
        public int roomType = 0;
        public bool RoomStart;

        /// <summary>Name of the room file, empty if there is no room.</summary>
        public string FilePath = string.Empty;
    }
}
