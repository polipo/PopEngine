using System;
using System.Linq;
using System.Xml.Linq;
using GameEngine;
using Microsoft.Xna.Framework;

namespace PitfallII
{
    /// <summary>Phase of the game.</summary>
    public enum WorldState
    {
        Playing,
        Dying,
        Lost,
        Won
    }

    /// <summary>Rooms, hero and rules of a platform game, without its graphics.</summary>
    public class PlatformWorld
    {
        private const float DEATH_SECONDS = 1.2f;
        private const float HURT_PAUSE = 1f;

        private readonly XElement file;
        private readonly Physics physics;
        private readonly GameKinds kinds;
        private PlatformLevel<Room> level;
        private float deathTime;
        private float hurtPause;

        public Room Room
        {
            get { return level.Room; }
        }

        public Hero Hero { get; private set; }
        public WorldState State { get; private set; }
        public int Lives { get; private set; }
        public int Points { get; private set; }
        public float SecondsLeft { get; private set; }

        /// <summary>Music of the game, null if it has none.</summary>
        public XElement Music
        {
            get { return file.Element("Music"); }
        }

        /// <summary>Objects still to collect in the whole game.</summary>
        public int TreasuresLeft
        {
            get { return level.Rooms.Sum(room => room.Objects.Count(item => item.Effect == TouchEffect.Collect && item.IsCollected == false)); }
        }

        /// <summary>Reads the game and starts it.</summary>
        /// <param name="file">Root element of the game file.</param>
        public PlatformWorld(XElement file)
        {
            this.file = file;
            physics = new Physics(ContentXml.GetElement(file, "Physics"));
            kinds = new GameKinds(file);
            Restart();
        }

        /// <summary>Starts the game from the beginning.</summary>
        public void Restart()
        {
            XElement rules = ContentXml.GetElement(file, "Rules");
            XElement start = ContentXml.GetElement(file, "Start");
            Lives = (int)ContentXml.Get(rules, "lives");
            Points = (int)ContentXml.Get(rules, "points");
            SecondsLeft = (float)ContentXml.Get(rules, "seconds");

            level = new PlatformLevel<Room>(ContentXml.Get(start, "level").Value, name => new Room(name, kinds));
            Hero = new Hero(ContentXml.GetElement(file, "Hero"), physics);
            Hero.PlaceAt(level.Entrance);
            State = WorldState.Playing;
        }

        /// <summary>Moves the game forward by one step.</summary>
        /// <param name="input">What the player asks.</param>
        public void Update(PlatformInput input)
        {
            if (State == WorldState.Dying)
            {
                deathTime -= Physics.STEP;
                Hero.Animate(Physics.STEP);
                if (deathTime <= 0 && Lives == 0)
                {
                    State = WorldState.Lost;
                }
                else if (deathTime <= 0)
                {
                    Hero.PlaceAt(level.Entrance);
                    State = WorldState.Playing;
                }
            }

            if (State != WorldState.Playing)
            {
                return;
            }

            SecondsLeft = Math.Max(0f, SecondsLeft - Physics.STEP);
            hurtPause -= Physics.STEP;
            Room.Update(Physics.STEP);
            Hero.Update(input, Room, Physics.STEP);
            if (level.Follow(Hero) == RoomExit.Fallen)
            {
                KillHero();
            }

            TouchObjects();

            if (SecondsLeft == 0)
            {
                State = WorldState.Lost;
            }
            else if (State == WorldState.Playing && IsOnDeadlyTile())
            {
                KillHero();
            }
        }

        /// <summary>Applies the effects of the objects touched by the hero.</summary>
        private void TouchObjects()
        {
            foreach (RoomObject item in Room.Objects)
            {
                if (State != WorldState.Playing || item.IsCollected || item.Bounds.Intersects(Hero.Bounds) == false)
                {
                    continue;
                }

                switch (item.Effect)
                {
                    case TouchEffect.Collect:
                        item.IsCollected = true;
                        item.PlaySound();
                        Points += item.Points;
                        if (TreasuresLeft == 0)
                        {
                            State = WorldState.Won;
                        }

                        break;
                    case TouchEffect.Hurt:
                        if (hurtPause <= 0)
                        {
                            Points = Math.Max(0, Points + item.Points);
                            item.PlaySound();
                            hurtPause = HURT_PAUSE;
                        }

                        break;
                    case TouchEffect.Kill:
                        Points = Math.Max(0, Points + item.Points);
                        item.PlaySound();
                        KillHero();
                        break;
                }
            }
        }

        /// <summary>Tells if the feet of the hero are in a deadly tile.</summary>
        /// <returns>True if the hero must die.</returns>
        private bool IsOnDeadlyTile()
        {
            Vector2 feet = Hero.Position;
            TileKind tile = Room.GetTile((int)feet.X / Room.TileSize, ((int)feet.Y - 1) / Room.TileSize);
            return tile != null && tile.IsDeadly;
        }

        /// <summary>Takes a life; without lives the game is lost, once the hero has been shown dead.</summary>
        private void KillHero()
        {
            Hero.Die();
            Lives--;
            deathTime = DEATH_SECONDS;
            State = WorldState.Dying;
        }
    }
}
