using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TESTE_LC._1
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            label2.Text = Dados.Nome;
            label4.Text = Dados.Sub;
            this.FormClosed += Form1_FormClosed;
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
//Eu me tornei a morte, o destruidor de mundos!