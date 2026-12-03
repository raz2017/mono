using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;

namespace DungeonSlime;

public class Game1 : Core
{
    private const float CharacterSpeed = 300f;
    private const float CharacterScale = 4f;

    private Texture2D _character;
    private Vector2 _characterPosition;
    private bool _facingLeft;
    private bool _wasFullScreenTogglePressed;

    private Vector2 CharacterSize => new Vector2(_character.Width, _character.Height) * CharacterScale;

    public Game1() : base("Dungeon Slime", 1280, 720, false)
    {
    }

    protected override void LoadContent()
    {
        _character = MarioSprite.Create(Graphics.GraphicsDevice);
        Viewport viewport = Graphics.GraphicsDevice.Viewport;
        _characterPosition = (new Vector2(viewport.Width, viewport.Height) - CharacterSize) / 2f;
        base.LoadContent();
    }

    protected override void UnloadContent()
    {
        _character.Dispose();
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
        MoveCharacter(ReadMovement(keyboard, gamePad), (float)gameTime.ElapsedGameTime.TotalSeconds);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        SpriteEffects effects = _facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        SpriteBatch.Draw(_character, _characterPosition, null, Color.White,
            0f, Vector2.Zero, CharacterScale, effects, 0f);
        SpriteBatch.End();

        base.Draw(gameTime);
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

    private static Vector2 ReadMovement(KeyboardState keyboard, GamePadState gamePad)
    {
        Vector2 movement = gamePad.ThumbSticks.Left;
        // Thumbstick Y points up; screen Y points down.
        movement.Y = -movement.Y;

        if (gamePad.DPad.Left == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A))
            movement.X -= 1f;
        if (gamePad.DPad.Right == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D))
            movement.X += 1f;
        if (gamePad.DPad.Up == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W))
            movement.Y -= 1f;
        if (gamePad.DPad.Down == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S))
            movement.Y += 1f;

        if (movement.LengthSquared() > 1f)
            movement.Normalize();

        return movement;
    }

    private void MoveCharacter(Vector2 movement, float elapsedSeconds)
    {
        if (movement.X != 0f)
            _facingLeft = movement.X < 0f;

        _characterPosition += movement * CharacterSpeed * elapsedSeconds;

        Viewport viewport = GraphicsDevice.Viewport;
        Vector2 maxPosition = Vector2.Max(Vector2.Zero,
            new Vector2(viewport.Width, viewport.Height) - CharacterSize);
        _characterPosition = Vector2.Clamp(_characterPosition, Vector2.Zero, maxPosition);
    }
}
