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

namespace EXFORMS7._2
{
    public partial class Form1 : Form
    {
        double[] num = new double[20];
        double menor = 0;

        int contador = 0;
        int procent = 20;
        int linha = 0;
        int coluna = 0;

        public Form1()
        {
            InitializeComponent();
            proge.Text = $"Faltam {procent} números!";
            visu.Text = "Nenhum número adicionado";

            progressBar1.Maximum = 20; //defino o valor maximo da barra de progresso
            progressBar1.Minimum = 0;
            progressBar1.Value = 0;

            label2.Visible = false;
            tableLayoutPanel1.Visible = false;
            toolTip1.SetToolTip(textBox1, "Coloque um número"); //aqui mostra um indicativo quando o usuario coloca o mouse sobre a textbox
        }
        private void Menor()
        {
            try
            {
                num[contador] = Convert.ToDouble(textBox1.Text);
                if (contador < 20)
                {
                    menor = num.Take(contador + 1).Min();

                    //aqui é o processo para que o usuario saiba quanto falta
                    procent -= 1;
                    progressBar1.Value += 1;

                    visu.Text = $"O Menor número até agora {menor}";
                    proge.Text = $"Faltam {procent} números!";

                    textBox1.Clear();
                    textBox1.Focus();

                    Tabela();
                    contador++;
                }
                if (contador == 20)
                {
                    textBox1.Clear();
                    textBox1.Focus();
                    textBox1.Text = "Você adiciou os 20 números";
                    proge.Text = "";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Coloque um número!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
                textBox1.Focus();
            }
        }
        private void Tabela()
        {   //para que eu fique colocando varios textos e sem ficar com varias label no meu form, eu fico recriando uma label e colocando os valor nela
            Label adicionados = new Label();
            adicionados.AutoSize = true;
            adicionados.Text = Convert.ToString(num[contador]);
            if (coluna == 2) //aqui serve para que eu o padrao nao saia da tabela, assim ele fica "certo"
            {
                coluna = 0;
                linha++;
            }
            tableLayoutPanel1.Controls.Add(adicionados, coluna, linha);
            coluna++;
        }
        private void limparTabela()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Label nada = new Label();
                    nada.Text = "";
                    tableLayoutPanel1.Controls.Add(nada, i, j);
                    tableLayoutPanel1.Controls.Clear();
                    tableLayoutPanel1.Refresh();
                }
            }
        }
        private void Recomecar()
        {
            limparTabela();
            progressBar1.Value = 0;
            procent = 20;
            proge.Text = $"Faltam {procent} números!";
            visu.Text = "Nenhum número adicionado";

        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) //aqui serve quando o usuario aperta o enter
            {
                Menor();

                if (contador > 0) // isso aqui serve para que a tabele funcione se o usuario estiver com ela ativada já e não ter adicionado nenhum número
                {
                    if (checkBox1.Checked == true)
                    {
                        label2.Visible = false;
                        tableLayoutPanel1.Visible = true;
                    }
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {   //aqui serve para a tabela funcionar
            bool check = checkBox1.Checked; //normalmente esse valor é falso, ele é aquela caixinha que você ativa 
            if (check == true)
            {
                textBox1.Focus(); //quando você clica no checked ele sai da textbox, então eu redireciono
                if (contador == 0)
                {
                    label2.Visible = true; //isso mostra quando nenhum número for adicionado
                }
                else if (contador > 0)
                {
                    label2.Visible = false;
                    tableLayoutPanel1.Visible = true;
                }

            }
            else
            {
                label2.Visible = false;
                tableLayoutPanel1.Visible = false;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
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
                !textBox1.Text.Contains(",") && !textBox1.Text.Contains("."))
            {
                return;
            }

            // Permite sinal de negativo apenas no início
            if (e.KeyChar == '-' && textBox1.SelectionStart == 0 && !textBox1.Text.Contains("-"))
            {
                return;
            }

            if (contador == 20)
            {
                e.Handled = true;
            }
            // Bloqueia tudo o que não passou nos testes acima
            e.Handled = true;
        }
        private void sair_Click(object sender, EventArgs e)
        {
            this.Close(); //fecha o form atual, que seria o 1
        }
        private void button1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Recomecar();
        }
    }
}
//Eu me tornei a morte, o destruidor de mundos!