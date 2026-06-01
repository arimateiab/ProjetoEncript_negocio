using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CriptString;
using Decript.Email;
using RegraNegocio;

namespace DecriptString
{
    public partial class FrmCadastrarUsuario : Form
    {

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        public FrmCadastrarUsuario()
        {
            InitializeComponent();
        }

        private void FrmCadastrarUsuario_Load(object sender, System.EventArgs e)
        {
            Crud crud = new Crud();
            usuariosBindingSource.DataSource = crud.UsuariosCadastrados();
            privilegioBindingSource.DataSource = crud.PrivilegiosCadastrados();
            txtConfirmarSenha.Text = senhaTextBox.Text;
        }

        private void btnLimpar_Click(object sender, System.EventArgs e)
        {
            nomeTextBox.Text = "";
            loginTextBox.Text = "";
            senhaTextBox.Text = "";
            txtConfirmarSenha.Text = "";
            privilegioIdComboBox.Text = "";
        }

        private void atualizar_Click(object sender, System.EventArgs e)
        {
            FrmCadastrarUsuario_Load(sender, e);
        }

        private void btnNovo_Click(object sender, System.EventArgs e)
        {
            btnLimpar_Click(sender, e);
            usuariosDataGridView.Enabled = false;
            btnSalvar.Enabled = true;
            btnLimpar.Enabled = true;
            btnNovo.Enabled = false;
            privilegioIdComboBox.Visible = true;
            privilegioIdLabel.Visible = true;
        }

        private void btnCalncelar_Click(object sender, System.EventArgs e)
        {
            if (btnSalvar.Enabled)
            {
                usuariosDataGridView.Enabled = true;
                btnSalvar.Enabled = false;
                btnLimpar.Enabled = false;
                btnNovo.Enabled = true;
                privilegioIdComboBox.Visible = false;
                privilegioIdLabel.Visible = false;
                FrmCadastrarUsuario_Load(sender, e);
            }
            else
            {
                Close();
            }
        }

        private void btnSalvar_Click(object sender, System.EventArgs e)
        {
            Usuarios usuarios = new Usuarios();
            usuarios.Nome = nomeTextBox.Text;
            usuarios.Login = loginTextBox.Text;
            usuarios.Senha = CriptografandoString.Criptografar(senhaTextBox.Text);
            usuarios.PrivilegioId = Convert.ToInt32(privilegioIdComboBox.SelectedValue);

            Crud crud = new Crud();
            crud.InserirUsuario(usuarios);


            usuariosDataGridView.Enabled = true;
            btnSalvar.Enabled = false;
            btnNovo.Enabled = true;
            btnLimpar.Enabled = false;
            privilegioIdComboBox.Visible = false;
            privilegioIdLabel.Visible = false;
            FrmCadastrarUsuario_Load(sender, e);
        }

        private void senhaTextBox_TextChanged(object sender, EventArgs e)
        {
            txtConfirmarSenha.Text = senhaTextBox.Text;
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
