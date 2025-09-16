using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace PortfolioGame.UI
{
    public class DialogueBox
    {
        private Texture2D _background;    // the full box sprite (with border)
        private SpriteFont _font;
        private Rectangle _bounds;        // full destination rectangle on screen
        private Vector2 _padding;         // inner padding (pixels)
        private int _borderPx;            // border thickness inside the background image (for 9-slice)
        private SoundEffect _blip;

        private Queue<string> _queue = new Queue<string>();
        private string _fullText = string.Empty;
        private string _visibleText = string.Empty;
        private int _charIndex;
        private double _timer;
        private double _charDelay = 0.03; // seconds per character
        
        private bool _isActive;
        private bool _isFinished;
        private bool _waitingForClose;

        private List<string> _lastLines;
        private KeyboardState _prevKb;

        private List<DialogueChoice> _choices;
        private int _selectedChoice = 0;
        private bool _isChoiceMode = false;

        public DialogueBox(Texture2D background, SpriteFont font, Rectangle bounds, SoundEffect blip = null, Vector2? padding = null, int borderPx = 8)
        {
            _background = background;
            _font = font;
            _bounds = bounds;
            _padding = padding ?? new Vector2(12, 12);
            _borderPx = Math.Max(0, borderPx);
            _blip = blip;
            _prevKb = Keyboard.GetState();
        }

        // Queue multiple lines (e.g. entire conversation)
        public void SetDialogue(IEnumerable<string> lines)
        {
            _lastLines = new List<string>(lines);
            _queue.Clear();
            foreach (var line in lines) _queue.Enqueue(line);
            StartNext();
        }

        public void SetChoices(List<DialogueChoice> choices)
        {
            _choices = choices;
            _isChoiceMode = true;
            _isActive = true;
            _selectedChoice = 0;
        }
        private void StartNext()
        {
            if (_queue.Count == 0)
            {
                _waitingForClose = true;
                _isFinished = true;
                return;
            }

            _fullText = _queue.Dequeue();
            _visibleText = "";
            _charIndex = 0;
            _timer = 0;
            _waitingForClose = false;
            _isFinished = false;
            _isActive = true;
        }

        public bool IsActive => _isActive;

        public void Update(GameTime gameTime)
        {
            if (!_isActive) return;

            var kb = Keyboard.GetState();
            bool eJustPressed = kb.IsKeyDown(Keys.E) && !_prevKb.IsKeyDown(Keys.E);

            if(!_isActive)
            {
                _prevKb = kb;
                return;
            }
            if (_waitingForClose)
            {
                if (eJustPressed)
                    _isActive = false;  // extra press closes
            }
            else if (!_isFinished)
            {
                // If E pressed while typing -> reveal full line immediately
                if (eJustPressed)
                {
                    _visibleText = _fullText;
                    _charIndex = _fullText.Length;
                    _isFinished = true;
                }

                _timer += gameTime.ElapsedGameTime.TotalSeconds;

                while (_timer >= _charDelay && _charIndex < _fullText.Length)
                {
                    _visibleText += _fullText[_charIndex++];
                    _timer -= _charDelay;
                    _blip?.Play();
                }

                if (_charIndex >= _fullText.Length)
                {
                    _isFinished = true;
                }
            }
            else
            {
                if (eJustPressed)
                {
                    if (_queue.Count > 0)
                    {
                        StartNext();
                    }
                    else
                    {
                        // Close immediately after the last line
                        _isActive = false;
                    }
                }
            }




            // If Choice mode, handle up/down and selection
            if (_isChoiceMode)
            {
                if(kb.IsKeyDown(Keys.W) && !_prevKb.IsKeyDown(Keys.W))
                {
                    _selectedChoice = (_selectedChoice - 1 + _choices.Count) % _choices.Count;
                }
                else if(kb.IsKeyDown(Keys.S) && !_prevKb.IsKeyDown(Keys.S))
                {
                    _selectedChoice = (_selectedChoice + 1 ) % _choices.Count;
                }
                else if(eJustPressed)
                {
                    // Select current choice
                    _choices[_selectedChoice].OnSelect?.Invoke();
                    _isChoiceMode = false;
                }
            }

            _prevKb = kb;
        }

        // Wrap a string into lines that fit maxWidth using the font
        private List<string> WrapText(string text, float maxWidth)
        {
            var lines = new List<string>();
            if (string.IsNullOrEmpty(text))
            {
                lines.Add(string.Empty);
                return lines;
            }

            // Split by newline first
            var paragraphs = text.Replace("\r", "").Split('\n');
            foreach (var para in paragraphs)
            {
                string[] words = para.Split(' ');
                StringBuilder sb = new StringBuilder();
                string line = "";

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];
                    string test = (line.Length == 0) ? word : (line + " " + word);
                    float width = _font.MeasureString(test).X;

                    if (width > maxWidth)
                    {
                        if (line.Length > 0)
                        {
                            lines.Add(line);
                            line = word; // new line starts with current word
                        }
                        else
                        {
                            // Single word longer than maxWidth — forcibly break it character-wise
                            var charLine = new StringBuilder();
                            foreach (char c in word)
                            {
                                charLine.Append(c);
                                if (_font.MeasureString(charLine.ToString()).X > maxWidth)
                                {
                                    // remove last char and commit line
                                    charLine.Length--;
                                    lines.Add(charLine.ToString());
                                    charLine.Clear();
                                    charLine.Append(c);
                                }
                            }
                            if (charLine.Length > 0)
                                line = charLine.ToString();
                        }
                    }
                    else
                    {
                        line = test;
                    }
                }

                if (!string.IsNullOrEmpty(line))
                    lines.Add(line);

                // Keep explicit blank lines between paragraphs (optional)
                // lines.Add("");
            }

            // Ensure at least one line
            if (lines.Count == 0) lines.Add(string.Empty);
            return lines;
        }

        // Draw with 9-slice border (if background is provided), otherwise draw filled rectangle
        public void Draw(SpriteBatch spriteBatch)
        {
            if (!_isActive) return;

            // Draw background: 9-slice so the border doesn't get squashed
            if (_background != null && _borderPx > 0)
            {
                DrawNineSlice(spriteBatch, _background, _bounds, _borderPx);
            }
            else if (_background != null)
            {
                // fallback: simple stretch
                spriteBatch.Draw(_background, _bounds, Color.White);
            }
            else
            {
                // if no background texture, draw a simple dark rectangle
                Texture2D white = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
                white.SetData(new[] { Color.White });
                spriteBatch.Draw(white, _bounds, Color.DarkBlue);
                white.Dispose();
            }

            // Text area inside the box (respect padding)
            Rectangle inner = new Rectangle(
                _bounds.X + (int)_padding.X,
                _bounds.Y + (int)_padding.Y,
                _bounds.Width - (int)(_padding.X * 2),
                _bounds.Height - (int)(_padding.Y * 2)
            );

            // Wrap the visible text to fit inner width
            var wrapped = WrapText(_visibleText, inner.Width);

            // Draw lines until we run out of vertical space
            float lineHeight = _font.LineSpacing; 
            int maxLines = inner.Height / (int)lineHeight;
            for (int i = 0; i < Math.Min(wrapped.Count, maxLines); i++)
            {
                Vector2 pos = new Vector2(inner.X, inner.Y + i * lineHeight);
                spriteBatch.DrawString(_font, wrapped[i], pos, Color.White);
            }

            if (_isChoiceMode)
            {
                for(int i=0; i< _choices.Count; i++)
                {
                    Vector2 pos = new Vector2(inner.X + 20, inner.Y + (wrapped.Count + i) * lineHeight);
                    Color color = (i == _selectedChoice) ? Color.Yellow : Color.White;
                    spriteBatch.DrawString(_font, _choices[i].Text, pos, color);
                }
                return;
            }
        }

        // Simple 9-slice drawer: divides background into 9 patches and scales center & edges
        private void DrawNineSlice(SpriteBatch sb, Texture2D tex, Rectangle dest, int border)
        {
            int tw = tex.Width;
            int th = tex.Height;
            int b = Math.Min(Math.Min(border, tw / 2), th / 2);

            // source rectangles (corners, edges, center)
            Rectangle srcTL = new Rectangle(0, 0, b, b);
            Rectangle srcT = new Rectangle(b, 0, tw - 2 * b, b);
            Rectangle srcTR = new Rectangle(tw - b, 0, b, b);

            Rectangle srcL = new Rectangle(0, b, b, th - 2 * b);
            Rectangle srcC = new Rectangle(b, b, tw - 2 * b, th - 2 * b);
            Rectangle srcR = new Rectangle(tw - b, b, b, th - 2 * b);

            Rectangle srcBL = new Rectangle(0, th - b, b, b);
            Rectangle srcB = new Rectangle(b, th - b, tw - 2 * b, b);
            Rectangle srcBR = new Rectangle(tw - b, th - b, b, b);

            // destination rectangles
            Rectangle dstTL = new Rectangle(dest.X, dest.Y, b, b);
            Rectangle dstT = new Rectangle(dest.X + b, dest.Y, dest.Width - 2 * b, b);
            Rectangle dstTR = new Rectangle(dest.Right - b, dest.Y, b, b);

            Rectangle dstL = new Rectangle(dest.X, dest.Y + b, b, dest.Height - 2 * b);
            Rectangle dstC = new Rectangle(dest.X + b, dest.Y + b, dest.Width - 2 * b, dest.Height - 2 * b);
            Rectangle dstR = new Rectangle(dest.Right - b, dest.Y + b, b, dest.Height - 2 * b);

            Rectangle dstBL = new Rectangle(dest.X, dest.Bottom - b, b, b);
            Rectangle dstB = new Rectangle(dest.X + b, dest.Bottom - b, dest.Width - 2 * b, b);
            Rectangle dstBR = new Rectangle(dest.Right - b, dest.Bottom - b, b, b);

            sb.Draw(tex, dstTL, srcTL, Color.White);
            sb.Draw(tex, dstT, srcT, Color.White);
            sb.Draw(tex, dstTR, srcTR, Color.White);

            sb.Draw(tex, dstL, srcL, Color.White);
            sb.Draw(tex, dstC, srcC, Color.White);
            sb.Draw(tex, dstR, srcR, Color.White);

            sb.Draw(tex, dstBL, srcBL, Color.White);
            sb.Draw(tex, dstB, srcB, Color.White);
            sb.Draw(tex, dstBR, srcBR, Color.White);
        }

        
        public void SetBounds(Rectangle newBounds)
        {
            _bounds = newBounds;
        }
    }
}
