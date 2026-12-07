using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace paint
{
    public partial class Form1 : Form
    {
        private Bitmap bmp;
        private Point start;
        private bool drawing = false;
        private string shape = "rect";
        private Color color = Color.Black;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel1.BringToFront();

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;
            if (w == 0)
            {
                w = 900;
            }
            if (h == 0)
            {
                h = 540;
            }

            bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
            }
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            pictureBox1.Image = bmp;
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            shape = "rect";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            shape = "ellipse";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                return;
            }
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
            }
            pictureBox1.Refresh();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                return;
            }
            SaveFileDialog sv = new SaveFileDialog();
            sv.Filter = "PNG Image|*.png|JPEG Image|*.jpg";

            if (sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;
                if (sv.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }
                bmp.Save(sv.FileName, format);
                MessageBox.Show("Şəkil yadda saxlanıldı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                color = Color.Black;
            }
            if (comboBox1.SelectedIndex == 1)
            {
                color = Color.Red;
            }
            if (comboBox1.SelectedIndex == 2)
            {
                color = Color.Green;
            }
            if (comboBox1.SelectedIndex == 3)
            {
                color = Color.Blue;
            }
            if (comboBox1.SelectedIndex == 4)
            {
                color = Color.Gold;
            }
            if (comboBox1.SelectedIndex == 5)
            {
                color = Color.Orange;
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (bmp == null)
            {
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                start = e.Location;
                drawing = true;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (bmp == null)
            {
                return;
            }
            if (drawing)
            {
                Bitmap copy = new Bitmap(bmp);
                using (Graphics g = Graphics.FromImage(copy))
                {
                    Rectangle r = GetRect(start, e.Location);
                    if (checkBox1.Checked)
                    {
                        using (SolidBrush brush = new SolidBrush(color))
                        {
                            if (shape == "rect")
                            {
                                g.FillRectangle(brush, r);
                            }
                            else
                            {
                                g.FillEllipse(brush, r);
                            }
                        }
                    }
                    else
                    {
                        using (Pen pen = new Pen(color, 3))
                        {
                            if (shape == "rect")
                            {
                                g.DrawRectangle(pen, r);
                            }
                            else
                            {
                                g.DrawEllipse(pen, r);
                            }
                        }
                    }
                }
                Image oldImage = pictureBox1.Image;
                pictureBox1.Image = copy;
                if (oldImage != bmp && oldImage != null)
                {
                    oldImage.Dispose();
                }
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (bmp == null)
            {
                return;
            }
            if (drawing)
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    Rectangle r = GetRect(start, e.Location);
                    if (checkBox1.Checked)
                    {
                        using (SolidBrush brush = new SolidBrush(color))
                        {
                            if (shape == "rect")
                            {
                                g.FillRectangle(brush, r);
                            }
                            else
                            {
                                g.FillEllipse(brush, r);
                            }
                        }
                    }
                    else
                    {
                        using (Pen pen = new Pen(color, 3))
                        {
                            if (shape == "rect")
                            {
                                g.DrawRectangle(pen, r);
                            }
                            else
                            {
                                g.DrawEllipse(pen, r);
                            }
                        }
                    }
                }
                drawing = false;
                Image oldImage = pictureBox1.Image;
                pictureBox1.Image = bmp;
                if (oldImage != bmp && oldImage != null)
                {
                    oldImage.Dispose();
                }
            }
        }

        private Rectangle GetRect(Point a, Point b)
        {
            int x = Math.Min(a.X, b.X);
            int y = Math.Min(a.Y, b.Y);
            int w = Math.Abs(a.X - b.X);
            int h = Math.Abs(a.Y - b.Y);
            return new Rectangle(x, y, w, h);
        }
    }
}
