using System.Drawing;
using System.Windows.Forms;

namespace HangmanGame
{
    partial class ToglooForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labeltogloh1 = new Label();
            this.labelsedev1 = new Label();
            this.buttonbutsah1 = new Button();
            this.panelzuraas1 = new Panel();
            this.labelug1 = new Label();
            this.panelusgud1 = new Panel();
            this.SuspendLayout();
            // labeltogloh1
            this.labeltogloh1.Location = new Point(30, 25);
            this.labeltogloh1.Name = "labeltogloh1";
            this.labeltogloh1.Size = new Size(540, 41);
            this.labeltogloh1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.labeltogloh1.ForeColor = Color.White;
            // labelsedev1
            this.labelsedev1.Location = new Point(30, 70);
            this.labelsedev1.Name = "labelsedev1";
            this.labelsedev1.Size = new Size(540, 41);
            this.labelsedev1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.labelsedev1.ForeColor = Color.FromArgb(251, 191, 36);
            // buttonbutsah1
            this.buttonbutsah1.Location = new Point(859, 25);
            this.buttonbutsah1.Name = "buttonbutsah1";
            this.buttonbutsah1.Size = new Size(135, 54);
            this.buttonbutsah1.Text = "Буцах";
            this.buttonbutsah1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.buttonbutsah1.BackColor = Color.FromArgb(100, 116, 139);
            this.buttonbutsah1.ForeColor = Color.White;
            this.buttonbutsah1.FlatStyle = FlatStyle.Flat;
            this.buttonbutsah1.FlatAppearance.BorderSize = 0;
            this.buttonbutsah1.Click += new System.EventHandler(this.buttonbutsah1_Click);
            // panelzuraas1 (дүүжлэх зураг энд зурагдана)
            this.panelzuraas1.Location = new Point(30, 150);
            this.panelzuraas1.Name = "panelzuraas1";
            this.panelzuraas1.Size = new Size(468, 540);
            this.panelzuraas1.BackColor = Color.FromArgb(15, 23, 42);
            this.panelzuraas1.Paint += new PaintEventHandler(this.panelzuraas1_Paint);
            // labelug1 (_ _ _ гэж харагдах үг)
            this.labelug1.Location = new Point(530, 150);
            this.labelug1.Name = "labelug1";
            this.labelug1.Size = new Size(464, 108);
            this.labelug1.Font = new Font("Consolas", 22F, FontStyle.Bold);
            this.labelug1.ForeColor = Color.FromArgb(251, 191, 36);
            this.labelug1.BackColor = Color.FromArgb(15, 23, 42);
            this.labelug1.TextAlign = ContentAlignment.MiddleCenter;
            // panelusgud1 (35 товч энд үүснэ)
            this.panelusgud1.Location = new Point(530, 290);
            this.panelusgud1.Name = "panelusgud1";
            this.panelusgud1.Size = new Size(464, 400);
            // ToglooForm
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ClientSize = new Size(1024, 768);
            this.Controls.Add(this.labeltogloh1);
            this.Controls.Add(this.labelsedev1);
            this.Controls.Add(this.buttonbutsah1);
            this.Controls.Add(this.panelzuraas1);
            this.Controls.Add(this.labelug1);
            this.Controls.Add(this.panelusgud1);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ToglooForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Хангман";
            this.Load += new System.EventHandler(this.ToglooForm_Load);
            this.ResumeLayout(false);
        }

        private Label labeltogloh1;
        private Label labelsedev1;
        private Button buttonbutsah1;
        private Panel panelzuraas1;
        private Label labelug1;
        private Panel panelusgud1;
    }
}