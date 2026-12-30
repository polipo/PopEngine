using System.Collections.Generic;
using System.Linq;
using GameEngine;

namespace PitfallII
{
    /// <summary>Room of Pitfall II, with its vines.</summary>
    public class Room : TileRoom
    {
        private const string VINE = "Vine";

        public List<Vine> Vines { get; private set; }

        /// <summary>Loads a room.</summary>
        /// <param name="name">Name of the room file.</param>
        /// <param name="kinds">Kinds of tile and object of the game.</param>
        public Room(string name, GameKinds kinds) : base(name, kinds, VINE)
        {
            Vines = File.Elements(VINE).Select(item => new Vine(item)).ToList();
        }

        /// <summary>Moves the objects and the vines.</summary>
        /// <param name="elapsed">Seconds passed.</param>
        public override void Update(float elapsed)
        {
            base.Update(elapsed);
            foreach (Vine vine in Vines)
            {
                vine.Update(elapsed);
            }
        }
    }
}
