using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Loads textures, sounds and fonts from standard PNG, WAV and XML files instead of compiled XNB files.</summary>
    public class StandardContentManager : ContentManager
    {
        private const string TEXTURE_EXTENSION = ".png";
        private const string SOUND_EXTENSION = ".wav";
        private const string FONT_EXTENSION = ".xml";

        private readonly Dictionary<string, object> assets = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Creates a content manager that reads files from the given folder.</summary>
        /// <param name="services">Game services, used to get the graphics device.</param>
        /// <param name="rootDirectory">Content folder, relative to the executable.</param>
        public StandardContentManager(IServiceProvider services, string rootDirectory) : base(services, rootDirectory)
        {
            string root = Path.Combine(AppContext.BaseDirectory, rootDirectory);

            // The real names are kept because some systems distinguish upper and lower case
            foreach (string file in Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories))
            {
                string path = Path.ChangeExtension(file, null);
                files[Path.GetRelativePath(root, path).Replace('\\', '/')] = path;
            }
        }

        /// <summary>Loads an asset, or returns the copy already in memory.</summary>
        /// <typeparam name="T">Texture2D, SoundEffect, SpriteFont or object.</typeparam>
        /// <param name="assetName">Asset path relative to the content folder, without extension.</param>
        /// <returns>The loaded asset.</returns>
        /// <exception cref="ContentLoadException">If no supported file exists for the asset.</exception>
        public override T Load<T>(string assetName)
        {
            string key = assetName.Replace('\\', '/');

            if (assets.ContainsKey(key) == false)
            {
                assets[key] = LoadFile(key);
            }

            return (T)assets[key];
        }

        /// <summary>Releases every loaded asset.</summary>
        public override void Unload()
        {
            foreach (object asset in assets.Values)
            {
                if (asset is SpriteFont font)
                {
                    font.Texture.Dispose();
                }
                else if (asset is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            assets.Clear();
            base.Unload();
        }

        /// <summary>Reads the file that matches the asset name.</summary>
        /// <param name="key">Asset path with forward slashes, without extension.</param>
        /// <returns>The texture, sound or font read from disk.</returns>
        /// <exception cref="ContentLoadException">If no supported file exists for the asset.</exception>
        private object LoadFile(string key)
        {
            if (files.ContainsKey(key) == false)
            {
                throw new ContentLoadException("Asset not found: " + key);
            }

            string path = files[key];

            if (File.Exists(path + TEXTURE_EXTENSION))
            {
                Texture2D texture = Texture2D.FromFile(GetGraphicsDevice(), path + TEXTURE_EXTENSION);
                return File.Exists(path + FONT_EXTENSION) ? CreateFont(texture, path + FONT_EXTENSION) : texture;
            }

            if (File.Exists(path + SOUND_EXTENSION))
            {
                return SoundEffect.FromFile(path + SOUND_EXTENSION);
            }

            throw new ContentLoadException("Asset not found: " + key);
        }

        /// <summary>Gets the graphics device of the running game.</summary>
        /// <returns>The graphics device.</returns>
        private GraphicsDevice GetGraphicsDevice()
        {
            return ((IGraphicsDeviceService)ServiceProvider.GetService(typeof(IGraphicsDeviceService))).GraphicsDevice;
        }

        /// <summary>Builds a font from its texture and its XML description.</summary>
        /// <param name="texture">Texture that contains the characters.</param>
        /// <param name="path">Path of the XML file with the position of each character.</param>
        /// <returns>The font.</returns>
        private static SpriteFont CreateFont(Texture2D texture, string path)
        {
            XElement root = XDocument.Load(path).Root;
            List<XElement> glyphs = root.Elements("Glyph").ToList();
            XAttribute defaultCode = root.Attribute("defaultCharacter");
            char? defaultCharacter = defaultCode != null ? (char)(int)defaultCode : null;

            return new SpriteFont(
                texture,
                glyphs.Select(g => new Rectangle((int)g.Attribute("x"), (int)g.Attribute("y"), (int)g.Attribute("width"), (int)g.Attribute("height"))).ToList(),
                glyphs.Select(g => new Rectangle((int)g.Attribute("cropX"), (int)g.Attribute("cropY"), (int)g.Attribute("cropWidth"), (int)g.Attribute("cropHeight"))).ToList(),
                glyphs.Select(g => (char)(int)g.Attribute("code")).ToList(),
                (int)root.Attribute("lineSpacing"),
                (float)root.Attribute("spacing"),
                glyphs.Select(g => new Vector3((float)g.Attribute("left"), (float)g.Attribute("advance"), (float)g.Attribute("right"))).ToList(),
                defaultCharacter);
        }
    }
}