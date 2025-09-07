using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using PortfolioGame.GameObjects;
using System;
using System.Collections.Generic;
using static PortfolioGame.Game1;

namespace PortfolioGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _agent_front_facing;
    private Tilemap tileMap;
    private AnimatedSprite _agentAnimationStanding;
    private AnimatedSprite _agentAnimationUp;
    private AnimatedSprite _agentAnimationLeft;
    private AnimatedSprite _agentAnimationRight;

    private Agent _agent;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = false;
    }


    protected override void Initialize()
    {

        
        // TODO: Add your initialization logic here
        base.Initialize();




        Core.ExitOnEscape = true;
    }
    public enum Direction
    {
        Idle,
        Up,
        Down,
        Left,
        Right
    }

    protected override void LoadContent()
    {

        TextureAtlas atlas = TextureAtlas.FromFile(Content, "images/atlas-definition.xml");




        _spriteBatch = new SpriteBatch(GraphicsDevice);

        //_agent_front_facing = Content.Load<Texture2D>("images/agent-front-1");

        Dictionary<Direction, AnimatedSprite> agentAnimations = new Dictionary<Direction, AnimatedSprite>
            {
                { Direction.Idle, atlas.CreateAnimatedSprite("agent-idle-animation") },
                { Direction.Up, atlas.CreateAnimatedSprite("agent-up-animation") },
                { Direction.Down, atlas.CreateAnimatedSprite("agent-down-animation") },
                { Direction.Left, atlas.CreateAnimatedSprite("agent-left-animation") },
                { Direction.Right, atlas.CreateAnimatedSprite("agent-right-animation") }
            };

        foreach (var anim in agentAnimations)
        {
            anim.Value.CenterOrigin();
            anim.Value.Scale = new Vector2(0.5f, 0.5f);
        }
        


        _agent = new Agent(agentAnimations, Vector2.Zero, _spriteBatch);
        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (Keyboard.GetState().IsKeyDown(Keys.F11))
        {
            _graphics.IsFullScreen = !_graphics.IsFullScreen;

            _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            _graphics.ApplyChanges();
        }
        // TODO: Add your update logic here

        _agent.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // Begin the sprite batch to prepare for rendering.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);


        _agent.Draw(_spriteBatch);

        _spriteBatch.End();
        
        base.Draw(gameTime);
    }
}
