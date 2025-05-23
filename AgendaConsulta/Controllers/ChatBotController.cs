using Microsoft.AspNetCore.Mvc;

namespace AgendaConsulta.Controllers
{
    public class ChatBotController : Controller
    {
        [HttpGet]
        public IActionResult GetResponse(string message)
        {
            var response = GenerateResponse(message);
            return Content(response);
        }

        private string GenerateResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return BotMessage("Diga algo para mim! 🐾");

            message = message.ToLower();

            // Saudações
            if (message.Contains("olá") || message.Contains("oi") || message.Contains("bom dia") || message.Contains("boa tarde") || message.Contains("boa noite"))
            {
                var messageHtml = BotMessage("Olá! Eu sou o Supel Dog, assistente virtual da Superintendência de Compras e Licitações de Rondônia. Em que posso ajudar?");
                var buttonsHtml = @"
        <div class='chat-options'>
            <button onclick='sendBotMessage(""detalhe de processo"")'>Detalhe de Processo</button>
            <button onclick='sendBotMessage(""andamento de processo"")'>Andamento de Processo</button>
            <button onclick='sendBotMessage(""outra"")'>Outra</button>
        </div>
        <script>
            function sendBotMessage(message) {
                fetch(`/ChatBot/GetResponse?message=${encodeURIComponent(message)}`)
                    .then(response => response.text())
                    .then(html => {
                        const chat = document.getElementById('chat-messages');
                        chat.innerHTML += html;
                        chat.scrollTop = chat.scrollHeight;
                    });
            }
        </script>
    ";
                return messageHtml + buttonsHtml;
            }


            // Perguntas sobre processo
            if (message.Contains("processo") || message.Contains("número do processo") || message.Contains("acompanhar processo"))
                return BotMessage("Qual o número do processo que você quer acompanhar?");

            // Perguntas sobre horário de atendimento
            if (message.Contains("horário") || message.Contains("atendimento") || message.Contains("quando atendem") || message.Contains("horas"))
                return BotMessage("Nosso horário de atendimento é de segunda a sexta-feira, das 8h às 18h.");

            // Perguntas sobre documentos necessários
            if (message.Contains("documento") || message.Contains("quais documentos") || message.Contains("o que levar"))
                return BotMessage("Para abrir um processo, você precisa dos documentos: CPF, CNPJ e comprovante de endereço.");

            // Perguntas sobre contato
            if (message.Contains("telefone") || message.Contains("contato") || message.Contains("email") || message.Contains("falar com"))
                return BotMessage("Você pode entrar em contato conosco pelo telefone (69) 1234-5678 ou pelo email supel@ro.gov.br.");

            // Perguntas sobre localização
            if (message.Contains("endereço") || message.Contains("onde fica") || message.Contains("localização"))
                return BotMessage("Estamos localizados na Av. Sete de Setembro, 1234, Porto Velho - RO.");

            // Perguntas sobre licitação
            if (message.Contains("licitação") || message.Contains("como participar") || message.Contains("participar licitação"))
                return BotMessage("Para participar das licitações, é preciso estar cadastrado no sistema e atender aos requisitos do edital.");

            // Perguntas sobre consulta (marcar ou visualizar)
            if (message.Contains("consulta"))
                return BotMessage("Você quer marcar ou visualizar uma consulta?");

            // Perguntas sobre prazos
            if (message.Contains("prazo") || message.Contains("tempo") || message.Contains("quanto tempo"))
                return BotMessage("Os prazos variam conforme o tipo do processo. Posso ajudar com um processo específico?");

            // Perguntas sobre como enviar documentos
            if (message.Contains("enviar documentos") || message.Contains("como enviar") || message.Contains("entregar documentos"))
                return BotMessage("Os documentos podem ser entregues presencialmente na Superintendência ou enviados pelo sistema online.");

            // Perguntas sobre quem é o bot
            if (message.Contains("quem é você") || message.Contains("o que é supel dog") || message.Contains("quem é supel dog"))
                return BotMessage("Eu sou o Supel Dog, seu assistente virtual para ajudar com dúvidas e acompanhar processos da Superintendência de Compras e Licitações de Rondônia.");

            // Despedidas
            if (message.Contains("adeus") || message.Contains("tchau") || message.Contains("até logo") || message.Contains("falou"))
                return BotMessage("Até logo! Volte sempre que precisar! 🐾");

            // Ajuda genérica
            if (message.Contains("ajuda") || message.Contains("como funciona") || message.Contains("o que faz") || message.Contains("informações"))
                return BotMessage("Posso ajudar você a acompanhar processos, tirar dúvidas sobre licitações, horários, documentos e muito mais.");

            // Resposta padrão quando não entende
            return BotMessage("Desculpe, não entendi... pode repetir?");
        }

        private string BotMessage(string text)
        {
            return $@"
        <div class='chat-message bot-message'>
            <strong> 
                <img src='/images/Dog.png' 
                     style='width:30px; height:30px;  padding-bottom:5px; border-radius:4px; object-fit:contain;' />
            </strong>
            <p>{text}</p>
        </div>
    ";
        }




    }
}

