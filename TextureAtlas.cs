using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;

namespace EkosyzEng.Render;

public class TextureAtlas(Texture2D texture, IEnumerable<Rectangle> regions) : IEnumerable<Rectangle>
{
    public Texture2D Texture { get; } = texture ?? throw new ArgumentNullException(nameof(texture));
    private readonly Rectangle[] regions = [.. regions ?? throw new ArgumentNullException(nameof(regions))];
    public int Count => regions.Length;
    public Rectangle this[int index]
    {
        get => regions[index];
        set => regions[index] = value;
    }

    public TextureAtlas(Texture2D texture, params Rectangle[] regions) : this(texture, (IEnumerable<Rectangle>)regions) { }

    public Rectangle Get(int index) => regions[index];
    public void Set(int index, Rectangle bounds) => regions[index] = bounds;

    public IEnumerator<Rectangle> GetEnumerator() => ((IEnumerable<Rectangle>)regions).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
