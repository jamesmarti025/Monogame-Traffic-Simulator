using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TrafficSimulator;

public class Car
{
    public Vector2 position{get; private set;}
    public Vector2 velocity{get; private set;}
    public Point size{get; private set;}
    public Color tint{get; private set;}

    public Car(Vector2 p, Vector2 v, Point s, Color t)
    {
        this.position = p;
        this.velocity = v;
        this.size = s;
        this.tint = t;
    }

    public void Update(GameTime gt, float speedScale=1f)
    {
        float dt = (float)gt.ElapsedGameTime.TotalSeconds;
        position += velocity*dt*speedScale;
    }

    public bool IsOffScreen(int screenWidth, int screenHeight, int margin=512)
    {
        if(position.X < -size.X-margin){return true;}       
        if(position.X > screenWidth+margin){return true;}
        if(position.X < -size.Y-margin){return true;}
        if(position.X > screenHeight+margin){return true;}

        return false;
    }

    public Rectangle Bounds => new(
        (int)position.X,
        (int)position.Y,
        size.X,
        size.Y
    );

    public void Draw(SpriteBatch sb, Texture2D text)
    {
        sb.Draw(text, Bounds, tint);
    }

    public Vector2 ForwardDirection
    {
        get
        {
            if(velocity==Vector2.Zero)
                return Vector2.Zero;
            var dir = velocity;
            dir.Normalize();
            return dir;
        }
    }

    public Vector2 GetSensorOrigin(float forwardEpsilon = 1f)
    {
        Vector2 center = new(position.X+size.X*0.5f, position.Y+size.Y*0.5f);
        Vector2 dir = ForwardDirection;
        if(dir==Vector2.Zero)
            return center;
        
        float halfExtent = MathF.Abs(dir.X)>MathF.Abs(dir.Y)
            ? size.X*0.5f
            : size.Y*0.5f;

        return center+dir*(halfExtent+forwardEpsilon);
    }
}