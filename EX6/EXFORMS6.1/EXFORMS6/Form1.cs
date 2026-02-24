using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXFORMS6
{
    public partial class Form1 : Form
    {
        ulong num = 0;
        ulong total = 1;

        Label res = new Label();

        public Form1()
        {
            InitializeComponent();

            res.AutoSize = true;
            textBox1.Focus();
            textBox1.BackColor = Color.Yellow;
        }
        private void Fator()
        {
            try
            {
                if (string.IsNullOrEmpty(textBox1.Text) || num < 0)
                {
                    MessageBox.Show("O número não pode ser abaixo de 0", "Erro de 0", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Recomecar();
                }
                else
                {
                    num = Convert.ToUInt32(textBox1.Text);
                    textBox1.Focus();

                    for (uint i = 1; i <= num; i++)
                    {
                        total *= i;
                    }

                    res.Text = $"O fatorial de {num} é: {total}";
                    tableLayoutPanel1.Controls.Add(res);

                    panel1.Location = new Point(48, 162);
                }
            }
            catch
            {
                MessageBox.Show("Erro ao calcular!", "Número invalido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Recomecar();
            }
        }
        private void Recomecar()
        {
            num = 0;
            total = 0;

            res.Text = "";
            tableLayoutPanel1.Controls.Add(res);

            textBox1.Clear();
            textBox1.Focus();

            panel1.Location = new Point(177, 160);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Fator();
            }
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    Recomecar();
        //}

        private void textBox1_Click(object sender, EventArgs e)
        {
            textBox1.BackColor = Color.Yellow;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close(); //ele fecha o form atual
        }

        private void reiniciarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Recomecar();
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void adasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new Form();
            form.Show();
        }
    }
}
//Agora eu me tornei a morte, o destruidor de mundos!
