using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace BAI05
{
    public class DatabaseHelper
    {
        private static readonly string dbFile = "HomNayAnGi.db";
        private static readonly string connString = $"Data Source={dbFile};Version=3;";

        public static void InitDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
            }

            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS MonAn (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenMonAn TEXT UNIQUE NOT NULL,
                        HinhAnh TEXT,
                        NguoiDongGop TEXT
                    );";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool InsertFood(string tenMon, string hinhAnh, string nguoiDongGop)
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                // INSERT OR IGNORE giúp bỏ qua nếu món ăn đã tồn tại trong CSDL
                string sql = "INSERT OR REPLACE INTO MonAn (TenMonAn, HinhAnh, NguoiDongGop) VALUES (@ten, @anh, @nguoi)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", tenMon);
                    cmd.Parameters.AddWithValue("@anh", hinhAnh);
                    cmd.Parameters.AddWithValue("@nguoi", nguoiDongGop);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static DataTable GetAllFoods()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = "SELECT TenMonAn AS [Tên món ăn], NguoiDongGop AS [Người đóng góp] FROM MonAn";
                using (var adapter = new SQLiteDataAdapter(sql, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static DataRow GetRandomFood()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = "SELECT TenMonAn, HinhAnh, NguoiDongGop FROM MonAn ORDER BY RANDOM() LIMIT 1";
                using (var adapter = new SQLiteDataAdapter(sql, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
    }
}