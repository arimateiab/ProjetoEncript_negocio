using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace DecriptString
{
    public partial class frmSobre : Form
    {
        public frmSobre()
        {
            InitializeComponent();
        }

        private void linkAri_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("mailto:jsousabezerra@gmail.com");
        }

        private void linkEdson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("mailto:edsonbezerra1973@gmail.com");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("http://www.jsousadev.com.br");
        }

        private void frmSobre_Load(object sender, EventArgs e)
        {
            lblDesenvolvedor.Text = AreaDeTransferencia.Desenvolvedores;
            lblDataCompilacao.Text = AreaDeTransferencia.DataCompilacao;
            lblVersao.Text = AreaDeTransferencia.Versao;
            lblFoneEdson.Text = AreaDeTransferencia.Edson;
            lblFoneAri.Text = AreaDeTransferencia.Ari;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
