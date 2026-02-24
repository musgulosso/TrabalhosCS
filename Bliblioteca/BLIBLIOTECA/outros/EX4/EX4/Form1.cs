using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX4
{
    public partial class Form1 : Form
    {
        Timer piscar = new Timer();
        public Form1()
        {
            InitializeComponent();
            label2.Visible = false;

            piscar.Interval = 500; // 500ms = meio segundo
            piscar.Tick += PiscarLabel_Tick;

        }
        private void Nasceu()
        {
            int AA = DateTime.Now.Year;
            try
            {
                int AN = Convert.ToInt32(textBox1.Text);
                int idade = AA - AN;
                if (AN == AA)
                {
                    MessageBox.Show("Você ainda não completou 1 ano de vida!", "Bebêzinho de Mamãe", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox1.Clear();
                    textBox1.Focus();
                }
                else if (AN < 1950)
                {
                    MessageBox.Show("Você já é aposentado", "Veio gagá", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox1.Clear();
                    textBox1.Focus();
                }
                else if (AN > 2025)
                {
                    MessageBox.Show("Você existe?!", "Inesistente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Recomecar();
                }
                else
                {
                    textBox1.Visible = false;
                    label2.Visible = true;
                    label2.Text = Convert.ToString(idade);
                    piscar.Start();
                    button2.Focus();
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
            piscar.Stop();
            label2.Visible = false;
            textBox1.Visible = true;
            textBox1.Clear();
            textBox1.Focus();
        }
        private void PiscarLabel_Tick(object sender, EventArgs e)
        {
            if (label2.ForeColor == Color.Red)
            {
                label2.ForeColor = Color.Green;
            }
            else
                label2.ForeColor = Color.Red;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Nasceu();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Recomecar();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Nasceu();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
