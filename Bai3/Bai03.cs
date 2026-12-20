using System;
using System.Windows.Forms;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;

namespace Bai3
{
    public partial class Bai03 : Form
    {
        private const string POPHost = "pop.gmail.com";
        private const int POPPort = 995;
        private const int MaxEmails = 20;
        public Bai03()
        {
            InitializeComponent();
            lvEmails.OwnerDraw = true;
            lvEmails.DrawColumnHeader += lvEmails_DrawColumnHeader;
            lvEmails.DrawItem += (s, e) => e.DrawDefault = true;
            lvEmails.DrawSubItem += (s, e) => e.DrawDefault = true;

            txtPassword.UseSystemPasswordChar = true;

            lvEmails.View = View.Details;
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.MultiSelect = false;

            lblTotal.Text = "Total: 0";
            lblLoaded.Text = "Loaded: 0";
            lblStatus.Text = "Chưa kết nối";

            int totalWidth = lvEmails.ClientSize.Width - 2;

            colSubject.Width = (int)(totalWidth * 0.4);
            colFrom.Width = (int)(totalWidth * 0.3);

            colDate.Width = totalWidth
                            - colSubject.Width
                            - colFrom.Width;

            btnLogin.Click += btnLogin_Click;
            lvEmails.DoubleClick += lvEmails_DoubleClick;

        }
        private void lvEmails_DrawColumnHeader( object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            using SolidBrush brush =   new SolidBrush(Color.FromArgb(161, 175, 216));

            e.Graphics.FillRectangle(brush, e.Bounds);

            e.DrawText();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            string password = txtPassword.Text.Trim().Replace(" ", "");

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập Email và App Password!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnLogin.Enabled = false;
            txtEmail.Enabled = false;
            txtPassword.Enabled = false;
            lvEmails.Enabled = false;

            lvEmails.Items.Clear();

            lblTotal.Text = "Total: 0";
            lblLoaded.Text = "Loaded: 0";
            lblStatus.Text = "Đang kết nối...";
            lblStatus.ForeColor = Color.FromArgb(102, 120, 173);

            try
            {
                using var client = new Pop3Client();

                await client.ConnectAsync(
                    POPHost,
                    POPPort,
                    SecureSocketOptions.SslOnConnect);

                lblStatus.Text = "Đang xác thực...";

                await client.AuthenticateAsync(
                    email, password);

                int total = client.Count;

                lblTotal.Text = "Total: " + total;

                int limit = Math.Min(total, MaxEmails);

                lblStatus.Text = "Đang tải email...";

                for (int i = total - 1; i >= total - limit; i--)
                {
                    MimeMessage message =
                        await client.GetMessageAsync(i);

                    string subject =
                        string.IsNullOrWhiteSpace(
                            message.Subject)
                        ? "(Không có tiêu đề)"
                        : message.Subject;

                    ListViewItem item = new ListViewItem(subject);

                    item.SubItems.Add(message.From.ToString());

                    item.SubItems.Add(message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm"));

                    item.Tag = message;

                    lvEmails.Items.Add(item);

                    lblLoaded.Text = "Loaded: " + lvEmails.Items.Count;
                }

                await client.DisconnectAsync(true);

                lblStatus.Text = "Đã tải email thành công";
                lblStatus.ForeColor = Color.FromArgb(57, 125, 101);

                MessageBox.Show(
                    "Đăng nhập thành công!\n" +
                    "Tổng số email: " + total + "\n" +
                    "Số email đã tải: " +
                    lvEmails.Items.Count,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Thao tác thất bại";
                lblStatus.ForeColor = Color.FromArgb(183, 78, 89);

                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Lỗi POP3",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                txtEmail.Enabled = true;
                txtPassword.Enabled = true;
                lvEmails.Enabled = true;

                txtPassword.Clear();
            }
        }
        private void lvEmails_DoubleClick(object? sender, EventArgs e)
        {
            if (lvEmails.SelectedItems.Count == 0)
            {
                return;
            }

            if (lvEmails.SelectedItems[0].Tag is not MimeMessage message)
            {
                return;
            }

            string body =
                message.TextBody ??
                message.HtmlBody ??
                "(Không có nội dung)";

            using Form readForm = new Form();

            readForm.Text = message.Subject ?? "Đọc email";

            readForm.Size = new Size(750, 500);

            readForm.StartPosition = FormStartPosition.CenterParent;

            TextBox txtContent = new TextBox();

            txtContent.Multiline = true;
            txtContent.ReadOnly = true;
            txtContent.ScrollBars = ScrollBars.Both;
            txtContent.Dock = DockStyle.Fill;

            txtContent.Text =
                "From: " + message.From + "\r\n" +
                "To: " + message.To + "\r\n" +
                "Subject: " + message.Subject + "\r\n" +
                "Date: " +
                message.Date.LocalDateTime
                    .ToString("dd/MM/yyyy HH:mm") +
                "\r\n\r\n" + body;

            readForm.Controls.Add(txtContent);

            readForm.ShowDialog(this);
        }
        private void chkPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
        }
        private void Bai03_Load(   object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            chkPassword.Checked = false;
            lblTotal.Text = "Total: 0";
            lblLoaded.Text = "Loaded: 0";
            lblStatus.Text = "Chưa kết nối";
        }
    }
}

