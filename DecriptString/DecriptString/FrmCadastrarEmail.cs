using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Decript.Email;
using RegraNegocio;

namespace DecriptString
{
    public partial class FrmCadastrarEmail : Form
    {

        public FrmCadastrarEmail()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }


        private bool CriticaCampos()
        {
            if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtSrvidor.Text) || string.IsNullOrEmpty(txtSenha.Text) ||
                string.IsNullOrEmpty(txtConfirmaSenha.Text) || string.IsNullOrEmpty(cbbSeguranca.Text) ||
                string.IsNullOrEmpty(cbbPorta.Text))
            {
                return false;
            }
            if (txtSenha.Text != txtConfirmaSenha.Text)
            {
                MessageBox.Show("As senhas não conferem, Verifique e tente novamente", "Erro de comparação de senhas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            int contas = new Crud().SelecionarServidor().Count;
            if (contas > 0)
            {
                MessageBox.Show(
                    "Já existe usuário cadastrado\n\rVocê só pode alterar ou remover\n\rEscolha [Alterar] ou [Resetar]",
                    "Aviso Cadastro de contas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            if (CriticaCampos())
            {
                DadosAcessoServidorEmail dadosAcessoServidorEmail = new DadosAcessoServidorEmail();

                dadosAcessoServidorEmail.Usuario = txtEmail.Text;
                dadosAcessoServidorEmail.Servidor = txtSrvidor.Text;
                dadosAcessoServidorEmail.Senha = txtSenha.Text;
                dadosAcessoServidorEmail.Seguranca = Convert.ToInt32(cbbSeguranca.Text);
                dadosAcessoServidorEmail.Porta = Convert.ToInt32(cbbPorta.Text);
                Crud crud = new Crud();
                MessageBox.Show(crud.InserirServidor(dadosAcessoServidorEmail));
                Close();
            }
            else
            {
                MessageBox.Show("Há campos obrigatórios não preenchidos");
            }

        }

        private void Limpar()
        {
            txtId.Text = "";
            txtEmail.Text = "";
            txtSrvidor.Text = "";
            txtSenha.Text = "";
            cbbSeguranca.Text = "";
            cbbPorta.Text = "";
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void FrmCadastrarEmail_Load(object sender, EventArgs e)
        {
            Crud crud = new Crud();
            dadosAcessoServidorEmailBindingSource.DataSource = crud.SelecionarServidor();
        }

        private bool CamposVazios()
        {
            if (txtId.Text == ""
                || txtEmail.Text == ""
                || txtSenha.Text == ""
                || txtSrvidor.Text == "")
            {
                return false;
            }
            return true;
        }

        private void btnAlterar_Click_1(object sender, EventArgs e)
        {
            if (CamposVazios())
            {
                FrmAlterarServidor frmAlterarServidor = new FrmAlterarServidor();

                frmAlterarServidor.txtId.Text = txtId.Text;
                frmAlterarServidor.txtEmail.Text = txtEmail.Text;
                frmAlterarServidor.txtSenha.Text = txtSenha.Text;
                frmAlterarServidor.txtSrvidor.Text = txtSrvidor.Text;
                frmAlterarServidor.cbbPorta.Text = cbbPorta.Text;
                frmAlterarServidor.cbbSeguranca.Text = cbbSeguranca.Text;

                this.Visible = false;
                frmAlterarServidor.ShowDialog();
                this.Visible = false;
            }
            else
            {
                MessageBox.Show("Preencha todos os campos");
            }
        }

        private void btnResetar_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult =
                MessageBox.Show(@"Todas as suas configurações serão apagadas\n\n\rTem certeza que deseja processguir?",
                    @"Aviso de drop de configuração", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.OK)
            {
                MessageBox.Show(new Crud().ResetarConfigServidor(), "Resultado da operação", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                Close();
            }
        }

        private void btnTestarConeao_Click(object sender, EventArgs e)
        {
            frmDestinatarioTeste emailTeste = new frmDestinatarioTeste();
            emailTeste.ShowDialog();
            if (emailTeste.DialogResult == DialogResult.OK)
            {
                try
                {
                    Email email = new Email();
                    string retorno = email.EnviarEmail(txtSrvidor.Text, txtEmail.Text, txtSenha.Text, Convert.ToInt32(cbbSeguranca.Text),
                        Convert.ToInt32(cbbPorta.Text), emailTeste._email, "Email de Teste", "Mensagem de teste de Criptografia");

                    if (retorno == "Sucesso")
                    {
                        MessageBox.Show(retorno, @"Teste de configuração de E-mail", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        btnCadastrar.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show(@"Erro de teste, Verifique\n\n\r" + retorno, @"Teste de configuração de E-mail", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show("Há campos em branco ou um erro desconhecido, tente mais tarde.");
                }
            }
            else
            {
                MessageBox.Show("Teste cancelado", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            if (btnNovo.Text == "&Novo")
            {
                gpbEmail.Enabled = true;
                btnNovo.Text = "&Cancel";
            }
            else if (btnNovo.Text=="&Cancel")
            {
                Limpar();
                gpbEmail.Enabled = false;
                btnNovo.Text = "&Novo";
            }
        }
    }
}
