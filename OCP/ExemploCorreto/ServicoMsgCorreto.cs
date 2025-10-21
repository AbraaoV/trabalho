namespace Trabalho.OCP.ExemploCorreto
{
    public class MensagemBoasVindas
    {
        public string FormatarMensagem(string nomeCliente)
        {
            return $"Olá {nomeCliente}!\n\n" +
                   $"Bem-vindo à nossa plataforma!\n" +
                   $"Estamos felizes em tê-lo conosco.";
        }
    }

    public class MensagemAniversario
    {
        public string FormatarMensagem(string nomeCliente)
        {
            return $"Parabéns, {nomeCliente}!\n\n" +
                   $"Feliz Aniversário!\n" +
                   $"Preparamos um presente especial: 15% OFF em toda a loja!";
        }
    }

    // Nova mensagem pode ser adicionada sem modificar nenhuma classe existente
    public class MensagemReativacao
    {
        public string FormatarMensagem(string nomeCliente)
        {
            return $"Oi {nomeCliente}!\n\n" +
                   $"Sentimos sua falta!\n" +
                   $"Que tal voltar? Temos 10% de desconto esperando por você!";
        }
    }
}
