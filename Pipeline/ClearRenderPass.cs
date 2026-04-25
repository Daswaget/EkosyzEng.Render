using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EkosyzEng.Render.Pipeline;

public class ClearRenderPass : IRenderPass
{
    public Color Color { get; set; }

    public ClearRenderPass()
    {
        Color = Color.Black;
    }

    public ClearRenderPass(Color color)
    {
        Color = color;
    }

    public void Execute(GraphicsDevice graphicsDevice)
    {
        graphicsDevice.Clear(Color);
    }
}
