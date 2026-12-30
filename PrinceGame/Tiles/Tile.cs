using System;
using Microsoft.Xna.Framework;

namespace PrinceGame
{
    /// <summary>Tile of a room, with its item.</summary>
    public class Tile : AnimatedObject
    {
        public Enumeration.TileType nextTileType = Enumeration.TileType.space;
        public Enumeration.TileCollision collision;
        public Enumeration.TileType Type;
        public TileState tileState = new TileState();
        //contains object like sword, potion...

        public Item item = null;

        public static int GROUND = 20;
        //20;//18; //Height of the floor ground
        public static int WIDTH = 64;
        //used for build the grid of room
        public static int HEIGHT = 126;
        //used for build the grid of room 
        public static int REALHEIGHT = 148;
        //used for build view of romm
        public static int REALWIDTH = 128;
        //used for build view of romm
        public static int PERSPECTIVE = 26;
        //26 isometric shift x right
        public static readonly int HEIGHT_VISIBLE = REALHEIGHT - HEIGHT - 6;

        public static readonly Vector2 Size = new Vector2(WIDTH, HEIGHT);
        public static Rectangle MASK_FLOOR = new Rectangle(0, 128, 62, 20);
        //floor 
        public static Rectangle MASK_POSTS = new Rectangle(0, 0, 54, 148);
        //gate
        public static Rectangle MASK_PILLAR = new Rectangle(0, 0, 72, 148);
        //big pillar
        public static Rectangle MASK_BLOCK = new Rectangle(0, 0, 64, 148);
        //block 
        public static Rectangle MASK_DOOR = new Rectangle(50, 0, 13, 148);
        //door
        public static int CHOMPER_DISTANCE_PENETRATION_L = 14;
        public static int CHOMPER_DISTANCE_PENETRATION_R = 10;
        //chomper

        protected RoomNew room;

        //to determine how to draw walls, calculate in room construction algorithm
        private int _panelInfo;
        public int panelInfo
        {
            get { return _panelInfo; }
            set { _panelInfo = value; }
        }

        public Vector2 Coordinates
        {
            get
            {
                int x = Convert.ToInt32(Math.Truncate(Math.Floor(Convert.ToSingle(_position.X) / Tile.WIDTH)));
                int y = Convert.ToInt32(Math.Truncate(Math.Ceiling((Convert.ToSingle(_position.Y) - RoomNew.BOTTOM_BORDER) / Tile.HEIGHT)));

                return new Vector2(x, y);
            }
        }

        /// <summary>Creates a tile in its starting state.</summary>
        /// <param name="room">Room of the tile.</param>
        /// <param name="tileType">Kind of tile.</param>
        /// <param name="state">Starting state.</param>
        /// <param name="nextTileType">Kind of the tile on the right.</param>
        /// <param name="kind">Item on the tile.</param>
        public Tile(RoomNew room, Enumeration.TileType tileType, Enumeration.StateTile state, Enumeration.TileType nextTileType, Enumeration.Items kind = Enumeration.Items.nothing) : base(PrinceScreen.CONFIG_PATH_CONTENT + PrinceScreen.CONFIG_PATH_SEQUENCES + tileType.ToString().ToUpper() + "_sequence.xml")
        {
            this.room = room;
            this.nextTileType = nextTileType;
            Type = tileType;

            tileState.Add(state);
            Sequence first = Start(tileState.Value());
            if (first != null)
            {
                collision = first.collision;
            }

            if (kind != Enumeration.Items.nothing)
            {
                item = new Item(kind);
            }
        }

        /// <summary>Moves the tile and its animation.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public void Update(GameTime gameTime)
        {
            Act((float)gameTime.ElapsedGameTime.TotalSeconds);
            Animate(gameTime, tileState);
        }

        /// <summary>Does what the tile does by itself; a normal tile does nothing.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        protected virtual void Act(float elapsed)
        {
        }

        /// <summary>Goes to a new state and shows it.</summary>
        /// <param name="state">Name of the state.</param>
        /// <param name="reverse">Order of the frames.</param>
        protected void ChangeState(Enumeration.StateTile state, Enumeration.SequenceReverse reverse = Enumeration.SequenceReverse.Normal)
        {
            tileState.Add(state, Enumeration.PriorityState.Normal, reverse);
            Play(tileState.Value());
        }

        /// <summary>Gets the starting state of a door, closed if the room file does not tell it.</summary>
        /// <param name="state">State written in the room file.</param>
        /// <returns>The starting state.</returns>
        protected static Enumeration.StateTile GetDoorState(Enumeration.StateTile state)
        {
            return state == Enumeration.StateTile.normal ? Enumeration.StateTile.closed : state;
        }
    }
}
