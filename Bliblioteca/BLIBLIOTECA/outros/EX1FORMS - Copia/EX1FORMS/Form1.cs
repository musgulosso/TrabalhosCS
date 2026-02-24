using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX1FORMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox1.Focus();
        }

        private void Med()
        {
            decimal media = (Convert.ToDecimal(textBox1.Text)
               + Convert.ToDecimal(textBox2.Text)
               + Convert.ToDecimal(textBox3.Text)) / 3;

            // Mostra no Label4
            label4.Text = $"Média: {media}";
        }
        public void button1_Click(object sender, EventArgs e)
        {
            Med();

        }
        private void label4_Click(object sender, EventArgs e) { }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { 
                textBox3.Focus(); }
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Med();
            }
        }
    }
}
