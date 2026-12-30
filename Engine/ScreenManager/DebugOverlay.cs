using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Panel with the debug information of the running screen, shown and hidden by the same key in every game.</summary>
    public class DebugOverlay
    {
        private const int LEFT = 8;
        private const int TOP = 28;
        private const int PADDING = 4;
        private const float DARKNESS = 0.7f;

        public bool IsShown { get; set; }

        /// <summary>Draws the lines over the screen.</summary>
        /// <param name="spriteBatch">Sprite batch, not begun.</param>
        /// <param name="font">Font of the lines.</param>
        /// <param name="blank">White texture for the background.</param>
        /// <param name="lines">Lines to show.</param>
        public void Draw(SpriteBatch spriteBatch, SpriteFont font, Texture2D blank, List<string> lines)
        {
            int width = 0;
            foreach (string line in lines)
            {
                width = Math.Max(width, (int)font.MeasureString(line).X);
            }

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(blank, new Rectangle(LEFT - PADDING, TOP - PADDING, width + PADDING * 2, lines.Count * font.LineSpacing + PADDING * 2), Color.Black * DARKNESS);
            for (int i = 0; i < lines.Count; i++)
            {
                spriteBatch.DrawString(font, lines[i], new Vector2(LEFT, TOP + i * font.LineSpacing), Color.White);
            }

            spriteBatch.End();
        }
    }
}
