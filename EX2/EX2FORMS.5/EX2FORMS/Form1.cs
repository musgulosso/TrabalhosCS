using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX2FORMS
{
    public partial class Form1 : Form
    {
        
        int limite = 0;
        decimal[] valor = new decimal[5];
        decimal[] pq = new decimal[5];
        int produto = 1;

        public Form1()
        {
            InitializeComponent();

            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            button3.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try //É COMO SE FOSSE UM BLOCO, MAS SE ELE TER UM ERRO, ELE PARA E VAI PRO CATCH (UM IF ELSE DIFERENTE)
            {
                double res = Convert.ToDouble(textBox2.Text) * Convert.ToDouble(textBox1.Text);
                label4.Text = "Valor a pagar: " + res.ToString("N2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, insira valores válidos nos campos.", "Valor errado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool peso = checkBox1.Checked; //ELE PEGA O VALOR QUE ESTA NO CHECKED (NORMALMENTE É FALSO, SO VIRA TRUE QUANDO A CAIXA ESTA MARCADA)
            
            if (peso == true)
            {
                label1.Text = "Peso:";
                textBox2.Clear(); //SE TIVER ALGUMA COISA JA DIGITADA NA QUANTIDADE ELE VAI APAGAR 
                textBox2.Focus();
            }
            else
            {
                label1.Text = "Quantidade:";
                textBox2.Clear();
                textBox2.Focus();
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            bool carro = checkBox2.Checked;

            if (carro == true)
            {
                label5.Visible = true;
                label6.Visible = true;
                label7.Visible = true;
                label8.Visible = true;
                label9.Visible = true;
                label10.Visible = true;
                button3.Visible = true;

                label6.Text = produto + "º         R$" + valor[limite].ToString("N2") + "          " + pq[limite].ToString("N2");

            }
            else
            {
                label5.Visible = false;
                label6.Visible = false;
                label7.Visible = false;
                label8.Visible = false;
                label9.Visible = false;
                label10.Visible = false;
                button3.Visible = false;
            }

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label4.Text = "Valor a pagar: ";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.Focus();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
//EU ME TORNEI A MORTE, O DESTRUIDOR DE MUNDOS