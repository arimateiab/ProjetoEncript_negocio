using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DecriptString
{
    public partial class frmDestinatarioTeste : Form
    {
        public string _email { get; set; }
        public frmDestinatarioTeste()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Digite um e-mail válido\nNão foi encontrado '@'", "Formatação incorreta");
                return;
            }
            
            _email = txtEmail.Text;
        }
    }
}
