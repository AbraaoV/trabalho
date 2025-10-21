namespace Trabalho.DIP.ExemploErrado
{
    public class ControladorDeMessagem
    {
        private ServicoWppErrado _servicoNotificao = new ServicoWppErrado();
       
        public void EnviarMensagem(string message)
        {
            _servicoNotificao.Enviar(message);
        }
    }
}
