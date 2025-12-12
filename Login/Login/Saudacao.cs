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
    public partial class Saudacao : Form
    {
        string usuario;
        public Saudacao(string txtusuario)
        {
            InitializeComponent();

            usuario = txtusuario;
        }

        private void Saudacao_Load(object sender, EventArgs e)
        {
            lblnomeUsuario.Text = usuario;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form Pergunta1 = new Pergunta1();
            Pergunta1.Show();
            this.Hide();
        }
    }
}
