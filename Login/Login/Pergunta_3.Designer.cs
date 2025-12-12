namespace Login
{
    partial class btnRespostaA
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
            label1 = new Label();
            button1 = new Button();
            btnRespostasB = new Button();
            btnRespostaC = new Button();
            btnRespostaD = new Button();
            btnRespostaE = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(342, 25);
            label1.TabIndex = 0;
            label1.Text = "3) Quantas capitais existem no Brasil ?";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSalmon;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(79, 86);
            button1.Name = "button1";
            button1.Size = new Size(204, 40);
            button1.TabIndex = 1;
            button1.Text = "A) 27";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnRespostasB
            // 
            btnRespostasB.BackColor = Color.DarkSalmon;
            btnRespostasB.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostasB.ForeColor = Color.Snow;
            btnRespostasB.Location = new Point(79, 150);
            btnRespostasB.Name = "btnRespostasB";
            btnRespostasB.Size = new Size(204, 40);
            btnRespostasB.TabIndex = 2;
            btnRespostasB.Text = "B) 26";
            btnRespostasB.UseVisualStyleBackColor = false;
            // 
            // btnRespostaC
            // 
            btnRespostaC.BackColor = Color.DarkSalmon;
            btnRespostaC.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaC.ForeColor = Color.Snow;
            btnRespostaC.Location = new Point(79, 223);
            btnRespostaC.Name = "btnRespostaC";
            btnRespostaC.Size = new Size(204, 40);
            btnRespostaC.TabIndex = 3;
            btnRespostaC.Text = "C) 25";
            btnRespostaC.UseVisualStyleBackColor = false;
            // 
            // btnRespostaD
            // 
            btnRespostaD.BackColor = Color.DarkSalmon;
            btnRespostaD.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaD.ForeColor = Color.Snow;
            btnRespostaD.Location = new Point(79, 292);
            btnRespostaD.Name = "btnRespostaD";
            btnRespostaD.Size = new Size(204, 40);
            btnRespostaD.TabIndex = 4;
            btnRespostaD.Text = "D) 24";
            btnRespostaD.UseVisualStyleBackColor = false;
            // 
            // btnRespostaE
            // 
            btnRespostaE.BackColor = Color.DarkSalmon;
            btnRespostaE.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaE.ForeColor = Color.Snow;
            btnRespostaE.Location = new Point(79, 357);
            btnRespostaE.Name = "btnRespostaE";
            btnRespostaE.Size = new Size(204, 40);
            btnRespostaE.TabIndex = 5;
            btnRespostaE.Text = "E) 15";
            btnRespostaE.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnRespostaE);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnRespostaD);
            panel1.Controls.Add(btnRespostasB);
            panel1.Controls.Add(btnRespostaC);
            panel1.Location = new Point(427, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(361, 426);
            panel1.TabIndex = 6;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = Properties.Resources.mapa_do_brasil_legendado_pintado_regioes;
            pictureBox1.Image = Properties.Resources.mapa_do_brasil_legendado_pintado_regioes;
            pictureBox1.InitialImage = Properties.Resources.mapa_do_brasil_legendado_pintado_regioes;
            pictureBox1.Location = new Point(25, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(375, 424);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnRespostaA
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Name = "btnRespostaA";
            Text = "Pergunta2";
            Load += btnRespostaA_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button btnRespostasB;
        private Button btnRespostaC;
        private Button btnRespostaD;
        private Button btnRespostaE;
        private Panel panel1;
        private PictureBox pictureBox1;
    }
}