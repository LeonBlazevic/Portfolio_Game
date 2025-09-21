using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using PortfolioGame.Game_Logic;
using System;
using System.Collections.Generic;
using static PortfolioGame.Game1;

namespace PortfolioGame.GameObjects;

public class Agent
{
    public EventHandler BodyCollision;

    private AnimatedSprite _sprite;

    private Vector2 _position;

    private IMovementValidator _movementValidator;

    private Vector2 newPosition;

    private SpriteBatch spritebatch;

    private const float MOVEMENT_SPEED = 7.0f;
    public bool IsInteracting { get; internal set; } = false;

    private readonly List<ICollidable> _collidables;

    public float Speed
    {
        get {  return MOVEMENT_SPEED; }
    }

    private Dictionary<Game1.Direction, AnimatedSprite> _animationsDict;
    private Game1.Direction _currentDirection;


    private Texture2D _debugTexture;
    public Agent(Dictionary<Direction, AnimatedSprite> animations,
             Vector2 position,
             SpriteBatch spritebatch,
             IMovementValidator validator,
             GraphicsDevice graphicsDevice,
             List<ICollidable> collidables)
    {
        _animationsDict = animations;
        _position = position;
        _currentDirection = Direction.Idle;
        _sprite = _animationsDict[_currentDirection];
        this.spritebatch = spritebatch;
        _movementValidator = validator;
        _collidables = collidables;

        _debugTexture = new Texture2D(graphicsDevice, 1, 1);
        _debugTexture.SetData(new[] { Color.White });
    }

    private bool CollidesWithObjects(Rectangle agentBounds)
    {
        foreach (var obj in _collidables)
        {
            if (agentBounds.Intersects(obj.GetBounds()))
                return true;
        }
        return false;
    }


    public Vector2 Position
    {
        get { return _position; }
        set { _position = value; }
    }


    public void Initialize(Vector2 startingPosition)
    {

    }

    public void HandleInput()
    {
        if(IsInteracting)
            return;
        CheckKeyboardInput();

        CheckGamePadInput();



    }
    private void CheckGamePadInput()
    {
        GamePadState gamePadState = GamePad.GetState(PlayerIndex.One);
        newPosition = _position;
        // If the A button is held down, the movement speed increases by 1.5
        // and the gamepad vibrates as feedback to the player.
        float speed = MOVEMENT_SPEED;
        if (gamePadState.IsButtonDown(Buttons.A))
        {
            speed *= 1.5f;
            GamePad.SetVibration(PlayerIndex.One, 1.0f, 1.0f);
        }
        else
        {
            GamePad.SetVibration(PlayerIndex.One, 0.0f, 0.0f);
        }

        // Check thumbstick first since it has priority over which gamepad input
        // is movement.  It has priority since the thumbstick values provide a
        // more granular analog value that can be used for movement.
        if (gamePadState.ThumbSticks.Left != Vector2.Zero)
        {
            newPosition.X += gamePadState.ThumbSticks.Left.X * speed;
            newPosition.Y -= gamePadState.ThumbSticks.Left.Y * speed;
        }
        else
        {
            // If DPadUp is down, move the slime up on the screen.
            if (gamePadState.IsButtonDown(Buttons.DPadUp))
            {
                newPosition.Y -= speed;
            }

            // If DPadDown is down, move the slime down on the screen.
            if (gamePadState.IsButtonDown(Buttons.DPadDown))
            {
                newPosition.Y += speed;
            }

            // If DPapLeft is down, move the slime left on the screen.
            if (gamePadState.IsButtonDown(Buttons.DPadLeft))
            {
                newPosition.X -= speed;
            }

            // If DPadRight is down, move the slime right on the screen.
            if (gamePadState.IsButtonDown(Buttons.DPadRight))
            {
                newPosition.X += speed;
            }

        }
        Vector2 agentSize = new Vector2(_sprite.Width, _sprite.Height);

        if (_movementValidator.CanMove(newPosition, agentSize))
        {
            _position = newPosition;
        }


    }
    private void CheckKeyboardInput()
    {
        KeyboardState keyboardState = Keyboard.GetState();

        
        newPosition = _position;
        float speed = MOVEMENT_SPEED;
        if (keyboardState.IsKeyDown(Keys.LeftShift))
        {
            speed *= 1.5f;
        }

        // If the W or Up keys are down, move the slime up on the screen.
        if (keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
        {
            newPosition.Y -= speed;
        }

        // if the S or Down keys are down, move the slime down on the screen.
        if (keyboardState.IsKeyDown(Keys.S) || keyboardState.IsKeyDown(Keys.Down))
        {
            newPosition.Y += speed;
        }

        // If the A or Left keys are down, move the slime left on the screen.
        if (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left))
        {
            newPosition.X -= speed;
        }

        // If the D or Right keys are down, move the slime right on the screen.
        if (keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right))
        {
            newPosition.X += speed;
        }


        Vector2 movement = newPosition - _position;

        if (movement.X > 0)
            _currentDirection = Direction.Right;
        else if (movement.X < 0)
            _currentDirection = Direction.Left;
        else if (movement.Y > 0)
            _currentDirection = Direction.Down;
        else if (movement.Y < 0)
            _currentDirection = Direction.Up;
        else
            _currentDirection = Direction.Idle;

        _sprite = _animationsDict[_currentDirection];   


        Vector2 agentSize = new Vector2(_sprite.Width, _sprite.Height);

        // Step 1: try moving in X
        Vector2 testPositionX = new Vector2(newPosition.X, _position.Y);
        Rectangle boundsX = new Rectangle(
            (int)(testPositionX.X - agentSize.X / 2),
            (int)(testPositionX.Y - agentSize.Y / 2),
            (int)agentSize.X,
            (int)agentSize.Y
        );

        if (_movementValidator.CanMove(testPositionX, agentSize) && !CollidesWithObjects(boundsX))
        {
            _position.X = newPosition.X;
        }

        // Step 2: try moving in Y
        Vector2 testPositionY = new Vector2(_position.X, newPosition.Y);
        Rectangle boundsY = new Rectangle(
            (int)(testPositionY.X - agentSize.X / 2),
            (int)(testPositionY.Y - agentSize.Y / 2),
            (int)agentSize.X,
            (int)agentSize.Y
        );

        if (_movementValidator.CanMove(testPositionY, agentSize) && !CollidesWithObjects(boundsY))
        {
            _position.Y = newPosition.Y;
        }
        else
        {
            _sprite = _animationsDict[Direction.Idle];
        }

     

    }

    public Vector2 GetCenterOffset()
    {
        return new Vector2(_sprite.Width / 2, _sprite.Height / 2);
    }


    public void Draw(SpriteBatch spriteBatch)
    {
        Vector2 agentSize = new Vector2(_sprite.Width, _sprite.Height); // sprite size
        Vector2 topLeft = _position - new Vector2(_sprite.Width / 2f, _sprite.Height / 2f); // adjust for origin

        _sprite.Draw(spriteBatch, _position);

        // draw collision rectangle
        //Rectangle collisionBox = new Rectangle(
        //    (int)topLeft.X,
        //    (int)topLeft.Y,
        //    (int)agentSize.X,
        //    (int)agentSize.Y
        //);

        //spriteBatch.Draw(_debugTexture, collisionBox, Color.Red * 0.5f); // semi-transparent red
    }

    public void Update(GameTime gameTime)
    {
        HandleInput();
        _sprite.Update(gameTime);
    }
}

