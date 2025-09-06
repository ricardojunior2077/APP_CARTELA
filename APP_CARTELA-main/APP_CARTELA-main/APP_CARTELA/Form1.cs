using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_CARTELA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Cartela c;
        private void BtnSortear_Click(object sender, EventArgs e)
        {
            if (RbMegasena.Checked) {
                c = new Cartela(60);
                c.Desenhar(PnCartela, 6, 10);
                c.Sortear((int)QtdAposta.Value);
            }
            if (RbLotomania.Checked)
            {
                c = new Cartela(100);
                c.Desenhar(PnCartela, 10, 10);
                if(QtdAposta.Value != 50) QtdAposta.Value = 50;
                c.Sortear((int)QtdAposta.Value);
            }
            if (RbLotofacil.Checked)
            {
                c = new Cartela(25);
                c.Desenhar(PnCartela, 5, 5);
                if (QtdAposta.Value >= 20) QtdAposta.Value = 15;
                c.Sortear((int)QtdAposta.Value);
            }
            if (RbQuina.Checked)
            {
                c = new Cartela(80);
                c.Desenhar(PnCartela, 8, 10);
                if(QtdAposta.Value > 15) QtdAposta.Value = 15;
                c.Sortear((int)QtdAposta.Value);
            }
        }

        private void RbMegasena_CheckedChanged(object sender, EventArgs e) {
            if (RbMegasena.Checked) {
                QtdAposta.Maximum = 20;
                QtdAposta.Minimum = 6;
                QtdAposta.Value = 6;
            }
        }

        private void Form1_Load(object sender, EventArgs e) {
            RbMegasena_CheckedChanged(sender, e);
        }
        private void RbLotomania_CheckedChanged(object sender, EventArgs e)
        {
            if (RbLotomania.Checked)
            {
                QtdAposta.Maximum = 100;
                QtdAposta.Minimum = 50;
                QtdAposta.Value = 50;
            }
        }
        private void RbLotofacil_CheckedChanged(object sender, EventArgs e)
        {
            if (RbLotofacil.Checked)
            {
                QtdAposta.Maximum = 20;
                QtdAposta.Minimum = 15;
                QtdAposta.Value = 15;
            }
        }

        private void RbQuina_CheckedChanged(object sender, EventArgs e)
        {
            if (RbQuina.Checked)
            {
                QtdAposta.Maximum = 15;
                QtdAposta.Minimum = 3;
                QtdAposta.Value = 3;
            }
        }
    }
}
