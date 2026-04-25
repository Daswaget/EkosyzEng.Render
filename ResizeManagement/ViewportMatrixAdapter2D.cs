using Microsoft.Xna.Framework;
using static EkosyzEng.Render.ResizeManagement.ResizeManager;

namespace EkosyzEng.Render.ResizeManagement;

public class ViewportMatrixAdapter2D(ResizeModes resizeMode)
{
    public ResizeModes ResizeMode { get; set; } = resizeMode;

    public virtual Matrix GetViewMatrix(Matrix matrix, Point sceneSize, Rectangle viewportBounds)
    {
        Vector2 resolutionScale = GetScale(sceneSize, viewportBounds.Size, ResizeMode);

        return
            matrix *
            Matrix.CreateScale(resolutionScale.X, resolutionScale.Y, 1f) *
            Matrix.CreateTranslation(
                viewportBounds.X + viewportBounds.Width * 0.5f,
                viewportBounds.Y + viewportBounds.Height * 0.5f,
                0f);
    }
}
