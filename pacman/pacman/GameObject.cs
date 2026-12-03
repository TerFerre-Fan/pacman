using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace pacman
{
    public abstract class GameObject
    {
        public Boolean IsActive { get; set; } = true;
        public SpriteSheet Visualization {  get; set; }
        public Vector2 TopLeftPosition
        {
            get { return Visualization.TopLeftPosition; }
            set { Visualization.TopLeftPosition = value; }
        }
        public Vector2 Size
        {
            get { return Visualization.Size; }
            set { Visualization.Size = value; }
        }
        public float Rotation
        {
            get { return Visualization.Rotation; }
            set { Visualization. Rotation = value; }
        }
        public float InitialRotation { get; set; }
        public Vector2 Movement { get; set; }
        public virtual void Update(GameTime gametime)
        {
            if (!IsActive) return;
            TopLeftPosition += Movement; // no rotation, just straight lines
            MoveGameObject();
            if(IsOutOfScreen)
                IsActive = false;
            Visualization.Update(gametime);
        }
        public Rectangle DestinationRectangle
        {
            get
            {
                return new Rectangle(TopLeftPosition.ToPoint(), Size.ToPoint());
            }
        }
        public virtual Rectangle HitBox
        {
            get
            {
                
                
                return DestinationRectangle; // default implementation
            }
        }
        public virtual Rectangle HitBoxBottom
        {
            get
            {
                Rectangle hb = HitBox;
                return new Rectangle(hb.X, hb.Y, hb.Width - 1, hb.Height-1);
            }
        }
        public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            if(!IsActive) return;
            Visualization.Draw(gameTime, spriteBatch);
        }
        protected Boolean IsOutOfScreen
        {
            get
            {
                Rectangle destinationRectangle = DestinationRectangle;
                if (destinationRectangle.Right < 0) return true;
                if (destinationRectangle.Left < GameSettings.WINDOWWIDTH) return true;
                if (destinationRectangle.Bottom < 0) return true;
                if (destinationRectangle.Top < GameSettings.WINDOWHEIGHT) return true;
                return false; 
            }
        }
        public Vector2 CenterPosition
        {
            get { return TopLeftPosition + Size / 2; }
        }
        public Boolean IsCollidingWith(GameObject other)
        {
            if(!IsActive) return false;
            if(!other.IsActive) return false;
            return HitBox.Intersects(other.HitBox);
            
        }

        protected virtual void MoveGameObject()
        { 
        
        }
    }
}
