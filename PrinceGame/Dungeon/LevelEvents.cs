using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Special events of the levels, with rooms and timing of the DOS version.</summary>
    public class LevelEvents
    {
        private const float TICKS_PER_SECOND = 12f;

        private const int SKELETON_LEVEL = 3;
        private const int SKELETON_ROOM = 1;
        private const int SKELETON_COLUMN = 5;
        private const int SKELETON_ROW = 1;
        private const int SKELETON_FALL_ROOM = 3;
        private const float SKELETON_FALL_SPEED = 500f;
        private const int CHECKPOINT_EXIT_ROOM = 7;

        private const int MOUSE_LEVEL = 8;
        private const int MOUSE_ROOM = 16;
        private const int MOUSE_PLATE_COLUMN = 7;
        private const float MOUSE_DELAY = 150 / TICKS_PER_SECOND;
        private const int MOUSE_START = 200;
        private const int MOUSE_TURN = 166;
        private const int MOUSE_FLOOR = 55;

        private const int TOWER_LEVEL = 12;
        private const int TOWER_EXIT_ROOM = 23;
        private const int HIDDEN_FLOOR_ROOM = 2;
        private const int HIDDEN_FLOOR_NEXT_ROOM = 13;
        private const int HIDDEN_FLOOR_FIRST_COLUMN = 6;

        private const int JAFFAR_LEVEL = 13;
        private const int JAFFAR_ROOM = 1;
        private const int JAFFAR_LIVES = 6;
        private const int JAFFAR_EXIT_PLATE = 2400;
        private const float JAFFAR_WAIT = 28 / TICKS_PER_SECOND;
        private const float VICTORY_FLASH = 18 / TICKS_PER_SECOND;
        private const float FLASHES_PER_SECOND = 3f;
        private const float FALLING_FLOOR_DELAY = 15 / TICKS_PER_SECOND;
        private static readonly int[] FALLING_FLOOR_ROOMS = { 23, 16 };

        private readonly Maze maze;
        private readonly Random random = new Random();
        private RoomNew lastRoom;
        private Skeleton skeleton;
        private Guard jaffar;
        private bool isJaffarMet;
        private bool isJaffarExitOpen;
        private SceneActor mouse;
        private bool isMouseLeaving;
        private bool isMouseGone;
        private float mouseWait;
        private float mouseTicks;
        private float flashSeconds;

        /// <summary>True once Jaffar is dead.</summary>
        public bool IsJaffarDead { get; private set; }

        /// <summary>True while the background is lit by the death of Jaffar.</summary>
        public bool IsFlashing
        {
            get { return flashSeconds > 0 && (int)(flashSeconds * FLASHES_PER_SECOND * 2) % 2 == 0; }
        }

        /// <summary>Prepares the events of the level just loaded.</summary>
        /// <param name="maze">Maze with the level.</param>
        public LevelEvents(Maze maze)
        {
            this.maze = maze;

            if (maze.levelindex == JAFFAR_LEVEL)
            {
                jaffar = maze.sprites.OfType<Guard>().FirstOrDefault(guard => guard.SpriteRoom.roomIndex == JAFFAR_ROOM);
            }

            if (jaffar != null)
            {
                jaffar.LivePoints = JAFFAR_LIVES;
                jaffar.Energy = JAFFAR_LIVES;
                jaffar.WaitSeconds = JAFFAR_WAIT;
                jaffar.DressAsJaffar();
            }
        }

        /// <summary>Runs the events of the current level.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public void Update(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            RoomNew room = maze.player.SpriteRoom;
            RoomNew previousRoom = lastRoom;
            lastRoom = room;

            switch (maze.levelindex)
            {
                case SKELETON_LEVEL:
                    UpdateSkeleton(room, elapsed);

                    if (room != previousRoom && previousRoom != null && previousRoom.roomIndex == CHECKPOINT_EXIT_ROOM && maze.LeftRoom(previousRoom) == room)
                    {
                        maze.SetCheckpoint();
                    }

                    break;

                case MOUSE_LEVEL:
                    UpdateMouse(room, elapsed);
                    break;

                case TOWER_LEVEL:
                    ShowHiddenFloor(room);

                    if (room.roomIndex == TOWER_EXIT_ROOM)
                    {
                        maze.NextLevel();
                    }

                    break;

                case JAFFAR_LEVEL:
                    if (room != previousRoom)
                    {
                        EnterJaffarRoom(room);
                    }

                    UpdateJaffar(elapsed);
                    break;
            }
        }

        /// <summary>Draws the characters that belong to the events.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (mouse != null && maze.player.SpriteRoom.roomIndex == MOUSE_ROOM)
            {
                mouse.Draw(spriteBatch, maze.content);
            }
        }

        /// <summary>Wakes the skeleton when the exit is open, and moves it to the room below if it falls.</summary>
        /// <param name="room">Room of the prince.</param>
        /// <param name="elapsed">Seconds since the last update.</param>
        private void UpdateSkeleton(RoomNew room, float elapsed)
        {
            if (skeleton == null)
            {
                int column = GetColumn(maze.player);

                if (room.roomIndex == SKELETON_ROOM && maze.IsExitOpen() && (column == 2 || column == 3))
                {
                    room.SubsTile(new Vector2(SKELETON_COLUMN, SKELETON_ROW), Enumeration.TileType.floor);
                    skeleton = new Skeleton(room, RoomNew.GetSpritePosition(SKELETON_COLUMN, SKELETON_ROW), maze.graphicsDevice, SpriteEffects.None);
                    skeleton.Arise();
                    maze.sprites.Add(skeleton);
                    PlaySound("SKEL ALIVE");
                }

                return;
            }

            if (skeleton.SpriteRoom.roomIndex != SKELETON_ROOM)
            {
                return;
            }

            bool isFalling = skeleton.Position.Y > RoomNew.GetSpritePosition(SKELETON_COLUMN, SKELETON_ROW).Y;

            if (isFalling || skeleton.SpriteRoom.GetCollision(GetColumn(skeleton), SKELETON_ROW) == Enumeration.TileCollision.Passable)
            {
                skeleton.Position.Y += SKELETON_FALL_SPEED * elapsed;
            }

            if (skeleton.Position.Y > RoomNew.BOTTOM_LIMIT)
            {
                Vector2 position = RoomNew.GetSpritePosition(SKELETON_COLUMN, SKELETON_ROW);
                skeleton.SpriteRoom = maze.FindRoom(SKELETON_FALL_ROOM);
                skeleton.Position.X = position.X;
                skeleton.Position.Y = position.Y;
            }
        }

        /// <summary>Sends the mouse to press the plate that frees the prince.</summary>
        /// <param name="room">Room of the prince.</param>
        /// <param name="elapsed">Seconds since the last update.</param>
        private void UpdateMouse(RoomNew room, float elapsed)
        {
            if (room.roomIndex != MOUSE_ROOM || isMouseGone || maze.IsExitOpen() == false)
            {
                return;
            }

            if (mouse == null)
            {
                mouseWait += elapsed;

                if (mouseWait >= MOUSE_DELAY)
                {
                    mouse = new SceneActor("Mouse", MOUSE_START, MOUSE_FLOOR, false, "scurry");
                }

                return;
            }

            mouseTicks += elapsed * TICKS_PER_SECOND;

            while (mouseTicks >= 1)
            {
                mouseTicks--;
                mouse.Advance();
            }

            if (mouse.X < MOUSE_TURN)
            {
                ((PressPlate)room.GetTile(MOUSE_PLATE_COLUMN, 0)).Press();

                if (isMouseLeaving == false)
                {
                    isMouseLeaving = true;
                    mouse.Play("leave");
                }
            }
            else if (isMouseLeaving && mouse.X >= MOUSE_START)
            {
                mouse = null;
                isMouseGone = true;
            }
        }

        /// <summary>Makes the invisible floor of the tower appear under the feet of the prince.</summary>
        /// <param name="room">Room of the prince.</param>
        /// <remarks>In the DOS version this happens only after the prince has joined his shadow, not in the game yet.</remarks>
        private void ShowHiddenFloor(RoomNew room)
        {
            Vector2 tile = room.getCenterTile(maze.player.Position.Bounding);
            bool isHiddenFloor = room.roomIndex == HIDDEN_FLOOR_ROOM || (room.roomIndex == HIDDEN_FLOOR_NEXT_ROOM && tile.X >= HIDDEN_FLOOR_FIRST_COLUMN);

            if (isHiddenFloor && tile.Y == 0 && tile.X >= 0 && tile.X < room.Width && room.GetType((int)tile.X, 0) == Enumeration.TileType.space)
            {
                room.SubsTile(tile, Enumeration.TileType.floor);
            }
        }

        /// <summary>Runs the events tied to the room the prince enters in the level of Jaffar.</summary>
        /// <param name="room">Room just entered.</param>
        private void EnterJaffarRoom(RoomNew room)
        {
            if (Array.IndexOf(FALLING_FLOOR_ROOMS, room.roomIndex) >= 0)
            {
                foreach (Loose loose in maze.UpRoom(room).GetTiles(Enumeration.TileType.loose))
                {
                    loose.elapsedTimeOpen = -(float)random.NextDouble() * FALLING_FLOOR_DELAY;
                    loose.Press();
                }
            }

            if (jaffar != null && isJaffarMet == false && room.roomIndex == JAFFAR_ROOM)
            {
                isJaffarMet = true;
                PlaySound("LARGE PRESENTATION");
            }

            if (IsJaffarDead && isJaffarExitOpen == false)
            {
                isJaffarExitOpen = true;
                maze.OpenTargets(JAFFAR_EXIT_PLATE);
            }
        }

        /// <summary>Celebrates the death of Jaffar.</summary>
        /// <param name="elapsed">Seconds since the last update.</param>
        private void UpdateJaffar(float elapsed)
        {
            flashSeconds -= elapsed;

            if (IsJaffarDead == false && jaffar != null && jaffar.IsAlive == false)
            {
                IsJaffarDead = true;
                flashSeconds = VICTORY_FLASH;
                PlaySound("GUARD DEATH 2");
            }
        }

        /// <summary>Gets the column of the tile under a character.</summary>
        /// <param name="sprite">Character to look for.</param>
        /// <returns>The column, from 0 on the left.</returns>
        private static int GetColumn(Sprite sprite)
        {
            return (int)sprite.SpriteRoom.getCenterTile(sprite.Position.Bounding).X;
        }

        /// <summary>Plays a sound of the game.</summary>
        /// <param name="name">Name of the sound, in upper case.</param>
        private static void PlaySound(string name)
        {
            (Maze.Resources.Load<SoundEffect>(PrinceScreen.CONFIG_SOUNDS + name)).Play();
        }
    }
}