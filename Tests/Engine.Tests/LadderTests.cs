using System.Xml.Linq;
using GameEngine;
using Xunit;

namespace Engine.Tests
{
    /// <summary>Ladders that join a room with the one above.</summary>
    public class LadderTests
    {
        private const int TEN_SECONDS = 600;
        private const int UP = -1;
        private const int DOWN = 1;

        private readonly GameKinds kinds;
        private readonly PlatformCharacter hero;
        private PlatformLevel<TileRoom> level;

        /// <summary>Creates a character that uses only the data of the tests.</summary>
        public LadderTests()
        {
            XElement file = ContentXml.Load("GAME.xml");
            kinds = new GameKinds(file);
            hero = new PlatformCharacter("WALKER", 20, 46, new Physics(ContentXml.GetElement(file, "Physics")));
        }

        /// <summary>A ladder leads to the room above, and back.</summary>
        [Fact]
        public void LadderJoinsTwoRooms()
        {
            Start("TWO_ROOMS.xml");

            Climb(UP);
            Assert.Equal("UPPER.xml", level.Room.Name);
            Assert.Equal(PlatformCharacter.STAND, hero.State);

            Climb(DOWN);
            Assert.Equal("LOWER.xml", level.Room.Name);
            Assert.Equal(PlatformCharacter.STAND, hero.State);
        }

        /// <summary>Without a room above, the character stops on the top of the ladder.</summary>
        [Fact]
        public void LadderEndsAtTheTopOfTheLevel()
        {
            Start("ONE_ROOM.xml");

            Climb(UP);

            Assert.Equal("LOWER.xml", level.Room.Name);
            Assert.Equal(0f, hero.Position.Y);
            Assert.Equal(PlatformCharacter.STAND, hero.State);
        }

        /// <summary>Loads a level and puts the character at its start.</summary>
        /// <param name="name">Name of the level file.</param>
        private void Start(string name)
        {
            level = new PlatformLevel<TileRoom>(name, room => new TileRoom(room, kinds));
            hero.PlaceAt(level.Entrance);
        }

        /// <summary>Holds a direction for ten seconds.</summary>
        /// <param name="direction">-1 to go up, 1 to go down.</param>
        private void Climb(int direction)
        {
            for (int i = 0; i < TEN_SECONDS; i++)
            {
                hero.Update(new PlatformInput { Vertical = direction }, level.Room, Physics.STEP);
                level.Follow(hero);
            }
        }
    }
}
