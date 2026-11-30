using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SharpDX.DirectInput;
using System.Media;
using NAudio.Wave;
using System.IO;
using System.Runtime.CompilerServices;

namespace spaceshooter
{
    public partial class Form1 : Form
    {
        WaveOutEvent outputDevice;
       AudioFileReader audioFile;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            gameover.Visible = false;
            //restartbtn.Visible = false;
            menubtn.Visible = false;
            resume.Visible = false;
            restart_btn.Visible = false;
            timer1.Stop();
            this.Cursor = Cursors.Hand;
            introvideo.URL = @"C:\Users\user\Desktop\0529 (1).mp4";
            introvideo.settings.autoStart = true;
        }
       
        
        bool left, right, up, down, restart, menu, pauses, play, blast;
        bool space = true; bool  prevSpaceState = false; bool boost; int bullet_score = 0; int nuke_point = 0;
        float score = 0.0f; int difficulty = 0; int powerup_score = 0;


        SoundPlayer shootsound = new SoundPlayer(Properties.Resources.shooting);//adds shooting sound

        SoundPlayer explosion_sound = new SoundPlayer(Properties.Resources.explosion_sound);//adds explosion sound
        
        //imports configuration for controller
        DirectInput directInput;
        Joystick joystick;
        Timer controllerTimer;

        private void Form1_Load_1(object sender, EventArgs e)
        {
            directInput = new DirectInput();

            var joystickGuid = Guid.Empty;

            foreach (var device in directInput.GetDevices(DeviceType.Gamepad, DeviceEnumerationFlags.AllDevices))
            {
                joystickGuid = device.InstanceGuid;
                break;
            }

            if (joystickGuid == Guid.Empty)
            {
                foreach (var device in directInput.GetDevices(DeviceType.Joystick, DeviceEnumerationFlags.AllDevices))
                {
                    joystickGuid = device.InstanceGuid;
                    break;
                }
            }

            if (joystickGuid != Guid.Empty)
            {
                joystick = new Joystick(directInput, joystickGuid);
                joystick.Acquire();

                controllerTimer = new Timer();
                controllerTimer.Interval = 16; // roughly 60 FPS
                controllerTimer.Tick += ControllerTimer_Tick;
                controllerTimer.Start();
            }
            else
            {
                MessageBox.Show("No controller found!");
            }
        }
        void game_score()
        {
            foreach(Control i in this.Controls)
            {
                foreach (Control j in this.Controls)
                {
                    if (j is PictureBox && j.Tag == "bullet")
                    {
                        if(i is PictureBox && i.Tag=="enemy")
                        {
                            if (j.Bounds.IntersectsWith(i.Bounds))
                            {
                                i.Top = 650; //returns the enemy jet to the top of the screen with it collides with the bullet
                                ((PictureBox)j).Image = Properties.Resources.explosion; //makes the enemy jet to explode when its collides with the bullet
                                explosion_sound.Play();//plays an explosion sound when the enemy jets collides with the bullet
                                score++; //increments the score when enemy jets collides with the bullet
                                powerup_score++;
                            }
                        }
                    }
                }
                
            }
            foreach (Control k in this.Controls)
            {
                foreach (Control j in this.Controls)
                {
                    if (j is PictureBox && j.Tag == "player")
                    {
                        if (k is PictureBox && k.Tag == "boost")
                        {
                            if (j.Bounds.IntersectsWith(k.Bounds))
                            {
                                bullet_score++;
                                this.Controls.Remove(k);
                            }
                        }
                    }
                }
            }
            if (player.Bounds.IntersectsWith(ship1.Bounds)|| player.Bounds.IntersectsWith(ship2.Bounds)|| player.Bounds.IntersectsWith(ship3.Bounds))
            {
                explosion_sound.Play();  
                game_over(); 

                
            }
           foreach(Control a in this.Controls)
            {
                if (a is PictureBox && a.Tag == "enemy")
                {
                    if (a.Bounds.IntersectsWith(targetpoint.Bounds))
                    {
                        score-=0.2f; //decrement the scores if the enemy jets moves away from the scene without getting shootout
                    }
                }
            }
          
         

            lblscore.Text = "SCORE: " + ((int)score).ToString();
            lblnuke.Text = "nuke: " + ((int)nuke_point).ToString();
            if (score <= -20.0f)
            {
                game_over(); // the game is over if the score is lesser than 20

            }
        }
        
        PictureBox bullet = new PictureBox(); // create a new picturebox for bulets
        void bullet_img()
        {
            
            bullet.Image = Properties.Resources.bullet3;
            if(bullet_score ==1)
            {
                bullet.Image = Properties.Resources.bullet4;
                bullet_logo.Image = Properties.Resources.bullet4;
            }
            else if (bullet_score == 2)
            {
                bullet.Image = Properties.Resources.bullet5;
                bullet_logo.Image = Properties.Resources.bullet5;
            }
            else if (bullet_score == 3)
            {
                bullet.Image = Properties.Resources.bullet6;
                bullet_logo.Image = Properties.Resources.bullet6;
            }
            else if (bullet_score >= 4)
            {
                bullet.Image = Properties.Resources.bullet7;
                bullet_logo.Image = Properties.Resources.bullet7;
            }

            bullet.BackColor = System.Drawing.Color.Transparent;
            bullet.SizeMode = PictureBoxSizeMode.AutoSize;
            bullet.Tag = "bullet";
            bullet.Top = player.Top - 20;
            bullet.Left = player.Left + 34;
            this.Controls.Add(bullet);
            bullet.BringToFront();
        }
       

