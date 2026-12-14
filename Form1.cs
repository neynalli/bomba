namespace BombEscape
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int step = 0;
        int bombSpeed = 10;
        const int manSpeed = 20;
        public Form1()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NewGame();
        }
        void NewGame()
        {
            step = 0;
            lblScore.Text = "Addim: 0";
            ResetBomb(pbBomb1);
            ResetBomb(pbBomb2);

            pbLeft.Visible = false;
            pbRight.Visible = false;
            pbLeft.Top = this.ClientSize.Height - pbLeft.Height - 5;
            pbRight.Top = pbLeft.Top;
            pbLeft.Left = (this.ClientSize.Width - pbLeft.Width) / 2;
            pbRight.Left = pbLeft.Left;

            timer1.Start();
        }
        void ResetBomb(PictureBox bomb)
        {
            bomb.Top = -bomb.Height;
            bomb.Left = rnd.Next(0, this.ClientSize.Width - bomb.Width);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                pbLeft.Left = pbRight.Left - manSpeed;
                if (pbLeft.Left < 0) pbLeft.Left = 0;

                pbRight.Left = pbLeft.Left;
                pbLeft.Visible = true;
                pbRight.Visible = false;
            }
            else if (e.KeyCode == Keys.Right)
            {
                pbRight.Left = pbLeft.Left + manSpeed;
                if (pbRight.Left > this.ClientSize.Width - pbRight.Width)
                    pbRight.Left = this.ClientSize.Width - pbRight.Width; // sağdan çıxmasın

                pbLeft.Left = pbRight.Left;
                pbRight.Visible = true;
                pbLeft.Visible = false;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
            {
                pbLeft.Visible = false;
                pbRight.Visible = false;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            MoveBomb(pbBomb1);
            MoveBomb(pbBomb2);
        }
        void MoveBomb(PictureBox bomb)
        {
            bomb.Top += bombSpeed;

            
            PictureBox man = pbLeft.Visible ? pbLeft : pbRight;
            if (man.Visible && bomb.Bounds.IntersectsWith(man.Bounds))
            {
                GameOver();
                return;
            }

           
            if (bomb.Top > this.ClientSize.Height)
            {
                step++;
                lblScore.Text = "Addim: " + step;
                ResetBomb(bomb);
            }
            void GameOver()
            {
                timer1.Stop();

                MessageBox.Show("Oyun bitdi. Sizin nəticə: " + step, "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult d = MessageBox.Show("Yeni oyun başlasınmı?", "Məlumat",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (d == DialogResult.Yes)
                    NewGame();
                else
                    Application.Exit();
            }
        }
    }
}
