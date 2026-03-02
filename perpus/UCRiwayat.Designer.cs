namespace perpus
{
    partial class UCRiwayat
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
            panel3 = new Panel();
            label2 = new Label();
            dgDetail = new DataGridView();
            panel2 = new Panel();
            label5 = new Label();
            txtCari = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            dgRiwayat = new DataGridView();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgDetail).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgRiwayat).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(421, 51);
            label1.Name = "label1";
            label1.Size = new Size(99, 31);
            label1.TabIndex = 21;
            label1.Text = "Riwayat";
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSteelBlue;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dgDetail);
            panel3.Location = new Point(461, 169);
            panel3.Name = "panel3";
            panel3.Size = new Size(399, 334);
            panel3.TabIndex = 23;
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
            dgDetail.Size = new Size(360, 288);
            dgDetail.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtCari);
            panel2.Location = new Point(56, 106);
            panel2.Name = "panel2";
            panel2.Size = new Size(804, 57);
            panel2.TabIndex = 22;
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
            // txtCari
            // 
            txtCari.Location = new Point(190, 18);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(430, 27);
            txtCari.TabIndex = 0;
            txtCari.TextChanged += txtCari_TextChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dgRiwayat);
            panel1.Location = new Point(56, 169);
            panel1.Name = "panel1";
            panel1.Size = new Size(399, 334);
            panel1.TabIndex = 25;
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
            // dgRiwayat
            // 
            dgRiwayat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgRiwayat.Location = new Point(21, 27);
            dgRiwayat.Name = "dgRiwayat";
            dgRiwayat.RowHeadersWidth = 51;
            dgRiwayat.Size = new Size(360, 288);
            dgRiwayat.TabIndex = 0;
            dgRiwayat.CellClick += dgRiwayat_CellClick;
            // 
            // UCRiwayat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Name = "UCRiwayat";
            Size = new Size(944, 555);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgDetail).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgRiwayat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel3;
        private DataGridView dgDetail;
        private Panel panel2;
        private Label label5;
        private TextBox txtCari;
        private Label label2;
        private Panel panel1;
        private Label label3;
        private DataGridView dgRiwayat;
    }
}
