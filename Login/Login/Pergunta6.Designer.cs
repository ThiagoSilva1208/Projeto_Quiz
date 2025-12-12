namespace Login
{
    partial class Pergunta6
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
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            panel1 = new Panel();
            button5 = new Button();
            panel2 = new Panel();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button4
            // 
            button4.BackColor = Color.DarkSalmon;
            button4.FlatAppearance.BorderColor = Color.Black;
            button4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button4.ForeColor = Color.Snow;
            button4.Location = new Point(96, 273);
            button4.Name = "button4";
            button4.Size = new Size(204, 40);
            button4.TabIndex = 9;
            button4.Text = "D) Lei da Termodinâmica";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSalmon;
            button3.FlatAppearance.BorderColor = Color.Black;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button3.ForeColor = Color.Snow;
            button3.Location = new Point(96, 204);
            button3.Name = "button3";
            button3.Size = new Size(204, 51);
            button3.TabIndex = 8;
            button3.Text = "C) Movimento Linear e Ângular";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSalmon;
            button2.FlatAppearance.BorderColor = Color.Black;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.Snow;
            button2.Location = new Point(96, 141);
            button2.Name = "button2";
            button2.Size = new Size(204, 40);
            button2.TabIndex = 7;
            button2.Text = "B) Lei de Hess";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSalmon;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatAppearance.BorderSize = 10;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(96, 67);
            button1.Name = "button1";
            button1.Size = new Size(204, 40);
            button1.TabIndex = 6;
            button1.Text = "A) Lei da Relatividade";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(18, 17);
            label1.Name = "label1";
            label1.Size = new Size(416, 25);
            label1.TabIndex = 5;
            label1.Text = "6) Qual lei abaixo faz parte das Leis de Newton";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(340, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(448, 417);
            panel1.TabIndex = 10;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkSalmon;
            button5.FlatAppearance.BorderColor = Color.Black;
            button5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.Snow;
            button5.Location = new Point(96, 330);
            button5.Name = "button5";
            button5.Size = new Size(204, 40);
            button5.TabIndex = 10;
            button5.Text = "E) Lei da Ação e Reação";
            button5.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.Location = new Point(12, 24);
            panel2.Name = "panel2";
            panel2.Size = new Size(313, 231);
            panel2.TabIndex = 40;
            panel2.Visible = false;
            panel2.Paint += panel2_Paint;
            // 
            // label2
            // 
            label2.AutoEllipsis = true;
            label2.AutoSize = true;
            label2.Location = new Point(-343, 110);
            label2.Name = "label2";
            label2.Size = new Size(1067, 15);
            label2.TabIndex = 40;
            label2.Text = "As Leis de Newton são as três leis que possibilitam e constituem a base primária para compreensão dos comportamentos estático e dinâmico dos corpos materiais, em escalas quer celeste quer terrestre.";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // Pergunta6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Pergunta6";
            Text = "Pergunta6";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label1;
        private Panel panel1;
        private Button button5;
        private Panel panel2;
        private Label label2;
    }
}