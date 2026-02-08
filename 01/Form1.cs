using static System.Windows.Forms.DataFormats;

namespace _01
{
    public partial class Form1 : Form
    {
        private List<string> trailers = new List<string>
        {
            @"C:\Users\ella joy bodonia\OneDrive\Attachments\Videos for EP\\1.mp4",
            @"C:\Users\ella joy bodonia\OneDrive\Attachments\Videos for EP\\2.mp4",
            @"C:\Users\ella joy bodonia\OneDrive\Attachments\Videos for EP\\3.mp4",
            @"C:\Trailers\trailer4.mp4",
            @"C:\Trailers\trailer5.mp4",
            @"C:\Trailers\trailer6.mp4",
            @"C:\Trailers\trailer7.mp4",
            @"C:\Trailers\trailer8.mp4",
            @"C:\Trailers\trailer9.mp4",
            @"C:\Trailers\trailer10.mp4"
        };

        private int currentTrailerIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 20000;
            timer1.Tick += timer1_Tick;
            PlayTrailer();
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.uiMode = "none";
        }

        private void PlayTrailer()
        {
            if (currentTrailerIndex < trailers.Count)
            {
                axWindowsMediaPlayer1.URL = trailers[currentTrailerIndex];
                axWindowsMediaPlayer1.stretchToFit = true;
                timer1.Start();
            }
            else
            {
                currentTrailerIndex = 0;
                PlayTrailer();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            currentTrailerIndex++;
            PlayTrailer();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {

        }
        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Seat Seat = new Seat();
            Seat.Show();
            this.Hide();
        }
    }
}