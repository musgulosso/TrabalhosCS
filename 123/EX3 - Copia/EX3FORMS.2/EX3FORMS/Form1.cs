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

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double me = Convert.ToDouble(textBox1.Text);
                double b = Convert.ToDouble(textBox2.Text);
                double c = Convert.ToDouble(textBox3.Text);

                if (me > b)
                {
                     b = me;
                }
                if (me > c)
                {
                    c = me;
                }

                MessageBox.Show("O menor é: " + me);
                Recomeçar();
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
