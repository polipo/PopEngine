using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using System.IO;

namespace PrinceGame
{
    public class Maze
    {
        private const int FIRST_GATE_PLATE = 502;
        private const string BLOCK_ROOM_FILE = "MAP_blockroom.xml";
        private const int DEFAULT_LIVE_POINTS = 3;
        private const int FALLING_EXIT_LEVEL = 6;
        private const int FALLING_EXIT_ROOM = 1;
        private const int CHECKPOINT_ROOM = 2;
        private const int CHECKPOINT_COLUMN = 6;
        private const int CHECKPOINT_LOOSE_ROOM = 7;
        private const int CHECKPOINT_LOOSE_COLUMN = 4;
        private const int FALLING_START_LEVEL = 1;

        // The seventh level starts above this room: the prince is seen falling into the one below
        private const int FALLING_ENTRY_LEVEL = 7;
        private const int FALLING_ENTRY_ROOM = 17;
        private const int RUNNING_START_LEVEL = 13;
        private const int ROOM_ROWS = 3;
        private const int ROOM_COLUMNS = 10;

        // Level content.        
        public GraphicsDevice graphicsDevice;
        public ContentManager content;
        public List<Level> levels = new List<Level>();
        public List<RoomNew> rooms = new List<RoomNew>();

        public Player player;
        public List<Sprite> sprites = new List<Sprite>();

        public int levelindex;
        private int startLivePoints = DEFAULT_LIVE_POINTS;
        private bool hasCheckpoint;

        /// <summary>Special events of the current level.</summary>
        public LevelEvents Events { get; private set; }

        /// <summary>Paints the guards and the shadow.</summary>
        public SpritePainter Painter { get; private set; }

        private RoomNew blockRoom;
        private RoomGrid<RoomNew> grid;

        /// <summary>Images and sounds of the game, each one read the first time it is needed.</summary>
        public static ContentManager Resources { get; private set; }

        public string Currentlevelname;

        private void PopNet()
	{
		DirectoryInfo files = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, PrinceScreen.CONFIG_PATH_CONTENT, PrinceScreen.CONFIG_PATH_LEVELS));

