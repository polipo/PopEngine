using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Xna.Framework;

namespace GameEngine
{
    /// <summary>Reads the sequence files and checks their commands.</summary>
    public static class SequenceFile
    {
        private static readonly Dictionary<string, List<Sequence>> loaded = new Dictionary<string, List<Sequence>>();

        /// <summary>Gets the sequences of a file with images and sounds, reading it only the first time.</summary>
        /// <param name="path">Path of the file, from the folder of the game.</param>
        /// <returns>The sequences, shared by all the things that use the file: they must not be changed.</returns>
        /// <exception cref="InvalidDataException">If the file has an unknown element or a command with a wrong name.</exception>
        public static List<Sequence> Load(string path)
        {
            if (loaded.ContainsKey(path) == false)
            {
                List<Sequence> sequences = Read(path);

                // Without graphics a game can still be played, for example by a test
                if (SequenceContent.Resources != null)
                {
                    sequences.ForEach(sequence => sequence.Initialize(SequenceContent.Resources));
                }

                loaded[path] = sequences;
            }

            return loaded[path];
        }

        /// <summary>Gets a private copy of the sequences of a file with images and sounds, that can be changed.</summary>
        /// <param name="path">Path of the file, from the folder of the game.</param>
        /// <param name="type">Name of the config_type with the images to use, null for those written in the file.</param>
        /// <returns>The sequences, not shared with others.</returns>
        /// <exception cref="InvalidDataException">If the file has an unknown element or a command with a wrong name.</exception>
        public static List<Sequence> LoadCopy(string path, string type = null)
        {
            List<Sequence> sequences = Read(path);
            foreach (Sequence sequence in sequences)
            {
                sequence.config_type = type != null ? type : sequence.config_type;
                if (SequenceContent.Resources != null)
                {
                    sequence.Initialize(SequenceContent.Resources);
                }
            }

            return sequences;
        }

        /// <summary>Forgets the files already read, because the images have changed.</summary>
        public static void Clear()
        {
            loaded.Clear();
        }

        /// <summary>Reads a new copy of the sequences of a file.</summary>
        /// <param name="path">Path of the file, from the folder of the game.</param>
        /// <returns>The sequences, without images and sounds.</returns>
        /// <exception cref="InvalidDataException">If the file has an unknown element or a command with a wrong name.</exception>
        public static List<Sequence> Read(string path)
        {
            string error = null;
            XmlSerializer serializer = new XmlSerializer(typeof(List<Sequence>));
            serializer.UnknownElement += (sender, args) => error = "unknown element '" + args.Element.Name + "' at line " + args.LineNumber;
            serializer.UnknownAttribute += (sender, args) => error = "unknown attribute '" + args.Attr.Name + "' at line " + args.LineNumber;

            List<Sequence> sequences;
            using (Stream stream = TitleContainer.OpenStream(path))
            {
                sequences = (List<Sequence>)serializer.Deserialize(stream);
            }

            if (error == null)
            {
                error = FindError(sequences);
            }

            if (error != null)
            {
                throw new InvalidDataException(path + ": " + error);
            }

            return sequences;
        }

        /// <summary>Looks for a command with a wrong name.</summary>
        /// <param name="sequences">Sequences to check.</param>
        /// <returns>The description of the first error, null if there is none.</returns>
        private static string FindError(List<Sequence> sequences)
        {
            foreach (Sequence sequence in sequences)
            {
                foreach (Frame frame in sequence.frames)
                {
                    foreach (SequenceCommand command in frame.commands.items)
                    {
                        string error = command.FindError(sequence, sequences);
                        if (error != null)
                        {
                            return "sequence " + sequence.name + ": " + error;
                        }
                    }
                }
            }

            return null;
        }
    }
}
