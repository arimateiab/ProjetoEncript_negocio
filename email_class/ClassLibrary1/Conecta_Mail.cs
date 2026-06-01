using System;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;

namespace SendMail
{
    public class Email
    {
        private string ErroConecta { get; set; }
        private string ErroMensagem { get; set; }

        public Email()
        {
            LimpandoPropreidadesDeErro();
        }

        private object DadosMensagem(string rematente, string destinatario, string assunto, string mensagem)
        {
            try
            {
                //Mensagem
                MailMessage mailMessage = new MailMessage();
                //PESSOA QUE FAZ A AUTENTICAÇÃO NO SERVIDOR DE E-MAIL
                mailMessage.Sender = new MailAddress(rematente);

                //PESSOA QUE ESTÁ ENVIANDO A MENSAGEM
                mailMessage.From = new MailAddress(rematente);

                //DESTINATÁRIO DO EMAIL
                mailMessage.To.Add(new MailAddress(destinatario));

                //ASSUNTO DA MENSAGEM
                mailMessage.Subject = assunto;

                //CORPO DO EMAIL
                mailMessage.Body = mensagem;

                //E-mail via HTML
                mailMessage.IsBodyHtml = true;

                return mailMessage;
            }
            catch (Exception e)
            {
                ErroMensagem = "erro";
                return e.Message;
            }
        }

        private object ConectarServidor(string servidorEntrada, string usuario, string senha, int seguranca, int porta)
        {
            try
            {
                //Protocolo smtp
                SmtpClient smtpClient = new SmtpClient();
                //Endereço do servidor smtp
                smtpClient.Host = servidorEntrada;

                //Colocando usuario e senha do servidor de e-mail
                smtpClient.Credentials = new NetworkCredential(usuario, senha);

                if (seguranca == 1)
                {
                    smtpClient.EnableSsl = true;
                }
                else
                {
                    smtpClient.EnableSsl = false;
                }
            

                //Porta smtp
                smtpClient.Port = porta;

                return smtpClient;
            }
            catch (Exception e)
            {
                ErroConecta = "erro";
                return e.Message;
            }
        }

        public string Enviar(DadosAcessoServidorEmail dadosAcessoServidorEmail, Mensagem mensagem)
        {
            if (!ChecarConexao())
            {
                return "Você está off_line";
            }

            try
            {
                //INFORMAÇÕES DE CONEXÃO DE ACESSO AO SERVIDOR
                var conectado = ConectarServidor(dadosAcessoServidorEmail.Servidor, dadosAcessoServidorEmail.Usuario, dadosAcessoServidorEmail.Senha, dadosAcessoServidorEmail.Seguranca, dadosAcessoServidorEmail.Porta);

                //INFORMAÇÕES DE MONTAGEM PARA SER ENVIADA
                var retornoMensagem = DadosMensagem(mensagem.Remetente, mensagem.Destinatario, mensagem.Assunto, mensagem.CorpoMensagem);

                //VERIFICANDO SE HÁ ERRO CONEXÃO E MONTAGEM DAS MENSAGENS
                if (ErroConecta == "erro" && ErroMensagem == "erro")
                {
                    return "Há um erro na conexão e um erro na montagem da mensagem\n\r" + conectado + "\n\r" + retornoMensagem;
                }


                //VERIFICANDO SE HÁ ERRO CONEXÃO
                if (ErroConecta == "erro")
                {
                    return "Há um erro na conexão\n\r"+conectado;
                }

                //VERIFICANDO SE HÁ ERRO DE MONTAGEM DAS MENSAGENS
                if (ErroMensagem == "erro")
                {
                    return "Há um erro na montagem da mensagem\n\r"+retornoMensagem;
                }

                //ADICIONANDO OS PARÂMETROS DE AO SERVIÇO 'SMTP'
                var smtp = (SmtpClient) conectado;

                //ENVIANDO A MENSAGEM DEPOIS QUE TUDO CERTO
                smtp.Send((MailMessage) retornoMensagem);
                return "Mensagem enviada";
            }

            catch (Exception ex)
            {
                return "Erro de envio, veja o detalhe\n" + ex.Message;
            }
        }

        private bool ChecarConexao()
        {
            var ping1 = new Ping();
            var resp = ping1.Send("8.8.8.8");
            if (resp != null)
            {
                var resposta = resp.Status.ToString();

                if (resposta != "Success")
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        private void LimpandoPropreidadesDeErro()
        {
            ErroConecta = String.Empty;
            ErroMensagem = String.Empty;
        }
    }
    
}

