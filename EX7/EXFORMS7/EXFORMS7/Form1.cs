using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXFORMS7
{
    public partial class Form1 : Form
    {
        double[] numeros = new double [20];
        int coluna = 0;
        int linha = 0;
        int contador = 0;

        Color fundo = Color.Green;
        Label menor = new Label();

        public Form1()
        {
            InitializeComponent();

            menor.AutoSize = true;
            
        }

        private void Cor()
        {
            fundo = BackColor;
        }
        
        private void Menor()
        {
            try
            {
                if (contador < 20)
                {
                    numeros[contador] = Convert.ToDouble(textBox1.Text);
                    textBox1.Clear();
                    textBox1.Focus();

                    menor.Text= Convert.ToString(numeros.Take(contador + 1).Min()) + fundo;
                }
                if (coluna == 5)
                {
                    coluna = 0;
                    linha++;
                    if (linha == 4)
                    {
                        linha = 0;
                    }
                }
                tableLayoutPanel1.Controls.Add(menor, linha, coluna);
                coluna++;
                contador++;
            }
            catch (FormatException) //erro só para pegar erro ao convertir
            {
                MessageBox.Show("Número invalido!!", "Erro em converte", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Recomecar();
            }
        }

        private void Recomecar()
        {
            int contador = 0;
            menor.Text = "";
            for (int i = 0; i == numeros.Length; i++)
            {
                numeros[i] = 0;
            }
            while (coluna == 0 && linha == 0)
            {
                tableLayoutPanel1.Controls.Add(menor,coluna,linha);
                coluna--;
                linha--;
            }
            textBox1.Text = "Digite aqui!";
            //int coluna = 0;
            //int linha = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            {
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    errorProvider1.SetError(textBox1, "Coloque um número.");
                }
            }
            {
                toolTip1.SetToolTip(textBox1, "Escreva 20 números");
            }
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)    {   }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Escape))
            {
                if (contador == 21)
                {
                    MessageBox.Show("Excedeu o limite de números", "Limite", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Recomecar();
                }
                e.Handled = true;
                Menor();
            }
        }
    }
}
