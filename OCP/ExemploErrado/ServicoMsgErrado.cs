namespace Trabalho.OCP.ExemploErrado
{
    public class ServicoMsgErrado
    {
        public void EnviarMensagem(string tipoCliente, string numeroWhatsApp, string nomeCliente)
        {
            string mensagem = "";

            if (tipoCliente == "NovoCliente")
            {
                mensagem = $"Olá {nomeCliente}! Bem-vindo!";
            }
            else if (tipoCliente == "ClienteAniversariante")
            {
                mensagem = $"Parabéns {nomeCliente}! Feliz Aniversário!";
            }
            else if (tipoCliente == "ClienteInativo")
            {
                mensagem = $"Sentimos sua falta, {nomeCliente}! Volte e ganhe 10% OFF";
            }

        }
    }
}
