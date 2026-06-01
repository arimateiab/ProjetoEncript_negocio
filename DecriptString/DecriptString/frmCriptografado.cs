using System;
using System.IO;
using System.Windows.Forms;
using RegraNegocio;

namespace DecriptString
{
    public partial class frmCriptografado : Form
    {
        public string Encriptado { get; set; }
        public string Parametro { get; set; }

        public frmCriptografado()
        {
            InitializeComponent();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            AreaDeTransferencia.ArquivoTemporario = richCriptografado.Text;
        }

        private void frmCriptografado_Load(object sender, EventArgs e)
        {
            richCriptografado.Text = Encriptado;
            Clipboard.Clear();
            Clipboard.SetDataObject(richCriptografado.Text, true);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEnviarEmail_Click(object sender, EventArgs e)
        {

            FrmEnviarEmail frmEnviarEmail = new FrmEnviarEmail();
            frmEnviarEmail.MensagemCriptografada = richCriptografado.Text;
            frmEnviarEmail.Parametro = Parametro;
            frmEnviarEmail.VerificarDadosExistentes = 0;

            frmEnviarEmail.ShowDialog();
            Close();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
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
            crud.InserirTextoPuro(mensageSalva, Parametro);
            MessageBox.Show("Arquivo gerado com sucesso em: [ " + mensageSalva + " ]");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string texto = "";
            int conversao;
            if (Converter(texto, out conversao))
            {
                MessageBox.Show("Deu certo");
            }
            else
            {
                MessageBox.Show("Deu errado");
            }
        }

        private bool Converter(string s, out int resultado)
        {
            try
            {
                resultado = Convert.ToInt32(s);
                return true;
            }
            catch (Exception)
            {
                resultado = 0;
                return false;
            }
        }
    }
}
