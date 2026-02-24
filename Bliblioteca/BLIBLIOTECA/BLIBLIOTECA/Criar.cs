using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLIBLIOTECA
{
    public partial class txtSenha : Form
    {
        public txtSenha()
        {
            InitializeComponent();
            this.FormClosed += Form2_FormClosed;
        }
        private void Criar()
        {
            Dados.Nome = txtNome.Text;
            Dados.Senha = textBox2.Text;
            
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            Criar();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void txtNome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Criar();
            }
        }
    }
}
