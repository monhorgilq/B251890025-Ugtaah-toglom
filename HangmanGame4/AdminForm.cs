using System;
using System.Windows.Forms;

namespace HangmanGame
{
    public partial class AdminForm : Form
    {
        public AdminForm(Form umnuh)
        {
            InitializeComponent();
            this.FormClosed += (s, e) => umnuh.Show();
        }

        private void buttonnemeh1_Click(object sender, EventArgs e)
        {
            if (comboboxsedev1.SelectedIndex < 0)
            {
                MessageBox.Show("Сэдвээ сонгоно уу!");
                return;
            }
            string ug = textboxug1.Text.Trim().ToUpper();
            if (ug == "")
            {
                MessageBox.Show("Үгээ бичнэ үү!");
                return;
            }
            try
            {
                Db.UgNemeh(ug, comboboxsedev1.Text);
                MessageBox.Show("Үг амжилттай нэмэгдлээ!");
                textboxug1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        private void buttonbutsah1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}