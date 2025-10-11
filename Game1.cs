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
using System.Runtime.CompilerServices;

namespace PortfolioGame;

public class Game1 : Game
{
    public GraphicsDeviceManager _graphics;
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
    private bool isFirstInteraction = true;

    private Camera _camera;
    private int _mapWidth = 50;
    private int _mapHeight = 50;
    private int _tileSize = 32;
    private MouseState _mouseState;
    private Walkie _walkie;
    private Vector2 _mousePosition;
    private bool walkieUnlocked = false;
    private List<ICollidable> _collidables;

    private List<IInteractable> _interactables;
    private InteractLetter _interactLetter;


    private KeyboardState _prevKb;
    private bool _isWalkieActive;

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
    private Vector2 TileToWorld(int tileX, int tileY)
    {
        return new Vector2(
            (tileX + 0.5f) * _tileMap.TileWidth,
            (tileY + 0.5f) * _tileMap.TileHeight
        );
    }
    protected override void LoadContent()
    {

        TextureAtlas atlas = TextureAtlas.FromFile(Content, "images/atlas-definition.xml");

        
        AnimatedSprite walkieSprite = atlas.CreateAnimatedSprite("walkie-animation");
        walkieSprite.Scale = new Vector2(1.5f, 1.5f);
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _tileMap = Tilemap.FromTmx(Content, "images/Tilemap-new.tmx", _spriteBatch);


        float scaleX = 1.5f;
        float scaleY = 1.5f;
        _tileMap.Scale = new Vector2(scaleX, scaleY);

        _mapWidth = _tileMap.Columns;
        _mapHeight = _tileMap.Rows;
        _tileSize = (int)_tileMap.TileWidth;
        TilemapMovementValidator validator() => new TilemapMovementValidator(_tileMap);

        

        int screenWidth = _graphics.PreferredBackBufferWidth;
        int screenHeight = _graphics.PreferredBackBufferHeight;
        Rectangle dialogBounds = new Rectangle(0, screenHeight * 3 / 4, screenWidth, screenHeight / 4);

        _curatorAnimationStanding = atlas.CreateAnimatedSprite("curator-animation");
        _curatorAnimationStanding.Scale = new Vector2(1.7f, 1.7f);
        _curator = new Curator(_curatorAnimationStanding, new Vector2(128, 128), _spriteBatch, _graphics.GraphicsDevice);

        
        //var infoBoard = new Interactable(
        //    atlas.Create)
        _collidables = new List<ICollidable>();
        //_collidables.Add(_curator);

        _interactables = new List<IInteractable> { _curator};

        Sprite eLetterSprite = new Sprite(atlas.GetRegion("e-key"));
        _interactLetter = new InteractLetter(eLetterSprite, new Vector2(screenWidth - 64, screenHeight - 64));



        Dictionary<Direction, AnimatedSprite> agentAnimations = new Dictionary<Direction, AnimatedSprite>
            {
                { Direction.Idle, atlas.CreateAnimatedSprite("agent-idle-animation") },
                { Direction.Up, atlas.CreateAnimatedSprite("agent-up-animation") },
                { Direction.Down, atlas.CreateAnimatedSprite("agent-down-animation") },
                { Direction.Left, atlas.CreateAnimatedSprite("agent-left-animation") },
                { Direction.Right, atlas.CreateAnimatedSprite("agent-right-animation") }
            };

        _agent = new Agent(agentAnimations, TileToWorld(19, 22), _spriteBatch, validator(), _graphics.GraphicsDevice, _collidables);


        foreach (KeyValuePair<Direction, AnimatedSprite> anim in agentAnimations)
        {
            anim.Value.CenterOrigin();
            anim.Value.Scale = new Vector2(1.5f, 1.5f);
        }

        

        _font = Content.Load<SpriteFont>("fonts/DialogueFont");
        Texture2D boxTexture = Content.Load<Texture2D>("images/dialogue-box");
        SoundEffect _blip = Content.Load<SoundEffect>("sounds/blip");

        _dialogueBox = new DialogueBox(boxTexture, _font, dialogBounds, _blip, new Vector2(18, 12), borderPx: 8);

        int margin = 10; // distance from the edges
        Vector2 walkiePos = new Vector2(margin, margin);

        _walkie = new Walkie(
            walkieSprite,
            walkiePos,
            boxTexture,
            _font,
            _blip,
            new Rectangle(0, screenHeight * 3 / 4, screenWidth, screenHeight / 4),
            new Vector2(18, 12),
            _agent,
            border: 4
        );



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

        _mouseState = Mouse.GetState();
        _mousePosition = _mouseState.Position.ToVector2();
        _agent.Update(gameTime);
        _curator.Update(gameTime);
        _walkie.Update(gameTime, _mouseState, _mousePosition);
        _camera = new Camera(GraphicsDevice.Viewport);



        // Find the closest interactable
        IInteractable nearest = null;
        float nearestDist = float.MaxValue;

        foreach (var interactable in _interactables)
        {
            float dist = Vector2.Distance(_agent.Position, interactable.Position);
            if (dist < interactable.InteractionRadius && dist < nearestDist)
            {
                nearest = interactable;
                nearestDist = dist;
            }
        }


        if (nearest != null)
        {
            _interactLetter.IsVisible = true;
            _interactLetter.SetBasePosition( nearest.Position - new Vector2(0, 80));
        }
        else
        {
            _interactLetter.IsVisible = false;
        }

        _interactLetter.Update(gameTime);


        KeyboardState kb = Keyboard.GetState();
        bool ePressed = kb.IsKeyDown(Keys.E);
        bool eJustPressed = ePressed && !_prevKb.IsKeyDown(Keys.E);

        Vector2 agentCenter = _agent.Position + _agent.GetCenterOffset();
        Vector2 curatorCenter = _curator.Position + _curator.GetCenterOffset();

        if (!_dialogueBox.IsActive &&
            Vector2.Distance(agentCenter, curatorCenter) < 254 &&
            eJustPressed && isFirstInteraction)
        {
            _agent.IsInteracting = true;
            List<string> lines_firstInteraction = new List<string>
            {
                "Hello agent. This world is my portfolio.",
                "I made these games, websites, and a bunch of other projects." ,
                "Here, take this walkie talkie so we can stay in touch!",
                "If you have any questions about anything in the world, press the walkie talkie icon or press E on something thats your question."
            };
            _dialogueBox.SetDialogue(lines_firstInteraction);
            isFirstInteraction = false;

        }

        if (!_dialogueBox.IsActive &&
            Vector2.Distance(_agent.Position, _curator.Position) < 48 &&
            eJustPressed && !isFirstInteraction)
        {
            _agent.IsInteracting = true;
            List<string> lines_secondInteraction = new List<string>
            {
                "Oh, it's you again. How's it going?",
            };
            _dialogueBox.SetDialogue(lines_secondInteraction);
            _dialogueBox.SetChoices(new List<DialogueChoice>
            {
                new DialogueChoice("Projects", () => _dialogueBox.SetDialogue(new [] { "I built some cool games and websites!" })),
                new DialogueChoice("My life", () => _dialogueBox.SetDialogue(new [] { "I'm a CS student and this world is my portfolio." })),
                new DialogueChoice("Roadtrip", () => _dialogueBox.SetDialogue(new [] { "Let me tell you about my travels..." })),
                new DialogueChoice("Playground", () => _dialogueBox.SetDialogue(new [] { "There's a minigame here, go check it out!" }))
            });

        }


        if (!_dialogueBox.IsActive)
        {
            _agent.IsInteracting = false;
        }
        if (!isFirstInteraction && !walkieUnlocked && !_dialogueBox.IsActive)
        {
            walkieUnlocked = true;
            _walkie.StartUnlockAnimation();
        }
        if (_walkie != null && walkieUnlocked && _walkie.IsActive())
        {
            _agent.IsInteracting = true;
            _isWalkieActive = true;
        }
        _dialogueBox.Update(gameTime);

        UpdateDialogueBounds();
        _walkie.UpdateDialogueBounds(
            _graphics.PreferredBackBufferWidth,
            _graphics.PreferredBackBufferHeight
        );


        _camera.Follow(_agent.Position, _mapWidth, _mapHeight, _tileSize);
        _prevKb = kb;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        // Begin the sprite batch to prepare for rendering.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.Transform);

        _tileMap.Draw(_spriteBatch, gameTime);


        _agent.Draw(_spriteBatch);
        _curator.Draw(_spriteBatch);
        _interactLetter.Draw(_spriteBatch);

        var debugTex = new Texture2D(GraphicsDevice, 1, 1);
        debugTex.SetData(new[] { Color.Red });
        _spriteBatch.Draw(debugTex, new Rectangle(100, 100, 32, 32), Color.Red * 0.5f);





        _spriteBatch.End();


        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        if (walkieUnlocked)
        {
            _walkie.Draw(_spriteBatch, _walkie.Position);
            _walkie.Draw(_spriteBatch);
            
        }
        _dialogueBox.Draw(_spriteBatch);

        
        _spriteBatch.End();



        base.Draw(gameTime);
    }
       
}
