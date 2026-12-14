namespace BombEscape
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pbBomb1 = new PictureBox();
            pbBomb2 = new PictureBox();
            pbLeft = new PictureBox();
            pbRight = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            ((System.ComponentModel.ISupportInitialize)pbBomb1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBomb2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbRight).BeginInit();
            SuspendLayout();
            // 
            // pbBomb1
            // 
            pbBomb1.Image = (Image)resources.GetObject("pbBomb1.Image");
            pbBomb1.Location = new Point(128, 56);
            pbBomb1.Name = "pbBomb1";
            pbBomb1.Size = new Size(55, 62);
            pbBomb1.SizeMode = PictureBoxSizeMode.Zoom;
            pbBomb1.TabIndex = 0;
            pbBomb1.TabStop = false;
            // 
            // pbBomb2
            // 
            pbBomb2.Image = (Image)resources.GetObject("pbBomb2.Image");
            pbBomb2.Location = new Point(282, 56);
            pbBomb2.Name = "pbBomb2";
            pbBomb2.Size = new Size(60, 62);
            pbBomb2.SizeMode = PictureBoxSizeMode.Zoom;
            pbBomb2.TabIndex = 1;
            pbBomb2.TabStop = false;
            // 
            // pbLeft
            // 
            pbLeft.Image = (Image)resources.GetObject("pbLeft.Image");
            pbLeft.Location = new Point(156, 540);
            pbLeft.Name = "pbLeft";
            pbLeft.Size = new Size(88, 62);
            pbLeft.SizeMode = PictureBoxSizeMode.Zoom;
            pbLeft.TabIndex = 2;
            pbLeft.TabStop = false;
            // 
            // pbRight
            // 
            pbRight.Image = (Image)resources.GetObject("pbRight.Image");
            pbRight.Location = new Point(250, 540);
            pbRight.Name = "pbRight";
            pbRight.Size = new Size(92, 62);
            pbRight.SizeMode = PictureBoxSizeMode.Zoom;
            pbRight.TabIndex = 3;
            pbRight.TabStop = false;
            // 
            // timer1
            // 
            timer1.Interval = 50;
            timer1.Tick += timer1_Tick;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(31, 23);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(88, 25);
            lblScore.TabIndex = 4;
            lblScore.Text = "Addim: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 673);
            Controls.Add(lblScore);
            Controls.Add(pbRight);
            Controls.Add(pbLeft);
            Controls.Add(pbBomb2);
            Controls.Add(pbBomb1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)pbBomb1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBomb2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbRight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbBomb1;
        private PictureBox pbBomb2;
        private PictureBox pbLeft;
        private PictureBox pbRight;
        private System.Windows.Forms.Timer timer1;
        private Label lblScore;
    }
}
