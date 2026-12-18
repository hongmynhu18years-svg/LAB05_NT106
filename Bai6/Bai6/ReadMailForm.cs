
using System;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MimeKit;

namespace Bai6
{
    public partial class ReadMailForm : Form
    {
        private MimeMessage? message;

        // Constructor mặc định dành cho Designer
        public ReadMailForm()
        {
            InitializeComponent();

            btnReply.Click -= btnReply_Click;
            btnReply.Click += btnReply_Click;

            btnClose.Click -= btnClose_Click;
            btnClose.Click += btnClose_Click;
        }

        // Constructor nhận email từ Form chính
        public ReadMailForm(MimeMessage message)
            : this()
        {
            this.message = message;

            DisplayEmail();
        }

        // Hiển thị thông tin email
        private void DisplayEmail()
        {
            if (message == null)
                return;

            txtFrom.Text = message.From.ToString();

            txtTo.Text = message.To.ToString();

            txtSubject.Text = message.Subject
                ?? "(Không có tiêu đề)";

            txtDate.Text = message.Date.LocalDateTime
                .ToString("dd/MM/yyyy HH:mm");

            // Hiển thị tên các tệp đính kèm
            var attachments = message.Attachments
                .Select(attachment =>
                {
                    if (attachment is MimePart part)
                    {
                        return part.FileName
                            ?? "(Không có tên)";
                    }

                    if (attachment is MessagePart)
                        return "Email đính kèm";

                    return "Tệp đính kèm";
                })
                .ToList();

            txtAttachment.Text =
                attachments.Count == 0
                ? "Không có"
                : string.Join(", ", attachments);

            // Hiển thị nội dung email
            rtbBody.Text = GetReadableBody(message);

            rtbBody.SelectionStart = 0;
            rtbBody.ScrollToCaret();
        }

        // Chuyển nội dung email thành văn bản
        public static string GetReadableBody(
            MimeMessage message)
        {
            // Ưu tiên nội dung Plain Text
            if (!string.IsNullOrWhiteSpace(
                message.TextBody))
            {
                return message.TextBody;
            }

            // Nếu email chỉ chứa HTML
            if (!string.IsNullOrWhiteSpace(
                message.HtmlBody))
            {
                string html = message.HtmlBody;

                html = Regex.Replace(
                    html,
                    @"<(script|style)\b[^>]*>.*?</\1>",
                    "",
                    RegexOptions.IgnoreCase |
                    RegexOptions.Singleline);

                html = Regex.Replace(
                    html,
                    @"<br\s*/?>|</p>|</div>",
                    "\r\n",
                    RegexOptions.IgnoreCase);

                html = Regex.Replace(
                    html,
                    "<[^>]+>",
                    "");

                return WebUtility.HtmlDecode(html);
            }

            return "(Không có nội dung)";
        }

        // Nhấn nút Reply
        private void btnReply_Click(
            object? sender, EventArgs e)
        {
            if (message == null)
                return;

            DialogResult = DialogResult.OK;
            Close();
        }

        // Nhấn nút đóng
        private void btnClose_Click(
            object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
