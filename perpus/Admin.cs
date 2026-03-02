using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace perpus
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();

            // Biar sidepanel dan usercontrol tetap jalan
            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            ucHome1.BringToFront();

            // Tambahan: tampilkan username login di label1
            label4.Text = "Selamat datang, " + koneksi.Model.name + "!";

            // 🔹 Setup event handler untuk real-time data
            SetupRealTimeDataEvents();
        }

        // 🔹 Method untuk setup event handler real-time
        private void SetupRealTimeDataEvents()
        {
            // Subscribe ke event DataChanged dari semua UserControl master
            ucPenulis1.DataChanged += OnMasterDataChanged;
            ucPenerbit1.DataChanged += OnMasterDataChanged;
            ucKategori1.DataChanged += OnMasterDataChanged;
            ucRak1.DataChanged += OnMasterDataChanged;

            // 🔹 Jika UCBuku juga memiliki DataChanged event (untuk refresh data buku)
            // ucBuku1.DataChanged += OnBukuDataChanged;
        }

        // 🔹 Event handler ketika data master berubah
        private void OnMasterDataChanged(object sender, EventArgs e)
        {
            // Refresh ComboBox di UCBuku
            ucBuku1.RefreshComboBoxData();

            // Optional: Anda bisa juga refresh data buku jika diperlukan
            // ucBuku1.RefreshData();

            // 🔹 DEBUG: Tampilkan pesan (bisa dihapus setelah testing)
            // MessageBox.Show("Data master berubah! Refreshing ComboBox buku...");
        }

        // 🔹 Optional: Event handler untuk perubahan data buku
        private void OnBukuDataChanged(object sender, EventArgs e)
        {
            // Jika ada perubahan di data buku, refresh apa yang diperlukan
            // Misalnya refresh dashboard atau laporan
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label4.Text = koneksi.Model.name;
        }

        private void ucHome1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            ucHome1.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button2.Height;
            SidePanel.Top = button2.Top;
            ucPenulis1.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button3.Height;
            SidePanel.Top = button3.Top;
            ucPenerbit1.BringToFront();
        }

        private void ucPenulis1_Load(object sender, EventArgs e)
        {

        }

        private void ucPenerbit1_Load(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            koneksi.Model.name = "";

            // Tampilkan login
            login formLogin = new login();
            formLogin.Show();

            // Tutup form aktif
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button4.Height;
            SidePanel.Top = button4.Top;
            ucKategori1.BringToFront();
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            SidePanel.Height = Button5.Height;
            SidePanel.Top = Button5.Top;
            ucRak1.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button6.Height;
            SidePanel.Top = button6.Top;
            ucBuku1.BringToFront();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button8.Height;
            SidePanel.Top = button8.Top;
            ucPeminjaman1.BringToFront();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            ucHome1.BringToFront();
        }

        // 🔹 Clean up event handlers ketika form ditutup
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Unsubscribe dari semua event untuk menghindari memory leak
            if (ucPenulis1 != null)
                ucPenulis1.DataChanged -= OnMasterDataChanged;

            if (ucPenerbit1 != null)
                ucPenerbit1.DataChanged -= OnMasterDataChanged;

            if (ucKategori1 != null)
                ucKategori1.DataChanged -= OnMasterDataChanged;

            if (ucRak1 != null)
                ucRak1.DataChanged -= OnMasterDataChanged;

            // if (ucBuku1 != null)
            //     ucBuku1.DataChanged -= OnBukuDataChanged;
        }
    }
}