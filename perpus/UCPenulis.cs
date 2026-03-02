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
    public partial class UCPenulis : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tabel;
        string id_penulis = "";

        // 🔹 Event untuk notifikasi perubahan data
        public event EventHandler DataChanged;

        public UCPenulis()
        {
            InitializeComponent();
            showData();

            // 🔹 FIX: Inisialisasi DateTimePicker dengan benar
            InitializeDateTimePicker();
        }

        // 🔹 FIX: Method untuk inisialisasi DateTimePicker
        private void InitializeDateTimePicker()
        {
            tglLahir.Format = DateTimePickerFormat.Custom;
            tglLahir.CustomFormat = " ";
            tglLahir.ShowCheckBox = true; // 🔹 OPTIONAL: Tambahkan checkbox
            tglLahir.Checked = false;
        }

        protected virtual void OnDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        // 🔹 Menampilkan semua data dari tabel penulis
        void showData()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM penulis";
                cmd = new SqlCommand(query, conn);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
                conn.Close();

                // Ganti header tabel
                if (dataGridView1.Columns.Count >= 4)
                {
                    dataGridView1.Columns[0].HeaderText = "ID Penulis";
                    dataGridView1.Columns[1].HeaderText = "Nama Penulis";
                    dataGridView1.Columns[2].HeaderText = "Alamat";
                    dataGridView1.Columns[3].HeaderText = "Tanggal Lahir";

                    // 🔹 FIX: Format kolom tanggal di DataGridView
                    dataGridView1.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
        }

        // 🔹 Membersihkan input
        void clear()
        {
            nama.Text = "";
            alamat.Text = "";
            InitializeDateTimePicker(); // Reset ke kosong
            id_penulis = "";
        }

        // 🔹 Menambah data baru
        void insertData()
        {
            if (string.IsNullOrWhiteSpace(nama.Text) || string.IsNullOrWhiteSpace(alamat.Text))
            {
                MessageBox.Show("Isi nama dan alamat terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO penulis (penulis_nama, penulis_alamat, penulis_tanggal_lahir) VALUES (@nama, @alamat, @tgl)";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@alamat", alamat.Text);

                // 🔹 FIX: Cara yang lebih baik untuk handle tanggal
                if (tglLahir.CustomFormat == " " || tglLahir.Checked == false)
                {
                    cmd.Parameters.AddWithValue("@tgl", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@tgl", tglLahir.Value.Date);
                }

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data penulis berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // 🔹 Mengubah data
        void editData()
        {
            if (string.IsNullOrEmpty(id_penulis))
            {
                MessageBox.Show("Pilih data yang ingin diubah dulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = "UPDATE penulis SET penulis_nama=@nama, penulis_alamat=@alamat, penulis_tanggal_lahir=@tgl WHERE penulis_id=@id";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_penulis);
                cmd.Parameters.AddWithValue("@nama", nama.Text);
                cmd.Parameters.AddWithValue("@alamat", alamat.Text);

                // 🔹 FIX: Handle tanggal dengan benar
                if (tglLahir.CustomFormat == " " || tglLahir.Checked == false)
                {
                    cmd.Parameters.AddWithValue("@tgl", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@tgl", tglLahir.Value.Date);
                }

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

        // 🔹 Menghapus data
        void deleteData()
        {
            if (string.IsNullOrEmpty(id_penulis))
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
                    string query = "DELETE FROM penulis WHERE penulis_id=@id";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id_penulis);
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

        // 🔹 Mencari data berdasarkan nama/alamat
        void searchData()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM penulis WHERE penulis_nama LIKE '%' + @cari + '%' OR penulis_alamat LIKE '%' + @cari + '%'";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cari", cariPenulis.Text);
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

        // 🔹 FIX: Method untuk mengambil data dari DataGridView
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    id_penulis = row.Cells["penulis_id"].Value.ToString();
                    nama.Text = row.Cells["penulis_nama"].Value.ToString();
                    alamat.Text = row.Cells["penulis_alamat"].Value.ToString();

                    // 🔹 FIX: Tangani tanggal dengan benar
                    object tanggalValue = row.Cells["penulis_tanggal_lahir"].Value;

                    if (tanggalValue != null && tanggalValue != DBNull.Value &&
                        !string.IsNullOrEmpty(tanggalValue.ToString()))
                    {
                        // Tampilkan tanggal
                        DateTime tanggal = Convert.ToDateTime(tanggalValue);
                        tglLahir.Format = DateTimePickerFormat.Short;
                        tglLahir.CustomFormat = "dd/MM/yyyy"; // atau "Short"
                        tglLahir.Value = tanggal;

                        // Jika menggunakan checkbox
                        if (tglLahir.ShowCheckBox)
                            tglLahir.Checked = true;
                    }
                    else
                    {
                        // Kosongkan DateTimePicker
                        tglLahir.Format = DateTimePickerFormat.Custom;
                        tglLahir.CustomFormat = " ";
                        tglLahir.Value = DateTime.Today; // Tetapi tetap ada value default

                        // Jika menggunakan checkbox
                        if (tglLahir.ShowCheckBox)
                            tglLahir.Checked = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mengambil data: " + ex.Message);
                }
            }
        }

        // 🔹 FIX: Event ketika DateTimePicker diklik/berubah
        private void tglLahir_ValueChanged(object sender, EventArgs e)
        {
            // 🔹 FIX: Ubah format ketika ada interaksi
            if (tglLahir.CustomFormat == " ")
            {
                tglLahir.Format = DateTimePickerFormat.Short;
                tglLahir.CustomFormat = null; // Reset ke default
            }
        }

        // 🔹 FIX: Event ketika DateTimePicker mendapat fokus
        private void tglLahir_Enter(object sender, EventArgs e)
        {
            if (tglLahir.CustomFormat == " ")
            {
                tglLahir.Format = DateTimePickerFormat.Short;
                tglLahir.CustomFormat = null;
            }
        }

        // 🔹 Event tombol tambah
        private void bTambah_Click(object sender, EventArgs e)
        {
            insertData();
        }

        // 🔹 Event tombol edit
        private void bEdit_Click(object sender, EventArgs e)
        {
            editData();
        }

        // 🔹 Event tombol hapus
        private void bHapus_Click(object sender, EventArgs e)
        {
            deleteData();
        }

        // 🔹 Event pencarian realtime
        private void cariPenulis_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }

        private void UCPenulis_Load(object sender, EventArgs e)
        {

        }
    }
}