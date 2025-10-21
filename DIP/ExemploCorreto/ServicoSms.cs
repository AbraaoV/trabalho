namespace Trabalho.DIP.ExemploCorreto
{
    internal class ServicoSms : IServicoNotificao
    {
        public void Enviar(string message)
        {
            Console.WriteLine($"SMS {message}");
        }
    }
}
