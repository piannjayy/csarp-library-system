namespace perpus
{
    partial class UCBuku
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            cbRak = new ComboBox();
            cbKategori = new ComboBox();
            cbPenerbit = new ComboBox();
            cbPenulis = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            isbn = new TextBox();
            label6 = new Label();
            judul = new TextBox();
            label4 = new Label();
            stok = new TextBox();
            label3 = new Label();
            tahun = new TextBox();
            label2 = new Label();
            panel4 = new Panel();
            bHapus = new Button();
            bEdit = new Button();
            bTambah = new Button();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            label5 = new Label();
            cariBuku = new TextBox();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(365, 64);
            label1.Name = "label1";
            label1.Size = new Size(70, 31);
            label1.TabIndex = 8;
            label1.Text = "Buku";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(cbRak);
            panel1.Controls.Add(cbKategori);
            panel1.Controls.Add(cbPenerbit);
            panel1.Controls.Add(cbPenulis);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(isbn);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(judul);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(stok);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(tahun);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(51, 153);
            panel1.Name = "panel1";
            panel1.Size = new Size(505, 282);
            panel1.TabIndex = 9;
            // 
            // cbRak
            // 
            cbRak.FormattingEnabled = true;
            cbRak.Location = new Point(91, 189);
            cbRak.Name = "cbRak";
            cbRak.Size = new Size(147, 28);
            cbRak.TabIndex = 18;
            // 
            // cbKategori
            // 
            cbKategori.FormattingEnabled = true;
            cbKategori.Location = new Point(110, 140);
            cbKategori.Name = "cbKategori";
            cbKategori.Size = new Size(128, 28);
            cbKategori.TabIndex = 17;
            // 
            // cbPenerbit
            // 
            cbPenerbit.FormattingEnabled = true;
            cbPenerbit.Location = new Point(110, 86);
            cbPenerbit.Name = "cbPenerbit";
            cbPenerbit.Size = new Size(128, 28);
            cbPenerbit.TabIndex = 16;
            // 
            // cbPenulis
            // 
            cbPenulis.FormattingEnabled = true;
            cbPenulis.Location = new Point(110, 35);
            cbPenulis.Name = "cbPenulis";
            cbPenulis.Size = new Size(128, 28);
            cbPenulis.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.Location = new Point(30, 189);
            label7.Name = "label7";
            label7.Size = new Size(55, 25);
            label7.TabIndex = 14;
            label7.Text = "Rak :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label8.Location = new Point(18, 139);
            label8.Name = "label8";
            label8.Size = new Size(98, 25);
            label8.TabIndex = 13;
            label8.Text = "Kategori :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label9.Location = new Point(18, 85);
            label9.Name = "label9";
            label9.Size = new Size(97, 25);
            label9.TabIndex = 12;
            label9.Text = "Penerbit :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label10.Location = new Point(30, 33);
            label10.Name = "label10";
            label10.Size = new Size(85, 25);
            label10.TabIndex = 11;
            label10.Text = "Penulis :";
            // 
            // isbn
            // 
            isbn.Location = new Point(344, 90);
            isbn.Name = "isbn";
            isbn.Size = new Size(116, 27);
            isbn.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.Location = new Point(264, 89);
            label6.Name = "label6";
            label6.Size = new Size(66, 25);
            label6.TabIndex = 9;
            label6.Text = "ISBN :";
            // 
            // judul
            // 
            judul.Location = new Point(362, 39);
            judul.Name = "judul";
            judul.Size = new Size(98, 27);
            judul.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(264, 38);
            label4.Name = "label4";
            label4.Size = new Size(71, 25);
            label4.TabIndex = 7;
            label4.Text = "Judul :";
            // 
            // stok
            // 
            stok.Location = new Point(344, 192);
            stok.Name = "stok";
            stok.Size = new Size(116, 27);
            stok.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(264, 191);
            label3.Name = "label3";
            label3.Size = new Size(63, 25);
            label3.TabIndex = 5;
            label3.Text = "Stok :";
            // 
            // tahun
            // 
            tahun.Location = new Point(344, 140);
            tahun.Name = "tahun";
            tahun.Size = new Size(116, 27);
            tahun.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(264, 139);
            label2.Name = "label2";
            label2.Size = new Size(76, 25);
            label2.TabIndex = 3;
            label2.Text = "Tahun :";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightSteelBlue;
            panel4.Controls.Add(bHapus);
            panel4.Controls.Add(bEdit);
            panel4.Controls.Add(bTambah);
            panel4.Location = new Point(105, 470);
            panel4.Name = "panel4";
            panel4.Size = new Size(406, 57);
            panel4.TabIndex = 11;
            // 
            // bHapus
            // 
            bHapus.Location = new Point(282, 14);
            bHapus.Name = "bHapus";
            bHapus.Size = new Size(94, 29);
            bHapus.TabIndex = 11;
            bHapus.Text = "hapus";
            bHapus.UseVisualStyleBackColor = true;
            bHapus.Click += bHapus_Click;
            // 
            // bEdit
            // 
            bEdit.Location = new Point(156, 14);
            bEdit.Name = "bEdit";
            bEdit.Size = new Size(94, 29);
            bEdit.TabIndex = 10;
            bEdit.Text = "edit";
            bEdit.UseVisualStyleBackColor = true;
            bEdit.Click += bEdit_Click;
            // 
            // bTambah
            // 
            bTambah.Location = new Point(25, 15);
            bTambah.Name = "bTambah";
            bTambah.Size = new Size(94, 29);
            bTambah.TabIndex = 9;
            bTambah.Text = "tambah";
            bTambah.UseVisualStyleBackColor = true;
            bTambah.Click += bTambah_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSteelBlue;
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(581, 233);
            panel3.Name = "panel3";
            panel3.Size = new Size(350, 264);
            panel3.TabIndex = 12;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 14);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(322, 220);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(cariBuku);
            panel2.Location = new Point(581, 154);
            panel2.Name = "panel2";
            panel2.Size = new Size(350, 57);
            panel2.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.Location = new Point(27, 15);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 9;
            label5.Text = "Cari :";
            // 
            // cariBuku
            // 
            cariBuku.Location = new Point(104, 15);
            cariBuku.Name = "cariBuku";
            cariBuku.Size = new Size(215, 27);
            cariBuku.TabIndex = 0;
            cariBuku.TextChanged += cariBuku_TextChanged;
            // 
            // UCBuku
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Name = "UCBuku";
            Size = new Size(1016, 555);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TextBox isbn;
        private Label label6;
        private TextBox judul;
        private Label label4;
        private TextBox stok;
        private Label label3;
        private TextBox tahun;
        private Label label2;
        private Panel panel4;
        private Button bHapus;
        private Button bEdit;
        private Button bTambah;
        private Panel panel3;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Label label5;
        private TextBox cariBuku;
        private ComboBox cbRak;
        private ComboBox cbKategori;
        private ComboBox cbPenerbit;
        private ComboBox cbPenulis;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}
