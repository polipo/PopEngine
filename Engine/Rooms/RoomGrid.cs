using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Rooms of a level, side by side on a grid.</summary>
    /// <typeparam name="T">Class of the rooms of the game.</typeparam>
    public class RoomGrid<T> where T : class
    {
        private readonly Dictionary<Point, T> rooms = new Dictionary<Point, T>();
        private readonly Dictionary<T, Point> places = new Dictionary<T, Point>();
        private readonly T outside;

        /// <summary>Creates an empty grid.</summary>
        /// <param name="outside">Room found where there is none, null for nothing.</param>
        public RoomGrid(T outside)
        {
            this.outside = outside;
        }

        /// <summary>Puts a room in the grid.</summary>
        /// <param name="room">Room to add.</param>
        /// <param name="column">Column, from 0 on the left.</param>
        /// <param name="row">Row, from 0 at the top.</param>
        public void Add(T room, int column, int row)
        {
            Point place = new Point(column, row);
            rooms.Add(place, room);
            places.Add(room, place);
        }

        /// <summary>Gets the room on the left.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room beside, or the outside.</returns>
        public T GetLeft(T room)
        {
            return GetBeside(room, new Point(-1, 0));
        }

        /// <summary>Gets the room on the right.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room beside, or the outside.</returns>
        public T GetRight(T room)
        {
            return GetBeside(room, new Point(1, 0));
        }

        /// <summary>Gets the room above.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room above, or the outside.</returns>
        public T GetUp(T room)
        {
            return GetBeside(room, new Point(0, -1));
        }

        /// <summary>Gets the room below.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room below, or the outside.</returns>
        public T GetDown(T room)
        {
            return GetBeside(room, new Point(0, 1));
        }

        /// <summary>Gets the room at a distance from another one.</summary>
        /// <param name="room">Room to start from.</param>
        /// <param name="distance">Columns and rows of distance.</param>
        /// <returns>The room, or the outside.</returns>
        private T GetBeside(T room, Point distance)
        {
            if (places.ContainsKey(room) == false || rooms.ContainsKey(places[room] + distance) == false)
            {
                return outside;
            }

            return rooms[places[room] + distance];
        }
    }
}
