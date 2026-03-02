namespace perpus
{
    partial class login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel3 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            bregist = new Button();
            label6 = new Label();
            blogin = new Button();
            label5 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            tUsername = new TextBox();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1147, 624);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSteelBlue;
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(139, 81);
            panel3.Name = "panel3";
            panel3.Size = new Size(442, 442);
            panel3.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(106, 254);
            label3.Name = "label3";
            label3.Size = new Size(227, 41);
            label3.TabIndex = 4;
            label3.Text = "WebsitePerpus";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(179, 188);
            label2.Name = "label2";
            label2.Size = new Size(51, 41);
            label2.TabIndex = 3;
            label2.Text = "To";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(148, 122);
            label1.Name = "label1";
            label1.Size = new Size(147, 41);
            label1.TabIndex = 2;
            label1.Text = "Welcome";
            // 
            // panel2
            // 
            panel2.BackColor = Color.AliceBlue;
            panel2.Controls.Add(bregist);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(blogin);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(tUsername);
            panel2.Location = new Point(139, 81);
            panel2.Name = "panel2";
            panel2.Size = new Size(859, 442);
            panel2.TabIndex = 0;
            // 
            // bregist
            // 
            bregist.BackColor = Color.IndianRed;
            bregist.Location = new Point(660, 315);
            bregist.Name = "bregist";
            bregist.Size = new Size(172, 42);
            bregist.TabIndex = 8;
            bregist.Text = "Register";
            bregist.UseVisualStyleBackColor = false;
            bregist.Click += bregist_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(587, 78);
            label6.Name = "label6";
            label6.Size = new Size(97, 41);
            label6.TabIndex = 5;
            label6.Text = "Login";
            // 
            // blogin
            // 
            blogin.BackColor = Color.LightSteelBlue;
            blogin.Location = new Point(473, 315);
            blogin.Name = "blogin";
            blogin.Size = new Size(172, 42);
            blogin.TabIndex = 2;
            blogin.Text = "Login";
            blogin.UseVisualStyleBackColor = false;
            blogin.Click += blogin_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label5.Location = new Point(473, 233);
            label5.Name = "label5";
            label5.Size = new Size(91, 23);
            label5.TabIndex = 7;
            label5.Text = "Password :";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(575, 232);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(245, 27);
            textBox2.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.Location = new Point(473, 166);
            label4.Name = "label4";
            label4.Size = new Size(96, 23);
            label4.TabIndex = 5;
            label4.Text = "Username :";
            // 
            // tUsername
            // 
            tUsername.Location = new Point(575, 165);
            tUsername.Name = "tUsername";
            tUsername.Size = new Size(245, 27);
            tUsername.TabIndex = 2;
            tUsername.TextChanged += tUsername_TextChanged;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 624);
            Controls.Add(panel1);
            Name = "login";
            Text = "login";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private Label label5;
        private TextBox textBox2;
        private Label label4;
        private TextBox tUsername;
        private Button bregist;
        private Label label6;
        private Button blogin;
    }
}
