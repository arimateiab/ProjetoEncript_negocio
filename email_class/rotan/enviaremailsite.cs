using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Mail;

namespace Conectar
{
    public class Email
    {
        //Mensagem
        MailMessage _mailMessage = new MailMessage();

        private string _retorno;
        private string _erroConectar;
        private string _erroEnviar;


        public string Retorno
        {
            get { return _retorno; }
            set { _retorno = value; }
        }

        public string ErroConetar
        {
            get { return _erroConectar; }
            set { _erroConectar = value; }
        }

        public string ErroEnviar
        {
            get { return _erroEnviar; }
            set { _erroEnviar = value; }
        }


        public MailMessage Correio(string remetente, string destinatario, string assunto, string mensagem)
        {
            //Pessoa que está enviando o e-mail
            _mailMessage.Sender = new MailAddress(remetente);
            _mailMessage.From = new MailAddress(remetente);

            //Para quem o e-mail está sendo enviado
            _mailMessage.To.Add(new MailAddress(destinatario));

            //Assunto da mensagem
            _mailMessage.Subject = assunto;

            //Corpo do e-mail
            _mailMessage.Body = mensagem;

            //E-mail via HTML
            _mailMessage.IsBodyHtml = true;

            return _mailMessage;
        }

        public SmtpClient Conectar()
        {
            SmtpClient smtpClient = new SmtpClient();
            //Endereço do servidor smtp
            smtpClient.Host = "smtp.gmail.com";

            //Colocando usuario e senha do servidor de e-mail
            smtpClient.Credentials = new NetworkCredential("jsousabezerra@gmail.com", "amesma@rotan");

            //segurança da conexaõ
            smtpClient.EnableSsl = true;

            //Porta smtp
            smtpClient.Port = 587;

            return smtpClient;
        }
    }
}

