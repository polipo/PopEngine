using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>What happens to the hero at the edges of a room.</summary>
    public enum RoomExit
    {
        None,
        NextRoom,
        Fallen
    }

    /// <summary>Rooms of a level, with the one where the hero is.</summary>
    /// <typeparam name="T">Class of the rooms of the game.</typeparam>
    public class PlatformLevel<T> where T : TileRoom
    {
        private const string LEVEL_FOLDER = "Content/Levels/";

        private readonly RoomGrid<T> grid = new RoomGrid<T>(null);

        public List<T> Rooms { get; private set; }
        public T Room { get; private set; }

        /// <summary>Place where the hero came into the room.</summary>
        public Vector2 Entrance { get; private set; }

        /// <summary>Loads the rooms of a level and joins those that are side by side.</summary>
        /// <param name="name">Name of the level file.</param>
        /// <param name="create">Creates a room from the name of its file.</param>
        /// <exception cref="InvalidDataException">If the start room is missing or does not hold the hero.</exception>
        public PlatformLevel(string name, Func<string, T> create)
        {
            LevelFile level = LevelFile.Load<LevelFile>(LEVEL_FOLDER + name);
            Dictionary<T, int> indexes = new Dictionary<T, int>();
            Rooms = level.CreateRooms(grid, column =>
            {
                T room = create(column.FilePath);
                indexes.Add(room, column.RoomIndex);
                return room;
            });
            Room = Rooms.LastOrDefault(room => indexes[room] == level.startroom);

            if (Room == null || Room.HeroPlace == null)
            {
                throw new InvalidDataException("Level " + name + ": the start room " + level.startroom + " is missing or has no hero");
            }

            Entrance = Room.HeroPlace.Value;
        }

        /// <summary>Takes the hero to the room beside when he goes out of this one.</summary>
        /// <param name="hero">Hero to follow.</param>
        /// <returns>What happened: he can also fall out of the level.</returns>
        public RoomExit Follow(PlatformCharacter hero)
        {
            Vector2 place = hero.Position;
            T left = grid.GetLeft(Room);
            T right = grid.GetRight(Room);
            T up = grid.GetUp(Room);
            T down = grid.GetDown(Room);

            if (place.X < 0 && left != null)
            {
                Room = left;
                return Enter(hero, new Vector2(place.X + Room.Width, place.Y));
            }

            if (place.X >= Room.Width && right != null)
            {
                place.X -= Room.Width;
                Room = right;
                return Enter(hero, place);
            }

            if (place.Y < 0 && up != null)
            {
                Room = up;
                return Enter(hero, new Vector2(place.X, place.Y + Room.Height));
            }

            if (place.Y < 0 && hero.State == PlatformCharacter.CLIMB)
            {
                // The ladder ends here, without a room above
                hero.PlaceAt(new Vector2(place.X, 0));
                return RoomExit.None;
            }

            if (place.Y >= Room.Height && down != null)
            {
                place.Y -= Room.Height;
                Room = down;
                return Enter(hero, place);
            }

            if (place.X < 0 || place.X >= Room.Width)
            {
                // The world ends here
                hero.EnterRoom(new Vector2(MathHelper.Clamp(place.X, 0, Room.Width - 1), place.Y));
                return RoomExit.None;
            }

            return place.Y - hero.Bounds.Height > Room.Height ? RoomExit.Fallen : RoomExit.None;
        }

        /// <summary>Puts the hero in the current room; he comes back here if he dies.</summary>
        /// <param name="hero">Hero to move.</param>
        /// <param name="place">Middle of the feet.</param>
        /// <returns>Always the change of room.</returns>
        private RoomExit Enter(PlatformCharacter hero, Vector2 place)
        {
            hero.EnterRoom(place);
            Entrance = place;
            return RoomExit.NextRoom;
        }
    }
}
