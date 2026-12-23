using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Framework.Devices.Sensors;

namespace TrafficSimulator;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _carTexture;
    private Texture2D _pixel;

    private readonly List<Car> _cars = new();
    private readonly Random _rng = new();
    private double _spawnTimer;
    private const double SpawnIntervalSeconds = 2;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _carTexture = Content.Load<Texture2D>("square");
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] {Color.White});
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        // TODO: Add your update logic here
        _spawnTimer += gameTime.ElapsedGameTime.TotalSeconds;
        if(_spawnTimer >= SpawnIntervalSeconds)
        {
            _spawnTimer = 0;
            SpawnHorizontalCar();
        }

        for(int i=_cars.Count-1; i>=0; i--)
        {
            _cars[i].Update(gameTime);
            if(_cars[i].IsOffScreen(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height))
            {
                _cars.RemoveAt(i);
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        int width = GraphicsDevice.Viewport.Width;
        int height = GraphicsDevice.Viewport.Height;

        int roadThickness = 75;
        int roadMiddleY = GraphicsDevice.Viewport.Height/2 - roadThickness/2;
        int roadMiddleX = GraphicsDevice.Viewport.Width/2 - roadThickness/2;

        int lineThickness = 5;
        int lineMiddleY = GraphicsDevice.Viewport.Height/2 - lineThickness/2;
        int lineMiddleX = GraphicsDevice.Viewport.Width/2 - lineThickness/2;


        // TODO: Add your drawing code here
        _spriteBatch.Begin();

        // horizontal road
        _spriteBatch.Draw(
            _pixel,
            new Rectangle(-2, roadMiddleY, width+15, roadThickness),
            Color.DarkGray
        );

        // vertical road
        _spriteBatch.Draw(
            _pixel,
            new Rectangle(roadMiddleX, 0, roadThickness, height+15),
            Color.DarkGray
        );

        // horiztonal line
        _spriteBatch.Draw(
            _pixel,
            new Rectangle(-2, lineMiddleY, width+15, lineThickness),
            Color.Orange
        );

        // vertical line
        _spriteBatch.Draw(
            _pixel,
            new Rectangle(lineMiddleX, 0, lineThickness, height+15),
            Color.Orange
        );

        foreach(var c in _cars){c.Draw(_spriteBatch, _carTexture);}

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void SpawnHorizontalCar()
    {
        int screenWidth = GraphicsDevice.Viewport.Width;
        int screenHeight = GraphicsDevice.Viewport.Height;

        int roadThickness = 75;
        int roadMiddleY = screenHeight/2 - roadThickness/2;

        // Coin flip
        bool goingRight = _rng.Next(2)==0;
        var size = new Point (28, 14);
        float speed = _rng.Next(120, 240);

        // Offsets slightly so the Car sits in a lane
        // If goingRight is true, evals to the first expression, goes to second if false
        float laneY = goingRight
            ? roadMiddleY+roadThickness*0.55f
            : roadMiddleY+roadThickness*0.20f;

        Vector2 startPos = goingRight
            ? new Vector2(-size.X, laneY)
            : new Vector2(screenWidth, laneY);
        
        Vector2 velocity = new Vector2(goingRight ? speed : -speed, 0f);
        Color tint = goingRight ? Color.IndianRed : Color.Gold;

        _cars.Add(new Car(startPos, velocity, size, tint));
    }
}
