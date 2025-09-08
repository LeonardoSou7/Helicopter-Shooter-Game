using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Helicopter_Shooter_Game_MOO_ICT
{
    public partial class Form1 : Form
    {

        bool shot = false;
        bool gameOver = false;

        int score = 0;

        
        int speed = 8;       
        int UFOspeed = 10;   

        Random rand = new Random();

        
        int playerVelocity = 0; 
        int gravity = 2;        
        int jumpForce = 12;     

        int index = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void MainTimerEvent(object sender, EventArgs e)
        {
            txtScore.Text = "Score: " + score;

            // aplicar gravidade
            playerVelocity += gravity;
            player.Top += playerVelocity;

            // impede sair por cima
            if (player.Top < 0)
            {
                player.Top = 0;
                playerVelocity = 0;
            }

            // colisão com chão = game over
            if (player.Top + player.Height >= this.ClientSize.Height)
            {
                GameOver();
            }

            // mover UFO continuamente para a esquerda
            ufo.Left -= UFOspeed;

            if (ufo.Left + ufo.Width < 0)
            {
                ChangeUFO();
            }

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "pillar")
                {
                    x.Left -= speed;

                    if (x.Left < -200)
                    {
                        x.Left = 1000;
                    }

                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {
                        GameOver();
                    }
                }

                if (x is PictureBox && (string)x.Tag == "bullet")
                {
                    x.Left += 25;

                    if (x.Left > 900)
                    {
                        RemoveBullet((PictureBox)x);
                    }

                    if (ufo.Bounds.IntersectsWith(x.Bounds))
                    {
                        RemoveBullet((PictureBox)x);
                        score += 1;
                        ChangeUFO();
                    }
                }
            }

            if (player.Bounds.IntersectsWith(ufo.Bounds))
            {
                GameOver();
            }

            if(score > 9)
            {
                speed = 12; // velocidade dos pilares
                UFOspeed = 14; //velocidade das naves
            }
            if (score > 19)
            {
                speed = 16;
                UFOspeed = 18;
                jumpForce = 13;
            }
            if (score > 29)
            {
                speed = 20;
                UFOspeed = 22;
            }

        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (gameOver)
            {
                // se estiver em game over, R reinicia.
                // não executar ações de jogo quando estiver em game over exceto restart.
            }

            // Espaço ou Seta par cima pula
            if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) && gameOver == false)
            {
                playerVelocity = -jumpForce;
            }

            // Enter atira
            if (e.KeyCode == Keys.Enter)
            {
                if (!shot)
                {
                    MakeBullet();
                    shot = true;
                }
            }
            // R reinicia o jogo
            if (e.KeyCode == Keys.R)
            {
                if (gameOver)
                {
                    RestartGame();
                }
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            // libera flag de tiro quando Enter solto
            if (e.KeyCode == Keys.Enter)
            {
                shot = false;
            }

            // Não tem mais controle por setas, então nada a fazer aqui com relação a movimento.
        }

        private void RestartGame()
        {
            shot = false;
            gameOver = false;
            score = 0;

            speed = 8;
            UFOspeed = 10;

            txtScore.Text = "Score: " + score;
            ChangeUFO();

            player.Top = 100;
            playerVelocity = 0;

            // resetar pilares para posições iniciais
            pillar1.Left = 579;
            pillar2.Left = 253;

            GameTimer.Start();
        }

        private void GameOver()
        {
            GameTimer.Stop();
            txtScore.Text = "Score: " + score + " Game over, press Enter to retry!";
            gameOver = true;
        }

        private void RemoveBullet(PictureBox bullet)
        {
            this.Controls.Remove(bullet);
            bullet.Dispose();
        }

        private void MakeBullet()
        {
            PictureBox bullet = new PictureBox();
            bullet.BackColor = Color.Maroon;
            bullet.Height = 5;
            bullet.Width = 10;

            bullet.Left = player.Left + player.Width;
            bullet.Top = player.Top + player.Height / 2;

            bullet.Tag = "bullet";

            this.Controls.Add(bullet);
        }

        private void ChangeUFO()
        {
            if (index > 3)
            {
                index = 1;
            }
            else
            {
                index += 1;
            }

            switch (index)
            {
                case 1:
                    ufo.Image = Properties.Resources.alien1;
                    break;
                case 2:
                    ufo.Image = Properties.Resources.alien2;
                    break;
                case 3:
                    ufo.Image = Properties.Resources.alien3;
                    break;
            }

            ufo.Left = 1000;
            ufo.Top = rand.Next(20, this.ClientSize.Height - ufo.Height);
        }
    }
}
