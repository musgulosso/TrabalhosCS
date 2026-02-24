using Microsoft.SqlServer.Server;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TESTE_LC
{
    public partial class Criar : Form
    {
        MySqlConnection conx;
        string data_source = "Server = 127.0.0.1; Database = contas; Uid = root; Pwd = S1o7c4r$a5t0e!s41!";

        string[] sub = { "Infantil", "Juvenil", "Junior", "Profissional" };
        string div;
        public Criar()
        {
            InitializeComponent();
            this.FormClosed += Form2_FormClosed;
        }
        private void Sub()
        {
            string[] sub = { "Infantil", "Juvenil", "Junior", "Profissional" };
            try
            {
                int idade = Convert.ToInt32(txtIdade.Text);

                if (idade >= 5 && idade <= 10)
                {
                    label2.Text = "Sua categoria é " + sub[0];
                    div = sub[0];
                }
                else if (idade >= 11 && idade <= 15)
                {
                    label2.Text = "Sua categoria é " + sub[1];
                    div = sub[1];
                }
                else if (idade >= 16 && idade <= 20)
                {
                    label2.Text = "Sua categoria é " + sub[2];
                    div = sub[2];
                }
                else if (idade > 20)
                {
                    label2.Text = "Sua categoria é " + sub[3];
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
        private void Perfil()
        {
            try
            {
                conx = new MySqlConnection(data_source);
                conx.Open();

                string sql = "INSERT INTO USUARIO (USUARIO,SENHA,SUB) VALUES (@USUARIO,@SENHA,@SUB)";
                MySqlCommand cmd = new MySqlCommand(sql, conx);

                cmd.Parameters.AddWithValue("@USUARIO", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@SENHA", txtSenha.Text);
                cmd.Parameters.AddWithValue("@SUB", div);

                cmd.ExecuteReader();

                MessageBox.Show("Perfil, criado.");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conx.Close();
            }

        }
        private void Voltar()
        {
            Login form1 = new Login();
            form1.Show();
            this.Close();
        }
        private void Form2_Load(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            Sub();
            Perfil();
            Voltar();
        }
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
//Eu me tornei a morte, o destruidor de mundos!