        void power_up()
        {
            PictureBox powerup1 = new PictureBox();
            powerup1.Image = Properties.Resources.powerup;
            powerup1.BackColor = System.Drawing.Color.Transparent;
            powerup1.SizeMode = PictureBoxSizeMode.StretchImage;
            powerup1.Size = new Size(30, 30);
            powerup1.Tag = "boost";
            powerup1.BringToFront();
            int p;
            Random rand = new Random();
            p = rand.Next(50, 300);
            powerup1.Location = new Point(p, 0);
            powerup1.Visible = true;
            this.Controls.Add(powerup1);
        }
        
            
       void powerup_mov()
        {
          
          foreach(Control a in this.Controls)
            {
                if ( a is PictureBox && a.Tag == "boost")
                {
                    a.Top += 2;
                    a.BringToFront();
                }
            }
        }
      
       void nuke()
        {
            PictureBox rocket1 = new PictureBox();
            rocket1.Image = Properties.Resources.rocket;
            {
                rocket1.BackColor = System.Drawing.Color.Transparent;
                rocket1.SizeMode = PictureBoxSizeMode.StretchImage;
                rocket1.Size = new Size(30, 48);
                rocket1.Tag = "bomb";
                rocket1.Top = player.Top - 20;
                rocket1.Left = player.Left + 34;
                this.Controls.Add(rocket1);
                rocket1.BringToFront();
            }
        }

        void nuke_move()
        {
                foreach (Control a in this.Controls)
                {
                    if ( a is PictureBox && a.Tag == "bomb")
                    {
                        a.Top -= 40;
                        if(a.Top <= 200)
                        {
                            this.Controls.Remove(a);
                            foreach (Control a2 in this.Controls)
                            {
                                if(a2 is PictureBox && a2.Tag == "enemy")

                                {
                                ((PictureBox)a).Size = new Size(70, 70);
                                ((PictureBox)a).Image = Properties.Resources.explosion;
                               

                            }
                            }
                        }
                    }
                }

            
        }
        
 

        private void enter_Click(object sender, EventArgs e)
        {
            intro.Visible = false;
            enter.Visible = false;
            diff_bg.Visible = true;
            easy.Visible = true;
            normal.Visible = true;
            insane.Visible = true;
            hard.Visible = true;
        }

        private void easy_Click(object sender, EventArgs e)
        {
            difficulty = 3;
            dif();
            
        }

        private void normal_Click(object sender, EventArgs e)
        {
            difficulty = 6;
            dif();
        }

        private void hard_Click(object sender, EventArgs e)
        {
            difficulty = 10;
            dif();
        }

        private void insane_Click(object sender, EventArgs e)
        {
            difficulty = 40;
            dif();
        }

        void dif()
        {
            diff_bg.Visible = false;
            easy.Visible = false;
            normal.Visible = false;
            hard.Visible = false;
            insane.Visible = false;
            timer1.Start();
        }


        private void pause_Click(object sender, EventArgs e)
        {
            pauses = true;
            timer1.Stop();
            menubtn.Visible = true;
            resume.Visible = true;
            resume.BringToFront();
            restart_btn.Visible = true;
            restart_btn.BringToFront();
        }

        private void menubtn_Click(object sender, EventArgs e)
        {
            intro.Visible = false;
            enter.Visible = false;
            diff_bg.Visible = true;
            easy.Visible = true;
            normal.Visible = true;
            insane.Visible = true;
            hard.Visible = true;
            player.Image = Properties.Resources.mainjet2;
            bullet.SendToBack();
            resume.Visible = false;
            restart_btn.Visible = false;

            gameover.Visible = false;
            menubtn.Visible=false;
            reset();
        }

