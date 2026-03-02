using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace perpus
{
    public partial class UCPinjam : UserControl
    {
        SqlConnection conn = new SqlConnection(koneksi.connStr);
        SqlCommand cmd;

        public UCPinjam()
        {
            InitializeComponent();
            setupGrid();
            loadComboBuku();
        }

        void setupGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("buku_id", "ID Buku");
            dataGridView1.Columns.Add("judul", "Judul");
            dataGridView1.Columns.Add("penulis", "Penulis");
            dataGridView1.Columns.Add("penerbit", "Penerbit");
            dataGridView1.AllowUserToAddRows = false;
        }

        void loadComboBuku()
        {
            try
            {
                conn.Open();
                cmd = new SqlCommand("SELECT buku_id FROM buku", conn);
                SqlDataReader dr = cmd.ExecuteReader();
                combobox1.Items.Clear();
                while (dr.Read()) combobox1.Items.Add(dr["buku_id"].ToString());
                conn.Close();
            }
            catch { }
        }

        void loadDetailBuku()
        {
            if (combobox1.Text == "") return;

            try
            {
                conn.Open();
                string q =
                    "SELECT buku_judul, penulis.penulis_nama, penerbit.penerbit_nama, buku_stok " +
                    "FROM buku " +
                    "JOIN penulis ON buku.buku_penulis_id = penulis.penulis_id " +
                    "JOIN penerbit ON buku.buku_penerbit_id = penerbit.penerbit_id " +
                    "WHERE buku_id = @id";

                cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", combobox1.Text);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    label7.Text = dr["buku_judul"].ToString();
                    label8.Text = dr["penulis_nama"].ToString();
                    label9.Text = dr["penerbit_nama"].ToString();
                    label10.Text = dr["buku_stok"].ToString();
                }

                conn.Close();
            }
            catch { }
        }

        private void combobox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadDetailBuku();
        }

        private void bTambah_Click(object sender, EventArgs e)
        {
            if (combobox1.Text == "")
            {
                MessageBox.Show("Pilih ID Buku dulu!");
                return;
            }

            if (int.Parse(label10.Text) <= 0)
            {
                MessageBox.Show("Stok buku habis!");
                return;
            }

            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                if (r.Cells[0].Value.ToString() == combobox1.Text)
                {
                    MessageBox.Show("Buku sudah ada di keranjang!");
                    return;
                }
            }

            dataGridView1.Rows.Add(
                combobox1.Text,
                label7.Text,
                label8.Text,
                label9.Text
            );
        }

        private void bHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
                dataGridView1.Rows.Remove(dataGridView1.SelectedRows[0]);
        }

        private void bEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow r = dataGridView1.SelectedRows[0];
            r.Cells[0].Value = combobox1.Text;
            r.Cells[1].Value = label7.Text;
            r.Cells[2].Value = label8.Text;
            r.Cells[3].Value = label9.Text;
        }

        private void bSimpan_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang kosong!");
                return;
            }

            try
            {
                conn.Open();
                string q =
                    "INSERT INTO peminjaman (peminjaman_user_id, peminjaman_tanggal_pinjam, peminjaman_tanggal_kembali, peminjaman_status_kembali, peminjaman_catatan, peminjaman_denda) " +
                    "VALUES (@uid, @tgl, @tglk, 0, '-', 0)";

                cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@uid", koneksi.Model.name);
                cmd.Parameters.AddWithValue("@tgl", DateTime.Now.Date);
                cmd.Parameters.AddWithValue("@tglk", DateTime.Now.AddDays(7).Date);
                cmd.ExecuteNonQuery();
                conn.Close();

                conn.Open();
                cmd = new SqlCommand("SELECT TOP 1 peminjaman_id FROM peminjaman ORDER BY peminjaman_id DESC", conn);
                string idPinjam = cmd.ExecuteScalar().ToString();
                conn.Close();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    conn.Open();
                    cmd = new SqlCommand(
                        "INSERT INTO detail_peminjaman (detail_peminjaman_id, detail_buku_id) VALUES (@pid, @bid)",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@pid", idPinjam);
                    cmd.Parameters.AddWithValue("@bid", row.Cells[0].Value.ToString());
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    conn.Open();
                    SqlCommand c2 = new SqlCommand(
                        "UPDATE buku SET buku_stok = buku_stok - 1 WHERE buku_id = @bid",
                        conn
                    );
                    c2.Parameters.AddWithValue("@bid", row.Cells[0].Value.ToString());
                    c2.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Peminjaman berhasil!");

                dataGridView1.Rows.Clear();
                combobox1.Text = "";
                label7.Text = "label7";
                label8.Text = "label8";
                label9.Text = "label9";
                label10.Text = "0";
            }
            catch { }
        }
    }
}
