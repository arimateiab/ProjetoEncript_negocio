using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CriptString;

namespace FrmCript
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDescriptografar_Click(object sender, EventArgs e)
        {
            WordCriptografado.Text = CriptografandoString.Criptografar(WordOriginal.Text, txtParametro.Text);
            WordOriginal.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            WordOriginal.Text = CriptografandoString.Descriptografar(WordCriptografado.Text, txtParametro.Text);
        }
    }
}
