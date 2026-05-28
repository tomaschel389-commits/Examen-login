using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_login
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(Textnt1.Text);
            byte nota2 = byte.Parse(Textnt2.Text);
            byte nota3 = byte.Parse(Textnt3.Text);
            byte nota4 = byte.Parse(Textnt4.Text);
            float Promedio = ((nota1 + nota2 + nota3 + nota4) / 3);
                MessageBox.Show("El promedio es" + Promedio);
        }
    }
}
