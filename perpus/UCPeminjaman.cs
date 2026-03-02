using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace perpus
{
    public partial class UCPeminjaman : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable tabel;

        public UCPeminjaman()
        {
            InitializeComponent();
            loadRiwayat("");
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        void loadRiwayat(string keyword)
        {
            try
            {
                conn.Open();
                string q =
                    "SELECT peminjaman_id, peminjaman_user_id, peminjaman_tanggal_pinjam, peminjaman_tanggal_kembali, " +
                    "CASE WHEN peminjaman_status_kembali = 0 THEN 'Belum Kembali' ELSE 'Sudah Kembali' END AS status_kembali, peminjaman_denda " +
                    "FROM peminjaman " +
                    "WHERE peminjaman_id LIKE '%' + @k + '%' OR peminjaman_user_id LIKE '%' + @k + '%' " +
                    "ORDER BY peminjaman_id DESC";

                cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@k", keyword);

                da = new SqlDataAdapter(cmd);
                tabel = new DataTable();
                da.Fill(tabel);
                dgRiwayatAdmin.DataSource = tabel;

                conn.Close();
            }
            catch { }
        }

        void loadDetail(string idPinjam)
        {
            try
            {
                conn.Open();
                string q =
                    "SELECT buku.buku_id, buku.buku_judul, penulis.penulis_nama, penerbit.penerbit_nama " +
                    "FROM detail_peminjaman " +
                    "JOIN buku ON detail_peminjaman.detail_buku_id = buku.buku_id " +
                    "JOIN penulis ON buku.buku_penulis_id = penulis.penulis_id " +
                    "JOIN penerbit ON buku.buku_penerbit_id = penerbit.penerbit_id " +
                    "WHERE detail_peminjaman_id = @id";

                cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", idPinjam);

                da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgDetail.DataSource = dt;

                conn.Close();
            }
            catch { }
        }

        private void dgRiwayatAdmin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            labelID.Text = dgRiwayatAdmin.Rows[e.RowIndex].Cells[0].Value.ToString();
            labelStatus.Text = dgRiwayatAdmin.Rows[e.RowIndex].Cells[4].Value.ToString();
            loadDetail(labelID.Text);
        }

        private void bKembali_Click(object sender, EventArgs e)
        {
            if (labelID.Text == "" || labelID.Text == "-") return;

            try
            {
                conn.Open();
                cmd = new SqlCommand(
                    "UPDATE peminjaman SET peminjaman_status_kembali = 1 WHERE peminjaman_id = @id",
                    conn
                );
                cmd.Parameters.AddWithValue("@id", labelID.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Berhasil dikembalikan!");

                loadRiwayat(txtCariAdmin.Text);
                dgDetail.DataSource = null;
                labelID.Text = "-";
                labelStatus.Text = "-";
            }
            catch { }
        }

        private void txtCariAdmin_TextChanged(object sender, EventArgs e)
        {
            loadRiwayat(txtCariAdmin.Text);
        }
    }
}
