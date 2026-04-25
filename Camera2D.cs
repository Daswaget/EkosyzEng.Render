using Microsoft.Xna.Framework;

namespace EkosyzEng.Render;

public class Camera2D
{
    public Vector2 Position { get; set; }
    public Vector2 Zoom { get; set; }
    public float Rotation { get; set; }

    public Camera2D()
    {
        Zoom = Vector2.One;
    }

    public Camera2D(Vector2 position, Vector2 zoom, float rotation = 0f)
    {
        Position = position;
        Zoom = zoom;
        Rotation = rotation;
    }

    public virtual Matrix GetViewMatrix()
    {
        return
            Matrix.CreateTranslation(-Position.X, -Position.Y, 0f) *
            Matrix.CreateRotationZ(Rotation) *
            Matrix.CreateScale(Zoom.X, Zoom.Y, 1f);
    }
}
