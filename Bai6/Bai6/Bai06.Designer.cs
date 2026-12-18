namespace Bai6
{
    partial class Bai06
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
            chkPassword = new CheckBox();
            btnLogin = new Button();
            grpLogin = new GroupBox();
            grpServer = new GroupBox();
            nudSmtpPort = new NumericUpDown();
            lblSmtpPort = new Label();
            lblSmtp = new Label();
            nudImapPort = new NumericUpDown();
            txtSmtpHost = new TextBox();
            lblImapPort = new Label();
            txtImapHost = new TextBox();
            lblImap = new Label();
            btnCompose = new Button();
            btnRefresh = new Button();
            btnReply = new Button();
            btnLogout = new Button();
            lblTotal = new Label();
            lblLoaded = new Label();
            lblStatus = new Label();
            lvEmails = new ListView();
            colIndex = new ColumnHeader();
            colFrom = new ColumnHeader();
            colSubject = new ColumnHeader();
            colDate = new ColumnHeader();
            grpLogin.SuspendLayout();
            grpServer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSmtpPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudImapPort).BeginInit();
            SuspendLayout();
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(8, 66);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(99, 36);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(250, 251, 255);
            txtEmail.Font = new Font("Times New Roman", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.FromArgb(52, 70, 107);
            txtEmail.Location = new Point(158, 58);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(658, 50);
            txtEmail.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(8, 152);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(144, 36);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 251, 255);
            txtPassword.Font = new Font("Times New Roman", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(52, 70, 107);
            txtPassword.Location = new Point(158, 144);
            txtPassword.MaxLength = 300;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(658, 50);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkPassword
            // 
            chkPassword.AutoSize = true;
            chkPassword.BackColor = Color.Transparent;
            chkPassword.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkPassword.Location = new Point(198, 214);
            chkPassword.Name = "chkPassword";
            chkPassword.Size = new Size(230, 40);
            chkPassword.TabIndex = 4;
            chkPassword.Text = "Hiện mật khẩu";
            chkPassword.UseVisualStyleBackColor = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(94, 106, 164);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(24, 270);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(768, 80);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // grpLogin
            // 
            grpLogin.BackColor = Color.Transparent;
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(chkPassword);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtEmail);
            grpLogin.Controls.Add(lblEmail);
            grpLogin.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpLogin.Location = new Point(27, 26);
            grpLogin.Name = "grpLogin";
            grpLogin.Size = new Size(836, 378);
            grpLogin.TabIndex = 6;
            grpLogin.TabStop = false;
            grpLogin.Text = "Đăng nhập";
            // 
            // grpServer
            // 
            grpServer.BackColor = Color.Transparent;
            grpServer.Controls.Add(nudSmtpPort);
            grpServer.Controls.Add(lblSmtpPort);
            grpServer.Controls.Add(lblSmtp);
            grpServer.Controls.Add(nudImapPort);
            grpServer.Controls.Add(txtSmtpHost);
            grpServer.Controls.Add(lblImapPort);
            grpServer.Controls.Add(txtImapHost);
            grpServer.Controls.Add(lblImap);
            grpServer.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpServer.Location = new Point(881, 26);
            grpServer.Name = "grpServer";
            grpServer.Size = new Size(788, 378);
            grpServer.TabIndex = 7;
            grpServer.TabStop = false;
            grpServer.Text = "Cài đặt Server";
            // 
            // nudSmtpPort
            // 
            nudSmtpPort.BackColor = Color.FromArgb(250, 251, 255);
            nudSmtpPort.BorderStyle = BorderStyle.FixedSingle;
            nudSmtpPort.Font = new Font("Times New Roman", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudSmtpPort.ForeColor = Color.FromArgb(52, 70, 107);
            nudSmtpPort.Location = new Point(126, 300);
            nudSmtpPort.Margin = new Padding(4, 3, 4, 3);
            nudSmtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudSmtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSmtpPort.Name = "nudSmtpPort";
            nudSmtpPort.Size = new Size(642, 50);
            nudSmtpPort.TabIndex = 8;
            nudSmtpPort.Value = new decimal(new int[] { 465, 0, 0, 0 });
            // 
            // lblSmtpPort
            // 
            lblSmtpPort.AutoSize = true;
            lblSmtpPort.BackColor = Color.Transparent;
            lblSmtpPort.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSmtpPort.Location = new Point(17, 307);
            lblSmtpPort.Name = "lblSmtpPort";
            lblSmtpPort.Size = new Size(78, 36);
            lblSmtpPort.TabIndex = 7;
            lblSmtpPort.Text = "Port:";
            // 
            // lblSmtp
            // 
            lblSmtp.AutoSize = true;
            lblSmtp.BackColor = Color.Transparent;
            lblSmtp.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSmtp.Location = new Point(13, 229);
            lblSmtp.Name = "lblSmtp";
            lblSmtp.Size = new Size(107, 36);
            lblSmtp.TabIndex = 6;
            lblSmtp.Text = "SMTP:";
            // 
            // nudImapPort
            // 
            nudImapPort.BackColor = Color.FromArgb(250, 251, 255);
            nudImapPort.BorderStyle = BorderStyle.FixedSingle;
            nudImapPort.Font = new Font("Times New Roman", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudImapPort.ForeColor = Color.FromArgb(52, 70, 107);
            nudImapPort.Location = new Point(126, 138);
            nudImapPort.Margin = new Padding(4, 3, 4, 3);
            nudImapPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudImapPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudImapPort.Name = "nudImapPort";
            nudImapPort.Size = new Size(642, 50);
            nudImapPort.TabIndex = 5;
            nudImapPort.Value = new decimal(new int[] { 993, 0, 0, 0 });
            // 
            // txtSmtpHost
            // 
            txtSmtpHost.BackColor = Color.FromArgb(250, 251, 255);
            txtSmtpHost.Font = new Font("Times New Roman", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSmtpHost.ForeColor = Color.FromArgb(52, 70, 107);
            txtSmtpHost.Location = new Point(126, 221);
            txtSmtpHost.Name = "txtSmtpHost";
            txtSmtpHost.Size = new Size(642, 50);
            txtSmtpHost.TabIndex = 4;
            txtSmtpHost.Text = "smtp.gmail.com";
            // 
            // lblImapPort
            // 
            lblImapPort.AutoSize = true;
            lblImapPort.BackColor = Color.Transparent;
            lblImapPort.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblImapPort.Location = new Point(17, 144);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(78, 36);
            lblImapPort.TabIndex = 3;
            lblImapPort.Text = "Port:";
            // 
            // txtImapHost
            // 
            txtImapHost.BackColor = Color.FromArgb(250, 251, 255);
            txtImapHost.Font = new Font("Times New Roman", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtImapHost.ForeColor = Color.FromArgb(52, 70, 107);
            txtImapHost.Location = new Point(126, 58);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(642, 50);
            txtImapHost.TabIndex = 2;
            txtImapHost.Text = "imap.gmail.com";
            // 
            // lblImap
            // 
            lblImap.AutoSize = true;
            lblImap.BackColor = Color.Transparent;
            lblImap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblImap.Location = new Point(17, 66);
            lblImap.Name = "lblImap";
            lblImap.Size = new Size(103, 36);
            lblImap.TabIndex = 1;
            lblImap.Text = "IMAP:";
            // 
            // btnCompose
            // 
            btnCompose.BackColor = Color.FromArgb(107, 121, 179);
            btnCompose.Cursor = Cursors.Hand;
            btnCompose.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompose.ForeColor = Color.White;
            btnCompose.Location = new Point(71, 422);
            btnCompose.Name = "btnCompose";
            btnCompose.Size = new Size(346, 74);
            btnCompose.TabIndex = 8;
            btnCompose.Text = "GỬI MAIL";
            btnCompose.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(220, 226, 245);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.FromArgb(66, 76, 119);
            btnRefresh.Location = new Point(473, 422);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(346, 74);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnReply
            // 
            btnReply.BackColor = Color.FromArgb(213, 217, 240);
            btnReply.Cursor = Cursors.Hand;
            btnReply.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReply.ForeColor = Color.FromArgb(66, 76, 119);
            btnReply.Location = new Point(881, 422);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(346, 74);
            btnReply.TabIndex = 10;
            btnReply.Text = "REPLY";
            btnReply.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(240, 222, 230);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.FromArgb(135, 75, 96);
            btnLogout.Location = new Point(1281, 422);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(346, 74);
            btnLogout.TabIndex = 11;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Times New Roman", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(27, 509);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(107, 32);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "Total: 0";
            // 
            // lblLoaded
            // 
            lblLoaded.AutoSize = true;
            lblLoaded.BackColor = Color.Transparent;
            lblLoaded.Font = new Font("Times New Roman", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoaded.Location = new Point(273, 509);
            lblLoaded.Name = "lblLoaded";
            lblLoaded.Size = new Size(138, 32);
            lblLoaded.TabIndex = 13;
            lblLoaded.Text = "Loaded: 0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Times New Roman", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(1281, 506);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(181, 37);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Chưa kết nối";
            // 
            // lvEmails
            // 
            lvEmails.BackColor = Color.FromArgb(250, 251, 255);
            lvEmails.Columns.AddRange(new ColumnHeader[] { colIndex, colFrom, colSubject, colDate });
            lvEmails.ForeColor = Color.FromArgb(52, 70, 107);
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.Location = new Point(27, 560);
            lvEmails.MultiSelect = false;
            lvEmails.Name = "lvEmails";
            lvEmails.Size = new Size(1642, 546);
            lvEmails.TabIndex = 15;
            lvEmails.UseCompatibleStateImageBehavior = false;
            lvEmails.View = View.Details;
            // 
            // colIndex
            // 
            colIndex.Text = "STT";
            colIndex.Width = 100;
            // 
            // colFrom
            // 
            colFrom.Text = "From";
            colFrom.Width = 500;
            // 
            // colSubject
            // 
            colSubject.Text = "Subject";
            colSubject.Width = 640;
            // 
            // colDate
            // 
            colDate.Text = "Datetime";
            colDate.Width = 400;
            // 
            // Bai06
            // 
            AutoScaleDimensions = new SizeF(18F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ANH_NEN_BAI_6;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1700, 1128);
            Controls.Add(lvEmails);
            Controls.Add(lblStatus);
            Controls.Add(lblLoaded);
            Controls.Add(lblTotal);
            Controls.Add(btnLogout);
            Controls.Add(btnReply);
            Controls.Add(btnRefresh);
            Controls.Add(btnCompose);
            Controls.Add(grpServer);
            Controls.Add(grpLogin);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(52, 70, 107);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Bai06";
            Text = "Bài 6 - Ứng dụng Email Client";
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            grpServer.ResumeLayout(false);
            grpServer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSmtpPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudImapPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkPassword;
        private Button btnLogin;
        private GroupBox grpLogin;
        private GroupBox grpServer;
        private Label lblImap;
        private Label lblImapPort;
        private TextBox txtImapHost;
        private TextBox txtSmtpHost;
        private NumericUpDown nudImapPort;
        private Label lblSmtp;
        private NumericUpDown nudSmtpPort;
        private Label lblSmtpPort;
        private Button btnCompose;
        private Button btnRefresh;
        private Button btnReply;
        private Button btnLogout;
        private Label lblTotal;
        private Label lblLoaded;
        private Label lblStatus;
        private ListView lvEmails;
        private ColumnHeader colIndex;
        private ColumnHeader colFrom;
        private ColumnHeader colSubject;
        private ColumnHeader colDate;
    }
}
