using System;
using System.IO;
using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Cell of a room as written in its file.</summary>
    public class RoomCell
    {
        private readonly string place;
        private readonly XElement details;

        /// <summary>Type of the tile.</summary>
        public string Tile { get; private set; }

        /// <summary>State of the tile, null if it is not written.</summary>
        public string State { get; private set; }

        /// <summary>Creates a cell.</summary>
        /// <param name="text">Type of the tile, followed by its state after a colon if it has one.</param>
        /// <param name="details">Cell element with the other values, null if there is none.</param>
        /// <param name="place">Room, row and column, used in the error messages.</param>
        public RoomCell(string text, XElement details, string place)
        {
            string[] parts = text.Split(':', 2);
            Tile = parts[0];
            State = parts.Length > 1 ? parts[1] : null;
            this.details = details;
            this.place = place;
        }

        /// <summary>Gets a value of the cell.</summary>
        /// <param name="name">Name of the value.</param>
        /// <returns>The text, null if the cell does not have it.</returns>
        public string Get(string name)
        {
            return details != null ? (string)details.Attribute(name) : null;
        }

        /// <summary>Gets a number of the cell.</summary>
        /// <param name="name">Name of the value.</param>
        /// <param name="missing">Number used if the cell does not have it.</param>
        /// <returns>The number.</returns>
        public float GetNumber(string name, float missing)
        {
            return Get(name) != null ? (float)details.Attribute(name) : missing;
        }

        /// <summary>Gets a number that must be present.</summary>
        /// <param name="name">Name of the value.</param>
        /// <returns>The number.</returns>
        /// <exception cref="InvalidDataException">If the cell does not have it.</exception>
        public float GetNumber(string name)
        {
            if (Get(name) == null)
            {
                throw new InvalidDataException(place + ": missing '" + name + "'");
            }

            return GetNumber(name, 0);
        }

        /// <summary>Turns a text of the cell into a value of the game.</summary>
        /// <typeparam name="T">List of the values.</typeparam>
        /// <param name="text">Text of the cell, null if it is not written.</param>
        /// <param name="missing">Value used if the text is not written.</param>
        /// <returns>The value.</returns>
        /// <exception cref="InvalidDataException">If the text is not a value of the list.</exception>
        public T Parse<T>(string text, T missing) where T : struct, Enum
        {
            if (text == null)
            {
                return missing;
            }

            if (Enum.IsDefined(typeof(T), text) == false)
            {
                throw new InvalidDataException(place + ": unknown value '" + text + "'");
            }

            return Enum.Parse<T>(text);
        }
    }
}
