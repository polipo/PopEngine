using System.IO;
using System.Xml.Linq;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Reads the XML files of the game content.</summary>
    public static class ContentXml
    {
        // Files can be read before the settings of a game
        private const string CONTENT = "Content/";

        /// <summary>Loads an XML file of the game content.</summary>
        /// <param name="path">Path of the file inside the content folder.</param>
        /// <returns>The root element.</returns>
        public static XElement Load(string path)
        {
            using (Stream stream = TitleContainer.OpenStream(CONTENT + path))
            {
                return XElement.Load(stream);
            }
        }

        /// <summary>Gets an attribute that must be present.</summary>
        /// <param name="element">Element that holds the attribute.</param>
        /// <param name="name">Name of the attribute.</param>
        /// <returns>The attribute.</returns>
        /// <exception cref="InvalidDataException">If the attribute is missing.</exception>
        public static XAttribute Get(XElement element, string name)
        {
            XAttribute attribute = element.Attribute(name);

            if (attribute == null)
            {
                throw new InvalidDataException("Missing attribute '" + name + "' in " + element);
            }

            return attribute;
        }

        /// <summary>Gets a child element that must be present.</summary>
        /// <param name="element">Element that holds the child.</param>
        /// <param name="name">Name of the child.</param>
        /// <returns>The child element.</returns>
        /// <exception cref="InvalidDataException">If the child is missing.</exception>
        public static XElement GetElement(XElement element, string name)
        {
            XElement child = element.Element(name);

            if (child == null)
            {
                throw new InvalidDataException("Missing element '" + name + "' in " + element.Name);
            }

            return child;
        }

        /// <summary>Gets a true or false attribute.</summary>
        /// <param name="element">Element that holds the attribute.</param>
        /// <param name="name">Name of the attribute.</param>
        /// <returns>The value, false if the attribute is missing.</returns>
        public static bool GetFlag(XElement element, string name)
        {
            XAttribute attribute = element.Attribute(name);
            return attribute != null ? (bool)attribute : false;
        }
    }
}