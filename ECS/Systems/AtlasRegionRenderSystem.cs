using Arch.Core;
using EkosyzEng.Core.ECS.Components;
using EkosyzEng.Core.Systems;
using EkosyzEng.Core.Transformation.ECS.Components;
using EkosyzEng.Render.ECS.Components;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EkosyzEng.Render.ECS.Systems;

public class AtlasRegionRenderSystem(World world, SpriteBatch spriteBatch, IReadOnlyList<TextureAtlas> textureAtlases) : BaseSystem
{
    private readonly QueryDescription queryDescription = new QueryDescription()
        .WithAll<AtlasRegion, Transform2D>()
        .WithNone<Deactivated, RenderDeactivated>();

    public World World { get; } = world ?? throw new ArgumentNullException(nameof(world));
    public SpriteBatch SpriteBatch { get; } = spriteBatch ?? throw new ArgumentNullException(nameof(spriteBatch));
    public IReadOnlyList<TextureAtlas> TextureAtlases { get; } = textureAtlases ?? throw new ArgumentNullException(nameof(textureAtlases));

    public override void Update()
    {
        Query query = World.Query(in queryDescription);

        foreach (ref Chunk chunk in query.GetChunkIterator())
        {
            var components = chunk.GetFirst<AtlasRegion, Transform2D>();
            foreach (int entity in chunk)
            {
                ref AtlasRegion textureAtlasRegion = ref Unsafe.Add(ref components.t0, entity);
                ref Transform2D transform = ref Unsafe.Add(ref components.t1, entity);
                
                SpriteBatch.Draw(
                    TextureAtlases[textureAtlasRegion.AtlasIndex].Texture,
                    transform.Position,
                    TextureAtlases[textureAtlasRegion.AtlasIndex][textureAtlasRegion.RegionIndex],
                    textureAtlasRegion.Color,
                    transform.Rotation,
                    textureAtlasRegion.Origin,
                    transform.Scale,
                    textureAtlasRegion.SpriteEffects,
                    textureAtlasRegion.LayerDepth);
            }
        }
    }
}
