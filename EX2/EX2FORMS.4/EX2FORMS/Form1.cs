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
        private int produto = 0;
        private double valor;
        private double pq;

        public Form1()
        {
            InitializeComponent();

            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try //É COMO SE FOSSE UM BLOCO, MAS SE ELE TER UM ERRO, ELE PARA E VAI PRO CATCH (UM IF ELSE DIFERENTE)
            { double res = Convert.ToDouble(textBox2.Text) * Convert.ToDouble(textBox1.Text); 
              label4.Text = "Valor a pagar: " + res.ToString("N2");
            } 
            catch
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
            }
            else
            {
                label1.Text = "Quantidade:";
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Carrinho();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();

            produto++;
            label6.Text = Environment.NewLine + produto + "°";
            label7.Text = Environment.NewLine + "R$" + valor.ToString("N2");
            label8.Text = Environment.NewLine + valor.ToString("N2");

        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label4.Text = "Valor a pagar: ";
            label6.Text = "";
            label7.Text = "";
            label8.Text = "";
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {  if (e.KeyCode == Keys.Enter)
            {
                produto++;
                label6.Text = produto + "°";
                label7.Text = "R$" + valor.ToString("N2");
                label8.Text = valor.ToString("N2");
                textBox1.Clear();
                textBox2.Clear();
            }
        }

        private void Carrinho()
        {
            bool carro = checkBox2.Checked;


            if (carro == true)
            {

                label5.Visible = true;

                label6.Visible = true;
                label6.Text = produto + "°";

                label7.Visible = true;
                label7.Text = "R$" + valor.ToString("N2");

                label8.Visible = true;
                label8.Text = valor.ToString("N2");

            }
            else
            {

                label5.Visible = false;
                label6.Visible = false;
                label7.Visible = false;
                label8.Visible = false;
            }
        }
    }
}
//EU ME TORNEI A MORTE, O DESTRUIDOR DE MUNDOS