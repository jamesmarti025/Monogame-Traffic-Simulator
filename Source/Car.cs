using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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

    public Vector2 GetPosition(){return position;}
    public Vector2 GetVelocity(){return velocity;}
    public Point GetSize(){return size;}
    public Color GetTint(){return tint;}

    public void SetPosition(int x, int y)
    {
        position.X = x;
        position.Y = y;
    }

    public void SetVelocity(int x, int y)
    {
        velocity.X = x;
        velocity.Y = y;
    }

    public void SetSize(int x, int y)
    {
        size.X = x;
        size.Y = y;
    }

    public void SetTint(Color c){tint = c;}
}