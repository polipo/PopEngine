using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace PrinceGame
{
    /// <summary>Character of Prince: room, states, falls and moves of the sword.</summary>
    public abstract class Sprite : Character
    {
        private const string SEQUENCE_SUFFIX = "_sequence.xml";
        private const float DEPTH = 0.5f;

        // Rows of a fall: up to the first it does no harm, from the third it kills
        private const int SAFE_FALL_ROWS = 1;
        private const int DEADLY_FALL_ROWS = 3;

        private bool m_sword = false;
        public const int SPRITE_SIZE_X = 114;
        public const int SPRITE_SIZE_Y = 114;
        public const int PLAYER_L_PENETRATION = 19;
        public const int PLAYER_R_PENETRATION = 30;
        //47+20player+47=114
        public const int PLAYER_STAND_FRAME = 20;
        public const int PLAYER_STAND_FEET = 4;
        //wall penetration
        public const int PLAYER_STAND_FLOOR_PEN = 26;

        protected GraphicsDevice graphicsDevice;
        protected Point _roomcord;
        protected bool m_isOnGround;
        public Point RealPosition;
        protected RoomNew m_spriteRoom = null;
        private bool m_alert = false;
        //set true when there is a enemy in the room or near
        public PlayerState spriteState = new PlayerState();
        public SpriteEffects face = SpriteEffects.None;
        public bool Sword
        {
            get { return m_sword; }
            set { m_sword = value; }
        }

        public Maze Maze
        {
            get { return m_spriteRoom.maze; }
        }

        // Alert state
        public bool Alert
        {
            get { return m_alert; }
            set { m_alert = value; }
        }

        // Physics state
        public RoomNew SpriteRoom
        {
            get { return m_spriteRoom; }
            set { m_spriteRoom = value; }
        }

        // Physics state, used by calculate falldrop distance
        public Vector2 PositionFall
        {
            get { return m_positionFall; }
            set { m_positionFall = value; }
        }

        protected Vector2 m_positionFall = Vector2.Zero;

        public Point RoomCoord
        {
            get { return _roomcord; }
            set { _roomcord = value; }
        }

        public bool IsOnGround
        {
            get { return m_isOnGround; }
        }
        /// <summary>
        /// Gets a rectangle which bounds this player in world space.
        /// </summary>
        public Rectangle BoundingRectangle
        {
            get
            {
                int left = Convert.ToInt32(Math.Truncate(Math.Round(_position.X)));
                int top = Convert.ToInt32(Math.Truncate(Math.Round(_position.Y)));

                return new Rectangle(left, top, SPRITE_SIZE_X, SPRITE_SIZE_Y);
            }
        }

        public void isGround()
        {
            if (IsAlive == false)
            {
                return;
            }

            m_isOnGround = false;

            Rectangle playerBounds = _position.Bounding;
            Vector2 v2 = SpriteRoom.getCenterTile(playerBounds);
            Rectangle tileBounds = SpriteRoom.GetBounds(Convert.ToInt32(Math.Truncate(v2.X)), Convert.ToInt32(Math.Truncate(v2.Y)));

            if (v2.Y > 2)
            {
                m_isOnGround = false;
            }
            else if (v2.Y < 0)
            {
                m_isOnGround = false;
            }
            else
            {
                if (SpriteRoom.GetCollision(Convert.ToInt32(Math.Truncate(v2.X)), Convert.ToInt32(Math.Truncate(v2.Y))) != Enumeration.TileCollision.Passable)
                {
                    if (playerBounds.Bottom >= tileBounds.Bottom)
                    {
                        m_isOnGround = true;
                    }
                }
            }

            if (m_isOnGround == false)
            {
                if (sprite.sequence.raised == false)
                {
                    if (spriteState.Value().state == Enumeration.State.runjump)
                    {
                        spriteState.Add(Enumeration.State.rjumpfall, Enumeration.PriorityState.Force);
                        sprite.PlayAnimation(spriteSequence, spriteState.Value());
                    }
                    else
                    {
                        if (spriteState.Previous().state == Enumeration.State.runjump)
                        {
                            spriteState.Add(Enumeration.State.stepfall, Enumeration.PriorityState.Force);
                        }
                        else if (spriteState.Value().state != Enumeration.State.freefall)
                        {
                            spriteState.Add(Enumeration.State.stepfall, Enumeration.PriorityState.Force);
                        }
                    }
                    //and for upper room...
                    SpriteRoom.maze.UpRoom(SpriteRoom).LooseShake();
                }
                return;
            }

            //IS ON GROUND!
            if (spriteState.Value().state == Enumeration.State.freefall)
            {
                //Align to tile x
                _position.Y = tileBounds.Bottom - _position._spriteRealSize.Y;
                
                //CHECK IF LOOSE ENERGY...
                int rows = (int)Math.Round(Math.Abs(Position.Y - PositionFall.Y) / Tile.HEIGHT);

                if (rows <= SAFE_FALL_ROWS)
                {
                    (Maze.Resources.Load<SoundEffect>("Sounds/dos/falling echo".ToUpper())).Play();
                }
                else if (rows < DEADLY_FALL_ROWS)
                {
                    (Maze.Resources.Load<SoundEffect>("Sounds/dos/loosing a life falling".ToUpper())).Play();
                    Energy = Energy - 1;
                }
                else
                {
                    (Maze.Resources.Load<SoundEffect>("Sounds/dos/falling".ToUpper())).Play();
                    //you should dead!!!
                    DeadFall();
                    Energy = 0;
                }

                spriteState.Add(Enumeration.State.crouch, Enumeration.PriorityState.Force, true);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
                SpriteRoom.LooseShake();
            }
        }

        public void DeadFall()
        {
            spriteState.Add(Enumeration.State.deadfall, Enumeration.PriorityState.Force);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        public void DropDead()
        {
            if (spriteState.Value().state != Enumeration.State.dropdead)
            {
                spriteState.Add(Enumeration.State.dropdead, Enumeration.PriorityState.Force);
                sprite.PlayAnimation(spriteSequence, spriteState.Value());
            }
        }

        public void Fastheathe()
        {
            spriteState.Add(Enumeration.State.fastsheathe, Enumeration.PriorityState.Normal);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        public virtual void Strike()
        {
            spriteState.Add(Enumeration.State.strike, Enumeration.PriorityState.Normal);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        public virtual void Retreat()
        {
            spriteState.Add(Enumeration.State.retreat, Enumeration.PriorityState.Normal);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        public void StrikeRetreat()
        {
            spriteState.Add(Enumeration.State.strikeret, Enumeration.PriorityState.Force);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        //show splash hit

        public void Splash(bool player, GameTime gametime)
        {
            Splash splash__1 = new Splash(Maze.player.SpriteRoom, Position.Value, graphicsDevice, SpriteEffects.None, player);
            Maze.sprites.Add(splash__1);
        }

        /// <summary>Loads the sequences of a character of Prince.</summary>
        /// <param name="room">Room of the character.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="name">Name of the sequence file, without its suffix.</param>
        protected Sprite(RoomNew room, GraphicsDevice graphicsDevice, string name)
        {
            m_spriteRoom = room;
            this.graphicsDevice = graphicsDevice;
            spriteSequence = SequenceFile.Load(GetSequencePath(name));
        }

        /// <summary>Gets the path of a sequence file of Prince.</summary>
        /// <param name="name">Name of the file, without its suffix.</param>
        /// <returns>The path, from the folder of the game.</returns>
        protected static string GetSequencePath(string name)
        {
            return PrinceScreen.CONFIG_PATH_CONTENT + PrinceScreen.CONFIG_PATH_SEQUENCES + name + SEQUENCE_SUFFIX;
        }

        /// <summary>Moves the character.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="actions">Actions of the player.</param>
        public abstract void Update(GameTime gameTime, GameKeys actions);

        /// <summary>Draws the character.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            sprite.DrawSprite(gameTime, spriteBatch, _position.Value, flip, DEPTH);
        }

        /// <summary>Puts the character in a place, without states.</summary>
        /// <param name="position">Left upper corner.</param>
        /// <param name="spriteEffect">Side the character looks at.</param>
        /// <param name="energy">Energy of the character.</param>
        protected void Restart(Vector2 position, SpriteEffects spriteEffect, int energy)
        {
            Place(position, spriteEffect, new Vector2(graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height), new Vector2(SPRITE_SIZE_X, SPRITE_SIZE_Y));
            Energy = energy;
            spriteState.Clear();
        }
    }
}
