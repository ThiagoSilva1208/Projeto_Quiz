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
    public partial class entrada : Form
    {
        public entrada()
        {
            InitializeComponent();
        }

        private void entrada_Load(object sender, EventArgs e)
        {

        }
        int valor = 0;
        private void progressBar1_Click(object sender, EventArgs e)
        {
            
            progressBar1 = valor;
            valor++;
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
            Form Entrada = new entrada();
            Entrada.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
