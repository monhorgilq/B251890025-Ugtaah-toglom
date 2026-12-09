using System.Drawing;
using System.Windows.Forms;

namespace HangmanGame
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelgarchig1 = new Label();
            this.labelsedev1 = new Label();
            this.comboboxsedev1 = new ComboBox();
            this.labelug1 = new Label();
            this.textboxug1 = new TextBox();
            this.buttonnemeh1 = new Button();
            this.buttonbutsah1 = new Button();
            this.SuspendLayout();
            // labelgarchig1
            this.labelgarchig1.Location = new Point(242, 110);
            this.labelgarchig1.Name = "labelgarchig1";
            this.labelgarchig1.Size = new Size(540, 68);
            this.labelgarchig1.Text = "ҮГ НЭМЭХ";
            this.labelgarchig1.TextAlign = ContentAlignment.MiddleCenter;
            this.labelgarchig1.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            this.labelgarchig1.ForeColor = Color.FromArgb(251, 191, 36);
            // labelsedev1
            this.labelsedev1.Location = new Point(256, 230);
            this.labelsedev1.Name = "labelsedev1";
            this.labelsedev1.Size = new Size(513, 34);
            this.labelsedev1.Text = "Сэдвээ сонгоно уу:";
            this.labelsedev1.Font = new Font("Segoe UI", 16F);
            this.labelsedev1.ForeColor = Color.White;
            // comboboxsedev1
            this.comboboxsedev1.Location = new Point(256, 272);
            this.comboboxsedev1.Name = "comboboxsedev1";
            this.comboboxsedev1.Size = new Size(513, 41);
            this.comboboxsedev1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboboxsedev1.Font = new Font("Segoe UI", 16F);
            this.comboboxsedev1.Items.AddRange(new object[] { "Хоол", "Амьтан", "Монгол кино" });
            // labelug1
            this.labelug1.Location = new Point(256, 355);
            this.labelug1.Name = "labelug1";
            this.labelug1.Size = new Size(513, 34);
            this.labelug1.Text = "Нэмэх үгээ бичнэ үү:";
            this.labelug1.Font = new Font("Segoe UI", 16F);
            this.labelug1.ForeColor = Color.White;
            // textboxug1
            this.textboxug1.Location = new Point(256, 397);
            this.textboxug1.Name = "textboxug1";
            this.textboxug1.Size = new Size(513, 41);
            this.textboxug1.Font = new Font("Segoe UI", 16F);
            // buttonnemeh1
            this.buttonnemeh1.Location = new Point(256, 500);
            this.buttonnemeh1.Name = "buttonnemeh1";
            this.buttonnemeh1.Size = new Size(243, 68);
            this.buttonnemeh1.Text = "Нэмэх";
            this.buttonnemeh1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.buttonnemeh1.BackColor = Color.FromArgb(13, 148, 136);
            this.buttonnemeh1.ForeColor = Color.White;
            this.buttonnemeh1.FlatStyle = FlatStyle.Flat;
            this.buttonnemeh1.FlatAppearance.BorderSize = 0;
            this.buttonnemeh1.Click += new System.EventHandler(this.buttonnemeh1_Click);
            // buttonbutsah1
            this.buttonbutsah1.Location = new Point(526, 500);
            this.buttonbutsah1.Name = "buttonbutsah1";
            this.buttonbutsah1.Size = new Size(243, 68);
            this.buttonbutsah1.Text = "Буцах";
            this.buttonbutsah1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.buttonbutsah1.BackColor = Color.FromArgb(100, 116, 139);
            this.buttonbutsah1.ForeColor = Color.White;
            this.buttonbutsah1.FlatStyle = FlatStyle.Flat;
            this.buttonbutsah1.FlatAppearance.BorderSize = 0;
            this.buttonbutsah1.Click += new System.EventHandler(this.buttonbutsah1_Click);
            // AdminForm
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ClientSize = new Size(1024, 768);
            this.Controls.Add(this.labelgarchig1);
            this.Controls.Add(this.labelsedev1);
            this.Controls.Add(this.comboboxsedev1);
            this.Controls.Add(this.labelug1);
            this.Controls.Add(this.textboxug1);
            this.Controls.Add(this.buttonnemeh1);
            this.Controls.Add(this.buttonbutsah1);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Админ";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label labelgarchig1;
        private Label labelsedev1;
        private ComboBox comboboxsedev1;
        private Label labelug1;
        private TextBox textboxug1;
        private Button buttonnemeh1;
        private Button buttonbutsah1;
    }
}