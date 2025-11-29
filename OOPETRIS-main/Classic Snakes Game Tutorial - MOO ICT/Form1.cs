using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

using System.Drawing.Imaging; // add this for the JPG compressor
using System.IO; // add this for the JPG compressor

namespace OOPETRIS
{
    public partial class Form1 : Form
    {

        private List<Circle> Snake = new List<Circle>();
        private Circle food = new Circle();
        private List<ExplodingFood> bombs = new List<ExplodingFood>();

        private int bombBlinkCounter = 0;
        private int bombBlinkRate = 11; // blink every 10 ticks (≈ 600ms)
        private DateTime lastBombTeleport = DateTime.Now;

        private ShieldFood shieldFood = null;
        private bool hasShield = false;
        private DateTime shieldExpireTime;
        private DateTime nextShieldSpawn = DateTime.Now.AddSeconds(15);

        private PoisonFood poisonFood = null;
        private bool poisonEffect = false;
        private DateTime poisonEffectEnd;

        // golden invincibility (full invincibility)
        private GoldenFood goldenFood = null;
        private bool goldenMode = false;
        private DateTime goldenModeEnd;
        private int goldenDurationSeconds = 10; // lasts same as shield


        private int minInterval = 40;       // minimum allowed interval in ms
        private double speedMultiplier = 0.90;  // reduces interval by 3% every food
        private int targetBombCount = 1;

        int maxWidth;
        int maxHeight;

        int score;
        int highScore;

        Random rand = new Random();

        bool goLeft, goRight, goDown, goUp;


        public Form1()
        {
            InitializeComponent();
            new Settings();
            this.KeyPreview = true;
            this.Shown += Form1_Shown;
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {

            if ((e.KeyCode == Keys.Left || e.KeyCode == Keys.A) && Settings.directions != "right")
                goLeft = true;

            if ((e.KeyCode == Keys.Right || e.KeyCode == Keys.D) && Settings.directions != "left")
                goRight = true;

            if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.W) && Settings.directions != "down")
                goUp = true;

