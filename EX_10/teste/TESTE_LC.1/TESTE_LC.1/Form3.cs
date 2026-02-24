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
        public string Sub { get; set; }
        public string Nome { get; set; }
        public Home()
        {
            InitializeComponent();

            label2.Text = Nome;
            label4.Text = Sub;
            this.FormClosed += Form1_FormClosed;
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
