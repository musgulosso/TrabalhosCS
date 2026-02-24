using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Paulo : Form
    {
        int atual = 0;
        int ano = DateTime.Now.Year;

        Label res = new Label();
        public Paulo()
        {
            InitializeComponent();

            res.Text = "Você ainda não nasceu!";
            res.AutoSize = true;
            textBox1.Focus();
            tableLayoutPanel1.Controls.Add(res, 0, 0);
        }

        private void idade()
        {
            try
            {
                atual = Convert.ToInt32(textBox1.Text) - atual;
                if (atual < 0)
                {
                    atual *= (-1);
                }
                res.Text = "Sua idede é: " + atual;
                tableLayoutPanel1.Controls.Add(res, 0, 0);
            }
            catch (FormatException)
            {
                MessageBox.Show("Formato inválido", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Recomecar();
            }
        }
        private void Recomecar()
        {
            res.Text = "Você ainda não nasceu!";
            atual = 0;

            button1.Visible = false;
            tableLayoutPanel1.Controls.Add(res, 0, 0);
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            
        }
    }
}
