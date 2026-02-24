using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ex05
{
    public partial class Form1 : Form
{
    Timer progresso = new Timer();
    public Form1()
    {
        InitializeComponent();
         progressBar1.Minimum = 0;
         progressBar1.Maximum = 100;
         progressBar1.Value = 0;
         
         progresso.Interval = 1000;
         progresso.Tick += progresso_Tick;

    }

    private void progresso_Tick(object sender, EventArgs e)
    {
        Barra();
    }

    private void Barra()
    {
        if (progressBar1.Minimum < progressBar1.Maximum)
        {
            progressBar1.Value += 25;
            if (progressBar1.Value == 100)
            {
                progresso.Stop();
                progressBar1.Visible = false;
                txt1.Visible = true;
            }
        }
        else
        {
            progresso.Stop();
            progressBar1.Visible = false;
            txt1.Visible = true;
        }
    }

    private void Red()
    {
                this.BackgroundImage = Properties.Resources.redBi;
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btn1.BackgroundImage = Properties.Resources.redCalcular;
                btnLimpar.BackgroundImage = Properties.Resources.redLimpar;
                Computer.BackgroundImage = Properties.Resources.redComputer;
                button1.BackgroundImage = Properties.Resources.redExit;
    }
    private void Verde()
    {
                this.BackgroundImage = Properties.Resources.greenBi;
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btn1.BackgroundImage = Properties.Resources.greenCalcular;
                btnLimpar.BackgroundImage = Properties.Resources.greenLimpar__1_;
                Computer.BackgroundImage = Properties.Resources.greenComputer;
                button1.BackgroundImage = Properties.Resources.greenExit;
    }



        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
                double numero = Convert.ToDouble(txt1.Text);
                if (numero > 0)
                {
                    Verde();
                }
                else if (numero < 0)
                {
                    Red();
                }
            }
            catch 
            {
                MessageBox.Show("Adicione números na caixa de texto");
            }

        }

        private void txt1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verifica se a tecla pressionada é um número ou tecla de controle (como Backspace)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permite dígitos de 0 a 9
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Permite vírgula ou ponto como separador decimal, mas apenas um
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                !txt1.Text.Contains(",") && !txt1.Text.Contains("."))
            {
                return;
            }

            // Permite sinal de negativo apenas no início
            if (e.KeyChar == '-' && txt1.SelectionStart == 0 && !txt1.Text.Contains("-"))
            {
                return;
            }

            // Bloqueia tudo o que não passou nos testes acima
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txt1.Clear();
            txt1.Focus();
        }
        private void Iniciar_Click(object sender, EventArgs e)
        {
            Iniciar.Visible = false;
            progressBar1.Visible = true;
            progresso.Start();
        }

        private void Computer_Click(object sender, EventArgs e)     {   }
        private void txt1_TextChanged(object sender, EventArgs e)   {   }
    }
}
