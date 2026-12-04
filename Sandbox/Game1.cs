using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;

namespace Sandbox;

public class Game1 : Core
{
    private const float CharacterScale = 4f;

    private const float InteractionRange = 160f;
    private WorldRenderer _worldRenderer;
    private Player _player;
    private readonly HashSet<Point> _woodBlocks = new();
    private Rectangle _tree;
    private int _treeHits;
    private int _wood;
    private MouseState _previousMouse;
    private Texture2D _character;
    private Effect _treeSway;
    private bool _wasFullScreenTogglePressed;

    private Vector2 CharacterSize => new Vector2(_character.Width, _character.Height) * CharacterScale;

    public Game1() : base("Sandbox", 1280, 720, false)
    {
    }

    protected override void LoadContent()
    {
        _character = MarioSprite.Create(Graphics.GraphicsDevice);
        _treeSway = Content.Load<Effect>("TreeSway");
        _worldRenderer = new WorldRenderer(GraphicsDevice, SpriteBatch);
        _tree = new Rectangle(832, World.FloorY - 160, 96, 160);
        UpdateTitle();
        Viewport viewport = Graphics.GraphicsDevice.Viewport;
        _player = new Player(new Vector2((viewport.Width - CharacterSize.X) / 2f, World.FloorY - CharacterSize.Y), CharacterSize);
        base.LoadContent();
    }

    protected override void UnloadContent()
    {
        _character.Dispose();
        _worldRenderer.Dispose();
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        GamePadState gamePad = GamePad.GetState(PlayerIndex.One, GamePadDeadZone.Circular);
        KeyboardState keyboard = Keyboard.GetState();

        if (gamePad.Buttons.Back == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Escape))
        {
            Exit();
            return;
        }

        HandleFullScreenInput(keyboard, gamePad);
        bool jumpPressed = keyboard.IsKeyDown(Keys.Space) || keyboard.IsKeyDown(Keys.W)
            || keyboard.IsKeyDown(Keys.Up) || gamePad.Buttons.A == ButtonState.Pressed;
        _player.Update(ReadMovement(keyboard, gamePad), jumpPressed,
            (float)gameTime.ElapsedGameTime.TotalSeconds, GraphicsDevice.Viewport.Width, _woodBlocks);
        HandleMouse(Mouse.GetState());

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        SpriteEffects effects = _player.FacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _worldRenderer.DrawWorld(_woodBlocks);
        SpriteBatch.End();

        if (_treeHits < 3)
        {
            _treeSway.Parameters["Time"].SetValue((float)(gameTime.TotalGameTime.TotalSeconds % 1000));
            SpriteBatch.Begin(samplerState: SamplerState.PointClamp, effect: _treeSway);
            _worldRenderer.DrawTree(_tree);
            SpriteBatch.End();
        }

        SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        if (_treeHits < 3)
            _worldRenderer.DrawTreeHits(_tree, _treeHits);
        SpriteBatch.Draw(_character, _player.Position, null, Color.White,
            0f, Vector2.Zero, CharacterScale, effects, 0f);
        _worldRenderer.DrawInventory(_wood);
        SpriteBatch.End();

        base.Draw(gameTime);
    }


    private void HandleMouse(MouseState mouse)
    {
        Point cursor = new Point(mouse.X, mouse.Y);
        Vector2 characterCenter = _player.Position + CharacterSize / 2f;
        bool inRange = Vector2.Distance(characterCenter, cursor.ToVector2()) <= InteractionRange;

        if (inRange && mouse.LeftButton == ButtonState.Pressed
            && _previousMouse.LeftButton == ButtonState.Released
            && _treeHits < 3 && _tree.Contains(cursor))
        {
            _treeHits++;
            if (_treeHits == 3)
                _wood += 10;
            UpdateTitle();
        }

        if (inRange && mouse.LeftButton == ButtonState.Pressed
            && _previousMouse.LeftButton == ButtonState.Released
            && cursor.X >= 0 && cursor.Y >= 0
            && _woodBlocks.Remove(new Point(cursor.X / World.TileSize, cursor.Y / World.TileSize)))
        {
            _wood++;
            UpdateTitle();
        }

        if (inRange && mouse.RightButton == ButtonState.Pressed
            && _previousMouse.RightButton == ButtonState.Released && _wood > 0
            && cursor.X >= 0 && cursor.Y >= 0)
        {
            Point tile = new Point(cursor.X / World.TileSize, cursor.Y / World.TileSize);
            Rectangle block = new Rectangle(tile.X * World.TileSize, tile.Y * World.TileSize, World.TileSize, World.TileSize);
            Rectangle character = _player.Bounds;
            if (block.Bottom <= World.FloorY && !block.Intersects(character) && (_treeHits >= 3 || !block.Intersects(_tree))
                && _woodBlocks.Add(tile))
            {
                _wood--;
                UpdateTitle();
            }
        }
        _previousMouse = mouse;
    }

    private void UpdateTitle()
    {
        Window.Title = $"Sandbox | Wood: {_wood} | Space/A: jump | Left click: chop/remove | Right click: build";
    }

    private void HandleFullScreenInput(KeyboardState keyboard, GamePadState gamePad)
    {
        bool fullScreenTogglePressed = keyboard.IsKeyDown(Keys.F11)
            || (keyboard.IsKeyDown(Keys.Enter)
                && (keyboard.IsKeyDown(Keys.LeftAlt) || keyboard.IsKeyDown(Keys.RightAlt)))
            || gamePad.Buttons.Start == ButtonState.Pressed;

        if (fullScreenTogglePressed && !_wasFullScreenTogglePressed)
            ToggleFullScreen();

        _wasFullScreenTogglePressed = fullScreenTogglePressed;
    }

    private static float ReadMovement(KeyboardState keyboard, GamePadState gamePad)
    {
        float movement = gamePad.ThumbSticks.Left.X;
        if (gamePad.DPad.Left == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A))
            movement -= 1f;
        if (gamePad.DPad.Right == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D))
            movement += 1f;
        return MathHelper.Clamp(movement, -1f, 1f);
    }


}
