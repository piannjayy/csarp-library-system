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
    public partial class UCRak : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tabel;
        string id_rak = "";

        // 🔹 Event untuk notifikasi perubahan data
        public event EventHandler DataChanged;

        public UCRak()
        {
            InitializeComponent();
            showData();
        }

        protected virtual void OnDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        // 🔹 Menampilkan semua data rak
        void showData()
        {
            try
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                conn.Open();

                string query = "SELECT * FROM rak";
                cmd = new SqlCommand(query, conn);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;

                dataGridView1.Columns[0].HeaderText = "ID Rak";
                dataGridView1.Columns[1].HeaderText = "Nama Rak";
                dataGridView1.Columns[2].HeaderText = "Lokasi";
                dataGridView1.Columns[3].HeaderText = "Kapasitas";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 🔹 Bersihkan input form
        void clear()
        {
            nama.Text = "";
            lokasi.Text = "";
            kapasitas.Text = "";
            id_rak = "";
        }

        // 🔹 Tambah data baru
        void insertData()
        {
            if (string.IsNullOrWhiteSpace(nama.Text) ||
                string.IsNullOrWhiteSpace(lokasi.Text) ||
                string.IsNullOrWhiteSpace(kapasitas.Text))
            {
                MessageBox.Show("Isi semua data terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                conn.Open();

                string query = "INSERT INTO rak (rak_nama, rak_lokasi, rak_kapasitas) VALUES (@nama, @lokasi, @kapasitas)";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@lokasi", lokasi.Text);
                cmd.Parameters.AddWithValue("@kapasitas", kapasitas.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Data rak berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                showData();
                clear();

                // 🔹 Panggil event untuk notifikasi
                OnDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah data: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 🔹 Edit data
        void editData()
        {
            if (string.IsNullOrEmpty(id_rak))
            {
                MessageBox.Show("Pilih data yang ingin diubah terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                conn.Open();

                string query = "UPDATE rak SET rak_nama=@nama, rak_lokasi=@lokasi, rak_kapasitas=@kapasitas WHERE rak_id=@id";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_rak);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@lokasi", lokasi.Text);
                cmd.Parameters.AddWithValue("@kapasitas", kapasitas.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Data rak berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                showData();
                clear();

                // 🔹 Panggil event untuk notifikasi
                OnDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah data: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 🔹 Hapus data
        void deleteData()
        {
            if (string.IsNullOrEmpty(id_rak))
            {
                MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                    conn.Open();

                    string query = "DELETE FROM rak WHERE rak_id=@id";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id_rak);
                    cmd.ExecuteNonQuery();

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
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        // 🔹 Cari data rak berdasarkan nama/lokasi
        void searchData()
        {
            try
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                conn.Open();

                string query = "SELECT * FROM rak WHERE rak_nama LIKE '%' + @cari + '%' OR rak_lokasi LIKE '%' + @cari + '%'";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cari", cariRak.Text);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari data: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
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

        // 🔹 TextBox Cari (realtime)
        private void cariRak_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }

        // 🔹 Klik DataGridView isi data ke TextBox
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id_rak = row.Cells["rak_id"].Value.ToString();
                nama.Text = row.Cells["rak_nama"].Value.ToString();
                lokasi.Text = row.Cells["rak_lokasi"].Value.ToString();
                kapasitas.Text = row.Cells["rak_kapasitas"].Value.ToString();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id_rak = row.Cells["rak_id"].Value.ToString();
                nama.Text = row.Cells["rak_nama"].Value.ToString();
                lokasi.Text = row.Cells["rak_lokasi"].Value.ToString();
                kapasitas.Text = row.Cells["rak_kapasitas"].Value.ToString();
            }
        }
    }
}