using System;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Parts shared by every game: window, full screen, files, keys and screens.</summary>
    public abstract class EngineGame : Game
    {
        private const string CONTENT_FOLDER = "Content";

        private int width;
        private int height;
        private GameKeys actions;
        private RenderTarget2D picture;

        /// <summary>Settings of the graphics card.</summary>
        protected GraphicsDeviceManager Graphics { get; private set; }

        /// <summary>Screens of the game.</summary>
        protected ScreenManager Screens { get; private set; }

        /// <summary>Prepares the graphics and the reading of the files.</summary>
        protected EngineGame()
        {
            Content = new StandardContentManager(Services, CONTENT_FOLDER);
            Graphics = new GraphicsDeviceManager(this);

            // The full screen covers the desktop without changing the resolution of the monitor
            Graphics.HardwareModeSwitch = false;
        }

        /// <summary>Sets the window and creates the manager of the screens.</summary>
        /// <param name="title">Title of the window.</param>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <param name="font">Font shared by the screens.</param>
        /// <param name="keys">Element with the keys of the game.</param>
        protected void CreateWindow(string title, int width, int height, string font, XElement keys)
        {
            this.width = width;
            this.height = height;
            actions = new GameKeys(keys);
            Window.Title = title;
            Graphics.PreferredBackBufferWidth = width;
            Graphics.PreferredBackBufferHeight = height;
            Screens = new ScreenManager(this, font, actions);
            Components.Add(Screens);
        }

        /// <summary>Reads the keys; those of the Engine close the game and change the window.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        protected override void Update(GameTime gameTime)
        {
            actions.Read();
            if (actions.IsDown(GameKeys.EXIT))
            {
                Exit();
            }

            if (actions.IsPressed(GameKeys.FULL_SCREEN))
            {
                ChangeFullScreen();
            }

            base.Update(gameTime);
        }

        /// <summary>Draws the screens at the size of the game, then enlarges them to fill the window.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        protected override void Draw(GameTime gameTime)
        {
            if (picture == null)
            {
                picture = new RenderTarget2D(GraphicsDevice, width, height, false, SurfaceFormat.Color, Graphics.PreferredDepthStencilFormat);
            }

            GraphicsDevice.SetRenderTarget(picture);
            GraphicsDevice.Clear(Color.Black);
            base.Draw(gameTime);
            GraphicsDevice.SetRenderTarget(null);
            DrawPicture();
        }

        /// <summary>Releases the picture of the game.</summary>
        /// <param name="disposing">True to release also the managed resources.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && picture != null)
            {
                picture.Dispose();
                picture = null;
            }

            base.Dispose(disposing);
        }

        /// <summary>Goes to the full screen or back to the window.</summary>
        private void ChangeFullScreen()
        {
            bool isFull = Graphics.IsFullScreen == false;
            DisplayMode monitor = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            Graphics.PreferredBackBufferWidth = isFull ? monitor.Width : width;
            Graphics.PreferredBackBufferHeight = isFull ? monitor.Height : height;
            Graphics.IsFullScreen = isFull;
            Graphics.ApplyChanges();
        }

        /// <summary>Draws the picture as large as possible in the middle, with black bands where it does not reach.</summary>
        private void DrawPicture()
        {
            Viewport view = GraphicsDevice.Viewport;
            float scale = Math.Min(view.Width / (float)width, view.Height / (float)height);
            int drawnWidth = (int)(width * scale);
            int drawnHeight = (int)(height * scale);
            Rectangle place = new Rectangle((view.Width - drawnWidth) / 2, (view.Height - drawnHeight) / 2, drawnWidth, drawnHeight);

            // Whole enlargements stay sharp; in the others the pixels would have different sizes
            SamplerState sampler = scale == MathF.Floor(scale) ? SamplerState.PointClamp : SamplerState.LinearClamp;
            GraphicsDevice.Clear(Color.Black);
            Screens.SpriteBatch.Begin(blendState: BlendState.Opaque, samplerState: sampler);
            Screens.SpriteBatch.Draw(picture, place, Color.White);
            Screens.SpriteBatch.End();
        }
    }
}
