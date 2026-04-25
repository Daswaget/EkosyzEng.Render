using Microsoft.Xna.Framework.Graphics;

namespace EkosyzEng.Render.Pipeline;

public interface IRenderPass
{
    public void Execute(GraphicsDevice graphicsDevice);
}
