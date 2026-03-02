using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace perpus
{
    public partial class Anggota : Form
    {
        public Anggota()
        {
            InitializeComponent();
            label4.Text = koneksi.Model.name;
            SidePanel.Height = 4;                 // tinggi garis bawah
            SidePanel.Top = button3.Bottom - SidePanel.Height;  // tepat di bawah button
            SidePanel.Left = button3.Left;        // optional, biar sejajar kiri
            SidePanel.Width = button3.Width;
            ucBeranda1.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            koneksi.Model.name = "";

            // Tampilkan login
            login formLogin = new login();
            formLogin.Show();

            // Tutup form aktif
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SidePanel.Height = 4;                 // tinggi garis bawah
            SidePanel.Top = button3.Bottom - SidePanel.Height;  // tepat di bawah button
            SidePanel.Left = button3.Left;        // optional, biar sejajar kiri
            SidePanel.Width = button3.Width;
            ucBeranda1.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SidePanel.Height = 4;                 // tinggi garis bawah
            SidePanel.Top = button2.Bottom - SidePanel.Height;  // tepat di bawah button
            SidePanel.Left = button2.Left;        // optional, biar sejajar kiri
            SidePanel.Width = button2.Width;
            ucPinjam1.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SidePanel.Height = 4;                 // tinggi garis bawah
            SidePanel.Top = button4.Bottom - SidePanel.Height;  // tepat di bawah button
            SidePanel.Left = button4.Left;        // optional, biar sejajar kiri
            SidePanel.Width = button4.Width;
            ucBukuuser1.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SidePanel.Height = 4;                 // tinggi garis bawah
            SidePanel.Top = button5.Bottom - SidePanel.Height;  // tepat di bawah button
            SidePanel.Left = button5.Left;        // optional, biar sejajar kiri
            SidePanel.Width = button5.Width;
            ucRiwayat1.BringToFront();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ucBeranda1.BringToFront();
        }
    }
}
