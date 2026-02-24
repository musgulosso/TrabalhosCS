using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXFORMS8._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Fibo()
        {
            int[] fibo = new int[20];
            fibo[0] = 0;
            fibo[1] = 1;

            Label mostrar = new Label();
            mostrar.Location = new Point(272, 259);
            mostrar.AutoSize = true;


            for (int i = 2; i < 20; i++)
            {
                fibo[i] = fibo[i - 1] + fibo[i - 2];
            }

            string sequencia = "Sequencia de Fibonacci: \n";
            //for (int i = 0; i < 20; i++)
            //{
            //    sequencia += fibo[i] + ", ";
            //}
            mostrar.Text += sequencia;
            this.Controls.Add(mostrar);
        }
        private void 
        private void button1_Click(object sender, EventArgs e)
        {
            Fibo();
        }
        private void Form1_Load(object sender, EventArgs e)     {    }
    }
}
