using System;
using System.Collections.Generic;
using System.Drawing;       
using System.IO;           
using System.Windows.Forms;

namespace _01
{
    public partial class Form2 : Form
    {

        public class Movie
        {
            public Image Poster { get; set; }
            public string Title { get; set; }
            public string Genre { get; set; }
            public string Year { get; set; }
        }


        private Image LoadPoster(string path)
        {
            return File.Exists(path) ? Image.FromFile(path) : null;

        }


        private List<Movie> movies = new List<Movie>
        {
            new Movie { Poster = null, Title = "Funny Nights", Genre = "Comedy", Year = "2020" },
            new Movie { Poster = null, Title = "Action Blast", Genre = "Action", Year = "2021" },
            new Movie { Poster = null, Title = "Scary Shadows", Genre = "Horror", Year = "2019" },
            new Movie { Poster = null, Title = "Romantic Dreams", Genre = "Romance", Year = "2022" }
        };

        public Form2()
        {
            InitializeComponent();

            this.Load += Form2_Load;
            guna2ComboBox1.SelectedIndexChanged += guna2ComboBox1_SelectedIndexChanged;
        }


        private void Form2_Load(object sender, EventArgs e)
        {

            movies[0].Poster = LoadPoster(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\p1.jpg");
            movies[1].Poster = LoadPoster(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\p2.jpg");
            movies[2].Poster = LoadPoster(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\p3.jpg");
            movies[3].Poster = LoadPoster(@"C:\Users\ella joy bodonia\OneDrive\Attachments\Pic\p4.jpg");

            guna2DataGridView1.AutoGenerateColumns = false;
            guna2DataGridView1.DataSource = movies;


            guna2DataGridView1.Columns.Clear();

            DataGridViewImageColumn posterCol = new DataGridViewImageColumn
            {
                DataPropertyName = "Poster",
                HeaderText = "",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 200
            };
            guna2DataGridView1.Columns.Add(posterCol);

            guna2DataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Title",
                HeaderText = "Title"
            });


            guna2DataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Genre",
                HeaderText = "Genre"
            });


            guna2DataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Year",
                HeaderText = "Year"
            });


            guna2ComboBox1.Items.Clear();
            guna2ComboBox1.Items.AddRange(new[] { "All", "Comedy", "Action", "Horror", "Romance" });
            guna2ComboBox1.SelectedIndex = 0;


            this.BeginInvoke(new Action(() => StyleGrid()));
        }


        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2ComboBox1.SelectedItem == null)
                return;

            string selectedGenre = guna2ComboBox1.SelectedItem.ToString();

            if (selectedGenre == "All")
                guna2DataGridView1.DataSource = movies;
            else
                guna2DataGridView1.DataSource = movies.FindAll(m => m.Genre == selectedGenre);


            StyleGrid();
        }


        private void guna2GradientPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }


        private void StyleGrid()
        {
            int size = 200;

            guna2DataGridView1.RowTemplate.Height = size;
            guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            guna2DataGridView1.ColumnHeadersVisible = false;
            guna2DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;


            guna2DataGridView1.ReadOnly = true;
            guna2DataGridView1.AllowUserToAddRows = false;
            guna2DataGridView1.AllowUserToDeleteRows = false;
            guna2DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


            if (guna2DataGridView1.Columns.Count > 0 && guna2DataGridView1.Columns[0] is DataGridViewImageColumn posterCol)
            {
                posterCol.Width = size;
                posterCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }


            guna2DataGridView1.ScrollBars = ScrollBars.Both;
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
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