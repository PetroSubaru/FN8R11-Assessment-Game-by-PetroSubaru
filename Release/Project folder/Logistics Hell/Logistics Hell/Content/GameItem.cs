using Microsoft.Xna.Framework;

namespace Logistics_Hell
{
    internal class GameItem
    {
        public Vector2 Position { get; set; }
        public Rectangle SourceRectangle { get; }
        public int Width { get; }
        public int Height { get; }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(
                    (int)Position.X,
                    (int)Position.Y,
                    Width,
                    Height
                    );
            }
        }
        public GameItem(
            Vector2 position,
            Rectangle sourceRectangle,
            int width,
            int height)
        {
            Position = position;
            SourceRectangle = sourceRectangle;
            Width = width;
            Height = height;
        }
    }
}
