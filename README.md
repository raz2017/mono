# Dungeon Slime

A C# game project built with MonoGame and .NET 10 using the DesktopVK (Vulkan) backend.

## Getting started

Install the .NET 10 SDK and ensure your graphics drivers support Vulkan. From the repository root:

```sh
dotnet build DungeonSlime.sln
dotnet run --project DungeonSlime/DungeonSlime.csproj
```

Press **Escape** or the gamepad **Back** button to exit.

Press **F11**, **Alt+Enter**, or the gamepad **Start** button to toggle fullscreen. Fullscreen uses the display resolution; switching back restores the window size. Move Mario with the left thumbstick, D-pad, arrow keys, or WASD. The character faces the direction of horizontal movement and stays within the screen.

The simple pixel character is defined in `DungeonSlime/MarioSprite.cs` and rendered at 4x scale with crisp pixel edges.

## Project layout

- `DungeonSlime/` — game entry point, update/draw logic, and content assets.
- `MonoGameLibrary/` — shared `Core` class for window, graphics, content, and sprite rendering setup.
- `DungeonSlime/Content/Content.mgcb` — MonoGame content pipeline configuration.
