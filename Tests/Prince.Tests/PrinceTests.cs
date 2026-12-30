using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using PrinceGame;
using Xunit;

namespace Prince.Tests
{
    /// <summary>Rules of Prince, checked in rooms prepared by each test.</summary>
    public class PrinceTests : IClassFixture<PrinceHost>
    {
        private const int LEVELS = 14;
        private const int COLUMNS = 10;
        private const int ROWS = 3;
        private const int ROOM_WIDTH = 640;
        private const int MAX_STEPS = 600;
        private const int FLOOR_ROW = 1;
        private const int FLOOR_COLUMNS = 4;
        private const int RUN_JUMP_COLUMN = 2;

        // Starts of the jumps that end on a plate
        private const int STAND_JUMP_COLUMN = 3;
        private const int STAND_JUMP_SHIFT = -32;
        private const int RUN_JUMP_LENGTH = 5;
        private const int RUN_JUMP_SHIFT = 55;

        private readonly PrinceHost host;
        private RoomNew startRoom;

        /// <summary>Uses the game shared by the tests.</summary>
        /// <param name="host">Game already open.</param>
        public PrinceTests(PrinceHost host)
        {
            this.host = host;
        }

        /// <summary>The levels are found also when the game starts from another folder.</summary>
        [Fact]
        public void LevelsAreFoundFromAnotherFolder()
        {
            Assert.Equal(LEVELS, host.Maze.levels.Count);
        }

        /// <summary>The hour stops while the window is not active.</summary>
        [Fact]
        public void TimeStopsWhenTheWindowIsNotActive()
        {
            host.Run(() =>
            {
                host.LoadLevel(1);
                float start = host.GetSecondsLeft();
                Repeat(60, () => host.UpdateScreen(false));
                Assert.Equal(start, host.GetSecondsLeft());

                Repeat(60, () => host.UpdateScreen(true));
                Assert.True(host.GetSecondsLeft() < start);
            });
        }

        /// <summary>All the loose floors of the game fall without errors.</summary>
        [Fact]
        public void LooseFloorsFallWithoutErrors()
        {
            host.Run(() =>
            {
                for (int level = 1; level <= LEVELS; level++)
                {
                    host.LoadLevel(level);
                    List<Loose> floors = host.Maze.GetTiles(Enumeration.TileType.loose).Cast<Loose>().ToList();
                    floors.ForEach(floor => floor.Press());
                    Repeat(MAX_STEPS, host.UpdateRooms);
                    Assert.DoesNotContain(host.Maze.GetTiles(Enumeration.TileType.loose), floor => floors.Contains(floor));
                }
            });
        }

        /// <summary>One row does no harm, two take a life, three kill whatever the energy.</summary>
        /// <param name="rows">Rows of the fall.</param>
        /// <param name="energy">Energy before the fall.</param>
        /// <param name="expected">Energy after the fall.</param>
        [Theory]
        [InlineData(1, 3, 3)]
        [InlineData(2, 3, 2)]
        [InlineData(3, 3, 0)]
        [InlineData(3, 5, 0)]
        public void FallTakesEnergy(int rows, int energy, int expected)
        {
            host.Run(() =>
            {
                host.LoadLevel(1);
                RoomNew room = host.Maze.rooms.First(item => host.Maze.rooms.Contains(host.Maze.DownRoom(item)));
                RoomNew below = host.Maze.DownRoom(room);
                Fill(room, (column, row) => row == rows);
                Fill(below, (column, row) => row == rows - ROWS);
                host.PutPrince(room, 4, 0, 0);
                Player player = host.Maze.player;
                player.LivePoints = energy;
                player.Energy = energy;

                bool hasFallen = false;
                for (int i = 0; i < MAX_STEPS && (hasFallen == false || player.IsOnGround == false); i++)
                {
                    host.MovePrince();
                    hasFallen = hasFallen || player.IsOnGround == false;
                }

                Assert.True(player.IsOnGround);
                Assert.Equal(expected, player.Energy);
            });
        }

        /// <summary>Holding the keys, a jump that ends over the void is not followed by another one.</summary>
        /// <param name="isRunning">True for the running jump.</param>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void NoSecondJumpOverTheVoid(bool isRunning)
        {
            host.Run(() =>
            {
                PrepareGap(COLUMNS * 2);
                host.PutPrince(host.Maze.player.SpriteRoom, isRunning ? 0 : FLOOR_COLUMNS - 1, FLOOR_ROW, 0);
                int jumps = 0;
                bool wasJumping = false;
                for (int i = 0; i < MAX_STEPS && IsBelowTheFloor() == false; i++)
                {
                    PressJump(isRunning, false);
                    jumps += IsJumping() && wasJumping == false ? 1 : 0;
                    wasJumping = IsJumping();
                }

                Assert.Equal(1, jumps);
                Assert.True(IsBelowTheFloor());
            });
        }

