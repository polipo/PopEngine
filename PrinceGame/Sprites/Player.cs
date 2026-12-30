using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;

namespace PrinceGame
{
public class Player : Swordsman
{
    // Seconds of a frame of the animations, changed by the debug keys + and -
    private const float DEBUG_SPEED_STEP = 0.01f;
    private const float DEBUG_MIN_FRAME_SECONDS = 0.01f;
    private const float DEBUG_MAX_FRAME_SECONDS = 0.5f;
    private const int DEBUG_ENERGY = 15;

    private const string LEFT = "left";
    private const string RIGHT = "right";
    private const string UP = "up";
    private const string DOWN = "down";
    private const string SHIFT = "shift";

    // Distances of the DOS version, where a tile is 14 units wide, in pixels
    private const int ROOM_WIDTH = 640;
    private const int ROOM_HEIGHT = 378;
    private const string SEQUENCES = "KID";
    private const int MAX_LIVE_POINTS = 10;
    private const int SHADOW_LEVEL = 4;

    // Distances of a fight, in units of the DOS version
    private const int DRAW_BEHIND = -10;
    private const int DRAW_DISTANCE = 90;
    private const int BUMP_DISTANCE = 15;

    // Times in frames of the animation
    private const int SHEATHE_REST = 9;
    private const int STRIKE_FRAMES = 15;
    private const int FEATHER_FRAMES = 225;

    // Most pixels of a frame of a fall, after the potion that makes the prince light
    private const int FEATHER_SPEED = 8;
    private const string DRUNK_FRAME = "DRUNK";
    private const string END_FRAME = "END";
    private const string STAND_FRAME = "STAND";

    // Place in front of the stairs, from the left of the left door
    private const int STAIRS_SHIFT = -26;

    // Height of a gate, as that of a character, needed to climb under it
    private const int CLIMB_HEIGHT = 12;

    // Middle of the blades from the left of their tile, half of their width, and right side of the mirror
    private const int BLADES_MIDDLE = 32;
    private const int BLADES_HALF = 10;
    private const int MIRROR_WIDTH = 40;

    // Names of the frames of a jump with the feet on the floor, before and after the flight
    private const string TAKEOFF_FRAME = "TAKEOFF";
    private const string LAND_FRAME = "LAND";

    private const int WEIGHT_DISTANCE = 14;
    private const int TILE_SHIFT = 6;
    private const int LAST_TILE_PIXEL = 54;
    private const int CLIMB_DOWN_DISTANCE = 32;
    private const int GRAB_REACH = 37;
    private const int GRAB_HEIGHT = 50;
    private const int RUNNING_STOOP_STEP = 12;
    private const int MAX_BUMP_HEIGHT = 30;

    // Position beside the edge, from the left of the tile grabbed
    private const int CLIMB_DOWN_LEFT = -13;
    private const int CLIMB_DOWN_RIGHT = -30;
    private const int GRAB_LEFT = 10;
    private const int GRAB_RIGHT = -53;
    private const int JUMP_LONG_LEFT = 29;
    private const int JUMP_LONG_RIGHT = -71;
    private const int JUMP_BACK_LEFT = -8;
    private const int JUMP_BACK_RIGHT = -35;

    private bool canTestEdge;
    private readonly HashSet<string> usedKeys = new HashSet<string>();
    private bool isOffGuard;
    private Enumeration.Items drunkItem;
    private float strikeFrames;
    private float featherFrames;

    /// <summary>True after the potion that turns the screen upside down.</summary>
    public bool IsUpsideDown { get; private set; }

    /// <summary>True while the guards can hear the prince.</summary>
    public bool IsNoisy
    {
        get
        {
            Enumeration.State state = spriteState.Value().state;
            return IsRunning || IsRunJumping || state == Enumeration.State.standjump || state == Enumeration.State.runturn || state == Enumeration.State.runstop || state == Enumeration.State.softland || state == Enumeration.State.medland;
        }
    }

    /// <summary>True while the prince runs.</summary>
    public bool IsRunning
    {
        get { return spriteState.Value().state == Enumeration.State.startrun; }
    }

    /// <summary>True during a running jump.</summary>
    public bool IsRunJumping
    {
        get { return spriteState.Value().state == Enumeration.State.runjump; }
    }

    /// <summary>True during a fall.</summary>
    public bool IsFalling
    {
        get
        {
            Enumeration.State state = spriteState.Value().state;
            return state == Enumeration.State.freefall || state == Enumeration.State.stepfall || state == Enumeration.State.rjumpfall;
        }
    }

    /// <summary>True for a moment after a strike of the prince.</summary>
    public bool HasJustStruck
    {
        get { return strikeFrames > 0; }
    }

    public RoomNew StartRoom = null;
    /// <summary>
    /// Constructors a new player.
    /// </summary>
    public Player(RoomNew room, Vector2 position, Point roomcoords, GraphicsDevice graphicsDevice, SpriteEffects spriteEffect) : base(room, graphicsDevice, SEQUENCES)
    {
        StartRoom = SpriteRoom;
        _roomcord = roomcoords;

        //TAKE PLAYER Position
        Reset(position, spriteEffect);
    }

    /// <summary>
    /// Resets the player to life.
    /// </summary>
    /// <param name="position">The position to come to life at.</param>
    public void Reset(Vector2 position, SpriteEffects spriteEffect)
    {
        m_spriteRoom = StartRoom;
        Restart(position, spriteEffect, PrinceScreen.CONFIG_KID_START_ENERGY);
        Stand();
    }

    /// <summary>
    /// Handles input, performs physics, and animates the player sprite.
    /// </summary>
    /// <remarks>
    /// We pass in all of the input states so that our game is only polling the hardware
    /// once per frame. We also pass the game's orientation because when using the accelerometer,
    /// we need to reverse our motion when the orientation is in the LandscapeRight orientation.
    /// </remarks>
    public override void Update(GameTime gameTime, GameKeys actions)
    {
        Enumeration.Input input = GetInput(actions);
        float frames = (float)gameTime.ElapsedGameTime.TotalSeconds / AnimationSequence.frameRate;
        strikeFrames -= frames;
        featherFrames -= frames;
        usedKeys.RemoveWhere(key => actions.IsDown(key) == false);

        if (spriteState.Value().state == Enumeration.State.climbstairs)
        {
            Animate(gameTime, spriteState);
            if (FrameName == END_FRAME)
            {
                Maze.NextLevel();
            }

            return;
        }

        if (IsAlive == false && IsOnGround)
        {
            ShowDeath();
            Animate(gameTime, spriteState);
            return;
        }

        Enemy enemy = SpriteRoom.SpritesInRoom().OfType<Enemy>().FirstOrDefault(item => item.IsAlive);
        if (IsArmed)
        {
            Fight(actions, enemy);
        }
        else if (enemy == null || MeetEnemy(actions, enemy) == false)
        {
            ParseInput(input);
        }

        HandleCollisionsNew();

        Vector2 previous = Position.Value;
        Animate(gameTime, spriteState);
        KeepOutOfWalls(previous.X);

        if (IsFalling && featherFrames > 0)
        {
            Position.Y = Math.Min(Position.Y, previous.Y + FEATHER_SPEED);
        }

        if (enemy != null && enemy.SpriteRoom == SpriteRoom)
        {
            CheckStrike(enemy);
        }

        if (spriteState.Value().Name == DRUNK_FRAME)
        {
            FeelPotion();
        }
    }

