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
        int[] numeros = new int [20];
        int coluna = 0;
        int linha = 0;
        int contador = 0;
        int menor = 0;

        Color fundo = Color.Green;

        public Form1()
        {
            InitializeComponent();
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
                    numeros[contador] = Convert.ToInt32(textBox1.Text);
                    textBox1.Clear();
                    textBox1.Focus();

                    menor = numeros.Take(contador + 1).Min();
                }
                if (coluna < 5)
                {
                    coluna = 0;
                    linha++;
                    if (linha < 4)
                    {
                        linha = 0;
                    }
                }
                tableLayoutPanel1.Controls.Add(numeros, linha, coluna);
            }
            catch (FormatException) //erro só para pegar erro ao convertir
            {

            }
        }

        private void Recomecar()
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {
            
        }
    }
}
