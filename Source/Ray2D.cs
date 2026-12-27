using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TrafficSimulator;

public static class Ray2D
{
    public static bool TryRaycastAabb(
        Vector2 origin, Vector2 direction, Rectangle box,
        float maxRange, out float distance)
    {
        distance = 0f;
        if(direction==Vector2.Zero || maxRange<=0f)
            return false;

        // Normalizes just in case a caller passes an unnormalized direction
        direction.Normalize();

        float tMin = 0f;
        float tMax = maxRange;

        if(!UpdateSlab(origin.X, direction.X, box.Left, box.Right, ref tMin, ref tMax))
            return false;
        if(!UpdateSlab(origin.Y, direction.Y, box.Top, box.Bottom, ref tMin, ref tMax))
            return false;

        distance = tMin;
        return true;
    }

    private static bool UpdateSlab(
    float originAxis, float dirAxis, float minBound,
    float maxBound, ref float tMin, ref float tMax)
    {
        const float epsilon = 1e-6f;
        if (MathF.Abs(dirAxis) < epsilon)
        {
            // Ray is parallel to this axis -> only stays inside if already btwn the walls
            return originAxis>=minBound && originAxis<=maxBound;
        }

        float invDir = 1f/dirAxis;
        float t1 = (minBound-originAxis)*invDir;
        float t2 = (maxBound-originAxis)*invDir;

        if(t1>t2)
            (t1, t2)=(t2, t1);
        tMin = MathF.Max(tMin, t1);
        tMax = MathF.Min(tMax, t2);

        return tMin<=tMax;
    }
}