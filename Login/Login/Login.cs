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
    public partial class Login : Form
    {
        string usuario;
        string senha;
        string repetir;



        public Login(string Usuario, string Senha, string Repetir)
        {
            InitializeComponent();

            usuario = Usuario;
            senha = Senha;
            repetir = Repetir;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form FormCadastro = new FormCadastro();
            FormCadastro.Show();
            this.Hide();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string txtusuario = txtUsuario.Text;
            string txtsenha = txtSenha.Text;
            string repetirSenha = txtRepetirSenha.Text;



            if (usuario != txtusuario && senha != txtsenha)
            {
                MessageBox.Show("Dados incorretos" + MessageBoxButtons.OK);
            }

            else if (usuario != txtusuario && senha == txtsenha)
            {
                MessageBox.Show("Dados incorretos" + MessageBoxButtons.OK);
            }

            else if (usuario == txtusuario && senha != txtsenha)
            {
                MessageBox.Show("Dados incorretos" + MessageBoxButtons.OK);
            }

            else
            {
                MessageBox.Show("Acesso Permitido" + MessageBoxButtons.OK);

                Form Saudacao = new Saudacao(txtusuario);
                Saudacao.Show();
                this.Hide();

            }

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRepetirSenha_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
