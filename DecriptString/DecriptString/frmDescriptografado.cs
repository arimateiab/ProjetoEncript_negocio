using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DecriptString
{
    public partial class FrmDescriptografado : Form
    {

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private string TextoLegivel { get; set; }
        public FrmDescriptografado(string textoLegivel)
        {
            InitializeComponent();
            TextoLegivel = textoLegivel;
        }

        private void frmDescriptografado_Load(object sender, EventArgs e)
        {
            richDecriptografado.Text = TextoLegivel;
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            AreaDeTransferencia.ArquivoTemporario = richDecriptografado.Text;
            Clipboard.Clear();
            Clipboard.SetDataObject(richDecriptografado.Text, true);
        }

        private void FrmDescriptografado_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
            DialogResult = DialogResult.Cancel;
        }

        private void btnEnviarEmail_Click(object sender, EventArgs e)
        {

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel1_MouseDown_1(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(Handle, 0x112, 0xf012, 0);
        }
    }
}
