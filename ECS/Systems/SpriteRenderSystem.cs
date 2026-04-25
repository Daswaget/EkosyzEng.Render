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

public class SpriteRenderSystem(World world, SpriteBatch spriteBatch, IReadOnlyList<Texture2D> textures) : BaseSystem
{
    private readonly QueryDescription queryDescription = new QueryDescription()
        .WithAll<Sprite, Transform2D>()
        .WithNone<Deactivated, RenderDeactivated>();

    public World World { get; } = world ?? throw new ArgumentNullException(nameof(world));
    public SpriteBatch SpriteBatch { get; } = spriteBatch ?? throw new ArgumentNullException(nameof(spriteBatch));
    public IReadOnlyList<Texture2D> Textures { get; } = textures ?? throw new ArgumentNullException(nameof(textures));

    public override void Update()
    {
        Query query = World.Query(in queryDescription);

        foreach (ref Chunk chunk in query.GetChunkIterator())
        {
            var components = chunk.GetFirst<Sprite, Transform2D>();
            foreach (int entity in chunk)
            {
                ref Sprite sprite = ref Unsafe.Add(ref components.t0, entity);
                ref Transform2D transform = ref Unsafe.Add(ref components.t1, entity);

                SpriteBatch.Draw(
                    Textures[sprite.TextureIndex],
                    transform.Position,
                    sprite.SourceRectangle,
                    sprite.Color,
                    transform.Rotation,
                    sprite.Origin,
                    transform.Scale,
                    sprite.SpriteEffects,
                    sprite.LayerDepth);
            }
        }
    }
}
