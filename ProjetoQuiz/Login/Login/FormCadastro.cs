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
    public partial class FormCadastro : Form
    {

        string usuario;
        string senha;
        string email;
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Form Login = new Login();
            Login.Show();
            this.Hide();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            usuario = txtUsuario.Text;
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            usuario = txtSenha.Text;
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
           email = txtEmail.Text;
        }
    }
}
