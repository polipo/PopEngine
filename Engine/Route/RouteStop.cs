using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Stop of a route, with its level.</summary>
    public class RouteStop
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        /// <summary>Name of the level file, null for the place where the route starts.</summary>
        public string Level { get; private set; }

        /// <summary>Picture shown on the map.</summary>
        public string Image { get; private set; }

        /// <summary>Middle of the picture on the map.</summary>
        public Vector2 Position { get; private set; }

        /// <summary>Stops that can be reached from this one; none at the end of the route.</summary>
        public IReadOnlyList<string> Next { get; private set; }

        /// <summary>Reads a stop.</summary>
        /// <param name="element">Stop element of the game file.</param>
        public RouteStop(XElement element)
        {
            Id = ContentXml.Get(element, "id").Value;
            Name = ContentXml.Get(element, "name").Value;
            Level = (string)element.Attribute("level");
            Image = ContentXml.Get(element, "image").Value;
            Position = new Vector2((float)ContentXml.Get(element, "x"), (float)ContentXml.Get(element, "y"));
            string next = (string)element.Attribute("next");
            Next = next != null ? next.Split(' ', StringSplitOptions.RemoveEmptyEntries) : Array.Empty<string>();
        }
    }
}
