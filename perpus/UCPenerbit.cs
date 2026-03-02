using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace perpus
{
    public partial class UCPenerbit : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tabel;
        string id_penerbit = "";

        // 🔹 Event untuk notifikasi perubahan data
        public event EventHandler DataChanged;

        public UCPenerbit()
        {
            InitializeComponent();
            showData();
        }

        protected virtual void OnDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        // 🔹 Menampilkan data penerbit dari database
        void showData()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM penerbit";
                cmd = new SqlCommand(query, conn);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
                conn.Close();

                dataGridView1.Columns[0].HeaderText = "ID Penerbit";
                dataGridView1.Columns[1].HeaderText = "Nama Penerbit";
                dataGridView1.Columns[2].HeaderText = "Alamat";
                dataGridView1.Columns[3].HeaderText = "Telepon";
                dataGridView1.Columns[4].HeaderText = "Email";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
        }

        // 🔹 Membersihkan input form
        void clear()
        {
            nama.Text = "";
            alamat.Text = "";
            telepon.Text = "";
            email.Text = "";
            id_penerbit = "";
        }

        // 🔹 Tambah data baru
        void insertData()
        {
            if (string.IsNullOrWhiteSpace(nama.Text) ||
                string.IsNullOrWhiteSpace(alamat.Text) ||
                string.IsNullOrWhiteSpace(telepon.Text) ||
                string.IsNullOrWhiteSpace(email.Text))
            {
                MessageBox.Show("Isi semua data terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO penerbit (penerbit_nama, penerbit_alamat, penerbit_telepon, penerbit_email) " +
                               "VALUES (@nama, @alamat, @telepon, @email)";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@alamat", alamat.Text);
                cmd.Parameters.AddWithValue("@telepon", telepon.Text);
                cmd.Parameters.AddWithValue("@email", email.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data penerbit berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                showData();
                clear();

                // 🔹 Panggil event untuk notifikasi
                OnDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah data: " + ex.Message);
            }
        }

        // 🔹 Edit data penerbit
        void editData()
        {
            if (string.IsNullOrEmpty(id_penerbit))
            {
                MessageBox.Show("Pilih data yang ingin diubah terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = "UPDATE penerbit SET penerbit_nama=@nama, penerbit_alamat=@alamat, penerbit_telepon=@telepon, penerbit_email=@email WHERE penerbit_id=@id";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_penerbit);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@alamat", alamat.Text);
                cmd.Parameters.AddWithValue("@telepon", telepon.Text);
                cmd.Parameters.AddWithValue("@email", email.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                showData();
                clear();

                // 🔹 Panggil event untuk notifikasi
                OnDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah data: " + ex.Message);
            }
        }

        // 🔹 Hapus data penerbit
        void deleteData()
        {
            if (string.IsNullOrEmpty(id_penerbit))
            {
                MessageBox.Show("Pilih data yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM penerbit WHERE penerbit_id=@id";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id_penerbit);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    showData();
                    clear();

                    // 🔹 Panggil event untuk notifikasi
                    OnDataChanged();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message);
                }
            }
        }

        // 🔹 Cari data penerbit (nama, alamat, telepon, email)
        void searchData()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM penerbit WHERE " +
                               "penerbit_nama LIKE '%' + @cari + '%' OR " +
                               "penerbit_alamat LIKE '%' + @cari + '%' OR " +
                               "penerbit_telepon LIKE '%' + @cari + '%' OR " +
                               "penerbit_email LIKE '%' + @cari + '%'";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cari", cariPenerbit.Text);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari data: " + ex.Message);
            }
        }

        // 🔹 Tombol Tambah
        private void bTambah_Click(object sender, EventArgs e)
        {
            insertData();
        }

        // 🔹 Tombol Edit
        private void bEdit_Click(object sender, EventArgs e)
        {
            editData();
        }

        // 🔹 Tombol Hapus
        private void bHapus_Click(object sender, EventArgs e)
        {
            deleteData();
        }

        // 🔹 TextBox cari realtime
        private void cariPenerbit_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }

        // 🔹 Klik dataGridView isi data ke form
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id_penerbit = row.Cells["penerbit_id"].Value.ToString();
                nama.Text = row.Cells["penerbit_nama"].Value.ToString();
                alamat.Text = row.Cells["penerbit_alamat"].Value.ToString();
                telepon.Text = row.Cells["penerbit_telepon"].Value.ToString();
                email.Text = row.Cells["penerbit_email"].Value.ToString();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id_penerbit = row.Cells["penerbit_id"].Value.ToString();
                nama.Text = row.Cells["penerbit_nama"].Value.ToString();
                alamat.Text = row.Cells["penerbit_alamat"].Value.ToString();
                telepon.Text = row.Cells["penerbit_telepon"].Value.ToString();
                email.Text = row.Cells["penerbit_email"].Value.ToString();
            }
        }
    }
}