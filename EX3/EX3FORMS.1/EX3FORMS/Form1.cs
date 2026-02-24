using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX3FORMS
{
    public partial class Form1 : Form
    {
        decimal[] num = new decimal[3];
        int contador;
        Label menor = new Label();
        Label resto = new Label();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (contador < 3)
                {
                    num[contador] = Convert.ToDecimal(textBox1.Text);
                    textBox1.Clear();
                    textBox1.Focus();

                    menor.Text = "Menor até agora é: " + num.Take(contador + 1).Min();
                    resto.Text = "Números digitados: " + string.Join(",", num.Take(contador + 1));

                    tableLayoutPanel1.Controls.Add(menor, 0, 0);
                    tableLayoutPanel1.Controls.Add(resto, 0, 1);

                    contador++;
                }
            }
            catch
            {
                MessageBox.Show("Os valores na caixa estão errado", "Valor errado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Recomeçar();
            }
        }
        private void Recomeçar()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            button1.Text = "Recomeçar";
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
