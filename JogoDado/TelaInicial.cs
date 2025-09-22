using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JogoDado
{
    public partial class TelaInicial : Form
    {
        public TelaInicial()
        {
            InitializeComponent();
        }

        private void TelaInicial_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 formNormal = new Form1();
            formNormal.Show(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DadoViciado dadoviciado = new DadoViciado();
            dadoviciado.Show();
        }
    }
}