            if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.S) && Settings.directions != "up")
                goDown = true;



        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
        goLeft = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
                goRight = false;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
                goUp = false;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
                goDown = false;
        }

        private void StartGame(object sender, EventArgs e)
        {
            RestartGame();
            startButton.Visible = false;
            gameTimer.Start();

            // Remove focus from the button so the form receives key presses
            this.ActiveControl = null;
            this.Focus();

        }

        private void TakeSnapShot(object sender, EventArgs e)
        {
            Label caption = new Label();
            caption.Text = "I scored: " + score + " and my Highscore is " + highScore + " on the Snake Game from MOO ICT";
            caption.Font = new Font("Ariel", 12, FontStyle.Bold);
            caption.ForeColor = Color.Purple;
            caption.AutoSize = false;
            caption.Width = picCanvas.Width;
            caption.Height = 30;
            caption.TextAlign = ContentAlignment.MiddleCenter;
            picCanvas.Controls.Add(caption);

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.FileName = "Snake Game SnapShot MOO ICT";
            dialog.DefaultExt = "jpg";
            dialog.Filter = "JPG Image File | *.jpg";
            dialog.ValidateNames = true;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                int width = Convert.ToInt32(picCanvas.Width);
                int height = Convert.ToInt32(picCanvas.Height);
                Bitmap bmp = new Bitmap(width, height);
                picCanvas.DrawToBitmap(bmp, new Rectangle(0,0, width, height));
                bmp.Save(dialog.FileName, ImageFormat.Jpeg);
                picCanvas.Controls.Remove(caption);
            }





        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            // setting the directions

            if (goLeft)
            {
                Settings.directions = "left";
            }
            if (goRight)
            {
                Settings.directions = "right";
            }
            if (goDown)
            {
                Settings.directions = "down";
            }
            if (goUp)
            {
                Settings.directions = "up";
            }
            // end of directions

            for (int i = Snake.Count - 1; i >= 0; i--)
            {
                if (i == 0)
                {

                    switch (Settings.directions)
                    {
                        case "left":
                            Snake[i].X--;
                            break;
                        case "right":
                            Snake[i].X++;
                            break;
                        case "down":
                            Snake[i].Y++;
                            break;
                        case "up":
                            Snake[i].Y--;
                            break;
                    }

                    if (Snake[i].X < 0)
                    {
                        Snake[i].X = maxWidth;
                    }
                    if (Snake[i].X > maxWidth)
                    {
                        Snake[i].X = 0;
                    }
                    if (Snake[i].Y < 0)
                    {
                        Snake[i].Y = maxHeight;
                    }
                    if (Snake[i].Y > maxHeight)
                    {
                        Snake[i].Y = 0;
                    }


                    if (Snake[i].X == food.X && Snake[i].Y == food.Y)
                    {
                        EatFood();
                    }

                    if (shieldFood != null &&
                       Snake[0].X == shieldFood.X &&
                       Snake[0].Y == shieldFood.Y)
                    {
                        hasShield = true;
                        shieldExpireTime = DateTime.Now.AddSeconds(10);

                        ShieldFood.TryPlayShieldSound();

                        shieldFood = null;
                    }

                    // --- SLOW FOOD COLLISION ---
                    if (slowFood != null &&
                        Snake[0].X == slowFood.X &&
                        Snake[0].Y == slowFood.Y)
                    {
                        isSlowMode = true;
                        slowModeEnd = DateTime.Now.AddSeconds(6);  // slow for 6 seconds

                        SlowFood.PlaySlowSound();

                        gameTimer.Interval = slowInterval;  // apply slower speed

                        slowFood = null;
                    }

                    if (score >= 20 && poisonFood == null)
                    {
                        // Random spawn chance (1 in 150 each tick)
                        if (rand.Next(0, 150) == 0)
                        {
                            int x, y;
                            do
                            {
                                x = rand.Next(1, maxWidth);
                                y = rand.Next(1, maxHeight);
                            }
                            while (Snake.Any(s => s.X == x && s.Y == y) ||
                                   bombs.Any(b => b.X == x && b.Y == y) ||
                                   (food.X == x && food.Y == y) ||
                                   (shieldFood != null && shieldFood.X == x && shieldFood.Y == y) ||
                                   (slowFood != null && slowFood.X == x && slowFood.Y == y));

                            poisonFood = new PoisonFood(x, y);
                        }
                    }

                    if (poisonFood != null &&
                        Snake[0].X == poisonFood.X &&
                        Snake[0].Y == poisonFood.Y)
                    {
                        PoisonFood.PlayPoisonSound();

                        int shrinkAmount = 4;

                        // remove last 4 segments (but keep minimum length 3)
                        while (shrinkAmount > 0 && Snake.Count > 3)
                        {
                            Snake.RemoveAt(Snake.Count - 1);
                            shrinkAmount--;
                        }

                        // optional 1-second purple flash or effect
                        poisonEffect = true;
                        poisonEffectEnd = DateTime.Now.AddSeconds(1);

                        poisonFood = null;
                    }

                    // GOLDEN APPLE COLLISION -> full invincibility
                    if (goldenFood != null &&
                        Snake[0].X == goldenFood.X &&
                        Snake[0].Y == goldenFood.Y)
                    {
                        GoldenFood.TryPlayGoldenSound();
                        goldenFood = null;

                        // Activate full invincibility for same duration as shield
                        goldenMode = true;
                        goldenModeEnd = DateTime.Now.AddSeconds(goldenDurationSeconds);

                        // bonus: give immediate +5 score
                        score += 5;
                        txtScore.Text = "Score: " + score;

                    }



                    for (int j = 1; j < Snake.Count; j++)
                    {
                        if (Snake[i].X == Snake[j].X && Snake[i].Y == Snake[j].Y)
                        {
                            if (!goldenMode)
                            {
                                GameOver();
                            }
                            // if goldenMode => ignore self-collision (pass through)
                        }
                    }



                }
                else
                {
                    Snake[i].X = Snake[i - 1].X;
                    Snake[i].Y = Snake[i - 1].Y;
                }
            }

            // Check collision with ANY exploding food
            // --- FIXED BOMB COLLISION LOOP ---
            for (int b = bombs.Count - 1; b >= 0; b--)
            {
                var bomb = bombs[b];

                if (Snake[0].X == bomb.X && Snake[0].Y == bomb.Y)
                {
                    // ⭐ FULL INVINCIBILITY (Golden Mode) — Bomb does NOTHING
                    if (goldenMode)
                    {
                        bombs.RemoveAt(b);      // remove bomb
                        continue;
                    }

                    // ⭐ SHIELD MODE — absorbs bomb
                    if (hasShield)
                    {
                        hasShield = false;
                        ExplodingFood.TryPlayExplosionSound();

                        bombs.RemoveAt(b);
                        continue;
                    }

                    // ❌ NO SHIELD OR GOLDEN MODE — GAME OVER
                    ExplodingFood.TryPlayExplosionSound();
                    GameOver();
                    return;
                }
            }




            // Blink every tick (you can slow it down using counters if needed)
            // Slow blinking
            bombBlinkCounter++;
            if (bombBlinkCounter >= bombBlinkRate)
            {
                bombBlinkCounter = 0;

                ExplodingFood.GlobalVisibility = !ExplodingFood.GlobalVisibility;

            }


            // Teleport bombs periodically
            // Teleport bombs periodically — single execution per delay
            double delay = GetBombTeleportDelay();
            double elapsed = (DateTime.Now - lastBombTeleport).TotalSeconds;

            if (elapsed >= delay)
            {
                // Reset timestamp IMMEDIATELY so we only teleport once per interval
                lastBombTeleport = DateTime.Now;

                foreach (var bomb in bombs)
                {
                    var p = GetSafeSpawn();
                    bomb.X = p.X;
                    bomb.Y = p.Y;
                }

            }

            // ⭐ SHIELD SPAWN LOGIC ⭐
            if (!hasShield && shieldFood == null && DateTime.Now >= nextShieldSpawn)
            {
                SpawnShieldFood();
                nextShieldSpawn = DateTime.Now.AddSeconds(rand.Next(15, 25));
            }

            // ⭐ SHIELD EXPIRES AFTER 10 SEC ⭐
            if (hasShield && DateTime.Now >= shieldExpireTime)
            {
                hasShield = false;
            }

            if (isSlowMode && DateTime.Now >= slowModeEnd)
            {
                isSlowMode = false;
                gameTimer.Interval = initialInterval;   // restore normal speed
            }

            if (poisonEffect && DateTime.Now >= poisonEffectEnd)
            {
                poisonEffect = false;
            }
            if (goldenMode && DateTime.Now >= goldenModeEnd)
            {
                goldenMode = false;
            }
            // Spawn a purple berry occasionally
            if (!isSlowMode && slowFood == null)
            {
                // about once every ~2 seconds depending on timer speed
                if (rand.Next(0, 120) == 0)
                {
                    int x, y;
                    do
                    {
                        x = rand.Next(1, maxWidth);
                        y = rand.Next(1, maxHeight);
                    }
                    while (Snake.Any(s => s.X == x && s.Y == y) ||
                           bombs.Any(b => b.X == x && b.Y == y) ||
                           (food.X == x && food.Y == y) ||
                           (shieldFood != null && shieldFood.X == x && shieldFood.Y == y));

                    slowFood = new SlowFood(x, y);
                }
            }


            picCanvas.Invalidate();

        }

        private void UpdatePictureBoxGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;

            Brush snakeColour;

            for (int i = 0; i < Snake.Count; i++)
            {
                if (i == 0)
                    snakeColour = Brushes.Black;   // head stays same
                else
                {
                    if (goldenMode)                      // GOLDEN takes priority
                        snakeColour = Brushes.Gold;
                    // 🎨 SHIELD + SLOW = STRIPED BLUE + PURPLE
                    else if (hasShield && isSlowMode)
                    {
                        if (i % 2 == 0)
                            snakeColour = Brushes.SkyBlue;
                        else
                            snakeColour = Brushes.MediumPurple;
                    }
                    // 🎨 ONLY SHIELD (light blue)
                    else if (hasShield)
                    {
                        snakeColour = Brushes.LightSkyBlue;
                    }
                    // 🎨 ONLY SLOW MODE (purple)
                    else if (isSlowMode)
                    {
                        snakeColour = Brushes.Purple;
                    }
                    else if (poisonEffect)
                        snakeColour = Brushes.DarkOliveGreen;
                    // 🎨 NORMAL (gray body)
                    else
                    {
                        snakeColour = Brushes.Gray;
                    }
                }


                canvas.FillEllipse(snakeColour, new Rectangle
                    (
                    Snake[i].X * Settings.Width,
                    Snake[i].Y * Settings.Height,
                    Settings.Width, Settings.Height
                    ));
            }


            canvas.FillEllipse(Brushes.DarkRed, new Rectangle
            (
            food.X * Settings.Width,
            food.Y * Settings.Height,
            Settings.Width, Settings.Height
            ));
            // Draw score manually on top-left corner
            Font font = new Font("Arial", 12, FontStyle.Bold);
            Brush brush = Brushes.White;
            canvas.DrawString("SCORE: " + score, font, brush, new PointF(5, 15));
            canvas.DrawString("HIGH SCORE: " + highScore, font, brush, new PointF(5, 35));

            // DRAW EXPLODING FOODS
            foreach (var bomb in bombs)
            {
                bomb.Draw(canvas, Settings.Width, Settings.Height);
            }

            if (shieldFood != null)
            {
                shieldFood.Draw(canvas, Settings.Width, Settings.Height);
            }

            if (slowFood != null)
            {
                slowFood.Draw(e.Graphics, Settings.Width, Settings.Height);
            }

            if (poisonFood != null)
            {
                poisonFood.Draw(e.Graphics, Settings.Width, Settings.Height);
            }

            if (goldenFood != null)
            {
                goldenFood.Draw(e.Graphics, Settings.Width, Settings.Height);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            retryButton.Visible = false;  // hide retry button again
            RestartGame();                // reset everything and start again
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form2 menu = new Form2();
            menu.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Hide();              // hide game
            gameTimer.Stop();         // stop movement so it won’t freeze
            Form2 menu = new Form2();
            menu.Show();
        }

        private void RestartGame()
        {

            gameTimer.Stop();
            gameTimer.Interval = initialInterval;   // reset speed ONLY here


            maxWidth = picCanvas.Width / Settings.Width - 1;
            maxHeight = picCanvas.Height / Settings.Height - 1;

            Snake.Clear();

            // RESET all special items so they don't block bomb spawning
            shieldFood = null;
            slowFood = null;
            poisonFood = null;
            hasShield = false;
            poisonEffect = false;
            goldenFood = null;
            goldenMode = false;


            startButton.Enabled = false;
            snapButton.Enabled = false;
            score = 0;
            txtScore.Text = "Score: " + score;

            // reset snake
            Circle head = new Circle { X = 10, Y = 5 };
            Snake.Add(head);

            for (int i = 0; i < 2; i++)
                Snake.Add(new Circle());


            // NORMAL FOOD
            food = new Circle
            {
                X = rand.Next(2, maxWidth),
                Y = rand.Next(2, maxHeight)
            };

            // RESET BOMB COUNT
            targetBombCount = 1;

            // CLEAR OLD BOMBS AND SPAWN NEW ONES
            bombs.Clear();
            for (int i = 0; i < targetBombCount; i++)
            {
                SpawnBomb();
            }


            bombBlinkCounter = 0;
            lastBombTeleport = DateTime.Now;

            gameTimer.Start();

        }

        private Point GetSafeSpawn()
        {
            int x, y;

            while (true)
            {
                x = rand.Next(1, maxWidth);   // use 1..maxWidth-1
                y = rand.Next(1, maxHeight);

                bool onSnake = Snake.Any(s => s.X == x && s.Y == y);
                bool onFood = (food != null && food.X == x && food.Y == y);
                bool onBomb = bombs.Any(b => b.X == x && b.Y == y);
                bool onShield = (shieldFood != null && shieldFood.X == x && shieldFood.Y == y);
                bool onSlow = (slowFood != null && slowFood.X == x && slowFood.Y == y);
                bool onPoison = (poisonFood != null && poisonFood.X == x && poisonFood.Y == y);

                if (!onSnake && !onFood && !onBomb && !onShield && !onSlow && !onPoison)
                    return new Point(x, y);
            }
        }


        // ⭐ SPAWN SHIELD FOOD ⭐
        private void SpawnShieldFood()
        {
            int x, y;

            while (true)
            {
                x = rand.Next(2, maxWidth);
                y = rand.Next(2, maxHeight);

                bool onSnake = Snake.Any(s => s.X == x && s.Y == y);
                bool onFood = (food.X == x && food.Y == y);
                bool onBomb = bombs.Any(b => b.X == x && b.Y == y);
                bool onExistingShield = (shieldFood != null && shieldFood.X == x && shieldFood.Y == y);

                if (!onSnake && !onFood && !onBomb && !onExistingShield)
                {
                    shieldFood = new ShieldFood(x, y);
                    break;
                }
            }
        }

        private void SpawnBomb()
        {
            var p = GetSafeSpawn();
            bombs.Add(new ExplodingFood(p.X, p.Y));
        }


        private double GetBombTeleportDelay()
        {
            return 6.0;   // bombs teleport every 6 seconds always
        }



        private void EatFood()
        {
            score++;
            txtScore.Text = "Score: " + score;

            Snake.Add(new Circle
            {
                X = Snake[Snake.Count - 1].X,
                Y = Snake[Snake.Count - 1].Y
            });

            // Respawn NORMAL food
            var p = GetSafeSpawn();
            food.X = p.X;
            food.Y = p.Y;

            // Rare golden apple: only when score >= 30 (2% chance)
            if (score >= 30 && goldenFood == null && !goldenMode && !hasShield)
            {
                if (rand.Next(0, 100) < 2) // 2% chance — change this number to tweak rarity
                {
                    var gp = GetSafeSpawn();
                    goldenFood = new GoldenFood(gp.X, gp.Y);
                }
            }


            // SPEED UP SNAKE
            gameTimer.Interval = Math.Max(minInterval,(int)(gameTimer.Interval * speedMultiplier)
);


            // OPTIONAL: spawn extra bombs as difficulty increases
            // Bomb ramp every +5 score
            int expectedBombs = 1 + (score / 5);

            while (bombs.Count < expectedBombs)
            {
                SpawnBomb();
            }


            MusicPlayer.PlayEatSound();
        }



        private void GameOver()
        {
            gameTimer.Stop();            // stop the game
            retryButton.Visible = true;  // show retry button

            startButton.Enabled = true;
            snapButton.Enabled = true;

            if (score > highScore)
            {
                highScore = score;
                txtHighScore.Text = "High Score: " + Environment.NewLine + highScore;
                txtHighScore.ForeColor = Color.Maroon;
                txtHighScore.TextAlign = ContentAlignment.MiddleCenter;
            }
        }
        public void StopGame()
        {
            gameTimer.Stop();     // stop snake movement timer
            gameTimer.Dispose();  // optional, fully dispose
        }
        private void Form1_Shown(object sender, EventArgs e)
        {
            this.Focus(); // ensures the form receives key presses
        }

        private void picCanvas_Click(object sender, EventArgs e)
        {

        }

        private void txtHighScore_Click(object sender, EventArgs e)
        {

        }

        private void txtScore_Click(object sender, EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right)
            {
                KeyIsDown(this, new KeyEventArgs(keyData));
                return true; // mark as handled
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private int initialInterval = 60;  // starting speed
        private SlowFood slowFood = null;

        private bool isSlowMode = false;
        private DateTime slowModeEnd;

        private int slowInterval = 120;

    }
}


