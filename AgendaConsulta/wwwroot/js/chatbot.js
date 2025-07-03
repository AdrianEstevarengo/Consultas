document.addEventListener('DOMContentLoaded', () => {
    const toggleBtn = document.getElementById('chatbot-toggle');
    const chatContainer = document.getElementById('chatbot-container');
    const notification = document.getElementById('chat-notification');
    const sendButton = document.getElementById('send-button');
    const chatInput = document.getElementById('chat-input');
    const chatMessages = document.getElementById('chat-messages');

    // Função para mostrar/ocultar chat ao clicar no ícone
    document.addEventListener('DOMContentLoaded', () => {
        const toggleBtn = document.getElementById('chatbot-toggle');
        const chatContainer = document.getElementById('chatbot-container');

        toggleBtn.addEventListener('click', () => {
            console.log('Ícone do dog clicado!');
            if (chatContainer.style.display === 'block') {
                chatContainer.style.display = 'none';
            } else {
                chatContainer.style.display = 'block';
            }
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        const chatContainer = document.getElementById('chatbot-container');
        const chatHeader = document.getElementById('chat-header');

        // Avisa que o chat está aberto (opcional, pode remover)
        console.log('Chat aberto por padrão');

        // Clique no header fecha o chat
        chatHeader.addEventListener('click', function () {
            chatContainer.style.display = 'none';
        });
    });

    // Enviar mensagem ao clicar no botão
    sendButton.addEventListener('click', sendMessage);

    // Enviar mensagem ao apertar Enter no input
    chatInput.addEventListener('keypress', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            sendMessage();
        }
    });

    function sendMessage() {
        const message = chatInput.value.trim();
        if (!message) return;

        appendMessage('Você', message);
        chatInput.value = '';

        // Chamar endpoint do backend para resposta
        fetch('/ChatBot/GetResponse?message=' + encodeURIComponent(message))
            .then(res => res.text())
            .then(data => {
                // Como a resposta já vem em HTML, insere direto
                const botMsg = document.createElement('div');
                botMsg.innerHTML = data;
                chatMessages.appendChild(botMsg);
                chatMessages.scrollTop = chatMessages.scrollHeight;
            })
            .catch(err => {
                appendMessage('Bot', 'Erro ao conectar com o servidor.');
            });
    }

    function appendMessage(sender, message) {
        const msg = document.createElement('div');
        msg.className = sender === 'Você' ? 'chat-message user-message' : 'chat-message bot-message';
        msg.innerHTML = `<div class="message-content"><strong>${sender}:</strong> ${message}</div>`;
        chatMessages.appendChild(msg);
        chatMessages.scrollTop = chatMessages.scrollHeight;
    }

    // Mostrar notificação depois de 3 segundos se o chat estiver fechado
    setTimeout(() => {
        const style = window.getComputedStyle(chatContainer);
        const isChatOpen = style.display === 'block';
        if (!isChatOpen && notification) {
            notification.style.display = 'flex';
        }
    }, 3000);
});

let connection = null;

document.addEventListener('DOMContentLoaded', async function () {
    await iniciarSignalRUsuario();
});

async function iniciarSignalRUsuario() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/atendimentoHub")
        .withAutomaticReconnect()
        .build();

    // ✅ LISTENER ATIVO: escuta quando o atendimento for aceito
    connection.on("AtendimentoIniciado", function (atendenteId) {
        alert("✅ Seu atendimento foi aceito por: " + atendenteId);
    });

    // 🔍 Opcional: escuta broadcasts para teste
    connection.on("AtendimentoIniciadoGlobal", function (data) {
        console.log("📢 Broadcast recebido:", data);
    });

    try {
        await connection.start();

        // ✅ ENTRA NO GRUPO "User_<id>" automaticamente com base no perfil
        await connection.invoke("JoinAtendentesGroup");

        console.log("🔗 Conectado ao SignalR como usuário.");
    } catch (err) {
        console.error("Erro ao conectar ao SignalR:", err);
    }
}
