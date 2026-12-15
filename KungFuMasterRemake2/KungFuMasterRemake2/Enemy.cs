using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KungFuMasterRemake2
{
    class Enemy
    {
        public Rectangle rectangle;
        public Texture2D texture;
        public Direction direction;
        public int speed;
        public int health;

        public enum EnemyType
        {
            Gripper,
        }

        public enum Direction
        {
            Left,
            Right
        }

        public Enemy(Rectangle rectangle, Texture2D texture, EnemyType enemyType, Direction direction)
        {
            this.rectangle = rectangle;
            this.texture = texture;
            this.direction = direction;

            if (enemyType == EnemyType.Gripper)
            {
                speed = 3;
                health = 10;
            }
        }

        public void Update()
        {
            if (direction == Direction.Left)
            {
                rectangle.X -= speed;
            }
            else
            {
                rectangle.X += speed;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, rectangle, null, Color.White, 0, new Vector2(), direction == Direction.Left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }
    }
}
