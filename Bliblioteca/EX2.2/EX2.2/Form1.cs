using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX2._2
{
    public partial class Form1 : Form
    {
        double preco;
        double quant;
        public Form1()
        {
            InitializeComponent();

            textBox1.Focus();
        }

        private void Total()
        {
            try
            {
                preco = Convert.ToDouble(textBox1.Text);
                quant = Convert.ToDouble(textBox2.Text);

                double total = preco * quant;

                label5.Text = "Total: R$ " + total.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro ao Converter", "Valores errados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Total();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Total();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Total();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Focus();
            textBox2.Clear();
            label5.Text = "Total:";
            preco = 0;
            quant = 0;
        }
    }
}
