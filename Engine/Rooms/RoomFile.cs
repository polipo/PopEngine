using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Reads the cells of a room file.</summary>
    /// <remarks>
    /// A Row element holds the tiles of a row, separated by spaces: "floor block:brick space".
    /// The other values of a tile are in a Cell element, with row and column counted from 0.
    /// </remarks>
    public static class RoomFile
    {
        private const string ROW = "Row";
        private const string CELL = "Cell";
        private static readonly string[] PLACE = { "row", "column" };

        /// <summary>Reads the cells of a room.</summary>
        /// <param name="path">Path of the file, from the folder of the game.</param>
        /// <param name="values">Names of the values that the game writes in a Cell element.</param>
        /// <returns>The cells, by column and row.</returns>
        /// <exception cref="InvalidDataException">If the file is wrong.</exception>
        public static RoomCell[,] Load(string path, string[] values)
        {
            using (Stream stream = TitleContainer.OpenStream(path))
            {
                return Read(XElement.Load(stream), Path.GetFileName(path), values);
            }
        }

        /// <summary>Reads the cells of a room already open.</summary>
        /// <param name="file">Root element of the file.</param>
        /// <param name="name">Name of the room, used in the error messages.</param>
        /// <param name="values">Names of the values that the game writes in a Cell element.</param>
        /// <param name="others">Names of the other elements read by the game.</param>
        /// <returns>The cells, by column and row.</returns>
        /// <exception cref="InvalidDataException">If an element is unknown, a row has a wrong length or a cell is outside the room.</exception>
        public static RoomCell[,] Read(XElement file, string name, string[] values, params string[] others)
        {
            XElement unknown = file.Elements().FirstOrDefault(item => item.Name != ROW && item.Name != CELL && others.Contains(item.Name.LocalName) == false);
            if (unknown != null)
            {
                throw new InvalidDataException("Room " + name + ": unknown element '" + unknown.Name + "'");
            }

            List<string[]> rows = file.Elements(ROW).Select(row => row.Value.Split((char[])null, StringSplitOptions.RemoveEmptyEntries)).ToList();
            if (rows.Count == 0 || rows[0].Length == 0)
            {
                throw new InvalidDataException("Room " + name + " has no rows");
            }

            XElement[,] details = ReadDetails(file, name, values, rows[0].Length, rows.Count);
            RoomCell[,] cells = new RoomCell[rows[0].Length, rows.Count];
            for (int row = 0; row < rows.Count; row++)
            {
                if (rows[row].Length != rows[0].Length)
                {
                    throw new InvalidDataException("Room " + name + ": row " + row + " has " + rows[row].Length + " tiles instead of " + rows[0].Length);
                }

                for (int column = 0; column < rows[row].Length; column++)
                {
                    cells[column, row] = new RoomCell(rows[row][column], details[column, row], "Room " + name + ", row " + row + ", column " + column);
                }
            }

            return cells;
        }

        /// <summary>Puts the Cell elements in their places.</summary>
        /// <param name="file">Root element of the file.</param>
        /// <param name="name">Name of the room, used in the error messages.</param>
        /// <param name="values">Names of the values that a cell can have.</param>
        /// <param name="columns">Columns of the room.</param>
        /// <param name="rows">Rows of the room.</param>
        /// <returns>The elements by column and row, null where there is none.</returns>
        /// <exception cref="InvalidDataException">If a cell has an unknown value, is outside the room or is written twice.</exception>
        private static XElement[,] ReadDetails(XElement file, string name, string[] values, int columns, int rows)
        {
            XElement[,] details = new XElement[columns, rows];
            foreach (XElement cell in file.Elements(CELL))
            {
                int column = (int)ContentXml.Get(cell, "column");
                int row = (int)ContentXml.Get(cell, "row");
                bool isInside = column >= 0 && column < columns && row >= 0 && row < rows;

                if (isInside == false || details[column, row] != null || cell.Attributes().Any(item => PLACE.Contains(item.Name.LocalName) == false && values.Contains(item.Name.LocalName) == false))
                {
                    throw new InvalidDataException("Room " + name + ": cell outside the room, written twice or with an unknown value: " + cell);
                }

                details[column, row] = cell;
            }

            return details;
        }
    }
}
