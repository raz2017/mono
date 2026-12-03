using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DungeonSlime;

internal static class MarioSprite
{
    // Each character is one pixel; dots remain transparent.
    private static readonly string[] Pixels =
    {
        ".....RRRRRR.....",
        "....RRRRRRRR....",
        "....RRWRWRRRRR..",
        "....RRWWWRRRRRR.",
        "....HHHSSKS.....",
        "...HSHSSSKSS....",
        "...HSHHSSSSSS...",
        "...HHSSSSHHHH...",
        "....SSSSHHHHH...",
        ".....SSSSSS.....",
        "....RRBRRBRR....",
        "...RRRBRRBRRR...",
        "..RRRRBBBBRRRR..",
        ".WWWRBYBBYBRWWW.",
        ".WWWBBBBBBBBWWW.",
        "..WWBBBBBBBBWW..",
        "....BBBBBBBB....",
        "....BBBBBBBB....",
        "....BBB..BBB....",
        "....BBB..BBB....",
        "...HHHH..HHHH...",
        "..HHHHH..HHHHH.."
    };

    public static Texture2D Create(GraphicsDevice graphicsDevice)
    {
        int width = Pixels[0].Length;
        Color[] colors = new Color[width * Pixels.Length];

        for (int y = 0; y < Pixels.Length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                colors[y * width + x] = Pixels[y][x] switch
                {
                    'R' => new Color(220, 40, 35),
                    'B' => new Color(35, 85, 195),
                    'S' => new Color(255, 190, 135),
                    'H' => new Color(95, 48, 25),
                    'K' => new Color(25, 25, 35),
                    'W' => new Color(255, 250, 235),
                    'Y' => new Color(255, 215, 50),
                    _ => Color.Transparent
                };
            }
        }

        Texture2D texture = new Texture2D(graphicsDevice, width, Pixels.Length);
        texture.SetData(colors);
        return texture;
    }
}
