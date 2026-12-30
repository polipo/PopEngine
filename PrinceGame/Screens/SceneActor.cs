using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace PrinceGame
{
    /// <summary>Character of a story scene, moved by the sequences of its XML file.</summary>
    public class SceneActor
    {
        private const string SPRITES = "Sprites/";
        private const string SEQUENCE_FILE = "_sequence.xml";
        private const int DOS_WIDTH = 320;
        private const int LOGICAL_WIDTH = 280;
        private const int LOGICAL_LEFT = 116;
        private const int SCALE = 2;

        private readonly Dictionary<string, XElement> sequences;
        private readonly Dictionary<int, Point> frameOffsets;
        private readonly Queue<XElement> steps = new Queue<XElement>();
        private readonly Queue<int> frames = new Queue<int>();
        private readonly int y;
        private int frame;
        private bool facingRight;

        public string Name { get; private set; }
        public int X { get; private set; }

        /// <summary>Creates a character already showing the first frame of a sequence.</summary>
        /// <param name="name">Name of the character and of its folder of sprites.</param>
        /// <param name="x">Horizontal position, in the units of the DOS version.</param>
        /// <param name="y">Bottom line of the character, in DOS pixels.</param>
        /// <param name="facingRight">True to face right, false to face left.</param>
        /// <param name="sequence">Name of the first sequence.</param>
        public SceneActor(string name, int x, int y, bool facingRight, string sequence)
        {
            Name = name;
            X = x;
            this.y = y;
            this.facingRight = facingRight;

            XElement file = ContentXml.Load(SPRITES + name + "/" + name.ToUpperInvariant() + SEQUENCE_FILE);
            sequences = file.Descendants("Sequence").ToDictionary(item => ContentXml.Get(item, "name").Value);
            frameOffsets = file.Descendants("Frame").ToDictionary(item => (int)ContentXml.Get(item, "number"), item => new Point((int)ContentXml.Get(item, "x"), (int)ContentXml.Get(item, "y")));

            Play(sequence);
            Advance();
        }

        /// <summary>Starts a sequence from its first step, shown at the next frame.</summary>
        /// <param name="sequence">Name of the sequence.</param>
        /// <exception cref="InvalidDataException">If the character has no such sequence.</exception>
        public void Play(string sequence)
        {
            if (sequences.ContainsKey(sequence) == false)
            {
                throw new InvalidDataException("Actor '" + Name + "' has no sequence '" + sequence + "'");
            }

            frames.Clear();
            steps.Clear();

            foreach (XElement step in sequences[sequence].Elements())
            {
                steps.Enqueue(step);
            }
        }

        /// <summary>Runs the sequence until the next frame to show; at its end the last frame stays.</summary>
        public void Advance()
        {
            while (frames.Count == 0 && steps.Count > 0)
            {
                RunStep(steps.Dequeue());
            }

            if (frames.Count > 0)
            {
                frame = frames.Dequeue();
            }
        }

        /// <summary>Draws the character with the placement rules of the DOS version.</summary>
        /// <param name="spriteBatch">Sprite batch in use.</param>
        /// <param name="content">Content manager that loads the images.</param>
        public void Draw(SpriteBatch spriteBatch, ContentManager content)
        {
            Texture2D image = content.Load<Texture2D>(SPRITES + Name + "/" + Name + "_" + frame);
            Point offset = frameOffsets.ContainsKey(frame) ? frameOffsets[frame] : Point.Zero;
            int logicalX = X * 2 - LOGICAL_LEFT + (facingRight ? offset.X + 1 : -offset.X);
            int left = logicalX * DOS_WIDTH / LOGICAL_WIDTH * SCALE;

            if (facingRight)
            {
                left -= image.Width;
            }

            Vector2 position = new Vector2(left, (y + offset.Y + 1) * SCALE - image.Height);
            spriteBatch.Draw(image, position, null, Color.White, 0f, Vector2.Zero, 1f, facingRight ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }

        /// <summary>Runs one step of a sequence.</summary>
        /// <param name="step">Step to run.</param>
        /// <exception cref="InvalidDataException">If the step is unknown.</exception>
        private void RunStep(XElement step)
        {
            switch (step.Name.LocalName)
            {
                case "Show":
                    foreach (string number in ContentXml.Get(step, "frames").Value.Split(' ', System.StringSplitOptions.RemoveEmptyEntries))
                    {
                        frames.Enqueue(int.Parse(number));
                    }

                    break;
                case "Move":
                    int distance = (int)ContentXml.Get(step, "x");
                    X += facingRight ? distance : -distance;
                    break;
                case "Turn":
                    facingRight = facingRight == false;
                    break;
                case "Goto":
                    Play(ContentXml.Get(step, "sequence").Value);
                    break;
                default:
                    throw new InvalidDataException("Unknown step of actor '" + Name + "': " + step);
            }
        }
    }
}