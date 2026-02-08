using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _01
{
    public partial class Form3 : Form
    {
        private Panel separator;
        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load;
            guna2Panel1.Resize += guna2Panel1_Resize;
        }


        private void Form3_Load(object sender, EventArgs e)
        {

            guna2Panel1.Controls.Clear();


            Label foodLabel = new Label
            {
                Text = "Foods",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            guna2Panel1.Controls.Add(foodLabel);


            PictureBox popcornPic = new PictureBox
            {
                Image = LoadImage(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\popcorn.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(20, 60),
                Size = new Size(80, 80)
            };
            guna2Panel1.Controls.Add(popcornPic);

            Label popcornLabel = new Label
            {
                Text = "Popcorn",
                Location = new Point(110, 90),
                AutoSize = true
            };
            guna2Panel1.Controls.Add(popcornLabel);

            Guna.UI2.WinForms.Guna2NumericUpDown popcornQty = new Guna.UI2.WinForms.Guna2NumericUpDown
            {
                Location = new Point(200, 85),
                Size = new Size(80, 30),
                Minimum = 0,
                Maximum = 10,
                Value = 0
            };
            guna2Panel1.Controls.Add(popcornQty);


            PictureBox hotdogPic = new PictureBox
            {
                Image = LoadImage(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\hotdog.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(20, 160),
                Size = new Size(80, 80)
            };
            guna2Panel1.Controls.Add(hotdogPic);

            Label hotdogLabel = new Label
            {
                Text = "Hotdog",
                Location = new Point(110, 190),
                AutoSize = true
            };
            guna2Panel1.Controls.Add(hotdogLabel);

            Guna.UI2.WinForms.Guna2NumericUpDown hotdogQty = new Guna.UI2.WinForms.Guna2NumericUpDown
            {
                Location = new Point(200, 185),
                Size = new Size(80, 30),
                Minimum = 0,
                Maximum = 10,
                Value = 0
            };
            guna2Panel1.Controls.Add(hotdogQty);


            separator = new Panel
            {
                BackColor = Color.LightGray,
                Location = new Point(300, 0),
                Width = 2,
                Height = guna2Panel1.Height,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            guna2Panel1.Controls.Add(separator);


            Label drinksLabel = new Label
            {
                Text = "Drinks",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(320, 20),
                AutoSize = true
            };
            guna2Panel1.Controls.Add(drinksLabel);


            PictureBox sodaPic = new PictureBox
            {
                Image = LoadImage(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\soda.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(320, 60),
                Size = new Size(80, 80)
            };
            guna2Panel1.Controls.Add(sodaPic);

            Label sodaLabel = new Label
            {
                Text = "Soda",
                Location = new Point(410, 90),
                AutoSize = true
            };
            guna2Panel1.Controls.Add(sodaLabel);

            Guna.UI2.WinForms.Guna2NumericUpDown sodaQty = new Guna.UI2.WinForms.Guna2NumericUpDown
            {
                Location = new Point(480, 85),
                Size = new Size(80, 30),
                Minimum = 0,
                Maximum = 10,
                Value = 0
            };
            guna2Panel1.Controls.Add(sodaQty);

            // Juice
            PictureBox juicePic = new PictureBox
            {
                Image = LoadImage(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\juice.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(320, 160),
                Size = new Size(80, 80)
            };
            guna2Panel1.Controls.Add(juicePic);

            Label juiceLabel = new Label
            {
                Text = "Juice",
                Location = new Point(410, 190),
                AutoSize = true
            };
            guna2Panel1.Controls.Add(juiceLabel);

            Guna.UI2.WinForms.Guna2NumericUpDown juiceQty = new Guna.UI2.WinForms.Guna2NumericUpDown
            {
                Location = new Point(480, 185),
                Size = new Size(80, 30),
                Minimum = 0,
                Maximum = 10,
                Value = 0
            };
            guna2Panel1.Controls.Add(juiceQty);
        }


        private Image LoadImage(string path)
        {
            return File.Exists(path) ? Image.FromFile(path) : null;
        }


        private void guna2Panel1_Resize(object sender, EventArgs e)
        {
            if (separator != null)
            {
                separator.Height = guna2Panel1.Height;
            }
        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e) { }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Seat Seat = new Seat();
            Seat.Show();
            this.Hide();
        }
    }
}