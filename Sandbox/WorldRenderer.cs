using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sandbox;

internal sealed class WorldRenderer : IDisposable
{
    private static readonly string[] Digits = { "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111" };

    private readonly GraphicsDevice _graphicsDevice;
    private readonly SpriteBatch _spriteBatch;
    private readonly Texture2D _pixel;
    private readonly Texture2D _treeTexture;

    public WorldRenderer(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
    {
        _graphicsDevice = graphicsDevice;
        _spriteBatch = spriteBatch;
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _treeTexture = CreateTreeTexture(graphicsDevice);
    }

    public void Dispose()
    {
        _pixel.Dispose();
        _treeTexture.Dispose();
    }

    private static Texture2D CreateTreeTexture(GraphicsDevice graphicsDevice)
    {
        const int width = 112, height = 160, padding = 8;
        Color[] pixels = new Color[width * height];
        void Paint(int x, int y, int w, int h, Color color)
        {
            for (int row = y; row < y + h; row++)
                for (int column = x + padding; column < x + padding + w; column++)
                    pixels[row * width + column] = color;
        }
        Paint(36, 64, 24, 96, new Color(111, 64, 31));
        Paint(40, 80, 8, 64, new Color(154, 96, 44));
        Paint(12, 24, 72, 64, new Color(38, 106, 48));
        Paint(24, 8, 48, 80, new Color(48, 133, 55));
        Paint(8, 40, 80, 32, new Color(48, 133, 55));
        Paint(24, 24, 16, 16, new Color(77, 159, 64));
        Paint(56, 40, 16, 16, new Color(77, 159, 64));
        var texture = new Texture2D(graphicsDevice, width, height);
        texture.SetData(pixels);
        return texture;
    }

    private void Fill(Rectangle rectangle, Color color) => _spriteBatch.Draw(_pixel, rectangle, color);

    public void DrawWorld(IReadOnlyCollection<Point> woodBlocks)
    {
        int width = _graphicsDevice.Viewport.Width;
        int height = _graphicsDevice.Viewport.Height;
        Fill(new Rectangle(0, World.FloorY, width, System.Math.Max(0, height - World.FloorY)), new Color(119, 75, 43));
        Fill(new Rectangle(0, World.FloorY, width, 8), new Color(73, 152, 62));
        foreach (Point tile in woodBlocks)
            DrawWood(new Rectangle(tile.X * World.TileSize, tile.Y * World.TileSize, World.TileSize, World.TileSize));

    }

    public void DrawTree(Rectangle tree) =>
        _spriteBatch.Draw(_treeTexture, new Vector2(tree.X - 8, tree.Y), Color.White);

    public void DrawTreeHits(Rectangle tree, int treeHits)
    {
        for (int i = 0; i < treeHits; i++)
            Fill(new Rectangle(tree.X + 40 + i * 8, tree.Y + 120, 8, 8), new Color(239, 205, 129));
    }

    private void DrawWood(Rectangle block)
    {
        Fill(block, new Color(101, 57, 29));
        Fill(new Rectangle(block.X + 2, block.Y + 2, block.Width - 4, block.Height - 4), new Color(163, 104, 51));
        Fill(new Rectangle(block.X + 4, block.Y + 9, block.Width - 8, 3), new Color(121, 70, 32));
        Fill(new Rectangle(block.X + 4, block.Y + 21, block.Width - 8, 3), new Color(121, 70, 32));
    }

    public void DrawInventory(int wood)
    {
        Fill(new Rectangle(12, 12, 100, 48), new Color(35, 35, 35));
        DrawWood(new Rectangle(20, 20, 32, 32));
        string count = wood.ToString();
        for (int d = 0; d < count.Length; d++)
        {
            string glyph = Digits[count[d] - '0'];
            for (int i = 0; i < glyph.Length; i++)
                if (glyph[i] == '1')
                    Fill(new Rectangle(62 + d * 16 + i % 3 * 4, 26 + i / 3 * 4, 4, 4), Color.White);
        }
    }

}
