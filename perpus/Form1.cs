using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // library SQL
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace perpus
{
    public partial class login : Form
    {
        // deklarasi variabel SQL
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable dt;
        SqlDataReader dr;

        public login()
        {
            InitializeComponent();
        }

        private void blogin_Click(object sender, EventArgs e)
        {
            koneksi db = new koneksi();
            conn = db.conn;

            try
            {
                conn.Open();
                string username = tUsername.Text;
                string password = textBox2.Text;

                // query disesuaikan dengan kolom di database kamu
                string query = "SELECT * FROM users WHERE user_username=@username AND user_password=@password";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string level = dr["user_level"].ToString();
                    koneksi.Model.name = dr["user_nama"].ToString();

                    if (level == "admin")
                    {
                        MessageBox.Show("Login berhasil sebagai Admin!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Admin admin = new Admin();
                        admin.Show();
                        this.Hide();
                    }
                    else if (level == "anggota")
                    {
                        MessageBox.Show("Login berhasil sebagai Anggota!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Anggota anggota = new Anggota();
                        anggota.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Username atau password salah!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }


        private void bcancel_Click(object sender, EventArgs e)
        {
            // tombol cancel keluar aplikasi
            Application.Exit();
        }

        private void bregist_Click(object sender, EventArgs e)
        {
            // Buka form Register
            Regist rgis = new Regist();
            rgis.Show();

            // Tutup (atau sembunyikan) form login
            this.Hide();
        }

        private void tUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
