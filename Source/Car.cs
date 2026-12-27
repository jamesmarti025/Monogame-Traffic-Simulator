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

    public void Update(GameTime gt)
    {
        float dt = (float)gt.ElapsedGameTime.TotalSeconds;
        position += velocity*dt;
    }

    public bool IsOffScreen(int screenWidth, int screenHeight, int margin=512)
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
}