        void reset()
        {
            player.Location = new Point(294, 561);
            score = 0.0f;
            int y;
            foreach(Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag == "enemy")
                {
                    Random rand = new Random();
                    y = rand.Next(0, 592);
                    c.Location = new Point(y, 0);
                }
            }
        }
        void game_over()
        {
            timer1.Stop();
            player.Image = Properties.Resources.explosion;
            gameover.Visible = true;
            gameover.BringToFront();
            menubtn.Visible = true;
            restart_btn.Visible = true;
            menubtn.BringToFront();
            gameover.BringToFront();
            pause.Visible = false;
            foreach(Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag == "boost")
                {
                    this.Controls.Remove(c);
                    c.Visible = false;
                }
            }
        }
        void star_movement()
        {
            foreach (Control i in this.Controls)
            {
                if (i is PictureBox && i.Tag == "star")
                {
                    i.Top += 20;
                    if (i.Top > 420)
                    {
                        i.Top = 0;
                    }
                }
            }
        }

        void bullet_movement()
        {
            foreach(Control x in this.Controls)
            {
                if(x.Tag == "bullet" && x is PictureBox)
                {
                    x.Top -= 40;
                    
                    if(x.Top < 200)
                    {
                        this.Controls.Remove(x);
                    }
                }
            }
        }

        private void resume_Click(object sender, EventArgs e)
        {
            resume.Visible = false;
            menubtn.Visible = false;
            timer1.Start();
            restart_btn.Visible = false;
            //restart_btn.BringToFront();
        }

        private void introvideo_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == 8)
            {
                introvideo.Visible = false;
            }
        }

        private void welcome_Click(object sender, EventArgs e)
        {
            welcome.Visible= false;
            if(outputDevice == null)
            {
                PlayLoopingAudio("C:\\Users\\user\\Desktop\\gamsound.mp3");
            }

        }
         void PlayLoopingAudio(string path)
        {
            audioFile = new AudioFileReader(path);
            outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            outputDevice.PlaybackStopped += (s, e) => RestartAudio(); // 🔁 loop
            outputDevice.Play();
        }

        void RestartAudio()
        {
            if (audioFile != null && outputDevice != null)
            {
                audioFile.Position = 0;
                outputDevice.Play();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            outputDevice?.Stop();
            outputDevice?.Dispose();
            audioFile?.Dispose();
            base.OnFormClosing(e);
        }


        private void restart_btn_Click(object sender, EventArgs e)
        {
            timer1.Start();
            gameover.Visible = false;
            player.Image = Properties.Resources.mainjet2;
            resume.Visible = false;
            menubtn.Visible = false;
            restart_btn.Visible=false;
            player.Location = new Point(294, 561);
            score = 0.0f;
            int y;
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag == "enemy")
                {
                    Random rand = new Random();
                    y = rand.Next(0, 592);
                    c.Location = new Point(y, 0);
                }
            }
        }

        void enemy_mov()
        {
            Random rnd = new Random();
            int x, y, z;   
            if (ship1.Top>=600)
            {
                x = rnd.Next(0,500);
                ship1.Location = new Point(x,0);
            }
            if (ship2.Top >= 600)
            {
                y = rnd.Next(0, 500); 
                ship2.Location = new Point(y, 0);
            }
            if (ship3.Top >= 600)
            {
                z = rnd.Next(0, 300);
                ship3.Location = new Point(z, 0);
            }
            else
            {
                ship1.Top += difficulty;
                ship2.Top += difficulty;
                ship3.Top += difficulty;
            }

        }

        void Key_Movement()
        {
            
            if (right == true)
            {
                if (player.Left < 615)
                {
                    player.Left += 20;
                    
                }
            }
            if (left == true)
            {
                if (player.Left > 10)
                {
                    player.Left -= 20;
                }
            }
            if (up == true) 
            { 
                if (player.Top > 0)
                {
                    player.Top -= 20;
                }
            }
            if (down == true)
            {
                if (player.Top < 560)
                {
                    player.Top += 20;
                }
            }
            if (pauses == true)
            {
                pauses = true;
                timer1.Stop();
                menubtn.Visible = true;
                resume.Visible = true;
                resume.BringToFront();
                restart_btn.Visible = true;
                restart_btn.BringToFront();

            }
            if (play == true)
            {
                pauses = false;
                resume.Visible = false;
                menubtn.Visible = false;
                timer1.Start();
                restart_btn.Visible = false;
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Key_Movement();
            enemy_mov();
            bullet_movement();
            game_score();
            star_movement();
            powerup_mov();
            nuke_move();
            }
        private void ControllerTimer_Tick(object sender, EventArgs e)
        {
            if (joystick == null) return;


            var state = joystick.GetCurrentState();
            if (state == null) return;

            var buttons = state.Buttons;
            
            bool currentSpace = buttons[2];
            if (prevSpaceState && !currentSpace)
            {
                bullet_img();
            }

            prevSpaceState = currentSpace;


            space = currentSpace;     // Button 2 = Fire
            pauses = buttons[1];    // Button 1 = Pause
            int x = state.X;
            int y = state.Y;

            left = (x < 30000);
            right = (x > 35000);
            up = (y < 30000);
            down = (y > 35000);
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Right)
            {
                right = false;
            }
            if (e.KeyCode == Keys.Left)
            {
                left = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                
                bullet_img();
            }
            if (e.KeyCode == Keys.Up) 
            { 
                up = false;
            }
            if (e.KeyCode == Keys.Down)
            {
               down = false;
            }
            if (e.KeyCode == Keys.Escape)
            {
                pauses = false;
               
            }
            if (e.KeyCode == Keys.A)
            {
                nuke();

            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                right = true;
            }
            if (e.KeyCode == Keys.Left)
            {
                left = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                shootsound.Play();
            }
            if (e.KeyCode == Keys.Up)
            {
                up = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                down = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                pauses = true;
            }
            if (e.KeyCode == Keys.F4)
                {
                power_up();
                bool boost = true;
            }
            if (e.KeyCode == Keys.F5)
            {

                nuke_point++;

            }
            if (e.KeyCode == Keys.A)
            {

                blast = false;

            }
        }
    }  
}