using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // penting untuk SQL
using System.Data;

namespace perpus
{
    internal class koneksi
    {
        // 🔹 Tambahan: biar bisa diakses dari semua form (UCPenulis, Regist, dll)
        public static string connStr = @"   Data Source=LAPTOP-UH3ULTU9;Initial Catalog=perpustakaan_bufajar;Integrated Security=True;";

        // 🔹 Koneksi utama
        public SqlConnection conn = new SqlConnection(connStr);

        // 🔹 Buka koneksi
        public void bukaKoneksi()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }

        // 🔹 Tutup koneksi
        public void tutupKoneksi()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        // 🔹 Class Model untuk session (menyimpan nama user login)
        public static class Model
        {
            private static string _name;
            public static string name
            {
                get { return _name; }
                set { _name = value; }
            }
        }
    }
}
