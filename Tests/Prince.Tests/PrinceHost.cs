using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using GameEngine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PrinceGame;

namespace Prince.Tests
{
    /// <summary>Runs Prince in its own window and thread, and lets the tests move it step by step.</summary>
    /// <remarks>The game starts from another folder, so that it must find its files by itself.</remarks>
    public sealed class PrinceHost : IDisposable
    {
        private readonly BlockingCollection<Action> actions = new BlockingCollection<Action>();
        private readonly ManualResetEventSlim isReady = new ManualResetEventSlim();
        private readonly Thread thread;
        private readonly GameTime step = new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(1 / 60.0));
        private Exception startError;
        private GameKeys keys;

        public PrinceScreen Screen { get; private set; }
        public Maze Maze { get; private set; }

        /// <summary>Opens the game and waits until it is loaded.</summary>
        public PrinceHost()
        {
            thread = new Thread(RunGame) { IsBackground = true };
            thread.Start();
            isReady.Wait();
            if (startError != null)
            {
                ExceptionDispatchInfo.Capture(startError).Throw();
            }
        }

        /// <summary>Runs a test in the thread of the game, the only one that can load images.</summary>
        /// <param name="test">Test to run.</param>
        public void Run(Action test)
        {
            Exception error = null;
            using (ManualResetEventSlim isDone = new ManualResetEventSlim())
            {
                actions.Add(() =>
                {
                    try
                    {
                        test();
                    }
                    catch (Exception exception)
                    {
                        error = exception;
                    }
                    finally
                    {
                        isDone.Set();
                    }
                });
                isDone.Wait();
            }

            if (error != null)
            {
                ExceptionDispatchInfo.Capture(error).Throw();
            }
        }

        /// <summary>Loads a level, without its enemies.</summary>
        /// <param name="level">Number of the level.</param>
        public void LoadLevel(int level)
        {
            Maze.levelindex = level;
            typeof(Maze).GetMethod("StartLevel", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(Maze, null);
            Maze.sprites.Clear();
        }

        /// <summary>Puts the prince on a tile, facing right.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="column">Column of the tile.</param>
        /// <param name="row">Row of the tile.</param>
        /// <param name="shift">Pixels to add to the right.</param>
        public void PutPrince(RoomNew room, int column, int row, int shift)
        {
            Vector2 place = RoomNew.GetSpritePosition(column, row);
            Maze.player.SpriteRoom = room;
            Maze.player.Position.X = place.X + shift;
            Maze.player.Position.Y = place.Y;
            Maze.player.flip = SpriteEffects.FlipHorizontally;
        }

        /// <summary>Moves the prince by one step.</summary>
        /// <param name="pressed">Keys held in this step.</param>
        public void MovePrince(params Keys[] pressed)
        {
            keys.Update(new KeyboardState(pressed));
            Maze.player.Update(step, keys);
        }

        /// <summary>Moves the whole screen by one step.</summary>
        /// <param name="isWindowActive">False to behave as if another window were in front.</param>
        public void UpdateScreen(bool isWindowActive)
        {
            Screen.Update(step, isWindowActive == false, false);
        }

        /// <summary>Moves the rooms of the level by one step.</summary>
        public void UpdateRooms()
        {
            foreach (RoomNew room in Maze.rooms)
            {
                room.Update(step);
            }
        }

        /// <summary>Gets the seconds left to save the princess.</summary>
        /// <returns>The seconds.</returns>
        public float GetSecondsLeft()
        {
            object timer = GetField(Screen, "timer");
            return (float)GetField(timer, "secondsLeft");
        }

        /// <summary>Closes the game.</summary>
        public void Dispose()
        {
            actions.CompleteAdding();
            thread.Join();
            isReady.Dispose();
            actions.Dispose();
        }

        /// <summary>Gets a private field.</summary>
        /// <param name="owner">Object that holds the field.</param>
        /// <param name="name">Name of the field.</param>
        /// <returns>The value.</returns>
        private static object GetField(object owner, string name)
        {
            return owner.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(owner);
        }

        /// <summary>Opens the window from another folder and keeps it open until the tests end.</summary>
        private void RunGame()
        {
            string folder = Environment.CurrentDirectory;
            try
            {
                Environment.CurrentDirectory = Path.GetTempPath();
                using (TestGame game = new TestGame(this))
                {
                    game.Run();
                }
            }
            catch (Exception exception)
            {
                startError = exception;
            }
            finally
            {
                Environment.CurrentDirectory = folder;
                isReady.Set();
            }
        }

        /// <summary>Window that runs the tests in place of the game.</summary>
        private sealed class TestGame : EngineGame
        {
            private readonly PrinceHost host;

            /// <summary>Opens Prince without its introduction.</summary>
            /// <param name="host">Host that gives the tests.</param>
            public TestGame(PrinceHost host)
            {
                this.host = host;
                host.keys = new GameKeys(ContentXml.Load("GAME.xml"));
                host.Screen = new PrinceScreen();
                CreateWindow("Prince tests", 640, 400, "Fonts/PoP", ContentXml.Load("GAME.xml"));
                Screens.AddScreen(host.Screen, null);
            }

            /// <summary>Runs all the tests, then closes the window.</summary>
            /// <param name="gameTime">Timing values of the game, not used.</param>
            protected override void Update(GameTime gameTime)
            {
                SoundEffect.MasterVolume = 0f;
                host.Maze = (Maze)GetField(host.Screen, "maze");
                host.isReady.Set();
                foreach (Action action in host.actions.GetConsumingEnumerable())
                {
                    action();
                }

                Exit();
            }
        }
    }
}
