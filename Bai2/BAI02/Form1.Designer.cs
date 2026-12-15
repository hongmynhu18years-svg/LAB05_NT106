using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BAI04
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label label1;
        private Label label2;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTotal;
        private Label lblRecent;
        private ListView lvEmails;
        private ColumnHeader colEmail;
        private ColumnHeader colFrom;
        private ColumnHeader colTime;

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
            this.label1 = new Label();
            this.label2 = new Label();
            this.txtEmail = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblTotal = new Label();
            this.lblRecent = new Label();
            this.lvEmails = new ListView();
            this.colEmail = new ColumnHeader();
            this.colFrom = new ColumnHeader();
            this.colTime = new ColumnHeader();
            this.SuspendLayout();

            // label1: Email
            this.label1.AutoSize = true;
            this.label1.BackColor = Color.Transparent;
            this.label1.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.label1.ForeColor = Color.FromArgb(0, 245, 255);
            this.label1.Location = new Point(24, 26);
            this.label1.Name = "label1";
            this.label1.Size = new Size(64, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Email:";

            // label2: Password
            this.label2.AutoSize = true;
            this.label2.BackColor = Color.Transparent;
            this.label2.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.label2.ForeColor = Color.FromArgb(255, 79, 163);
            this.label2.Location = new Point(24, 65);
            this.label2.Name = "label2";
            this.label2.Size = new Size(96, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password:";

            // txtEmail
            this.txtEmail.BackColor = Color.FromArgb(16, 24, 48);
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.Font = new Font("Consolas", 10F);
            this.txtEmail.ForeColor = Color.FromArgb(224, 247, 255);
            this.txtEmail.Location = new Point(128, 23);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(330, 26);
            this.txtEmail.TabIndex = 2;

            // txtPassword
            this.txtPassword.BackColor = Color.FromArgb(16, 24, 48);
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.Font = new Font("Consolas", 10F);
            this.txtPassword.ForeColor = Color.FromArgb(255, 182, 217);
            this.txtPassword.Location = new Point(128, 62);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new Size(330, 26);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;

            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(24, 34, 68);
            this.btnLogin.FlatAppearance.BorderColor = Color.FromArgb(255, 79, 163);
            this.btnLogin.FlatAppearance.BorderSize = 2;
            this.btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 24, 68);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Consolas", 11F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.FromArgb(0, 245, 255);
            this.btnLogin.Location = new Point(482, 23);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(208, 65);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = Color.Transparent;
            this.lblTotal.Font = new Font("Consolas", 10F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(0, 245, 255);
            this.lblTotal.Location = new Point(24, 110);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new Size(88, 19);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total: 0";

            // lblRecent
            this.lblRecent.AutoSize = true;
            this.lblRecent.BackColor = Color.Transparent;
            this.lblRecent.Font = new Font("Consolas", 10F, FontStyle.Bold);
            this.lblRecent.ForeColor = Color.FromArgb(255, 79, 163);
            this.lblRecent.Location = new Point(185, 110);
            this.lblRecent.Name = "lblRecent";
            this.lblRecent.Size = new Size(96, 19);
            this.lblRecent.TabIndex = 6;
            this.lblRecent.Text = "Recent: 0";

            // lvEmails
            this.lvEmails.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom)
            | AnchorStyles.Left)
            | AnchorStyles.Right)));
            this.lvEmails.BackColor = Color.FromArgb(12, 18, 36);
            this.lvEmails.BorderStyle = BorderStyle.FixedSingle;
            this.lvEmails.Columns.AddRange(new ColumnHeader[] {
            this.colEmail,
            this.colFrom,
            this.colTime});
            this.lvEmails.Font = new Font("Consolas", 9.5F);
            this.lvEmails.ForeColor = Color.FromArgb(220, 245, 255);
            this.lvEmails.FullRowSelect = true;
            this.lvEmails.GridLines = true;
            this.lvEmails.Location = new Point(24, 140);
            this.lvEmails.Name = "lvEmails";
            this.lvEmails.Size = new Size(666, 300);
            this.lvEmails.TabIndex = 7;
            this.lvEmails.UseCompatibleStateImageBehavior = false;
            this.lvEmails.View = View.Details;

            // colEmail
            this.colEmail.Text = "Email";
            this.colEmail.Width = 280;

            // colFrom
            this.colFrom.Text = "From";
            this.colFrom.Width = 220;

            // colTime
            this.colTime.Text = "Thời gian";
            this.colTime.Width = 160;

            // Form1
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(8, 12, 24);
            this.ClientSize = new Size(714, 464);
            this.Controls.Add(this.lvEmails);
            this.Controls.Add(this.lblRecent);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "IMAP MAIL SCANNER // LAB 05";
            this.Paint += new PaintEventHandler(this.Form1_Paint);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void Form1_Resize(object sender, System.EventArgs e)
        {
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Math.Max(1, ClientSize.Width), Math.Max(1, ClientSize.Height));

            // Nền gradient xanh đen -> tím than -> xanh đậm
            using (var bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(7, 11, 23),
                Color.FromArgb(24, 14, 42),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillRectangle(bgBrush, rect);
            }

            // Vệt sáng neon xanh cyan (góc trên phải) & hồng neon (góc dưới trái)
            using (var cyanGlow = new GraphicsPath())
            {
                cyanGlow.AddEllipse(ClientSize.Width - 260, -110, 360, 260);
                using (var pgb = new PathGradientBrush(cyanGlow))
                {
                    pgb.CenterColor = Color.FromArgb(45, 0, 245, 255);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, cyanGlow);
                }
            }

            using (var pinkGlow = new GraphicsPath())
            {
                pinkGlow.AddEllipse(-110, ClientSize.Height - 190, 340, 260);
                using (var pgb = new PathGradientBrush(pinkGlow))
                {
                    pgb.CenterColor = Color.FromArgb(42, 255, 79, 163);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, pinkGlow);
                }
            }

            // Lưới HUD mờ nhẹ
            using (var gridPen = new Pen(Color.FromArgb(18, 0, 245, 255), 1))
            {
                for (int x = 0; x < ClientSize.Width; x += 36)
                {
                    g.DrawLine(gridPen, x, 0, x, ClientSize.Height);
                }
                for (int y = 0; y < ClientSize.Height; y += 36)
                {
                    g.DrawLine(gridPen, 0, y, ClientSize.Width, y);
                }
            }

            // Viền khung HUD phía trên
            using (var hudPen = new Pen(Color.FromArgb(95, 0, 245, 255), 1.5F))
            {
                g.DrawRectangle(hudPen, 14, 12, ClientSize.Width - 28, 116);
            }
        }
    }
}