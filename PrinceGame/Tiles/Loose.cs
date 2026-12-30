// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace PrinceGame
{
    /// <summary>Floor that shakes and falls when someone walks on it.</summary>
    public class Loose : Tile
    {
        private const float FALL_SECONDS = 0.5f;

        public float elapsedTimeOpen = 0;

        /// <summary>Creates the floor.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        public Loose(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType) : base(room, tileType, state, nextTileType)
        {
        }

        /// <summary>Makes the floor fall in a moment.</summary>
        public void Press()
        {
            if (tileState.Value().state != Enumeration.StateTile.loose)
            {
                ChangeState(Enumeration.StateTile.loose);
            }
        }

        /// <summary>Makes the floor shake without falling.</summary>
        public void Shake()
        {
            if (tileState.Value().state == Enumeration.StateTile.normal)
            {
                ChangeState(Enumeration.StateTile.looseshake);
            }
        }

        /// <summary>Makes the floor fall.</summary>
        public void Fall()
        {
            Fall(false);
        }

        /// <summary>Makes the floor fall.</summary>
        /// <param name="force">True to fall again from its place even if it is already falling.</param>
        public void Fall(bool force)
        {
            if (force == false && tileState.Value().state == Enumeration.StateTile.loosefall)
            {
                return;
            }

            ChangeState(Enumeration.StateTile.loosefall);

            lock (room.tilesTemporaney)
            {
                room.tilesTemporaney.Add(this);
            }

            collision = Enumeration.TileCollision.Passable;
            room.SubsTile(Coordinates, Enumeration.TileType.space);
        }

        /// <summary>Falls, or starts to fall when its time ends.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Act(float elapsed)
        {
            HandleCollision();

            if (tileState.Value().state == Enumeration.StateTile.loose)
            {
                elapsedTimeOpen += elapsed;
                if (elapsedTimeOpen > FALL_SECONDS)
                {
                    Fall();
                }
            }
        }

        /// <summary>Breaks the floor where it lands, or takes it to the room below.</summary>
        private void HandleCollision()
        {
            if (this.tileState.Value().state != Enumeration.StateTile.loosefall)
            {
                return;
            }

            Rectangle r = new Rectangle(Convert.ToInt32(Math.Truncate(Position.X)), Convert.ToInt32(Math.Truncate(Position.Y)), Tile.WIDTH, Tile.HEIGHT);
            Vector4 v = room.getBoundTiles(r);
            Rectangle tileBounds = room.GetBounds(Convert.ToInt32(Math.Truncate(v.X)), Convert.ToInt32(Math.Truncate(v.W)));

            Vector2 depth = RectangleExtensions.GetIntersectionDepth(tileBounds, r);
            Enumeration.TileType tileType = room.GetType(Convert.ToInt32(Math.Truncate(v.X)), Convert.ToInt32(Math.Truncate(v.W)));
            Enumeration.TileCollision tileCollision = room.GetCollision(Convert.ToInt32(Math.Truncate(v.X)), Convert.ToInt32(Math.Truncate(v.W)));
            if (tileCollision == Enumeration.TileCollision.Platform)
            {
                if (depth.Y >= Tile.HEIGHT - Tile.PERSPECTIVE)
                {
                    lock (room.tilesTemporaney)
                    {
                        room.tilesTemporaney.Remove(this);
                    }
                    if (tileType == Enumeration.TileType.loose)
                    {
                        Loose l = (Loose)room.GetTile(Convert.ToInt32(Math.Truncate(v.X)), Convert.ToInt32(Math.Truncate(v.W)));
                        l.Fall(true);
                    }
                    else
                    {
                        (Maze.Resources.Load<SoundEffect>(PrinceScreen.CONFIG_SOUNDS + "tile crashing into the floor".ToUpper())).Play();
                        room.SubsTile(Coordinates, Enumeration.TileType.rubble);
                    }
                }
            }

            if (_position.Y >= RoomNew.BOTTOM_LIMIT - Tile.PERSPECTIVE)
            {
                //remove tiles from tilesTemporaney
                lock (room.tilesTemporaney)
                {
                    room.tilesTemporaney.Remove(this);
                }
                //exit from DOWN room
                RoomNew roomDown = room.maze.DownRoom(room);
                room = roomDown;
                _position.Y = RoomNew.TOP_LIMIT - 10;

                lock (room.tilesTemporaney)
                {
                    room.tilesTemporaney.Add(this);
                }
            }
        }
    }
}
