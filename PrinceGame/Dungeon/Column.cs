using GameEngine;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Cell of a room, with the values of Prince.</summary>
    public class Column
    {
        /// <summary>Values of a tile written in a Cell element of the room files.</summary>
        public static readonly string[] VALUES = { "item", "spriteType", "spriteEffect", "switchButton", "timeOpen", "skill", "color" };

        public Enumeration.TileType tileType;
        public Enumeration.SpriteType spriteType;
        public SpriteEffects spriteEffect;
        public Enumeration.StateTile state;
        public int switchButton;
        public int skill;
        public int color;
        public Enumeration.Items item;

        /// <summary>Reads the values of a cell.</summary>
        /// <param name="cell">Cell of the room file.</param>
        public Column(RoomCell cell)
        {
            tileType = cell.Parse(cell.Tile, Enumeration.TileType.block);
            state = cell.Parse(cell.State, Enumeration.StateTile.normal);
            item = cell.Parse(cell.Get("item"), Enumeration.Items.nothing);
            spriteType = cell.Parse(cell.Get("spriteType"), default(Enumeration.SpriteType));
            spriteEffect = cell.Parse(cell.Get("spriteEffect"), SpriteEffects.None);
            switchButton = (int)cell.GetNumber("switchButton", 0);
            skill = (int)cell.GetNumber("skill", 0);
            color = (int)cell.GetNumber("color", 0);
        }
    }
}
