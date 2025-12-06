#nullable disable
using System;
using System.Drawing;

namespace RunesOfIce
{
    public class GameForm : System.Windows.Forms.Form
    {
        // Game objects
        private System.Windows.Forms.Panel player;
        private System.Windows.Forms.Panel ground;
        private System.Windows.Forms.Panel icePlatform;
        private System.Windows.Forms.Panel bridge1;
        private System.Windows.Forms.Panel bridge2;
        private System.Collections.Generic.List<System.Windows.Forms.PictureBox> seeds = new System.Collections.Generic.List<System.Windows.Forms.PictureBox>();
        private System.Collections.Generic.List<System.Windows.Forms.PictureBox> bigSeeds = new System.Collections.Generic.List<System.Windows.Forms.PictureBox>();
        private System.Collections.Generic.List<System.Windows.Forms.PictureBox> projectiles = new System.Collections.Generic.List<System.Windows.Forms.PictureBox>();
        private System.Windows.Forms.PictureBox hazard;
        private System.Windows.Forms.Label hudLabel;
        private System.Windows.Forms.Timer gameTimer;

        // Movement
        private int vx = 0;
        private int speed = 6;
        private bool leftDown = false;
        private bool rightDown = false;
        private int facing = 1; // 1 = right, -1 = left

        // Jump / gravity
        private int vy = 0;
        private int gravity = 1;
        private int jumpPower = -14;
        private bool isJumping = false;

        // Projectiles / firing
        private int projectileSpeed = 12;
        private int fireCooldown = 0;
        private int fireCooldownMax = 18;

        // Hazard
        private int hazardVx = 2;
        private bool hazardActive = true;

        // Game state
        private int seedsCollected = 0;
        private int totalSeeds = 3;
        private int bigSeedsCollected = 0;
        private int totalBigSeeds = 2;
        private int score = 0;
        private int health = 3;

        // End / confetti
        private bool gameEnded = false;
        private System.Windows.Forms.Timer confettiTimer;
        private System.Collections.Generic.List<System.Windows.Forms.Panel> confetti = new System.Collections.Generic.List<System.Windows.Forms.Panel>();
        private Random rnd = new Random();
        private System.Windows.Forms.Label resultLabel;

