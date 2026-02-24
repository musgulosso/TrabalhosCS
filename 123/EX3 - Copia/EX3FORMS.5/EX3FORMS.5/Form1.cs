using System;
using System.Linq;
using System.Windows.Forms;

namespace EX3FORMS._5
{
    public partial class Form1 : Form
    {
        // Campos de estado
        decimal[] nums = new decimal[3];
        int contador = 0;
        decimal MA;

        // CRIAMOS OS OBJETOS DE LABEL E BOTÃO AQUI
        Label labelMenor = new Label();
        Label labelResto = new Label();
        Button buttonAdicionar = new Button(); // Cria o botão

        // Não precisamos declarar o Timer

        public Form1()
        {
            InitializeComponent();

            // 1. CONFIGURAÇÃO DO BOTÃO
            buttonAdicionar.Text = "Adicionar Número";
            buttonAdicionar.Dock = DockStyle.Fill; // Preenche o espaço
            buttonAdicionar.Click += ButtonAdicionar_Click;

            // 2. CONFIGURAÇÃO INICIAL DAS LABELS
            labelMenor.Text = "Menor número até agora: Nenhum";
            labelResto.Text = "Números já digitados: Nenhum";

            // 3. ADIÇÃO DOS CONTROLES AO TABLELAYOUTPANEL
            // Adiciona as Labels e o Botão nas células (ajuste as colunas/linhas se necessário)
            tableLayoutPanel1.Controls.Add(labelMenor, 0, 0); // Exemplo: Coluna 0, Linha 0
            tableLayoutPanel1.Controls.Add(labelResto, 0, 1); // Exemplo: Coluna 0, Linha 1
            tableLayoutPanel1.Controls.Add(buttonAdicionar, 1, 0); // Exemplo: Coluna 1, Linha 0
        }

        // Método de tratamento de evento para o botão (com nome único)
        private void ButtonAdicionar_Click(object sender, EventArgs e)
        {
            Menorzinho();
        }

        private void Menorzinho()
        {
            // Substituímos o Try/Catch por TryParse para melhor tratamento de erro
            if (decimal.TryParse(textBox1.Text, out decimal valorLido))
            {
                if (contador < nums.Length)
                {
                    nums[contador] = valorLido;

                    textBox1.Clear();
                    textBox1.Focus();

                    contador++;

                    MA = nums.Take(contador).Min();

                    // Usamos os nomes de Label criados (labelMenor, labelResto)
                    labelMenor.Text = "Menor número até agora: " + MA;
                    labelResto.Text = "Números já digitados: " + string.Join(", ", nums.Take(contador));
                }

                if (contador == nums.Length)
                {
                    MessageBox.Show($"Você inseriu 3 números. O menor é: {MA}. Reiniciando.");
                    Limpar();
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Erro!!! Digite um número válido!!");
                    Limpar();
                }
            }
        }

        private void Limpar()
        {
            for (int i = 0; i < nums.Length; i++)
            {
                nums[i] = 0;
            }

            contador = 0;

            // Reseta o texto usando os nomes corretos
            labelMenor.Text = "Menor número até agora: Nenhum";
            labelResto.Text = "Números já digitados: Nenhum";

            textBox1.Clear();
            textBox1.Focus();
        }
    }
}