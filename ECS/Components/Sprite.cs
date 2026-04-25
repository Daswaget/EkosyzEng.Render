using EkosyzEng.Core.Layout;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EkosyzEng.Render.ECS.Components;

public struct Sprite(int textureIndex = 0, Rectangle? sourceRectangle = null, Vector2 origin = default)
{
    public int TextureIndex = textureIndex;
    public Rectangle? SourceRectangle = sourceRectangle;
    public Vector2 Origin = origin;
    public Color Color = Color.White;
    public SpriteEffects SpriteEffects;
    public float LayerDepth;

    public Sprite(int textureIndex, Rectangle? sourceRectangle, Vector2 origin, Color color, SpriteEffects spriteEffects = SpriteEffects.None, float layerDepth = 0f) : this(textureIndex, sourceRectangle, origin)
    {
        Color = color;
        SpriteEffects = spriteEffects;
        LayerDepth = layerDepth;
    }

    public static Sprite FromTexture(Texture2D texture, int textureIndex, Rectangle? sourceRectangle = null, Anchor anchor = Anchor.TopLeft)
    {
        return new Sprite(textureIndex, sourceRectangle, texture.Bounds.Size.GetAnchorPosition(anchor));
    }

    public static Sprite FromTexture(Texture2D texture, int textureIndex, Rectangle? sourceRectangle, Anchor anchor, Color color, SpriteEffects spriteEffects = SpriteEffects.None, float layerDepth = 0f)
    {
        return new Sprite(textureIndex, sourceRectangle, texture.Bounds.Size.GetAnchorPosition(anchor), color, spriteEffects, layerDepth);
    }
}