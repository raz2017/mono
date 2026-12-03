using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace DungeonSlime;

internal sealed class Player
{
    private const float CharacterSpeed = 300f;
    private const float Gravity = 1800f;
    private const float JumpSpeed = 700f;
    private float _verticalSpeed;
    private bool _grounded = true;
    private bool _wasJumpPressed;

    public Vector2 Position;
    public Vector2 Size { get; }
    public bool FacingLeft { get; private set; }
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, (int)Size.X, (int)Size.Y);

    public Player(Vector2 position, Vector2 size)
    {
        Position = position;
        Size = size;
    }

    public void Update(float movement, bool jumpPressed, float elapsedSeconds, int viewportWidth, IReadOnlyCollection<Point> woodBlocks)
    {
        // Limit a long frame so the character cannot skip through a platform.
        float dt = System.Math.Min(elapsedSeconds, 0.05f);
        if (movement != 0f)
            FacingLeft = movement < 0f;
        if (jumpPressed && !_wasJumpPressed && _grounded)
        {
            _verticalSpeed = -JumpSpeed;
            _grounded = false;
        }
        _wasJumpPressed = jumpPressed;

        float oldX = Position.X;
        float nextX = MathHelper.Clamp(oldX + movement * CharacterSpeed * dt, 0f,
            System.Math.Max(0f, viewportWidth - Size.X));
        foreach (Point tile in woodBlocks)
        {
            float left = tile.X * World.TileSize;
            float top = tile.Y * World.TileSize;
            if (Position.Y + Size.Y <= top || Position.Y >= top + World.TileSize)
                continue;
            if (movement > 0 && oldX + Size.X <= left && nextX + Size.X > left)
                nextX = System.Math.Min(nextX, left - Size.X);
            if (movement < 0 && oldX >= left + World.TileSize && nextX < left + World.TileSize)
                nextX = System.Math.Max(nextX, left + World.TileSize);
        }
        Position.X = nextX;

        _verticalSpeed += Gravity * dt;
        float oldY = Position.Y;
        float nextY = oldY + _verticalSpeed * dt;
        _grounded = false;
        if (nextY + Size.Y >= World.FloorY)
        {
            nextY = World.FloorY - Size.Y;
            _verticalSpeed = 0f;
            _grounded = true;
        }
        foreach (Point tile in woodBlocks)
        {
            float left = tile.X * World.TileSize;
            float top = tile.Y * World.TileSize;
            if (Position.X + Size.X <= left || Position.X >= left + World.TileSize)
                continue;
            if (_verticalSpeed >= 0f && oldY + Size.Y <= top && nextY + Size.Y >= top)
            {
                nextY = top - Size.Y;
                _grounded = true;
            }
            else if (_verticalSpeed < 0f && oldY >= top + World.TileSize && nextY <= top + World.TileSize)
                nextY = System.Math.Max(nextY, top + World.TileSize);
        }
        if (_grounded || (_verticalSpeed < 0f && nextY > oldY + _verticalSpeed * dt))
            _verticalSpeed = 0f;
        Position.Y = nextY;
    }
}
