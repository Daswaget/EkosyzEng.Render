using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

#pragma warning disable CA1816

namespace EkosyzEng.Render.Pipeline;

public class RenderPipeline(RenderTarget2DHandle renderTargetHandle) : IDisposable
{
    public RenderTarget2DHandle RenderTargetHandle { get; } = renderTargetHandle;

    private readonly List<IRenderPass> renderPasses = [];
    public IReadOnlyList<IRenderPass> RenderPasses => renderPasses;
    public readonly List<RenderPipeline> children = [];
    public IReadOnlyList<RenderPipeline> Children => children;
    public bool IsDisposed { get; private set; }

    public void AddPass(IRenderPass renderPass) => renderPasses.Add(renderPass);
    public bool RemovePass(IRenderPass renderPass) => renderPasses.Remove(renderPass);
    public bool ContainsPass(IRenderPass renderPass) => renderPasses.Contains(renderPass);

    public void AddChildren(RenderPipeline renderPass) => children.Add(renderPass);
    public bool RemoveChildren(RenderPipeline renderPass) => children.Remove(renderPass);
    public bool ContainsChildren(RenderPipeline renderPass) => children.Contains(renderPass);

    public void Execute(GraphicsDevice graphicsDevice)
    {
        foreach (RenderPipeline childRenderPipeline in children)
        {
            childRenderPipeline.Execute(graphicsDevice);
        }

        foreach (IRenderPass pass in renderPasses)
        {
            graphicsDevice.SetRenderTarget(RenderTargetHandle?.Target);

            pass.Execute(graphicsDevice);
        }
    }

    public void Dispose()
    {
        if (IsDisposed) return;

        foreach (RenderPipeline childRenderPipeline in children)
        {
            childRenderPipeline.Dispose();
        }

        RenderTargetHandle?.Dispose();
        IsDisposed = true;
    }
}
