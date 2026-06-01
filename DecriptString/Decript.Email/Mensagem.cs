namespace Decript.Email
{
    public class Mensagem
    {
        public int ID { get; set; }
        public string Remetente { get; set; }
        public string Destinatario { get; set; }
        public string Assunto { get; set; }
        public string CorpoMensagem { get; set; }
        public string DataAcao { get; set; }
        public string ParametroDeCriptografia { get; set; }

    }
}
