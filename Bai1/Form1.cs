using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net.NetworkInformation;
namespace Bai1
{
    public partial class Form1 : Form
    {
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 465;
        private const long MaxAttachmentBytes = 25L * 1024 * 1024; // Gmail giới hạn 25MB

        private readonly List<string> attachmentPaths = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        // ---------- Đính kèm file / ảnh ----------
        private void btnAttach_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Multiselect = true;
                dialog.Title = "Chọn file hoặc ảnh để đính kèm";
                dialog.Filter = "Tất cả file|*.*|Ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                foreach (string path in dialog.FileNames)
                {
                    if (attachmentPaths.Contains(path)) continue;
                    attachmentPaths.Add(path);
                    lstAttachments.Items.Add(Path.GetFileName(path));
                }
            }
        }

        private void btnRemoveAttach_Click(object sender, EventArgs e)
        {
            int index = lstAttachments.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Hãy chọn file cần xóa trong danh sách.");
                return;
            }
            attachmentPaths.RemoveAt(index);
            lstAttachments.Items.RemoveAt(index);
        }

        // ---------- Kiểm tra dữ liệu ----------
        private bool TryValidateInput(out InternetAddressList recipients)
        {
            recipients = null;

            if (!MailboxAddress.TryParse(txtFrom.Text.Trim(), out _))
            {
                MessageBox.Show("Địa chỉ From không đúng định dạng email.\nVí dụ: ten@gmail.com",
                    "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFrom.Focus();
                return false;
            }

            // Cho phép nhiều người nhận, ngăn cách bằng dấu , hoặc ;
            string toText = txtTo.Text.Replace(';', ',').Trim();
            if (!InternetAddressList.TryParse(toText, out recipients) || recipients.Mailboxes.Count() == 0)
            {
                MessageBox.Show("Địa chỉ To không đúng định dạng email.\nNhiều người nhận thì ngăn cách bằng dấu phẩy.",
                    "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                var answer = MessageBox.Show("Email chưa có tiêu đề. Vẫn gửi?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer == DialogResult.No)
                {
                    txtSubject.Focus();
                    return false;
                }
            }

            long totalSize = attachmentPaths.Sum(path => new FileInfo(path).Length);
            if (totalSize > MaxAttachmentBytes)
            {
                MessageBox.Show("Tổng dung lượng file đính kèm vượt quá 25MB (giới hạn của Gmail).",
                    "File quá lớn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // ---------- Gửi mail ----------
        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (!TryValidateInput(out InternetAddressList recipients))
                return;

            string appPassword = AskAppPassword();
            if (!NetworkInterface.GetIsNetworkAvailable())
            {
                MessageBox.Show("Không kết nối được tới server. Hãy kiểm tra mạng.", "Lỗi mạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(appPassword))
                return;

            string from = txtFrom.Text.Trim();
            string subject = txtSubject.Text;
            string body = rtxtBody.Text;
            bool isHtml = chkHtml.Checked;
            var files = new List<string>(attachmentPaths);

            btnSend.Enabled = false;
            try
            {
                await Task.Run(() => SendEmail(from, recipients, subject, body, isHtml, files, appPassword));
                MessageBox.Show("Gửi mail thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.\n\n" +
                    "- Phải dùng App Password (16 ký tự), không phải mật khẩu Gmail.\n" +
                    "- Tài khoản phải bật xác minh 2 bước.\n" +
                    "- From phải trùng với tài khoản đã tạo App Password.",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SmtpCommandException ex)
            {
                MessageBox.Show("Server từ chối gửi thư: " + ex.Message, "Lỗi SMTP",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) when (ex is System.Net.Sockets.SocketException
                           || ex is TimeoutException
                           || ex is ServiceNotConnectedException)
            {
                MessageBox.Show("Không kết nối được tới server. Hãy kiểm tra mạng.", "Lỗi mạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show("Không tìm thấy file đính kèm: " + ex.Message, "Lỗi file",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Lỗi đọc/ghi hoặc đường truyền bị ngắt: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi mail thất bại: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }

        private void SendEmail(string from, InternetAddressList recipients, string subject,
            string body, bool isHtml, List<string> files, string appPassword)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(from, from));
            message.To.AddRange(recipients);
            message.Subject = subject;

            var builder = new BodyBuilder();
            if (isHtml)
                builder.HtmlBody = body;
            else
                builder.TextBody = body;

            foreach (string path in files)
                builder.Attachments.Add(path); // file, ảnh, pdf... đều dùng được

            message.Body = builder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.Connect(SmtpHost, SmtpPort, true);   // smtp host, port, use ssl
                client.Authenticate(from, appPassword);     // gmail account, app password
                client.Send(message);
                client.Disconnect(true);
            }
        }

        private string AskAppPassword()
        {
            using (var dialog = new Form())
            using (var label = new Label())
            using (var textBox = new TextBox())
            using (var okButton = new Button())
            {
                dialog.Text = "Xác thực Gmail";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ClientSize = new Size(360, 110);

                label.Text = "Nhập App Password của Gmail:";
                label.SetBounds(12, 12, 336, 20);

                textBox.UseSystemPasswordChar = true;
                textBox.SetBounds(12, 38, 336, 25);

                okButton.Text = "OK";
                okButton.DialogResult = DialogResult.OK;
                okButton.SetBounds(268, 72, 80, 28);

                dialog.Controls.AddRange(new Control[] { label, textBox, okButton });
                dialog.AcceptButton = okButton;

                return dialog.ShowDialog(this) == DialogResult.OK ? textBox.Text : null;
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void lblFrom_Click(object sender, EventArgs e) { }
        private void txtFrom_TextChanged(object sender, EventArgs e) { }
        private void lblTo_Click(object sender, EventArgs e) { }
        private void txtTo_TextChanged(object sender, EventArgs e) { }
        private void lblSubject_Click(object sender, EventArgs e) { }
        private void txtSubject_TextChanged(object sender, EventArgs e) { }
        private void lblBody_Click(object sender, EventArgs e) { }
        private void rtxtBody_TextChanged(object sender, EventArgs e) { }
        private void lstAttachments_SelectedIndexChanged(object sender, EventArgs e) { }
        private void chkHtml_CheckedChanged(object sender, EventArgs e) { }
    }
}