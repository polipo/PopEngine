using System;
using System.Xml.Linq;
using GameEngine;
using Microsoft.Xna.Framework;
using PitfallII;
using Xunit;

namespace Pitfall.Tests
{
    /// <summary>Rules of Pitfall II, played without graphics.</summary>
    public class PitfallTests
    {
        private const int ONE_MINUTE = 3600;
        private const int INPUT_STEPS = 20;

        private readonly XElement file = ContentXml.Load("GAME.xml");

        /// <summary>A vine that swings out of the room drops the hero in the next one, without errors.</summary>
        [Fact]
        public void VineOverTheEdgeDropsTheHero()
        {
            GameKinds kinds = new GameKinds(file);
            PlatformLevel<Room> level = new PlatformLevel<Room>("TEST_VINE.xml", name => new Room(name, kinds));
            Hero hero = new Hero(ContentXml.GetElement(file, "Hero"), new Physics(ContentXml.GetElement(file, "Physics")));
            hero.PlaceAt(new Vector2(20, 100));
            bool hasSwung = false;
            bool hasCrossed = false;

            for (int i = 0; i < ONE_MINUTE; i++)
            {
                level.Room.Update(Physics.STEP);
                hero.Update(new PlatformInput(), level.Room, Physics.STEP);
                hasSwung = hasSwung || hero.State == Hero.SWING;
                level.Follow(hero);
                hasCrossed = hasCrossed || level.Room.Name == "TEST_LEFT.xml";
            }

            Assert.True(hasSwung);
            Assert.True(hasCrossed);
            Assert.InRange(hero.Position.X, 0, level.Room.Width - 1);
            Assert.Equal(PlatformCharacter.STAND, hero.State);
        }

        /// <summary>A minute of random keys never stops the game with an error.</summary>
        /// <param name="seed">Seed of the random keys, so that an error can be repeated.</param>
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        public void RandomKeysGiveNoErrors(int seed)
        {
            PlatformWorld world = new PlatformWorld(file);
            Random random = new Random(seed);
            PlatformInput input = new PlatformInput();

            for (int i = 0; i < ONE_MINUTE; i++)
            {
                if (i % INPUT_STEPS == 0)
                {
                    input = new PlatformInput { Horizontal = random.Next(-1, 2), Vertical = random.Next(-1, 2), Jump = random.Next(3) == 0 };
                }

                world.Update(input);
                input.Jump = false;
            }

            Assert.InRange(world.Lives, 0, 3);
        }
    }
}
