using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Shows the opening pages in turn until the player starts the game.</summary>
    public class TitleScreen : GameScreen
    {
        private readonly XElement title;
        private readonly List<XElement> pages;
        private readonly string startAction;
        private readonly Func<GameScreen> createGame;
        private readonly float blinkSeconds;
        private int page;
        private float pageTime;
        private float blinkTime;

        /// <summary>Creates the opening screen of a game.</summary>
        /// <param name="title">Title element with the pages.</param>
        /// <param name="startAction">Action that starts the game.</param>
        /// <param name="createGame">Creates the screen of the game.</param>
        public TitleScreen(XElement title, string startAction, Func<GameScreen> createGame)
        {
            this.title = title;
            this.startAction = startAction;
            this.createGame = createGame;
            pages = title.Elements("Page").ToList();
            blinkSeconds = (float)ContentXml.Get(title, "blinkSeconds");
        }

        /// <summary>Starts the game when the start key is pressed.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="input">State of the keys.</param>
        public override void HandleInput(GameTime gameTime, InputState input)
        {
            if (ScreenManager.Actions.IsPressed(startAction))
            {
                ScreenManager manager = ScreenManager;
                manager.RemoveScreen(this);
                manager.AddScreen(createGame(), null);
            }
        }

        /// <summary>Goes to the next page when the time of the current one ends.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="otherScreenHasFocus">True if another screen receives the input.</param>
        /// <param name="coveredByOtherScreen">True if another screen covers this one.</param>
        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            blinkTime = (blinkTime + elapsed) % (blinkSeconds * 2);
            pageTime += elapsed;

            if (pageTime >= (float)ContentXml.Get(pages[page], "seconds"))
            {
                pageTime = 0f;
                page = (page + 1) % pages.Count;
            }
        }

        /// <summary>Draws the page and the blinking request to start.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public override void Draw(GameTime gameTime)
        {
            SpriteBatch spriteBatch = ScreenManager.SpriteBatch;
            Viewport view = ScreenManager.GraphicsDevice.Viewport;
            Texture2D image = GetImage(pages[page]);
            Texture2D prompt = GetImage(ContentXml.GetElement(title, "Prompt"));

            ScreenManager.GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(image, new Vector2((view.Width - image.Width) / 2, (view.Height - image.Height) / 2), Color.White);

            if (blinkTime < blinkSeconds)
            {
                spriteBatch.Draw(prompt, new Vector2((view.Width - prompt.Width) / 2, (int)ContentXml.Get(ContentXml.GetElement(title, "Prompt"), "y")), Color.White);
            }

            spriteBatch.End();
        }

        /// <summary>Loads the image of an element.</summary>
        /// <param name="element">Element with the name of the image.</param>
        /// <returns>The image.</returns>
        private Texture2D GetImage(XElement element)
        {
            return ScreenManager.content.Load<Texture2D>(ContentXml.Get(element, "image").Value);
        }
    }
}
