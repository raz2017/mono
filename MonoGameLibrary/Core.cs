using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary;

public class Core : Game
{
    internal static Core s_instance;
    private int _windowedWidth;
    private int _windowedHeight;

    public static Core Instance => s_instance;
    public static GraphicsDeviceManager Graphics { get; private set; }
    public static new GraphicsDevice GraphicsDevice { get; private set; }
    public static SpriteBatch SpriteBatch { get; private set; }
    public static new ContentManager Content { get; private set; }

    public Core(string title, int width, int height, bool fullScreen)
    {
        if (s_instance != null)
        {
            throw new InvalidOperationException("Only a single Core instance can be created");
        }

        s_instance = this;
        _windowedWidth = width;
        _windowedHeight = height;
        Graphics = new GraphicsDeviceManager(this);
        DisplayMode displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        Graphics.PreferredBackBufferWidth = fullScreen ? displayMode.Width : width;
        Graphics.PreferredBackBufferHeight = fullScreen ? displayMode.Height : height;
        Graphics.HardwareModeSwitch = false;
        Graphics.IsFullScreen = fullScreen;
        Graphics.ApplyChanges();

        Window.Title = title;
        Content = base.Content;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    public void ToggleFullScreen()
    {
        if (Graphics.IsFullScreen)
        {
            Graphics.PreferredBackBufferWidth = _windowedWidth;
            Graphics.PreferredBackBufferHeight = _windowedHeight;
        }
        else
        {
            _windowedWidth = Graphics.PreferredBackBufferWidth;
            _windowedHeight = Graphics.PreferredBackBufferHeight;
            DisplayMode displayMode = GraphicsDevice.Adapter.CurrentDisplayMode;
            Graphics.PreferredBackBufferWidth = displayMode.Width;
            Graphics.PreferredBackBufferHeight = displayMode.Height;
        }

        Graphics.IsFullScreen = !Graphics.IsFullScreen;
        Graphics.ApplyChanges();
    }

    protected override void Initialize()
    {
        GraphicsDevice = base.GraphicsDevice;
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        base.Initialize();
    }
}
