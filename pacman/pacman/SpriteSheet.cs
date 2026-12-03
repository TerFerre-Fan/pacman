using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AstroidGame
{
    public class SpriteSheet
    {
        

        public Texture2D Texture { get; private set; }
        public int Rows { get; private set; }
        public int Columns { get; private set; }
        public int FrameDelay { get; private set; }
        public int CurrentSpriteFrames { get; private set; } = 0; // =0 is not necesary
        public int CurrentSprite {  get; private set; }
        public Vector2 TopLeftPosition {  get;  set; }
        public Vector2 Size {  get;  set; }
        public float Rotation {  get;  set; }

        public SpriteSheet(Texture2D spriteSheet, int rows, int columns, int frameDelay, Vector2 topLeftPosition, Vector2 size, float rotation)
        {
            Texture = spriteSheet;
            Rows = rows;
            Columns = columns;
            FrameDelay = frameDelay;
            TopLeftPosition = topLeftPosition;
            Size = size;
            Rotation = rotation;
        }
        public void Update(GameTime gameTime) 
        {
            CurrentSpriteFrames++;
            if(CurrentSpriteFrames>= FrameDelay)
            {
                CurrentSprite++;
                if(CurrentSprite>= Rows * Columns)
                {
                    CurrentSprite=0;
                }
                CurrentSpriteFrames = 0;
            }
        }
        public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, DestinationRectangle(), SourceRectangle(), Color.White);
        }

        private Rectangle SourceRectangle()
        {
            int row = CurrentSprite / Columns;
            int column = CurrentSprite % Columns;

            float rowHeight = Texture.Height / (float)Rows;
            float columnWidth = Texture.Width / (float)Columns;

            return new Rectangle(
                (int)(column * columnWidth),
                (int)(row * rowHeight),
                (int)(columnWidth),
                (int)(rowHeight));
                
        }

        private Rectangle DestinationRectangle()
        {
            return new Rectangle(TopLeftPosition.ToPoint(), Size.ToPoint());
        }
    }
}
