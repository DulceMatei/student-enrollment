using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect_tap
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Studenti studentiForm = new Studenti();
            studentiForm.ShowDialog(); // Deschide formul Studenti


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Inscrieri inscrieriForm = new Inscrieri();
            inscrieriForm.ShowDialog(); // Deschide formul Inscrieri

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void menu_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Specializari specializariForm = new Specializari();
            specializariForm.ShowDialog(); // Deschide formul Specializari
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
