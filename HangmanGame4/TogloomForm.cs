using System;
using System.Drawing;
using System.Windows.Forms;

namespace HangmanGame
{
    public partial class ToglooForm : Form
    {
        const string Usgud = "АБВГДЕЁЖЗИЙКЛМНОӨПРСТУҮФХЦЧШЩЪЫЬЭЮЯ";
        const int Hyzgaar = 7;

        string ner, sedev, ug;
        string taasanUsgud = "";
        int buruu = 0;

        public ToglooForm(Form umnuh, string ner, string sedev)
        {
            InitializeComponent();
            this.ner = ner;
            this.sedev = sedev;
            this.FormClosed += (s, e) => umnuh.Show();
        }

        private void ToglooForm_Load(object sender, EventArgs e)
        {
            labeltogloh1.Text = "Тоглогч: " + ner;
            labelsedev1.Text = "Сэдэв: " + sedev;

            try
            {
                ug = Db.JuramUg(sedev);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өгөгдлийн сантай холбогдож чадсангүй: " + ex.Message);
                this.Close();
                return;
            }

            if (ug == null)
            {
                MessageBox.Show("Энэ сэдэвт үг алга байна!");
                this.Close();
                return;
            }

            UsegButtonUusgeh();
            UgShinechleh();
        }

        private void UsegButtonUusgeh()
        {
            for (int i = 0; i < Usgud.Length; i++)
            {
                Button b = new Button();
                b.Text = Usgud[i].ToString();
                b.Size = new Size(58, 70);
                b.Location = new Point((i % 7) * 66, (i / 7) * 80);
                b.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                b.BackColor = Color.FromArgb(13, 148, 136);
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Click += UsegDarlaa;
                panelusgud1.Controls.Add(b);
            }
        }

        private bool UgShinechleh()
        {
            string haruulah = "";
            bool buten = true;
            foreach (char c in ug)
            {
                if (c == ' ')
                {
                    haruulah += "   ";
                }
                else if (taasanUsgud.Contains(c.ToString()))
                {
                    haruulah += c + " ";
                }
                else
                {
                    haruulah += "_ ";
                    buten = false;
                }
            }
            labelug1.Text = haruulah;
            return buten;
        }

        private void UsegDarlaa(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            b.Enabled = false;
            b.BackColor = Color.FromArgb(71, 85, 105);

            if (ug.Contains(b.Text))
            {
                taasanUsgud += b.Text;
                if (UgShinechleh())
                {
                    MessageBox.Show("Баяр хүргэе, " + ner + "! Та хожлоо!");
                    this.Close();
                }
            }
            else
            {
                buruu++;
                panelzuraas1.Invalidate();
                if (buruu >= Hyzgaar)
                {
                    MessageBox.Show("Хожигдлоо! Зөв хариулт: " + ug);
                    this.Close();
                }
            }
        }

        private void panelzuraas1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.ScaleTransform(panelzuraas1.Width / 260f, panelzuraas1.Height / 300f);

            using (Pen mod = new Pen(Color.FromArgb(180, 120, 60), 6))
            using (Pen biy = new Pen(Color.White, 4))
            {

                g.DrawLine(mod, 20, 280, 180, 280);
                g.DrawLine(mod, 60, 280, 60, 20);
                g.DrawLine(mod, 60, 20, 160, 20);

                if (buruu >= 1) g.DrawLine(biy, 160, 20, 160, 60);
                if (buruu >= 2) g.DrawEllipse(biy, 135, 60, 50, 50);
                if (buruu >= 3) g.DrawLine(biy, 160, 110, 160, 190);
                if (buruu >= 4) g.DrawLine(biy, 160, 130, 125, 165);
                if (buruu >= 5) g.DrawLine(biy, 160, 130, 195, 165);
                if (buruu >= 6) g.DrawLine(biy, 160, 190, 130, 240);
                if (buruu >= 7) g.DrawLine(biy, 160, 190, 190, 240);
            }
        }

        private void buttonbutsah1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}