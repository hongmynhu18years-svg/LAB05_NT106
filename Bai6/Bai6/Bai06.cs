using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;

namespace Bai6
{
    public partial class Bai06 : Form
    {
        private ImapClient? imapClient;

        private string email = "";
        private string password = "";

        private string smtpHost = "";
        private int smtpPort;

        private bool isLoggedIn = false;
        private bool isBusy = false;

        private const int MaxEmails = 50;
        public Bai06()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
            chkPassword.Checked = false;

            txtImapHost.Text = "imap.gmail.com";
            txtSmtpHost.Text = "smtp.gmail.com";

            nudImapPort.Maximum = 65535;
            nudSmtpPort.Maximum = 65535;

            nudImapPort.Value = 993;
            nudSmtpPort.Value = 465;

            lvEmails.View = View.Details;
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.MultiSelect = false;
            lvEmails.HideSelection = false;

            colIndex.Text = "STT";
            lvEmails.OwnerDraw = true;

            lvEmails.DrawColumnHeader -= lvEmails_DrawColumnHeader;
            lvEmails.DrawColumnHeader += lvEmails_DrawColumnHeader;

            lvEmails.DrawItem += (s, e) => e.DrawDefault = true;

            lvEmails.DrawSubItem += (s, e) => e.DrawDefault = true;

            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnCompose.Click -= btnCompose_Click;
            btnCompose.Click += btnCompose_Click;
            btnReply.Click -= btnReply_Click;
            btnReply.Click += btnReply_Click;

            chkPassword.CheckedChanged -= chkPassword_CheckedChanged;
            chkPassword.CheckedChanged += chkPassword_CheckedChanged;

            lvEmails.DoubleClick -= lvEmails_DoubleClick;
            lvEmails.DoubleClick += lvEmails_DoubleClick;

            Shown += (s, e) => ResizeColumns();

            lvEmails.SizeChanged += (s, e) => ResizeColumns();

            FormClosing -= Bai06_FormClosing;
            FormClosing += Bai06_FormClosing;

            lblTotal.Text = "Total: 0";
            lblLoaded.Text = "Loaded: 0";

            SetStatus("Chưa kết nối", Color.FromArgb(102, 120, 173));

            UpdateControls();
        }
        private void lvEmails_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            using SolidBrush brush =
                new SolidBrush(Color.FromArgb(161, 175, 216));

            e.Graphics.FillRectangle(brush, e.Bounds);

