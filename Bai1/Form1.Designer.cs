namespace Bai1
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblFrom = new Label();
            btnSend = new Button();
            lblTo = new Label();
            lblSubject = new Label();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtSubject = new TextBox();
            rtxtBody = new RichTextBox();
            btnAttach = new Button();
            btnRemoveAttach = new Button();
            chkHtml = new CheckBox();
            lstAttachments = new ListBox();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = Color.Transparent;
            lblFrom.ForeColor = Color.White;
            lblFrom.Location = new Point(194, 28);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(52, 20);
            lblFrom.TabIndex = 14;
            lblFrom.Text = "From:";
            lblFrom.Click += lblFrom_Click;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.LightBlue;
            btnSend.Cursor = Cursors.Hand;
            btnSend.FlatAppearance.BorderColor = Color.White;
            btnSend.FlatAppearance.BorderSize = 2;
            btnSend.FlatAppearance.MouseOverBackColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Times New Roman", 13F, FontStyle.Bold);
            btnSend.ForeColor = Color.DarkSlateGray;
            btnSend.Location = new Point(778, 43);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(74, 67);
            btnSend.TabIndex = 15;
            btnSend.Text = "SEND";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = Color.Transparent;
            lblTo.ForeColor = Color.White;
            lblTo.Location = new Point(194, 67);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(33, 20);
            lblTo.TabIndex = 16;
            lblTo.Text = "To:";
            lblTo.Click += lblTo_Click;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.BackColor = Color.Transparent;
            lblSubject.ForeColor = Color.White;
            lblSubject.Location = new Point(194, 107);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(67, 20);
            lblSubject.TabIndex = 17;
            lblSubject.Text = "Subject:";
            lblSubject.Click += lblSubject_Click;
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(308, 25);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(416, 27);
            txtFrom.TabIndex = 19;
            txtFrom.TextChanged += txtFrom_TextChanged;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(308, 64);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(416, 27);
            txtTo.TabIndex = 20;
            txtTo.TextChanged += txtTo_TextChanged;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(308, 104);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(416, 27);
            txtSubject.TabIndex = 21;
            txtSubject.TextChanged += txtSubject_TextChanged;
            // 
            // rtxtBody
            // 
            rtxtBody.Location = new Point(179, 142);
            rtxtBody.Name = "rtxtBody";
            rtxtBody.Size = new Size(579, 302);
            rtxtBody.TabIndex = 22;
            rtxtBody.Text = "";
            rtxtBody.TextChanged += rtxtBody_TextChanged;
            // 
            // btnAttach
            // 
            btnAttach.BackColor = Color.White;
            btnAttach.FlatAppearance.BorderSize = 0;
            btnAttach.FlatStyle = FlatStyle.Flat;
            btnAttach.Font = new Font("Times New Roman", 13F);
            btnAttach.ForeColor = Color.CadetBlue;
            btnAttach.Location = new Point(12, 148);
            btnAttach.Name = "btnAttach";
            btnAttach.Size = new Size(61, 29);
            btnAttach.TabIndex = 23;
            btnAttach.Text = "File";
            btnAttach.UseVisualStyleBackColor = false;
            btnAttach.Click += btnAttach_Click;
            // 
            // btnRemoveAttach
            // 
            btnRemoveAttach.BackColor = Color.White;
            btnRemoveAttach.FlatAppearance.BorderSize = 0;
            btnRemoveAttach.FlatStyle = FlatStyle.Flat;
            btnRemoveAttach.Font = new Font("Times New Roman", 13F);
            btnRemoveAttach.ForeColor = Color.CadetBlue;
            btnRemoveAttach.Location = new Point(79, 148);
            btnRemoveAttach.Name = "btnRemoveAttach";
            btnRemoveAttach.Size = new Size(94, 29);
            btnRemoveAttach.TabIndex = 24;
            btnRemoveAttach.Text = "Xóa file";
            btnRemoveAttach.UseVisualStyleBackColor = false;
            btnRemoveAttach.Click += btnRemoveAttach_Click;
            // 
            // chkHtml
            // 
            chkHtml.AutoSize = true;
            chkHtml.BackColor = Color.Transparent;
            chkHtml.ForeColor = Color.White;
            chkHtml.Location = new Point(778, 128);
            chkHtml.Name = "chkHtml";
            chkHtml.Size = new Size(80, 24);
            chkHtml.TabIndex = 25;
            chkHtml.Text = "HTML";
            chkHtml.UseVisualStyleBackColor = false;
            chkHtml.CheckedChanged += chkHtml_CheckedChanged;
            // 
            // lstAttachments
            // 
            lstAttachments.FormattingEnabled = true;
            lstAttachments.Location = new Point(12, 183);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.Size = new Size(161, 251);
            lstAttachments.TabIndex = 26;
            lstAttachments.SelectedIndexChanged += lstAttachments_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(902, 472);
            Controls.Add(lstAttachments);
            Controls.Add(chkHtml);
            Controls.Add(btnRemoveAttach);
            Controls.Add(btnAttach);
            Controls.Add(rtxtBody);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(lblSubject);
            Controls.Add(lblTo);
            Controls.Add(btnSend);
            Controls.Add(lblFrom);
            DoubleBuffered = true;
            Font = new Font("Times New Roman", 13F);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Lab05_Bai01";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox maskedTextBox2;
        private Button btnSend;
        private Label lblFrom;
        private Label lblTo;
        private Label lblSubject;
        private TextBox txtFrom;
        private TextBox txtTo;
        private TextBox txtSubject;
        private RichTextBox rtxtBody;
        private Button btnAttach;
        private Button btnRemoveAttach;
        private CheckBox chkHtml;
        private ListBox lstAttachments;
    }
}
