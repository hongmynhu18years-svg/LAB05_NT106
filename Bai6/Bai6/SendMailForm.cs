
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Bai6
{
    public partial class SendMailForm : Form
    {
        // Thông tin tài khoản
        private string email = "";
        private string password = "";

        // Cấu hình SMTP Server
        private string smtpHost = "smtp.gmail.com";
        private int smtpPort = 465;

        // Email gốc khi thực hiện Reply
        private MimeMessage? replyMessage;

        // Danh sách tệp đính kèm
        private readonly List<string> attachments
            = new List<string>();

        private bool isSending = false;

        // Constructor mặc định dành cho Designer
        public SendMailForm()
        {
            InitializeComponent();

            txtFrom.ReadOnly = true;

            // Đăng ký sự kiện
            btnBrowse.Click -= btnBrowse_Click;
            btnBrowse.Click += btnBrowse_Click;

            btnRemove.Click -= btnRemove_Click;
            btnRemove.Click += btnRemove_Click;

            btnSend.Click -= btnSend_Click;
            btnSend.Click += btnSend_Click;

            btnCancel.Click -= btnCancel_Click;
            btnCancel.Click += btnCancel_Click;

            FormClosing -= SendMailForm_FormClosing;
            FormClosing += SendMailForm_FormClosing;
        }

        // Constructor nhận thông tin từ Bai06
        public SendMailForm(
            string email,
            string password,
            string smtpHost,
            int smtpPort,
            MimeMessage? replyMessage = null)
            : this()
        {
            this.email = email;
            this.password = password;
            this.smtpHost = smtpHost;
            this.smtpPort = smtpPort;
            this.replyMessage = replyMessage;

            // Tự động điền địa chỉ người gửi
            txtFrom.Text = email;

            // Nếu thực hiện Reply
            if (replyMessage != null)
            {
                PrepareReply();
            }
        }

        // Chuẩn bị thông tin trả lời email
        private void PrepareReply()
        {
            if (replyMessage == null)
                return;

            Text = "Trả lời email";

            lblTitle.Text = "TRẢ LỜI EMAIL";

            // Ưu tiên địa chỉ Reply-To
            var recipient =
                replyMessage.ReplyTo.Mailboxes
                    .FirstOrDefault()
                ?? replyMessage.From.Mailboxes
                    .FirstOrDefault();

            txtTo.Text = recipient?.Address ?? "";

            // Thêm Re: vào tiêu đề
            string subject =
                replyMessage.Subject ?? "";

            if (!subject.StartsWith(
                "Re:",
                StringComparison.OrdinalIgnoreCase))
            {
                subject = "Re: " + subject;
            }

            txtSubject.Text = subject;

            // Lấy nội dung email gốc
            string originalBody =
                ReadMailForm.GetReadableBody(
                    replyMessage);

            // Trích dẫn email gốc
            rtbContent.Text =
                "\r\n\r\n" +

                "----- Original Message -----\r\n" +

                "From: " + replyMessage.From +
                "\r\n" +

                "Subject: " +
                replyMessage.Subject +

                "\r\n\r\n" + originalBody;

            rtbContent.SelectionStart = 0;
        }

        // Chọn tệp đính kèm
        private void btnBrowse_Click(
            object? sender, EventArgs e)
        {
            using OpenFileDialog dialog =
                new OpenFileDialog();

            dialog.Title = "Chọn tệp đính kèm";

            dialog.Filter =
                "All files (*.*)|*.*";

            dialog.Multiselect = true;

            if (dialog.ShowDialog(this)
                == DialogResult.OK)
            {
                foreach (string file
                    in dialog.FileNames)
                {
                    if (!attachments.Contains(file))
                    {
                        // Lưu đường dẫn thực tế
                        attachments.Add(file);

                        // Chỉ hiển thị tên tệp
                        lstAttachments.Items.Add(
                            Path.GetFileName(file));
                    }
                }
            }
        }

        // Xóa tệp khỏi danh sách đính kèm
        private void btnRemove_Click(
            object? sender, EventArgs e)
        {
            int index =
                lstAttachments.SelectedIndex;

            if (index < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn tệp cần xóa!");

                return;
            }

            attachments.RemoveAt(index);

            lstAttachments.Items.RemoveAt(index);
        }

        // Thay đổi trạng thái khi đang gửi thư
        private void SetSendingState(bool sending)
        {
            isSending = sending;

            btnSend.Enabled = !sending;
            btnBrowse.Enabled = !sending;
            btnRemove.Enabled = !sending;
            btnCancel.Enabled = !sending;

            txtName.Enabled = !sending;
            txtTo.Enabled = !sending;
            txtSubject.Enabled = !sending;

            chkHtml.Enabled = !sending;
            rtbContent.Enabled = !sending;
            lstAttachments.Enabled = !sending;
        }

        // Hiển thị trạng thái gửi email
        private void SetStatus(
            string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }

        // Gửi email qua SMTP
        private async void btnSend_Click(
            object? sender, EventArgs e)
        {
            // Ngăn gửi thư nhiều lần
            if (isSending)
                return;

            // Kiểm tra đã có tài khoản đăng nhập
            if (string.IsNullOrWhiteSpace(email)
                || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Vui lòng đăng nhập trước khi gửi email!");

                return;
            }

            string to = txtTo.Text.Trim();

            string subject =
                txtSubject.Text.Trim();

            string body = rtbContent.Text;

            // Kiểm tra người nhận
            if (!MailboxAddress.TryParse(
                to, out var recipient))
            {
                MessageBox.Show(
                    "Địa chỉ email người nhận không hợp lệ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra tiêu đề
            if (string.IsNullOrWhiteSpace(subject))
            {
                MessageBox.Show(
                    "Vui lòng nhập tiêu đề email!");

                return;
            }

            // Kiểm tra nội dung
            if (string.IsNullOrWhiteSpace(body)
                && attachments.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng nhập nội dung email!");

                return;
            }

            SetSendingState(true);

            SetStatus(
                "Đang gửi email...",
                Color.FromArgb(102, 120, 173));

            bool sent = false;
            string stage = "Tạo nội dung email";

            try
            {
                // Khởi tạo email
                MimeMessage message =
                    new MimeMessage();

                message.From.Add(
                    new MailboxAddress(
                        txtName.Text.Trim(),
                        email));

                message.To.Add(recipient);

                message.Subject = subject;

                // Thiết lập thông tin Reply
                if (replyMessage != null)
                {
                    foreach (string reference
                        in replyMessage.References)
                    {
                        message.References.Add(
                            reference);
                    }

                    if (!string.IsNullOrWhiteSpace(
                        replyMessage.MessageId))
                    {
                        message.InReplyTo =
                            replyMessage.MessageId;

                        message.References.Add(
                            replyMessage.MessageId);
                    }
                }

                // Tạo nội dung email
                BodyBuilder builder =
                    new BodyBuilder();

                if (chkHtml.Checked)
                {
                    builder.HtmlBody = body;
                }
                else
                {
                    builder.TextBody = body;
                }

                // Thêm các tệp đính kèm
                foreach (string file in attachments)
                {
                    if (!File.Exists(file))
                    {
                        throw new FileNotFoundException(
                            "Không tìm thấy tệp: " + file);
                    }

                    builder.Attachments.Add(file);
                }

                message.Body =
                    builder.ToMessageBody();

                // Khởi tạo SMTP Client
                using SmtpClient smtp =
                    new SmtpClient();

                smtp.Timeout = 60000;

                SecureSocketOptions security =
                    smtpPort == 587
                    ? SecureSocketOptions.StartTls
                    : SecureSocketOptions.SslOnConnect;

                // Kết nối SMTP Server
                stage = "Kết nối SMTP";

                SetStatus(
                    "Đang kết nối SMTP...",
                    Color.FromArgb(102, 120, 173));

                await smtp.ConnectAsync(
                    smtpHost,
                    smtpPort,
                    security);

                // Xác thực tài khoản
                stage = "Xác thực SMTP";

                SetStatus(
                    "Đang xác thực...",
                    Color.FromArgb(102, 120, 173));

                await smtp.AuthenticateAsync(
                    email,
                    password);

                // Gửi email
                stage = "Gửi dữ liệu email";

                SetStatus(
                    "Đang gửi email...",
                    Color.FromArgb(102, 120, 173));

                await smtp.SendAsync(message);

                sent = true;

                // Ngắt kết nối SMTP
                stage = "Ngắt kết nối SMTP";

                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                if (!sent)
                {
                    SetStatus(
                        "Gửi mail thất bại",
                        Color.FromArgb(183, 78, 89));

                    MessageBox.Show(
                        "Giai đoạn: " + stage +
                        "\r\n\r\n" + ex.ToString(),
                        "Lỗi SMTP",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetSendingState(false);
            }

            if (sent)
            {
                SetStatus(
                    "Đã gửi email",
                    Color.FromArgb(57, 125, 101));

                MessageBox.Show(
                    "Gửi email thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;

                Close();
            }
        }

        // Hủy soạn email
        private void btnCancel_Click(
            object? sender, EventArgs e)
        {
            if (isSending)
                return;

            DialogResult = DialogResult.Cancel;

            Close();
        }

        // Không đóng Form khi đang gửi email
        private void SendMailForm_FormClosing(
            object? sender,
            FormClosingEventArgs e)
        {
            if (isSending)
            {
                e.Cancel = true;
                return;
            }

            password = "";
        }
    }
}
