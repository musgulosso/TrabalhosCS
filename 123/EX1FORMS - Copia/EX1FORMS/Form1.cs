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
        }

        public void button1_Click(object sender, EventArgs e)
        {
            // Calcula a média corretamente
            decimal media = (Convert.ToDecimal(textBox1.Text)
                           + Convert.ToDecimal(textBox2.Text)
                           + Convert.ToDecimal(textBox3.Text)) / 3;

            // Mostra no Label4
            label4.Text = $"Média: {media}";
        }
        private void label4_Click(object sender, EventArgs e) { }
    }
}
