using System.Drawing;
using System.Windows.Forms;

namespace HangmanGame
{
    partial class HereglegchForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelner1 = new Label();
            textboxner1 = new TextBox();
            labelsedev1 = new Label();
            buttonhool1 = new Button();
            buttonamitan1 = new Button();
            buttonkino1 = new Button();
            buttonbutsah1 = new Button();
            SuspendLayout();
            // 
            // labelner1
            // 
            labelner1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            labelner1.ForeColor = Color.FromArgb(251, 191, 36);
            labelner1.Location = new Point(256, 90);
            labelner1.Name = "labelner1";
            labelner1.Size = new Size(513, 41);
            labelner1.TabIndex = 0;
            labelner1.Text = "Нэрээ оруулна уу:";
            // 
            // textboxner1
            // 
            textboxner1.Font = new Font("Segoe UI", 19F);
            textboxner1.Location = new Point(256, 140);
            textboxner1.Name = "textboxner1";
            textboxner1.Size = new Size(513, 50);
            textboxner1.TabIndex = 1;
            // 
            // labelsedev1
            // 
            labelsedev1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            labelsedev1.ForeColor = Color.FromArgb(251, 191, 36);
            labelsedev1.Location = new Point(256, 240);
            labelsedev1.Name = "labelsedev1";
            labelsedev1.Size = new Size(513, 41);
            labelsedev1.TabIndex = 2;
            labelsedev1.Text = "Сэдвээ сонгоно уу:";
            // 
            // buttonhool1
            // 
            buttonhool1.BackColor = Color.FromArgb(13, 148, 136);
            buttonhool1.FlatAppearance.BorderSize = 0;
            buttonhool1.FlatStyle = FlatStyle.Flat;
            buttonhool1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            buttonhool1.ForeColor = Color.White;
            buttonhool1.Location = new Point(310, 305);
            buttonhool1.Name = "buttonhool1";
            buttonhool1.Size = new Size(405, 68);
            buttonhool1.TabIndex = 3;
            buttonhool1.Text = "Хоол ";
            buttonhool1.UseVisualStyleBackColor = false;
            buttonhool1.Click += buttonhool1_Click;
            // 
            // buttonamitan1
            // 
            buttonamitan1.BackColor = Color.FromArgb(13, 148, 136);
            buttonamitan1.FlatAppearance.BorderSize = 0;
            buttonamitan1.FlatStyle = FlatStyle.Flat;
            buttonamitan1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            buttonamitan1.ForeColor = Color.White;
            buttonamitan1.Location = new Point(310, 395);
            buttonamitan1.Name = "buttonamitan1";
            buttonamitan1.Size = new Size(405, 68);
            buttonamitan1.TabIndex = 4;
            buttonamitan1.Text = "Амьтан ";
            buttonamitan1.UseVisualStyleBackColor = false;
            buttonamitan1.Click += buttonamitan1_Click;
            // 
            // buttonkino1
            // 
            buttonkino1.BackColor = Color.FromArgb(13, 148, 136);
            buttonkino1.FlatAppearance.BorderSize = 0;
            buttonkino1.FlatStyle = FlatStyle.Flat;
            buttonkino1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            buttonkino1.ForeColor = Color.White;
            buttonkino1.Location = new Point(310, 485);
            buttonkino1.Name = "buttonkino1";
            buttonkino1.Size = new Size(405, 68);
            buttonkino1.TabIndex = 5;
            buttonkino1.Text = "Монгол кино ";
            buttonkino1.UseVisualStyleBackColor = false;
            buttonkino1.Click += buttonkino1_Click;
            // 
            // buttonbutsah1
            // 
            buttonbutsah1.BackColor = Color.FromArgb(100, 116, 139);
            buttonbutsah1.FlatAppearance.BorderSize = 0;
            buttonbutsah1.FlatStyle = FlatStyle.Flat;
            buttonbutsah1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            buttonbutsah1.ForeColor = Color.White;
            buttonbutsah1.Location = new Point(310, 600);
            buttonbutsah1.Name = "buttonbutsah1";
            buttonbutsah1.Size = new Size(405, 61);
            buttonbutsah1.TabIndex = 6;
            buttonbutsah1.Text = "Буцах";
            buttonbutsah1.UseVisualStyleBackColor = false;
            buttonbutsah1.Click += buttonbutsah1_Click;
            // 
            // HereglegchForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(30, 41, 59);
            ClientSize = new Size(1024, 768);
            Controls.Add(labelner1);
            Controls.Add(textboxner1);
            Controls.Add(labelsedev1);
            Controls.Add(buttonhool1);
            Controls.Add(buttonamitan1);
            Controls.Add(buttonkino1);
            Controls.Add(buttonbutsah1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "HereglegchForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Хэрэглэгч";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelner1;
        private TextBox textboxner1;
        private Label labelsedev1;
        private Button buttonhool1;
        private Button buttonamitan1;
        private Button buttonkino1;
        private Button buttonbutsah1;
    }
}