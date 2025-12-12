namespace Login
{
    partial class entrada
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
            components = new System.ComponentModel.Container();
            progressBar1 = new ProgressBar();
            btnContinuar = new Button();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.BackColor = Color.Snow;
            progressBar1.Location = new Point(12, 398);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(677, 28);
            progressBar1.TabIndex = 25;
            progressBar1.Click += progressBar1_Click;
            // 
            // btnContinuar
            // 
            btnContinuar.BackColor = Color.Snow;
            btnContinuar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnContinuar.Location = new Point(695, 398);
            btnContinuar.Name = "btnContinuar";
            btnContinuar.Size = new Size(93, 28);
            btnContinuar.TabIndex = 26;
            btnContinuar.Text = "Continuar";
            btnContinuar.UseVisualStyleBackColor = false;
            btnContinuar.Click += btnContinuar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(label1);
            panel1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            panel1.Location = new Point(69, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(652, 77);
            panel1.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(26, 17);
            label1.Name = "label1";
            label1.Size = new Size(594, 45);
            label1.TabIndex = 0;
            label1.Text = "Quiz - Conhecimentos escolares gerais";
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = Properties.Resources.design_plano_volta_para_o_fundo_da_escola_com_quadro_negro_23_2148616010;
            pictureBox1.Image = Properties.Resources.design_plano_volta_para_o_fundo_da_escola_com_quadro_negro_23_21486160101;
            pictureBox1.Location = new Point(67, 108);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(654, 275);
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // entrada
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Chocolate;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(btnContinuar);
            Controls.Add(progressBar1);
            Name = "entrada";
            Text = "entrada";
            Load += entrada_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ProgressBar progressBar1;
        private Button btnContinuar;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
    }
}