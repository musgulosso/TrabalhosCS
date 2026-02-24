using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXFORMS8
{
    public partial class Form1 : Form
    {
        int[] fibo = new int[20];
        Label mostra = new Label();
        public Form1()
        {
            InitializeComponent();
            fibo[0] = 0;
            fibo[1] = 1;
        }
        private void Fibo()
        {
            for (int i = 2; i < 20; i++)
            {
                fibo[i] = fibo[i - 1] + fibo[i - 2];
            }

            // Montar o texto da sequência
            string sequencia = "Série de Fibonacci (20 termos):\n";
            for (int i = 0; i < 20; i++)
            {
                sequencia += fibo[i] + " ";
            }
            mostra.Text += sequencia;
            this.Controls.Add(mostra);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fibo();
        }
    }
}
