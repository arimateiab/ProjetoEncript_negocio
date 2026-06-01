using System;
using System.Windows.Forms;
using SendMail;


namespace email_class
{
    public partial class FrmEnvioMail : Form
    {
        public FrmEnvioMail()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var servidor = new Email();

            if (CriticaCampos())
            {
                var dadosAcessoServidorEmail = new DadosAcessoServidorEmail
                {
                    Servidor = cbbServidor.Text,
                    Usuario = txtUsuario.Text,
                    Senha = txtSenha.Text,
                    Seguranca = Convert.ToInt32(cbbseg.Text),
                    Porta = Convert.ToInt32(txtPorta.Text)
                };

                var mensagem = new Mensagem
                {
                    Remetente = txtRem.Text,
                    Destinatario = txtDest.Text,
                    Assunto = txtAssu.Text,
                    CorpoMensagem = richMensag.Text
                };
                MessageBox.Show(servidor.Enviar(dadosAcessoServidorEmail, mensagem), @"Enviar E-mail", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(@"Há campos obrigatórios não preenchidos", @"Enviar E-mail", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private bool CriticaCampos()
        {
            if (cbbServidor.Text == "")
                return false;
            if (txtUsuario.Text == "")
                return false;
            if (txtSenha.Text == "")
                return false;
            if (cbbseg.Text == "")
                return false;
            if (txtPorta.Text == "")
                return false;
            if (txtRem.Text == "")
                return false;
            if (txtDest.Text == "")
                return false;
            if (txtAssu.Text == "")
                return false;
            if (richMensag.Text == "")
            {
                richMensag.Text = @"Sem conteúdo!";
            }
            return true;
        }
    }
}
