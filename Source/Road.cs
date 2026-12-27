using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TrafficSimulator;

public class Road
{
    public Vector2 position{get; private set;}
    public Point size{get; private set;}
    public Color color{get; private set;}

    public Road()
    {
        this.position = new Vector2(0, 0);
        this.size = new Point(0, 0);
        this.color = Color.White*1.0f;
    }

    public Road(Vector2 p, Point s, Color c)
    {
        this.position = p;
        this.size = s;
        this.color = c;
    }

    public Rectangle RoadBounds => new(
        (int)position.X,
        (int)position.Y,
        size.X,
        size.Y
    );

    public void Draw(SpriteBatch sb, Texture2D text)
    {
        sb.Draw(text, RoadBounds, color);
    }
}