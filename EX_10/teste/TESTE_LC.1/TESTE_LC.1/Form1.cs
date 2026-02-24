using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TESTE_LC._1
{
    public partial class Login : Form
    {
        public string Usuario {  get; set; } //get le o que esta na variavel (digamos assim) e o set permite que eu manipule ela
        public string Senha { get; set; }
        public string Categoria { get; set; }
        Button criar = new Button();
        public Login()
        {
            InitializeComponent();

            txtUsuario.Focus();
            criar.Text = "Criar Perfil";
            criar.AutoSize = true;
            criar.Location = new System.Drawing.Point(205, 160);
            criar.Size = new System.Drawing.Size(119, 36);
            criar.Visible = false;
            criar.Click += Criar;
            this.Controls.Add(criar);

            //serve para quando voltar para esse forms o X funcione
            this.FormClosed += Form1_FormClosed;
        }

        //METODOS
        private void Logar()
        {
            try
            {
                if (Usuario == txtUsuario.Text && Senha == txtSenha.Text)
                {
                    MessageBox.Show("Bem vindo!");
                    Home();
                }
                else
                {
                    MessageBox.Show("Perfil não encontrado", "Não achei", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btb1.Focus();
                    btb1.Visible = false;
                    criar.Visible = true;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Conta()
        {
            Criar form2 = new Criar();
            form2.Show();
            this.Hide();
        }
        private void Home()
        {
            string nome = txtUsuario.Text;
            Home form3 = new Home();
            form3.Sub = Categoria;
            form3.Nome = nome;
            form3.Show();
            this.Hide();
        }

        //OBJETOS
        private void Criar(object sender, EventArgs e)
        {
            Conta();
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void btb1_Click(object sender, EventArgs e)
        {
            Logar();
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
                Logar();
                btb1.Focus();
            }
        }
    }
}
