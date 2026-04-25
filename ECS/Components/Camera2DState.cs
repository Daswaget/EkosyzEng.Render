using Microsoft.Xna.Framework;

namespace EkosyzEng.Render.ECS.Components;

public struct Camera2DState(int index = 0, Vector2 position = default)
{
    public int Index = index;
    public Vector2 Position = position;
    public Vector2 Zoom = Vector2.One;
    public float Rotation;

    public Camera2DState(int index, Vector2 position, Vector2 zoom, float rotation = 0f) : this(index, position)
    {
        Zoom = zoom;
        Rotation = rotation;
    }
}

