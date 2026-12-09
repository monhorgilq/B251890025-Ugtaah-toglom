using System.Drawing;
using System.Windows.Forms;

namespace HangmanGame
{
    partial class NevtrehForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelgarchig1 = new Label();
            buttonadmin1 = new Button();
            buttonuser1 = new Button();
            SuspendLayout();
            // 
            // labelgarchig1
            // 
            labelgarchig1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            labelgarchig1.ForeColor = Color.FromArgb(251, 191, 36);
            labelgarchig1.Location = new Point(200, 154);
            labelgarchig1.Name = "labelgarchig1";
            labelgarchig1.Size = new Size(619, 95);
            labelgarchig1.TabIndex = 0;
            labelgarchig1.Text = "ҮГ ТААХ ТОГЛООМ";
            labelgarchig1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonadmin1
            // 
            buttonadmin1.BackColor = Color.FromArgb(13, 148, 136);
            buttonadmin1.FlatAppearance.BorderSize = 0;
            buttonadmin1.FlatStyle = FlatStyle.Flat;
            buttonadmin1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            buttonadmin1.ForeColor = Color.White;
            buttonadmin1.Location = new Point(377, 330);
            buttonadmin1.Name = "buttonadmin1";
            buttonadmin1.Size = new Size(270, 81);
            buttonadmin1.TabIndex = 1;
            buttonadmin1.Text = "Админ";
            buttonadmin1.UseVisualStyleBackColor = false;
            buttonadmin1.Click += buttonadmin1_Click;
            // 
            // buttonuser1
            // 
            buttonuser1.BackColor = Color.FromArgb(13, 148, 136);
            buttonuser1.FlatAppearance.BorderSize = 0;
            buttonuser1.FlatStyle = FlatStyle.Flat;
            buttonuser1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            buttonuser1.ForeColor = Color.White;
            buttonuser1.Location = new Point(377, 440);
            buttonuser1.Name = "buttonuser1";
            buttonuser1.Size = new Size(270, 81);
            buttonuser1.TabIndex = 2;
            buttonuser1.Text = "Хэрэглэгч";
            buttonuser1.UseVisualStyleBackColor = false;
            buttonuser1.Click += buttonuser1_Click;
            // 
            // NevtrehForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(30, 41, 59);
            ClientSize = new Size(1024, 768);
            Controls.Add(labelgarchig1);
            Controls.Add(buttonadmin1);
            Controls.Add(buttonuser1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "NevtrehForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Хангман";
            ResumeLayout(false);
        }

        private Label labelgarchig1;
        private Button buttonadmin1;
        private Button buttonuser1;
    }
}