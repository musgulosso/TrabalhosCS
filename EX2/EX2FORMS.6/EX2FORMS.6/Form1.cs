using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX2FORMS._6
{
    public partial class Form1 : Form
    {
        decimal resultado = 0;
        int contador = 1;

        Label valor = new Label();
        Label produto = new Label();
        public Form1()
        {
            InitializeComponent();

            produto.Text = "Produto" + contador;
            valor.Text = "Valor" + resultado;
            produto.AutoSize = true;
            valor.AutoSize = true;
        }
        private void Resultado()
        {
            try
            {
                resultado = Convert.ToDecimal(textBox1.Text) * Convert.ToDecimal(textBox2.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Valores incorretos!");
                Recomecar();
            }
        }
        private void Recomecar()
        {
            textBox1.Clear();
            textBox1.Focus();
            textBox2.Clear();

            Reiniciar.Visible = false;
            tableLayoutPanel1.Visible = false;
            Adicionar.Visible = false;

            label4.Text = "Quantidade:";
        }

        private void Carrinho()
        {
            Resultado();
            if (contador <5)
            {

            }
        }

        private void Adicionar_Click(object sender, EventArgs e)
        {
            contador++;
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool carrinho = checkBox1.Checked;

            if (carrinho == true)
            {
                tableLayoutPanel1.Visible = true;
                Adicionar.Visible = true;

                tableLayoutPanel1.Controls.Add(produto, 0, 0);
                tableLayoutPanel1.Controls.Add(valor, 1, 0);
            }
            else
            {
                tableLayoutPanel1.Visible = false;
                Adicionar.Visible = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            bool peso = checkBox2.Checked;

            if (peso == true)
            {
                label4.Text = "Peso:";
            }
            else
            {
                label4.Text = "Quantidade:";
            }
        }
    }
}
