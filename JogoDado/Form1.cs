namespace JogoDado
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int rodadasRestantes = 3;
        int pontosPlayer1 = 0;
        int pontosPlayer2 = 0;



        public Form1()
        {
            InitializeComponent();
            
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            rodadasRestantes -= 1;

            if (textBox1 != null && textBox2 != null)
            {

                label3.Text = Convert.ToString(rodadasRestantes);

                label4.Visible = false;


                int Player1 = int.Parse(textBox1.Text);
                
                int Player2 = int.Parse(textBox2.Text);
                

                int valor = rnd.Next(1, 7);

                label9.Text = Convert.ToString(valor);

                if (Player1 == valor)
                {

                    pontosPlayer1 ++;

                }
                label7.Text = Convert.ToString(pontosPlayer1);

                if (Player2 == valor)
                {
                    pontosPlayer2 ++;

                }
                label8.Text = Convert.ToString(pontosPlayer2);

                if (Player1 != valor && Player2 != valor)
                {
                    label4.Text = "Ninguem Acertou!";
                    label4.Visible = true;
                }

                if (rodadasRestantes == 0)
                {
                    if (pontosPlayer1 > pontosPlayer2)
                    {
                        MessageBox.Show("Player 1 Ganhou", "Okay", MessageBoxButtons.OK);
                        Close();
                    }
                    if(pontosPlayer2 > pontosPlayer1)
                    {
                        MessageBox.Show("Player 2 Ganhou", "Okay", MessageBoxButtons.OK);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Empatou", "Okay", MessageBoxButtons.OK);
                        Close();
                    }
                }
            
            }

        }
    }
}
