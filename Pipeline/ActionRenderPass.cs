using Microsoft.Xna.Framework.Graphics;
using System;

namespace EkosyzEng.Render.Pipeline;

public class ActionRenderPass(Action<GraphicsDevice> renderAction) : IRenderPass
{
    public Action<GraphicsDevice> RenderAction { get; set; } = renderAction;

    public void Execute(GraphicsDevice graphicsDevice)
    {
        RenderAction.Invoke(graphicsDevice);
    }
}
