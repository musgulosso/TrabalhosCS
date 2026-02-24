using EX1FORMS;
using EX2._2;
using EX3FORMS._4;
using EX4;
using EX5;
using EXFORMS6;
using EXFORMS7._2;
using EXFORMS8._2;
using EXFORMS9;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TESTE_LC._1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BLIBLIOTECA
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            label2.Text = Dados.Logado;

            this.FormClosed += Form2_FormClosed;
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // Botões
        private void btnEx01_Click(object sender, EventArgs e)
        {
            EX1FORMS.Form1 EX1 = new EX1FORMS.Form1();
            EX1.Show();
        }

        private void btnEx02_Click(object sender, EventArgs e)
        {
            EX2._2.Form1 ex2 = new EX2._2.Form1();
            ex2.Show();
        }

        private void btnEx03_Click(object sender, EventArgs e)
        {
            EX3FORMS._4.Form1 ex3 = new EX3FORMS._4.Form1();
            ex3.Show();
        }

        private void btnEx04_Click(object sender, EventArgs e)
        {
            EX4.Form1 ex4 = new EX4.Form1();
            ex4.Show();
        }

        private void btnEx05_Click(object sender, EventArgs e)
        {
            EX5.Form1 ex5 = new EX5.Form1();
            ex5.Show();
        }

        private void btnEx06_Click(object sender, EventArgs e)
        {
            EXFORMS6.Form1 ex6 = new EXFORMS6.Form1();
            ex6.Show();
        }

        private void btnEx07_Click(object sender, EventArgs e)
        {
            EXFORMS7._2.Form1 ex7 = new EXFORMS7._2.Form1();
            ex7.Show();
        }

        private void btnEx08_Click(object sender, EventArgs e)
        {
            EXFORMS8._2.Form1 ex8 = new EXFORMS8._2.Form1();
            ex8.Show();
        }

        private void btnEx09_Click(object sender, EventArgs e)
        {
            EXFORMS9.Form1 ex9 = new EXFORMS9.Form1();
            ex9.Show();
        }

        private void btnEx10_Click(object sender, EventArgs e)
        {
            TESTE_LC._1.Login ex10 = new TESTE_LC._1.Login();
            ex10.Show();
        }

        // ToolStrip
        private void ex1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EX1FORMS.Form1 EX1 = new EX1FORMS.Form1();
            EX1.Show();
        }

        private void ex2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EX2._2.Form1 ex2 = new EX2._2.Form1();
            ex2.Show();
        }

        private void ex3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EX3FORMS._4.Form1 ex3 = new EX3FORMS._4.Form1();
            ex3.Show();
        }

        private void ex4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EX4.Form1 ex4 = new EX4.Form1();
            ex4.Show();
        }

        private void ex5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EX5.Form1 ex5 = new EX5.Form1();
            ex5.Show();
        }

        private void ex6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EXFORMS6.Form1 ex6 = new EXFORMS6.Form1();
            ex6.Show();
        }

        private void ex7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EXFORMS7._2.Form1 ex7 = new EXFORMS7._2.Form1();
            ex7.Show();
        }

        private void ex8ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EXFORMS8._2.Form1 ex8 = new EXFORMS8._2.Form1();
            ex8.Show();
        }

        private void ex9ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EXFORMS9.Form1 ex9 = new EXFORMS9.Form1();
            ex9.Show();
        }

        private void ex10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TESTE_LC._1.Login ex10 = new TESTE_LC._1.Login();
            ex10.Show();
        }
    }
}
