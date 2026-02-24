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

namespace TESTE_LOGIN
{
    public partial class Form1 : Form
    {
        MySqlConnection conn;
        string data_source = "Server = 127.0.0.1; Database = contas; Uid = root; Pwd = S1o7c4r$a5t0e!s41!";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new MySqlConnection(data_source);

                string usuario = $"'%{txtUsuario.Text}%'";
                string senha = $"'%{txtSenha.Text}%'";

                string sql = $"SELECT * FROM usuario WHERE usuario LIKE {usuario} AND senha LIKE {senha};";

                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                MessageBox.Show("lOGIN FEITO");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
