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
    public partial class Criar : Form
    {
        string[] sub = { "Infantil", "Juvenil", "Junior", "Profissional" };
        string div;

        string senha;
        string usuario;
        string categoria;
        public Criar()
        {
            InitializeComponent();

            txtUsuario.Focus();
            this.FormClosed += Form2_FormClosed;
        }
        //METODOS
        private void Sub()
        {
            string[] sub = { "Infantil", "Juvenil", "Junior", "Profissional" };
            try
            {
                int idade = Convert.ToInt32(txtIdade.Text);

                if (idade >= 5 && idade <= 10)
                {
                    label4.Text = "Sua categoria é " + sub[0];
                    div = sub[0];
                }
                else if (idade >= 11 && idade <= 15)
                {
                    label4.Text = "Sua categoria é " + sub[1];
                    div = sub[1];
                }
                else if (idade >= 16 && idade <= 20)
                {
                    label4.Text = "Sua categoria é " + sub[2];
                    div = sub[2];
                }
                else if (idade > 20)
                {
                    label4.Text = "Sua categoria é " + sub[3];
                    div = sub[3];
                }
                else
                {
                    label2.Text = "Idade fora do intervalo válido!";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Valor errado ao inserir", "Erro Idade", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIdade.Clear();
                txtIdade.Focus();
            }
        }
        private void Voltar()
        {
            senha = txtSenha.Text;
            usuario = txtUsuario.Text;
            categoria = div;
            Login form1 = new Login();

            //Crio o negocio para armazenar os valores, ai se ve o from1
            form1.Senha = senha;
            form1.Usuario = usuario;
            form1.Categoria = categoria;
            form1.Show();
            this.Hide(); //tive que esconder, pq ele fechava tudo em vez do form2
        }

        //OBJETOS
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btb1_Click(object sender, EventArgs e)
        {
            Sub();
            Voltar();
        }

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
            }
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtIdade.Focus();
            }
        }
        private void txtIdade_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Sub();
                btb1.Focus();
            }
        }
        private void txtSenha_TextChanged(object sender, EventArgs e)   {   }
        private void txtIdade_TextChanged(object sender, EventArgs e)   {   }
        private void Criar_Load(object sender, EventArgs e) {   }

    }
}
