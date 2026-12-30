using System;
using System.Collections.Generic;
using System.Collections;
using Microsoft.Xna.Framework.Content;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    public class RoomNew
    {
        public Maze maze;
        private readonly RoomCell[,] cells;

        public bool roomStart = false;
        //Coordinate system
        public string roomName;
        public int roomIndex;

        public int roomType;
        // Physical structure of the level.
        private Tile[,] tiles;

        private const int ROOM_HEIGHT = 3;
        private const string EDGE_FLOOR = "FloorA";
        public const int BOTTOM_BORDER = 16;
        //Bottom border for live energy and message space
        public const int TOP_BORDER = 6;
        // = (400 pixel - BOTTOM_BORDER % 3 ROWS)
        public const int LEFT_LIMIT = -70 - 20;
        public const int RIGHT_LIMIT = 568 - 10;
        public const int TOP_LIMIT = -50;
        public static int BOTTOM_LIMIT = PrinceScreen.CONFIG_SCREEN_HEIGHT - BOTTOM_BORDER - 50;

        public ArrayList tilesTemporaney = new ArrayList();

        // Key locations in the level.        

        public List<Sprite> SpritesInRoom()
        {
            List<Sprite> list = new List<Sprite>();

            foreach (Sprite s in maze.sprites)
            {
                if (s.SpriteRoom == this)
                {
                    list.Add(s);
                }
            }

            if (maze.player.SpriteRoom == this)
            {
                list.Add(maze.player);
            }

            return list;
        }

        public ContentManager content
        {
            get { return maze.content; }
        }
        #region "Loading"

        public RoomNew(Maze maze, string filePath, int roomIndex, int roomType)
        {
            this.maze = maze;
            this.roomIndex = roomIndex;
            this.roomType = roomType;

            cells = RoomFile.Load(filePath, Column.VALUES);

            LoadTiles();
        }

        public void LooseShake()
        {
            List<Tile> l = (List<Tile>)GetTiles(Enumeration.TileType.loose);
            foreach (Loose item in l)
            {
                item.Shake();
            }
        }

        private void LoadTiles()
        {
            // Allocate the Tile grid.
            tiles = new Tile[cells.GetLength(0), cells.GetLength(1)];
            int x = 0;
            int y = 0;
            int newX = 0;

            while (y < cells.GetLength(1))
            {
                for (int ix = 0; ix < cells.GetLength(0); ix++)
                {
                    Column cell = new Column(cells[ix, y]);
                    Enumeration.TileType nextTileType = Enumeration.TileType.space;
                    if (ix + 1 < cells.GetLength(0))
                    {
                        nextTileType = new Column(cells[ix + 1, y]).tileType;
                    }

                    tiles[x, y] = LoadTile(cell.tileType, cell.state, cell.switchButton, cell.item, nextTileType);

                    Rectangle rect = new Rectangle(x * Convert.ToInt32(Math.Truncate(Tile.Size.X)), y * Convert.ToInt32(Math.Truncate(Tile.Size.Y)) - BOTTOM_BORDER, Convert.ToInt32(tiles[x, y].Texture.Width), Convert.ToInt32(tiles[x, y].Texture.Height));
                    Vector2 v = new Vector2(rect.X, rect.Y);

                    tiles[x, y].Position = new Position(v, v);
                    tiles[x, y].Position.X = v.X;
                    tiles[x, y].Position.Y = v.Y;

                    //x+1 for avoid base zero x array, WALL POSITION 0-29
                    tiles[x, y].panelInfo = newX + roomIndex;

                    switch (cell.spriteType)
                    {
                        case Enumeration.SpriteType.kid:
                            maze.player = new Player(this, GetSpritePosition(x, y), new Point(x, y), maze.graphicsDevice, cell.spriteEffect);
                            break; 

                        case Enumeration.SpriteType.guard:
                            Guard g = new Guard(this, GetSpritePosition(x, y), maze.graphicsDevice, cell.spriteEffect, cell.skill, cell.color);
                            maze.sprites.Add(g);
                            break;

                        case Enumeration.SpriteType.skeleton:
                            Skeleton h = new Skeleton(this, GetSpritePosition(x, y), maze.graphicsDevice, cell.spriteEffect);
                            maze.sprites.Add(h);
                            break; 

                        case Enumeration.SpriteType.serpent:
                            Serpent s = new Serpent(this, GetSpritePosition(x, y), maze.graphicsDevice, cell.spriteEffect);
                            maze.sprites.Add(s);
                            break; 

                        default:

                            break; 
                    }

                    x += 1;
                    newX += 1;
                }
                x = 0;
                y += 1;
            }
        }

        private Tile LoadTile(Enumeration.TileType tiletype, Enumeration.StateTile state, int switchButton, Enumeration.Items item, Enumeration.TileType nextTileType)
        {
            switch (tiletype)
            {
                case Enumeration.TileType.spikes:
                    return new Spikes(this, tiletype, state, nextTileType);

                case Enumeration.TileType.lava:
                    return new Lava(this, tiletype, state, nextTileType);

                case Enumeration.TileType.pressplate:
                    return new PressPlate(this, tiletype, state, switchButton, nextTileType);

                case Enumeration.TileType.closeplate:
                    return new ClosePlate(this, tiletype, state, switchButton, nextTileType);

                case Enumeration.TileType.gate:
                    return new Gate(this, tiletype, state, switchButton, nextTileType);

                case Enumeration.TileType.mirror:
                    return new Mirror(this, tiletype, state, nextTileType);

                case Enumeration.TileType.loose:
                    return new Loose(this, tiletype, state, nextTileType);

                case Enumeration.TileType.block:
                    return new Block(this, tiletype, state, nextTileType);

                case Enumeration.TileType.chomper:
                    return new Chomper(this, tiletype, state, nextTileType);

                case Enumeration.TileType.exit:
                    return new Exit(this, tiletype, state, switchButton, nextTileType);

                default:

                    return new Tile(this, tiletype, state, nextTileType, item);
            }
        }

        #endregion

        #region "Bounds and collision"
        /// <summary>
        /// Gets the collision mode of the Tile at a particular location.
        /// This method handles tiles outside of the levels boundries by making it
        /// impossible to escape past the left or right edges, but allowing things
        /// to jump beyond the top of the level and fall off the bottom.
        /// </summary>
        public Enumeration.TileCollision GetCollision(int x, int y)
        {
            return GetTile(x, y).collision;
        }

        public Enumeration.TileType GetType(int x, int y)
        {
            return GetTile(x, y).Type;
        }

        public Tile GetTile(Vector2 playerPosition)
        {
            int x = Convert.ToInt32(Math.Truncate(Math.Floor(Convert.ToSingle(playerPosition.X) / Tile.WIDTH)));
            int y = Convert.ToInt32(Math.Truncate(Math.Floor((Convert.ToSingle(playerPosition.Y) / Tile.HEIGHT))));

            return GetTile(x, y);
        }

        public Tile GetTile(int x, int y)
        {
            // The neighbour room resolves the other coordinate, so corners are handled too
            if (x < 0)
            {
                return maze.LeftRoom(this).GetTile(Width - 1, y);
            }

            if (x >= Width)
            {
                return maze.RightRoom(this).GetTile(0, y);
            }

            if (y >= Height)
            {
                return maze.DownRoom(this).tiles[x, 0];
            }

            if (y < 0)
            {
                return maze.UpRoom(this).tiles[x, Height - 1];
            }
            return tiles[x, y];
        }

        public List<Tile> GetTiles(Enumeration.TileType tileType)
        {
            List<Tile> list = new List<Tile>();
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = 0; x <= Width - 1; x++)
                {
                    if (tileType == tiles[x, y].Type)
                    {
                        list.Add(tiles[x, y]);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Gets the bounding rectangle of a Tile in world space.
        /// </summary>        
        public Rectangle GetBounds(int x, int y)
        {
            return new Rectangle(x * Tile.WIDTH, y * Tile.HEIGHT + TOP_BORDER, Tile.WIDTH, Tile.HEIGHT);
        }

        /// <summary>
        /// Width of level measured in tiles.
        /// </summary>
        public int Width
        {
            get { return tiles.GetLength(0); }
        }

        /// <summary>
        /// Height of the level measured in tiles.
        /// </summary>
        public int Height
        {
            get { return tiles.GetLength(1); }
        }

        #endregion

        #region "Update"

        public void Update(GameTime gameTime)
        {
            //THIS IS FOR NOT UPDATE THE BLOCK ROOM AND SAVE SOME CPU TIME....
            if (this.roomName == "MAP_blockroom.xml")
            {
                return;
            }

            UpdateTilesTemporaney(gameTime);

            UpdateTiles(gameTime);

            UpdateItems(gameTime);

            //sprites are updated by the game, only in the player's room
        }

        #endregion

        #region "Draw"

        /// <summary>
        /// Draw everything in the level from background to foreground.
        /// </summary>
        public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            DrawTilesInverseNew(gameTime, spriteBatch);
        }

        /// <summary>
        /// Draw everything in the level from background to foreground.
        /// </summary>
        public void DrawMask(GameTime gameTime, SpriteBatch spriteBatch)
        {
            DrawTilesMask(gameTime, spriteBatch);

            DrawTilesBlocks(gameTime, spriteBatch);

            DrawRowAbove(gameTime, spriteBatch);
        }

        public void DrawSprites(GameTime gameTime, SpriteBatch spriteBatch)
        {
            foreach (Sprite s in maze.player.SpriteRoom.SpritesInRoom())
            {
                // The prince is drawn by the screen
                if (s != maze.player)
                {
                    s.Draw(gameTime, spriteBatch);
                }
            }
        }

        private void UpdateTiles(GameTime gameTime)
        {
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = 0; x <= Width - 1; x++)
                {
                    tiles[x, y].Update(gameTime);
                }
            }
        }

        private void UpdateItems(GameTime gameTime)
        {
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = 0; x <= Width - 1; x++)
                {
                    if (tiles[x, y].item != null)
                    {
                        tiles[x, y].item.Update(gameTime);
                    }
                }
            }
        }

        private void UpdateTilesTemporaney(GameTime gameTime)
        {
            // A copy, because a floor that lands or leaves the room changes the list
            foreach (Tile item in tilesTemporaney.ToArray())
            {
                item.Update(gameTime);
            }
        }

        private void DrawTilesLeft(GameTime gametime, SpriteBatch spriteBatch)
        {
            // For each Tile position
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = Width - 1; x <= Width - 1; x++)
                {
                    // If there is a visible Tile in that position
                    Texture2D texture = null;
                    texture = tiles[x, y].Texture;
                    if (texture != null)
                    {
                        // Draw it in screen space.
                        Rectangle rect = new Rectangle(-1 * Convert.ToInt32(Math.Truncate(Tile.Size.X)), y * Convert.ToInt32(Math.Truncate(Tile.Size.Y)) - BOTTOM_BORDER, Convert.ToInt32(texture.Width), Convert.ToInt32(texture.Height));
                        Vector2 position = new Vector2(rect.X, rect.Y);
                        tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f);
                    }
                }
            }
        }

        /// <summary>Draws the bottom row of the room above: only its floor is visible, at the top of the screen.</summary>
        /// <param name="gametime">Timing values of the game.</param>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <remarks>As in the DOS version, a floor is shown when there is no room above.</remarks>
        private void DrawRowAbove(GameTime gametime, SpriteBatch spriteBatch)
        {
            RoomNew above = maze.UpRoom(this);
            bool hasRoomAbove = maze.rooms.Contains(above);

            // It starts from the last tile of the room on the left, that can stick out to the right
            for (int x = -1; x < Width; x++)
            {
                Vector2 position = new Vector2(x * Tile.WIDTH, -Tile.HEIGHT - BOTTOM_BORDER);

                if (hasRoomAbove)
                {
                    above.GetTile(x, above.Height - 1).animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f);
                }
                else
                {
                    spriteBatch.Draw(maze.content.Load<Texture2D>(PrinceScreen.CONFIG_TILES[0] + EDGE_FLOOR), position, Color.White);
                }
            }
        }
        private void DrawTilesDown(GameTime gametime, SpriteBatch spriteBatch)
        {
            // For each Tile position
            int y = 0;
            for (int x = 0; x <= Width - 1; x++)
            {
                // If there is a visible Tile in that position
                Texture2D texture = null;
                texture = tiles[x, y].Texture;
                if (texture != null)
                {
                    Vector2 position = default(Vector2);
                    Rectangle rect = default(Rectangle);
                    rect = new Rectangle(x * Convert.ToInt32(Math.Truncate(Tile.Size.X)), (Height - y) * Convert.ToInt32(Math.Truncate(Tile.Size.Y)) - BOTTOM_BORDER, Convert.ToInt32(texture.Width), Convert.ToInt32(texture.Height));
                    position = new Vector2(rect.X, rect.Y);

                    tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f);
                }
            }
        }

        private void DrawTilesBlocks(GameTime gametime, SpriteBatch spriteBatch)
        {
            Texture2D texture = null;

            Vector2 position = new Vector2(0, 0);
            // For each Tile position
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = 0; x <= Width - 1; x++)
                {
                    if (tiles[x, y].Type == Enumeration.TileType.block)
                    {
                        if (x > 0 && (tiles[x - 1, y].Type == Enumeration.TileType.space | tiles[x - 1, y].Type == Enumeration.TileType.floor))
                        {
                            position = new Vector2(tiles[x, y].Position.X, tiles[x, y].Position.Y);
                            texture = maze.content.Load<Texture2D>(PrinceScreen.CONFIG_TILES[0] + "Block_left");
                            tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f, texture);

                            //divider
                            position = new Vector2(tiles[x, y].Position.X + 16, tiles[x, y].Position.Y + 64);
                            texture = maze.content.Load<Texture2D>(PrinceScreen.CONFIG_TILES[0] + "Block_divider2");

                            tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f, texture);
                        }

                        if (tiles[x, y].nextTileType == Enumeration.TileType.block)
                        {
                            for (int s = 0; s <= Block.seed_graystone.GetLength(1) - 1; s++)
                            {
                                if (Block.seed_graystone[0, s] == tiles[x, y].panelInfo)
                                {
                                    position = new Vector2(tiles[x, y].Position.X, tiles[x, y].Position.Y + 21);
                                    texture = maze.content.Load<Texture2D>(PrinceScreen.CONFIG_TILES[0] + "Block_random");
                                    tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f, texture);
                                }
                                if (Block.seed_left_top[2, s] == ((Block)tiles[x, y]).panelInfo)
                                {
                                    position = new Vector2(tiles[x, y].Position.X, tiles[x, y].Position.Y);
                                    texture = maze.content.Load<Texture2D>(PrinceScreen.CONFIG_TILES[0] + "Block_left");
                                    tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f, texture);

                                    //divider
                                    position = new Vector2(tiles[x, y].Position.X + 22, tiles[x, y].Position.Y + 64);
                                    texture = maze.content.Load<Texture2D>(PrinceScreen.CONFIG_TILES[0] + "Block_divider");

                                    tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f, texture);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void DrawTilesMask(GameTime gametime, SpriteBatch spriteBatch)
        {
            Rectangle rectangleMask = new Rectangle();
            Vector2 position = new Vector2(0, 0);
            // For each Tile position
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = 0; x <= Width - 1; x++)
                {
                    position = new Vector2(tiles[x, y].Position.X, tiles[x, y].Position.Y);

                    switch (tiles[x, y].Type)
                    {
                        case Enumeration.TileType.posts:
                            rectangleMask = Tile.MASK_POSTS;
                            break; 

                        case Enumeration.TileType.pillarbottom:
                        case Enumeration.TileType.pillartop:
                            rectangleMask = Tile.MASK_PILLAR;
                            break;

                        case Enumeration.TileType.gate:
                            position.X = position.X + 50;
                            rectangleMask = Tile.MASK_DOOR;
                            break;

                        case Enumeration.TileType.mirror:
                            position.X = position.X + 50;
                            rectangleMask = Tile.MASK_DOOR;
                            break; 
                            
                        case Enumeration.TileType.block:
                            rectangleMask = Tile.MASK_BLOCK;
                            break; 

                        default:
                            position.Y = position.Y + 128;
                            rectangleMask = Tile.MASK_FLOOR;
                            break; 
                    }

                    tiles[x, y].animation.DrawTileMask(gametime, spriteBatch, position, SpriteEffects.None, 0.1f, rectangleMask);

                    if (tiles[x, y].item != null)
                    {
                        position = new Vector2(tiles[x, y].Position.X, tiles[x, y].Position.Y);
                        tiles[x, y].item.animation.DrawItem(gametime, spriteBatch, position, SpriteEffects.None, 0.1f);
                    }
                }
            }
        }

        private void DrawTilesInverseNew(GameTime gametime, SpriteBatch spriteBatch)
        {
            maze.LeftRoom(this).DrawTilesLeft(gametime, spriteBatch);

            Vector2 position = new Vector2(0, 0);
            // For each Tile position
            for (int y = Height - 1; y >= 0; y += -1)
            {
                for (int x = 0; x <= Width - 1; x++)
                {
                    position = new Vector2(tiles[x, y].Position.X, tiles[x, y].Position.Y);

                    tiles[x, y].animation.DrawTile(gametime, spriteBatch, position, SpriteEffects.None, 0.1f);
                }
            }
            maze.DownRoom(this).DrawTilesDown(gametime, spriteBatch);

            lock (tilesTemporaney)
            {
                foreach (Tile item in tilesTemporaney)
                {
                    Vector2 p = new Vector2(item.Position.X, item.Position.Y);
                    item.animation.DrawTile(gametime, spriteBatch, p, SpriteEffects.None, 0.1f);
                }
            }
        }

        /// <summary>Gets the position of a character standing in the middle of a tile.</summary>
        /// <param name="x">Column of the tile.</param>
        /// <param name="y">Row of the tile.</param>
        /// <returns>Position of the character in the room.</returns>
        public static Vector2 GetSpritePosition(int x, int y)
        {
            return new Vector2(x * Tile.WIDTH + (Tile.WIDTH - Sprite.SPRITE_SIZE_X) / 2, (y + 1) * Tile.HEIGHT - Sprite.SPRITE_SIZE_Y + TOP_BORDER);
        }

        public void SubsTile(Vector2 coordinate, Enumeration.TileType tileType)
        {
            int x = Convert.ToInt32(Math.Truncate(coordinate.X));
            // (int)Math.Floor((float)position.X / Tile.WIDTH);
            int y = Convert.ToInt32(Math.Truncate(coordinate.Y));
            //(int)Math.Ceiling(((float)(position.Y - RoomNew.BOTTOM_BORDER) / Tile.HEIGHT));
            PutTile(x, y, new Tile(this, tileType, Enumeration.StateTile.normal, Enumeration.TileType.space));
        }

        /// <summary>Puts a tile in the place of another one.</summary>
        /// <param name="x">Column of the tile.</param>
        /// <param name="y">Row of the tile.</param>
        /// <param name="t">New tile.</param>
        public void PutTile(int x, int y, Tile t)
        {
            Position p = new Position(tiles[x, y].Position._screenRealSize, tiles[x, y].Position._spriteRealSize);
            p.X = tiles[x, y].Position.X;
            p.Y = tiles[x, y].Position.Y;
            t.Position = p;
            tiles[x, y] = t;
        }

        public Vector4 getBoundTiles(Rectangle playerBounds)
        {
            int leftTile = Convert.ToInt32(Math.Truncate(Math.Floor(Convert.ToSingle(playerBounds.Left) / Tile.WIDTH)));
            int rightTile = Convert.ToInt32(Math.Truncate(Math.Ceiling((Convert.ToSingle(playerBounds.Right) / Tile.WIDTH)))) - 1;
            //tile dal bordo sx dello schermo al bordo dx del rettangolo sprite
            int topTile = Convert.ToInt32(Math.Truncate(Math.Floor(Convert.ToSingle(playerBounds.Top - RoomNew.BOTTOM_BORDER) / Tile.HEIGHT)));
            //tiles from the top screen border
            int bottomTile = Convert.ToInt32(Math.Truncate(Math.Ceiling((Convert.ToSingle(playerBounds.Bottom - RoomNew.BOTTOM_BORDER) / Tile.HEIGHT)))) - 1;

            if (bottomTile > RoomNew.ROOM_HEIGHT - 1)
            {
                bottomTile = topTile;
            }

            return new Vector4(leftTile, rightTile, topTile, bottomTile);
        }

        public Vector2 getCenterTile(Rectangle playerBounds)
        {
            int leftTile = Convert.ToInt32(Math.Truncate(Math.Floor(Convert.ToSingle(playerBounds.Center.X) / Tile.WIDTH)));
            int topTile = Convert.ToInt32(Math.Truncate(Math.Floor(Convert.ToSingle(playerBounds.Center.Y - RoomNew.BOTTOM_BORDER) / Tile.HEIGHT)));
            //tiles from the top screen border
            return new Vector2(leftTile, topTile);
        }

        #endregion
    }
}
