namespace perpus
{
    partial class UCPeminjaman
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
            panel4 = new Panel();
            labelStatus = new Label();
            labelID = new Label();
            bKembali = new Button();
            panel2 = new Panel();
            label5 = new Label();
            txtCariAdmin = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            dgRiwayatAdmin = new DataGridView();
            panel3 = new Panel();
            label2 = new Label();
            dgDetail = new DataGridView();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgRiwayatAdmin).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgDetail).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(375, 45);
            label1.Name = "label1";
            label1.Size = new Size(147, 31);
            label1.TabIndex = 8;
            label1.Text = "Peminjaman";
            label1.Click += label1_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightSteelBlue;
            panel4.Controls.Add(labelStatus);
            panel4.Controls.Add(labelID);
            panel4.Controls.Add(bKembali);
            panel4.Location = new Point(45, 438);
            panel4.Name = "panel4";
            panel4.Size = new Size(804, 57);
            panel4.TabIndex = 11;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(9, 34);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(50, 20);
            labelStatus.TabIndex = 11;
            labelStatus.Text = "label4";
            // 
            // labelID
            // 
            labelID.AutoSize = true;
            labelID.Location = new Point(9, 5);
            labelID.Name = "labelID";
            labelID.Size = new Size(50, 20);
            labelID.TabIndex = 10;
            labelID.Text = "label4";
            // 
            // bKembali
            // 
            bKembali.Location = new Point(159, 14);
            bKembali.Name = "bKembali";
            bKembali.Size = new Size(167, 29);
            bKembali.TabIndex = 9;
            bKembali.Text = "Kembali";
            bKembali.UseVisualStyleBackColor = true;
            bKembali.Click += bKembali_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtCariAdmin);
            panel2.Location = new Point(45, 96);
            panel2.Name = "panel2";
            panel2.Size = new Size(804, 57);
            panel2.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.Location = new Point(113, 18);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 9;
            label5.Text = "Cari :";
            // 
            // txtCariAdmin
            // 
            txtCariAdmin.Location = new Point(190, 18);
            txtCariAdmin.Name = "txtCariAdmin";
            txtCariAdmin.Size = new Size(430, 27);
            txtCariAdmin.TabIndex = 0;
            txtCariAdmin.TextChanged += txtCariAdmin_TextChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dgRiwayatAdmin);
            panel1.Location = new Point(45, 159);
            panel1.Name = "panel1";
            panel1.Size = new Size(399, 273);
            panel1.TabIndex = 27;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 4);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 24;
            label3.Text = "Riwayat";
            // 
            // dgRiwayatAdmin
            // 
            dgRiwayatAdmin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgRiwayatAdmin.Location = new Point(21, 27);
            dgRiwayatAdmin.Name = "dgRiwayatAdmin";
            dgRiwayatAdmin.RowHeadersWidth = 51;
            dgRiwayatAdmin.Size = new Size(360, 229);
            dgRiwayatAdmin.TabIndex = 0;
            dgRiwayatAdmin.CellClick += dgRiwayatAdmin_CellClick;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSteelBlue;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dgDetail);
            panel3.Location = new Point(450, 159);
            panel3.Name = "panel3";
            panel3.Size = new Size(399, 273);
            panel3.TabIndex = 26;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 4);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 24;
            label2.Text = "Detail Buku";
            // 
            // dgDetail
            // 
            dgDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgDetail.Location = new Point(21, 27);
            dgDetail.Name = "dgDetail";
            dgDetail.RowHeadersWidth = 51;
            dgDetail.Size = new Size(360, 229);
            dgDetail.TabIndex = 0;
            // 
            // UCPeminjaman
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(panel3);
            Controls.Add(label1);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Name = "UCPeminjaman";
            Size = new Size(944, 555);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgRiwayatAdmin).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgDetail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel4;
        private Button bKembali;
        private Panel panel2;
        private Label label5;
        private TextBox txtCariAdmin;
        private Panel panel1;
        private Label label3;
        private DataGridView dgRiwayatAdmin;
        private Panel panel3;
        private Label label2;
        private DataGridView dgDetail;
        private Label labelStatus;
        private Label labelID;
    }
}
