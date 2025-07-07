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
    console.log('🔧 Iniciando conexão SignalR...');
    debugger;
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/atendimentoHub")
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information) // Adiciona logging
        .build();

    // 🎯 LISTENER PRINCIPAL: Escuta quando o atendimento for aceito
    connection.on("AtendimentoIniciado", function (data) {
        debugger;
        console.log('✅ Atendimento iniciado recebido:', data);

        // Mostrar notificação visual
        mostrarNotificacaoAtendimento(data);

        // Opcional: Reproduzir som
        // reproduzirSomNotificacao();
    });

    // 📢 LISTENER DE TESTE: Escuta broadcasts globais
    connection.on("AtendimentoIniciadoGlobal", function (data) {
        debugger;
        console.log('📢 Broadcast global recebido:', data);

        // Verificar se é para este usuário
        if (data.UsuarioId && data.UsuarioId === getCurrentUserId()) {
            mostrarNotificacaoAtendimento(data);
        }
    });

    connection.on("AtendimentoAceito", function (data) {
        debugger;
        console.log('📢 Broadcast global aceito:', data);

        // Verificar se é para este usuário
        if (data.UsuarioId && data.UsuarioId === getCurrentUserId()) {
            mostrarNotificacaoAtendimento(data);
        }
    });

    // 💬 LISTENER: Escuta mensagens recebidas
    connection.on("MensagemRecebida", function (mensagem) {
        console.log('💬 Mensagem recebida:', mensagem);
        exibirMensagemNoChat(mensagem);
    });

    // 🧪 LISTENER DE TESTE: Confirmação de conexão
    connection.on("ConexaoEstabelecida", function (data) {
        console.log('🔗 Conexão estabelecida:', data);
    });

    // 🧪 LISTENER DE TESTE: Resposta de teste
    connection.on("TestResponse", function (data) {
        console.log('🧪 Resposta de teste:', data);
    });

    // 🔄 EVENTO: Reconexão
    connection.onreconnected(function (connectionId) {
        console.log('🔄 Reconectado com ID:', connectionId);
        // Rejoinar grupos se necessário
        connection.invoke("JoinAtendentesGroup");
    });

    // ❌ EVENTO: Falha na conexão
    connection.onclose(function (error) {
        console.log('❌ Conexão fechada:', error);
    });

    try {
        await connection.start();
        console.log('🔗 Conectado ao SignalR com sucesso!');

        // Entrar no grupo apropriado
        await connection.invoke("JoinAtendentesGroup");
        console.log('👥 Grupo joined com sucesso!');

        // Testar conexão
        await connection.invoke("TestConnection");
        console.log('🧪 Teste de conexão enviado!');

    } catch (err) {
        console.error("❌ Erro ao conectar ao SignalR:", err);

        // Tentar reconectar após 5 segundos
        setTimeout(async () => {
            console.log('🔄 Tentando reconectar...');
            await iniciarSignalRUsuario();
        }, 5000);
    }
}

function mostrarNotificacaoAtendimento(data) {
    // Criar notificação visual
    const notificacao = document.createElement('div');
    notificacao.className = 'notification-atendimento';
    notificacao.innerHTML = `
        <div class="notification-content">
            <h4>🎉 Atendimento Aceito!</h4>
            <p>${data.mensagem || 'Seu atendimento foi aceito!'}</p>
            <p><strong>Atendente:</strong> ${data.atendenteId}</p>
            <button onclick="this.parentElement.parentElement.remove()">✖</button>
        </div>
    `;

    // Adicionar estilos
    notificacao.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: #4CAF50;
        color: white;
        padding: 20px;
        border-radius: 8px;
        box-shadow: 0 4px 8px rgba(0,0,0,0.2);
        z-index: 9999;
        max-width: 300px;
        animation: slideIn 0.3s ease-out;
    `;

    document.body.appendChild(notificacao);

    // Remover automaticamente após 10 segundos
    setTimeout(() => {
        if (notificacao.parentElement) {
            notificacao.remove();
        }
    }, 10000);

    // Mostrar alerta também
    alert(`✅ Seu atendimento foi aceito por: ${data.atendenteId}`);                                   
}

function exibirMensagemNoChat(mensagem) {
    const chatMessages = document.getElementById('chat-messages');
    if (!chatMessages) return;

    const mensagemDiv = document.createElement('div');
    mensagemDiv.className = 'chat-message bot-message';
    mensagemDiv.innerHTML = `
        <strong>Atendente:</strong> ${mensagem.conteudo}
        <small>${new Date(mensagem.dataEnvio).toLocaleTimeString()}</small>
    `;

    chatMessages.appendChild(mensagemDiv);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

function getCurrentUserId() {
    debugger
    // Função para obter o ID do usuário atual
    // Você pode implementar isso baseado em como identifica o usuário
    // Por exemplo, se estiver em um campo oculto ou cookie
    return document.querySelector('[name="userId"]')?.value ||
        document.querySelector('#userId')?.value ||
        'usuario-atual'; // fallback
}

// Adicionar CSS para animação
const style = document.createElement('style');
style.textContent = `
    @keyframes slideIn {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
    
    .notification-atendimento {
        font-family: Arial, sans-serif;
    }
    
    .notification-content {
        position: relative;
    }
    
    .notification-content button {
        position: absolute;
        top: 5px;
        right: 5px;
        background: none;
        border: none;
        color: white;
        cursor: pointer;
        font-size: 16px;
    }
`;
document.head.appendChild(style);