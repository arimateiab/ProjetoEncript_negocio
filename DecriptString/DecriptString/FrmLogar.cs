using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RegraNegocio;

namespace DecriptString
{
    public partial class FrmLogar : Form
    {

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        private int _contador = 0;
        private string _block = "\\ProgramData\\block.ini";
        public FrmLogar()
        {
            InitializeComponent();
        }
        private void btLogin_Click(object sender, EventArgs e)
        {
            if (!(txtUsuario.Text == "" && txtSenha.Text == ""))
            {
                string acesso = "";
                Crud crud = new Crud();
                try
                {
                    acesso = crud.Logando(txtUsuario.Text, txtSenha.Text);
                }
                catch (Exception)
                {
                   DialogResult dialogResult = MessageBox.Show("Algumas dependências precisam ser instaladas.\t\nO próximo passo derá instalar o Mecanismo de Banco de Dados\t\nClique em [OK] para instalar o mecanismo\t\nAguarde o Final do processo de instalação do mecanismo de Banco de Dados", "Erro inesperado", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    if (dialogResult == DialogResult.OK)
                    {
                        try
                        {
                           Process.Start(Application.StartupPath + @"\SSCERuntime_x64-PTB.exe");
                        }
                        catch (Exception)
                        {
                           Process.Start(Application.StartupPath + @"\SSCERuntime_x86-PTB.exe");
                        }
                        Application.Exit();
                    }
                    
                }

                if (acesso == "Ok")
                {
                    FrmPrincipal frmPrincipal = new FrmPrincipal();
                    frmPrincipal.Show();
                    this.Visible = false;
                }
                else if (acesso == "N")
                {
                    MessageBox.Show("O sistema foi iniciado pela primeira vez\t\nEle será reinicializado\t\nEntre novamente com o usuário e senhas padrão");
                    Application.Restart();
                }
                else if (acesso == "erroBanco")
                {
                    MessageBox.Show(
                        "Não foi possível encontrar o DB nem conseguimos criá-lo\t\nPor favor entre em contato com:\t\nmailto:jsousabezerra@gmail.com\t\nA aplicação será finalizada");
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show(acesso, "Erro de acesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _contador++;
                    if (_contador > 0)
                    {
                        lblContador.Text = string.Format("Errou a senha {0}ª vez, na 3º o sistema fecha!!", _contador);
                    }

                    if (_contador == 3)
                    {
                        MessageBox.Show("Você atingiu o limite de tentativas", "Aplicação Finalizando",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //BLOQUEANDO ACESSO POR 5 MINUTOS
                        BloqueandoPorCincoMinutos();

                        //FECHANDO APLICAÇÃO
                        Application.ExitThread();
                        Application.Exit();
                    }
                    txtUsuario.Focus();
                }
            }
            else
            {
                MessageBox.Show("Os campos não podem ficar vazios", "Erro de acesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void BloqueandoPorCincoMinutos()
        {
            var hora = DateTime.Now.AddMinutes(5);


            //CRIANDO ARQUIVO DE LEITURA DE HORA

            if (File.Exists(_block))
            {
                File.Delete(_block);
            }
            File.Create(_block).Close();

            StreamWriter streamWriter = new StreamWriter(_block);
            streamWriter.Write(hora);
            streamWriter.Close();
        }
        private void btCancel_Click(object sender, EventArgs e)
        {
            Application.ExitThread();
            Application.Exit();
        }
        private void FrmLogar_Load(object sender, EventArgs e)
        {
            if (File.Exists(_block))
            {

                FileInfo fileInfo = new FileInfo(_block);
                string data = fileInfo.LastWriteTime.ToShortDateString();
                string hoje = DateTime.Now.ToShortDateString();

                if (data != hoje)
                {
                    File.Delete(_block);
                    return;
                }

                DateTime agora = DateTime.Now;
                StreamReader streamReader = new StreamReader(_block);
                DateTime horaParaDesbloquear = Convert.ToDateTime(streamReader.ReadLine());
                streamReader.Close();

                //REALIZANDO SUBTRAÇÃO DO HORÁRIO ATUAL PELO HORÁRIO DEFINIDO PARA DESBLOQUEIO
                var diferenca = agora.Subtract(horaParaDesbloquear);

                //definicndo o tempo em minutos
                var minutos = diferenca.Minutes;

                if (Convert.ToInt32(minutos) >= 0)
                {
                    MessageBox.Show("Usuários desbloqueados", "Usuário Liberado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    File.Delete(_block);
                }
                else
                {
                    string horaDoDesbloqueio = horaParaDesbloquear.AddMinutes(0).ToString("t");
                    lblContador.Text = string.Format("Usuários bloqueado até {0}, {1}", horaDoDesbloqueio, "feche a aplicação".ToUpper());
                    txtUsuario.ReadOnly = true;
                    txtSenha.ReadOnly = true;
                    button1.Enabled = false;
                }
            }
        }
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
