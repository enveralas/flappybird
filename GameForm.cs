using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    public class GameForm : Form
    {
        private readonly System.Windows.Forms.Timer gameTimer;
        private Rectangle bird;
        private int birdVelocity;
        private int gravity = 1;
        private int jumpStrength = -12;

        private Rectangle pipeTop;
        private Rectangle pipeBottom;
        private int pipeSpeed = 5;
        private int pipeGap = 160;
        private int pipeWidth = 80;

        private int score;
        private bool isGameOver;

        private readonly Font hudFont;
        private readonly StringFormat centerFormat;

        public GameForm()
        {
            DoubleBuffered = true;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(480, 640);
            Text = "Flappy Bird";

            hudFont = new Font("Segoe UI", 18, FontStyle.Bold);
            centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            ResetGame();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            KeyDown += OnKeyDown;
            MouseDown += OnMouseDown;
        }

        private void ResetGame()
        {
            score = 0;
            isGameOver = false;
            bird = new Rectangle(120, ClientSize.Height / 2 - 20, 34, 24);
            birdVelocity = 0;
            SpawnPipes();
        }

        private void SpawnPipes()
        {
            var rand = new Random();
            int gapY = rand.Next(120, ClientSize.Height - 200);
            int x = ClientSize.Width + 40;
            pipeTop = new Rectangle(x, 0, pipeWidth, gapY);
            pipeBottom = new Rectangle(x, gapY + pipeGap, pipeWidth, ClientSize.Height - (gapY + pipeGap));
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            if (isGameOver) { Invalidate(); return; }

            // Physics
            birdVelocity += gravity;
            bird.Y += birdVelocity;

            // Pipes move
            pipeTop.X -= pipeSpeed;
            pipeBottom.X -= pipeSpeed;

            // Recycle pipes
            if (pipeTop.Right < 0)
            {
                SpawnPipes();
                score++;
                if (score % 5 == 0 && pipeSpeed < 12) pipeSpeed++;
            }

            // Ground/Ceiling collision
            if (bird.Top <= 0 || bird.Bottom >= ClientSize.Height)
            {
                GameOver();
            }

            // Pipe collision
            if (bird.IntersectsWith(pipeTop) || bird.IntersectsWith(pipeBottom))
            {
                GameOver();
            }

            Invalidate();
        }

        private void GameOver()
        {
            isGameOver = true;
            gameTimer.Stop();
        }

        private void Flap()
        {
            if (isGameOver)
            {
                ResetGame();
                gameTimer.Start();
                return;
            }

            birdVelocity = jumpStrength;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                Flap();
            }
        }

        private void OnMouseDown(object? sender, MouseEventArgs e)
        {
            Flap();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;

            // Draw ground gradient
            using (var grass = new SolidBrush(Color.ForestGreen))
            using (var dirt = new SolidBrush(Color.SaddleBrown))
            {
                var groundRect = new Rectangle(0, ClientSize.Height - 60, ClientSize.Width, 60);
                g.FillRectangle(dirt, groundRect);
                g.FillRectangle(grass, new Rectangle(0, ClientSize.Height - 70, ClientSize.Width, 20));
            }

            // Draw pipes
            using (var pipeBrush = new SolidBrush(Color.FromArgb(60, 180, 75)))
            using (var capBrush = new SolidBrush(Color.FromArgb(50, 160, 65)))
            {
                g.FillRectangle(pipeBrush, pipeTop);
                g.FillRectangle(pipeBrush, pipeBottom);

                var topCap = new Rectangle(pipeTop.X - 6, pipeTop.Bottom - 20, pipeTop.Width + 12, 20);
                var bottomCap = new Rectangle(pipeBottom.X - 6, pipeBottom.Top, pipeBottom.Width + 12, 20);
                g.FillRectangle(capBrush, topCap);
                g.FillRectangle(capBrush, bottomCap);
            }

            // Draw bird (simple)
            using (var birdBrush = new SolidBrush(Color.Gold))
            using (var eyeBrush = new SolidBrush(Color.Black))
            using (var beakBrush = new SolidBrush(Color.Orange))
            {
                g.FillEllipse(birdBrush, bird);
                var eye = new Rectangle(bird.X + bird.Width - 12, bird.Y + 6, 6, 6);
                g.FillEllipse(eyeBrush, eye);
                var beak = new Point[]
                {
                    new Point(bird.Right, bird.Y + bird.Height/2),
                    new Point(bird.Right + 10, bird.Y + bird.Height/2 - 4),
                    new Point(bird.Right + 10, bird.Y + bird.Height/2 + 4)
                };
                g.FillPolygon(beakBrush, beak);
            }

            // HUD
            g.DrawString($"Skor: {score}", hudFont, Brushes.White, new PointF(10, 10));

            if (isGameOver)
            {
                var rect = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
                g.DrawString("Oyun Bitti - Yeniden başlamak için Space tıklayın", hudFont, Brushes.White, rect, centerFormat);
            }
        }
    }
}


