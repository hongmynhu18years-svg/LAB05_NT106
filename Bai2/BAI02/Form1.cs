using System;
using System.Drawing;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;

namespace BAI04
{
    public partial class Form1 : Form
    {
        private const string ImapHost = "imap.gmail.com";
        private const int ImapPort = 993;

        private string _currentEmail = string.Empty;
        private string _currentPassword = string.Empty;

        public Form1()
        {
            InitializeComponent();
            lvEmails.DoubleClick += lvEmails_DoubleClick;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string appPassword = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(appPassword))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và App Password.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetLoadingState(true);
            lvEmails.Items.Clear();

            try
            {
                using (var client = new ImapClient())
                {
                    await client.ConnectAsync(ImapHost, ImapPort, true);
                    await client.AuthenticateAsync(email, appPassword);

                    _currentEmail = email;
                    _currentPassword = appPassword;

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    lblTotal.Text = $"Total: {inbox.Count}";

                    var unreadUids = await inbox.SearchAsync(SearchQuery.NotSeen);
                    lblRecent.Text = $"Recent: {unreadUids.Count}";

                    // Lấy toàn bộ UID trong Inbox rồi đảo ngược để mail mới nhất lên đầu
                    var allUids = await inbox.SearchAsync(SearchQuery.All);
                    allUids.Reverse();

                    var summaries = await inbox.FetchAsync(
                        allUids,
                        MessageSummaryItems.Envelope | MessageSummaryItems.InternalDate | MessageSummaryItems.UniqueId);

                    lvEmails.BeginUpdate();
                    int rowIndex = 0;

                    foreach (var summary in summaries)
                    {
                        var envelope = summary.Envelope;
                        string subject = string.IsNullOrWhiteSpace(envelope?.Subject)
                            ? "(No Subject)"
                            : envelope.Subject;

                        string fromText = envelope?.From?.ToString() ?? string.Empty;
                        DateTimeOffset dateValue = summary.InternalDate ?? envelope?.Date ?? DateTimeOffset.MinValue;
                        string timeText = dateValue == DateTimeOffset.MinValue
                            ? string.Empty
                            : dateValue.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                        var item = new ListViewItem(subject);
                        item.SubItems.Add(fromText);
                        item.SubItems.Add(timeText);
                        item.Tag = summary.UniqueId;
                        item.BackColor = (rowIndex % 2 == 0)
                            ? Color.FromArgb(14, 22, 46)
                            : Color.FromArgb(20, 18, 44);

                        lvEmails.Items.Add(item);
                        rowIndex++;
                    }

                    // Căn cột cuối khít phần còn lại của ListView để không dư cột trống
                    colTime.Width = -2;
                    lvEmails.EndUpdate();

                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                lvEmails.EndUpdate();
                MessageBox.Show($"Không thể đọc hộp thư IMAP:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async void lvEmails_DoubleClick(object sender, EventArgs e)
        {
            if (lvEmails.SelectedItems.Count == 0)
                return;

            var selectedItem = lvEmails.SelectedItems[0];
            if (!(selectedItem.Tag is UniqueId uid))
                return;

            if (string.IsNullOrEmpty(_currentEmail) || string.IsNullOrEmpty(_currentPassword))
                return;

            UseWaitCursor = true;
            lvEmails.Enabled = false;

            try
            {
                using (var client = new ImapClient())
                {
                    await client.ConnectAsync(ImapHost, ImapPort, true);
                    await client.AuthenticateAsync(_currentEmail, _currentPassword);

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    var message = await inbox.GetMessageAsync(uid);
                    await client.DisconnectAsync(true);

                    string subject = string.IsNullOrWhiteSpace(message.Subject) ? "(No Subject)" : message.Subject;
                    string from = message.From?.ToString() ?? "(Không rõ người gửi)";
                    string date = message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                    string body = !string.IsNullOrWhiteSpace(message.TextBody)
                        ? message.TextBody
                        : ConvertHtmlToPlainText(message.HtmlBody);

                    if (string.IsNullOrWhiteSpace(body))
                        body = "(Email này không có nội dung văn bản)";

                    ShowEmailDetailDialog(subject, from, date, body);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải nội dung email:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lvEmails.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private void ShowEmailDetailDialog(string subject, string from, string date, string body)
        {
            using (var detailForm = new Form())
            {
                detailForm.Text = $"CHI TIẾT EMAIL // {subject}";
                detailForm.Size = new Size(760, 560);
                detailForm.StartPosition = FormStartPosition.CenterParent;
                detailForm.BackColor = Color.FromArgb(10, 14, 30);
                detailForm.ForeColor = Color.FromArgb(220, 240, 255);
                detailForm.Font = new Font("Consolas", 10F, FontStyle.Regular);

                var pnlHeader = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 115,
                    Padding = new Padding(14, 10, 14, 10),
                    BackColor = Color.FromArgb(16, 24, 52)
                };

                var lblSubject = new Label
                {
                    Text = $"Subject: {subject}",
                    Dock = DockStyle.Top,
                    Height = 32,
                    ForeColor = Color.FromArgb(0, 245, 255),
                    Font = new Font("Consolas", 11F, FontStyle.Bold),
                    AutoEllipsis = true
                };

                var lblFrom = new Label
                {
                    Text = $"From:    {from}",
                    Dock = DockStyle.Top,
                    Height = 28,
                    ForeColor = Color.FromArgb(255, 90, 190),
                    AutoEllipsis = true
                };

                var lblDate = new Label
                {
                    Text = $"Date:    {date}",
                    Dock = DockStyle.Top,
                    Height = 26,
                    ForeColor = Color.FromArgb(180, 210, 240)
                };

                pnlHeader.Controls.Add(lblDate);
                pnlHeader.Controls.Add(lblFrom);
                pnlHeader.Controls.Add(lblSubject);

                var txtBody = new TextBox
                {
                    Dock = DockStyle.Fill,
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Both,
                    WordWrap = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(12, 18, 38),
                    ForeColor = Color.FromArgb(230, 242, 255),
                    Font = new Font("Consolas", 10F, FontStyle.Regular),
                    Text = body.Trim()
                };

                var pnlBottom = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 46,
                    Padding = new Padding(10, 6, 14, 8),
                    BackColor = Color.FromArgb(10, 14, 30)
                };

                var btnClose = new Button
                {
                    Text = "ĐÓNG",
                    Dock = DockStyle.Right,
                    Width = 110,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(22, 34, 68),
                    ForeColor = Color.FromArgb(0, 245, 255),
                    Font = new Font("Consolas", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderColor = Color.FromArgb(255, 70, 180);
                btnClose.FlatAppearance.BorderSize = 1;
                btnClose.Click += (s, args) => detailForm.Close();

                pnlBottom.Controls.Add(btnClose);

                detailForm.Controls.Add(txtBody);
                detailForm.Controls.Add(pnlHeader);
                detailForm.Controls.Add(pnlBottom);

                detailForm.ShowDialog(this);
            }
        }

        private string ConvertHtmlToPlainText(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            // Loại bỏ thẻ style và script trước khi bóc tách text
            string cleaned = Regex.Replace(html, @"<(script|style)\b[^<]*(?:(?!<\/\1>)<[^<]*)*<\/\1>", string.Empty, RegexOptions.IgnoreCase);
            cleaned = Regex.Replace(cleaned, @"<br\s*/?>", Environment.NewLine, RegexOptions.IgnoreCase);
            cleaned = Regex.Replace(cleaned, @"</(p|div|tr|li|h[1-6])>", Environment.NewLine, RegexOptions.IgnoreCase);
            cleaned = Regex.Replace(cleaned, @"<[^>]+>", string.Empty);
            cleaned = WebUtility.HtmlDecode(cleaned);

            // Thu gọn các dòng trống liên tiếp
            cleaned = Regex.Replace(cleaned, @"(\r?\n\s*){3,}", Environment.NewLine + Environment.NewLine);
            return cleaned;
        }

        private void SetLoadingState(bool isLoading)
        {
            btnLogin.Enabled = !isLoading;
            txtEmail.Enabled = !isLoading;
            txtPassword.Enabled = !isLoading;
            UseWaitCursor = isLoading;
        }
    }
}