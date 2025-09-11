using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioGame.Game_Logic
{
    public interface IMovementValidator
    {
        bool CanMove(Vector2 newPosition, Vector2 agentSize);
    }
}
