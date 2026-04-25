using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

#pragma warning disable CA1816

namespace EkosyzEng.Render.Pipeline;

public class RenderTarget2DHandle(
    GraphicsDevice graphicsDevice,
    int width,
    int height,
    SurfaceFormat surfaceFormat = SurfaceFormat.Color,
    DepthFormat depthFormat = DepthFormat.None) : IDisposable
{
    private RenderTarget2D renderTarget = Create(graphicsDevice, width, height, surfaceFormat, depthFormat);
    public RenderTarget2D Target => renderTarget;
    public bool IsDisposed => Target.IsDisposed;

    public RenderTarget2DHandle(GraphicsDevice graphicsDevice, Point size, SurfaceFormat surfaceFormat = SurfaceFormat.Color, DepthFormat depthFormat = DepthFormat.None)
        : this(graphicsDevice, size.X, size.Y, surfaceFormat, depthFormat) { }

    private static RenderTarget2D Create(GraphicsDevice graphicsDevice, int width, int height, SurfaceFormat surfaceFormat, DepthFormat depthFormat)
    {
        return new RenderTarget2D(graphicsDevice, width, height, false, surfaceFormat, depthFormat);
    }

    public void Resize(GraphicsDevice graphicsDevice, int width, int height)
    {
        if (renderTarget.IsDisposed) return;

        if (renderTarget.Width == width && renderTarget.Height == height) return;

        renderTarget.Dispose();
        renderTarget = Create(graphicsDevice, width, height, renderTarget.Format, renderTarget.DepthStencilFormat);
    }

    public void Resize(GraphicsDevice graphicsDevice, Point size) => Resize(graphicsDevice, size.X, size.Y);

    public void Dispose() => renderTarget.Dispose();
}
