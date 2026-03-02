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
    public partial class UCBuku : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tabel;
        string id_buku = "";

        public UCBuku()
        {
            InitializeComponent();
            loadComboBox();
            showData();
        }

        // 🔹 Method untuk refresh ComboBox
        public void RefreshComboBoxData()
        {
            loadComboBox();
        }

        // 🔹 Method untuk refresh semua data
        public void RefreshData()
        {
            loadComboBox();
            showData();
        }

        void loadComboBox()
        {
            try
            {
                // Simpan nilai yang sedang dipilih
                var selectedPenulis = cbPenulis.SelectedValue;
                var selectedPenerbit = cbPenerbit.SelectedValue;
                var selectedKategori = cbKategori.SelectedValue;
                var selectedRak = cbRak.SelectedValue;

                conn.Open();

                // Penulis
                SqlDataAdapter daPenulis = new SqlDataAdapter("SELECT penulis_id, penulis_nama FROM penulis", conn);
                DataTable dtPenulis = new DataTable();
                daPenulis.Fill(dtPenulis);
                cbPenulis.DataSource = dtPenulis;
                cbPenulis.DisplayMember = "penulis_nama";
                cbPenulis.ValueMember = "penulis_id";

                // Penerbit
                SqlDataAdapter daPenerbit = new SqlDataAdapter("SELECT penerbit_id, penerbit_nama FROM penerbit", conn);
                DataTable dtPenerbit = new DataTable();
                daPenerbit.Fill(dtPenerbit);
                cbPenerbit.DataSource = dtPenerbit;
                cbPenerbit.DisplayMember = "penerbit_nama";
                cbPenerbit.ValueMember = "penerbit_id";

                // Kategori
                SqlDataAdapter daKategori = new SqlDataAdapter("SELECT kategori_id, kategori_nama FROM kategori", conn);
                DataTable dtKategori = new DataTable();
                daKategori.Fill(dtKategori);
                cbKategori.DataSource = dtKategori;
                cbKategori.DisplayMember = "kategori_nama";
                cbKategori.ValueMember = "kategori_id";

                // Rak
                SqlDataAdapter daRak = new SqlDataAdapter("SELECT rak_id, rak_nama FROM rak", conn);
                DataTable dtRak = new DataTable();
                daRak.Fill(dtRak);
                cbRak.DataSource = dtRak;
                cbRak.DisplayMember = "rak_nama";
                cbRak.ValueMember = "rak_id";

                conn.Close();

                // Kembalikan pilihan sebelumnya jika masih valid
                if (selectedPenulis != null && dtPenulis.Rows.Count > 0)
                {
                    try { cbPenulis.SelectedValue = selectedPenulis; }
                    catch { /* Jika nilai tidak valid, biarkan default */ }
                }

                if (selectedPenerbit != null && dtPenerbit.Rows.Count > 0)
                {
                    try { cbPenerbit.SelectedValue = selectedPenerbit; }
                    catch { /* Jika nilai tidak valid, biarkan default */ }
                }

                if (selectedKategori != null && dtKategori.Rows.Count > 0)
                {
                    try { cbKategori.SelectedValue = selectedKategori; }
                    catch { /* Jika nilai tidak valid, biarkan default */ }
                }

                if (selectedRak != null && dtRak.Rows.Count > 0)
                {
                    try { cbRak.SelectedValue = selectedRak; }
                    catch { /* Jika nilai tidak valid, biarkan default */ }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data ComboBox: " + ex.Message);
                conn.Close();
            }
        }

        void showData()
        {
            try
            {
                conn.Open();
                string query = @"
                    SELECT b.buku_id, b.buku_judul, b.buku_isbn, b.buku_tahun_terbit, 
                           b.buku_stok,
                           p.penulis_nama, pn.penerbit_nama, k.kategori_nama, r.rak_nama,
                           b.buku_penulis_id, b.buku_penerbit_id, b.buku_kategori_id, b.buku_rak_id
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

                dataGridView1.Columns["buku_id"].HeaderText = "ID Buku";
                dataGridView1.Columns["buku_judul"].HeaderText = "Judul Buku";
                dataGridView1.Columns["buku_isbn"].HeaderText = "ISBN";
                dataGridView1.Columns["buku_tahun_terbit"].HeaderText = "Tahun Terbit";
                dataGridView1.Columns["buku_stok"].HeaderText = "Stok";

                dataGridView1.Columns["penulis_nama"].HeaderText = "Penulis";
                dataGridView1.Columns["penerbit_nama"].HeaderText = "Penerbit";
                dataGridView1.Columns["kategori_nama"].HeaderText = "Kategori";
                dataGridView1.Columns["rak_nama"].HeaderText = "Rak";

                // Hidden value untuk update
                dataGridView1.Columns["buku_penulis_id"].Visible = false;
                dataGridView1.Columns["buku_penerbit_id"].Visible = false;
                dataGridView1.Columns["buku_kategori_id"].Visible = false;
                dataGridView1.Columns["buku_rak_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
                conn.Close();
            }
        }

        void clear()
        {
            id_buku = "";
            judul.Text = "";
            isbn.Text = "";
            tahun.Text = "";
            stok.Text = "";
            cbPenulis.SelectedIndex = -1;
            cbPenerbit.SelectedIndex = -1;
            cbKategori.SelectedIndex = -1;
            cbRak.SelectedIndex = -1;
        }

        void insertData()
        {
            if (string.IsNullOrWhiteSpace(judul.Text) ||
                string.IsNullOrWhiteSpace(isbn.Text) ||
                string.IsNullOrWhiteSpace(tahun.Text) ||
                string.IsNullOrWhiteSpace(stok.Text))
            {
                MessageBox.Show("Isi semua data!", "Peringatan");
                return;
            }

            try
            {
                conn.Open();
                string query = @"
                    INSERT INTO buku 
                    (buku_judul, buku_isbn, buku_tahun_terbit, buku_stok,
                     buku_penulis_id, buku_penerbit_id, buku_kategori_id, buku_rak_id)
                    VALUES 
                    (@judul, @isbn, @tahun, @stok, 
                     @penulis, @penerbit, @kategori, @rak)";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@judul", judul.Text);
                cmd.Parameters.AddWithValue("@isbn", isbn.Text);
                cmd.Parameters.AddWithValue("@tahun", tahun.Text);
                cmd.Parameters.AddWithValue("@stok", stok.Text);

                cmd.Parameters.AddWithValue("@penulis", cbPenulis.SelectedValue);
                cmd.Parameters.AddWithValue("@penerbit", cbPenerbit.SelectedValue);
                cmd.Parameters.AddWithValue("@kategori", cbKategori.SelectedValue);
                cmd.Parameters.AddWithValue("@rak", cbRak.SelectedValue);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data buku berhasil ditambahkan!");
                showData();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah data: " + ex.Message);
                conn.Close();
            }
        }

        void editData()
        {
            if (string.IsNullOrEmpty(id_buku))
            {
                MessageBox.Show("Pilih data dulu!", "Peringatan");
                return;
            }

            try
            {
                conn.Open();
                string query = @"
                    UPDATE buku SET 
                        buku_judul=@judul,
                        buku_isbn=@isbn,
                        buku_tahun_terbit=@tahun,
                        buku_stok=@stok,
                        buku_penulis_id=@penulis,
                        buku_penerbit_id=@penerbit,
                        buku_kategori_id=@kategori,
                        buku_rak_id=@rak
                    WHERE buku_id=@id";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_buku);
                cmd.Parameters.AddWithValue("@judul", judul.Text);
                cmd.Parameters.AddWithValue("@isbn", isbn.Text);
                cmd.Parameters.AddWithValue("@tahun", tahun.Text);
                cmd.Parameters.AddWithValue("@stok", stok.Text);

                cmd.Parameters.AddWithValue("@penulis", cbPenulis.SelectedValue);
                cmd.Parameters.AddWithValue("@penerbit", cbPenerbit.SelectedValue);
                cmd.Parameters.AddWithValue("@kategori", cbKategori.SelectedValue);
                cmd.Parameters.AddWithValue("@rak", cbRak.SelectedValue);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data buku berhasil diperbarui!");
                showData();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update data: " + ex.Message);
                conn.Close();
            }
        }

        void deleteData()
        {
            if (string.IsNullOrEmpty(id_buku))
            {
                MessageBox.Show("Pilih data dulu!");
                return;
            }

            if (MessageBox.Show("Hapus buku ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM buku WHERE buku_id=@id";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id_buku);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Data buku berhasil dihapus!");
                    showData();
                    clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus: " + ex.Message);
                    conn.Close();
                }
            }
        }

        void searchData()
        {
            try
            {
                conn.Open();
                string query = @"
                    SELECT b.buku_id, b.buku_judul, b.buku_isbn, b.buku_tahun_terbit, 
                           b.buku_stok,
                           p.penulis_nama, pn.penerbit_nama, k.kategori_nama, r.rak_nama,
                           b.buku_penulis_id, b.buku_penerbit_id, b.buku_kategori_id, b.buku_rak_id
                    FROM buku b
                    LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                    LEFT JOIN penerbit pn ON b.buku_penerbit_id = pn.penerbit_id
                    LEFT JOIN kategori k ON b.buku_kategori_id = k.kategori_id
                    LEFT JOIN rak r ON b.buku_rak_id = r.rak_id
                    WHERE b.buku_judul LIKE '%' + @cari + '%'";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cari", cariBuku.Text);
                adapter = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari data: " + ex.Message);
                conn.Close();
            }
        }

        private void bTambah_Click(object sender, EventArgs e) => insertData();
        private void bEdit_Click(object sender, EventArgs e) => editData();
        private void bHapus_Click(object sender, EventArgs e) => deleteData();
        private void cariBuku_TextChanged(object sender, EventArgs e) => searchData();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                id_buku = row.Cells["buku_id"].Value.ToString();
                judul.Text = row.Cells["buku_judul"].Value.ToString();
                isbn.Text = row.Cells["buku_isbn"].Value.ToString();
                tahun.Text = row.Cells["buku_tahun_terbit"].Value.ToString();
                stok.Text = row.Cells["buku_stok"].Value.ToString();

                cbPenulis.SelectedValue = row.Cells["buku_penulis_id"].Value.ToString();
                cbPenerbit.SelectedValue = row.Cells["buku_penerbit_id"].Value.ToString();
                cbKategori.SelectedValue = row.Cells["buku_kategori_id"].Value.ToString();
                cbRak.SelectedValue = row.Cells["buku_rak_id"].Value.ToString();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                id_buku = row.Cells["buku_id"].Value.ToString();
                judul.Text = row.Cells["buku_judul"].Value.ToString();
                isbn.Text = row.Cells["buku_isbn"].Value.ToString();
                tahun.Text = row.Cells["buku_tahun_terbit"].Value.ToString();
                stok.Text = row.Cells["buku_stok"].Value.ToString();

                cbPenulis.SelectedValue = row.Cells["buku_penulis_id"].Value.ToString();
                cbPenerbit.SelectedValue = row.Cells["buku_penerbit_id"].Value.ToString();
                cbKategori.SelectedValue = row.Cells["buku_kategori_id"].Value.ToString();
                cbRak.SelectedValue = row.Cells["buku_rak_id"].Value.ToString();
            }
        }
    }
}