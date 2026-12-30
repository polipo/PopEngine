using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;

namespace GameEngine
{
    public class Sequence : ICloneable
    {
        private ContentManager Content;

        public string config_type;
        public List<Frame> frames = new List<Frame>();
        public string name, path;
        public bool raised = false;

        public AnimationEnumeration.TileCollision collision;
        /// <summary>
        /// Get the Total xOffset and yOffset
        /// 
        /// </summary>
        /// <retur>
        /// Vector2
        /// </retur>
        public Vector2 CountOffSet
        {
            get
            {
                if (this == null)
                {
                    return Vector2.Zero;
                }
                int x = 0;
                int y = 0;
                foreach (Frame f in frames)
                {
                    x += f.xOffSet;
                    y += f.yOffSet;
                }
                return new Vector2(Convert.ToInt32(x), Convert.ToInt32(y));
            }
        }

        public void Initialize(ContentManager Content)
        {
            this.Content = Content;

            foreach (Frame f in frames)
            {
                try
                {
                    if (SequenceContent.GetFolder(config_type) != null)
                    {
                        path = SequenceContent.GetFolder(config_type);
                    }

                    //loading texture
                    if (f.value != null)
                    {
                       Texture2D t = SequenceContent.Resources.Load<Texture2D>(path.ToUpper() + f.value.ToUpper());

                       if (t == null)
                       {
                           f.SetTexture(Content.Load<Texture2D>(@"Content/" + path + f.value));
                       }
                        else
                        {
                            f.SetTexture(t);
                        }
                    }
                    //loading sound
                    if (f.sound != null)
                    {
                        SoundEffect s = SequenceContent.Resources.Load<SoundEffect>(SequenceContent.Sounds + f.sound.ToUpper());
                        f.SetSound(s);
                    }
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("ERROR loading content: " + ex.ToString() + config_type.ToUpper() + f.value);
                }
            }
        }

        private object ICloneable_Clone()
        {
            return this.Clone();
        }
        object ICloneable.Clone()
        {
            return ICloneable_Clone();
        }
        /// <summary>Copies the sequence and its frames, so that a movement never changes the original.</summary>
        /// <returns>The copy.</returns>
        public Sequence CloneFrames()
        {
            Sequence copy = Clone();
            copy.frames = frames.ConvertAll(frame => frame.Clone());
            return copy;
        }

        public Sequence Clone()
        {
            return (Sequence)this.MemberwiseClone();
        }
    }
}
