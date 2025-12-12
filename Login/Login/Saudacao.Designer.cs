namespace Login
{
    partial class Saudacao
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
            label2 = new Label();
            panel1 = new Panel();
            label4 = new Label();
            lblnomeUsuario = new Label();
            label1 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Constantia", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(306, 46);
            label2.Name = "label2";
            label2.Size = new Size(211, 45);
            label2.TabIndex = 1;
            label2.Text = "Bem-vindo";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblnomeUsuario);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(163, 124);
            panel1.Name = "panel1";
            panel1.Size = new Size(580, 126);
            panel1.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(3, 76);
            label4.Name = "label4";
            label4.Size = new Size(573, 20);
            label4.TabIndex = 2;
            label4.Text = "Aqui você vai testar todos os seus conhecimentos, para provar o seu conhecimento !!!\r\n";
            // 
            // lblnomeUsuario
            // 
            lblnomeUsuario.AutoSize = true;
            lblnomeUsuario.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblnomeUsuario.Location = new Point(185, 18);
            lblnomeUsuario.Name = "lblnomeUsuario";
            lblnomeUsuario.Size = new Size(63, 25);
            lblnomeUsuario.TabIndex = 1;
            lblnomeUsuario.Text = "label3";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(15, 18);
            label1.Name = "label1";
            label1.Size = new Size(164, 25);
            label1.TabIndex = 0;
            label1.Text = "Seja bem-vindo:";
            // 
            // button1
            // 
            button1.Location = new Point(330, 286);
            button1.Name = "button1";
            button1.Size = new Size(176, 54);
            button1.TabIndex = 3;
            button1.Text = "Continuar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Saudacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(label2);
            Name = "Saudacao";
            Text = "Saudacao";
            Load += Saudacao_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Panel panel1;
        private Label lblnomeUsuario;
        private Label label1;
        private Label label4;
        private Button button1;
    }
}