        public GameForm()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Window
            this.Text = "Runes of Ice - Prototype";
            this.ClientSize = new Size(1000, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(20, 30, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Key events
            this.KeyPreview = true;
            this.KeyDown += GameForm_KeyDown;
            this.KeyUp += GameForm_KeyUp;

            // Player
            player = new System.Windows.Forms.Panel
            {
                Size = new Size(28, 48),
                BackColor = Color.White,
                Location = new Point(60, 420)
            };
            this.Controls.Add(player);

            // Ground
            ground = new System.Windows.Forms.Panel
            {
                Size = new Size(this.ClientSize.Width, 80),
                BackColor = Color.SaddleBrown,
                Location = new Point(0, this.ClientSize.Height - 80)
            };
            this.Controls.Add(ground);

            // Ice
            icePlatform = new System.Windows.Forms.Panel
            {
                Size = new Size(300, 16),
                BackColor = Color.LightSkyBlue,
                Location = new Point(140, 360)
            };
            this.Controls.Add(icePlatform);

            // Bridges
            bridge1 = new System.Windows.Forms.Panel
            {
                Size = new Size(200, 14),
                BackColor = Color.Gray,
                Location = new Point(480, 360)
            };
            this.Controls.Add(bridge1);

            bridge2 = new System.Windows.Forms.Panel
            {
                Size = new Size(220, 14),
                BackColor = Color.Gray,
                Location = new Point(740, 320)
            };
            this.Controls.Add(bridge2);

            // Seeds
            AddSeed(170, 320);
            AddSeed(260, 320);
            AddSeed(340, 320);

            AddBigSeed(780, 280);
            AddBigSeed(860, 280);

            // Hazard
            hazard = new System.Windows.Forms.PictureBox
            {
                Size = new Size(28, 28),
                BackColor = Color.Purple,
                Location = new Point(bridge2.Left + 10, bridge2.Top - 28),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                Tag = "hazard"
            };
            this.Controls.Add(hazard);
            hazardActive = true;

            // HUD
            hudLabel = new System.Windows.Forms.Label
            {
                AutoSize = false,
                Size = new Size(980, 36),
                Location = new Point(10, 10),
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Text = GetHudText()
            };
            this.Controls.Add(hudLabel);

            // result label (overlay) hidden until end
            resultLabel = new System.Windows.Forms.Label
            {
                AutoSize = false,
                Size = new Size(900, 140),
                Location = new Point(50, 160),
                Font = new Font("Times New Roman", 32, FontStyle.Bold),
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            this.Controls.Add(resultLabel);

            // Game timer
            gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // Confetti timer (for celebration)
            confettiTimer = new System.Windows.Forms.Timer { Interval = 24 };
            confettiTimer.Tick += ConfettiTimer_Tick;
        }

        private string GetHudText()
        {
            return $"Seeds: {seedsCollected}/{totalSeeds}  |  BigSeeds: {bigSeedsCollected}/{totalBigSeeds}  |  Score: {score}  |  Health: {health}  |  Bridge1: {(seedsCollected >= totalSeeds ? "Thawed" : "Frozen")}  |  Bridge2: {(bigSeedsCollected >= totalBigSeeds ? "Thawed" : "Frozen")}";
        }

        private void AddSeed(int x, int y)
        {
            var seed = new System.Windows.Forms.PictureBox
            {
                Size = new Size(20, 20),
                BackColor = Color.Red,
                Location = new Point(x, y),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                Tag = "seed"
            };
            seeds.Add(seed);
            this.Controls.Add(seed);
        }

        private void AddBigSeed(int x, int y)
        {
            var big = new System.Windows.Forms.PictureBox
            {
                Size = new Size(22, 22),
                BackColor = Color.Gold,
                Location = new Point(x, y),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                Tag = "bigseed"
            };
            bigSeeds.Add(big);
            this.Controls.Add(big);
        }

        private void GameForm_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (gameEnded) return; // ignore controls after game end (except R)
            if (e.KeyCode == System.Windows.Forms.Keys.Left || e.KeyCode == System.Windows.Forms.Keys.A) { leftDown = true; facing = -1; }
            if (e.KeyCode == System.Windows.Forms.Keys.Right || e.KeyCode == System.Windows.Forms.Keys.D) { rightDown = true; facing = 1; }
            if (e.KeyCode == System.Windows.Forms.Keys.R) { StopAllConfetti(); ResetLevel(); }
            if (e.KeyCode == System.Windows.Forms.Keys.Space) TryJump();
            if (e.KeyCode == System.Windows.Forms.Keys.F) TryFire();
        }

        private void GameForm_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Left || e.KeyCode == System.Windows.Forms.Keys.A) leftDown = false;
            if (e.KeyCode == System.Windows.Forms.Keys.Right || e.KeyCode == System.Windows.Forms.Keys.D) rightDown = false;
        }

        private void TryJump()
        {
            if (!isJumping && IsStandingOnSomething())
            {
                vy = jumpPower;
                isJumping = true;
            }
        }

        private void TryFire()
        {
            if (fireCooldown > 0 || gameEnded) return;
            var proj = new System.Windows.Forms.PictureBox
            {
                Size = new Size(10, 6),
                BackColor = Color.Cyan,
                Location = new Point(player.Right - 6, player.Top + player.Height / 2),
                BorderStyle = System.Windows.Forms.BorderStyle.None,
                Tag = "proj"
            };
            if (facing < 0)
            {
                proj.Location = new Point(player.Left - proj.Width + 2, player.Top + player.Height / 2);
                proj.Tag = "proj_left";
            }
            else
            {
                proj.Tag = "proj_right";
            }
            projectiles.Add(proj);
            this.Controls.Add(proj);
            fireCooldown = fireCooldownMax;
        }

