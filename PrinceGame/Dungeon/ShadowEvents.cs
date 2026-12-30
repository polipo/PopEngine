// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Appearances of the shadow, with rooms and timing of the DOS version.</summary>
    public class ShadowEvents
    {
        private const int MIRROR_LEVEL = 4;
        private const int MIRROR_ROOM = 4;
        private const int MIRROR_COLUMN = 4;
        private const int MIRROR_ROW = 0;

        // Middle of the mirror, from the left of its tile
        private const int MIRROR_PLANE = 32;
        private const int ROOM_WIDTH = 640;
        private const int BASE_RIGHT = 68;

        private const int THIEF_LEVEL = 5;
        private const int THIEF_ROOM = 24;
        private const int THIEF_GATE_COLUMN = 1;
        private const int THIEF_GATE_HEIGHT = 80;
        private const int POTION_COLUMN = 3;
        private const int THIEF_START = -108;
        private const int THIEF_END = -197;

        // Frames when the thief changes what it does
        private const int THIEF_RUN = 1;
        private const int THIEF_STOP = 14;
        private const int THIEF_DRINK = 18;
        private const int THIEF_WAIT = 29;
        private const int THIEF_TURN = 45;
        private const int THIEF_LEAVE = 49;

        private const int PLATE_LEVEL = 6;
        private const int PLATE_ROOM = 1;
        private const int PLATE_ROW = 1;
        private const int PLATE_COLUMN = 1;
        private const int PLATE_STEP = 40;
        private const int PLATE_DISTANCE = 320;
        private const string PLATE_JUMP_IMAGE = "Kid_RUNJUMP_10";

        private const int TOWER_LEVEL = 12;
        private const int TOWER_ROOM = 15;
        private const int SWORD_COLUMN = 1;
        private const int SWORD_LOST_ROOM = 18;
        private const int TOWER_FALL = 158;
        private const int SHADOW_START = 11;
        private const int UNION_DISTANCE = 45;
        private const float UNION_FLASH = 18 / 12f;

        private readonly Maze maze;
        private readonly LevelEvents events;
        private Shadow shadow;
        private bool isMirrorShown;
        private bool isBorn;
        private bool isDangerKnown;
        private float frames;

        /// <summary>True once the prince has joined his shadow.</summary>
        public bool IsUnited { get; private set; }

        /// <summary>Prepares the appearances of the level just loaded.</summary>
        /// <param name="maze">Maze with the level.</param>
        /// <param name="events">Other events of the level.</param>
        public ShadowEvents(Maze maze, LevelEvents events)
        {
            this.maze = maze;
            this.events = events;
        }

        /// <summary>Runs the events of the shadow.</summary>
        /// <param name="room">Room of the prince.</param>
        /// <param name="isNewRoom">True if the prince has just entered the room.</param>
        /// <param name="elapsed">Seconds since the last update.</param>
        public void Update(RoomNew room, bool isNewRoom, float elapsed)
        {
            if (shadow != null && shadow.SpriteRoom != room)
            {
                RemoveShadow();
            }

            switch (maze.levelindex)
            {
                case MIRROR_LEVEL:
                    UpdateMirror(room, isNewRoom);
                    break;

                case THIEF_LEVEL:
                    if (room.roomIndex == THIEF_ROOM)
                    {
                        UpdateThief(room, elapsed);
                    }

                    break;

                case PLATE_LEVEL:
                    if (room.roomIndex == PLATE_ROOM)
                    {
                        UpdatePlate(room);
                    }

                    break;

                case TOWER_LEVEL:
                    UpdateTower(room);
                    break;
            }
        }

        /// <summary>Makes the shadow come out of the mirror while the prince jumps through it.</summary>
        public void LeaveMirror()
        {
            if (isBorn)
            {
                return;
            }

            isBorn = true;
            Player player = maze.player;
            float middle = MIRROR_COLUMN * Tile.WIDTH + MIRROR_PLANE;
            AddShadow(player.SpriteRoom, new Vector2(2 * middle - player.BasePoint - BASE_RIGHT, player.Position.Y));
            shadow.CopyMovement(player);
            player.Energy = 1;
            SequenceContent.PlaySound("MIRROR");
        }

        /// <summary>Shows the mirror when the exit is open, and removes the shadow that has left the room.</summary>
        /// <param name="room">Room of the prince.</param>
        /// <param name="isNewRoom">True if the prince has just entered the room.</param>
        private void UpdateMirror(RoomNew room, bool isNewRoom)
        {
            if (isMirrorShown == false && isNewRoom && room.roomIndex == MIRROR_ROOM && maze.IsExitOpen())
            {
                isMirrorShown = true;
                room.PutTile(MIRROR_COLUMN, MIRROR_ROW, new Mirror(room, Enumeration.TileType.mirror, Enumeration.StateTile.normal, room.GetType(MIRROR_COLUMN + 1, MIRROR_ROW)));
                SequenceContent.PlaySound("LARGE PRESENTATION");
            }

            if (shadow != null && shadow.Position.X > ROOM_WIDTH)
            {
                RemoveShadow();
            }
        }

        /// <summary>Makes the shadow run in, drink the potion and run away.</summary>
        /// <param name="room">Room of the potion.</param>
        /// <param name="elapsed">Seconds since the last update.</param>
        private void UpdateThief(RoomNew room, float elapsed)
        {
            Tile potion = room.GetTile(POTION_COLUMN, 0);
            if (shadow == null)
            {
                if (potion.item != null && room.GetTile(THIEF_GATE_COLUMN, 0) is Gate gate && gate.Height >= THIEF_GATE_HEIGHT)
                {
                    AddShadow(room, new Vector2(THIEF_START, RoomNew.GetSpritePosition(0, 0).Y));
                    frames = 0;
                }

                return;
            }

            frames += elapsed / AnimationSequence.frameRate;
            if (frames >= THIEF_LEAVE)
            {
                shadow.Move(Enumeration.State.startrun);
                if (shadow.BasePoint < THIEF_END)
                {
                    RemoveShadow();
                }
            }
            else if (frames >= THIEF_TURN)
            {
                if (shadow.flip == SpriteEffects.FlipHorizontally)
                {
                    shadow.Move(Enumeration.State.turn);
                }
            }
            else if (frames >= THIEF_STOP)
            {
                shadow.StopRunning();
                if (frames >= THIEF_DRINK && frames < THIEF_WAIT && potion.item != null && shadow.Move(Enumeration.State.drinkpotion))
                {
                    potion.item = null;
                }
            }
            else if (frames >= THIEF_RUN)
            {
                shadow.Move(Enumeration.State.startrun);
            }
        }

        /// <summary>Makes the shadow close the gate in front of the prince who jumps.</summary>
        /// <param name="room">Room of the plate.</param>
        private void UpdatePlate(RoomNew room)
        {
            if (isDangerKnown == false)
            {
                isDangerKnown = true;
                SequenceContent.PlaySound("LARGE PRESENTATION");
            }

            if (shadow == null)
            {
                AddShadow(room, new Vector2(SHADOW_START, RoomNew.GetSpritePosition(0, PLATE_ROW).Y));
            }

            Player player = maze.player;
            if (player.sprite.CurrentFrame.value == PLATE_JUMP_IMAGE && player.BasePoint < PLATE_DISTANCE && shadow.Position.X < SHADOW_START + PLATE_STEP)
            {
                shadow.Move(Enumeration.State.fullstep);
            }

            if (shadow.Position.X >= SHADOW_START + PLATE_STEP && room.GetTile(PLATE_COLUMN, PLATE_ROW) is ClosePlate plate)
            {
                plate.Press();
            }
        }

        /// <summary>Makes the prince meet his shadow in the tower: a wound hurts both, and only peace joins them.</summary>
        /// <param name="room">Room of the prince.</param>
        private void UpdateTower(RoomNew room)
        {
            if (room.roomIndex == SWORD_LOST_ROOM)
            {
                Tile tile = maze.FindRoom(TOWER_ROOM).GetTile(SWORD_COLUMN, 0);
                tile.item = null;
            }

            if (room.roomIndex != TOWER_ROOM || IsUnited)
            {
                return;
            }

            if (shadow == null)
            {
                if (room.GetTile(SWORD_COLUMN, 0).item == null && maze.player.IsAlive)
                {
                    AddShadow(room, new Vector2(SHADOW_START, RoomNew.GetSpritePosition(0, 0).Y - TOWER_FALL));
                    shadow.IsFighter = true;
                    shadow.FallIn();
                    shadow.Energy = maze.player.Energy;
                }

                return;
            }

            Player player = maze.player;
            int energy = Math.Min(player.Energy, shadow.Energy);
            player.Energy = energy;
            shadow.Energy = energy;

            bool isTouching = player.GetRow() == shadow.GetRow() && Math.Abs(player.BasePoint - shadow.BasePoint) < UNION_DISTANCE;
            if (energy > 0 && isTouching && player.IsArmed == false && shadow.IsStanding)
            {
                IsUnited = true;
                RemoveShadow();
                player.AddLife();
                events.Flash(UNION_FLASH);
            }
        }

        /// <summary>Puts the shadow in a room, facing right.</summary>
        /// <param name="room">Room of the shadow.</param>
        /// <param name="position">Left upper corner.</param>
        private void AddShadow(RoomNew room, Vector2 position)
        {
            shadow = new Shadow(room, position, maze.graphicsDevice, SpriteEffects.FlipHorizontally);
            maze.sprites.Add(shadow);
        }

        /// <summary>Takes the shadow away.</summary>
        private void RemoveShadow()
        {
            maze.sprites.Remove(shadow);
            shadow = null;
        }
    }
}
