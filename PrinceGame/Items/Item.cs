// Copyright 2014 A.D.F.Software - Andrea M. Falappi
// Licensed under the GNU General Public License, version 2. See the LICENSE.txt file in the root of the project.
// SPDX-License-Identifier: GPL-2.0-only

using Microsoft.Xna.Framework;

namespace PrinceGame
{
    /// <summary>Item on a tile, taken by the prince.</summary>
    public class Item : AnimatedObject
    {
        private readonly TileState itemState = new TileState();

        /// <summary>What the item is.</summary>
        public Enumeration.Items Kind { get; private set; }

        /// <summary>Creates an item.</summary>
        /// <param name="kind">What the item is, which is also the name of its sequence file.</param>
        public Item(Enumeration.Items kind) : base(PrinceScreen.CONFIG_PATH_CONTENT + PrinceScreen.CONFIG_PATH_SEQUENCES + kind.ToString().ToUpper() + "_sequence.xml")
        {
            Kind = kind;
            Position = new Position(Vector2.Zero, Vector2.Zero);
            Start(itemState.Value());
        }

        /// <summary>Moves the animation.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        public void Update(GameTime gameTime)
        {
            Animate(gameTime, itemState);
        }
    }
}
