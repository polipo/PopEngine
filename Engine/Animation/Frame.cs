using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    public class Frame
    {
        public string name;
        public string sound;
        public bool soundLoop = false;
        public bool soundFirstTime = false;
        //for determine if already sounded for single loop purpose
        public string value;

        /// <summary>Commands run instead of showing an image.</summary>
        public CommandList commands = new CommandList();

        /// <summary>True if the frame runs commands instead of showing an image.</summary>
        public bool IsCommand
        {
            get { return commands.items.Count > 0; }
        }

        public bool stoppable = false;
        public int Width, Height;
        public int xOffSet = 0;
        public int yOffSet = 0;

        //distance of the drawn figure from the position, ahead and down
        public int xDraw = 0;
        public int yDraw = 0;
        public bool raised = false;
        //for check if the frame is a jump, hang raised in air
        public float delay = 0;
        //delay animation frame

        public void PlaySound()
        {
            //Play Sound
            if (sound != null && soundeffect != null)
            {
                if (soundLoop == false)
                {
                    if (soundFirstTime == false)
                    {
                        soundeffect.Play();
                        soundFirstTime = true;
                    }
                }
                else
                {
                    soundeffect.Play();
                }
            }
        }

        public SoundEffect soundeffect
        {
            get { return osoundeffect; }
        }

        private SoundEffect osoundeffect;
        public Texture2D texture
        {
            get { return otexture; }
        }

        private Texture2D otexture;

        public void SetSound(SoundEffect value)
        {
            osoundeffect = value;
        }

        public void SetTexture(Texture2D value)
        {
            otexture = value;
        }

        /// <summary>Copies the frame, so that its values can change without touching the original.</summary>
        /// <returns>The copy, with the same texture and sound.</returns>
        public Frame Clone()
        {
            return (Frame)MemberwiseClone();
        }

        public Frame()
        {
        }
    }
}