            e.DrawText();
        }
        private void ResizeColumns()
        {
            if (lvEmails.Columns.Count < 4)
                return;

            int width = Math.Max(
                0, lvEmails.ClientSize.Width - 2);

            colIndex.Width = (int)(width * 0.08);
            colFrom.Width = (int)(width * 0.27);
            colSubject.Width = (int)(width * 0.42);

            colDate.Width = width
                - colIndex.Width
                - colFrom.Width
                - colSubject.Width;
        }
        private void UpdateControls()
        {
            bool canEdit = !isLoggedIn && !isBusy;

            txtEmail.Enabled = canEdit;
            txtPassword.Enabled = canEdit;

            txtImapHost.Enabled = canEdit;
            txtSmtpHost.Enabled = canEdit;

            nudImapPort.Enabled = canEdit;
            nudSmtpPort.Enabled = canEdit;

            chkPassword.Enabled = canEdit;

            btnLogin.Enabled = canEdit;

            btnLogout.Enabled = isLoggedIn && !isBusy;

            btnRefresh.Enabled = isLoggedIn && !isBusy;

            btnCompose.Enabled = isLoggedIn && !isBusy;

            btnReply.Enabled = isLoggedIn && !isBusy;

            lvEmails.Enabled = isLoggedIn && !isBusy;
        }
        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }
        private void chkPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
        }
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            // Ngăn hai lần đăng nhập chạy đồng thời.
            if (isBusy || isLoggedIn)
                return;

            email = txtEmail.Text.Trim();

            password = txtPassword.Text.Trim().Replace(" ", "");

            smtpHost = txtSmtpHost.Text.Trim();
            smtpPort = (int)nudSmtpPort.Value;

            string imapHost = txtImapHost.Text.Trim();

            int imapPort = (int)nudImapPort.Value;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                password = "";

                MessageBox.Show(
                    "Vui lòng nhập Email và App Password!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!MailboxAddress.TryParse(
                email, out _))
            {
                password = "";

                MessageBox.Show(
                    "Địa chỉ Email không hợp lệ!");

                return;
            }

            if (string.IsNullOrWhiteSpace(imapHost)
                || string.IsNullOrWhiteSpace(smtpHost))
            {
                password = "";

                MessageBox.Show(
                    "Vui lòng nhập địa chỉ Server!");

                return;
            }

            isBusy = true;
            UpdateControls();

            SetStatus("Đang kết nối IMAP...",
                Color.FromArgb(102, 120, 173));

            try
            {
                imapClient = new ImapClient();
                imapClient.Timeout = 60000;

                await imapClient.ConnectAsync(
                    imapHost,
                    imapPort,
                    SecureSocketOptions.SslOnConnect);

                SetStatus("Đang xác thực...",
                    Color.FromArgb(102, 120, 173));

                await imapClient.AuthenticateAsync(
                    email, password);

                SetStatus("Đang mở hộp thư...",
                    Color.FromArgb(102, 120, 173));

                await imapClient.Inbox.OpenAsync(
                    FolderAccess.ReadOnly);

                await LoadEmailsAsync();

                isLoggedIn = true;

                txtPassword.Clear();
                chkPassword.Checked = false;

                SetStatus("Đăng nhập thành công",
                    Color.FromArgb(57, 125, 101));

                MessageBox.Show(
                    "Đăng nhập thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string errorStage = lblStatus.Text;
                await CloseSessionAsync();

                SetStatus("Đăng nhập thất bại",
                    Color.FromArgb(183, 78, 89));

                MessageBox.Show(
                    "Giai đoạn xảy ra lỗi: " + errorStage
                    + "\r\n\r\n" + ex.ToString(),
                    "Chi tiết lỗi IMAP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isBusy = false;
                UpdateControls();
            }
        }
        private async Task LoadEmailsAsync()
        {
            if (imapClient == null || !imapClient.IsAuthenticated)
            {
                throw new InvalidOperationException("Chưa đăng nhập IMAP.");
            }

            var inbox = imapClient.Inbox;

            if (!inbox.IsOpen)
            {
                await inbox.OpenAsync(
                    FolderAccess.ReadOnly);
            }

            SetStatus("Đang kiểm tra hộp thư (NOOP)...",
                Color.FromArgb(102, 120, 173));
            await imapClient.NoOpAsync();

            lvEmails.Items.Clear();

            int total = inbox.Count;

            lblTotal.Text = "Total: " + total;
            lblLoaded.Text = "Loaded: 0";

            if (total == 0)
                return;

            int startIndex = Math.Max(0, total - MaxEmails);

            SetStatus("Đang tải danh sách email (FETCH)...",
                Color.FromArgb(102, 120, 173));

            var summaries = await inbox.FetchAsync(
                startIndex,
                total - 1,
                MessageSummaryItems.UniqueId |
                MessageSummaryItems.Envelope);

            int index = 1;

            foreach (var summary in summaries
                .OrderByDescending(
                    x => x.Envelope?.Date
                        ?? DateTimeOffset.MinValue))
            {
                var envelope = summary.Envelope;

                string from =
                    envelope?.From?.ToString()
                    ?? "(Không rõ người gửi)";

                string subject =
                    string.IsNullOrWhiteSpace(
                        envelope?.Subject)
                    ? "(Không có tiêu đề)"
                    : envelope!.Subject!;

                string date =
                    envelope?.Date?.LocalDateTime
                        .ToString("dd/MM/yyyy HH:mm")
                    ?? "";

                ListViewItem item =
                    new ListViewItem(index.ToString());

                item.SubItems.Add(from);
                item.SubItems.Add(subject);
                item.SubItems.Add(date);

                item.Tag = summary.UniqueId;

                lvEmails.Items.Add(item);

                index++;
            }

            lblLoaded.Text =
                "Loaded: " + lvEmails.Items.Count;

            ResizeColumns();
        }
        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (!isLoggedIn || isBusy)
                return;

            isBusy = true;
            UpdateControls();

            SetStatus("Đang tải email...",
                Color.FromArgb(102, 120, 173));

            try
            {
                await LoadEmailsAsync();

                SetStatus("Đã cập nhật email",
                    Color.FromArgb(57, 125, 101));
            }
            catch (Exception ex)
            {
                string errorStage = lblStatus.Text;
                await CloseSessionAsync();

                SetStatus("Vui lòng đăng nhập lại",
                    Color.FromArgb(183, 78, 89));

                MessageBox.Show(
                    "Giai đoạn xảy ra lỗi: " + errorStage
                    + "\r\n\r\n" + ex.ToString(),
                    "Chi tiết lỗi IMAP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isBusy = false;
                UpdateControls();
            }
        }
        private async Task<MimeMessage?> GetSelectedEmailAsync()
        {
            if (lvEmails.SelectedItems.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn một email!");

                return null;
            }

            if (imapClient == null
                || !imapClient.IsAuthenticated)
            {
                throw new InvalidOperationException(
                    "Chưa đăng nhập IMAP.");
            }

            if (lvEmails.SelectedItems[0].Tag
                is not UniqueId uid)
            {
                return null;
            }

            return await imapClient.Inbox
                .GetMessageAsync(uid);
        }
        private async void lvEmails_DoubleClick(object? sender, EventArgs e)
        {
            if (!isLoggedIn || isBusy)
                return;

            isBusy = true;
            UpdateControls();

            try
            {
                MimeMessage? message = await GetSelectedEmailAsync();

                if (message == null)
                    return;

                using ReadMailForm readForm = new ReadMailForm(message);

                if (readForm.ShowDialog(this) == DialogResult.OK)
                {
                    OpenComposeForm(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đọc email: " + ex.Message);
            }
            finally
            {
                isBusy = false;
                UpdateControls();
            }
        }
        private void btnCompose_Click(object? sender, EventArgs e)
        {
            if (!isLoggedIn || isBusy)
                return;

            isBusy = true;
            UpdateControls();
            try
            {
                OpenComposeForm(null);
            }
            finally
            {
                isBusy = false;
                UpdateControls();
            }
        }
        private async void btnReply_Click(object? sender, EventArgs e)
        {
            if (!isLoggedIn || isBusy)
                return;

            isBusy = true;
            UpdateControls();

            try
            {
                MimeMessage? message =
                    await GetSelectedEmailAsync();

                if (message != null)
                {
                    OpenComposeForm(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi trả lời email: " + ex.Message);
            }
            finally
            {
                isBusy = false;
                UpdateControls();
            }
        }
        private void OpenComposeForm(
            MimeMessage? replyMessage)
        {
            using SendMailForm sendForm =
                new SendMailForm(
                    email,
                    password,
                    smtpHost,
                    smtpPort,
                    replyMessage);

            sendForm.ShowDialog(this);
        }
        private async Task CloseSessionAsync()
        {
            if (imapClient != null)
            {
                try
                {
                    if (imapClient.IsConnected)
                    {
                        await imapClient
                            .DisconnectAsync(true);
                    }
                }
                catch
                {

                }
                finally
                {
                    imapClient.Dispose();
                    imapClient = null;
                }
            }

            isLoggedIn = false;

            email = "";
            password = "";

            txtPassword.Clear();
            chkPassword.Checked = false;

            lvEmails.Items.Clear();

            lblTotal.Text = "Total: 0";
            lblLoaded.Text = "Loaded: 0";
        }
        private async void btnLogout_Click(object? sender, EventArgs e)
        {
            if (!isLoggedIn || isBusy)
                return;

            isBusy = true;
            UpdateControls();

            try
            {
                await CloseSessionAsync();

                txtEmail.Clear();

                SetStatus("Đã đăng xuất", Color.FromArgb(102, 120, 173));
            }
            finally
            {
                isBusy = false;
                UpdateControls();
            }
        }
        private void Bai06_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (isBusy)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "Chương trình đang xử lý dữ liệu!");

                return;
            }

            imapClient?.Dispose();
            imapClient = null;

            password = "";
            txtPassword.Clear();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {

        }
    }
}
