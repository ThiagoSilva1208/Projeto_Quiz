namespace Login
{
    partial class Pergunta1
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
            btnRespostaA = new Button();
            btnRespostaB = new Button();
            btnRespostaC = new Button();
            btnRespostaD = new Button();
            btnRespostaE = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(20, 19);
            label1.Name = "label1";
            label1.Size = new Size(576, 25);
            label1.TabIndex = 0;
            label1.Text = "1) Dada a equação x2-6x+9 = 0, determine as raízes da equação: ";
            // 
            // btnRespostaA
            // 
            btnRespostaA.BackColor = Color.DarkSalmon;
            btnRespostaA.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaA.ForeColor = Color.Snow;
            btnRespostaA.Location = new Point(184, 82);
            btnRespostaA.Name = "btnRespostaA";
            btnRespostaA.Size = new Size(204, 40);
            btnRespostaA.TabIndex = 1;
            btnRespostaA.Text = "A) -3 e 2";
            btnRespostaA.UseVisualStyleBackColor = false;
            btnRespostaA.Click += btnRespostaA_Click;
            // 
            // btnRespostaB
            // 
            btnRespostaB.BackColor = Color.DarkSalmon;
            btnRespostaB.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaB.ForeColor = Color.Snow;
            btnRespostaB.Location = new Point(184, 148);
            btnRespostaB.Name = "btnRespostaB";
            btnRespostaB.Size = new Size(204, 40);
            btnRespostaB.TabIndex = 2;
            btnRespostaB.Text = "B) 1 e 4";
            btnRespostaB.UseVisualStyleBackColor = false;
            btnRespostaB.Click += btnRespostaB_Click;
            // 
            // btnRespostaC
            // 
            btnRespostaC.BackColor = Color.DarkSalmon;
            btnRespostaC.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaC.ForeColor = Color.Snow;
            btnRespostaC.Location = new Point(184, 207);
            btnRespostaC.Name = "btnRespostaC";
            btnRespostaC.Size = new Size(204, 40);
            btnRespostaC.TabIndex = 3;
            btnRespostaC.Text = "C) 5 e 5";
            btnRespostaC.UseVisualStyleBackColor = false;
            btnRespostaC.Click += btnRespostaC_Click;
            // 
            // btnRespostaD
            // 
            btnRespostaD.BackColor = Color.DarkSalmon;
            btnRespostaD.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaD.ForeColor = Color.Snow;
            btnRespostaD.Location = new Point(184, 274);
            btnRespostaD.Name = "btnRespostaD";
            btnRespostaD.Size = new Size(204, 40);
            btnRespostaD.TabIndex = 4;
            btnRespostaD.Text = "D) 2 e 6";
            btnRespostaD.UseVisualStyleBackColor = false;
            btnRespostaD.Click += btnRespostaD_Click;
            // 
            // btnRespostaE
            // 
            btnRespostaE.BackColor = Color.DarkSalmon;
            btnRespostaE.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaE.ForeColor = Color.Snow;
            btnRespostaE.Location = new Point(184, 335);
            btnRespostaE.Name = "btnRespostaE";
            btnRespostaE.Size = new Size(204, 40);
            btnRespostaE.TabIndex = 5;
            btnRespostaE.Text = "E) 4  e -6";
            btnRespostaE.UseVisualStyleBackColor = false;
            btnRespostaE.Click += btnRespostaE_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnRespostaE);
            panel1.Controls.Add(btnRespostaA);
            panel1.Controls.Add(btnRespostaD);
            panel1.Controls.Add(btnRespostaB);
            panel1.Controls.Add(btnRespostaC);
            panel1.ForeColor = Color.CornflowerBlue;
            panel1.Location = new Point(88, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(595, 407);
            panel1.TabIndex = 6;
            // 
            // Pergunta1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Pergunta1";
            Text = "Pergunta1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnRespostaA;
        private Button btnRespostaB;
        private Button btnRespostaC;
        private Button btnRespostaD;
        private Button btnRespostaE;
        private Panel panel1;
    }
}