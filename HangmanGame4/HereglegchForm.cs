using System;
using System.Windows.Forms;

namespace HangmanGame
{
    public partial class HereglegchForm : Form
    {
        public HereglegchForm(Form umnuh)
        {
            InitializeComponent();
            this.FormClosed += (s, e) => umnuh.Show();
        }

        private void SedevSongoh(string sedev)
        {
            string ner = textboxner1.Text.Trim();
            if (ner == "")
            {
                MessageBox.Show("Нэрээ оруулна уу!");
                return;
            }
            new ToglooForm(this, ner, sedev).Show();
            this.Hide();
        }

        private void buttonhool1_Click(object sender, EventArgs e) { SedevSongoh("Хоол"); }
        private void buttonamitan1_Click(object sender, EventArgs e) { SedevSongoh("Амьтан"); }
        private void buttonkino1_Click(object sender, EventArgs e) { SedevSongoh("Монгол кино"); }

        private void buttonbutsah1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}