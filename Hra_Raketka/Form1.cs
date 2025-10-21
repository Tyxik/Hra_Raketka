using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hra_Raketka
{
    public partial class Form1 : Form
    {
        int raketarychlost = 10;//rychlost raketky
        int meteoritrychlost = 10;//rychlost meteoritů
        int skore = 0;//počítadlo skóre
        int zivoty = 3;//počet životů
        int palivo = 100;//množství paliva

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
