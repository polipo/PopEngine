using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameEngine
{
    /// <summary>Commands run one after the other.</summary>
    public class CommandList
    {
        [XmlElement("Goto", typeof(GotoCommand))]
        [XmlElement("Flip", typeof(FlipCommand))]
        [XmlElement("If", typeof(IfCommand))]
        [XmlElement("Delete", typeof(DeleteCommand))]
        public List<SequenceCommand> items = new List<SequenceCommand>();
    }
}
