using System.Xml.Linq;
using GameEngine;
using Microsoft.Xna.Framework;

namespace PitfallII
{
    /// <summary>Heroine of Pitfall II: moves like every character, and swings on the vines.</summary>
    public class Hero : PlatformCharacter
    {
        public const string SWING = "SWING";

        // Seconds before a vine just left can be grabbed again
        private const float VINE_PAUSE = 0.6f;

        private Vine vine;
        private float vinePause;

        /// <summary>Reads the hero.</summary>
        /// <param name="element">Hero element of the game file.</param>
        /// <param name="physics">Numbers that rule the movements.</param>
        public Hero(XElement element, Physics physics)
            : base(ContentXml.Get(element, "sequence").Value, (int)ContentXml.Get(element, "width"), (int)ContentXml.Get(element, "height"), physics)
        {
        }

        /// <summary>Puts the hero in a place, still.</summary>
        /// <param name="place">Middle of the feet.</param>
        public override void PlaceAt(Vector2 place)
        {
            vine = null;
            vinePause = 0f;
            base.PlaceAt(place);
        }

        /// <summary>Moves the hero to the other side of the next room, without stopping her.</summary>
        /// <param name="place">Middle of the feet in the new room.</param>
        public override void EnterRoom(Vector2 place)
        {
            vine = null;
            if (State == SWING)
            {
                // The vine stays in the other room, so she lets it go
                velocity = Vector2.Zero;
                vinePause = VINE_PAUSE;
                SetState(FALL);
            }

            base.EnterRoom(place);
        }

        /// <summary>Shows the hero dead.</summary>
        public override void Die()
        {
            vine = null;
            base.Die();
        }

        /// <summary>Swings on a vine, or moves as usual.</summary>
        /// <param name="input">What the player asks.</param>
        /// <param name="room">Room where the hero is.</param>
        /// <param name="elapsed">Seconds passed.</param>
        protected override void Move(PlatformInput input, TileRoom room, float elapsed)
        {
            vinePause -= elapsed;
            if (State == SWING)
            {
                Swing(input);
            }
            else
            {
                base.Move(input, room, elapsed);
            }
        }

        /// <summary>Grabs a vine within reach, or shows the movement.</summary>
        /// <param name="room">Room where the hero is.</param>
        protected override void ShowMovement(TileRoom room)
        {
            vine = isOnGround || vinePause > 0 ? null : ((Room)room).Vines.Find(item => item.CanBeGrabbed(position - new Vector2(0, height)));
            if (vine != null)
            {
                SetState(SWING);
            }
            else
            {
                base.ShowMovement(room);
            }
        }

        /// <summary>Follows the vine, until the player jumps or lets go.</summary>
        /// <param name="input">What the player asks.</param>
        private void Swing(PlatformInput input)
        {
            position = vine.Tip + new Vector2(0, height);

            if (input.Jump || input.Vertical > 0)
            {
                Turn(input.Horizontal);
                velocity = new Vector2(input.Horizontal * physics.WalkSpeed, input.Jump ? -physics.JumpSpeed / 2 : 0f);
                vine = null;
                vinePause = VINE_PAUSE;
                SetState(input.Jump ? JUMP : FALL);
            }
        }
    }
}
