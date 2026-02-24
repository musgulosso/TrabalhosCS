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
        int produto = 1;
        double valor = 0;
        double pq = 0;

        public Form1()
        {
            InitializeComponent();

            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            button3.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try //É COMO SE FOSSE UM BLOCO, MAS SE ELE TER UM ERRO, ELE PARA E VAI PRO CATCH (UM IF ELSE DIFERENTE)
            { double res = Convert.ToDouble(textBox2.Text) * Convert.ToDouble(textBox1.Text); 
              label4.Text = "Valor a pagar: " + res.ToString("00.00");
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

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label4.Text = "Valor a pagar: ";
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }






        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
//EU ME TORNEI A MORTE, O DESTRUIDOR DE MUNDOS