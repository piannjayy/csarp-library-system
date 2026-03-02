namespace perpus
{
    partial class Anggota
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
            SidePanel = new FlowLayoutPanel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            ucBeranda1 = new UCBeranda();
            ucPinjam1 = new UCPinjam();
            ucBukuuser1 = new UCBukuuser();
            ucRiwayat1 = new UCRiwayat();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(SidePanel);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1301, 74);
            panel1.TabIndex = 0;
            // 
            // SidePanel
            // 
            SidePanel.BackColor = Color.White;
            SidePanel.Location = new Point(545, 45);
            SidePanel.Name = "SidePanel";
            SidePanel.Size = new Size(139, 10);
            SidePanel.TabIndex = 10;
            // 
            // button5
            // 
            button5.BackColor = Color.LightSteelBlue;
            button5.Location = new Point(980, 12);
            button5.Name = "button5";
            button5.Size = new Size(139, 47);
            button5.TabIndex = 9;
            button5.Text = "Riwayat";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.LightSteelBlue;
            button4.Location = new Point(835, 12);
            button4.Name = "button4";
            button4.Size = new Size(139, 47);
            button4.TabIndex = 8;
            button4.Text = "Buku";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.LightSteelBlue;
            button3.Location = new Point(545, 12);
            button3.Name = "button3";
            button3.Size = new Size(139, 47);
            button3.TabIndex = 6;
            button3.Text = "Home";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSteelBlue;
            button2.Location = new Point(690, 12);
            button2.Name = "button2";
            button2.Size = new Size(139, 47);
            button2.TabIndex = 5;
            button2.Text = "Peminjaman";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightSteelBlue;
            button1.Location = new Point(1121, 12);
            button1.Name = "button1";
            button1.Size = new Size(139, 47);
            button1.TabIndex = 4;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 24);
            label1.Name = "label1";
            label1.Size = new Size(140, 31);
            label1.TabIndex = 1;
            label1.Text = "Web Perpus";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(427, 204);
            label2.Name = "label2";
            label2.Size = new Size(268, 31);
            label2.TabIndex = 2;
            label2.Text = "Welkam to may webset,";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(690, 204);
            label4.Name = "label4";
            label4.Size = new Size(79, 31);
            label4.TabIndex = 3;
            label4.Text = "label4";
            // 
            // ucBeranda1
            // 
            ucBeranda1.Location = new Point(203, 80);
            ucBeranda1.Name = "ucBeranda1";
            ucBeranda1.Size = new Size(1180, 694);
            ucBeranda1.TabIndex = 4;
            // 
            // ucPinjam1
            // 
            ucPinjam1.Location = new Point(171, 109);
            ucPinjam1.Name = "ucPinjam1";
            ucPinjam1.Size = new Size(1180, 694);
            ucPinjam1.TabIndex = 10;
            // 
            // ucBukuuser1
            // 
            ucBukuuser1.Location = new Point(171, 109);
            ucBukuuser1.Name = "ucBukuuser1";
            ucBukuuser1.Size = new Size(1180, 694);
            ucBukuuser1.TabIndex = 11;
            // 
            // ucRiwayat1
            // 
            ucRiwayat1.Location = new Point(160, 127);
            ucRiwayat1.Name = "ucRiwayat1";
            ucRiwayat1.Size = new Size(1180, 694);
            ucRiwayat1.TabIndex = 12;
            // 
            // Anggota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1297, 702);
            Controls.Add(ucRiwayat1);
            Controls.Add(ucBukuuser1);
            Controls.Add(ucPinjam1);
            Controls.Add(ucBeranda1);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Anggota";
            Text = "Anggota";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label4;
        private Button button1;
        private Button button2;
        private Button button3;
        private UCBeranda ucBeranda1;
        private Button button5;
        private Button button4;
        private UCPinjam ucPinjam1;
        private UCBukuuser ucBukuuser1;
        private FlowLayoutPanel SidePanel;
        private UCRiwayat ucRiwayat1;
    }
}