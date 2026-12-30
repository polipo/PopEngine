using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Prince of Persia: opens the window and shows the introduction.</summary>
    public class Prince : EngineGame
    {
        private const string TITLE = "Prince Game";
        private const string FONT = "Fonts/PoP";
        private const string DEBUG_FONT = "Fonts/Hud";
        private const string GAME_FILE = "GAME.xml";
        private const int WIDTH = 640;
        private const int HEIGHT = 400;

        /// <summary>Creates the window and the first screen.</summary>
        public Prince()
        {
            CreateWindow(TITLE, WIDTH, HEIGHT, FONT, ContentXml.Load(GAME_FILE));
            Graphics.PreferredDepthStencilFormat = DepthFormat.Depth24Stencil8;
            Screens.DebugFontName = DEBUG_FONT;
            Screens.AddScreen(new IntroScreen(false), null);
        }
    }
}
