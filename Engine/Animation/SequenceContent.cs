using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace GameEngine
{
    /// <summary>Tells the sequences where the images and the sounds of the running game are.</summary>
    /// <remarks>A change of the images makes the sequences already loaded useless, so they are forgotten.</remarks>
    public static class SequenceContent
    {
        private static readonly Dictionary<string, string> folders = new Dictionary<string, string>();
        private static ContentManager resources;

        /// <summary>Loads images and sounds; null when a game runs without graphics.</summary>
        public static ContentManager Resources
        {
            get { return resources; }

            set
            {
                if (resources != value)
                {
                    resources = value;
                    SequenceFile.Clear();
                }
            }
        }

        /// <summary>Folder of the sounds.</summary>
        public static string Sounds { get; set; } = "Sounds/";

        /// <summary>Plays a sound of the running game; without graphics nothing is played.</summary>
        /// <param name="name">Name of the sound, without its folder.</param>
        public static void PlaySound(string name)
        {
            if (Resources != null)
            {
                Resources.Load<SoundEffect>(Sounds + name.ToUpper()).Play();
            }
        }

        /// <summary>Sets the folder of the images of a config_type.</summary>
        /// <param name="type">Name of the config_type written in the sequence files.</param>
        /// <param name="folder">Folder of the images.</param>
        public static void SetFolder(string type, string folder)
        {
            if (GetFolder(type) != folder)
            {
                folders[type] = folder;
                SequenceFile.Clear();
            }
        }

        /// <summary>Gets the folder of the images of a config_type.</summary>
        /// <param name="type">Name of the config_type, null if the sequence has none.</param>
        /// <returns>The folder, null if it was never set.</returns>
        public static string GetFolder(string type)
        {
            return type != null && folders.ContainsKey(type) ? folders[type] : null;
        }
    }
}
