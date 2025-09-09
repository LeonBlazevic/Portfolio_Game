using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioGame.GameObjects;
public class Camera
{
    public Matrix Transform { get; private set; }
    public Vector2 Position { get; private set; }
    private Viewport _viewport;

    public Camera(Viewport viewport)
    {
        _viewport = viewport;
    }

    public void Follow(Vector2 target, int mapWidth, int mapHeight, int tileSize)
    {
        float halfWidth = _viewport.Width / 2f;
        float halfHeight = _viewport.Height / 2f;

        // Center camera on target
        float x = target.X - halfWidth;
        float y = target.Y - halfHeight;

        x = MathHelper.Clamp(x, 0, mapWidth * tileSize - _viewport.Width);
        y = MathHelper.Clamp(y, 0, mapHeight * tileSize - _viewport.Height);

        Position = new Vector2(x, y);

        Transform = Matrix.CreateTranslation(new Vector3(-Position, 0f));
    }
}
