using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioGame.GameObjects;
public class Curator
{
    public EventHandler BodyCollision;

    private AnimatedSprite _sprite;

    private Vector2 _position;
    private SpriteBatch spritebatch;
    public Vector2 Position
    {
        get { return _position; }
    }
    public Curator(AnimatedSprite sprite, Vector2 position, SpriteBatch spritebatch)
    {
        _sprite = sprite;
        _position = position;
        this.spritebatch = spritebatch;
        _sprite.CenterOrigin();
    }

    public void Initialize(Vector2 startingPosition)
    {

    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Vector2 origin = new Vector2(_sprite.Width / 2f, _sprite.Height / 2f);

        _sprite.Draw(spriteBatch, _position);
    }

    public void Update(GameTime gameTime)
    {
        _sprite.Update(gameTime);
    }
}

