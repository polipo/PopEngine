using System.Collections.Generic;
using Microsoft.Xna.Framework.Input.Touch;

namespace GameEngine
{
    /// <summary>Touches of the screen; keyboard and gamepads are read by GameKeys.</summary>
    public class InputState
    {
        public TouchCollection TouchState;

        public readonly List<GestureSample> Gestures = new List<GestureSample>();

        /// <summary>Reads the touches and the gestures.</summary>
        public void Update()
        {
            TouchState = TouchPanel.GetState();

            Gestures.Clear();
            while (TouchPanel.IsGestureAvailable)
            {
                Gestures.Add(TouchPanel.ReadGesture());
            }
        }
    }
}
