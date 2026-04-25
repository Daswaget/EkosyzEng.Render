using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace EkosyzEng.Render;

public class TextureAtlasBuilder(Texture2D texture, IEnumerable<Rectangle> regions)
{
    public Texture2D Texture { get; } = texture ?? throw new ArgumentNullException(nameof(texture));
    private readonly List<Rectangle> regions = [.. regions ?? throw new ArgumentNullException(nameof(regions))];
    public IReadOnlyList<Rectangle> Regions => regions;

    public TextureAtlasBuilder(Texture2D texture, params Rectangle[] regions) : this(texture, (IEnumerable<Rectangle>)regions) { }

    public TextureAtlas Create()
    {
        return new TextureAtlas(Texture, regions);
    }

    public int DefineRegion(Rectangle region)
    {
        regions.Add(region);
        return regions.Count - 1;
    }

    public void DefineRegions<T>(Dictionary<T, int> keys, params (T Name, Rectangle Region)[] regions)
    {
        foreach ((T Name, Rectangle Region) in regions)
        {
            keys[Name] = DefineRegion(Region);
        }
    }

    public bool Contains(Rectangle region)
    {
        return regions.Contains(region);
    }

    public int IndexOf(Rectangle region)
    {
        return regions.IndexOf(region);
    }

    public void Clear()
    {
        regions.Clear();
    }
}