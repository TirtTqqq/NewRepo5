using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Praktika
{
    public partial class Metod : Form
    {
        public Metod()
        {
            InitializeComponent();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Program1 f2 = new Program1();
            f2.Show();
        }

        private void Onas_Click(object sender, EventArgs e)
        {
            this.Hide();
            OMne f2 = new OMne();
            f2.Show();
        }

        private void Nyton_Click(object sender, EventArgs e)
        {
            this.Hide();
            MetodNyton f2 = new MetodNyton();
            f2.Show();
        }
    }
}
