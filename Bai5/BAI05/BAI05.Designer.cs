namespace BAI05
{
    partial class BAI05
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
            lblTitle = new Label();
            lblSubTitle = new Label();
            labelEmail = new Label();
            labelPassword = new Label();
            txtEmail = new TextBox();
            txtAppPassword = new TextBox();
            picMonAn = new PictureBox();
            lblTenMonAn = new Label();
            lblNguoiDongGop = new Label();
            lblListMonAn = new Label();
            dgvMonAn = new DataGridView();
            btnRandom = new Button();
            btnTaiDongGop = new Button();
            ((System.ComponentModel.ISupportInitialize)picMonAn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 78, 120);
            lblTitle.Location = new Point(210, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(276, 44);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "HÔM NAY ĂN GÌ?";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubTitle
            // 
            lblSubTitle.Font = new Font("Segoe UI", 10.5F);
            lblSubTitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblSubTitle.Location = new Point(40, 64);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(600, 24);
            lblSubTitle.TabIndex = 2;
            lblSubTitle.Text = "Đồng bộ món ăn từ Email và chọn ngẫu nhiên hôm nay";
            lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 10F);
            labelEmail.Location = new Point(70, 110);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(143, 19);
            labelEmail.TabIndex = 3;
            labelEmail.Text = "Email nhận đóng góp:";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 10F);
            labelPassword.Location = new Point(410, 110);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(99, 19);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "App Password:";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(70, 140);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(210, 26);
            txtEmail.TabIndex = 5;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtAppPassword
            // 
            txtAppPassword.BorderStyle = BorderStyle.FixedSingle;
            txtAppPassword.Font = new Font("Segoe UI", 10.5F);
            txtAppPassword.Location = new Point(410, 140);
            txtAppPassword.Name = "txtAppPassword";
            txtAppPassword.PasswordChar = '*';
            txtAppPassword.Size = new Size(210, 26);
            txtAppPassword.TabIndex = 6;
            txtAppPassword.UseSystemPasswordChar = true;
            txtAppPassword.TextChanged += txtAppPassword_TextChanged;
            // 
            // picMonAn
            // 
            picMonAn.BorderStyle = BorderStyle.FixedSingle;
            picMonAn.Location = new Point(70, 190);
            picMonAn.Name = "picMonAn";
            picMonAn.Size = new Size(550, 300);
            picMonAn.SizeMode = PictureBoxSizeMode.Zoom;
            picMonAn.TabIndex = 7;
            picMonAn.TabStop = false;
            // 
            // lblTenMonAn
            // 
            lblTenMonAn.AutoSize = true;
            lblTenMonAn.Font = new Font("Segoe UI", 10F);
            lblTenMonAn.Location = new Point(290, 505);
            lblTenMonAn.Name = "lblTenMonAn";
            lblTenMonAn.Size = new Size(130, 19);
            lblTenMonAn.TabIndex = 8;
            lblTenMonAn.Text = "Món ăn: Chưa chọn";
            // 
            // lblNguoiDongGop
            // 
            lblNguoiDongGop.AutoSize = true;
            lblNguoiDongGop.Font = new Font("Segoe UI", 10F);
            lblNguoiDongGop.Location = new Point(280, 530);
            lblNguoiDongGop.Name = "lblNguoiDongGop";
            lblNguoiDongGop.Size = new Size(135, 19);
            lblNguoiDongGop.TabIndex = 9;
            lblNguoiDongGop.Text = "Người đóng góp: ---";
            // 
            // lblListMonAn
            // 
            lblListMonAn.AutoSize = true;
            lblListMonAn.Font = new Font("Segoe UI", 10F);
            lblListMonAn.Location = new Point(70, 580);
            lblListMonAn.Name = "lblListMonAn";
            lblListMonAn.Size = new Size(199, 19);
            lblListMonAn.TabIndex = 10;
            lblListMonAn.Text = "Danh sách món ăn trong CSDL";
            // 
            // dgvMonAn
            // 
            dgvMonAn.AllowUserToAddRows = false;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.BackgroundColor = Color.White;
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAn.Location = new Point(70, 614);
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.ReadOnly = true;
            dgvMonAn.Size = new Size(260, 200);
            dgvMonAn.TabIndex = 11;
            dgvMonAn.CellContentClick += dgvMonAn_CellContentClick;
            // 
            // btnRandom
            // 
            btnRandom.BackColor = Color.FromArgb(51, 122, 183);
            btnRandom.Cursor = Cursors.Hand;
            btnRandom.FlatAppearance.BorderSize = 0;
            btnRandom.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnRandom.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnRandom.FlatStyle = FlatStyle.Flat;
            btnRandom.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRandom.ForeColor = Color.White;
            btnRandom.Location = new Point(380, 650);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(240, 46);
            btnRandom.TabIndex = 21;
            btnRandom.Text = "Chọn món ngẫu nhiên";
            btnRandom.UseVisualStyleBackColor = false;
            btnRandom.Click += btnRandom_Click;
            // 
            // btnTaiDongGop
            // 
            btnTaiDongGop.BackColor = Color.White;
            btnTaiDongGop.Cursor = Cursors.Hand;
            btnTaiDongGop.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnTaiDongGop.FlatAppearance.MouseDownBackColor = Color.FromArgb(225, 225, 225);
            btnTaiDongGop.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245);
            btnTaiDongGop.FlatStyle = FlatStyle.Flat;
            btnTaiDongGop.Font = new Font("Segoe UI", 10.5F);
            btnTaiDongGop.ForeColor = Color.FromArgb(64, 64, 64);
            btnTaiDongGop.Location = new Point(380, 725);
            btnTaiDongGop.Name = "btnTaiDongGop";
            btnTaiDongGop.Size = new Size(240, 46);
            btnTaiDongGop.TabIndex = 22;
            btnTaiDongGop.Text = "Tải đóng góp từ Mail";
            btnTaiDongGop.UseVisualStyleBackColor = false;
            // 
            // BAI05
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(684, 861);
            Controls.Add(btnTaiDongGop);
            Controls.Add(btnRandom);
            Controls.Add(dgvMonAn);
            Controls.Add(lblListMonAn);
            Controls.Add(lblNguoiDongGop);
            Controls.Add(lblTenMonAn);
            Controls.Add(picMonAn);
            Controls.Add(txtAppPassword);
            Controls.Add(txtEmail);
            Controls.Add(labelPassword);
            Controls.Add(labelEmail);
            Controls.Add(lblSubTitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "BAI05";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HÔM NAY ĂN GÌ? (LAB 5)";
            Load += BAI05_Load;
            ((System.ComponentModel.ISupportInitialize)picMonAn).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubTitle;
        private Label labelEmail;
        private Label labelPassword;
        private TextBox txtEmail;
        private TextBox txtAppPassword;
        private PictureBox picMonAn;
        private Label lblTenMonAn;
        private Label lblNguoiDongGop;
        private Label lblListMonAn;
        private DataGridView dgvMonAn;
        private Button btnRandom;
        private Button btnTaiDongGop;
    }
}
