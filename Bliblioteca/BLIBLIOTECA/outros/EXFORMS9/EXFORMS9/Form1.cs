using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXFORMS9
{
    public partial class Form1 : Form
    {
        string[,] messes = 
        {
            {"Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho"}, 
            {"Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro"}
        };
        List<int> lista = new List<int>();
        int num = 0;
        int contador = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void Messes()
        {
            try
            {
                num = Convert.ToInt32(textBox1.Text);
                if (num < 1 || num > 12)
                {
                    MessageBox.Show("Coloque um número válido", "Número errado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (lista.Contains(num))
                {
                    MessageBox.Show("Número já inserido", "Valor repetido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (contador < 12)
                {
                    if (num < 7)
                    {
                        Label mostrar = new Label();
                        mostrar.AutoSize = true;
                        mostrar.TextAlign = ContentAlignment.MiddleCenter;
                        mostrar.Dock = DockStyle.Fill; //O dock séria o grudar ou encaixar
                        mostrar.Text = messes[0, num - 1];
                        tableLayoutPanel1.Controls.Add(mostrar, num - 1, 0);
                    }
                    else if (num > 6)
                    {
                        Label mostrar = new Label();
                        mostrar.AutoSize = true;
                        mostrar.TextAlign = ContentAlignment.MiddleCenter;
                        mostrar.Dock = DockStyle.Fill; //O dock séria o grudar ou encaixar
                        mostrar.Text = messes[1, num - 7];
                        tableLayoutPanel1.Controls.Add(mostrar, num - 7, 1);
                    }
                    contador++;
                    lista.Add(num);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Valor incerido está errado", "Erro no convertor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Recomecar();
            }
        }
        private void LimparTabel()
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    Label nada = new Label();
                    nada.Text = "";
                    tableLayoutPanel1.Controls.Add(nada, i, j);
                    tableLayoutPanel1.Controls.Clear();
                    tableLayoutPanel1.Refresh();
                }
            }
        }
        private void Recomecar()
        {
            LimparTabel();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Recomecar();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Messes();
                textBox1.Clear();
                textBox1.Focus();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verifica se a tecla pressionada é um número ou tecla de controle (como Backspace)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permite dígitos de 0 a 9
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Permite vírgula ou ponto como separador decimal, mas apenas um
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                !textBox1.Text.Contains(",") && !textBox1.Text.Contains("."))
            {
                return;
            }

            // Permite sinal de negativo apenas no início
            if (e.KeyChar == '-' && textBox1.SelectionStart == 0 && !textBox1.Text.Contains("-"))
            {
                return;
            }

            if (contador == 20)
            {
                e.Handled = true;
            }
            // Bloqueia tudo o que não passou nos testes acima
            e.Handled = true;
        }
    }
}
//Eu me tornei a morte, o destruidor de mundos!