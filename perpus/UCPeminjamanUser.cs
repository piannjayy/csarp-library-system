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
    public partial class UCPeminjamanUser : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tabel;

        public UCPeminjamanUser()
        {
            InitializeComponent();
            showData();
        }

        // 🔹 Menampilkan semua data buku
        void showData()
        {
            try
            {
                conn.Open();
                string query = @"SELECT b.buku_id, b.buku_judul, b.buku_isbn, b.buku_tahun_terbit, b.buku_lokasi,
                                 p.penulis_nama, pn.penerbit_nama, k.kategori_nama, r.rak_nama
                                 FROM buku b
                                 LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                                 LEFT JOIN penerbit pn ON b.buku_penerbit_id = pn.penerbit_id
                                 LEFT JOIN kategori k ON b.buku_kategori_id = k.kategori_id
                                 LEFT JOIN rak r ON b.buku_rak_id = r.rak_id";
                cmd = new SqlCommand(query, conn);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
                conn.Close();

                // Ubah header kolom biar rapi
                dataGridView1.Columns["buku_id"].HeaderText = "ID Buku";
                dataGridView1.Columns["buku_judul"].HeaderText = "Judul Buku";
                dataGridView1.Columns["buku_isbn"].HeaderText = "ISBN";
                dataGridView1.Columns["buku_tahun_terbit"].HeaderText = "Tahun Terbit";
                dataGridView1.Columns["buku_lokasi"].HeaderText = "Lokasi";
                dataGridView1.Columns["penulis_nama"].HeaderText = "Penulis";
                dataGridView1.Columns["penerbit_nama"].HeaderText = "Penerbit";
                dataGridView1.Columns["kategori_nama"].HeaderText = "Kategori";
                dataGridView1.Columns["rak_nama"].HeaderText = "Rak";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data buku: " + ex.Message);
                conn.Close();
            }
        }

        // 🔹 Pencarian berdasarkan judul buku
        void searchData()
        {
            try
            {
                conn.Open();
                string query = @"SELECT b.buku_id, b.buku_judul, b.buku_isbn, b.buku_tahun_terbit, b.buku_lokasi,
                                 p.penulis_nama, pn.penerbit_nama, k.kategori_nama, r.rak_nama
                                 FROM buku b
                                 LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                                 LEFT JOIN penerbit pn ON b.buku_penerbit_id = pn.penerbit_id
                                 LEFT JOIN kategori k ON b.buku_kategori_id = k.kategori_id
                                 LEFT JOIN rak r ON b.buku_rak_id = r.rak_id
                                 WHERE b.buku_judul LIKE '%' + @cari + '%'";
                cmd = new SqlCommand(query, conn);
                //cmd.Parameters.AddWithValue("@cari", cariBuku.Text);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari data buku: " + ex.Message);
                conn.Close();
            }
        }

        // 🔹 Event ketika teks pencarian berubah
        private void cariBuku_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }

        // 🔹 Event ketika klik data di tabel
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string id_buku = row.Cells["buku_id"].Value.ToString();
                string judul = row.Cells["buku_judul"].Value.ToString();
                string isbn = row.Cells["buku_isbn"].Value.ToString();
                string tahun = row.Cells["buku_tahun_terbit"].Value.ToString();
                string lokasi = row.Cells["buku_lokasi"].Value.ToString();
                string penulis = row.Cells["penulis_nama"].Value.ToString();
                string penerbit = row.Cells["penerbit_nama"].Value.ToString();
                string kategori = row.Cells["kategori_nama"].Value.ToString();
                string rak = row.Cells["rak_nama"].Value.ToString();

                // kalau mau nanti dipakai buat peminjaman, tinggal ambil datanya di sini
                // misal MessageBox.Show("Kamu memilih: " + judul);
            }
        }
    }
}