    /// <summary>Fights with the sword in the hand, or puts it away if there is no enemy.</summary>
    /// <param name="actions">Actions of the player.</param>
    /// <param name="enemy">Enemy in the room, null if there is none.</param>
    private void Fight(GameKeys actions, Enemy enemy)
    {
        int distance = enemy != null ? GetDistance(enemy) : DRAW_DISTANCE;
        if (enemy == null || enemy.GetSight(this) != Sight.clear || distance >= DRAW_DISTANCE)
        {
            if (FrameName == READY_FRAME)
            {
                Play(Enumeration.State.resheathe);
            }

            return;
        }

        if (distance < BEHIND_DISTANCE)
        {
            if (FrameName == READY_FRAME)
            {
                TurnWithSword();
            }

            return;
        }

        // A key acts once each time it is pressed
        bool isFacingRight = flip == SpriteEffects.FlipHorizontally;
        if (IsAsked(actions, SHIFT) && StrikeSword())
        {
            usedKeys.Add(SHIFT);
            strikeFrames = STRIKE_FRAMES;
        }
        else if (IsAsked(actions, DOWN))
        {
            if (FrameName == READY_FRAME)
            {
                usedKeys.Add(DOWN);
                isOffGuard = true;
                enemy.Rest(SHEATHE_REST);
                Play(Enumeration.State.fastsheathe);
            }
        }
        else if (IsAsked(actions, UP))
        {
            if (Parry(enemy))
            {
                usedKeys.Add(UP);
            }
        }
        else if (IsAsked(actions, isFacingRight ? RIGHT : LEFT))
        {
            if (AdvanceSword())
            {
                usedKeys.Add(isFacingRight ? RIGHT : LEFT);
            }
        }
        else if (IsAsked(actions, isFacingRight ? LEFT : RIGHT) && RetreatSword())
        {
            usedKeys.Add(isFacingRight ? LEFT : RIGHT);
        }
    }

    /// <summary>Tells if a key is held and has not been used yet.</summary>
    /// <param name="actions">Actions of the player.</param>
    /// <param name="key">Name of the action.</param>
    /// <returns>True if the key asks for something.</returns>
    private bool IsAsked(GameKeys actions, string key)
    {
        return actions.IsDown(key) && usedKeys.Contains(key) == false;
    }

    /// <summary>Raises the sword to stop a strike.</summary>
    /// <param name="enemy">Enemy who strikes.</param>
    /// <returns>True if the prince parries.</returns>
    private bool Parry(Enemy enemy)
    {
        switch (FrameName)
        {
            case READY_FRAME:
            case WALK_FRAME:
                if (enemy.FrameName == WINDUP_FRAME)
                {
                    return false;
                }

                Play(Enumeration.State.readyblock);
                if (enemy.FrameName == THRUST_FRAME)
                {
                    // The sword is already coming
                    sprite.GoToFrame(PARRY_FRAME);
                }

                return true;

            case BLOCKED_FRAME:
                Play(Enumeration.State.strikeblock);
                return true;

            default:
                return false;
        }
    }

    /// <summary>Takes out the sword in front of an enemy, or bumps into him without it.</summary>
    /// <param name="actions">Actions of the player.</param>
    /// <param name="enemy">Enemy in the room.</param>
    /// <returns>True if the prince does something.</returns>
    private bool MeetEnemy(GameKeys actions, Enemy enemy)
    {
        if (actions.IsDown(SHIFT))
        {
            isOffGuard = false;
        }

        if (enemy.GetSight(this) != Sight.clear)
        {
            return false;
        }

        int distance = GetDistance(enemy);
        if (FrameName == STAND_FRAME && Sword && isOffGuard == false && distance >= DRAW_BEHIND && distance < DRAW_DISTANCE)
        {
            Play(Enumeration.State.engarde);
            return true;
        }

        if (IsRunning && enemy.IsArmed && enemy.flip != flip && Math.Abs(distance) <= BUMP_DISTANCE)
        {
            Bump(Enumeration.PriorityState.Force);
            return true;
        }

        return false;
    }

    /// <summary>Shows the prince dead, if his death is not shown yet.</summary>
    private void ShowDeath()
    {
        switch (spriteState.Value().state)
        {
            case Enumeration.State.impale:
            case Enumeration.State.halve:
            case Enumeration.State.deadfall:
            case Enumeration.State.burned:
                break;
            default:
                DropDead();
                break;
        }
    }

    /// <summary>Gives the effect of the potion just drunk.</summary>
    private void FeelPotion()
    {
        switch (drunkItem)
        {
            case Enumeration.Items.flask:
                Energy = Energy + 1;
                SequenceContent.PlaySound("POTION 1");
                break;

            case Enumeration.Items.flaskbig:
                AddLife();
                SequenceContent.PlaySound("POTION 2");
                break;

            case Enumeration.Items.poison:
                Splash(true, null);
                Energy = Energy - 1;
                break;

            case Enumeration.Items.feather:
                featherFrames = FEATHER_FRAMES;
                SequenceContent.PlaySound("LOW WEIGHT");
                break;

            case Enumeration.Items.inverter:
                IsUpsideDown = IsUpsideDown == false;
                break;
        }

        drunkItem = Enumeration.Items.nothing;
    }

    /// <summary>Gives one more life to the prince, and all his energy.</summary>
    public void AddLife()
    {
        LivePoints = Math.Min(LivePoints + 1, MAX_LIVE_POINTS);
        Energy = LivePoints;
    }

    /// <summary>Goes up the stairs of the exit, if the prince is in front of the open door.</summary>
    /// <returns>True if he goes up.</returns>
    private bool ClimbStairs()
    {
        int row = GetRow();
        for (int column = GetWeightColumn() - 1; column <= GetWeightColumn() + 1; column++)
        {
            if (SpriteRoom.GetTile(column, row) is Exit exit && exit.IsOpen)
            {
                int left = exit.State == Enumeration.StateTile.exit_open_left ? column : column - 1;
                _position.X = left * Tile.WIDTH + STAIRS_SHIFT;
                flip = SpriteEffects.None;
                spriteState.Add(Enumeration.State.climbstairs, Enumeration.PriorityState.Force);
                sprite.PlayAnimation(spriteSequence, spriteState.Value());
                if (Maze.levelindex == SHADOW_LEVEL)
                {
                    SequenceContent.PlaySound("END LEVEL WITH SHADOW");
                }

                return true;
            }
        }

        return false;
    }

    /// <summary>Ends a fall: the spikes kill, a light prince is not hurt.</summary>
    /// <param name="rows">Rows of the fall.</param>
    /// <param name="tile">Tile where the prince lands.</param>
    protected override void Land(int rows, Tile tile)
    {
        if (tile is Spikes spikes)
        {
            spikes.Open();
            Impale(Enumeration.PriorityState.Force);
            return;
        }

        base.Land(featherFrames > 0 ? 0 : rows, tile);
    }

    /// <summary>Goes to the room on the side, with the guard who is fighting near it.</summary>
    /// <param name="room">Room on the side.</param>
    /// <param name="shift">Pixels between the two rooms.</param>
    private void ChangeRoom(RoomNew room, int shift)
    {
        Maze.FollowPrince(SpriteRoom, room, shift);
        SpriteRoom = room;
        _position.X += shift;
        isOffGuard = false;
    }

