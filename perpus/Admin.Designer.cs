namespace perpus
{
    partial class Admin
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button8 = new Button();
            SidePanel = new Panel();
            button6 = new Button();
            Button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button1 = new Button();
            button2 = new Button();
            button7 = new Button();
            panel2 = new Panel();
            label4 = new Label();
            label2 = new Label();
            ucHome1 = new UCHome();
            ucPenerbit1 = new UCPenerbit();
            ucPenulis1 = new UCPenulis();
            ucKategori1 = new UCKategori();
            ucRak1 = new UCRak();
            ucBuku1 = new UCBuku();
            ucPeminjaman1 = new UCPeminjaman();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(button8);
            panel1.Controls.Add(SidePanel);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(Button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(197, 700);
            panel1.TabIndex = 0;
            // 
            // button8
            // 
            button8.BackColor = Color.LightSteelBlue;
            button8.Location = new Point(0, 564);
            button8.Name = "button8";
            button8.Size = new Size(197, 59);
            button8.TabIndex = 9;
            button8.Text = "Peminjaman";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // SidePanel
            // 
            SidePanel.BackColor = Color.White;
            SidePanel.Location = new Point(3, 80);
            SidePanel.Name = "SidePanel";
            SidePanel.Size = new Size(10, 59);
            SidePanel.TabIndex = 3;
            // 
            // button6
            // 
            button6.BackColor = Color.LightSteelBlue;
            button6.Location = new Point(0, 478);
            button6.Name = "button6";
            button6.Size = new Size(197, 59);
            button6.TabIndex = 8;
            button6.Text = "Buku";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // Button5
            // 
            Button5.BackColor = Color.LightSteelBlue;
            Button5.Location = new Point(0, 389);
            Button5.Name = "Button5";
            Button5.Size = new Size(197, 59);
            Button5.TabIndex = 7;
            Button5.Text = "Rak";
            Button5.UseVisualStyleBackColor = false;
            Button5.Click += Button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.LightSteelBlue;
            button4.Location = new Point(0, 307);
            button4.Name = "button4";
            button4.Size = new Size(197, 59);
            button4.TabIndex = 6;
            button4.Text = "kategori";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.LightSteelBlue;
            button3.Location = new Point(0, 227);
            button3.Name = "button3";
            button3.Size = new Size(197, 59);
            button3.TabIndex = 5;
            button3.Text = "penerbit";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightSteelBlue;
            button1.Location = new Point(0, 80);
            button1.Name = "button1";
            button1.Size = new Size(197, 59);
            button1.TabIndex = 4;
            button1.Text = "Home";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSteelBlue;
            button2.Location = new Point(0, 148);
            button2.Name = "button2";
            button2.Size = new Size(197, 59);
            button2.TabIndex = 3;
            button2.Text = "penulis";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.LightSteelBlue;
            button7.Location = new Point(1068, 12);
            button7.Name = "button7";
            button7.Size = new Size(197, 59);
            button7.TabIndex = 9;
            button7.Text = "Logout";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.CornflowerBlue;
            panel2.Controls.Add(label4);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1298, 77);
            panel2.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(147, 34);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 2;
            label4.Text = "label4";
            label4.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 20);
            label2.Name = "label2";
            label2.Size = new Size(100, 38);
            label2.TabIndex = 3;
            label2.Text = "admin";
            label2.Click += label2_Click;
            // 
            // ucHome1
            // 
            ucHome1.Location = new Point(236, 96);
            ucHome1.Name = "ucHome1";
            ucHome1.Size = new Size(1049, 581);
            ucHome1.TabIndex = 2;
            ucHome1.Load += ucHome1_Load;
            // 
            // ucPenerbit1
            // 
            ucPenerbit1.Location = new Point(216, 108);
            ucPenerbit1.Name = "ucPenerbit1";
            ucPenerbit1.Size = new Size(1049, 694);
            ucPenerbit1.TabIndex = 3;
            ucPenerbit1.Load += ucPenerbit1_Load;
            // 
            // ucPenulis1
            // 
            ucPenulis1.Location = new Point(216, 108);
            ucPenulis1.Name = "ucPenulis1";
            ucPenulis1.Size = new Size(1049, 694);
            ucPenulis1.TabIndex = 4;
            ucPenulis1.Load += ucPenulis1_Load;
            // 
            // ucKategori1
            // 
            ucKategori1.Location = new Point(203, 83);
            ucKategori1.Name = "ucKategori1";
            ucKategori1.Size = new Size(1180, 694);
            ucKategori1.TabIndex = 4;
            // 
            // ucRak1
            // 
            ucRak1.Location = new Point(216, 83);
            ucRak1.Name = "ucRak1";
            ucRak1.Size = new Size(1107, 628);
            ucRak1.TabIndex = 5;
            // 
            // ucBuku1
            // 
            ucBuku1.Location = new Point(203, 108);
            ucBuku1.Name = "ucBuku1";
            ucBuku1.Size = new Size(1512, 694);
            ucBuku1.TabIndex = 6;
            // 
            // ucPeminjaman1
            // 
            ucPeminjaman1.Location = new Point(226, 131);
            ucPeminjaman1.Name = "ucPeminjaman1";
            ucPeminjaman1.Size = new Size(1180, 694);
            ucPeminjaman1.TabIndex = 7;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1297, 702);
            Controls.Add(ucPeminjaman1);
            Controls.Add(ucBuku1);
            Controls.Add(ucRak1);
            Controls.Add(ucKategori1);
            Controls.Add(ucPenulis1);
            Controls.Add(ucPenerbit1);
            Controls.Add(ucHome1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Admin";
            Text = "Admin";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button button7;
        private Button button6;
        private Button Button5;
        private Button button4;
        private Button button3;
        private Button button1;
        private Button button2;
        private Label label2;
        private Label label4;
        private UCHome ucHome1;
        private Panel SidePanel;
        private UCPenerbit ucPenerbit1;
        private UCPenulis ucPenulis1;
        private UCKategori ucKategori1;
        private UCRak ucRak1;
        private UCBuku ucBuku1;
        private Button button8;
        private UCPeminjaman ucPeminjaman1;
    }
}