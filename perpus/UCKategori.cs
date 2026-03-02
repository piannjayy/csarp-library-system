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
    public partial class UCKategori : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tabel;
        string id_kategori = "";

        // 🔹 Event untuk notifikasi perubahan data
        public event EventHandler DataChanged;

        public UCKategori()
        {
            InitializeComponent();
            showData();
        }

        protected virtual void OnDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        // 🔹 Menampilkan semua data kategori
        void showData()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM kategori";
                cmd = new SqlCommand(query, conn);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
                conn.Close();

                dataGridView1.Columns[0].HeaderText = "ID Kategori";
                dataGridView1.Columns[1].HeaderText = "Nama Kategori";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
        }

        // 🔹 Bersihkan input
        void clear()
        {
            nama.Text = "";
            id_kategori = "";
        }

        // 🔹 Tambah data baru
        void insertData()
        {
            if (string.IsNullOrWhiteSpace(nama.Text))
            {
                MessageBox.Show("Isi nama kategori terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO kategori (kategori_nama) VALUES (@nama)";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data kategori berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // 🔹 Ubah data
        void editData()
        {
            if (string.IsNullOrEmpty(id_kategori))
            {
                MessageBox.Show("Pilih data yang ingin diubah terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = "UPDATE kategori SET kategori_nama=@nama WHERE kategori_id=@id";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_kategori);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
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

        // 🔹 Hapus data
        void deleteData()
        {
            if (string.IsNullOrEmpty(id_kategori))
            {
                MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM kategori WHERE kategori_id=@id";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id_kategori);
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

        // 🔹 Cari kategori
        void searchData()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM kategori WHERE kategori_nama LIKE '%' + @cari + '%'";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cari", cariKategori.Text);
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

        // 🔹 TextBox Cari realtime
        private void cariKategori_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }

        // 🔹 Klik DataGridView isi data ke form
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id_kategori = row.Cells["kategori_id"].Value.ToString();
                nama.Text = row.Cells["kategori_nama"].Value.ToString();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id_kategori = row.Cells["kategori_id"].Value.ToString();
                nama.Text = row.Cells["kategori_nama"].Value.ToString();
            }
        }
    }
}