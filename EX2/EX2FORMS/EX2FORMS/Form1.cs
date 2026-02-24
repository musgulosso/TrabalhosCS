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
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double res = Convert.ToDouble(textBox2.Text) * Convert.ToDouble(textBox1.Text);
            label4.Text = Convert.ToString("Valor a pagar: " + res);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool peso = checkBox1.Checked;
                if (peso == true)
                {
                    label1.Text = "Peso:";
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
    }
}
