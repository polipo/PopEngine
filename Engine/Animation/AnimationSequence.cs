using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    public struct AnimationSequence
    {
        private bool firstTime;
        public Sequence sequence;
        public List<Sequence> lsequence;
        private float TotalElapsed;
        public string StateName;

        public static float frameRate = 0.09f;

        /// <summary>
        /// 
        /// </summary>
        public bool IsStoppable
        {
            get
            {
                if (sequence != null)
                {
                    return Frames[m_frameIndex].stoppable;
                }
                return true;
            }
        }

        public List<Frame> Frames
        {
            get { return sequence.frames; }
        }

        private int m_frameIndex;

        /// <summary>Frame shown now.</summary>
        public Frame CurrentFrame
        {
            get { return sequence.frames[m_frameIndex]; }
        }

        /// <summary>
        /// Gets the index of the current frame in the animation.
        /// i count ONLY sprite command
        /// </summary>
        public int FrameSpriteCount()
        {
            int frameSprite = 0;
            foreach (Frame f in this.Frames)
            {
                if (f.IsCommand == false)
                {
                    frameSprite += 1;
                }
            }
            return frameSprite;
        }

        /// <summary>
        /// Begins or continues playback of an animation.
        /// </summary>
        public void PlayAnimation(List<Sequence> lsequence, IAnimationState stateElement)
        {
            string stateName = stateElement.StateName;
            StateName = stateName;

            // Start the new animation.
            if (stateElement.Priority == AnimationEnumeration.PriorityState.Normal & this.IsStoppable == false)
            {
                return;
            }

            //Check if the animation is already playing
            if (sequence != null && sequence.name == stateName)
            {
                return;
            }

            this.lsequence = lsequence;
            //Search in the sequence the right type
            Sequence result = lsequence.Find((Sequence s) => s.name == stateName.ToUpper());

            if (result == null)
            {
                //will be an error 
                return;
            }

            // A new movement of a character always starts from the full time of its first frame
            if (stateElement.IsCharacter && (sequence == null || sequence.name != result.name))
            {
                TotalElapsed = 0;
            }

            //cloning for avoid reverse pemanently...
            sequence = result.CloneFrames();

            if (stateElement.Stoppable != null)
            {
                foreach (Frame f in sequence.frames)
                {
                    f.stoppable = Convert.ToBoolean(stateElement.Stoppable);
                }
            }

            //For increase offset depend of the state previus; for example when running and fall the x offset will be increase.
            if (stateElement.OffSet != Vector2.Zero)
            {
                foreach (Frame f in sequence.frames.FindAll(frame => frame.IsCommand == false))
                {
                    f.xOffSet = f.xOffSet + Convert.ToInt32(Math.Truncate(stateElement.OffSet.X));
                    f.yOffSet = f.yOffSet + Convert.ToInt32(Math.Truncate(stateElement.OffSet.Y));
                }
            }

            //Check if reverse movement and reverse order and sign x,y
            if (stateElement.Reverse == AnimationEnumeration.SequenceReverse.Reverse)
            {
                List<Frame> newListFrame = new List<Frame>();
                List<Frame> newListCommand = new List<Frame>();

                foreach (Frame f in sequence.frames)
                {
                    if (f.IsCommand)
                    {
                        newListCommand.Add(f);
                    }
                    else
                    {
                        f.xOffSet = -1 * f.xOffSet;
                        f.yOffSet = -1 * f.yOffSet;
                        newListFrame.Add(f);
                    }
                }
                newListFrame.Reverse();
                //add command
                foreach (Frame f in newListCommand)
                {
                    newListFrame.Add(f);
                }

                sequence.frames = newListFrame;
            }

            if (stateElement.Reverse == AnimationEnumeration.SequenceReverse.FixFrame)
            {
                this.m_frameIndex = this.FrameSpriteCount() - this.m_frameIndex;
            }
            else
            {
                this.m_frameIndex = 0;
            }

            this.firstTime = true;
        }

        /// <summary>Makes the current movement cover exactly the given distance.</summary>
        /// <param name="distance">Distance to cover, in pixels.</param>
        public void SetDistance(int distance)
        {
            int total = 0;
            int covered = 0;
            Frame last = null;
            foreach (Frame frame in sequence.frames.FindAll(item => item.xOffSet != 0))
            {
                total += frame.xOffSet;
                frame.xOffSet = Math.Min(total, distance) - covered;
                covered += frame.xOffSet;
                last = frame;
            }

            if (last != null)
            {
                last.xOffSet += distance - covered;
            }
        }

        /// <summary>Moves the animation forward and runs the commands it reaches.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        /// <param name="position">Position of the thing, moved by the offsets of the frames.</param>
        /// <param name="flip">Side the thing looks at.</param>
        /// <param name="states">States of the thing; only the characters receive the names of the frames.</param>
        public void UpdateFrame(float elapsed, ref Position position, ref SpriteEffects flip, IAnimationStates states)
        {
            ICharacterStates character = states as ICharacterStates;
            if (character != null)
            {
                character.SetFrameName(string.Empty);
            }

            float timePerFrame = frameRate + CurrentFrame.delay;
            TotalElapsed += elapsed;

            if (TotalElapsed > timePerFrame)
            {
                CurrentFrame.PlaySound();
                m_frameIndex = Math.Min(m_frameIndex + 1, Frames.Count - 1);
                TotalElapsed -= timePerFrame;

                //Taking name of the frame usefull for hit combat..
                if (character != null)
                {
                    character.SetFrameName(CurrentFrame.name);
                }

                if (CurrentFrame.IsCommand)
                {
                    Frame step = CurrentFrame;
                    foreach (SequenceCommand command in step.commands.items)
                    {
                        command.Run(ref this, ref flip, states);
                    }

                    // The last step of a movement is written on its command
                    Move(step, ref position, flip);
                }

                Move(CurrentFrame, ref position, flip);
            }
            else if (firstTime == true)
            {
                CurrentFrame.PlaySound();
                Move(CurrentFrame, ref position, flip);
                firstTime = false;
            }
        }

        /// <summary>Goes to a frame of the current sequence.</summary>
        /// <param name="name">Name of the frame.</param>
        public void GoToFrame(string name)
        {
            m_frameIndex = sequence.frames.FindIndex(frame => frame.name == name);
        }

        /// <summary>Goes to the first frame of a sequence and stores the new state.</summary>
        /// <param name="name">Name of the sequence.</param>
        /// <param name="offSet">Distance added to the movement of a character, zero for none.</param>
        /// <param name="states">States of the thing.</param>
        public void GoToSequence(string name, Vector2 offSet, IAnimationStates states)
        {
            sequence = lsequence.Find(item => item.name == name).CloneFrames();
            m_frameIndex = 0;

            ICharacterStates character = states as ICharacterStates;
            if (character != null && offSet != Vector2.Zero)
            {
                sequence.frames.ForEach(frame => frame.xOffSet += (int)offSet.X);
                character.AddState(name, offSet);
            }
            else
            {
                states.AddState(name);
            }
        }

        /// <summary>Moves a position by the offset of a frame.</summary>
        /// <param name="frame">Frame with the offset.</param>
        /// <param name="position">Position to move.</param>
        /// <param name="flip">Side the thing looks at.</param>
        private static void Move(Frame frame, ref Position position, SpriteEffects flip)
        {
            int ahead = flip == SpriteEffects.FlipHorizontally ? frame.xOffSet : -frame.xOffSet;
            position.Value = new Vector2(position.X + ahead, position.Y + frame.yOffSet);
        }

        public void DrawTile(GameTime gameTime, SpriteBatch spriteBatch, Vector2 position, SpriteEffects spriteEffects, float depth, Texture2D texture)
        {
            // Calculate the source rectangle of the current frame.
            Rectangle source = new Rectangle(0, 0, texture.Width, texture.Height);

            // Draw the current tile.
            spriteBatch.Draw(texture, position, source, Color.White, 0f, Vector2.Zero, 1f, spriteEffects, depth);
        }

        public void DrawTile(GameTime gameTime, SpriteBatch spriteBatch, Vector2 position, SpriteEffects spriteEffects, float depth)
        {
            // Calculate the source rectangle of the current frame.
            Rectangle source = new Rectangle(0, 0, sequence.frames[m_frameIndex].texture.Width, sequence.frames[m_frameIndex].texture.Height);

            // Draw the current tile.
            spriteBatch.Draw(sequence.frames[m_frameIndex].texture, position, source, Color.White, 0f, Vector2.Zero, 1f, spriteEffects, depth);
        }

        public void DrawTileMask(GameTime gameTime, SpriteBatch spriteBatch, Vector2 position, SpriteEffects spriteEffects, float depth, Rectangle rectangleMask)
        {
            // Calculate the source rectangle of the current frame.

            // Draw the current tile.
            spriteBatch.Draw(sequence.frames[m_frameIndex].texture, position, rectangleMask, Color.White, 0f, Vector2.Zero, 1f, spriteEffects, depth);
        }

        public void DrawItem(GameTime gameTime, SpriteBatch spriteBatch, Vector2 position, SpriteEffects spriteEffects, float depth)
        {
            // Calculate the source rectangle of the current frame.
            Rectangle source = new Rectangle(0, 0, sequence.frames[m_frameIndex].texture.Width, sequence.frames[m_frameIndex].texture.Height);

            // Draw the current tile.
            spriteBatch.Draw(sequence.frames[m_frameIndex].texture, position, source, Color.White, 0f, Vector2.Zero, 1f, spriteEffects, depth);
        }
    }
}
