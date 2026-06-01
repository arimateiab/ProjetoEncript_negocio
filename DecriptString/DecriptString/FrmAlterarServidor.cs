using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Decript.Email;
using RegraNegocio;

namespace DecriptString
{
    public partial class FrmAlterarServidor : Form
    {
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        public DadosAcessoServidorEmail DadosAcessoServidorEmail { get; set; }
        public FrmAlterarServidor()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Os dados de servidor de e-mail serão atualizados");

                DadosAcessoServidorEmail.ID = Convert.ToInt32(txtId.Text);
                DadosAcessoServidorEmail.Usuario = txtEmail.Text;
                DadosAcessoServidorEmail.Senha = txtSenha.Text;
                DadosAcessoServidorEmail.Servidor = txtSrvidor.Text;
                DadosAcessoServidorEmail.Porta = Convert.ToInt32(cbbPorta.Text);
                DadosAcessoServidorEmail.Seguranca = Convert.ToInt32(cbbSeguranca.Text);

                Crud crud = new Crud();
                MessageBox.Show(crud.AtualizandoServidor(DadosAcessoServidorEmail));
            }
            catch (Exception exception)
            {
                MessageBox.Show("Algo deu errado e não foi possível atualizar as informações");
            }
            finally
            {
                Close();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtEmail.Text = "";
            txtSrvidor.Text = "";
            txtSenha.Text = "";
            cbbSeguranca.Text = "";
            cbbPorta.Text = "";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmAlterarServidor_Load(object sender, EventArgs e)
        {
            
        }

        private void barraMenu_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
