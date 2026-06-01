using System;
using System.Drawing;
using System.Windows.Forms;
using  System.IO;
using CriptString;
using RegraNegocio;

namespace DecriptString
{
    public partial class frmCriptografar : Form
    {
        public frmCriptografar()
        {
            InitializeComponent();
        }

        private void btnCriptografar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(richOriginal.Text))
            {
                MessageBox.Show("Sem texto para criptografar");
            }
            else
            {
                tabCriptografado.Enabled = true;
                tabControlCriptografar.SelectTab(1);
                string encriptado = CriptografandoString.Criptografar(richOriginal.Text, txtParametro.Text);
                richCriptografado.Text = encriptado;
                tabCriptografar.Enabled = false;
            }
        }

        private void frmCriptografar_Load(object sender, EventArgs e)
        {
            tabCriptografado.Enabled = false;
            txtParametro.BackColor = Color.Yellow;
            txtParametro.ForeColor = Color.DarkRed;
            btnEditParam.BackColor = Color.OrangeRed;
            btnEditParam.ForeColor = Color.White;
            if (string.IsNullOrEmpty(AreaDeTransferencia.ArquivoTemporario))
            {
                btnColar.Enabled = false;
            }
            else
            {
                btnColar.Enabled = true;
            }
        }

        private void btnColar_Click(object sender, EventArgs e)
        {
            richOriginal.Text = AreaDeTransferencia.ArquivoTemporario;
        }

        private void btnEditParam_Click(object sender, EventArgs e)
        {
            if (btnEditParam.Text == "Editar Parametro")
            {
                txtParametro.BackColor = Color.WhiteSmoke;
                txtParametro.ForeColor = Color.Black;
                btnEditParam.BackColor = Color.Yellow;
                btnEditParam.ForeColor = Color.Red;
                btnEditParam.Text = "Gravar".ToUpper();
                richOriginal.ReadOnly = true;
                txtParametro.ReadOnly = false;

                btnColar.Enabled = false;
                btnCriptografar.Enabled = false;
            }
            else if (btnEditParam.Text == "Gravar".ToUpper())
            {
                txtParametro.BackColor = Color.Yellow;
                txtParametro.ForeColor = Color.DarkRed;
                btnEditParam.BackColor = Color.OrangeRed;
                btnEditParam.ForeColor = Color.White;
                btnEditParam.Text = "Editar Parametro";
                richOriginal.ReadOnly = false;
                txtParametro.ReadOnly = true;

                btnColar.Enabled = true;
                btnCriptografar.Enabled = true;
            }
        }

        private void frmCriptografar_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "O campo de texto serve como parâmetro de configuração.\n\rCaso queira alterar esse parâmetro clique [Editar Prâmetro]\n\rInsira um novo valor e depois clique em [Gravar]\n\n\n\rObservção:\n\n\r para descriptografar será necessário guardar esse novo valor\n\rcaso contrário não será possivel concluir o processo!!", "Parâmetro de configuração", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            tabControlCriptografar.SelectTab(1);
        }

        #region Criptografado
        private void btnEnviarEmail_Click(object sender, EventArgs e)
        {

            FrmEnviarEmail frmEnviarEmail = new FrmEnviarEmail();
            frmEnviarEmail.MensagemCriptografada = richCriptografado.Text;
            frmEnviarEmail.Parametro = txtParametro.Text;
            frmEnviarEmail.VerificarDadosExistentes = 0;

            frmEnviarEmail.ShowDialog();
            if (frmEnviarEmail.DialogResult == DialogResult.OK)
            {
                Close();
            }
            
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            AreaDeTransferencia.ArquivoTemporario = richCriptografado.Text;
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            string destTemp = "Temporario";
            string dia = DateTime.Now.ToShortDateString();
            string hora = DateTime.Now.ToShortTimeString();
            string mensageSalva = Application.StartupPath + string.Format(@"\{0}_{1}_{2}.txt", destTemp, dia, hora).Replace(":", "").Replace("/", "");


            //criando arquivo para salvar temporário
            File.Create(mensageSalva).Close();
            StreamWriter streamWriter = new StreamWriter(mensageSalva);
            streamWriter.Write(richCriptografado.Text);
            streamWriter.Close();

            Crud crud = new Crud();
            crud.InserirTextoPuro(mensageSalva, txtParametro.Text);
            MessageBox.Show("Arquivo gerado com sucesso em: [ " + mensageSalva + " ]");
        }


        #endregion

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            richCriptografado.Text = String.Empty;
            tabControlCriptografar.SelectTab(0);
            tabCriptografado.Enabled = false;
            tabCriptografar.Enabled = true;
        }

    }
}
