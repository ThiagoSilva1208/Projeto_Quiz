namespace Login
{
    partial class FormCadastro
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
            btnEntrar = new Button();
            txtSenha = new TextBox();
            txtUsuario = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnEntrar.Location = new Point(239, 301);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(123, 35);
            btnEntrar.TabIndex = 9;
            btnEntrar.Text = "Cadastrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(239, 162);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.Size = new Size(200, 23);
            txtSenha.TabIndex = 8;
            txtSenha.TextChanged += txtSenha_TextChanged;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(239, 111);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(200, 23);
            txtUsuario.TabIndex = 7;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(192, 38);
            label1.Name = "label1";
            label1.Size = new Size(226, 37);
            label1.TabIndex = 6;
            label1.Text = "Tela de cadastro";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(72, 162);
            label3.Name = "label3";
            label3.Size = new Size(165, 25);
            label3.TabIndex = 11;
            label3.Text = "Senha do Usuário:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(73, 111);
            label2.Name = "label2";
            label2.Size = new Size(164, 25);
            label2.TabIndex = 10;
            label2.Text = "Nome do Usuário:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(239, 259);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(330, 23);
            txtEmail.TabIndex = 12;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(78, 259);
            label4.Name = "label4";
            label4.Size = new Size(159, 25);
            label4.TabIndex = 13;
            label4.Text = "Email do Usuário:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(239, 208);
            textBox1.Name = "textBox1";
            textBox1.PasswordChar = '*';
            textBox1.Size = new Size(200, 23);
            textBox1.TabIndex = 14;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(73, 208);
            label5.Name = "label5";
            label5.Size = new Size(132, 25);
            label5.TabIndex = 15;
            label5.Text = "Repetir Senha:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnEntrar);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(100, 35);
            panel1.Name = "panel1";
            panel1.Size = new Size(596, 361);
            panel1.TabIndex = 16;
            // 
            // FormCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FormCadastro";
            Text = "FormCadastro";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnEntrar;
        private TextBox txtSenha;
        private TextBox txtUsuario;
        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox txtEmail;
        private Label label4;
        private TextBox textBox1;
        private Label label5;
        private Panel panel1;
    }
}