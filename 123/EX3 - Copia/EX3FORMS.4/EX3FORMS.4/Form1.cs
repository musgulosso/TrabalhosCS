using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX3FORMS._4
{
    public partial class Form1 : Form
    {
        decimal[] numeros = new decimal[3];
        int contador = 0;

        Label menor = new Label();
        Label resto = new Label();
        Timer timer = new Timer();

        public Form1()
        {
            InitializeComponent();

            timer.Interval = 2000;
            timer.Tick += Timer_Tick;

            textBox1.TextChanged += TextBox1_TextChanged;

            menor.Text = "Menor número até agora: Nenhum";
            resto.Text = "Números digitados: Nenhum";

            tableLayoutPanel1.Controls.Add(menor, 0, 0);
            tableLayoutPanel1.Controls.Add(resto, 0, 1);
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            timer.Stop();
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();
            Menorzinho();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

            }
        }

        private void Menorzinho()
        {
            if (decimal.TryParse(textBox1.Text, out decimal valorLido))
            {
                if (contador < numeros.Length)
                {
                    numeros[contador] = valorLido;
                    textBox1.Clear();
                    textBox1.Focus();

                    decimal menorAtual = numeros.Take(contador + 1).Min();

                    menor.Text = "Menor número até agora: " + menorAtual;
                    resto.Text = "Números digitados: " + string.Join(", ", numeros.Take(contador + 1));

                    contador++;

                    if (contador == numeros.Length)
                    {
                        MessageBox.Show("Você inseriu os 3 números. O menor é: " + menorAtual + ". Recomeçando.");
                        Recomecar();
                    }
                }
            }
            else
            {
                MessageBox.Show("Digite um número válido");
                Recomecar();
            }
        }

        private void Recomecar() //Função para resetar tudo
        {
            numeros[0] = 0;
            numeros[1] = 0;
            numeros[2] = 0;

            contador = 0;

            menor.Text = "Menor número até agora: Nenhum";
            resto.Text = "Números digitados: Nenhum";

            textBox1.Clear();
            textBox1.Focus();

            Reiniciar.Visible = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void timer1_Tick(object sender, EventArgs e) { }
    }
}