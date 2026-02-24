using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Mostrar()
        {
            try
            {
                double num = Convert.ToDouble(textBox1.Text);
                if (num == 0)
                {
                    label3.Text = "Seu número é zero";
                    this.BackColor = SystemColors.ActiveCaption;
                    textBox1.Clear();
                    textBox1.Focus();
                }
                else if (num > 0)
                {
                    label3.Text = "Seu número é: POSITIVO";
                    this.BackColor = Color.Green;
                    textBox1.Clear();
                    textBox1.Focus();
                }
                else
                {
                    label3.Text = "Seu número é: NEGATIVO";
                    this.BackColor = Color.Red;
                    textBox1.Clear();
                    textBox1.Focus();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
                Recomecar();
            }
        }
        private void Recomecar()
        {
            this.BackColor = SystemColors.ActiveCaption;
            textBox1.Clear();
            textBox1.Focus();
            label3.Text = "Seu número é:";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Mostrar();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Recomecar();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { Mostrar(); }
        }
    }
}
