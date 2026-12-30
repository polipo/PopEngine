using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Levels of a game joined by paths: at each stop the player chooses where to go.</summary>
    public class RouteMap
    {
        private readonly Dictionary<string, RouteStop> stops;

        public IEnumerable<RouteStop> Stops
        {
            get { return stops.Values; }
        }

        /// <summary>Stop where the player is.</summary>
        public RouteStop Current { get; private set; }

        /// <summary>Stops the player can choose now.</summary>
        public List<RouteStop> Choices
        {
            get { return Current.Next.Select(id => stops[id]).ToList(); }
        }

        /// <summary>True at the end of the route.</summary>
        public bool IsFinished
        {
            get { return Current.Next.Count == 0; }
        }

        /// <summary>Reads a route.</summary>
        /// <param name="element">Route element of the game file.</param>
        /// <exception cref="InvalidDataException">If the route names a stop that does not exist.</exception>
        public RouteMap(XElement element)
        {
            stops = element.Elements("Stop").Select(item => new RouteStop(item)).ToDictionary(stop => stop.Id);
            string start = ContentXml.Get(element, "start").Value;
            string missing = stops.Values.SelectMany(stop => stop.Next).Append(start).FirstOrDefault(id => stops.ContainsKey(id) == false);
            if (missing != null)
            {
                throw new InvalidDataException("Route: unknown stop '" + missing + "'");
            }

            Current = stops[start];
        }

        /// <summary>Gets a stop.</summary>
        /// <param name="id">Name of the stop.</param>
        /// <returns>The stop.</returns>
        public RouteStop Get(string id)
        {
            return stops[id];
        }

        /// <summary>Moves the player, once the level of the stop is finished.</summary>
        /// <param name="stop">Stop reached.</param>
        /// <exception cref="InvalidOperationException">If no path goes there.</exception>
        public void GoTo(RouteStop stop)
        {
            if (Current.Next.Contains(stop.Id) == false)
            {
                throw new InvalidOperationException("No path from " + Current.Id + " to " + stop.Id);
            }

            Current = stop;
        }
    }
}
