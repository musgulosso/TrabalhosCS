using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX3FORMS
{
    public partial class Form1 : Form
    {
        decimal[] nums = new decimal[3];
        int contador = 0;

        Label menor = new Label(); //lavel para colocar na tabela
        Label numero = new Label();
        Timer timer = new Timer(); // um temporizador

        public Form1()
        {
            InitializeComponent();

            timer.Interval = 5000; //isso coloca que o intervalo (o tempo que ele vai ter que esperar sentado), vai demorar 5 segundos, colocamos 5000 por estar em milesegundos
            timer.Tick += Timer_Tick;

            textBox1.TextChanged += TextBox1_TextChanged;

            menor.Text = "Menor atual: nenhum";
            numero.Text = "Números já inseridos: nenhum ";
            menor.AutoSize = true; //fiz isso pq assim isso mostra as mensagens por completo na tabela, antes estava cortando
            numero.AutoSize = true;

            tableLayoutPanel1.Controls.Add(menor, 0, 0); //nessa linha, eu adiciono a label e insiro as posições dela.
            tableLayoutPanel1.Controls.Add(numero, 0, 1);
        }
        private void TextBox1_TextChanged(object sender, EventArgs e) //função para quando o usuario digira e para, acionando o tempo e parando ele quando o  usuario volta a digitar
        {
                timer.Stop();
                timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e) //essa função é ativada quando o tempo acaba
        {
            timer.Stop(); //o tempo para mas o codigo continua
            Menorzinho();
        }
        private void Menorzinho() // função para o calculo e erro, melhor fazer separado de algum objeto, pq assim facilita a minpulação de tudo
        {
            try
            {
                if (contador < 3) 
                {
                    nums[contador] = Convert.ToDecimal(textBox1.Text);
                    textBox1.Clear();
                    textBox1.Focus();

                    decimal MA = nums.Take(contador + 1).Min();

                    menor.Text = "Menor atual: " + MA;
                    numero.Text = "Números já inseridos: " + string.Join(", ", nums.Take(contador + 1));

                    tableLayoutPanel1.Controls.Add(menor, 0, 0);
                    tableLayoutPanel1.Controls.Add(numero, 0, 1);

                    if (contador == nums.Length)
                    {
                        MessageBox.Show($"Só pode inserir 3 números, seu menor foi {MA}");
                        Recomecar();
                    }
                    contador++;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro, digite um número valido");
                Recomecar();
            }
        }

        private void Recomecar() //função para reset de tudo
        {
            nums[0] = 0;
            nums[1] = 0;
            nums[2] = 0;
            contador = 0;

            menor.Text = "Menor atual: nenhum";
            numero.Text = "Números já inseridos: ";

            tableLayoutPanel1.Controls.Add(menor, 0, 0);
            tableLayoutPanel1.Controls.Add(numero, 0, 1);

            textBox1.Clear();
            textBox1.Focus();
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Menorzinho();
                if (contador == 3)
                {
                    button1.Visible = true;
                }
            }
        }
        private void button1_Click_1(object sender, EventArgs e) //botão recomeçar
        {
            Recomecar();
            button1.Visible = false;
            timer.Stop(); //para o contador para nao dar erro
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) {   }
        private void button1_Click(object sender, EventArgs e) { }
    }
}
