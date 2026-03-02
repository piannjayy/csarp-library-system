namespace perpus
{
    partial class UCPinjam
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
            panel2 = new Panel();
            bSimpan = new Button();
            label1 = new Label();
            panel1 = new Panel();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            combobox1 = new ComboBox();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel4 = new Panel();
            bHapus = new Button();
            bEdit = new Button();
            bTambah = new Button();
            panel3 = new Panel();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            label10 = new Label();
            label11 = new Label();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(bSimpan);
            panel2.Location = new Point(46, 433);
            panel2.Name = "panel2";
            panel2.Size = new Size(853, 57);
            panel2.TabIndex = 21;
            // 
            // bSimpan
            // 
            bSimpan.Location = new Point(243, 14);
            bSimpan.Name = "bSimpan";
            bSimpan.Size = new Size(338, 29);
            bSimpan.TabIndex = 10;
            bSimpan.Text = "Simpan Peminjaman";
            bSimpan.UseVisualStyleBackColor = true;
            bSimpan.Click += bSimpan_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(388, 64);
            label1.Name = "label1";
            label1.Size = new Size(147, 31);
            label1.TabIndex = 18;
            label1.Text = "Peminjaman";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(combobox1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(46, 124);
            panel1.Name = "panel1";
            panel1.Size = new Size(406, 240);
            panel1.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(177, 164);
            label9.Name = "label9";
            label9.Size = new Size(62, 25);
            label9.TabIndex = 12;
            label9.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(177, 123);
            label8.Name = "label8";
            label8.Size = new Size(62, 25);
            label8.TabIndex = 11;
            label8.Text = "label8";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(177, 79);
            label7.Name = "label7";
            label7.Size = new Size(62, 25);
            label7.TabIndex = 10;
            label7.Text = "label7";
            // 
            // combobox1
            // 
            combobox1.FormattingEnabled = true;
            combobox1.Location = new Point(125, 28);
            combobox1.Name = "combobox1";
            combobox1.Size = new Size(251, 28);
            combobox1.TabIndex = 9;
            combobox1.SelectedIndexChanged += combobox1_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.Location = new Point(25, 164);
            label6.Name = "label6";
            label6.Size = new Size(97, 25);
            label6.TabIndex = 8;
            label6.Text = "Penerbit :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(25, 123);
            label4.Name = "label4";
            label4.Size = new Size(85, 25);
            label4.TabIndex = 7;
            label4.Text = "Penulis :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(25, 79);
            label3.Name = "label3";
            label3.Size = new Size(123, 25);
            label3.TabIndex = 5;
            label3.Text = "Judul Buku :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(25, 27);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 3;
            label2.Text = "ID Buku :";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightSteelBlue;
            panel4.Controls.Add(bHapus);
            panel4.Controls.Add(bEdit);
            panel4.Controls.Add(bTambah);
            panel4.Location = new Point(46, 370);
            panel4.Name = "panel4";
            panel4.Size = new Size(406, 57);
            panel4.TabIndex = 20;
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
            panel3.Controls.Add(label5);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(480, 124);
            panel3.Name = "panel3";
            panel3.Size = new Size(419, 303);
            panel3.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 6);
            label5.Name = "label5";
            label5.Size = new Size(112, 20);
            label5.TabIndex = 1;
            label5.Text = "Keranjang buku";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(391, 262);
            dataGridView1.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(170, 206);
            label10.Name = "label10";
            label10.Size = new Size(69, 25);
            label10.TabIndex = 13;
            label10.Text = "label10";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label11.Location = new Point(25, 206);
            label11.Name = "label11";
            label11.Size = new Size(63, 25);
            label11.TabIndex = 14;
            label11.Text = "Stok :";
            // 
            // UCPinjam
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Name = "UCPinjam";
            Size = new Size(944, 555);
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Button bSimpan;
        private Label label1;
        private Panel panel1;
        private Label label9;
        private Label label8;
        private Label label7;
        private ComboBox combobox1;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label2;
        private Panel panel4;
        private Button bHapus;
        private Button bEdit;
        private Button bTambah;
        private Panel panel3;
        private Label label5;
        private DataGridView dataGridView1;
        private Label label11;
        private Label label10;
    }
}
