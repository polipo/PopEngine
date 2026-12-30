using System.Collections.Generic;
using System.Xml.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Goes to a sequence, to a frame, or to a frame of another sequence.</summary>
    public class GotoCommand : SequenceCommand
    {
        /// <summary>Name of the new sequence, null to stay in the current one.</summary>
        [XmlAttribute]
        public string sequence;

        /// <summary>Name of the frame, null for the first one.</summary>
        [XmlAttribute]
        public string frame;

        /// <summary>Distance ahead added to every frame of the new sequence.</summary>
        [XmlAttribute]
        public int x;

        /// <summary>Distance down given to the new state.</summary>
        [XmlAttribute]
        public int y;

        /// <summary>Goes to the sequence and to the frame.</summary>
        /// <param name="animation">Animation that reached the command.</param>
        /// <param name="flip">Side the thing looks at.</param>
        /// <param name="states">States of the thing.</param>
        public override void Run(ref AnimationSequence animation, ref SpriteEffects flip, IAnimationStates states)
        {
            if (sequence != null)
            {
                animation.GoToSequence(sequence, new Vector2(x, y), states);
            }

            if (frame != null)
            {
                animation.GoToFrame(frame);
            }
        }

        /// <summary>Looks for a sequence or a frame that does not exist.</summary>
        /// <param name="sequence">Sequence that holds the command.</param>
        /// <param name="sequences">All the sequences of the file.</param>
        /// <returns>The description of the error, null if the command is right.</returns>
        public override string FindError(Sequence sequence, List<Sequence> sequences)
        {
            if (this.sequence == null && frame == null)
            {
                return "Goto needs a sequence or a frame";
            }

            Sequence target = this.sequence == null ? sequence : sequences.Find(item => item.name == this.sequence);
            if (target == null)
            {
                return "Goto to the unknown sequence '" + this.sequence + "'";
            }

            if (frame != null && target.frames.Exists(item => item.name == frame) == false)
            {
                return "Goto to the unknown frame '" + frame + "' of " + target.name;
            }

            return null;
        }
    }
}
