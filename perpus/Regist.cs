using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // penting untuk koneksi database

namespace perpus
{
    public partial class Regist : Form
    {
        SqlConnection conn;
        SqlCommand cmd;

        public Regist()
        {
            InitializeComponent();
        }

        // 🔹 Method clear() untuk membersihkan semua input
        void clear()
        {
            nama.Text = "";
            alamat.Text = "";
            email.Text = "";
            notelp.Text = "";
            username.Text = "";
            password.Text = "";
        }

        // 🔹 Method insertData() untuk menyimpan data anggota baru
        void insertData()
        {
            koneksi db = new koneksi();
            conn = db.conn;

            try
            {
                conn.Open();

                // ✅ Cek apakah username sudah ada
                string checkQuery = "SELECT COUNT(*) FROM users WHERE user_username = @username";
                cmd = new SqlCommand(checkQuery, conn);
                cmd.Parameters.AddWithValue("@username", username.Text);
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Username sudah digunakan, silakan pilih username lain.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conn.Close();
                    return;
                }

                // ✅ Query insert
                string query = "INSERT INTO users (user_nama, user_alamat, user_username, user_email, user_notelp, user_password, user_level) " +
                               "VALUES (@nama, @alamat, @username, @email, @notelp, @password, @level)";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@alamat", alamat.Text);
                cmd.Parameters.AddWithValue("@email", email.Text);
                cmd.Parameters.AddWithValue("@notelp", notelp.Text);
                cmd.Parameters.AddWithValue("@username", username.Text);
                cmd.Parameters.AddWithValue("@password", password.Text);
                cmd.Parameters.AddWithValue("@level", "anggota"); // default untuk anggota baru

                int hasil = cmd.ExecuteNonQuery();

                if (hasil > 0)
                {
                    MessageBox.Show("Registrasi berhasil! Silakan login.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear();

                    // ✅ Pindah ke form login
                    login lgn = new login();
                    lgn.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Registrasi gagal, periksa kembali data Anda.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }

        // 🔹 Event tombol Register (panggil insertData)
        private void bRegister_Click(object sender, EventArgs e)
        {
            // Validasi biar field tidak boleh kosong
            if (string.IsNullOrWhiteSpace(nama.Text) ||
                string.IsNullOrWhiteSpace(alamat.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(notelp.Text) ||
                string.IsNullOrWhiteSpace(username.Text) ||
                string.IsNullOrWhiteSpace(password.Text))
            {
                MessageBox.Show("Semua field harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            insertData();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // biarkan kosong seperti semula
        }

        private void blogin_Click(object sender, EventArgs e)
        {
            login lgn = new login();
            lgn.Show();

            // Tutup (atau sembunyikan) form login
            this.Hide();
        }
    }
}