    /// <summary>Gets the height of the prince under a gate.</summary>
    /// <returns>The height, in lines of the DOS version.</returns>
    private int GetHeight()
    {
        switch (spriteState.Value().state)
        {
            case Enumeration.State.crouch:
            case Enumeration.State.crawl:
            case Enumeration.State.softland:
            case Enumeration.State.medland:
                return CROUCHED_HEIGHT;
            default:
                return STANDING_HEIGHT;
        }
    }

    public void ParseInput(Enumeration.Input input)
    {
        if (spriteState.Value().Priority == Enumeration.PriorityState.Normal & sprite.IsStoppable == false)
        {
            return;
        }

        switch (input)
        {
            case Enumeration.Input.none:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.none:
                        Stand(spriteState.Value().Priority);
                        break;

                    case Enumeration.State.stand:
                        Stand(spriteState.Value().Priority);
                        break;

                    case Enumeration.State.startrun:
                        RunStop();
                        break;

                    case Enumeration.State.running:
                        RunStop();
                        break;

                    case Enumeration.State.step1:
                        Stand();
                        break;

                    case Enumeration.State.stepfall:
                        StepFall(spriteState.Value().Priority, spriteState.Value().OffSet);
                        break;

                    case Enumeration.State.crouch:
                        StandUp();
                        break;

                    case Enumeration.State.highjump:
                        Stand();
                        break;

                    case Enumeration.State.hangstraight:
                    case Enumeration.State.hang:
                        HangDrop();
                        break;

                    case Enumeration.State.bump:
                        Bump(spriteState.Value().Priority);
                        break;

                    default:

                        break;
                }
                break;

            //LEFT//////////////////////
            case Enumeration.Input.left:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        if (flip == SpriteEffects.FlipHorizontally)
                        {
                            Turn();
                        }
                        else
                        {
                            StartRunning();
                        }
                        break; 

                    case Enumeration.State.step1:
                        StartRunning();
                        break;

                    case Enumeration.State.crouch:
                        if (flip == SpriteEffects.FlipHorizontally)
                        {
                            return;
                        }
                        Crawl();
                        break; 

                    case Enumeration.State.stepfall:
                        StepFall();
                        break; 

                    case Enumeration.State.startrun:
                        if (flip == SpriteEffects.FlipHorizontally)
                        {
                            RunTurn();
                        }
                        break; 

                    case Enumeration.State.hang:
                        HangDrop();
                        break;
                    case Enumeration.State.bump:
                        Bump(spriteState.Value().Priority);
                        break;

                    default:

                        break;
                }
                break;

            //SHIFTLEFT//////////////////////
            case Enumeration.Input.leftshift:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        if (flip == SpriteEffects.FlipHorizontally)
                        {
                            Turn();
                        }
                        else
                        {
                            StepForward();
                        }
                        break;

                    case Enumeration.State.hangstraight:
                    case Enumeration.State.hang:
                        Hang();
                        break;

                    case Enumeration.State.bump:
                        Bump(spriteState.Value().Priority);
                        break;

                    default:

                        break;
                }
                break;

            //LEFTDOWN//////////////////////
            case Enumeration.Input.leftdown:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.crouch:
                        if (flip == SpriteEffects.None)
                        {
                            Crawl();
                        }
                        break; 

                    case Enumeration.State.startrun:
                        Stoop(new Vector2(RUNNING_STOOP_STEP, 0));
                        break;

