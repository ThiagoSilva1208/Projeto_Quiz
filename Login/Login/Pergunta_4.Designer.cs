namespace Login
{
    partial class Pergunta_4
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
            btnRespostaE = new Button();
            btnRespostaD = new Button();
            btnRespostaC = new Button();
            btnRespostasB = new Button();
            button1 = new Button();
            label1 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnRespostaE
            // 
            btnRespostaE.BackColor = Color.DarkSalmon;
            btnRespostaE.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaE.ForeColor = SystemColors.Window;
            btnRespostaE.Location = new Point(190, 348);
            btnRespostaE.Name = "btnRespostaE";
            btnRespostaE.Size = new Size(204, 40);
            btnRespostaE.TabIndex = 11;
            btnRespostaE.Text = "E) Nenhum";
            btnRespostaE.UseVisualStyleBackColor = false;
            // 
            // btnRespostaD
            // 
            btnRespostaD.BackColor = Color.DarkSalmon;
            btnRespostaD.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaD.ForeColor = SystemColors.Window;
            btnRespostaD.Location = new Point(190, 283);
            btnRespostaD.Name = "btnRespostaD";
            btnRespostaD.Size = new Size(204, 40);
            btnRespostaD.TabIndex = 10;
            btnRespostaD.Text = "D) Está";
            btnRespostaD.UseVisualStyleBackColor = false;
            // 
            // btnRespostaC
            // 
            btnRespostaC.BackColor = Color.DarkSalmon;
            btnRespostaC.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostaC.ForeColor = SystemColors.Window;
            btnRespostaC.Location = new Point(190, 214);
            btnRespostaC.Name = "btnRespostaC";
            btnRespostaC.Size = new Size(204, 40);
            btnRespostaC.TabIndex = 9;
            btnRespostaC.Text = "C) Verbo";
            btnRespostaC.UseVisualStyleBackColor = false;
            // 
            // btnRespostasB
            // 
            btnRespostasB.BackColor = Color.DarkSalmon;
            btnRespostasB.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRespostasB.ForeColor = SystemColors.Window;
            btnRespostasB.Location = new Point(190, 141);
            btnRespostasB.Name = "btnRespostasB";
            btnRespostasB.Size = new Size(204, 40);
            btnRespostasB.TabIndex = 8;
            btnRespostasB.Text = "B) Respondendo";
            btnRespostasB.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSalmon;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(190, 77);
            button1.Name = "button1";
            button1.Size = new Size(204, 40);
            button1.TabIndex = 7;
            button1.Text = "A) Você";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(24, 19);
            label1.Name = "label1";
            label1.Size = new Size(595, 25);
            label1.TabIndex = 6;
            label1.Text = "4) Dada a oração: Você está respondendo um quiz. Qual é o verbo ?";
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
            panel1.Location = new Point(83, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(622, 416);
            panel1.TabIndex = 12;
            // 
            // Pergunta_4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Pergunta_4";
            Text = "Pergunta_4";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnRespostaE;
        private Button btnRespostaD;
        private Button btnRespostaC;
        private Button btnRespostasB;
        private Button button1;
        private Label label1;
        private Panel panel1;
    }
}