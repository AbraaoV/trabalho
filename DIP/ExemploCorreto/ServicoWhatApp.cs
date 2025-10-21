namespace Trabalho.DIP.ExemploCorreto
{
    public class ServicoWhatApp : IServicoNotificao
    {
        public void Enviar(string message)
        {
            MensagemViaApi(message);
        }

        public void MensagemViaApi(string message)
        {

        }
    }
}
