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
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        Dictionary<Enemy.EnemyType, Dictionary<string, Texture2D>> enemyTextures;

        Enemy testEnemy;
        KeyboardState oldKB;

        Texture2D playerStand;
        Texture2D playerKick;
        Texture2D player;
        Texture2D background;

        List<Enemy> enemies;
        int totalEnemiesSpawned;
        int totalEnemiesAllowedToSpawn;
        int enemySpawnTimer;

        Rectangle backgroundRect;
        Rectangle playerRect;

        Boolean willJump;
        int moveY;

        Boolean movePlayer;
        Boolean moveLeft;
        Boolean moveRight;

        Random random;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            graphics.PreferredBackBufferWidth = 1500;
            graphics.PreferredBackBufferHeight = 500;
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            enemyTextures = new Dictionary<Enemy.EnemyType, Dictionary<string, Texture2D>>();
            enemies = new List<Enemy>();
            enemyTextures.Add(Enemy.EnemyType.Gripper, new Dictionary<string, Texture2D>());
            totalEnemiesAllowedToSpawn = 20;

            random = new Random();

            playerRect = new Rectangle(GraphicsDevice.Viewport.Width / 2 - 50, GraphicsDevice.Viewport.Height - 200, 100, 100);
            //(1792, 200);
            backgroundRect = new Rectangle(-2980, 0, 4480, 500);
            enemyTextures = new Dictionary<Enemy.EnemyType, Dictionary<string, Texture2D>>();

            moveY = 0;
            moveLeft = true;

            oldKB = Keyboard.GetState();
            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            enemyTextures[Enemy.EnemyType.Gripper].Add("idle", Content.Load<Texture2D>("Gripper/gripper-idle"));
            
            testEnemy = new Enemy(new Rectangle(150,150,150,150), enemyTextures[Enemy.EnemyType.Gripper]["idle"], Enemy.EnemyType.Gripper, Enemy.Direction.Right);

            playerKick = Content.Load<Texture2D>("kungfumaster-arc_thomas_jumpkick");
            playerStand = Content.Load<Texture2D>("kungfumaster-arc_thomas_stand");
            background = Content.Load<Texture2D>("kungfumaster-arc_floor1");
            player = playerStand;
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            KeyboardState kb = Keyboard.GetState();
            // Allows the game to exit
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || (kb.IsKeyDown(Keys.Escape) && !oldKB.IsKeyDown(Keys.Escape)))
                this.Exit();

            // TODO: Add your update logic here

            if (kb.IsKeyDown(Keys.W) && !oldKB.IsKeyDown(Keys.W) && willJump == false)
            {
                moveY = 0;
                willJump = true;
            }
            if(kb.IsKeyDown(Keys.A))
            {
                moveLeft = true;
                moveRight = false;
                if(movePlayer)
                {
                    if (playerRect.X > 300)
                    {
                        playerRect.X -= 10;
                    }
                    if (playerRect.X > GraphicsDevice.Viewport.Width / 2 - 60 && playerRect.X < GraphicsDevice.Viewport.Width / 2 - 40)
                    {
                        movePlayer = false;
                    }
                }
                else
                {
                    if(backgroundRect.X < 0)
                    {
                        backgroundRect.X += 10;
                    }
                    else
                    {
                        movePlayer = true;
                    }
                }
                
            }
            if(kb.IsKeyDown(Keys.D))
            {
                moveRight = true;
                moveLeft = false;
                if(movePlayer)
                {
                    if (playerRect.X <= GraphicsDevice.Viewport.Width - 160)
                    {
                        playerRect.X += 10;
                    }
                    if(playerRect.X > GraphicsDevice.Viewport.Width / 2 - 60 && playerRect.X < GraphicsDevice.Viewport.Width / 2 - 40)
                    {
                        movePlayer = false;
                    }
                }
                else
                {
                    if(backgroundRect.X >= -2980)
                    {
                        backgroundRect.X -= 10;
                    }
                    else
                    {
                        movePlayer = true;
                    }
                }
                
            }
            if(willJump)
            {
                jump();
            }

            enemySpawnTimer++;

            if (totalEnemiesSpawned <= totalEnemiesAllowedToSpawn && enemySpawnTimer >= 127)
            {
                if (random.Next(2) == 0)
                {
                    enemies.Add(new Enemy(new Rectangle(-100, GraphicsDevice.Viewport.Height - 200, 100, 100), enemyTextures[Enemy.EnemyType.Gripper]["idle"], Enemy.EnemyType.Gripper, Enemy.Direction.Right));
                }
                else
                {
                    enemies.Add(new Enemy(new Rectangle(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height - 200, 100, 100), enemyTextures[Enemy.EnemyType.Gripper]["idle"], Enemy.EnemyType.Gripper, Enemy.Direction.Left));
                }
                enemySpawnTimer = 0;
                totalEnemiesSpawned++;
            }

            foreach(Enemy enemy in enemies)
            {
                enemy.Update();
            }

            testEnemy.Update();

            oldKB = kb;
            base.Update(gameTime);
        }

        public void jump()
        {
            if(moveY < 15)
            {
                playerRect.Y -= 10;
                moveY++; ;
            }
            else if(moveY < 20)
            {
                moveY++;
            }
            else if(moveY < 35)
            {
                playerRect.Y += 10;
                moveY++; ;
            }
            else
            {
                willJump = false;
            }
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            
            spriteBatch.Draw(background, backgroundRect, Color.White);
            spriteBatch.Draw(player, playerRect, Color.White);
            foreach (Enemy enemy in enemies)
            {
                enemy.Draw(spriteBatch);
            }
            if (moveRight)
            {
                spriteBatch.Draw(player, playerRect, Color.White);
            }
            if (moveLeft)
            {
                spriteBatch.Draw(player, playerRect, null, Color.White, 0f, new Vector2(), SpriteEffects.FlipHorizontally, 0f);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
