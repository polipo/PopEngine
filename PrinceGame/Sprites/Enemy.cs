using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Enemy that fights the prince with the sword.</summary>
    public abstract class Enemy : Sprite
    {
        private const int STRIKE_DISTANCE = 70;
        private const string STRIKE_FRAME = "STRIKE";
        private const string PARRY_FRAME = "READYBLOCK";

        /// <summary>Puts an enemy in a room.</summary>
        /// <param name="room">Room of the enemy.</param>
        /// <param name="position">Left upper corner.</param>
        /// <param name="graphicsDevice">Graphics device of the game.</param>
        /// <param name="spriteEffect">Side the enemy looks at.</param>
        /// <param name="name">Name of the sequence file, without its suffix.</param>
        protected Enemy(RoomNew room, Vector2 position, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect, string name) : base(room, graphicsDevice, name)
        {
            Restart(position, spriteEffect, PrinceScreen.CONFIG_KID_START_ENERGY);
            Stand();
        }

        /// <summary>Moves the enemy, which fights the prince if they are in the same room.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="actions">Actions of the player.</param>
        public override void Update(GameTime gameTime, GameKeys actions)
        {
            Animate(gameTime, spriteState);

            if (IsAlive == false)
            {
                DropDead();
                return;
            }

            if (IsWaiting(gameTime))
            {
                return;
            }

            Player player = Maze.player;
            if (player.SpriteRoom == SpriteRoom && player.IsAlive)
            {
                Fight(player, gameTime);
            }

            Stand();
        }

        /// <summary>Tells if the enemy is not ready to fight yet.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <returns>True if it must stay still.</returns>
        protected virtual bool IsWaiting(GameTime gameTime)
        {
            return false;
        }

        /// <summary>Goes towards the prince and strikes him.</summary>
        /// <param name="player">The prince, alive and in the same room.</param>
        /// <param name="gameTime">Timing values of the game.</param>
        private void Fight(Player player, GameTime gameTime)
        {
            if (player.Position.CheckOnRow(Position) == false)
            {
                Alert = false;
                return;
            }

            // The name of the frame is given only when the frame starts, so a strike hits once
            bool isStriking = spriteState.Value().Name == STRIKE_FRAME && player.Position.CheckOnRowDistancePixel(Position) <= STRIKE_DISTANCE;

            // The prince parries while he moves his sword
            if (isStriking && Alert && player.sprite.CurrentFrame.name != PARRY_FRAME)
            {
                player.Splash(true, gameTime);
                player.Energy = player.Energy - 1;
                player.StrikeRetreat();

                if (player.Energy == 0)
                {
                    Fastheathe();
                }
            }

            Alert = true;
            Advance(player.Position, Position.X < player.Position.X ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
        }

        public void Stand()
        {
            Stand(Enumeration.PriorityState.Normal, null);
        }

        public void Stand(Enumeration.PriorityState priority, System.Nullable<bool> stoppable)
        {
            if (priority == Enumeration.PriorityState.Normal & sprite.IsStoppable == stoppable)
            {
                return;
            }

            spriteState.Add(Enumeration.State.stand, priority);
            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }

        public void Advance(Position position__1, SpriteEffects flip)
        {
            if (flip == SpriteEffects.FlipHorizontally)
            {
                this.flip = SpriteEffects.None;
            }
            else
            {
                this.flip = SpriteEffects.FlipHorizontally;
            }

            if (position__1.X + SPRITE_SIZE_X - 30 <= Position.X)
            {
                spriteState.Add(Enumeration.State.advance, Enumeration.PriorityState.Normal);
            }
            else if (position__1.X - SPRITE_SIZE_X + 30 >= Position.X)
            {
                spriteState.Add(Enumeration.State.advance, Enumeration.PriorityState.Normal);
            }
            else
            {
                Strike();
                return;
            }

            sprite.PlayAnimation(spriteSequence, spriteState.Value());
        }
    }
}
