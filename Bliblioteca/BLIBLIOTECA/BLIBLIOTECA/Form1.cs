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
    public partial class Form1 : Form
    {
        Timer car = new Timer();
        public Form1()
        {
            InitializeComponent();

            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            progressBar1.Minimum = 0;

            car.Interval = 1000;
            car.Tick += car_Tick;
            car.Start();
        }
        private void car_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Minimum < progressBar1.Maximum)
            {
                progressBar1.Value += 25;
                if (progressBar1.Value == 100)
                {
                    car.Stop();
                    Parte2();
                }
            }
            else
            {
                car.Stop();
            }
        }
        private void Parte2()
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
