namespace paint
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Height = 60;
            this.panel1.BackColor = System.Drawing.Color.LightGray;

            this.button1.Location = new System.Drawing.Point(10, 12);
            this.button1.Size = new System.Drawing.Size(100, 35);
            this.button1.Text = "Düzbucaqlı";
            this.button1.Enabled = true;
            this.button1.Visible = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            this.button2.Location = new System.Drawing.Point(120, 12);
            this.button2.Size = new System.Drawing.Size(100, 35);
            this.button2.Text = "Ellips";
            this.button2.Enabled = true;
            this.button2.Visible = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);

            this.label1.Location = new System.Drawing.Point(240, 20);
            this.label1.Text = "Rəng:";
            this.label1.AutoSize = true;

            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Location = new System.Drawing.Point(290, 16);
            this.comboBox1.Size = new System.Drawing.Size(110, 21);
            this.comboBox1.Enabled = true;
            this.comboBox1.Visible = true;
            this.comboBox1.Items.AddRange(new object[] { "Qara", "Qırmızı", "Yaşıl", "Mavi", "Sarı", "Narıncı" });
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);

            this.checkBox1.Location = new System.Drawing.Point(420, 18);
            this.checkBox1.Text = "Doldur";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Enabled = true;
            this.checkBox1.Visible = true;

            this.button3.Location = new System.Drawing.Point(520, 12);
            this.button3.Size = new System.Drawing.Size(100, 35);
            this.button3.Text = "Təmizlə";
            this.button3.Enabled = true;
            this.button3.Visible = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);

            this.button4.Location = new System.Drawing.Point(630, 12);
            this.button4.Size = new System.Drawing.Size(120, 35);
            this.button4.Text = "Yadda saxla";
            this.button4.Enabled = true;
            this.button4.Visible = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);

            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button4);

            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);

            this.ClientSize = new System.Drawing.Size(900, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.Text = "Paint";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Load += new System.EventHandler(this.Form1_Load);

            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

