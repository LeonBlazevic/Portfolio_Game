using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioGame.GameObjects;
public class Curator : ICollidable, IInteractable
{
    public EventHandler BodyCollision;
    private AnimatedSprite _sprite;
    private Vector2 _position;
    private SpriteBatch spritebatch;

    private Texture2D _debugTexture;

    public Vector2 Position => _position;
    public float InteractionRadius => 100f;

    public Curator(AnimatedSprite sprite, Vector2 position, SpriteBatch spritebatch, GraphicsDevice graphicsDevice)
    {
        _sprite = sprite;
        _position = position;
        this.spritebatch = spritebatch;
        _sprite.CenterOrigin();


        _debugTexture = new Texture2D(graphicsDevice, 1, 1);
        _debugTexture.SetData(new[] { Color.White });
    }

    public Rectangle GetBounds()
    {
        int width = (int)_sprite.Width;
        int height = (int)_sprite.Height;

        int collisionHeight = height / 3; // only bottom third is solid

        return new Rectangle(
            (int)(_position.X - width / 2),
            (int)(_position.Y + height / 2 - collisionHeight),
            width,
            collisionHeight
        );
    }
    public Vector2 GetCenterOffset() => new Vector2(_sprite.Width / 2, _sprite.Height / 2);
    


    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, _position);


        // Draw collision bounds
        //rectangle bounds = getbounds();
        //spritebatch.draw(_debugtexture, bounds, color.blue * 0.5f);
    }



    public void Update(GameTime gameTime) => _sprite.Update(gameTime);

    public void OnInteract(Agent agent)
    {
        // Trigger dialogue logic here, or leave blank if handled externally
    }
}
