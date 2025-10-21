namespace Trabalho.DIP.ExemploCorreto
{
    public class ControladorDeMenssagem
    {
        private readonly IServicoNotificao _servicoNotificao;
        public ControladorDeMenssagem(IServicoNotificao servicoNotificao)
        {
            _servicoNotificao = servicoNotificao;
        }
        public void EnviarMensagem(string message)
        {
            _servicoNotificao.Enviar(message);
        }
    }
}
