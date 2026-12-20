namespace Bai3
{
    partial class Bai03
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblTotal = new Label();
            lblLoaded = new Label();
            lblStatus = new Label();
            lvEmails = new ListView();
            colSubject = new ColumnHeader();
            colFrom = new ColumnHeader();
            colDate = new ColumnHeader();
            chkPassword = new CheckBox();
            SuspendLayout();
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(52, 70, 107);
            lblEmail.Location = new Point(28, 35);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(81, 26);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(250, 251, 255);
            txtEmail.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(147, 27);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(764, 40);
            txtEmail.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(52, 70, 107);
            lblPassword.Location = new Point(28, 95);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(118, 26);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 251, 255);
            txtPassword.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(147, 87);
            txtPassword.MaxLength = 50;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(764, 40);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(124, 143, 201);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(82, 102, 158);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(101, 122, 181);
            btnLogin.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(928, 49);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(109, 60);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(52, 70, 107);
            lblTotal.Location = new Point(28, 170);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(90, 26);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total: 0";
            // 
            // lblLoaded
            // 
            lblLoaded.AutoSize = true;
            lblLoaded.BackColor = Color.Transparent;
            lblLoaded.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoaded.ForeColor = Color.FromArgb(52, 70, 107);
            lblLoaded.Location = new Point(190, 170);
            lblLoaded.Name = "lblLoaded";
            lblLoaded.Size = new Size(115, 26);
            lblLoaded.TabIndex = 6;
            lblLoaded.Text = "Loaded: 0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Times New Roman", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(102, 120, 173);
            lblStatus.Location = new Point(730, 170);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(137, 27);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Chưa kết nối";
            // 
            // lvEmails
            // 
            lvEmails.BackColor = Color.FromArgb(250, 251, 255);
            lvEmails.BorderStyle = BorderStyle.FixedSingle;
            lvEmails.Columns.AddRange(new ColumnHeader[] { colFrom, colSubject, colDate });
            lvEmails.ForeColor = Color.FromArgb(52, 70, 107);
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.Location = new Point(28, 204);
            lvEmails.MultiSelect = false;
            lvEmails.Name = "lvEmails";
            lvEmails.Size = new Size(1009, 382);
            lvEmails.TabIndex = 8;
            lvEmails.UseCompatibleStateImageBehavior = false;
            lvEmails.View = View.Details;
            // 
            // colSubject
            // 
            colSubject.DisplayIndex = 0;
            colSubject.Text = "Email";
            colSubject.Width = 400;
            // 
            // colFrom
            // 
            colFrom.DisplayIndex = 1;
            colFrom.Text = "From";
            colFrom.Width = 300;
            // 
            // colDate
            // 
            colDate.Text = "Thời gian";
            colDate.Width = 305;
            // 
            // chkPassword
            // 
            chkPassword.AutoSize = true;
            chkPassword.BackColor = Color.Transparent;
            chkPassword.Cursor = Cursors.Hand;
            chkPassword.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkPassword.ForeColor = Color.FromArgb(52, 70, 107);
            chkPassword.Location = new Point(156, 133);
            chkPassword.Name = "chkPassword";
            chkPassword.Size = new Size(165, 29);
            chkPassword.TabIndex = 9;
            chkPassword.Text = "Hiện mật khẩu";
            chkPassword.UseVisualStyleBackColor = false;
            chkPassword.CheckedChanged += chkPassword_CheckedChanged;
            // 
            // Bai03
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Anh_nen;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1068, 609);
            Controls.Add(chkPassword);
            Controls.Add(lvEmails);
            Controls.Add(lblStatus);
            Controls.Add(lblLoaded);
            Controls.Add(lblTotal);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Bai03";
            Text = "Bài 3 - Đọc mail (POP)";
            Load += Bai03_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTotal;
        private Label lblLoaded;
        private Label lblStatus;
        private ListView lvEmails;
        private CheckBox chkPassword;
        private ColumnHeader colSubject;
        private ColumnHeader colFrom;
        private ColumnHeader colDate;
    }
}