                    default:
                        break;
                }
                break;

            //LEFTUP//////////////////////
            case Enumeration.Input.leftup:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        StandJump();
                        break;

                    case Enumeration.State.startrun:
                        RunJump();
                        break;

                    case Enumeration.State.stepfall:
                        StepFall();
                        break;

                    default:
                        break;
                }
                break;

            //RIGHT//////////////////////
            case Enumeration.Input.right:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        if (flip == SpriteEffects.None)
                        {
                            Turn();
                        }
                        else
                        {
                            StartRunning();
                        }
                        break;

                    case Enumeration.State.step1:
                        StartRunning();
                        break; 

                    case Enumeration.State.crouch:
                        if (flip == SpriteEffects.None)
                        {
                            return;
                        }
                        Crawl();
                        break;

                    case Enumeration.State.stepfall:
                        StepFall();
                        break;

                    case Enumeration.State.startrun:
                        if (flip == SpriteEffects.None)
                        {
                            RunTurn();
                        }
                        break;

                    default:

                        break;
                }
                break;

            //SHIFTRIGHT//////////////////////
            case Enumeration.Input.rightshift:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        if (flip == SpriteEffects.None)
                        {
                            Turn();
                        }
                        else
                        {
                            StepForward();
                        }
                        break;

                    case Enumeration.State.hang:
                        Hang();
                        break;

                    default:

                        break;
                }
                break;

            //RIGHTDOWN//////////////////////
            case Enumeration.Input.righdown:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.crouch:
                        if (flip != SpriteEffects.None)
                        {
                            Crawl();
                        }
                        break;

                    case Enumeration.State.hang:
                        ClimbFail();
                        break;

                    case Enumeration.State.startrun:
                        Stoop(new Vector2(RUNNING_STOOP_STEP, 0));
                        break;

                    default:
                        break;
                }
                break;

            //RIGHTUP//////////////////////
            case Enumeration.Input.rightup:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        StandJump();
                        break;

                    case Enumeration.State.startrun:
                        RunJump();
                        break;

                    case Enumeration.State.stepfall:
                        StepFall();
                        break;

                    default:
                        break;
                }
                break;

            //DOWN//////////////////////
            case Enumeration.Input.down:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.stand:
                        Stoop();
                        break;

                    case Enumeration.State.hang:
                    case Enumeration.State.hangstraight:
                        HangDrop();
                        break;

                    case Enumeration.State.startrun:
                        Stoop(new Vector2(RUNNING_STOOP_STEP, 0));
                        break;

                    default:

                        break;
                }
                break;

            //UP//////////////////////
            case Enumeration.Input.up:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.running:
                    case Enumeration.State.startrun:
                        RunStop();
                        break;

                    case Enumeration.State.stand:
                        if (ClimbStairs() == false)
                        {
                            HighJump();
                        }

                        break;

                    case Enumeration.State.jumphangLong:
                    case Enumeration.State.jumphangMed:
                    case Enumeration.State.hang:
                    case Enumeration.State.hangstraight:
                        ClimbUp();
                        if (input == Enumeration.Input.upshift)
                        {
                            Hang();
                        }
                        break;

                    default:

                        break;
                }
                break;

            //SHIFT/////////////////////////
            case Enumeration.Input.shift:
                switch (spriteState.Value().state)
                {
                    case Enumeration.State.jumphangLong:
                    case Enumeration.State.jumphangMed:
                        Hang();
                        break; 

                    case Enumeration.State.stepfall:
                    case Enumeration.State.freefall:
                        if (isHangable() == true)
                        {
                            Hang();
                        }
                        break;

                    default:
                        CheckItemOnFloor();
                        break;
                }
                break;

            default:

                break;
        }
    }

    /// <summary>Gets the movement asked by the player.</summary>
    /// <param name="actions">Actions of the player.</param>
    /// <returns>The movement, none while an animation cannot be stopped.</returns>
    private Enumeration.Input GetInput(GameKeys actions)
    {
        if (spriteState.Value().Priority == Enumeration.PriorityState.Force || (PrinceScreen.CONFIG_DEBUG && RunDebugAction(actions)))
        {
            return Enumeration.Input.none;
        }

        // The keys used in the fight do nothing until they are released
        bool isUp = IsAsked(actions, UP);
        bool isDown = IsAsked(actions, DOWN);
        bool isShift = IsAsked(actions, SHIFT);

        if (IsAsked(actions, LEFT))
        {
            return isUp ? Enumeration.Input.leftup : isDown ? Enumeration.Input.leftdown : isShift ? Enumeration.Input.leftshift : Enumeration.Input.left;
        }

        if (IsAsked(actions, RIGHT))
        {
            return isUp ? Enumeration.Input.rightup : isDown ? Enumeration.Input.righdown : isShift ? Enumeration.Input.rightshift : Enumeration.Input.right;
        }

        if (isUp)
        {
            return Enumeration.Input.up;
        }

        if (isDown)
        {
            return Enumeration.Input.down;
        }

        return isShift ? Enumeration.Input.shift : Enumeration.Input.none;
    }

    /// <summary>Runs the debug action just asked: another room or level, speed of the animations, energy.</summary>
    /// <param name="actions">Actions of the player.</param>
    /// <returns>True if there was one.</returns>
    private bool RunDebugAction(GameKeys actions)
    {
        if (actions.IsPressed("debugRoomUp"))
        {
            SpriteRoom = Maze.UpRoom(SpriteRoom);
        }
        else if (actions.IsPressed("debugRoomDown"))
        {
            SpriteRoom = Maze.DownRoom(SpriteRoom);
        }
        else if (actions.IsPressed("debugRoomLeft"))
        {
            SpriteRoom = Maze.LeftRoom(SpriteRoom);
        }
        else if (actions.IsPressed("debugRoomRight"))
        {
            SpriteRoom = Maze.RightRoom(SpriteRoom);
        }
        else if (actions.IsPressed("debugRoomPrevious"))
        {
            SpriteRoom = Maze.PreviuosRoom(SpriteRoom);
        }
        else if (actions.IsPressed("debugRoomNext"))
        {
            SpriteRoom = Maze.NextRoom(SpriteRoom);
        }
        else if (actions.IsPressed("debugRoomReload"))
        {
            SpriteRoom = Maze.RoomGet(SpriteRoom);
        }
        else if (actions.IsPressed("debugLevelNext"))
        {
            Maze.NextLevel();
        }
        else if (actions.IsPressed("debugLevelPrevious"))
        {
            Maze.PreviousLevel();
        }
        else if (actions.IsPressed("debugLevelRestart"))
        {
            Maze.RestartLevel();
        }
        else if (actions.IsPressed("debugFaster"))
        {
            PrinceScreen.CONFIG_FRAMERATE = Math.Max(PrinceScreen.CONFIG_FRAMERATE - DEBUG_SPEED_STEP, DEBUG_MIN_FRAME_SECONDS);
        }
        else if (actions.IsPressed("debugSlower"))
        {
            PrinceScreen.CONFIG_FRAMERATE = Math.Min(PrinceScreen.CONFIG_FRAMERATE + DEBUG_SPEED_STEP, DEBUG_MAX_FRAME_SECONDS);
        }
        else if (actions.IsPressed("debugStrong"))
        {
            Maze.player.Sword = true;
            Maze.player.LivePoints = DEBUG_ENERGY;
            Maze.player.Energy = DEBUG_ENERGY;
        }
        else
        {
            return false;
        }

        return true;
    }

    //    // Get the player's bounding rectangle and find neighboring tiles.


    private System.Nullable<bool> IsFrontOfBlock(bool isForHang)
    {
        // Get the player's bounding rectangle and find neighboring tiles.
        Rectangle playerBounds = _position.Bounding;
        Vector4 v4 = SpriteRoom.getBoundTiles(playerBounds);

        int x = 0;
        int y = 0;

        if (flip == SpriteEffects.FlipHorizontally)
        {
            x = Convert.ToInt32(Math.Truncate(v4.Y));
            y = Convert.ToInt32(Math.Truncate(v4.Z));
        }
        else
        {
            x = Convert.ToInt32(Math.Truncate(v4.X));
            y = Convert.ToInt32(Math.Truncate(v4.W));
        }

        Rectangle tileBounds = SpriteRoom.GetBounds(x, y);
        Vector2 depth = RectangleExtensions.GetIntersectionDepth(playerBounds, tileBounds);
        Enumeration.TileType tileType = SpriteRoom.GetType(x, y);

        if (tileType != Enumeration.TileType.block)
        {
            return null;
        }

        if (isForHang == true)
        {
            return true;
        }

        if (flip == SpriteEffects.FlipHorizontally)
        {
            if (depth.X <= -18 & depth.X > (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION))
            {
                //18*3 = 54 step forward....
                return true;
            }
            else if (depth.X <= (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION))
            {
                return false;
            }
            else
            {
                return null;
            }
        }
        else
        {
            if (depth.X >= 18 & depth.X < (Tile.PERSPECTIVE + PLAYER_L_PENETRATION))
            {
                //18*3 = 54 step forward....
                return true;
            }
            else if (depth.X >= (Tile.PERSPECTIVE + PLAYER_L_PENETRATION))
            {
                return false;
            }
            else
            {
                return null;
            }
        }
    }

    //    //Check if kid outside Room 

    //            //and for upper room...

    //    //IS ON GROUND!
    //        //Align to tile x
    //        //CHECK IF LOOSE ENERGY...

    public void CheckItemOnFloor()
    {
        Vector2 v2 = SpriteRoom.getCenterTile(_position.Bounding);

        int x = Convert.ToInt32(Math.Truncate(v2.X));
        int y = Convert.ToInt32(Math.Truncate(v2.Y));

        Tile t = SpriteRoom.GetTile(x, y);

        if (t.item != null)
        {
            drunkItem = t.item.Kind;
            switch (t.item.Kind)
            {
                case Enumeration.Items.flask:
                case Enumeration.Items.poison:
                case Enumeration.Items.feather:
                case Enumeration.Items.inverter:
                    DrinkPotion();
                    break;

                case Enumeration.Items.flaskbig:
                    DrinkPotionBig();
                    break;

                case Enumeration.Items.sword:
                    PickupSword();
                    break;
            }

            SpriteRoom.SubsTile(v2, Enumeration.TileType.floor);
        }
    }

    public void HandleCollisionsNew()
    {
        isGround();
        PressGrabbedTile();

        Rectangle playerBounds = _position.Bounding;
        //Find how many tiles are near on the left
        Vector4 v4 = SpriteRoom.getBoundTiles(playerBounds);
        bool isInAir = IsInAir();

        // For each potentially colliding Tile, warning the for check only the player row ground..W
        for (int y = Convert.ToInt32(Math.Truncate(v4.Z)); y <= Convert.ToInt32(Math.Truncate(v4.W)); y++)
        {
            for (int x = Convert.ToInt32(Math.Truncate(v4.X)); x <= Convert.ToInt32(Math.Truncate(v4.Y)); x++)
            {
                RealPosition = new Point(x, y);
                Rectangle tileBounds = SpriteRoom.GetBounds(x, y);
                Vector2 depth = RectangleExtensions.GetIntersectionDepth(playerBounds, tileBounds);
                Enumeration.TileType tileType = SpriteRoom.GetType(x, y);

                // Who jumps over a plate or a loose floor does not press it
                if (isInAir && (tileType == Enumeration.TileType.pressplate || tileType == Enumeration.TileType.closeplate || tileType == Enumeration.TileType.loose))
                {
                    continue;
                }

                switch (tileType)
                {
                    case Enumeration.TileType.spikes:
                        if (IsAlive == false)
                        {
                            ((Spikes)SpriteRoom.GetTile(x, y)).Open();
                            return;
                        }

                        if (depth.X < (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION + Player.PLAYER_STAND_FRAME))
                        {
                            ((Spikes)SpriteRoom.GetTile(x, y)).Open();
                        }
                        else if (depth.X > (Tile.PERSPECTIVE + PLAYER_L_PENETRATION - Player.PLAYER_STAND_FRAME))
                        {
                            ((Spikes)SpriteRoom.GetTile(x, y)).Open();
                        }

                        // Who walks slowly between the spikes is safe
                        bool isTrampling = IsRunning || (IsRunJumping && isInAir == false) || (spriteState.Value().state == Enumeration.State.standjump && FrameName == LAND_FRAME);
                        if (isTrampling && y == GetRow() && x == GetWeightColumn())
                        {
                            Impale(Enumeration.PriorityState.Force);
                            return;
                        }

                        break;

                    case Enumeration.TileType.chomper:
                        float blades = x * Tile.WIDTH + BLADES_MIDDLE;
                        bool isBetween = _position.X + BODY_LEFT < blades + BLADES_HALF && _position.X + BODY_RIGHT > blades - BLADES_HALF;
                        if (IsAlive && isBetween && y == GetRow() && ((Chomper)SpriteRoom.GetTile(x, y)).IsBiting)
                        {
                            Halve();
                            return;
                        }

                        break;

                    case Enumeration.TileType.lava:

                        if (IsAlive == false)
                        {
                            ((Lava)SpriteRoom.GetTile(x, y)).Open();
                            return;
                        }

                        if (depth.X < (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION + Player.PLAYER_STAND_FRAME))
                        {
                            ((Lava)SpriteRoom.GetTile(x, y)).Open();
                        }
                        else if (depth.X > (Tile.PERSPECTIVE + PLAYER_L_PENETRATION - Player.PLAYER_STAND_FRAME))
                        {
                            ((Lava)SpriteRoom.GetTile(x, y)).Open();
                        }

                        if (depth.Y >= 0)
                        {
                            if (SpriteRoom.GetTile(x, y).tileState.Value().state == Enumeration.StateTile.open)
                            {
                                if (this.spriteState.Value().state == Enumeration.State.stand & this.spriteState.Previous().state == Enumeration.State.bump)
                                {
                                    Burned(Enumeration.PriorityState.Normal);
                                }
                                if (this.spriteState.Value().state == Enumeration.State.deadfall)
                                {
                                    Burned(Enumeration.PriorityState.Normal);
                                }
                            }
                            if (SpriteRoom.GetTile(x, y).tileState.Value().state == Enumeration.StateTile.opened)
                            {
                                if (this.spriteState.Value().state == Enumeration.State.startrun)
                                {
                                    Burned(Enumeration.PriorityState.Normal);
                                }
                            }
                        }

                        break;
                    case Enumeration.TileType.loose:
                        if (depth.X < (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION + Player.PLAYER_STAND_FRAME))
                        {
                            ((Loose)SpriteRoom.GetTile(x, y)).Press();
                        }
                        else if (depth.X > (Tile.PERSPECTIVE + PLAYER_L_PENETRATION - Player.PLAYER_STAND_FRAME))
                        {
                            ((Loose)SpriteRoom.GetTile(x, y)).Press();
                        }
                        else
                        {
                            isLoosable();
                        }

                        break;

                    case Enumeration.TileType.pressplate:
                        if (depth.X < (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION))
                        {
                            ((PressPlate)SpriteRoom.GetTile(x, y)).Press();
                        }
                        else if (depth.X > (Tile.PERSPECTIVE + PLAYER_L_PENETRATION))
                        {
                            ((PressPlate)SpriteRoom.GetTile(x, y)).Press();
                        }
                        break; 

                    case Enumeration.TileType.closeplate:
                        if (depth.X < (-Tile.PERSPECTIVE - PLAYER_R_PENETRATION))
                        {
                            ((ClosePlate)SpriteRoom.GetTile(x, y)).Press();
                        }
                        else if (depth.X > (Tile.PERSPECTIVE + PLAYER_L_PENETRATION))
                        {
                            ((ClosePlate)SpriteRoom.GetTile(x, y)).Press();
                        }
                        break; 

                    case Enumeration.TileType.gate:  
                    case Enumeration.TileType.block:
                    
                        if (tileType == Enumeration.TileType.gate)
                        {
                            if (((Gate)SpriteRoom.GetTile(x, y)).CanPass(GetHeight()))
                            {
                                break;
                            }
                        }
                        if (y == GetRow() && HitWall(tileBounds))
                        {
                            return;
                        }

                        playerBounds = BoundingRectangle;
                        break;

                    case Enumeration.TileType.mirror:

                        // Only a running jump to the left goes through the mirror
                        Rectangle mirror = new Rectangle(tileBounds.X, tileBounds.Y, MIRROR_WIDTH, tileBounds.Height);
                        if (y == GetRow() && IsRunJumping && isInAir && flip == SpriteEffects.None)
                        {
                            if (GetWallPush(mirror, true, false) != 0)
                            {
                                Maze.Events.Shadow.LeaveMirror();
                            }

                            break;
                        }

                        if (y == GetRow() && HitWall(mirror))
                        {
                            return;
                        }

                        playerBounds = BoundingRectangle;
                        break;
                }
            }
        }
        //check if out room
        if (_position.Y > RoomNew.BOTTOM_LIMIT + 10)
        {
            if (Maze.IsFallingExit(SpriteRoom))
            {
                Maze.NextLevel();
                return;
            }

            RoomNew room = Maze.DownRoom(SpriteRoom);
            // As in the DOS version, who falls out of the level dies
            if (Maze.rooms.Contains(room) == false)
            {
                if (IsAlive)
                {
                    Energy = 0;
                    DeadFall();
                }

                return;
            }

            EnterRoomBelow(room);
        }
        else if (_position.X >= RoomNew.RIGHT_LIMIT && Maze.rooms.Contains(Maze.RightRoom(SpriteRoom)))
        {
            ChangeRoom(Maze.RightRoom(SpriteRoom), -ROOM_WIDTH);
        }
        else if (_position.X <= RoomNew.LEFT_LIMIT)
        {
            ChangeRoom(Maze.LeftRoom(SpriteRoom), ROOM_WIDTH);
        }
        else if (_position.Y < RoomNew.TOP_LIMIT - 10 && IsFalling == false)
        {
            RoomNew room = Maze.UpRoom(SpriteRoom);
            SpriteRoom = room;
            //Y=270
            _position.Y += ROOM_HEIGHT;
        }
    }

    /// <summary>Moves the prince to the room below, at the same height of the level.</summary>
    /// <param name="room">Room below.</param>
    public void EnterRoomBelow(RoomNew room)
    {
        SpriteRoom = room;
        _position.Y -= ROOM_HEIGHT;

        // The height of the fall is measured from here
        PositionFall = new Vector2(Position.X, PositionFall.Y - ROOM_HEIGHT);
    }

    //    //FIX SNAP TO THE GRID

    //    FIX SNAP TO THE GRID

    public void Impale(Enumeration.PriorityState priority)
    {
        spriteState.Add(Enumeration.State.impale, priority);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        Energy = 0;
        SequenceContent.PlaySound("SOMETHING SPIKED");
    }

    /// <summary>Cuts the prince in two.</summary>
    private void Halve()
    {
        Energy = 0;
        spriteState.Add(Enumeration.State.halve, Enumeration.PriorityState.Force);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        SequenceContent.PlaySound("SOMETHING CHOPPED");
    }

    public void Burned(Enumeration.PriorityState priority)
    {
        spriteState.Add(Enumeration.State.burned, priority);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        Energy = 0;
    }

    public void Turn()
    {
        if (flip == SpriteEffects.FlipHorizontally)
        {
            flip = SpriteEffects.None;
        }
        else
        {
            flip = SpriteEffects.FlipHorizontally;
        }

        spriteState.Add(Enumeration.State.turn);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand);
    }

    public void RunStop()
    {
        RunStop(Enumeration.PriorityState.Normal);
    }

    public void RunStop(Enumeration.PriorityState priority)
    {
        spriteState.Add(Enumeration.State.runstop);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand);
    }

    public void StartRunning()
    {
        if (WalkToWall() == true)
        {
            return;
        }

        spriteState.Add(Enumeration.State.startrun);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    /// <summary>Keeps the prince out of a wall: he bumps into it, or falls along it.</summary>
    /// <param name="wall">Bounds of the wall.</param>
    /// <returns>True if the prince bumps.</returns>
    private bool HitWall(Rectangle wall)
    {
        // The steps of a fight are stopped by the fight itself
        if (IsArmed)
        {
            return false;
        }

        Enumeration.State state = spriteState.Value().state;
        bool isFalling = false;
        switch (state)
        {
            case Enumeration.State.highjump:
            case Enumeration.State.hang:
            case Enumeration.State.hangstraight:
            case Enumeration.State.hangdrop:
            case Enumeration.State.hangfall:
            case Enumeration.State.jumphangMed:
            case Enumeration.State.jumphangLong:
            case Enumeration.State.climbup:
            case Enumeration.State.climbdown:
                return false;
            case Enumeration.State.freefall:
            case Enumeration.State.stepfall:
            case Enumeration.State.rjumpfall:
                isFalling = true;
                break;
        }

        bool isJumping = state == Enumeration.State.runjump || state == Enumeration.State.standjump;
        int push = GetWallPush(wall, isJumping, isFalling);
        if (push == 0)
        {
            return false;
        }

        _position.X += push;
        if (isFalling)
        {
            return false;
        }

        // In the DOS version a jump that ends against a wall is put back on its floor
        float floor = RoomNew.GetSpritePosition(0, GetRow()).Y;
        if (_position.Y < floor && floor - _position.Y < MAX_BUMP_HEIGHT)
        {
            _position.Y = floor;
        }

        Bump(Enumeration.PriorityState.Force);
        return true;
    }

    /// <summary>Gets how far the prince must be moved to stay out of a wall.</summary>
    /// <param name="wall">Bounds of the wall.</param>
    /// <param name="isJumping">True during a jump, when one step can cross half of the wall.</param>
    /// <param name="isFalling">True during a fall, when the wall can also be behind the prince.</param>
    /// <returns>The horizontal distance, 0 if he does not touch the wall.</returns>
    private int GetWallPush(Rectangle wall, bool isJumping, bool isFalling)
    {
        Rectangle bounds = _position.Bounding;
        int center = bounds.Center.X;
        bool isFacingRight = flip == SpriteEffects.FlipHorizontally;
        bool isInside = center >= wall.Left && center < wall.Right;
        bool isWallOnRight = isInside && isJumping == false ? center < wall.Center.X : isFacingRight;
        bool isPassed = isFacingRight ? center >= wall.Right : center < wall.Left;

        if (isPassed || (isWallOnRight != isFacingRight && isFalling == false))
        {
            return 0;
        }

        return isWallOnRight
            ? Math.Min(0, wall.Left + Tile.PERSPECTIVE + PLAYER_R_PENETRATION - bounds.Right)
            : Math.Max(0, wall.Right - Tile.PERSPECTIVE - PLAYER_L_PENETRATION - bounds.Left);
    }
    /// <summary>Takes the prince beside the wall ahead, or makes him bump if he already is there.</summary>
    /// <returns>True if there is a wall ahead.</returns>
    private bool WalkToWall()
    {
        if (IsFrontOfBlock(false) == null)
        {
            return false;
        }

        Rectangle bounds = _position.Bounding;
        Vector4 tiles = SpriteRoom.getBoundTiles(bounds);
        int distance = flip == SpriteEffects.FlipHorizontally
            ? Tile.PERSPECTIVE + PLAYER_R_PENETRATION - (bounds.Right - (int)tiles.Y * Tile.WIDTH)
            : Tile.PERSPECTIVE + PLAYER_L_PENETRATION - (((int)tiles.X + 1) * Tile.WIDTH - bounds.Left);
        if (distance <= 0)
        {
            Bump(Enumeration.PriorityState.Normal);
            return true;
        }

        PlayStep(Enumeration.State.fullstep);
        sprite.SetDistance(distance);
        return true;
    }

    /// <summary>Plays a step, then the prince stands.</summary>
    /// <param name="step">Kind of step.</param>
    private void PlayStep(Enumeration.State step)
    {
        spriteState.Add(step);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand);
    }

    public void StepForward()
    {
        if (sprite.IsStoppable == false || WalkToWall() == true)
        {
            return;
        }

        // The prince stops at the edge, tests it with his foot, and only then goes on
        int distance = GetDistanceToEdge();
        Tile ahead = SpriteRoom.GetTile(GetWeightColumn() + GetDirection(), GetRow());
        bool isEdge = ahead.collision == Enumeration.TileCollision.Passable || ahead.Type == Enumeration.TileType.loose || ahead.Type == Enumeration.TileType.closeplate;
        if (isEdge && distance > 0)
        {
            canTestEdge = true;
            PlayStep(Enumeration.State.fullstep);
            sprite.SetDistance(distance);
        }
        else if (isEdge && canTestEdge)
        {
            canTestEdge = false;
            PlayStep(Enumeration.State.testfoot);
        }
        else
        {
            PlayStep(Enumeration.State.fullstep);
        }
    }

    /// <summary>Presses the floor the prince is hanging from.</summary>
    private void PressGrabbedTile()
    {
        if (spriteState.Value().state != Enumeration.State.hang && spriteState.Value().state != Enumeration.State.hangstraight)
        {
            return;
        }

        Tile tile = SpriteRoom.GetTile(GetWeightColumn() + GetDirection(), GetRow() - 1);
        if (tile is Loose loose)
        {
            loose.Press();
        }
        else if (tile is PressPlate plate)
        {
            plate.Press();
        }
        else if (tile is ClosePlate closePlate)
        {
            closePlate.Press();
        }
    }

    public void Crouch(Enumeration.PriorityState priority)
    {
        Crouch(priority, null);
    }

    public void Crouch(Enumeration.PriorityState priority, System.Nullable<bool> stoppable)
    {
        Crouch(Enumeration.PriorityState.Normal, stoppable, Vector2.Zero);
    }

    public void Crouch(Enumeration.PriorityState priority, System.Nullable<bool> stoppable, Vector2 offset)
    {
        if (priority == Enumeration.PriorityState.Normal & sprite.IsStoppable == false)
        {
            return;
        }

        spriteState.Add(Enumeration.State.crouch, priority, stoppable, offSet: offset);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void Crawl()
    {
        spriteState.Add(Enumeration.State.crawl);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    /// Remnber: for example the top gate is x=3 y=1
    /// first row bottom = 2 the top row = 0..
    /// </summary>
    /// <returns>
    /// true = climbable floor
    /// false = no climb
    /// 
    /// </returns>
    /// <summary>Gets the point that holds the weight of the prince, from the left of the first tile.</summary>
    /// <returns>The horizontal position, in pixels.</returns>
    private int GetWeight()
    {
        int basePoint = flip == SpriteEffects.FlipHorizontally ? BASE_RIGHT : BASE_LEFT;
        return (int)_position.X + basePoint - GetDirection() * WEIGHT_DISTANCE - TILE_SHIFT;
    }

    /// <summary>Gets the column of the tile that holds the weight of the prince.</summary>
    /// <returns>The column, from 0 on the left.</returns>
    private int GetWeightColumn()
    {
        return (int)Math.Floor(GetWeight() / (float)Tile.WIDTH);
    }

    /// <summary>Gets the distance between the weight of the prince and the edge ahead of the tile.</summary>
    /// <returns>The distance, in pixels.</returns>
    private int GetDistanceToEdge()
    {
        int inside = GetWeight() - GetWeightColumn() * Tile.WIDTH;
        return flip == SpriteEffects.FlipHorizontally ? Math.Max(0, LAST_TILE_PIXEL - inside) : inside;
    }

    /// <summary>Tells if the prince is in the part of a jump without the feet on the floor.</summary>
    /// <returns>True from the end of the run-up to the landing.</returns>
    private bool IsInAir()
    {
        Enumeration.State state = spriteState.Value().state;
        bool isJumping = state == Enumeration.State.runjump || state == Enumeration.State.standjump;
        return isJumping && sprite.CurrentFrame.name != TAKEOFF_FRAME && sprite.CurrentFrame.name != LAND_FRAME;
    }

    /// <summary>Tells if there is a floor under the prince, so that he can jump.</summary>
    /// <returns>True if he does not stand over the void.</returns>
    private bool HasFloor()
    {
        Vector2 tile = SpriteRoom.getCenterTile(_position.Bounding);
        return SpriteRoom.GetCollision((int)tile.X, (int)tile.Y) != Enumeration.TileCollision.Passable;
    }

    /// <summary>Tells if the prince can climb down behind him, and moves him to the edge.</summary>
    /// <returns>True if there is no floor behind and the edge is near.</returns>
    private bool isClimbableDown()
    {
        int x = GetWeightColumn();
        if (SpriteRoom.GetCollision(x - GetDirection(), GetRow()) != Enumeration.TileCollision.Passable || GetDistanceToEdge() < CLIMB_DOWN_DISTANCE)
        {
            return false;
        }

        _position.X = x * Tile.WIDTH + (flip == SpriteEffects.FlipHorizontally ? CLIMB_DOWN_RIGHT : CLIMB_DOWN_LEFT);
        return true;
    }

    /// <summary>Tells if the falling prince can grab the floor ahead, and moves him under its edge.</summary>
    /// <returns>True if the floor is within reach.</returns>
    protected bool isHangable()
    {
        int direction = GetDirection();
        int y = GetRow();
        int x = (int)Math.Floor((GetWeight() - direction * GRAB_REACH) / (float)Tile.WIDTH);
        float ground = RoomNew.GetSpritePosition(x, y).Y;
        if (_position.Y > ground || _position.Y < ground - GRAB_HEIGHT || SpriteRoom.GetCollision(x, y - 1) != Enumeration.TileCollision.Passable || SpriteRoom.GetCollision(x + direction, y - 1) != Enumeration.TileCollision.Platform)
        {
            return false;
        }

        _position.X = (x + direction) * Tile.WIDTH + (direction > 0 ? GRAB_RIGHT : GRAB_LEFT);
        _position.Y = ground;
        return true;
    }

    /// <summary>
    /// Remnber: for example the top gate is x=3 y=1
    /// first row bottom = 2 the top row = 0..
    /// </summary>
    /// <returns>
    /// true = climbable floor
    /// false = no climb
    /// 
    /// </returns>
    private Enumeration.State isClimbable()
    {
        // Get the player's bounding rectangle and find neighboring tiles.
        Rectangle playerBounds = _position.Bounding;
        Vector2 v2 = SpriteRoom.getCenterTile(playerBounds);

        int x = Convert.ToInt32(Math.Truncate(v2.X));
        int y = Convert.ToInt32(Math.Truncate(v2.Y));

        Enumeration.TileCollision tileCollision = SpriteRoom.GetCollision(x, y - 1);
        // = _room.GetType(x, y - 1);

        if (tileCollision == Enumeration.TileCollision.Platform)
        {
            //CHECK KID IS UNDER THE FLOOR CHECK NEXT TILE
            if (flip == SpriteEffects.FlipHorizontally)
            {
                x = x - 1;
            }
            else
            {
                x = x + 1;
            }
            tileCollision = SpriteRoom.GetCollision(x, y - 1);
            if (tileCollision != Enumeration.TileCollision.Passable)
            {
                return Enumeration.State.none;
            }
            x = Convert.ToInt32(Math.Truncate(v2.X));
            //THE FLOOR FOR CLIMB UP
            Tile t = SpriteRoom.GetTile(new Vector2(x, y));
            if (t.Type == Enumeration.TileType.gate)
            {
                if (((Gate)t).CanPass(CLIMB_HEIGHT) == false)
                {
                    return Enumeration.State.none;
                }
            }
        }
        else if (tileCollision == Enumeration.TileCollision.Passable)
        {
            if (flip == SpriteEffects.FlipHorizontally)
            {
                x = x + 1;
            }
            else
            {
                x = x - 1;
            }
            tileCollision = SpriteRoom.GetCollision(x, y - 1);
            if (tileCollision != Enumeration.TileCollision.Platform)
            {
                return Enumeration.State.none;
            }

            Tile t = SpriteRoom.GetTile(new Vector2(x, y - 1));
            if (t.Type == Enumeration.TileType.gate)
            {
                if (((Gate)t).CanPass(CLIMB_HEIGHT) == false)
                {
                    return Enumeration.State.none;
                }
            }
        }
        else
        {
            return Enumeration.State.none;
        }

        //If is a door close isnt climbable

        // Without a floor behind, the prince stands under the edge and jumps back to reach it
        bool isFacingRight = flip == SpriteEffects.FlipHorizontally;
        if (SpriteRoom.GetCollision(x - GetDirection(), y) == Enumeration.TileCollision.Passable)
        {
            _position.X = x * Tile.WIDTH + (isFacingRight ? JUMP_BACK_RIGHT : JUMP_BACK_LEFT);
            return Enumeration.State.jumphangMed;
        }

        _position.X = x * Tile.WIDTH + (isFacingRight ? JUMP_LONG_RIGHT : JUMP_LONG_LEFT);
        return Enumeration.State.jumphangLong;
    }

    private bool isLoosable()
    {
        // Get the player's bounding rectangle and find neighboring tiles.
        Rectangle playerBounds = _position.Bounding;
        Vector2 v2 = SpriteRoom.getCenterTile(playerBounds);

        int x = Convert.ToInt32(Math.Truncate(v2.X));
        int y = Convert.ToInt32(Math.Truncate(v2.Y));

        Enumeration.TileCollision tileCollision = SpriteRoom.GetCollision(x, y - 1);

        if (tileCollision == Enumeration.TileCollision.Platform)
        {
            //CHECK KID IS UNDER THE FLOOR CHECK NEXT TILE
            Tile t = SpriteRoom.GetTile(x, y - 1);
            if (t.Type != Enumeration.TileType.loose)
            {
                return false;
            }

            ((Loose)t).Press();
        }
        return false;
    }

    public void JumpHangMed()
    {
        if (sprite.IsStoppable == false)
        {
            return;
        }

        spriteState.Add(Enumeration.State.jumphangMed);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void JumpHangLong()
    {
        if (sprite.IsStoppable == false)
        {
            return;
        }

        spriteState.Add(Enumeration.State.jumphangLong);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void ClimbUp()
    {
        if (sprite.IsStoppable == false)
        {
            return;
        }

        spriteState.Add(Enumeration.State.climbup);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void ClimbDown()
    {
        if (sprite.IsStoppable == false)
        {
            return;
        }

        bool isDownOfBlock__1 = false;

        if (SpriteRoom.GetType(GetWeightColumn(), GetRow() + 1) == Enumeration.TileType.block)
        {
            isDownOfBlock__1 = true;
        }

        spriteState.Add(Enumeration.State.climbdown, isDownOfBlock__1);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void StandUp()
    {
        StandUp(Enumeration.PriorityState.Normal);
    }
    public void StandUp(Enumeration.PriorityState priority)
    {
        spriteState.Add(Enumeration.State.standup, priority);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand, priority);
    }

    public void Stoop()
    {
        Stoop(Enumeration.PriorityState.Normal);
    }
    public void Stoop(Vector2 offSet)
    {
        Stoop(Enumeration.PriorityState.Normal, offSet);
    }
    public void Stoop(Enumeration.PriorityState priority)
    {
        Stoop(Enumeration.PriorityState.Normal, Vector2.Zero);
    }
    public void Stoop(Enumeration.PriorityState priority, Vector2 offSet)
    {
        if (isClimbableDown() == true)
        {
            ClimbDown();
            return;
        }
        spriteState.Add(Enumeration.State.stoop, priority, null, Enumeration.SequenceReverse.Normal, offSet);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.crouch, priority);
    }

    public void Stand()
    {
        Stand(Enumeration.PriorityState.Normal, null);
    }

    public void Stand(Enumeration.PriorityState priority)
    {
        Stand(priority, null);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand, priority);
    }

    public void Stand(Enumeration.PriorityState priority, System.Nullable<bool> stoppable)
    {
        if (priority == Enumeration.PriorityState.Normal & sprite.IsStoppable == stoppable)
        {
            return;
        }

        switch (spriteState.Previous().state)
        {
            case Enumeration.State.freefall:
                Crouch(Enumeration.PriorityState.Force);

                return;
            case Enumeration.State.crouch:
                StandUp();
                return;
            case Enumeration.State.startrun:
                RunStop();

                return;
            case Enumeration.State.stand:
                return;
            default:

                break;
        }

        spriteState.Add(Enumeration.State.stand, priority);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand, Enumeration.PriorityState.Normal);
    }

    public void StandJump()
    {
        StandJump(Enumeration.PriorityState.Normal);
    }
    public void StandJump(Enumeration.PriorityState priority)
    {
        if (HasFloor() == false)
        {
            return;
        }

        spriteState.Add(Enumeration.State.standjump, priority);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void StepFall()
    {
        StepFall(Enumeration.PriorityState.Normal);
    }
    public void StepFall(Enumeration.PriorityState priority)
    {
        Vector2 offSet = Vector2.Zero;
        StepFall(priority, offSet);
    }
    public void StepFall(Enumeration.PriorityState priority, Vector2 offSet)
    {
        PositionFall = Position.Value;
        spriteState.Add(Enumeration.State.stepfall, priority, offSet);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.freefall, priority);
    }

    public void HighJump()
    {
        switch (isClimbable())
        {
            case Enumeration.State.jumphangMed:
                JumpHangMed();
                return;
            case Enumeration.State.jumphangLong:
                JumpHangLong();
                return;
        }

        spriteState.Add(Enumeration.State.highjump);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void ClimbFail()
    {
        spriteState.Add(Enumeration.State.climbfail);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void HangDrop()
    {
        spriteState.Add(Enumeration.State.hangdrop);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void RunTurn()
    {
        if (flip != SpriteEffects.FlipHorizontally)
        {
            flip = SpriteEffects.None;
        }
        else
        {
            flip = SpriteEffects.FlipHorizontally;
        }

        spriteState.Add(Enumeration.State.runturn);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void Hang()
    {
        //chek what kind of hang or hangstraight
        if (spriteState.Value().state == Enumeration.State.hang | spriteState.Value().state == Enumeration.State.hangstraight)
        {
            return;
        }

        if (IsFrontOfBlock(true) == true)
        {
            spriteState.Add(Enumeration.State.hangstraight);
        }
        else
        {
            spriteState.Add(Enumeration.State.hang);
        }

        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void Bump(Enumeration.PriorityState priority)
    {
        Bump(priority, Enumeration.SequenceReverse.Normal);
    }

    public void Bump(Enumeration.PriorityState priority, Enumeration.SequenceReverse reverse)
    {
        spriteState.Add(Enumeration.State.bump, priority, false, reverse);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        spriteState.Add(Enumeration.State.stand, Enumeration.PriorityState.Normal);
    }

    public void RJumpFall(Enumeration.PriorityState priority)
    {
        RJumpFall(priority, Enumeration.SequenceReverse.Normal);
    }

    public void RJumpFall(Enumeration.PriorityState priority, Enumeration.SequenceReverse reverse)
    {
        spriteState.Add(Enumeration.State.rjumpfall, priority, false, reverse);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void RunJump()
    {
        if (HasFloor() == false)
        {
            return;
        }

        spriteState.Add(Enumeration.State.runjump);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void PickupSword()
    {
        spriteState.Add(Enumeration.State.pickupsword);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
        Sword = true;
        SequenceContent.PlaySound("SWORD MOVING");
    }

    public void DrinkPotion()
    {
        spriteState.Add(Enumeration.State.drinkpotion);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }

    public void DrinkPotionBig()
    {
        spriteState.Add(Enumeration.State.drinkpotionbig);
        sprite.PlayAnimation(spriteSequence, spriteState.Value());
    }
}
}
