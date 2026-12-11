using System;
using System.Drawing;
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
        private const int MaxEmailsToLoad = 20;

        public Form1()
        {
            InitializeComponent();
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

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    lblTotal.Text = $"Total: {inbox.Count}";

                    var unreadUids = await inbox.SearchAsync(SearchQuery.NotSeen);
                    lblRecent.Text = $"Recent: {unreadUids.Count}";

                    int startIndex = Math.Max(0, inbox.Count - MaxEmailsToLoad);
                    int rowIndex = 0;

                    for (int i = inbox.Count - 1; i >= startIndex; i--)
                    {
                        var message = await inbox.GetMessageAsync(i);

                        string subject = string.IsNullOrWhiteSpace(message.Subject) ? "(No Subject)" : message.Subject;
                        string fromText = message.From.ToString();
                        string timeText = message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                        var item = new ListViewItem(subject);
                        item.SubItems.Add(fromText);
                        item.SubItems.Add(timeText);
                        item.BackColor = (rowIndex % 2 == 0)
                            ? Color.FromArgb(14, 22, 46)
                            : Color.FromArgb(20, 18, 44);

                        lvEmails.Items.Add(item);
                        rowIndex++;
                    }

                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể đọc hộp thư IMAP:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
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