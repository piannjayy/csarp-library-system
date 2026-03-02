using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace perpus
{
    public partial class UCRiwayat : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable tabel;

        public UCRiwayat()
        {
            InitializeComponent();
            loadRiwayat();
        }

        // ======================================================
        // 1. LOAD RIWAYAT PEMINJAMAN
        // ======================================================
        void loadRiwayat(string keyword = "")
        {
            try
            {
                conn.Open();

                string q =
                    "SELECT peminjaman_id, peminjaman_tanggal_pinjam, peminjaman_tanggal_kembali, " +
                    "CASE WHEN peminjaman_status_kembali = 0 THEN 'Belum Kembali' ELSE 'Sudah Kembali' END AS status_kembali, " +
                    "peminjaman_denda " +
                    "FROM peminjaman " +
                    "WHERE peminjaman_user_id = @uid " +
                    "AND (peminjaman_id LIKE '%' + @key + '%' " +
                    "OR CONVERT(VARCHAR, peminjaman_tanggal_pinjam, 23) LIKE '%' + @key + '%' " +
                    "OR CONVERT(VARCHAR, peminjaman_tanggal_kembali, 23) LIKE '%' + @key + '%' " +
                    "OR (CASE WHEN peminjaman_status_kembali = 0 THEN 'Belum Kembali' ELSE 'Sudah Kembali' END) LIKE '%' + @key + '%') " +
                    "ORDER BY peminjaman_id DESC";

                cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@uid", koneksi.Model.name);
                cmd.Parameters.AddWithValue("@key", keyword);

                da = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                da.Fill(tabel);

                dgRiwayat.DataSource = tabel;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat riwayat: " + ex.Message);
            }
        }

        // ======================================================
        // 2. LOAD DETAIL PEMINJAMAN (saat klik dgRiwayat)
        // ======================================================
        void loadDetail(string idPinjam)
        {
            try
            {
                conn.Open();

                string q =
                    "SELECT buku.buku_judul, penulis.penulis_nama, penerbit.penerbit_nama " +
                    "FROM detail_peminjaman " +
                    "JOIN buku ON detail_peminjaman.detail_buku_id = buku.buku_id " +
                    "JOIN penulis ON buku.buku_penulis_id = penulis.penulis_id " +
                    "JOIN penerbit ON buku.buku_penerbit_id = penerbit.penerbit_id " +
                    "WHERE detail_peminjaman_id = @id";

                cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", idPinjam);

                da = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                da.Fill(tabel);

                dgDetail.DataSource = tabel;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat detail: " + ex.Message);
            }
        }

        // ======================================================
        // 3. EVENT KLIK TABEL RIWAYAT
        // ======================================================
        private void dgRiwayat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string idPinjam = dgRiwayat.Rows[e.RowIndex].Cells["peminjaman_id"].Value.ToString();
                loadDetail(idPinjam);
            }
        }

        // ======================================================
        // 4. PENCARIAN REALTIME
        // ======================================================
        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            loadRiwayat(txtCari.Text);
        }
    }
}
