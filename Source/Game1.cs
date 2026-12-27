using System;
using System.Collections.Generic;
//using System.Data;
//using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
//using MonoGame.Framework.Devices.Sensors;

namespace TrafficSimulator;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _carTexture;
    private Texture2D _pixel;

    private enum RoadAxis
    {
        Horizontal,
        Vertical
    }

    private readonly List<Car> _cars = new();
    private readonly List<Road> _roads = new();
    private readonly List<Road> _centerLines = new();
    private readonly Random _rng = new();
    private double _spawnTimer;
    private const double SpawnIntervalSeconds = 0.75;
    private const int RoadThickness = 75;
    private const int LineThickness = 5;
    //private const int NumberOfRoads = 4;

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

        SpawnRoads();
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
            
            var axis = _rng.Next(2)==0 ? RoadAxis.Horizontal : RoadAxis.Vertical;
            SpawnCar(axis);
        }

        for(int i=_cars.Count-1; i>=0; i--)
        {
            Car car = _cars[i];
            float? distanceAhead = GetDistanceToCarAhead(car, _cars, maxRange:180f);
            // Slows down if another car is within 60 pix ahead
            float speedScale = (distanceAhead is not null && distanceAhead.Value<60f)
                ? 0.25f
                : 1f;

            car.Update(gameTime, speedScale);
            if(_cars[i].IsOffScreen(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height))
                _cars.RemoveAt(i);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        int width = GraphicsDevice.Viewport.Width;
        int height = GraphicsDevice.Viewport.Height;

        int roadMiddleY = GraphicsDevice.Viewport.Height/2 - RoadThickness/2;
        int roadMiddleX = GraphicsDevice.Viewport.Width/2 - RoadThickness/2;

        int lineMiddleY = GraphicsDevice.Viewport.Height/2 - LineThickness/2;
        int lineMiddleX = GraphicsDevice.Viewport.Width/2 - LineThickness/2;


        // TODO: Add your drawing code here
        _spriteBatch.Begin();

        foreach(var r in _roads){r.Draw(_spriteBatch, _pixel);}
        foreach(var l in _centerLines){l.Draw(_spriteBatch, _pixel);}
        foreach(var c in _cars){c.Draw(_spriteBatch, _carTexture);}

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void SpawnRoads()
    {
        _roads.Clear();
        _centerLines.Clear();

        int width = GraphicsDevice.Viewport.Width;
        int height = GraphicsDevice.Viewport.Height;

        int roadMiddleX = width/2 - RoadThickness/2;
        int roadMiddleY = height/2 - RoadThickness/2;

        int lineMiddleX = width/2 - LineThickness/2;
        int lineMiddleY = height/2 - LineThickness/2;

        // Road objects
        _roads.Add(new Road(new Vector2(-2, roadMiddleY), new Point(width + 15, RoadThickness), Color.DarkGray));
        _roads.Add(new Road(new Vector2(roadMiddleX, 0), new Point(RoadThickness, height + 15), Color.DarkGray));

        // Center Lines (reusing Road)
        _centerLines.Add(new Road(new Vector2(-2, lineMiddleY), new Point(width + 15, LineThickness), Color.Orange));
        _centerLines.Add(new Road(new Vector2(lineMiddleX, 0), new Point(LineThickness, height + 15), Color.Orange));
    }

    private void SpawnCar(RoadAxis axis)
    {
        int screenWidth = GraphicsDevice.Viewport.Width;
        int screenHeight = GraphicsDevice.Viewport.Height;

        float roadCenterX = screenWidth*0.5f;
        float roadCenterY = screenHeight*0.5f;

        if(axis==RoadAxis.Horizontal)
        {
            bool goingRight = _rng.Next(2)==0;
            var size = new Point (28, 14);
            float speed = _rng.Next(120, 240);

            float laneY = GetLaneTopLeft(
                roadCenterY, RoadThickness, LineThickness,
                size.Y, positiveSide: goingRight
            );

            Vector2 startPos = goingRight
                ? new Vector2(-size.X, laneY)
                : new Vector2(screenWidth, laneY);
            
            Vector2 velocity = new Vector2(goingRight ? speed : -speed, 0f);
            Color tint = goingRight ? Color.IndianRed : Color.Gold;

            _cars.Add(new Car(startPos, velocity, size, tint));
        }
        else if (axis==RoadAxis.Vertical)
        {
            bool goingUp = _rng.Next(2)==0;
            var size = new Point(14, 28);
            float speed = _rng.Next(120, 240);

            float laneX = GetLaneTopLeft(
                roadCenterX, RoadThickness, LineThickness,
                size.X, positiveSide: goingUp
            );

            Vector2 startPos = goingUp
                ? new Vector2(laneX, screenHeight)
                : new Vector2(laneX, -size.Y);

            Vector2 velocity = new Vector2(0f, goingUp ? -speed : speed);
            Color tint = goingUp ? Color.RoyalBlue : Color.LawnGreen;

            _cars.Add(new Car(startPos, velocity, size, tint));
        }
        else{throw new ArgumentOutOfRangeException(nameof(axis), axis, "Given Axis not supported.");}
    }

    private static float GetLaneTopLeft(
        float roadCenter, float roadThickness, float lineThickness,
        float carThickness, bool positiveSide
    )
    {
        float halfRoad = roadThickness*0.5f;
        float halfLine = lineThickness*0.5f;
        float laneCenterOffset = (halfRoad+halfLine)*0.5f;

        float laneCenter = positiveSide
            ? roadCenter+laneCenterOffset
            : roadCenter-laneCenterOffset;

        return laneCenter-carThickness*0.5f;
    }

    private static float? GetDistanceToCarAhead(Car car, List<Car> allCars, float maxRange = 180f)
    {
        Vector2 origin = car.GetSensorOrigin();
        Vector2 direction = car.ForwardDirection;
        if (direction == Vector2.Zero)
            return null;

        float? closest = null;

        foreach(var other in allCars)
        {
            if(ReferenceEquals(other, car))
                continue;

            if(Ray2D.TryRaycastAabb(origin, direction, other.Bounds, maxRange, out float hitDistance))
            {
                if(closest is null || hitDistance < closest.Value)
                    closest = hitDistance;
            }
        }

        return closest;
    }
}
