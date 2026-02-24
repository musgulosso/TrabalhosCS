using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TESTE_LC
{
    public partial class Login : Form
    {
        MySqlConnection conx;
        string data_source = "Server = 127.0.0.1; Database = contas; Uid = root; Pwd = S1o7c4r$a5t0e!s41!";
        Button criar = new Button();
        public Login()
        {
            InitializeComponent();

            criar.Text = "Criar Perfil";
            criar.AutoSize = true;
            criar.Location = new System.Drawing.Point(218, 165);
            criar.Size = new System.Drawing.Size(121, 32);
            criar.Visible = false;
            criar.Click += Criar;
            this.Controls.Add(criar);

            this.FormClosed += Form1_FormClosed;
        }

        private void Logar()
        {
            try
            {
                conx = new MySqlConnection(data_source);
                conx.Open();
                string usuario = $"'%{txtUsuario.Text}%'";
                string senha = $"'%{txtSenha.Text}%'";
                string sql = $"SELECT * FROM usuario WHERE usuario LIKE {usuario} AND senha LIKE {senha}";
                MySqlCommand cmd = new MySqlCommand(sql, conx);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    MessageBox.Show("Login Feito!");
                }
                else
                {
                    MessageBox.Show("Erro ao logar");
                    button1.Visible = false;
                    criar.Visible = true;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conx.Close();
            }
        }
        private void Conta()
        {
            Criar form2 = new Criar();
            form2.Show();
            this.Hide();
        }
        private void Criar(object sender, EventArgs e)
        {
            Conta();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Logar();
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}
//Eu me tornei a morte, o destruidor de mundos!