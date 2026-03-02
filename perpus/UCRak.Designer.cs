namespace perpus
{
    partial class UCRak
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
            kapasitas = new TextBox();
            label4 = new Label();
            lokasi = new TextBox();
            label3 = new Label();
            nama = new TextBox();
            label2 = new Label();
            panel4 = new Panel();
            bHapus = new Button();
            bEdit = new Button();
            bTambah = new Button();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            label5 = new Label();
            cariRak = new TextBox();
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
            label1.Location = new Point(398, 74);
            label1.Name = "label1";
            label1.Size = new Size(54, 31);
            label1.TabIndex = 8;
            label1.Text = "Rak";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(kapasitas);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lokasi);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(nama);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(51, 153);
            panel1.Name = "panel1";
            panel1.Size = new Size(406, 240);
            panel1.TabIndex = 9;
            // 
            // kapasitas
            // 
            kapasitas.Location = new Point(123, 160);
            kapasitas.Name = "kapasitas";
            kapasitas.Size = new Size(253, 27);
            kapasitas.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(13, 159);
            label4.Name = "label4";
            label4.Size = new Size(104, 25);
            label4.TabIndex = 7;
            label4.Text = "Kapasitas :";
            // 
            // lokasi
            // 
            lokasi.Location = new Point(105, 107);
            lokasi.Name = "lokasi";
            lokasi.Size = new Size(271, 27);
            lokasi.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(25, 106);
            label3.Name = "label3";
            label3.Size = new Size(78, 25);
            label3.TabIndex = 5;
            label3.Text = "Lokasi :";
            // 
            // nama
            // 
            nama.Location = new Point(105, 55);
            nama.Name = "nama";
            nama.Size = new Size(271, 27);
            nama.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(25, 54);
            label2.Name = "label2";
            label2.Size = new Size(74, 25);
            label2.TabIndex = 3;
            label2.Text = "Nama :";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightSteelBlue;
            panel4.Controls.Add(bHapus);
            panel4.Controls.Add(bEdit);
            panel4.Controls.Add(bTambah);
            panel4.Location = new Point(51, 423);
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
            panel3.Location = new Point(474, 232);
            panel3.Name = "panel3";
            panel3.Size = new Size(419, 248);
            panel3.TabIndex = 12;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 14);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(391, 220);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(cariRak);
            panel2.Location = new Point(474, 153);
            panel2.Name = "panel2";
            panel2.Size = new Size(419, 57);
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
            // cariRak
            // 
            cariRak.Location = new Point(104, 15);
            cariRak.Name = "cariRak";
            cariRak.Size = new Size(283, 27);
            cariRak.TabIndex = 0;
            cariRak.TextChanged += cariRak_TextChanged;
            // 
            // UCRak
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Name = "UCRak";
            Size = new Size(944, 555);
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
        private TextBox kapasitas;
        private Label label4;
        private TextBox lokasi;
        private Label label3;
        private TextBox nama;
        private Label label2;
        private Panel panel4;
        private Button bHapus;
        private Button bEdit;
        private Button bTambah;
        private Panel panel3;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Label label5;
        private TextBox cariRak;
    }
}