        /// <summary>The jumps cross the gaps they must cross, and no more.</summary>
        /// <param name="isRunning">True for the running jump.</param>
        /// <param name="gap">Empty tiles to cross.</param>
        /// <param name="isCrossed">True if the prince must land on the other side.</param>
        [Theory]
        [InlineData(false, 1, true)]
        [InlineData(false, 2, true)]
        [InlineData(false, 3, false)]
        [InlineData(true, 1, true)]
        [InlineData(true, 2, true)]
        [InlineData(true, 3, true)]
        [InlineData(true, 4, false)]
        public void JumpCrossesTheGap(bool isRunning, int gap, bool isCrossed)
        {
            host.Run(() =>
            {
                RoomNew start = PrepareGap(gap);
                host.PutPrince(start, isRunning ? 0 : FLOOR_COLUMNS - 1, FLOOR_ROW, 0);
                Player player = host.Maze.player;
                float floor = player.Position.Y;
                bool hasJumped = false;
                for (int i = 0; i < MAX_STEPS; i++)
                {
                    PressJump(isRunning, hasJumped);
                    hasJumped = hasJumped || IsJumping();
                }

                float left = player.SpriteRoom == start ? 0 : ROOM_WIDTH;
                bool isBeyond = left + player.Position.Bounding.Center.X >= (FLOOR_COLUMNS + gap) * Tile.WIDTH;
                Assert.True(hasJumped);
                Assert.Equal(isCrossed, isBeyond && player.Position.Y == floor);
            });
        }

        /// <summary>A plate or a loose floor is not pressed by who jumps over it.</summary>
        /// <param name="type">Kind of tile.</param>
        [Theory]
        [InlineData(Enumeration.TileType.pressplate)]
        [InlineData(Enumeration.TileType.closeplate)]
        [InlineData(Enumeration.TileType.loose)]
        public void PlateIsNotPressedInTheAir(Enumeration.TileType type)
        {
            host.Run(() =>
            {
                Point place = PreparePlate(type, STAND_JUMP_COLUMN, out RoomNew room);
                host.PutPrince(room, place.X - 2, place.Y, 0);
                host.Maze.player.StandJump();

                Assert.False(JumpUntilPressed(room.GetTile(place.X, place.Y), out bool hasLanded));
                Assert.True(hasLanded);
            });
        }

        /// <summary>A plate or a loose floor is pressed by who runs on it before leaving the floor.</summary>
        /// <param name="type">Kind of tile.</param>
        [Theory]
        [InlineData(Enumeration.TileType.pressplate)]
        [InlineData(Enumeration.TileType.closeplate)]
        [InlineData(Enumeration.TileType.loose)]
        public void PlateIsPressedInTheRunUp(Enumeration.TileType type)
        {
            host.Run(() =>
            {
                Point place = PreparePlate(type, STAND_JUMP_COLUMN, out RoomNew room);
                host.PutPrince(room, place.X - 1, place.Y, 0);
                float floor = host.Maze.player.Position.Y;
                host.Maze.player.RunJump();

                Assert.True(JumpUntilPressed(room.GetTile(place.X, place.Y), out bool hasLanded));
                Assert.False(hasLanded);
                Assert.Equal(floor, host.Maze.player.Position.Y);
            });
        }

        /// <summary>Who lands on a plate or a loose floor presses it at once, before the jump ends.</summary>
        /// <param name="type">Kind of tile.</param>
        /// <param name="isRunning">True for the running jump.</param>
        [Theory]
        [InlineData(Enumeration.TileType.pressplate, false)]
        [InlineData(Enumeration.TileType.closeplate, false)]
        [InlineData(Enumeration.TileType.loose, false)]
        [InlineData(Enumeration.TileType.pressplate, true)]
        public void PlateIsPressedOnLanding(Enumeration.TileType type, bool isRunning)
        {
            host.Run(() =>
            {
                Point place = PreparePlate(type, isRunning ? RUN_JUMP_LENGTH : STAND_JUMP_COLUMN, out RoomNew room);
                Tile plate = room.GetTile(place.X, place.Y);
                Enumeration.StateTile still = plate.tileState.Value().state;
                if (isRunning)
                {
                    host.PutPrince(room, place.X - RUN_JUMP_LENGTH, place.Y, RUN_JUMP_SHIFT);
                    host.Maze.player.RunJump();
                }
                else
                {
                    host.PutPrince(room, place.X - 2, place.Y, STAND_JUMP_SHIFT);
                    host.Maze.player.StandJump();
                }

                Assert.False(JumpUntilPressed(plate, out bool hasLanded));
                Assert.True(hasLanded);
                while (IsJumping() && plate.tileState.Value().state == still)
                {
                    host.MovePrince();
                }

                Assert.True(IsJumping());
                Assert.NotEqual(still, plate.tileState.Value().state);
            });
        }

        /// <summary>Repeats an action.</summary>
        /// <param name="times">Number of times.</param>
        /// <param name="action">Action to repeat.</param>
        private static void Repeat(int times, System.Action action)
        {
            for (int i = 0; i < times; i++)
            {
                action();
            }
        }

