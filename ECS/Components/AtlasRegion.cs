using EkosyzEng.Core.Layout;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EkosyzEng.Render.ECS.Components;

public struct AtlasRegion(int atlasIndex = 0, int regionIndex = 0, Vector2 origin = default)
{
    public int AtlasIndex = atlasIndex;
    public int RegionIndex = regionIndex;
    public Vector2 Origin = origin;
    public Color Color = Color.White;
    public SpriteEffects SpriteEffects;
    public float LayerDepth;

    public AtlasRegion(int atlasIndex, int regionIndex, Vector2 origin, Color color, SpriteEffects spriteEffects = SpriteEffects.None, float layerDepth = 0f) : this(atlasIndex, regionIndex, origin)
    {
        Color = color;
        SpriteEffects = spriteEffects;
        LayerDepth = layerDepth;
    }

    public static AtlasRegion FromAtlas(TextureAtlas textureAtlas, int atlasIndex, int regionIndex, Anchor anchor = Anchor.TopLeft)
    {
        return new AtlasRegion(atlasIndex, regionIndex, textureAtlas[regionIndex].Size.GetAnchorPosition(anchor));
    }

    public static AtlasRegion FromAtlas(TextureAtlas textureAtlas, int atlasIndex, int regionIndex, Anchor anchor, Color color, SpriteEffects spriteEffects = SpriteEffects.None, float layerDepth = 0f)
    {
        return new AtlasRegion(atlasIndex, regionIndex, textureAtlas[regionIndex].Size.GetAnchorPosition(anchor), color, spriteEffects, layerDepth);
    }
}