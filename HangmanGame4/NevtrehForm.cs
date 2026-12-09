using System;
using System.Windows.Forms;

namespace HangmanGame
{
    public partial class NevtrehForm : Form
    {
        public NevtrehForm()
        {
            InitializeComponent();
        }

        private void buttonadmin1_Click(object sender, EventArgs e)
        {
            new AdminForm(this).Show();
            this.Hide();
        }

        private void buttonuser1_Click(object sender, EventArgs e)
        {
            new HereglegchForm(this).Show();
            this.Hide();
        }
    }
}