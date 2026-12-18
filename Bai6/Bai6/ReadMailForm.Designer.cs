namespace Bai6
{
    partial class ReadMailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblFrom = new Label();
            lblTo = new Label();
            lblSubject = new Label();
            lblDate = new Label();
            lblAttachment = new Label();
            lblBody = new Label();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtDate = new TextBox();
            txtSubject = new TextBox();
            txtAttachment = new TextBox();
            rtbBody = new RichTextBox();
            btnReply = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Times New Roman", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(52, 70, 107);
            lblTitle.Location = new Point(43, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(398, 49);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "NỘI DUNG EMAIL";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = Color.Transparent;
            lblFrom.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.ForeColor = Color.FromArgb(52, 70, 107);
            lblFrom.Location = new Point(33, 90);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(102, 36);
            lblFrom.TabIndex = 1;
            lblFrom.Text = "From:";
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = Color.Transparent;
            lblTo.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.ForeColor = Color.FromArgb(52, 70, 107);
            lblTo.Location = new Point(33, 144);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(60, 36);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.BackColor = Color.Transparent;
            lblSubject.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubject.ForeColor = Color.FromArgb(52, 70, 107);
            lblSubject.Location = new Point(33, 201);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(130, 36);
            lblSubject.TabIndex = 3;
            lblSubject.Text = "Subject:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Transparent;
            lblDate.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(52, 70, 107);
            lblDate.Location = new Point(33, 255);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(90, 36);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date:";
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.BackColor = Color.Transparent;
            lblAttachment.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAttachment.ForeColor = Color.FromArgb(52, 70, 107);
            lblAttachment.Location = new Point(33, 311);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(216, 36);
            lblAttachment.TabIndex = 5;
            lblAttachment.Text = "Tệp đính kèm:";
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.BackColor = Color.Transparent;
            lblBody.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBody.ForeColor = Color.FromArgb(52, 70, 107);
            lblBody.Location = new Point(33, 379);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(152, 36);
            lblBody.TabIndex = 6;
            lblBody.Text = "Nội dung:";
            // 
            // txtFrom
            // 
            txtFrom.BackColor = Color.FromArgb(250, 251, 255);
            txtFrom.BorderStyle = BorderStyle.FixedSingle;
            txtFrom.ForeColor = Color.FromArgb(52, 70, 107);
            txtFrom.Location = new Point(267, 88);
            txtFrom.Name = "txtFrom";
            txtFrom.ReadOnly = true;
            txtFrom.Size = new Size(1094, 44);
            txtFrom.TabIndex = 7;
            // 
            // txtTo
            // 
            txtTo.BackColor = Color.FromArgb(250, 251, 255);
            txtTo.BorderStyle = BorderStyle.FixedSingle;
            txtTo.ForeColor = Color.FromArgb(52, 70, 107);
            txtTo.Location = new Point(267, 142);
            txtTo.Name = "txtTo";
            txtTo.ReadOnly = true;
            txtTo.Size = new Size(1094, 44);
            txtTo.TabIndex = 8;
            // 
            // txtDate
            // 
            txtDate.BackColor = Color.FromArgb(250, 251, 255);
            txtDate.BorderStyle = BorderStyle.FixedSingle;
            txtDate.ForeColor = Color.FromArgb(52, 70, 107);
            txtDate.Location = new Point(267, 253);
            txtDate.Name = "txtDate";
            txtDate.ReadOnly = true;
            txtDate.Size = new Size(1094, 44);
            txtDate.TabIndex = 10;
            // 
            // txtSubject
            // 
            txtSubject.BackColor = Color.FromArgb(250, 251, 255);
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.ForeColor = Color.FromArgb(52, 70, 107);
            txtSubject.Location = new Point(267, 199);
            txtSubject.Name = "txtSubject";
            txtSubject.ReadOnly = true;
            txtSubject.Size = new Size(1094, 44);
            txtSubject.TabIndex = 9;
            // 
            // txtAttachment
            // 
            txtAttachment.BackColor = Color.FromArgb(250, 251, 255);
            txtAttachment.BorderStyle = BorderStyle.FixedSingle;
            txtAttachment.ForeColor = Color.FromArgb(52, 70, 107);
            txtAttachment.Location = new Point(267, 309);
            txtAttachment.Name = "txtAttachment";
            txtAttachment.ReadOnly = true;
            txtAttachment.Size = new Size(1094, 44);
            txtAttachment.TabIndex = 11;
            // 
            // rtbBody
            // 
            rtbBody.BackColor = Color.White;
            rtbBody.DetectUrls = false;
            rtbBody.Location = new Point(29, 438);
            rtbBody.Name = "rtbBody";
            rtbBody.ReadOnly = true;
            rtbBody.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbBody.Size = new Size(1332, 400);
            rtbBody.TabIndex = 12;
            rtbBody.Text = "";
            // 
            // btnReply
            // 
            btnReply.BackColor = Color.FromArgb(94, 106, 164);
            btnReply.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReply.ForeColor = Color.White;
            btnReply.Location = new Point(857, 854);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(236, 62);
            btnReply.TabIndex = 13;
            btnReply.Text = "REPLY";
            btnReply.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(220, 226, 245);
            btnClose.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.FromArgb(66, 76, 119);
            btnClose.Location = new Point(1125, 854);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(236, 62);
            btnClose.TabIndex = 14;
            btnClose.Text = "ĐÓNG";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // ReadMailForm
            // 
            AutoScaleDimensions = new SizeF(18F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Anh_Read_Mail;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1394, 928);
            Controls.Add(btnClose);
            Controls.Add(btnReply);
            Controls.Add(rtbBody);
            Controls.Add(txtAttachment);
            Controls.Add(txtDate);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(lblBody);
            Controls.Add(lblAttachment);
            Controls.Add(lblDate);
            Controls.Add(lblSubject);
            Controls.Add(lblTo);
            Controls.Add(lblFrom);
            Controls.Add(lblTitle);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(52, 70, 107);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ReadMailForm";
            Text = "ReadMailForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblFrom;
        private Label lblTo;
        private Label lblSubject;
        private Label lblDate;
        private Label lblAttachment;
        private Label lblBody;
        private TextBox txtFrom;
        private TextBox txtTo;
        private TextBox txtSubject;
        private TextBox txtDate;
        private TextBox txtAttachment;
        private Button btnReply;
        private Button btnClose;
        private RichTextBox rtbBody;
    }
}