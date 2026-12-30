// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Paints the images of a character with other colours.</summary>
    /// <remarks>Each painted image is kept, so it is made only once.</remarks>
    public class SpritePainter
    {
        private const string PALETTE = "Sprites/Guard/Palette";
        private const int SHADOW = 0;

        // The images of the guard have small differences from the colours of the palette
        private const int TOLERANCE = 3;

        // The images are twice as large as those of the DOS version
        private const int PIXEL_SIZE = 2;

        private readonly Dictionary<Tuple<Texture2D, int>, Texture2D> painted = new Dictionary<Tuple<Texture2D, int>, Texture2D>();
        private readonly ContentManager content;
        private Color[] palette;
        private int colors;

        /// <summary>Creates a painter without images.</summary>
        /// <param name="content">Loads the palette of the guards.</param>
        public SpritePainter(ContentManager content)
        {
            this.content = content;
        }

        /// <summary>Paints the clothes of a guard.</summary>
        /// <param name="sequences">Sequences of this guard only.</param>
        /// <param name="number">Number of the clothes, from 1: it is a row of the palette.</param>
        public void PaintGuard(List<Sequence> sequences, int number)
        {
            if (palette == null)
            {
                Texture2D image = content.Load<Texture2D>(PALETTE);
                colors = image.Width;
                palette = new Color[image.Width * image.Height];
                image.GetData(palette);
            }

            Paint(sequences, number, (pixels, index, width) => GetGuardColor(pixels[index], number));
        }

        /// <summary>Paints the shadow: only the edges of the prince are left.</summary>
        /// <param name="sequences">Sequences of the shadow only.</param>
        public void PaintShadow(List<Sequence> sequences)
        {
            Paint(sequences, SHADOW, (pixels, index, width) => index % width >= PIXEL_SIZE && pixels[index] == pixels[index - PIXEL_SIZE] ? Color.Transparent : pixels[index]);
        }

        /// <summary>Gives painted images to the frames.</summary>
        /// <param name="sequences">Sequences to change.</param>
        /// <param name="number">Number that identifies the colours.</param>
        /// <param name="getColor">Gets the new colour of a pixel from all the pixels, its index and the width.</param>
        private void Paint(List<Sequence> sequences, int number, Func<Color[], int, int, Color> getColor)
        {
            foreach (Sequence sequence in sequences)
            {
                foreach (Frame frame in sequence.frames)
                {
                    if (frame.texture != null)
                    {
                        frame.SetTexture(GetPainted(frame.texture, number, getColor));
                    }
                }
            }
        }

        /// <summary>Gets the painted copy of an image.</summary>
        /// <param name="texture">Image to paint.</param>
        /// <param name="number">Number that identifies the colours.</param>
        /// <param name="getColor">Gets the new colour of a pixel from all the pixels, its index and the width.</param>
        /// <returns>The painted image.</returns>
        private Texture2D GetPainted(Texture2D texture, int number, Func<Color[], int, int, Color> getColor)
        {
            Tuple<Texture2D, int> key = Tuple.Create(texture, number);
            if (painted.ContainsKey(key) == false)
            {
                Color[] pixels = new Color[texture.Width * texture.Height];
                texture.GetData(pixels);
                Color[] result = new Color[pixels.Length];
                for (int i = 0; i < pixels.Length; i++)
                {
                    result[i] = getColor(pixels, i, texture.Width);
                }

                Texture2D copy = new Texture2D(texture.GraphicsDevice, texture.Width, texture.Height);
                copy.SetData(result);
                painted[key] = copy;
            }

            return painted[key];
        }

        /// <summary>Gets the colour of the clothes in place of the one of the image.</summary>
        /// <param name="color">Colour of the image, which is in the first row of the palette.</param>
        /// <param name="number">Number of the clothes, from 1.</param>
        /// <returns>The new colour, the same if it is not in the palette.</returns>
        private Color GetGuardColor(Color color, int number)
        {
            if (color.A == 0)
            {
                return color;
            }

            for (int i = 0; i < colors; i++)
            {
                Color first = palette[i];
                if (Math.Abs(first.R - color.R) + Math.Abs(first.G - color.G) + Math.Abs(first.B - color.B) <= TOLERANCE)
                {
                    return palette[(number - 1) * colors + i];
                }
            }

            return color;
        }
    }
}
