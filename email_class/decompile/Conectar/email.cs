namespace Conectar
{
    using System;
    using System.Net;
    using System.Net.Mail;

    public class email
    {
        private string erroConectar;
        private string erroEnviar;
        private MailMessage mailMessage = new MailMessage();
        private string retorno;

        public SmtpClient conectar()
        {
            return new SmtpClient { Host = "mail.rotan.com.br", Credentials = new NetworkCredential("vendas@rotan.com.br", "Badk92_7"), EnableSsl = false, Port = 0x24b };
        }

        public MailMessage correio(string assunto, string mensagem)
        {
            this.mailMessage.Sender = new MailAddress("vendas@rotan.com.br");
            this.mailMessage.From = new MailAddress("vendas@rotan.com.br");
            this.mailMessage.To.Add(new MailAddress("vendas@rotan.com.br"));
            this.mailMessage.To.Add(new MailAddress("vendas7@rotan.com.br"));
            this.mailMessage.Subject = assunto;
            this.mailMessage.Body = mensagem;
            this.mailMessage.IsBodyHtml = true;
            return this.mailMessage;
        }

        public string ErroConetar
        {
            get
            {
                return this.erroConectar;
            }
            set
            {
                this.erroConectar = value;
            }
        }

        public string ErroEnviar
        {
            get
            {
                return this.erroEnviar;
            }
            set
            {
                this.erroEnviar = value;
            }
        }

        public string Retorno
        {
            get
            {
                return this.retorno;
            }
            set
            {
                this.retorno = value;
            }
        }
    }
}

