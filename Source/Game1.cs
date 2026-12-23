using System;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TrafficSimulator;

public class Car
{
    private Vector2 position;
    private Vector2 velocity;
    private Point size;
    private Color tint;

    public Car(Vector2 p, Vector2 v, Point s, Color t)
    {
        this.position = p;
        this.velocity = v;
        this.size = s;
        this.tint = t;
    }

    public void Update(GameTime gt)
    {
        float dt = (float)gt.ElapsedGameTime.TotalSeconds;
        position += velocity*dt;
    }

    public bool IsOffScreen(int screenWidth, int screenHeight, int margin = 64)
    {
        if(position.X < -size.X-margin){return true;}       
        if(position.X > screenWidth+margin){return true;}
        if(position.X < -size.Y-margin){return true;}
        if(position.X > screenHeight+margin){return true;}

        return false;
    }

    public void Draw(SpriteBatch sb, Texture2D text)
    {
        var dest = new Rectangle(
            (int)position.X,
            (int)position.Y,
            size.X,
            size.Y
        );

        sb.Draw(text, dest, tint);
    }

    public Vector2 getPosition(){return position;}
    public Vector2 getVelocity(){return velocity;}
    public Point getSize(){return size;}
    public Color getTint(){return tint;}

    public void setPosition(int x, int y)
    {
        position.X = x;
        position.Y = y;
    }

    public void setVelocity(int x, int y)
    {
        velocity.X = x;
        velocity.Y = y;
    }

    public void setSize(int x, int y)
    {
        size.X = x;
        size.Y = y;
    }

    public void setTint(Color c){tint = c;}
}

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _carTexture;
    private Texture2D _pixel;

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

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
