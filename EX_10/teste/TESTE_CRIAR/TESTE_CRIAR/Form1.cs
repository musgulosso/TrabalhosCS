using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TESTE_CRIAR
{
    public partial class Form1 : Form
    {
        MySqlConnection conx;
        string div;
        public Form1()
        {
            InitializeComponent();
        }
        private void Sub()
        {
            string[] sub = { "Infantil", "Juvenil", "Junior", "Profissional" };
            try
            {
                int idade = Convert.ToInt32(txtSUb.Text);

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
                txtSUb.Clear();
                txtSUb.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)  { }

        private void Criar_Click(object sender, EventArgs e)
        {
            try
            {
                string data_source = "Server = 127.0.0.1; Database = contas; Uid = root; Pwd = S1o7c4r$a5t0e!s41!";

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

        private void button1_Click_1(object sender, EventArgs e)
        {
            Sub();
        }
    }
}