        /// <summary>Fills a room with floor and empty tiles.</summary>
        /// <param name="room">Room to fill.</param>
        /// <param name="isFloor">Tells, by column and row, if there is a floor.</param>
        private static void Fill(RoomNew room, System.Func<int, int, bool> isFloor)
        {
            for (int column = 0; column < COLUMNS; column++)
            {
                for (int row = 0; row < ROWS; row++)
                {
                    room.SubsTile(new Vector2(column, row), isFloor(column, row) ? Enumeration.TileType.floor : Enumeration.TileType.space);
                }
            }
        }

        /// <summary>Prepares a floor with a gap that can go on in the next room.</summary>
        /// <param name="gap">Empty tiles after the floor.</param>
        /// <returns>The room where the floor starts, with the prince.</returns>
        private RoomNew PrepareGap(int gap)
        {
            host.LoadLevel(1);
            RoomNew room = host.Maze.rooms.First(item => host.Maze.rooms.Contains(host.Maze.RightRoom(item)));
            Fill(room, (column, row) => row == FLOOR_ROW && (column < FLOOR_COLUMNS || column >= FLOOR_COLUMNS + gap));
            Fill(host.Maze.RightRoom(room), (column, row) => row == FLOOR_ROW && column + COLUMNS >= FLOOR_COLUMNS + gap);
            host.Maze.player.SpriteRoom = room;
            startRoom = room;
            return room;
        }

        /// <summary>Finds a tile of the levels and puts a plain floor around it.</summary>
        /// <param name="type">Kind of tile.</param>
        /// <param name="minColumn">First column to search, to leave room for the jump.</param>
        /// <param name="room">Room of the tile.</param>
        /// <returns>Column and row of the tile.</returns>
        private Point PreparePlate(Enumeration.TileType type, int minColumn, out RoomNew room)
        {
            for (int level = 1; level <= LEVELS; level++)
            {
                host.LoadLevel(level);
                foreach (RoomNew item in host.Maze.rooms)
                {
                    for (int index = 0; index < ROWS * ROWS; index++)
                    {
                        Point place = new Point(minColumn + index % ROWS, index / ROWS);
                        if (item.GetType(place.X, place.Y) == type)
                        {
                            room = item;
                            for (int column = 0; column < COLUMNS; column++)
                            {
                                if (column != place.X)
                                {
                                    item.SubsTile(new Vector2(column, place.Y), Enumeration.TileType.floor);
                                }
                            }

                            return place;
                        }
                    }
                }
            }

            throw new Xunit.Sdk.XunitException("No " + type + " in the levels");
        }

        /// <summary>Moves the prince to the right and makes him jump at the right moment.</summary>
        /// <param name="isRunning">True to run before the jump.</param>
        /// <param name="hasJumped">True to release the keys.</param>
        private void PressJump(bool isRunning, bool hasJumped)
        {
            Player player = host.Maze.player;
            if (hasJumped)
            {
                host.MovePrince();
            }
            else if (isRunning && player.Position.Bounding.Center.X < RUN_JUMP_COLUMN * Tile.WIDTH)
            {
                host.MovePrince(Keys.Right);
            }
            else
            {
                host.MovePrince(Keys.Right, Keys.Up);
            }
        }

        /// <summary>Moves the prince during a jump until he touches the floor again, or presses the tile.</summary>
        /// <param name="plate">Tile that he could press.</param>
        /// <param name="hasLanded">True if he is back on the floor.</param>
        /// <returns>True if the tile was pressed before the landing.</returns>
        private bool JumpUntilPressed(Tile plate, out bool hasLanded)
        {
            Player player = host.Maze.player;
            Enumeration.StateTile still = plate.tileState.Value().state;
            float floor = player.Position.Y;
            bool hasRisen = false;
            hasLanded = false;
            while (IsJumping() && hasLanded == false && plate.tileState.Value().state == still)
            {
                host.MovePrince();
                hasRisen = hasRisen || player.Position.Y < floor;
                hasLanded = hasRisen && player.Position.Y == floor;
            }

            return plate.tileState.Value().state != still;
        }

        /// <summary>Tells if the prince has fallen under the floor prepared by the test.</summary>
        /// <returns>True if he is in a lower row, or has left the two rooms of the test.</returns>
        private bool IsBelowTheFloor()
        {
            Player player = host.Maze.player;
            bool isInTheRooms = player.SpriteRoom == startRoom || player.SpriteRoom == host.Maze.RightRoom(startRoom);
            return isInTheRooms == false || player.SpriteRoom.getCenterTile(player.Position.Bounding).Y > FLOOR_ROW;
        }

        /// <summary>Tells if the prince is jumping.</summary>
        /// <returns>True during a jump, standing or running.</returns>
        private bool IsJumping()
        {
            Enumeration.State state = host.Maze.player.spriteState.Value().state;
            return state == Enumeration.State.standjump || state == Enumeration.State.runjump;
        }
    }
}
