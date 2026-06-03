using System.Drawing;
using System.Drawing.Drawing2D;

namespace Очень_надо
{
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush,
            float x, float y, float width, float height, float radius)
        {
            using (GraphicsPath path = CreatePath(x, y, width, height, radius))
            {
                g.FillPath(brush, path);
            }
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen,
            float x, float y, float width, float height, float radius)
        {
            using (GraphicsPath path = CreatePath(x, y, width, height, radius))
            {
                g.DrawPath(pen, path);
            }
        }

        private static GraphicsPath CreatePath(float x, float y, float w, float h, float r)
        {
            GraphicsPath path = new GraphicsPath();

            float d = r * 2;

            path.StartFigure();

            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);

            path.CloseFigure();

            return path;
        }
    }
}