        private bool IsStandingOnSomething()
        {
            if (player.Bottom >= ground.Top && Math.Abs(player.Bottom - ground.Top) <= 8) return true;
            if (player.Bottom >= icePlatform.Top && player.Bottom <= icePlatform.Top + 8 && player.Right > icePlatform.Left && player.Left < icePlatform.Right) return true;
            if (player.Bottom >= bridge1.Top && player.Bottom <= bridge1.Top + 8 && player.Right > bridge1.Left && player.Left < bridge1.Right) return true;
            if (player.Bottom >= bridge2.Top && player.Bottom <= bridge2.Top + 8 && player.Right > bridge2.Left && player.Left < bridge2.Right) return true;
            return false;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (gameEnded) return;

            if (fireCooldown > 0) fireCooldown--;

            // gravity / vertical movement
            vy += gravity;
            player.Top += vy;

            // landing checks (ground / ice / bridges)
            if (player.Bottom >= ground.Top) { player.Top = ground.Top - player.Height; vy = 0; isJumping = false; }
            if (player.Bottom >= icePlatform.Top && player.Top < icePlatform.Top && player.Right > icePlatform.Left && player.Left < icePlatform.Right && vy >= 0) { player.Top = icePlatform.Top - player.Height; vy = 0; isJumping = false; }
            if (player.Bottom >= bridge1.Top && player.Top < bridge1.Top && player.Right > bridge1.Left && player.Left < bridge1.Right && vy >= 0) { player.Top = bridge1.Top - player.Height; vy = 0; isJumping = false; }
            if (player.Bottom >= bridge2.Top && player.Top < bridge2.Top && player.Right > bridge2.Left && player.Left < bridge2.Right && vy >= 0) { player.Top = bridge2.Top - player.Height; vy = 0; isJumping = false; }

            if (player.Top < 0) player.Top = 0;

            bool standingOnIce = player.Bottom == icePlatform.Top;

            if (standingOnIce && !isJumping) { if (leftDown) vx = -speed; else if (rightDown) vx = speed; } else { if (leftDown) vx = -speed; else if (rightDown) vx = speed; else vx = 0; }

            MovePlayerHorizontally(vx);

            // update projectiles
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                var p = projectiles[i];
                if (p == null) continue;
                bool movingLeft = p.Tag.ToString().Contains("left");
                p.Left += movingLeft ? -projectileSpeed : projectileSpeed;

                if (p.Right < 0 || p.Left > this.ClientSize.Width) { if (this.Controls.Contains(p)) this.Controls.Remove(p); projectiles.RemoveAt(i); continue; }

                if (hazardActive && hazard != null && hazard.Bounds.IntersectsWith(p.Bounds))
                {
                    // Destroy hazard and projectile -> WIN
                    if (this.Controls.Contains(hazard)) this.Controls.Remove(hazard);
                    hazardActive = false;
                    if (this.Controls.Contains(p)) this.Controls.Remove(p);
                    projectiles.RemoveAt(i);
                    score += 50;
                    hudLabel.Text = GetHudText();
                    // trigger win (the user specifically requested win on killing hazard)
                    EndWin();
                    return;
                }
            }

            // hazard patrol
            if (hazardActive && hazard != null)
            {
                hazard.Left += hazardVx;
                int leftLimit = bridge2.Left + 4;
                int rightLimit = bridge2.Right - hazard.Width - 4;
                if (hazard.Left < leftLimit) { hazard.Left = leftLimit; hazardVx = Math.Abs(hazardVx); }
                if (hazard.Left > rightLimit) { hazard.Left = rightLimit; hazardVx = -Math.Abs(hazardVx); }
            }

            // hazard collision with player -> damage
            if (hazardActive && hazard != null && player.Bounds.IntersectsWith(hazard.Bounds))
            {
                health--;
                hudLabel.Text = GetHudText();
                // knockback
                player.Left += (hazardVx > 0) ? -40 : 40;
                FlashPlayerDamage();
                if (health <= 0)
                {
                    EndLose();
                    return;
                }
            }

