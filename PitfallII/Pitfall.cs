using System.Xml.Linq;
using GameEngine;

namespace PitfallII
{
    /// <summary>Pitfall II: opens the window and shows the title.</summary>
    public class Pitfall : EngineGame
    {
        private const string GAME_FILE = "GAME.xml";

        private readonly XElement file;

        /// <summary>Creates the window.</summary>
        public Pitfall()
        {
            file = ContentXml.Load(GAME_FILE);
            XElement window = ContentXml.GetElement(file, "Window");
            CreateWindow(ContentXml.Get(window, "title").Value, (int)ContentXml.Get(window, "width"), (int)ContentXml.Get(window, "height"), ContentXml.Get(window, "font").Value, file);
        }

        /// <summary>Creates the opening screen, which starts a new game.</summary>
        /// <param name="file">Root element of the game file.</param>
        /// <returns>The screen.</returns>
        public static TitleScreen CreateTitle(XElement file)
        {
            return new TitleScreen(ContentXml.GetElement(file, "Title"), PlatformControls.JUMP, () => new PlatformScreen(new PlatformWorld(file), file));
        }

        /// <summary>Loads the game, now that images can be read.</summary>
        protected override void LoadContent()
        {
            SequenceContent.Resources = Content;
            foreach (XElement folder in file.Elements("Folder"))
            {
                SequenceContent.SetFolder(ContentXml.Get(folder, "type").Value, ContentXml.Get(folder, "path").Value);
            }

            if (file.Element("Title") != null)
            {
                Screens.AddScreen(CreateTitle(file), null);
            }
            else
            {
                Screens.AddScreen(new PlatformScreen(new PlatformWorld(file), file), null);
            }
        }
    }
}
