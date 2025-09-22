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
    public partial class DadoViciado : Form
    {
        Random valorAleatorio = new Random();

        int[] dadoViciado = { 1, 2, 3, 4, 5, 6, 6, 6 };

       
        int rodadasRestantes = 3;
        int pontosPlayer1 = 0;
        int pontosPlayer2 = 0;


        public DadoViciado()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            rodadasRestantes -= 1;

            if(textBox1.Text != null && textBox2.Text != null)
            {
                label6.Text = rodadasRestantes.ToString();

                int player1 = int.Parse(textBox1.Text);
                int player2 = int.Parse(textBox2.Text);

                int valor = dadoViciado[valorAleatorio.Next(dadoViciado.Length)];
                label8.Text = valor.ToString();

                if (player1 == valor)
                {
                    pontosPlayer1++;
                }
                label3.Text = pontosPlayer1.ToString();

                if (player2 == valor)
                {
                    pontosPlayer2++;
                }
                label4.Text = pontosPlayer2.ToString();

                if (player1 != valor && player2 != valor)
                {
                    label9.Text = "Ninguém Acertou!";
                    label9.Visible = true;
                }

                if (rodadasRestantes == 0)
                {
                    if (pontosPlayer1 > pontosPlayer2)
                    {
                        MessageBox.Show("Player 1 Ganhou", "Fim de Jogo", MessageBoxButtons.OK);
                        Close();
                    }
                    else if (pontosPlayer2 > pontosPlayer1)
                    {
                        MessageBox.Show("Player 2 Ganhou", "Fim de Jogo", MessageBoxButtons.OK);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Empatou", "Fim de Jogo", MessageBoxButtons.OK);
                        Close();
                    }
                }
            }
        }
    }
}
