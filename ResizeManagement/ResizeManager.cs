using Microsoft.Xna.Framework;
using System;

namespace EkosyzEng.Render.ResizeManagement;

public static class ResizeManager
{
    public static Vector2 GetScale(Vector2 initial, Vector2 required, ResizeModes resizeMode)
    {
        if (initial.X == 0 || initial.Y == 0)
            throw new ArgumentException("Initial size must be non-zero.", nameof(initial));

        float xScale = required.X / initial.X;
        float yScale = required.Y / initial.Y;

        return resizeMode switch
        {
            ResizeModes.None => Vector2.One,
            ResizeModes.Fit => new Vector2(Math.Min(xScale, yScale)),
            ResizeModes.Fill => new Vector2(Math.Max(xScale, yScale)),
            ResizeModes.Stretch => new Vector2(xScale, yScale),
            _ => throw new ArgumentOutOfRangeException(nameof(resizeMode))
        };
    }

    public static Vector2 GetScale(Point initial, Point required, ResizeModes resizeMode) => GetScale(initial.ToVector2(), required.ToVector2(), resizeMode);

    public static Vector2 ApplyResize(Vector2 initial, Vector2 required, ResizeModes resizeMode)
    {
        if (resizeMode == ResizeModes.None) return initial;
        if (resizeMode == ResizeModes.Stretch) return required;

        return GetScale(initial, required, resizeMode) * initial;
    }

    public static Vector2 ApplyResize(Point initial, Point required, ResizeModes resizeMode) => ApplyResize(initial.ToVector2(), required.ToVector2(), resizeMode);
}
