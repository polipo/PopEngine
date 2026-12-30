namespace GameEngine
{
    /// <summary>Turns the actions of the player into what a platform character is asked to do.</summary>
    public class PlatformControls
    {
        public const string LEFT = "left";
        public const string RIGHT = "right";
        public const string UP = "up";
        public const string DOWN = "down";

        /// <summary>Action to jump, also used to start and to go on.</summary>
        public const string JUMP = "jump";

        /// <summary>Action to strike, optional.</summary>
        public const string ATTACK = "attack";

        private int horizontal;
        private int vertical;
        private bool isJumpAsked;
        private bool isAttackAsked;

        /// <summary>Stores what the player asks in this frame.</summary>
        /// <param name="actions">Actions of the player.</param>
        /// <param name="isWaiting">True while the game does not listen: the keys pressed now are forgotten.</param>
        public void Read(GameKeys actions, bool isWaiting)
        {
            horizontal = GetDirection(actions, LEFT, RIGHT);
            vertical = GetDirection(actions, UP, DOWN);
            if (isWaiting == false)
            {
                isJumpAsked = isJumpAsked || actions.IsPressed(JUMP);
                isAttackAsked = isAttackAsked || (actions.Has(ATTACK) && actions.IsPressed(ATTACK));
            }
        }

        /// <summary>Gives what the player asks; jump and attack are given only once.</summary>
        /// <returns>The request for one step of the game.</returns>
        public PlatformInput Take()
        {
            PlatformInput input = new PlatformInput
            {
                Horizontal = horizontal,
                Vertical = vertical,
                Jump = isJumpAsked,
                Attack = isAttackAsked
            };
            isJumpAsked = false;
            isAttackAsked = false;
            return input;
        }

        /// <summary>Turns two opposite actions into a direction.</summary>
        /// <param name="actions">Actions of the player.</param>
        /// <param name="negative">Action for left or up.</param>
        /// <param name="positive">Action for right or down.</param>
        /// <returns>-1, 0 or 1.</returns>
        private static int GetDirection(GameKeys actions, string negative, string positive)
        {
            return (actions.IsDown(positive) ? 1 : 0) - (actions.IsDown(negative) ? 1 : 0);
        }
    }
}