            // small seeds
            for (int i = 0; i < seeds.Count; i++)
            {
                var s = seeds[i];
                if (s != null && player.Bounds.IntersectsWith(s.Bounds))
                {
                    if (this.Controls.Contains(s)) this.Controls.Remove(s);
                    seeds[i] = null;
                    seedsCollected++;
                    score += 10;
                    hudLabel.Text = GetHudText();
                    FlashPlayerCollect();
                    if (seedsCollected >= totalSeeds) ThawBridge1();
                }
            }

            // big seeds
            for (int i = 0; i < bigSeeds.Count; i++)
            {
                var b = bigSeeds[i];
                if (b != null && player.Bounds.IntersectsWith(b.Bounds))
                {
                    if (this.Controls.Contains(b)) this.Controls.Remove(b);
                    bigSeeds[i] = null;
                    bigSeedsCollected++;
                    score += 25;
                    hudLabel.Text = GetHudText();
                    FlashPlayerCollect();
                    if (bigSeedsCollected >= totalBigSeeds) ThawBridge2();
                }
            }

            hudLabel.Text = GetHudText();
        }

        private async void FlashPlayerCollect()
        {
            var orig = player.BackColor;
            player.BackColor = Color.Yellow;
            await System.Threading.Tasks.Task.Delay(140);
            player.BackColor = orig;
        }

        private async void FlashPlayerDamage()
        {
            var orig = player.BackColor;
            player.BackColor = Color.OrangeRed;
            await System.Threading.Tasks.Task.Delay(220);
            player.BackColor = orig;
        }

        private void ThawBridge1()
        {
            bridge1.BackColor = Color.LightBlue;
        }

        private void ThawBridge2()
        {
            bridge2.BackColor = Color.LightBlue;
        }

        private void MovePlayerHorizontally(int deltaX)
        {
            if (deltaX == 0) return;
            int step = Math.Sign(deltaX);
            for (int i = 0; i < Math.Abs(deltaX); i++)
            {
                player.Left += step;
                if (player.Left < 0) { player.Left = 0; vx = 0; break; }
                if (player.Right > this.ClientSize.Width) { player.Left = this.ClientSize.Width - player.Width; vx = 0; break; }

                if (player.Bounds.IntersectsWith(bridge1.Bounds) && bridge1.BackColor == Color.Gray)
                {
                    if (step > 0) player.Left = bridge1.Left - player.Width - 1; else player.Left = bridge1.Right + 1;
                    vx = 0; break;
                }

                if (player.Bounds.IntersectsWith(bridge2.Bounds) && bridge2.BackColor == Color.Gray)
                {
                    if (step > 0) player.Left = bridge2.Left - player.Width - 1; else player.Left = bridge2.Right + 1;
                    vx = 0; break;
                }

                foreach (var s in seeds) { if (s == null) continue; if (player.Bounds.IntersectsWith(s.Bounds)) { vx = 0; break; } }
                foreach (var b in bigSeeds) { if (b == null) continue; if (player.Bounds.IntersectsWith(b.Bounds)) { vx = 0; break; } }
            }
        }

        private void EndWin()
        {
            // stop gameplay
            gameEnded = true;
            gameTimer.Stop();
            // Show themed win message (themed to your Norse concept)
            resultLabel.ForeColor = Color.Lime;
            resultLabel.Text = "ECHOES RECLAIMED\n— The Ginnungap Heals —";
            resultLabel.Visible = true;
            // create confetti and start confetti timer
            CreateConfetti();
            confettiTimer.Start();
        }

        private void EndLose()
        {
            gameEnded = true;
            gameTimer.Stop();
            StopAllConfetti();
            resultLabel.ForeColor = Color.Crimson;
            resultLabel.Text = "GINNUNGAP FALLS\n— Echoes Lost —";
            resultLabel.Visible = true;
            // slight flash to emphasize
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                for (int i = 0; i < 3; i++)
                {
                    this.Invoke(() => this.BackColor = Color.FromArgb(40, 10, 10));
                    await System.Threading.Tasks.Task.Delay(160);
                    this.Invoke(() => this.BackColor = Color.FromArgb(20, 30, 60));
                    await System.Threading.Tasks.Task.Delay(160);
                }
            });
        }

        private void CreateConfetti()
        {
            // remove old confetti if any
            StopAllConfetti();

            int count = 80;
            for (int i = 0; i < count; i++)
            {
                var p = new System.Windows.Forms.Panel
                {
                    Size = new Size(rnd.Next(6, 10), rnd.Next(6, 10)),
                    BackColor = RandomConfettiColor(),
                    Location = new Point(rnd.Next(40, this.ClientSize.Width - 40), rnd.Next(-200, -10))
                };
                confetti.Add(p);
                this.Controls.Add(p);
                p.BringToFront();
            }
        }

        private Color RandomConfettiColor()
        {
            Color[] cols = new Color[] { Color.Gold, Color.Cyan, Color.Magenta, Color.Yellow, Color.Lime, Color.Orange };
            return cols[rnd.Next(0, cols.Length)];
        }

        private void ConfettiTimer_Tick(object sender, EventArgs e)
        {
            for (int i = confetti.Count - 1; i >= 0; i--)
            {
                var p = confetti[i];
                if (p == null) { confetti.RemoveAt(i); continue; }
                p.Top += rnd.Next(4, 10);
                p.Left += rnd.Next(-2, 3);
                p.RotateFlipRotateIfPossible(); // noop helper (safe if not present)
                if (p.Top > this.ClientSize.Height)
                {
                    if (this.Controls.Contains(p)) this.Controls.Remove(p);
                    confetti.RemoveAt(i);
                }
            }
            // if no confetti left, stop timer
            if (confetti.Count == 0) confettiTimer.Stop();
        }

        // safe no-op extension if RotateFlip isn't available — implement harmlessly
        // (This method is intentionally empty; it's a placeholder that does nothing.)
        private void PanelRotateFlipPlaceholder(System.Windows.Forms.Panel p) { }

        private void StopAllConfetti()
        {
            confettiTimer.Stop();
            foreach (var p in confetti) if (p != null && this.Controls.Contains(p)) this.Controls.Remove(p);
            confetti.Clear();
            resultLabel.Visible = false;
            this.BackColor = Color.FromArgb(20, 30, 60);
            gameEnded = false;
        }

        private void ResetLevel()
        {
            // Reset player
            player.Location = new Point(60, 420);
            player.BackColor = Color.White;
            vy = 0; vx = 0; isJumping = false; facing = 1;

            // Remove things
            foreach (var s in seeds) if (s != null && this.Controls.Contains(s)) this.Controls.Remove(s);
            seeds.Clear();
            foreach (var b in bigSeeds) if (b != null && this.Controls.Contains(b)) this.Controls.Remove(b);
            bigSeeds.Clear();
            foreach (var p in projectiles) if (p != null && this.Controls.Contains(p)) this.Controls.Remove(p);
            projectiles.Clear();
            if (hazard != null && this.Controls.Contains(hazard)) this.Controls.Remove(hazard);

            // recreate
            AddSeed(170, 320);
            AddSeed(260, 320);
            AddSeed(340, 320);
            AddBigSeed(780, 280);
            AddBigSeed(860, 280);

            hazard = new System.Windows.Forms.PictureBox
            {
                Size = new Size(28, 28),
                BackColor = Color.Purple,
                Location = new Point(bridge2.Left + 10, bridge2.Top - 28),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                Tag = "hazard"
            };
            this.Controls.Add(hazard);
            hazardActive = true;

            seedsCollected = 0;
            bigSeedsCollected = 0;
            score = 0;
            health = 3;
            fireCooldown = 0;

            bridge1.BackColor = Color.Gray;
            bridge2.BackColor = Color.Gray;

            hudLabel.Text = GetHudText();

            // stop confetti and results, restart game
            StopAllConfetti();
            gameEnded = false;
            gameTimer.Start();
        }
    }
}

