using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Decript.Email;
using RegraNegocio;

namespace DecriptString
{
    public partial class FrmEnviarEmail : Form
    {
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        //Recebe a mensagem as ser enviada
        public string MensagemCriptografada { get; set; }

        //verificar se os dados já existem no sistema
        public int VerificarDadosExistentes { get; set; }

        //parametro de criptografia de dados
        public string Parametro { get; set; }


        //Essa propriedade apenas será usada para verificar se um registro salvo na tabela  TBLTEXTOS foi renviado.
        public string Controle { get; set; }

        //retorno do formulário.
        private DialogResult dialogResult;

        public FrmEnviarEmail()
        {
            InitializeComponent();
        }

        private async void btnEnviar_Click(object sender, System.EventArgs e)
        {
            try
            {
                string respostaDeEnvioDeEmail = "";
                //PEGANDO OS DADOS DE ACESSO DO SERVIDOR DE EMAIL
                DadosAcessoServidorEmail dadosAcessoServidorEmail = new DadosAcessoServidorEmail();
                var servidores = new Crud().SelecionarServidor();
                foreach (DadosAcessoServidorEmail servidorEmail in servidores)
                {
                    dadosAcessoServidorEmail = servidorEmail;
                }
                //MONTANDO A MENSAGEM
                Mensagem mensagem = new Mensagem
                {
                    Assunto = txtAssunto.Text,
                    DataAcao = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                    CorpoMensagem = MensagemCriptografada,
                    Destinatario = txtDestinatário.Text,
                    ParametroDeCriptografia = Parametro,
                    Remetente = dadosAcessoServidorEmail.Usuario
                };

                Email email;
                if (VerificarDadosExistentes == 1) //caso os dados já exita reenvia o email
                {
                    //REENVIANDO MENSAGEM DE TEXTO CRIPTOGRAFADO
                    email = new Email();

                    await Task.Run(()=> respostaDeEnvioDeEmail = email.EnviarEmail(dadosAcessoServidorEmail.Servidor, dadosAcessoServidorEmail.Usuario, dadosAcessoServidorEmail.Senha,
                        dadosAcessoServidorEmail.Seguranca, dadosAcessoServidorEmail.Porta, mensagem.Destinatario,
                        mensagem.Assunto, mensagem.CorpoMensagem));
                    if (respostaDeEnvioDeEmail == "Sucesso")
                    {
                        MessageBox.Show("Dados renviados com sucesso");
                    }
                    else
                    {
                        MessageBox.Show(respostaDeEnvioDeEmail);
                        dialogResult = DialogResult.OK;
                        Close();
                    }

                }
                else //caso os dados não exista envia o email e salva o arquivo
                {
                    email = new Email();
                    Controle = "Não";
                    await Task.Run(()=> respostaDeEnvioDeEmail = email.EnviarEmail(dadosAcessoServidorEmail.Servidor, dadosAcessoServidorEmail.Usuario, dadosAcessoServidorEmail.Senha,
                        dadosAcessoServidorEmail.Seguranca, dadosAcessoServidorEmail.Porta, mensagem.Destinatario,
                        mensagem.Assunto, mensagem.CorpoMensagem));

                    if (respostaDeEnvioDeEmail == "Sucesso")
                    {
                        //CAMINHO
                        string dia = DateTime.Now.ToShortDateString();
                        string hora = DateTime.Now.ToShortTimeString();
                        string mensageSalva = Application.StartupPath + string.Format(@"\{0}_{1}_{2}.txt", txtDestinatário.Text, dia, hora).Replace(":", "").Replace("/", "");

                        //criando arquivo de mensagem
                        File.Create(mensageSalva).Close();
                        StreamWriter streamWriter = new StreamWriter(mensageSalva);
                        streamWriter.Write(mensagem.CorpoMensagem);
                        streamWriter.Close();

                        //o corpo da mensagem é salva num arquivo de texto, e em seguinda é salvo o caminho desse arquivo no camppo corpo da tabela mensagem
                        MessageBox.Show(new Crud().InserirMensagem(mensagem, mensageSalva));
                        Controle = "Sim";
                        dialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        string destTemp = "Temporario";
                        string dia = DateTime.Now.ToShortDateString();
                        string hora = DateTime.Now.ToShortTimeString();
                        string mensageSalva = Application.StartupPath + string.Format(@"\{0}_{1}_{2}.txt", destTemp, dia, hora).Replace(":", "").Replace("/", "");

                        //criando arquivo para salvar temporário
                        File.Create(mensageSalva).Close();
                        StreamWriter streamWriter = new StreamWriter(mensageSalva);
                        streamWriter.Write(TextoMensagem.Text);
                        streamWriter.Close();

                        Crud crud = new Crud();
                        crud.InserirTextoPuro(mensageSalva, Parametro);
                        MessageBox.Show("Arquivo gerado com sucesso em: [ " + mensageSalva + " ]");

                        MessageBox.Show(respostaDeEnvioDeEmail+" \t\nNenhum dados foi enviado, mas os dados foram salvos\t\nTente enviar mais tarde através da opção de descriptografar");
                        dialogResult = DialogResult.OK;
                        Close();
                    }
                   
                }
                //ENVIANDO MENSAGEM DE TEXTO CRIPTOGRAFADO
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                dialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void FrmEnviarEmail_Load(object sender, EventArgs e)
        {
            TextoMensagem.Text = MensagemCriptografada;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            dialogResult = DialogResult.Cancel;
            Close();
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
