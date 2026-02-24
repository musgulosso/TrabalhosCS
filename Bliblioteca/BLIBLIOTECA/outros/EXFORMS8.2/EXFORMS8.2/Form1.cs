using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXFORMS8._2
{
    public partial class Form1 : Form
    {
        int[] fibo = new int[20];
        int contador = 0;

        Label mostrar = new Label();
        Timer crack = new Timer();
        public Form1()
        {
            InitializeComponent();

            fibo[0] = 0;
            fibo[1] = 1;

            crack.Interval = 1000;
            crack.Tick += crack_Tick;

            trackBar1.Maximum = 2000; // máximo 2 segundos
            trackBar1.Minimum = 100;  // mínimo 100ms
            trackBar1.Value = 1000;   // valor padrão (1 segundo)

            // configura a label criada por código
            mostrar.Location = new Point(12, 216);
            mostrar.AutoSize = true;
            mostrar.Font = new Font("Mongolian Baiti", 15);
            this.Controls.Add(mostrar);

            velocidade.Text = "Velocidade atual: " + trackBar1.Value + "ms";
        }

        private void Fibo()
        {
            for (int i = 2; i < 20; i++)
            {
                fibo[i] = fibo[i - 1] + fibo[i - 2];
            }
        }

        private void Sequencia()
        {
            if (contador < 20)
            {
                // exibe os números já calculados até o atual, sem vírgula final
                mostrar.Text = string.Join(", ", fibo.Take(contador + 1));
                contador++;
            }
        }

        private void Recomecar()
        {
            mostrar.Text = "";
            contador = 0;

            // resetar a velocidade
            trackBar1.Value = 1000;
            crack.Interval = trackBar1.Value;
            velocidade.Text = "Velocidade atual: " + trackBar1.Value + "ms";
        }

        private void crack_Tick(object sender, EventArgs e)
        {
            Sequencia();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            crack.Interval = trackBar1.Value;
            velocidade.Text = "Velocidade atual: " + trackBar1.Value + "ms";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fibo();
            Sequencia();
            crack.Start(); // inicia a sequência ao clicar no botão
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Recomecar();
            crack.Stop();
        }
    }
}
//Eu me tornei a morte, o destruidor de mundos!