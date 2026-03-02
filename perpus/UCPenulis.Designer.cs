namespace perpus
{
    partial class UCPenulis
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
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            panel4 = new Panel();
            bHapus = new Button();
            bEdit = new Button();
            bTambah = new Button();
            panel1 = new Panel();
            tglLahir = new DateTimePicker();
            label4 = new Label();
            alamat = new TextBox();
            label3 = new Label();
            nama = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            cariPenulis = new TextBox();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSteelBlue;
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(460, 189);
            panel3.Name = "panel3";
            panel3.Size = new Size(353, 248);
            panel3.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 16);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(302, 208);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightSteelBlue;
            panel4.Controls.Add(bHapus);
            panel4.Controls.Add(bEdit);
            panel4.Controls.Add(bTambah);
            panel4.Location = new Point(37, 380);
            panel4.Name = "panel4";
            panel4.Size = new Size(406, 57);
            panel4.TabIndex = 2;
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
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(tglLahir);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(alamat);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(nama);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(37, 110);
            panel1.Name = "panel1";
            panel1.Size = new Size(406, 240);
            panel1.TabIndex = 1;
            // 
            // tglLahir
            // 
            tglLahir.Location = new Point(25, 168);
            tglLahir.Name = "tglLahir";
            tglLahir.Size = new Size(351, 27);
            tglLahir.TabIndex = 8;
            tglLahir.ValueChanged += tglLahir_ValueChanged;
            tglLahir.Enter += tglLahir_Enter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(25, 131);
            label4.Name = "label4";
            label4.Size = new Size(141, 25);
            label4.TabIndex = 7;
            label4.Text = "Tanggal Lahir :";
            // 
            // alamat
            // 
            alamat.Location = new Point(105, 79);
            alamat.Name = "alamat";
            alamat.Size = new Size(271, 27);
            alamat.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(25, 78);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 5;
            label3.Text = "Alamat :";
            // 
            // nama
            // 
            nama.Location = new Point(105, 27);
            nama.Name = "nama";
            nama.Size = new Size(271, 27);
            nama.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(25, 26);
            label2.Name = "label2";
            label2.Size = new Size(74, 25);
            label2.TabIndex = 3;
            label2.Text = "Nama :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(374, 31);
            label1.Name = "label1";
            label1.Size = new Size(91, 31);
            label1.TabIndex = 0;
            label1.Text = "Penulis";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(cariPenulis);
            panel2.Location = new Point(460, 110);
            panel2.Name = "panel2";
            panel2.Size = new Size(353, 57);
            panel2.TabIndex = 1;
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
            // cariPenulis
            // 
            cariPenulis.Location = new Point(104, 15);
            cariPenulis.Name = "cariPenulis";
            cariPenulis.Size = new Size(225, 27);
            cariPenulis.TabIndex = 0;
            cariPenulis.TextChanged += cariPenulis_TextChanged;
            // 
            // UCPenulis
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Name = "UCPenulis";
            Size = new Size(839, 555);
            Load += UCPenulis_Load;
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel3;
        private Panel panel4;
        private Panel panel1;
        private Label label1;
        private TextBox alamat;
        private Label label3;
        private TextBox nama;
        private Label label2;
        private Button bHapus;
        private Button bEdit;
        private Button bTambah;
        private Label label5;
        private TextBox textBox3;
        private Label label4;
        private Panel panel2;
        private TextBox cariPenulis;
        private DataGridView dataGridView1;
        private DateTimePicker tglLahir;
    }
}
