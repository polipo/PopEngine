using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameEngine
{
    /// <summary>Reads keyboard and gamepads once per frame and turns them into the actions of a game.</summary>
    /// <remarks>
    /// The actions are the attributes of the elements Keys and Buttons, each with one or more keys or buttons.
    /// The actions of the Engine have a key even if the game does not write them.
    /// </remarks>
    public class GameKeys
    {
        public const string EXIT = "exit";
        public const string DEBUG = "debug";
        public const string FULL_SCREEN = "fullScreen";

        // Tilt of the stick, from 0 to 1, that counts as a direction
        private const float STICK_TILT = 0.5f;
        private const int PADS = 4;

        private static readonly string[] COMMON = { EXIT, DEBUG, FULL_SCREEN };

        private readonly Dictionary<string, Keys[]> keys = new Dictionary<string, Keys[]>
        {
            { EXIT, new[] { Keys.Escape } },
            { DEBUG, new[] { Keys.F1 } },
            { FULL_SCREEN, new[] { Keys.F11 } }
        };

        private readonly Dictionary<string, Buttons[]> buttons = new Dictionary<string, Buttons[]>
        {
            { EXIT, new[] { Buttons.Back } }
        };

        private HashSet<string> down = new HashSet<string>();
        private HashSet<string> lastDown = new HashSet<string>();
        private bool wasAnyDown;

        /// <summary>True while a key or a button is pressed, except those of the Engine.</summary>
        public bool IsAnyDown { get; private set; }

        /// <summary>True only when a key is pressed after all of them were released.</summary>
        public bool IsAnyPressed
        {
            get { return IsAnyDown && wasAnyDown == false; }
        }

        /// <summary>Reads the actions of a game.</summary>
        /// <param name="file">Element that holds Keys and, optional, Buttons.</param>
        public GameKeys(XElement file)
        {
            ReadActions(ContentXml.GetElement(file, "Keys"), keys);
            if (file.Element("Buttons") != null)
            {
                ReadActions(file.Element("Buttons"), buttons);
            }
        }

        /// <summary>Reads the devices; to call once per frame.</summary>
        public void Read()
        {
            Update(Keyboard.GetState(), Enumerable.Range(0, PADS).Select(index => GamePad.GetState((PlayerIndex)index)).ToArray());
        }

        /// <summary>Stores the actions asked now, and remembers those of the frame before.</summary>
        /// <param name="keyboard">State of the keyboard.</param>
        /// <param name="pads">State of the gamepads.</param>
        public void Update(KeyboardState keyboard, params GamePadState[] pads)
        {
            lastDown = down;
            wasAnyDown = IsAnyDown;
            down = new HashSet<string>(keys.Where(item => item.Value.Any(key => keyboard.IsKeyDown(key))).Select(item => item.Key));
            foreach (GamePadState pad in pads.Where(pad => pad.IsConnected))
            {
                down.UnionWith(buttons.Where(item => item.Value.Any(button => IsPressed(pad, button))).Select(item => item.Key));
            }

            bool isOtherKeyDown = keyboard.GetPressedKeys().Any(key => COMMON.Any(action => keys[action].Contains(key)) == false);
            IsAnyDown = isOtherKeyDown || down.Any(action => COMMON.Contains(action) == false);
        }

        /// <summary>Tells if the game has an action.</summary>
        /// <param name="action">Name of the action.</param>
        /// <returns>True if a key or a button does it.</returns>
        public bool Has(string action)
        {
            return keys.ContainsKey(action) || buttons.ContainsKey(action);
        }

        /// <summary>Tells if an action is asked, also for a long time.</summary>
        /// <param name="action">Name of the action.</param>
        /// <returns>True while its key is held.</returns>
        /// <exception cref="InvalidDataException">If the game has no such action.</exception>
        public bool IsDown(string action)
        {
            if (Has(action) == false)
            {
                throw new InvalidDataException("No key for the action '" + action + "'");
            }

            return down.Contains(action);
        }

        /// <summary>Tells if an action has just been asked.</summary>
        /// <param name="action">Name of the action.</param>
        /// <returns>True only in the first frame.</returns>
        public bool IsPressed(string action)
        {
            return IsDown(action) && lastDown.Contains(action) == false;
        }

        /// <summary>Gets the name of the first key of an action, to show it to the player.</summary>
        /// <param name="action">Name of the action.</param>
        /// <returns>The name, in capital letters.</returns>
        public string GetKeyName(string action)
        {
            return keys[action][0].ToString().ToUpperInvariant();
        }

        /// <summary>Reads the keys or the buttons of each action.</summary>
        /// <typeparam name="T">Keys or buttons.</typeparam>
        /// <param name="element">Element with an attribute for each action.</param>
        /// <param name="actions">Actions to fill.</param>
        private static void ReadActions<T>(XElement element, Dictionary<string, T[]> actions) where T : struct, Enum
        {
            foreach (XAttribute attribute in element.Attributes())
            {
                actions[attribute.Name.LocalName] = attribute.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(name => Enum.Parse<T>(name, true)).ToArray();
            }
        }

        /// <summary>Tells if a button is pressed, or the stick is tilted in its direction.</summary>
        /// <param name="gamePad">State of the gamepad.</param>
        /// <param name="button">Button to check.</param>
        /// <returns>True if it is pressed.</returns>
        private static bool IsPressed(GamePadState gamePad, Buttons button)
        {
            Vector2 stick = gamePad.ThumbSticks.Left;
            bool isTilted = (button == Buttons.DPadLeft && stick.X < -STICK_TILT)
                || (button == Buttons.DPadRight && stick.X > STICK_TILT)
                || (button == Buttons.DPadUp && stick.Y > STICK_TILT)
                || (button == Buttons.DPadDown && stick.Y < -STICK_TILT);
            return isTilted || gamePad.IsButtonDown(button);
        }
    }
}
