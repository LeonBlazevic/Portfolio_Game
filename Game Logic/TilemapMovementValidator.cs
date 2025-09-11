using MonoGameLibrary.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioGame.Game_Logic
{
    public class TilemapMovementValidator: IMovementValidator
    {
        private Tilemap _tilemap;

        public TilemapMovementValidator(Tilemap tilemap)
        {
            _tilemap = tilemap;
        }
        public bool CanMove(Vector2 newPosition, Vector2 agentSize)
        {
            // Adjust from center to top-left
            Vector2 topLeft = newPosition - agentSize / 2f;

            // Define the legs rectangle
            int legHeight = (int)(agentSize.Y / 3f); // bottom third of sprite
            int legWidth = (int)(agentSize.X / 3f);  // middle third width
            int legX = (int)(topLeft.X + agentSize.X / 3f); // centered horizontally
            int legY = (int)(topLeft.Y + agentSize.Y - legHeight); // start at bottom third

            Rectangle agentRect = new Rectangle(
                legX,
                legY,
                legWidth,
                legHeight
            );

            return !_tilemap.IsBlockedRectangle(agentRect);
        }




    }
}
