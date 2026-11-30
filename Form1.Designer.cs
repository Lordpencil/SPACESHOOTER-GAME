namespace spaceshooter
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblscore = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblnuke = new System.Windows.Forms.Label();
            this.welcome = new System.Windows.Forms.PictureBox();
            this.enter = new System.Windows.Forms.PictureBox();
            this.intro = new System.Windows.Forms.PictureBox();
            this.easy = new System.Windows.Forms.PictureBox();
            this.normal = new System.Windows.Forms.PictureBox();
            this.hard = new System.Windows.Forms.PictureBox();
            this.insane = new System.Windows.Forms.PictureBox();
            this.diff_bg = new System.Windows.Forms.PictureBox();
            this.gameover = new System.Windows.Forms.PictureBox();
            this.pause = new System.Windows.Forms.PictureBox();
            this.resume = new System.Windows.Forms.PictureBox();
            this.restart_btn = new System.Windows.Forms.PictureBox();
            this.nuke_logo = new System.Windows.Forms.PictureBox();
            this.bullet_logo = new System.Windows.Forms.PictureBox();
            this.player = new System.Windows.Forms.PictureBox();
            this.menubtn = new System.Windows.Forms.PictureBox();
            this.ship3 = new System.Windows.Forms.PictureBox();
            this.ship2 = new System.Windows.Forms.PictureBox();
            this.ship1 = new System.Windows.Forms.PictureBox();
            this.targetpoint = new System.Windows.Forms.PictureBox();
            this.star1 = new System.Windows.Forms.PictureBox();
            this.star2 = new System.Windows.Forms.PictureBox();
            this.introvideo = new AxWMPLib.AxWindowsMediaPlayer();
            ((System.ComponentModel.ISupportInitialize)(this.welcome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.intro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.easy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.normal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.insane)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.diff_bg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gameover)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pause)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.resume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.restart_btn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuke_logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bullet_logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.menubtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ship3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ship2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ship1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.targetpoint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.star1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.star2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.introvideo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblscore
            // 
            this.lblscore.AutoSize = true;
            this.lblscore.Font = new System.Drawing.Font("MS Reference Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblscore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblscore.Location = new System.Drawing.Point(12, 34);
            this.lblscore.Name = "lblscore";
            this.lblscore.Size = new System.Drawing.Size(176, 35);
            this.lblscore.TabIndex = 6;
            this.lblscore.Text = "SCORE : 0";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 20;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblnuke
            // 
            this.lblnuke.AutoSize = true;
            this.lblnuke.Font = new System.Drawing.Font("MV Boli", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnuke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblnuke.Location = new System.Drawing.Point(548, 626);
            this.lblnuke.Name = "lblnuke";
            this.lblnuke.Size = new System.Drawing.Size(92, 26);
            this.lblnuke.TabIndex = 22;
            this.lblnuke.Text = "nuke: 0";
            // 
            // welcome
            // 
            this.welcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.welcome.Image = global::spaceshooter.Properties.Resources.Screenshot_20250520_151339_CamScanner;
            this.welcome.Location = new System.Drawing.Point(0, 0);
            this.welcome.Name = "welcome";
            this.welcome.Size = new System.Drawing.Size(684, 661);
            this.welcome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.welcome.TabIndex = 21;
            this.welcome.TabStop = false;
            this.welcome.Click += new System.EventHandler(this.welcome_Click);
            // 
            // enter
            // 
            this.enter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(12)))), ((int)(((byte)(26)))));
            this.enter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.enter.Image = global::spaceshooter.Properties.Resources.enter;
            this.enter.Location = new System.Drawing.Point(499, 561);
            this.enter.Name = "enter";
            this.enter.Size = new System.Drawing.Size(131, 59);
            this.enter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enter.TabIndex = 11;
            this.enter.TabStop = false;
            this.enter.Click += new System.EventHandler(this.enter_Click);
            // 
            // intro
            // 
            this.intro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.intro.Image = global::spaceshooter.Properties.Resources.gamecover;
            this.intro.Location = new System.Drawing.Point(0, 0);
            this.intro.Name = "intro";
            this.intro.Size = new System.Drawing.Size(684, 661);
            this.intro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.intro.TabIndex = 10;
            this.intro.TabStop = false;
            // 
            // easy
            // 
            this.easy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(12)))), ((int)(((byte)(26)))));
            this.easy.Image = global::spaceshooter.Properties.Resources.easy;
            this.easy.Location = new System.Drawing.Point(257, 192);
            this.easy.Name = "easy";
            this.easy.Size = new System.Drawing.Size(149, 44);
            this.easy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.easy.TabIndex = 13;
            this.easy.TabStop = false;
            this.easy.Click += new System.EventHandler(this.easy_Click);
            // 
            // normal
            // 
            this.normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(12)))), ((int)(((byte)(26)))));
            this.normal.Image = global::spaceshooter.Properties.Resources.normal;
            this.normal.Location = new System.Drawing.Point(259, 258);
            this.normal.Name = "normal";
            this.normal.Size = new System.Drawing.Size(149, 44);
            this.normal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.normal.TabIndex = 15;
            this.normal.TabStop = false;
            this.normal.Click += new System.EventHandler(this.normal_Click);
            // 
            // hard
            // 
            this.hard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(12)))), ((int)(((byte)(26)))));
            this.hard.Image = global::spaceshooter.Properties.Resources.hard;
            this.hard.Location = new System.Drawing.Point(259, 333);
            this.hard.Name = "hard";
            this.hard.Size = new System.Drawing.Size(149, 44);
            this.hard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.hard.TabIndex = 14;
            this.hard.TabStop = false;
            this.hard.Click += new System.EventHandler(this.hard_Click);
            // 
            // insane
            // 
            this.insane.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(12)))), ((int)(((byte)(26)))));
            this.insane.Image = global::spaceshooter.Properties.Resources.insane;
            this.insane.Location = new System.Drawing.Point(259, 402);
            this.insane.Name = "insane";
            this.insane.Size = new System.Drawing.Size(149, 44);
            this.insane.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.insane.TabIndex = 16;
            this.insane.TabStop = false;
            this.insane.Click += new System.EventHandler(this.insane_Click);
            // 
            // diff_bg
            // 
            this.diff_bg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diff_bg.Image = global::spaceshooter.Properties.Resources.dif_bg;
            this.diff_bg.Location = new System.Drawing.Point(0, 0);
            this.diff_bg.Name = "diff_bg";
            this.diff_bg.Size = new System.Drawing.Size(684, 661);
            this.diff_bg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.diff_bg.TabIndex = 12;
            this.diff_bg.TabStop = false;
            // 
            // gameover
            // 
            this.gameover.Image = global::spaceshooter.Properties.Resources.gameover;
            this.gameover.Location = new System.Drawing.Point(187, 242);
            this.gameover.Name = "gameover";
            this.gameover.Size = new System.Drawing.Size(300, 158);
            this.gameover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.gameover.TabIndex = 7;
            this.gameover.TabStop = false;
            // 
            // pause
            // 
            this.pause.Image = global::spaceshooter.Properties.Resources.pause;
            this.pause.Location = new System.Drawing.Point(530, 34);
            this.pause.Name = "pause";
            this.pause.Size = new System.Drawing.Size(100, 35);
            this.pause.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pause.TabIndex = 17;
            this.pause.TabStop = false;
            this.pause.Tag = "";
            this.pause.Click += new System.EventHandler(this.pause_Click);
            // 
            // resume
            // 
            this.resume.Image = global::spaceshooter.Properties.Resources.play;
            this.resume.Location = new System.Drawing.Point(292, 432);
            this.resume.Name = "resume";
            this.resume.Size = new System.Drawing.Size(100, 35);
            this.resume.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.resume.TabIndex = 19;
            this.resume.TabStop = false;
            this.resume.Tag = "";
            this.resume.Click += new System.EventHandler(this.resume_Click);
            // 
            // restart_btn
            // 
            this.restart_btn.Image = global::spaceshooter.Properties.Resources.restart;
            this.restart_btn.Location = new System.Drawing.Point(292, 398);
            this.restart_btn.Name = "restart_btn";
            this.restart_btn.Size = new System.Drawing.Size(100, 35);
            this.restart_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.restart_btn.TabIndex = 20;
            this.restart_btn.TabStop = false;
            this.restart_btn.Tag = "";
            this.restart_btn.Click += new System.EventHandler(this.restart_btn_Click);
            // 
            // nuke_logo
            // 
            this.nuke_logo.Image = global::spaceshooter.Properties.Resources.rocket;
            this.nuke_logo.Location = new System.Drawing.Point(489, 613);
            this.nuke_logo.Name = "nuke_logo";
            this.nuke_logo.Size = new System.Drawing.Size(29, 48);
            this.nuke_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.nuke_logo.TabIndex = 23;
            this.nuke_logo.TabStop = false;
            // 
            // bullet_logo
            // 
            this.bullet_logo.Image = global::spaceshooter.Properties.Resources.bullet3;
            this.bullet_logo.Location = new System.Drawing.Point(406, 621);
            this.bullet_logo.Name = "bullet_logo";
            this.bullet_logo.Size = new System.Drawing.Size(17, 28);
            this.bullet_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.bullet_logo.TabIndex = 24;
            this.bullet_logo.TabStop = false;
            // 
            // player
            // 
            this.player.BackColor = System.Drawing.Color.Transparent;
            this.player.Image = global::spaceshooter.Properties.Resources.mainjet2;
            this.player.Location = new System.Drawing.Point(294, 561);
            this.player.Name = "player";
            this.player.Size = new System.Drawing.Size(84, 74);
            this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.player.TabIndex = 0;
            this.player.TabStop = false;
            this.player.Tag = "player";
            // 
            // menubtn
            // 
            this.menubtn.Image = global::spaceshooter.Properties.Resources.menu;
            this.menubtn.Location = new System.Drawing.Point(270, 479);
            this.menubtn.Name = "menubtn";
            this.menubtn.Size = new System.Drawing.Size(142, 33);
            this.menubtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.menubtn.TabIndex = 9;
            this.menubtn.TabStop = false;
            this.menubtn.Click += new System.EventHandler(this.menubtn_Click);
            // 
            // ship3
            // 
            this.ship3.BackColor = System.Drawing.Color.Transparent;
            this.ship3.Image = global::spaceshooter.Properties.Resources.jet41;
            this.ship3.Location = new System.Drawing.Point(468, 34);
            this.ship3.Name = "ship3";
            this.ship3.Size = new System.Drawing.Size(80, 63);
            this.ship3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.ship3.TabIndex = 3;
            this.ship3.TabStop = false;
            this.ship3.Tag = "enemy";
            // 
            // ship2
            // 
            this.ship2.BackColor = System.Drawing.Color.Transparent;
            this.ship2.Image = global::spaceshooter.Properties.Resources.jet31;
            this.ship2.Location = new System.Drawing.Point(592, 77);
            this.ship2.Name = "ship2";
            this.ship2.Size = new System.Drawing.Size(80, 60);
            this.ship2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.ship2.TabIndex = 2;
            this.ship2.TabStop = false;
            this.ship2.Tag = "enemy";
            // 
            // ship1
            // 
            this.ship1.BackColor = System.Drawing.Color.Transparent;
            this.ship1.Image = global::spaceshooter.Properties.Resources.jet21;
            this.ship1.Location = new System.Drawing.Point(61, 34);
            this.ship1.Name = "ship1";
            this.ship1.Size = new System.Drawing.Size(80, 82);
            this.ship1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.ship1.TabIndex = 1;
            this.ship1.TabStop = false;
            this.ship1.Tag = "enemy";
            // 
            // targetpoint
            // 
            this.targetpoint.Location = new System.Drawing.Point(0, 597);
            this.targetpoint.Name = "targetpoint";
            this.targetpoint.Size = new System.Drawing.Size(709, 10);
            this.targetpoint.TabIndex = 18;
            this.targetpoint.TabStop = false;
            // 
            // star1
            // 
            this.star1.Image = global::spaceshooter.Properties.Resources.Stars_img;
            this.star1.Location = new System.Drawing.Point(-1, 0);
            this.star1.Name = "star1";
            this.star1.Size = new System.Drawing.Size(684, 274);
            this.star1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.star1.TabIndex = 4;
            this.star1.TabStop = false;
            this.star1.Tag = "star";
            // 
            // star2
            // 
            this.star2.Image = global::spaceshooter.Properties.Resources.Stars_img;
            this.star2.Location = new System.Drawing.Point(-1, 281);
            this.star2.Name = "star2";
            this.star2.Size = new System.Drawing.Size(684, 274);
            this.star2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.star2.TabIndex = 5;
            this.star2.TabStop = false;
            this.star2.Tag = "star";
            // 
            // introvideo
            // 
            this.introvideo.Enabled = true;
            this.introvideo.Location = new System.Drawing.Point(-120, 0);
            this.introvideo.Name = "introvideo";
            this.introvideo.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("introvideo.OcxState")));
            this.introvideo.Size = new System.Drawing.Size(925, 713);
            this.introvideo.TabIndex = 25;
            this.introvideo.PlayStateChange += new AxWMPLib._WMPOCXEvents_PlayStateChangeEventHandler(this.introvideo_PlayStateChange);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(684, 661);
            this.Controls.Add(this.introvideo);
            this.Controls.Add(this.welcome);
            this.Controls.Add(this.enter);
            this.Controls.Add(this.intro);
            this.Controls.Add(this.easy);
            this.Controls.Add(this.normal);
            this.Controls.Add(this.hard);
            this.Controls.Add(this.insane);
            this.Controls.Add(this.diff_bg);
            this.Controls.Add(this.gameover);
            this.Controls.Add(this.pause);
            this.Controls.Add(this.resume);
            this.Controls.Add(this.restart_btn);
            this.Controls.Add(this.lblscore);
            this.Controls.Add(this.bullet_logo);
            this.Controls.Add(this.lblnuke);
            this.Controls.Add(this.player);
            this.Controls.Add(this.menubtn);
            this.Controls.Add(this.ship3);
            this.Controls.Add(this.ship2);
            this.Controls.Add(this.ship1);
            this.Controls.Add(this.nuke_logo);
            this.Controls.Add(this.targetpoint);
            this.Controls.Add(this.star1);
            this.Controls.Add(this.star2);
            this.MaximumSize = new System.Drawing.Size(700, 700);
            this.MinimumSize = new System.Drawing.Size(700, 700);
            this.Name = "Form1";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.welcome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.intro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.easy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.normal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.insane)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.diff_bg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gameover)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pause)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.resume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.restart_btn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuke_logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bullet_logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.menubtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ship3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ship2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ship1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.targetpoint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.star1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.star2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.introvideo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox star2;
        private System.Windows.Forms.PictureBox star1;
        private System.Windows.Forms.PictureBox ship1;
        private System.Windows.Forms.PictureBox ship2;
        private System.Windows.Forms.PictureBox ship3;
        private System.Windows.Forms.PictureBox player;
        private System.Windows.Forms.Label lblscore;
        private System.Windows.Forms.PictureBox gameover;
        private System.Windows.Forms.PictureBox menubtn;
        private System.Windows.Forms.PictureBox enter;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox intro;
        private System.Windows.Forms.PictureBox diff_bg;
        private System.Windows.Forms.PictureBox easy;
        private System.Windows.Forms.PictureBox hard;
        private System.Windows.Forms.PictureBox normal;
        private System.Windows.Forms.PictureBox insane;
        private System.Windows.Forms.PictureBox pause;
        private System.Windows.Forms.PictureBox targetpoint;
        private System.Windows.Forms.PictureBox resume;
        private System.Windows.Forms.PictureBox restart_btn;
        private System.Windows.Forms.PictureBox welcome;
        private System.Windows.Forms.PictureBox powerup;
        private System.Windows.Forms.Label lblnuke;
        private System.Windows.Forms.PictureBox nuke_logo;
        private System.Windows.Forms.PictureBox bullet_logo;
        private AxWMPLib.AxWindowsMediaPlayer introvideo;
    }
}

