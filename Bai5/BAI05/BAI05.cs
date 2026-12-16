using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;

namespace BAI05
{
    public partial class BAI05 : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public BAI05()
        {
            InitializeComponent();

            // User-Agent định danh ứng dụng để không bị Wikimedia chặn
            if (httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
            {
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("NT106Lab5App/1.0 (UIT-Student-Project)");
            }

            this.btnTaiDongGop.Click += this.btnTaiDongGop_Click;

            lblTenMonAn.AutoSize = false;
            lblTenMonAn.Location = new Point(70, 505);
            lblTenMonAn.Size = new Size(550, 24);
            lblTenMonAn.TextAlign = ContentAlignment.MiddleCenter;
            lblTenMonAn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTenMonAn.ForeColor = Color.FromArgb(35, 78, 120);

            lblNguoiDongGop.AutoSize = false;
            lblNguoiDongGop.Location = new Point(70, 532);
            lblNguoiDongGop.Size = new Size(550, 22);
            lblNguoiDongGop.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void BAI05_Load(object sender, EventArgs e)
        {
            DatabaseHelper.InitDatabase();
            LoadDanhSachMonAn();
        }

        private void LoadDanhSachMonAn()
        {
            dgvMonAn.DataSource = DatabaseHelper.GetAllFoods();
        }

        private void btnTaiDongGop_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtAppPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập Email và App Password!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnTaiDongGop.Enabled = false;
                btnTaiDongGop.Text = "Đang tải...";

                using (var client = new ImapClient())
                {
                    client.Connect("imap.gmail.com", 993, true);
                    client.Authenticate(email, pass);

                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadWrite);

                    var query = SearchQuery.NotSeen.And(SearchQuery.SubjectContains("Đóng góp món ăn"));
                    var uids = inbox.Search(query);

                    int countMonMoi = 0;
                    foreach (var uid in uids)
                    {
                        var message = inbox.GetMessage(uid);

                        var senderInfo = message.From.Mailboxes.FirstOrDefault();
                        string nguoiDongGop = (senderInfo != null && !string.IsNullOrWhiteSpace(senderInfo.Name))
                            ? senderInfo.Name
                            : "Người ẩn danh";

                        string body = message.TextBody ?? "";
                        string[] rawLines = body.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                        // Gom dòng để xử lý trường hợp Gmail tự xuống dòng giữa link dài
                        var danhSachMon = new List<(string TenMon, string LinkAnh)>();
                        foreach (string rawLine in rawLines)
                        {
                            string line = rawLine.Trim();
                            if (line == "--") break; // Bỏ qua chữ ký cuối email

                            if (line.Contains(";"))
                            {
                                string[] parts = line.Split(new[] { ';' }, 2);
                                string tenMon = parts[0].Trim();
                                string linkAnh = parts[1].Trim().Trim('<', '>');
                                if (!string.IsNullOrEmpty(tenMon))
                                {
                                    danhSachMon.Add((tenMon, linkAnh));
                                }
                            }
                            else if (danhSachMon.Count > 0)
                            {
                                var last = danhSachMon[danhSachMon.Count - 1];
                                string fullLink = (last.LinkAnh + line).Trim('<', '>');
                                danhSachMon[danhSachMon.Count - 1] = (last.TenMon, fullLink);
                            }
                        }

                        foreach (var mon in danhSachMon)
                        {
                            if (DatabaseHelper.InsertFood(mon.TenMon, mon.LinkAnh, nguoiDongGop))
                            {
                                countMonMoi++;
                            }
                        }

                        inbox.AddFlags(uid, MessageFlags.Seen, true);
                    }

                    client.Disconnect(true);
                    LoadDanhSachMonAn();
                    MessageBox.Show($"Đã xử lý {uids.Count} email và thêm {countMonMoi} món ăn mới!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối mail: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTaiDongGop.Enabled = true;
                btnTaiDongGop.Text = "Tải đóng góp từ Mail";
            }
        }

        private async void btnRandom_Click(object sender, EventArgs e)
        {
            DataRow row = DatabaseHelper.GetRandomFood();
            if (row == null)
            {
                MessageBox.Show("Chưa có món ăn nào trong CSDL. Hãy tải đóng góp trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblTenMonAn.Text = "Món ăn: " + row["TenMonAn"].ToString();
            lblNguoiDongGop.Text = "Người đóng góp: " + row["NguoiDongGop"].ToString();

            string imageUrl = row["HinhAnh"].ToString().Trim().Trim('<', '>');
            picMonAn.Image?.Dispose();
            picMonAn.Image = null;

            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            try
            {
                btnRandom.Enabled = false;
                byte[] imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                using (var ms = new MemoryStream(imageBytes))
                using (var tempImage = Image.FromStream(ms))
                {
                    picMonAn.Image = new Bitmap(tempImage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không tải được ảnh từ link:\n{imageUrl}\n\nLỗi: {ex.Message}", "Lỗi tải ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnRandom.Enabled = true;
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void txtAppPassword_TextChanged(object sender, EventArgs e) { }
        private void dgvMonAn_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}