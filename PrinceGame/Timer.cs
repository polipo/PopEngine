using System;
using Microsoft.Xna.Framework;

namespace PrinceGame
{
    /// <summary>Hour left to save the princess, with the messages of the status line.</summary>
    public class Timer
    {
        private const int GAME_MINUTES = 60;
        private const int SECONDS_PER_MINUTE = 60;
        private const int LAST_MINUTES = 5;
        private const float MESSAGE_SECONDS = 2f;

        private float secondsLeft = GAME_MINUTES * SECONDS_PER_MINUTE;
        private float messageSeconds;
        private bool isTimePending;

        /// <summary>Message to show now, empty if there is none.</summary>
        public string Message { get; private set; } = string.Empty;

        /// <summary>Minutes left, the one in progress included.</summary>
        public int MinutesLeft
        {
            get { return (int)Math.Ceiling(secondsLeft / SECONDS_PER_MINUTE); }
        }

        /// <summary>Moves the message and, if the time is running, the clock.</summary>
        /// <param name="gameTime">Timing values of the game.</param>
        /// <param name="isRunning">False when the time is stopped.</param>
        public void Update(GameTime gameTime, bool isRunning)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            messageSeconds -= elapsed;

            if (isRunning && secondsLeft > 0)
            {
                int minutes = MinutesLeft;
                secondsLeft = Math.Max(0, secondsLeft - elapsed);

                if (MinutesLeft != minutes && (MinutesLeft <= LAST_MINUTES || MinutesLeft % LAST_MINUTES == 0))
                {
                    isTimePending = true;
                }
            }

            if (messageSeconds > 0 && IsLastMinute() == false)
            {
                return;
            }

            // The seconds of the last minute are always shown
            if (isTimePending || IsLastMinute())
            {
                Show(GetTimeText());
                isTimePending = false;
            }
            else
            {
                Message = string.Empty;
            }
        }

        /// <summary>Shows the number of a level that starts, then the time left.</summary>
        /// <param name="levelNumber">Number to show.</param>
        public void ShowLevel(int levelNumber)
        {
            Show("LEVEL " + levelNumber);
            isTimePending = true;
        }

        /// <summary>Shows the time left as soon as the message in progress ends.</summary>
        public void ShowTime()
        {
            isTimePending = true;
        }

        /// <summary>Puts a message on the status line.</summary>
        /// <param name="text">Text of the message.</param>
        private void Show(string text)
        {
            Message = text;
            messageSeconds = MESSAGE_SECONDS;
        }

        /// <summary>Tells if the last minute is in progress.</summary>
        /// <returns>True during the last minute.</returns>
        private bool IsLastMinute()
        {
            return MinutesLeft == 1;
        }

        /// <summary>Gets the text for the time left.</summary>
        /// <returns>The text, in minutes or in seconds.</returns>
        private string GetTimeText()
        {
            if (secondsLeft <= 0)
            {
                return "TIME HAS EXPIRED!";
            }

            if (IsLastMinute() == false)
            {
                return MinutesLeft + " MINUTES LEFT";
            }

            int seconds = (int)Math.Ceiling(secondsLeft);
            return seconds == 1 ? "1 SECOND LEFT" : seconds + " SECONDS LEFT";
        }
    }
}