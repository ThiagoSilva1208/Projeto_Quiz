using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class Pergunta1 : Form
    {
        public Pergunta1()
        {
            InitializeComponent();
        }



        private void btnRespostaA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Resposta Incorreta ! Alternativa correta: B" + MessageBoxButtons.OK);

            int erros = 0;
            int totalErros = 0;
            totalErros = erros++;


            Form pergunta2 = new Pergunta_2();
            pergunta2.Show();
            this.Hide();
        }

        private void btnRespostaB_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Resposta Correta ! Parabéns" + MessageBoxButtons.OK);

            int acertos = 0;
            int totalErros = 0;
            totalErros = acertos + 1;

            Form pergunta2 = new Pergunta_2();
            pergunta2.Show();
            this.Hide();
        }

        private void btnRespostaC_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Resposta Incorreta ! Alternativa Correta: B" + MessageBoxButtons.OK);

            int erros = 0;
            int totalErros = 0;
            totalErros = erros + 1;

            Form pergunta2 = new Pergunta_2();
            pergunta2.Show();
            this.Hide();

        }

        private void btnRespostaD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Resposta Incorreta ! Alternativa Correta: B" + MessageBoxButtons.OK);

            int erros = 0;
            int totalErros = 0;
            totalErros = erros + 1;

            Form pergunta2 = new Pergunta_2();
            pergunta2.Show();
            this.Hide();
        }

        private void btnRespostaE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Resposta Incorreta ! Alternativa Correta: B" + MessageBoxButtons.OK);

            int erros = 0;
            int totalErros = 0;
            totalErros = erros + 1;

            Form pergunta2 = new Pergunta_2();
            pergunta2.Show();
            this.Hide();
        }
    }
}
