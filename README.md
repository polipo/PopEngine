# Pop-Engine

A MonoGame engine for 2D platform games like Prince of Persia or Pitfall, written in C#.
Original idea and code by Andrea Falappi, alias Polipo.

## Projects

| Folder | Content |
|---|---|
| `Engine` | The engine: window, screens, input, animations, rooms, levels and platform physics |
| `PrinceGame` | Prince of Persia, with movements driven by the animation frames |
| `PitfallII` | Pitfall II, with movements driven by the physics of the engine |

## Features

- Levels, rooms and animation sequences written in XML
- Standard PNG and WAV files, without the MonoGame content pipeline
- Animation commands: `Goto`, `If` / `Else`, `Flip`, `Delete`
- Physics for walking, jumping, falling and climbing ladders
- Scrolling backgrounds and a camera that follows the hero
- Keyboard and gamepad, with keys that can be changed in XML
- Full screen and debug panel

## Requirements

- Windows
- .NET 10 SDK
- A graphics card with OpenGL support
- Visual Studio 2026 or higher, optional

MonoGame 3.8.6.1 (DesktopGL) is restored by NuGet.

## Build and run

```
dotnet build PopEngine.sln
```

Start each game from its own folder:

```
cd PrinceGame
dotnet run
```

```
cd PitfallII
dotnet run
```

## Tests

The projects in `Tests` check the engine and each game. Prince opens its window for a few seconds.

```
dotnet test PopEngine.sln
```

## Controls

| Action | Prince | Pitfall II |
|---|---|---|
| Move | Arrows or WASD | Arrows |
| Jump | Up | Space |
| Climb | Up / Down | Up / Down |
| Careful step, grab, pick up, strike | Shift | - |
| Restart after death | Space | - |
| Debug panel | F1 | F1 |
| Full screen | F11 | F11 |
| Exit | Esc | Esc |

Gamepads are supported too.

## Configuration

| File | Content |
|---|---|
| `PrinceGame/Content/GAME.xml` | Keys and gamepad buttons of Prince |
| `PrinceGame/App.config` | Resource folders, animation speed, starting energy, debug mode |
| `PitfallII/Content/GAME.xml` | Window, rules, keys, physics, tiles, objects and enemies of Pitfall II |

In each game, `Content/Levels` holds the levels and `Content/Rooms` the rooms.
The animations are in `Content/Sequences`.

## License

Licensed under the GNU General Public License, version 2. See [LICENSE.txt](LICENSE.txt).

As a special exception, the copyright holders of Pop-Engine give you permission to link or combine
this program with the MonoGame libraries, released under the Microsoft Public License (MS-PL), and to
distribute the result. The GNU General Public License, version 2, still applies to all the code of
Pop-Engine. If you modify this program, you may keep this exception in your version or remove it.
