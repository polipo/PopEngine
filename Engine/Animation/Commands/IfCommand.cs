using System.Collections.Generic;
using System.Xml.Serialization;
using Microsoft.Xna.Framework.Graphics;

namespace GameEngine
{
    /// <summary>Runs its commands if the condition of the state is true, those of Else if it is false.</summary>
    public class IfCommand : SequenceCommand
    {
        [XmlElement("Goto", typeof(GotoCommand))]
        [XmlElement("Flip", typeof(FlipCommand))]
        [XmlElement("If", typeof(IfCommand))]
        [XmlElement("Delete", typeof(DeleteCommand))]
        public List<SequenceCommand> items = new List<SequenceCommand>();

        [XmlElement("Else")]
        public CommandList otherwise = new CommandList();

        /// <summary>Runs the commands chosen by the condition.</summary>
        /// <param name="animation">Animation that reached the command.</param>
        /// <param name="flip">Side the thing looks at.</param>
        /// <param name="states">States of the thing.</param>
        public override void Run(ref AnimationSequence animation, ref SpriteEffects flip, IAnimationStates states)
        {
            List<SequenceCommand> chosen = states.IsTrue ? items : otherwise.items;
            foreach (SequenceCommand command in chosen)
            {
                command.Run(ref animation, ref flip, states);
            }
        }

        /// <summary>Looks for an error in both groups of commands.</summary>
        /// <param name="sequence">Sequence that holds the command.</param>
        /// <param name="sequences">All the sequences of the file.</param>
        /// <returns>The description of the first error, null if the commands are right.</returns>
        public override string FindError(Sequence sequence, List<Sequence> sequences)
        {
            foreach (List<SequenceCommand> group in new[] { items, otherwise.items })
            {
                foreach (SequenceCommand command in group)
                {
                    string error = command.FindError(sequence, sequences);
                    if (error != null)
                    {
                        return error;
                    }
                }
            }

            return null;
        }
    }
}