		foreach (FileInfo f in files.GetFiles()) {
			levels.Add(LevelFile.Load<Level>(Path.Combine(PrinceScreen.CONFIG_PATH_CONTENT, PrinceScreen.CONFIG_PATH_LEVELS, f.Name)));
		}
	}

        /// <summary>Loads the rooms, enemies and player of the current level only.</summary>
        private void LoadLevel()
        {
            Level level = CurrentLevel();

            rooms.Clear();
            sprites.Clear();

            // Every tile, block room included, is loaded with the graphics of the level
            PrinceScreen.CONFIG_TILES[0] = ("Tiles/" + level.tileset + "/").ToUpper();
            SequenceContent.SetFolder("CONFIG_tiles", PrinceScreen.CONFIG_TILES[0]);
            blockRoom = new RoomNew(this, Path.Combine(PrinceScreen.CONFIG_PATH_CONTENT, PrinceScreen.CONFIG_PATH_ROOMS, BLOCK_ROOM_FILE), 1, 0);
            grid = new RoomGrid<RoomNew>(blockRoom);

            rooms.AddRange(level.CreateRooms(grid, CreateRoom));

            foreach (PlateLink link in level.links)
            {
                CheckLink(level, link);
            }
        }

        /// <summary>Loads a room of the level.</summary>
        /// <param name="column">Place of the room in the level file.</param>
        /// <returns>The room, null for the room of solid blocks: the grid already gives it where there is none.</returns>
        private RoomNew CreateRoom(RoomColumn column)
        {
            if (column.FilePath == BLOCK_ROOM_FILE)
            {
                return null;
            }

            RoomNew room = new RoomNew(this, Path.Combine(PrinceScreen.CONFIG_PATH_CONTENT, PrinceScreen.CONFIG_PATH_ROOMS, column.FilePath), column.RoomIndex, column.roomType);
            room.roomStart = column.RoomStart;
            room.roomName = column.FilePath;
            return room;
        }

        /// <summary>Checks that a link of the level file matches the tiles of its rooms.</summary>
        /// <param name="level">Level that holds the link.</param>
        /// <param name="link">Link to check.</param>
        /// <exception cref="InvalidDataException">If the plate or its target is not the expected tile.</exception>
        private void CheckLink(Level level, PlateLink link)
        {
            Enumeration.TileType plateType = link.Action == LinkAction.close ? Enumeration.TileType.closeplate : Enumeration.TileType.pressplate;
            CheckTile(level, "Plate", link.Plate, plateType);
            CheckTile(level, "Target", link.Target, link.Target.Type);
        }

        /// <summary>Checks the type of the tile named by a link.</summary>
        /// <param name="level">Level that holds the link.</param>
        /// <param name="element">Name of the element of the link, used in the error message.</param>
        /// <param name="place">Place of the tile.</param>
        /// <param name="expected">Type the tile must have.</param>
        /// <exception cref="InvalidDataException">If the tile does not exist or has another type.</exception>
        private void CheckTile(Level level, string element, TilePlace place, Enumeration.TileType expected)
        {
            RoomNew room = FindRoom(place.Room);
            bool isInside = room != null && place.Row >= 0 && place.Row < ROOM_ROWS && place.Column >= 0 && place.Column < ROOM_COLUMNS;

            if (isInside == false || room.GetTile(place.Column, place.Row).Type != expected)
            {
                throw new InvalidDataException("Level " + level.levelIndex + ": " + element + " room=" + place.Room + " row=" + place.Row + " column=" + place.Column + " is not a " + expected);
            }
        }

        public Maze(GraphicsDevice GraphicsDevice__1, ContentManager contentmanager)
        {
            content = contentmanager;
            graphicsDevice = GraphicsDevice__1;
            levelindex = 1;
            Resources = contentmanager;
            Painter = new SpritePainter(contentmanager);
            SetSequenceContent();

            PopNet();
        }



        /// <summary>Tells the sequences where the images and the sounds of Prince are.</summary>
        private static void SetSequenceContent()
        {
            SequenceContent.Resources = Resources;
            SequenceContent.Sounds = PrinceScreen.CONFIG_SOUNDS;
            SequenceContent.SetFolder("CONFIG_sprite_kid", PrinceScreen.CONFIG_SPRITE_KID);
            SequenceContent.SetFolder("CONFIG_sprite_guard", PrinceScreen.CONFIG_SPRITE_GUARD);
            SequenceContent.SetFolder("CONFIG_sprite_fat", PrinceScreen.CONFIG_SPRITE_FAT);
            SequenceContent.SetFolder("CONFIG_sprite_jaffar", "Sprites/Vizier/dos/");
            SequenceContent.SetFolder("CONFIG_sprite_skeleton", PrinceScreen.CONFIG_SPRITE_SKELETON);
            SequenceContent.SetFolder("CONFIG_sprite_serpent", PrinceScreen.CONFIG_SPRITE_SERPENT);
            SequenceContent.SetFolder("CONFIG_sprite_effects", PrinceScreen.CONFIG_SPRITE_EFFECTS);
            SequenceContent.SetFolder("CONFIG_tiles", PrinceScreen.CONFIG_TILES[0]);
            SequenceContent.SetFolder("CONFIG_items", PrinceScreen.CONFIG_ITEMS);
        }

        public Level CurrentLevel()
        {
            foreach (Level l in levels)
            {
                Enumeration.LevelName levelName = (Enumeration.LevelName)Enum.Parse(typeof(Enumeration.LevelName), levelindex.ToString());
                if (l.levelIndex == levelindex)
                {
                    Currentlevelname = Enum.GetName(typeof(Enumeration.LevelName), l.levelIndex);

                    return l;
                }
            }

            return null;
        }

        public void NextLevel()
        {
            if (levelindex < levels.Count)
            {
                ChangeLevel(levelindex + 1);
            }
        }

        public void PreviousLevel()
        {
            if (levelindex > 1)
            {
                ChangeLevel(levelindex - 1);
            }
        }

        /// <summary>Starts the given level, keeping the life points gained so far.</summary>
        /// <param name="newLevelIndex">Index of the level to start.</param>
        private void ChangeLevel(int newLevelIndex)
        {
            startLivePoints = player.LivePoints;
            levelindex = newLevelIndex;
            hasCheckpoint = false;
            StartLevel();
            StartMoving();
        }

        /// <summary>Makes the prince enter the level: he falls, runs or turns.</summary>
        private void StartMoving()
        {
            if (levelindex == RUNNING_START_LEVEL)
            {
                player.StartRunning();
            }
            else if (levelindex != FALLING_START_LEVEL)
            {
                // He looks back, then turns to the side written in the room
                player.flip = player.flip == SpriteEffects.None ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                player.Turn();
            }
        }

        /// <summary>Makes the guard who fights near the side of a room follow the prince.</summary>
        /// <param name="from">Room the prince leaves.</param>
        /// <param name="to">Room the prince enters, on the left or on the right.</param>
        /// <param name="shift">Pixels between the two rooms.</param>
        public void FollowPrince(RoomNew from, RoomNew to, int shift)
        {
            Guard guard = sprites.OfType<Guard>().FirstOrDefault(item => item.SpriteRoom == from && item.CanFollow(shift > 0));
            if (guard == null || rooms.Contains(to) == false || sprites.OfType<Enemy>().Any(item => item.SpriteRoom == to && item.IsAlive))
            {
                return;
            }

            guard.SpriteRoom = to;
            guard.Position.X += shift;
        }

        /// <summary>Reloads the current level and plays its opening music.</summary>
        public void RestartLevel()
        {
            StartLevel();
            StartMoving();
            PlayStartMusic();
        }

        /// <summary>Plays the music that opens a level.</summary>
        public void PlayStartMusic()
        {
            SequenceContent.PlaySound("PRESENTATION");
        }

        /// <summary>Loads the current level and puts the player at its start position.</summary>
        private void StartLevel()
        {
            LoadLevel();

            // In the original game the sword is found during the first level
            player.Sword = levelindex > 1;
            player.LivePoints = startLivePoints;
            player.Energy = startLivePoints;

            // In the original game the gate beside the start closes while the prince falls in
            if (levelindex == 1)
            {
                CloseTargets(FIRST_GATE_PLATE);
            }

            if (hasCheckpoint)
            {
                StartFromCheckpoint();
            }

            if (levelindex == FALLING_ENTRY_LEVEL && player.SpriteRoom.roomIndex == FALLING_ENTRY_ROOM)
            {
                player.EnterRoomBelow(DownRoom(player.SpriteRoom));
            }

            Events = new LevelEvents(this);
        }

        /// <summary>Makes the level restart from its checkpoint, with the life points gained so far.</summary>
        public void SetCheckpoint()
        {
            hasCheckpoint = true;
            startLivePoints = player.LivePoints;
        }

        /// <summary>Moves the player to the checkpoint and removes the loose floor already crossed.</summary>
        private void StartFromCheckpoint()
        {
            Vector2 position = RoomNew.GetSpritePosition(CHECKPOINT_COLUMN, 0);
            player.SpriteRoom = FindRoom(CHECKPOINT_ROOM);
            player.Position.X = position.X;
            player.Position.Y = position.Y;
            player.flip = SpriteEffects.None;
            FindRoom(CHECKPOINT_LOOSE_ROOM).SubsTile(new Vector2(CHECKPOINT_LOOSE_COLUMN, 0), Enumeration.TileType.space);
        }

        /// <summary>Tells if falling out of a room ends the level.</summary>
        /// <param name="room">Room the player falls from.</param>
        /// <returns>True if the next level starts.</returns>
        public bool IsFallingExit(RoomNew room)
        {
            return levelindex == FALLING_EXIT_LEVEL && room.roomIndex == FALLING_EXIT_ROOM;
        }

        /// <summary>Tells if the exit of the level is open.</summary>
        /// <returns>True if at least one exit is open.</returns>
        public bool IsExitOpen()
        {
            return GetTiles(Enumeration.TileType.exit).Any(tile => ((Exit)tile).IsOpen);
        }

        /// <summary>Opens the gates and exits controlled by the given plate.</summary>
        /// <param name="plate">Number of the pressure plate.</param>
        public void OpenTargets(int plate)
        {
            foreach (Gate gate in GetTiles(Enumeration.TileType.gate))
            {
                if (IsLinked(plate, gate.switchButton))
                {
                    gate.Open();
                }
            }

            foreach (Exit exit in GetTiles(Enumeration.TileType.exit))
            {
                if (IsLinked(plate, exit.switchButton))
                {
                    exit.Open();
                }
            }
        }

        /// <summary>Closes the gates controlled by the given plate.</summary>
        /// <param name="plate">Number of the pressure plate.</param>
        public void CloseTargets(int plate)
        {
            foreach (Gate gate in GetTiles(Enumeration.TileType.gate))
            {
                if (IsLinked(plate, gate.switchButton))
                {
                    gate.CloseFast();
                }
            }
        }

        /// <summary>Checks if a plate controls a gate or an exit.</summary>
        /// <param name="plate">Number of the pressure plate.</param>
        /// <param name="target">Number of the gate or exit.</param>
        /// <returns>True if they share the same number or the level links them.</returns>
        private bool IsLinked(int plate, int target)
        {
            if (plate == 0 || target == 0)
            {
                return false;
            }

            return plate == target || CurrentLevel().links.Any(link => link.Plate.Number == plate && link.Target.Number == target);
        }

        public List<Tile> GetTiles(Enumeration.TileType tileType)
        {
            List<Tile> list = new List<Tile>();
            foreach (RoomNew r in rooms)
            {
                foreach (Tile t in r.GetTiles(tileType))
                {
                    list.Add(t);
                }
            }
            return list;
        }

        /// <summary>Gets the room on the left.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room, or the room of solid blocks if there is none.</returns>
        public RoomNew LeftRoom(RoomNew room)
        {
            return grid.GetLeft(room);
        }

        /// <summary>Gets the room below.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room, or the room of solid blocks if there is none.</returns>
        public RoomNew DownRoom(RoomNew room)
        {
            return grid.GetDown(room);
        }

        /// <summary>Gets the room on the right.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room, or the room of solid blocks if there is none.</returns>
        public RoomNew RightRoom(RoomNew room)
        {
            return grid.GetRight(room);
        }

        /// <summary>Gets the room above.</summary>
        /// <param name="room">Room to start from.</param>
        /// <returns>The room, or the room of solid blocks if there is none.</returns>
        public RoomNew UpRoom(RoomNew room)
        {
            return grid.GetUp(room);
        }

        public RoomNew NextRoom(RoomNew room)
        {
            int c = room.roomIndex;

            if (c != 0)
            {
                c = System.Threading.Interlocked.Increment(ref c);
            }

            foreach (RoomNew r in rooms)
            {
                if (r.roomIndex == c)
                {
                    return r;
                }
            }

            return blockRoom;
        }

        public RoomNew PreviuosRoom(RoomNew room)
        {
            int c = room.roomIndex;

            if (c != 0)
            {
                c = System.Threading.Interlocked.Decrement(ref c);
            }
            else if (c == 0)
            {
                c = System.Threading.Interlocked.Increment(ref c);
            }

            foreach (RoomNew r in rooms)
            {
                if (r.roomIndex == c)
                {
                    return r;
                }
            }

            return blockRoom;
        }

        public RoomNew RoomGet(RoomNew room)
        {
            int c = room.roomIndex;

            if (c == 0)
            {
                c = 1;
            }

            foreach (RoomNew r in rooms)
            {
                if (r.roomIndex == c)
                {
                    return r;
                }
            }

            return blockRoom;
        }

        public RoomNew FindRoom(int roomIndex)
	{
		foreach (RoomNew r in rooms) {
			if (r.roomIndex == roomIndex) {
				return r;
			}
		}
		return null;
	}
    }
}
