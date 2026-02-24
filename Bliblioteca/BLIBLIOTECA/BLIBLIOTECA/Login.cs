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
    public partial class Login : Form
    {
        bool senhaVisivel = false;
        Button criar = new Button();
        public Login()
        {
            InitializeComponent();
            txtNome.Focus();
            //como a senha vai ficar escondida
            txtSenha.PasswordChar = '*';

            txtNome.Focus();
            //criando o botão
            criar.Text = "Criar Perfil";
            criar.Location = new Point(198, 248);
            criar.Size = new Size(117, 33);
            criar.Click += criar_Click;
            criar.Visible = false;
            this.Controls.Add(criar);

            //fazer o X fechar mesmo o programa
            this.FormClosed += Form2_FormClosed;
        }

        private void Login_Load(object sender, EventArgs e) { txtNome.Focus();   }

        private void button1_Click(object sender, EventArgs e)
        {
            senhaVisivel = !senhaVisivel; //inverte o valor dele
            
            if (senhaVisivel)
            {
                // Mostra a senha
                txtSenha.PasswordChar = '\0'; // remove o mascaramento
                button1.Text = "Achou";
            }
            else
            {
                // Volta a esconder
                txtSenha.PasswordChar = '*';
                button1.Text = "Escondido";
            }
        }
        private void Logar()
        {
            if (txtNome.Text == Dados.Nome && txtSenha.Text == Dados.Senha)
            {
                Dados.Logado = Dados.Nome;
                Home home = new Home();
                home.Show();
                this.Hide();
            }
            else if (txtNome.Text == Dados.Dono && txtSenha.Text == Dados.Rei)
            {
                Dados.Logado = Dados.Dono;
                Home home = new Home();
                home.Show();
                this.Hide();
            }
            else
            {
                btnLogar.Visible = false;
                criar.Visible = true;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Qual é a sua duvida? \r Digite o nome de Usuario criado \r Se tiver com problema em colocar a senha, desative o inibidor");
        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            Logar();
        }
        private void criar_Click(Object sender, EventArgs e)
        {
            txtSenha criar = new txtSenha();
            criar.Show();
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
                txtSenha.Focus();
            }
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Logar();
            }
        }
    }
}
