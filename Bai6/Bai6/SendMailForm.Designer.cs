namespace Bai6
{
    partial class SendMailForm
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
            txtSubject = new TextBox();
            txtTo = new TextBox();
            txtFrom = new TextBox();
            lblName = new Label();
            lblSubject = new Label();
            lblTo = new Label();
            lblFrom = new Label();
            lblBody = new Label();
            lblAttachment = new Label();
            lblStatus = new Label();
            chkHtml = new CheckBox();
            rtbContent = new RichTextBox();
            lstAttachments = new ListBox();
            btnCancel = new Button();
            btnSend = new Button();
            btnBrowse = new Button();
            btnRemove = new Button();
            txtName = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(52, 70, 107);
            lblTitle.Location = new Point(537, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SOẠN VÀ GỬI EMAIL";
            // 
            // txtSubject
            // 
            txtSubject.BackColor = Color.FromArgb(250, 251, 255);
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.ForeColor = Color.FromArgb(52, 70, 107);
            txtSubject.Location = new Point(217, 273);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(1334, 44);
            txtSubject.TabIndex = 17;
            // 
            // txtTo
            // 
            txtTo.BackColor = Color.FromArgb(250, 251, 255);
            txtTo.BorderStyle = BorderStyle.FixedSingle;
            txtTo.ForeColor = Color.FromArgb(52, 70, 107);
            txtTo.Location = new Point(217, 219);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(1334, 44);
            txtTo.TabIndex = 16;
            // 
            // txtFrom
            // 
            txtFrom.BackColor = Color.FromArgb(250, 251, 255);
            txtFrom.BorderStyle = BorderStyle.FixedSingle;
            txtFrom.ForeColor = Color.FromArgb(52, 70, 107);
            txtFrom.Location = new Point(217, 108);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(1334, 44);
            txtFrom.TabIndex = 15;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(52, 70, 107);
            lblName.Location = new Point(45, 163);
            lblName.Name = "lblName";
            lblName.Size = new Size(106, 36);
            lblName.TabIndex = 14;
            lblName.Text = "Name:";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.BackColor = Color.Transparent;
            lblSubject.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubject.ForeColor = Color.FromArgb(52, 70, 107);
            lblSubject.Location = new Point(43, 274);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(130, 36);
            lblSubject.TabIndex = 13;
            lblSubject.Text = "Subject:";
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = Color.Transparent;
            lblTo.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.ForeColor = Color.FromArgb(52, 70, 107);
            lblTo.Location = new Point(45, 220);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(60, 36);
            lblTo.TabIndex = 12;
            lblTo.Text = "To:";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = Color.Transparent;
            lblFrom.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.ForeColor = Color.FromArgb(52, 70, 107);
            lblFrom.Location = new Point(45, 108);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(102, 36);
            lblFrom.TabIndex = 11;
            lblFrom.Text = "From:";
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.BackColor = Color.Transparent;
            lblBody.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBody.ForeColor = Color.FromArgb(52, 70, 107);
            lblBody.Location = new Point(45, 363);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(235, 36);
            lblBody.TabIndex = 19;
            lblBody.Text = "Nội dung email:";
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.BackColor = Color.Transparent;
            lblAttachment.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAttachment.ForeColor = Color.FromArgb(52, 70, 107);
            lblAttachment.Location = new Point(45, 830);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(216, 36);
            lblAttachment.TabIndex = 20;
            lblAttachment.Text = "Tệp đính kèm:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Times New Roman", 10.875F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(52, 70, 107);
            lblStatus.Location = new Point(43, 1095);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(123, 34);
            lblStatus.TabIndex = 21;
            lblStatus.Text = "Sẵn sàng";
            // 
            // chkHtml
            // 
            chkHtml.AutoSize = true;
            chkHtml.BackColor = Color.Transparent;
            chkHtml.Font = new Font("Times New Roman", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkHtml.Location = new Point(217, 323);
            chkHtml.Name = "chkHtml";
            chkHtml.Size = new Size(299, 37);
            chkHtml.TabIndex = 22;
            chkHtml.Text = "Gửi dưới dạng HTML";
            chkHtml.UseVisualStyleBackColor = false;
            // 
            // rtbContent
            // 
            rtbContent.BackColor = Color.White;
            rtbContent.DetectUrls = false;
            rtbContent.Location = new Point(45, 412);
            rtbContent.Name = "rtbContent";
            rtbContent.ReadOnly = true;
            rtbContent.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbContent.Size = new Size(1506, 400);
            rtbContent.TabIndex = 23;
            rtbContent.Text = "";
            // 
            // lstAttachments
            // 
            lstAttachments.FormattingEnabled = true;
            lstAttachments.HorizontalScrollbar = true;
            lstAttachments.IntegralHeight = false;
            lstAttachments.Location = new Point(43, 880);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.Size = new Size(1326, 170);
            lstAttachments.TabIndex = 24;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(231, 231, 242);
            btnCancel.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(86, 91, 118);
            btnCancel.Location = new Point(1354, 1072);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(236, 74);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(94, 106, 164);
            btnSend.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(1080, 1072);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(236, 74);
            btnSend.TabIndex = 26;
            btnSend.Text = "SEND";
            btnSend.UseVisualStyleBackColor = false;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.FromArgb(220, 226, 245);
            btnBrowse.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBrowse.ForeColor = Color.FromArgb(66, 76, 119);
            btnBrowse.Location = new Point(1396, 880);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(194, 68);
            btnBrowse.TabIndex = 27;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(240, 222, 230);
            btnRemove.Font = new Font("Times New Roman", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemove.ForeColor = Color.FromArgb(135, 75, 96);
            btnRemove.Location = new Point(1396, 973);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(194, 68);
            btnRemove.TabIndex = 28;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(250, 251, 255);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.ForeColor = Color.FromArgb(52, 70, 107);
            txtName.Location = new Point(217, 162);
            txtName.Name = "txtName";
            txtName.Size = new Size(1334, 44);
            txtName.TabIndex = 29;
            // 
            // SendMailForm
            // 
            AutoScaleDimensions = new SizeF(18F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Anh_Send_mail;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1602, 1158);
            Controls.Add(txtName);
            Controls.Add(btnRemove);
            Controls.Add(btnBrowse);
            Controls.Add(btnSend);
            Controls.Add(btnCancel);
            Controls.Add(lstAttachments);
            Controls.Add(rtbContent);
            Controls.Add(chkHtml);
            Controls.Add(lblStatus);
            Controls.Add(lblAttachment);
            Controls.Add(lblBody);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(lblName);
            Controls.Add(lblSubject);
            Controls.Add(lblTo);
            Controls.Add(lblFrom);
            Controls.Add(lblTitle);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(52, 70, 107);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SendMailForm";
            Text = "SendMailForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtDate;
        private TextBox txtSubject;
        private TextBox txtTo;
        private TextBox txtFrom;
        private Label lblName;
        private Label lblSubject;
        private Label lblTo;
        private Label lblFrom;
        private Label lblBody;
        private Label lblAttachment;
        private Label lblStatus;
        private CheckBox chkHtml;
        private RichTextBox rtbContent;
        private ListBox lstAttachments;
        private Button btnCancel;
        private Button btnSend;
        private Button btnBrowse;
        private Button btnRemove;
        private TextBox txtName;
    }
}