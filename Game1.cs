using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using PortfolioGame.Game_Logic;
using PortfolioGame.GameObjects;
using PortfolioGame.UI;
using System.Collections.Generic;

namespace PortfolioGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Tilemap _tileMap;
    private Tileset _tileset;

    private Agent _agent;
    private AnimatedSprite _agentAnimationStanding;
    private AnimatedSprite _agentAnimationUp;
    private AnimatedSprite _agentAnimationLeft;
    private AnimatedSprite _agentAnimationRight;

    private AnimatedSprite _curatorAnimationStanding;

    private Curator _curator;
    private DialogueBox _dialogueBox;
    private SpriteFont _font;

    private Camera _camera;
    private int _mapWidth = 50;
    private int _mapHeight = 50;
    private int _tileSize = 32;

    private KeyboardState _prevKb;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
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

        _tileMap = Tilemap.FromFile(Content, "images/tilemap-definition.xml");

        float scaleX = 1.5f;
        float scaleY = 1.5f;
        _tileMap.Scale = new Vector2(scaleX, scaleY);

        _mapWidth = _tileMap.Columns;
        _mapHeight = _tileMap.Rows;
        _tileSize = (int)_tileMap.TileWidth;
        TilemapMovementValidator validator() => new TilemapMovementValidator(_tileMap);

        _spriteBatch = new SpriteBatch(GraphicsDevice);

        int screenWidth = _graphics.PreferredBackBufferWidth;
        int screenHeight = _graphics.PreferredBackBufferHeight;
        Rectangle dialogBounds = new Rectangle(0, screenHeight * 3 / 4, screenWidth, screenHeight / 4);

        Vector2 dialogueBoxPos = new Vector2(0, screenHeight * 3 / 4);
        Vector2 dialogueBoxSize = new Vector2(screenWidth, screenHeight / 4);

        Dictionary<Direction, AnimatedSprite> agentAnimations = new Dictionary<Direction, AnimatedSprite>
            {
                { Direction.Idle, atlas.CreateAnimatedSprite("agent-idle-animation") },
                { Direction.Up, atlas.CreateAnimatedSprite("agent-up-animation") },
                { Direction.Down, atlas.CreateAnimatedSprite("agent-down-animation") },
                { Direction.Left, atlas.CreateAnimatedSprite("agent-left-animation") },
                { Direction.Right, atlas.CreateAnimatedSprite("agent-right-animation") }
            };
        _agent = new Agent(agentAnimations, Vector2.Zero, _spriteBatch, validator(), _graphics.GraphicsDevice);
        foreach (KeyValuePair<Direction, AnimatedSprite> anim in agentAnimations)
        {
            anim.Value.CenterOrigin();
            anim.Value.Scale = new Vector2(1.5f, 1.5f);
        }

        _curatorAnimationStanding = atlas.CreateAnimatedSprite("curator-animation");
        _curatorAnimationStanding.Scale = new Vector2(1.7f, 1.7f);
        _curator = new Curator(_curatorAnimationStanding, new Vector2(128, 128), _spriteBatch);

        _font = Content.Load<SpriteFont>("fonts/DialogueFont");
        var boxTexture = Content.Load<Texture2D>("images/dialogue-box");
        SoundEffect _blip = Content.Load<SoundEffect>("sounds/blip");

        _dialogueBox = new DialogueBox(boxTexture, _font, dialogBounds, _blip, new Vector2(18, 12), borderPx: 8);

        _camera = new Camera(GraphicsDevice.Viewport);

    }
    private void UpdateDialogueBounds()
    {
        int screenWidth = _graphics.PreferredBackBufferWidth;
        int screenHeight = _graphics.PreferredBackBufferHeight;
        _dialogueBox.SetBounds(new Rectangle(
            0,
            screenHeight * 3 / 4,
            screenWidth,
            screenHeight / 4));
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();


        //toggle fullscreen
        if (Keyboard.GetState().IsKeyDown(Keys.F11))
        {
            _graphics.IsFullScreen = !_graphics.IsFullScreen;

            _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            _graphics.ApplyChanges();
        }

        _agent.Update(gameTime);
        _curator.Update(gameTime);
        



        var kb = Keyboard.GetState();
        bool ePressed = kb.IsKeyDown(Keys.E);
        bool eJustPressed = ePressed && !_prevKb.IsKeyDown(Keys.E);


        if (!_dialogueBox.IsActive &&
            Vector2.Distance(_agent.Position, _curator.Position) < 48 &&
            eJustPressed)
        {
            var lines = new List<string> 
            {
                "Hello friend. This world is my portfolio.",
                "I made these games, websites, and a bunch of nonsense."
            };
            _dialogueBox.SetDialogue(lines);
        }

        _dialogueBox.Update(gameTime);
        UpdateDialogueBounds();

        _camera.Follow(_agent.Position, _mapWidth, _mapHeight, _tileSize);
        _prevKb = kb;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        // Begin the sprite batch to prepare for rendering.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.Transform);

        _tileMap.Draw(_spriteBatch);

        _agent.Draw(_spriteBatch);
        _curator.Draw(_spriteBatch);
        _spriteBatch.End();


        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _dialogueBox.Draw(_spriteBatch);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
