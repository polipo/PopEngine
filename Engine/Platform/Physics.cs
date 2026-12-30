using System.Xml.Linq;

namespace GameEngine
{
    /// <summary>Numbers that rule the movements, in pixels and seconds.</summary>
    public class Physics
    {
        /// <summary>Seconds of a step of the game.</summary>
        public const float STEP = 1f / 60f;

        public float WalkSpeed { get; private set; }
        public float JumpSpeed { get; private set; }
        public float Gravity { get; private set; }
        public float MaxFallSpeed { get; private set; }
        public float ClimbSpeed { get; private set; }

        /// <summary>True if the hero can change direction while he is in the air.</summary>
        public bool HasAirControl { get; private set; }

        /// <summary>Jumps in a row: 1 only from the ground, 2 with a second one in the air.</summary>
        public int Jumps { get; private set; }

        /// <summary>Reads the numbers of a game.</summary>
        /// <param name="element">Physics element of the game file.</param>
        public Physics(XElement element)
        {
            WalkSpeed = (float)ContentXml.Get(element, "walkSpeed");
            JumpSpeed = (float)ContentXml.Get(element, "jumpSpeed");
            Gravity = (float)ContentXml.Get(element, "gravity");
            MaxFallSpeed = (float)ContentXml.Get(element, "maxFallSpeed");
            ClimbSpeed = (float)ContentXml.Get(element, "climbSpeed");
            HasAirControl = ContentXml.GetFlag(element, "airControl");
            Jumps = element.Attribute("jumps") != null ? (int)element.Attribute("jumps") : 1;
        }

        /// <summary>Copies the numbers for a character that walks at another speed.</summary>
        /// <param name="walkSpeed">Speed of the character.</param>
        /// <returns>The copy.</returns>
        public Physics WithWalkSpeed(float walkSpeed)
        {
            Physics copy = (Physics)MemberwiseClone();
            copy.WalkSpeed = walkSpeed;
            return copy;
        }
    }
}
