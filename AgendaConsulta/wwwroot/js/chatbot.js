document.addEventListener('DOMContentLoaded', async () => {
    // Obtenha o sessaoId dinamicamente do campo hidden
    let sessaoId = document.getElementById('sessaoId')?.value || null;
    let atendimentoHumano = false;

    const chatMessages = document.getElementById('chat-messages');
    const sendButton = document.getElementById('send-button');
    const chatInput = document.getElementById('chat-input');

    // Função para exibir mensagem no chat
    function exibirMensagem(autor, texto) {
        const msgDiv = document.createElement('div');
        msgDiv.className = autor === 'Você' ? 'chat-message user-message' : 'chat-message bot-message';
        msgDiv.innerHTML = `<div class="message-content"><strong>${autor}:</strong> ${texto}</div>`;
        chatMessages.appendChild(msgDiv);
        chatMessages.scrollTop = chatMessages.scrollHeight;
    }

    // SignalR
    let connection = new signalR.HubConnectionBuilder()
        .withUrl("/atendimentoHub")
        .withAutomaticReconnect()
        .build();

    // Eventos SignalR
    connection.on("EntrouNaFila", (data) => {
        exibirMensagem("Sistema", data.mensagem);
        // Atualiza o campo hidden com o sessaoId recebido
        if (data.sessaoId) {
            document.getElementById('sessaoId').value = data.sessaoId;
            sessaoId = data.sessaoId;
            // Dispara evento customizado para integração
            const evt = new CustomEvent('EntrouNaFila', { detail: { sessaoId: data.sessaoId } });
            document.dispatchEvent(evt);
        }
    });

    connection.on("AtendimentoIniciado", (data) => {
        exibirMensagem("Sistema", data.mensagem);
        atendimentoHumano = true;
        // Opcional: desabilitar bot UI, mostrar aviso, etc.
    });

    connection.on("MensagemRecebida", (mensagem) => {
        const autor = mensagem.remetente === 0 ? "Atendente" : "Você";
        exibirMensagem(autor, mensagem.conteudo);
    });

    connection.on("ConexaoEstabelecida", (info) => {
        console.log("Conexão estabelecida:", info);
    });

    // Inicializa conexão e entra na sessão
    async function iniciarConexao() {
        try {
            await connection.start();
            console.log("Conectado ao SignalR");      
            if (sessaoId) {
                await connection.invoke("EntrarSessao", sessaoId);
            }
        } catch (err) {
            console.error("Erro ao conectar:", err);
            setTimeout(iniciarConexao, 5000);
        }
    }

    connection.onclose(() => {
        console.log("Conexão fechada. Tentando reconectar...");
        iniciarConexao();
    });

    await iniciarConexao();

    // Envio de mensagem para o bot
    sendButton.addEventListener('click', sendMessage);
    chatInput.addEventListener('keypress', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            sendMessage();
        }
    });

    function sendMessage() {
        const message = chatInput.value.trim();
        if (!message) return;
        exibirMensagem('Você', message);
        chatInput.value = '';

        if (atendimentoHumano && sessaoId) {
            // Envia mensagem para o atendente via endpoint humano
            fetch('/Atendimento/EnviarMensagem', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    sessaoId: sessaoId,
                    conteudo: message,
                    remetente: 0 // Usuario
                })
            })
            .then(res => {
                if (!res.ok) throw new Error('Erro ao enviar mensagem ao atendente');
            })
            .catch(err => {
                exibirMensagem('Sistema', 'Erro ao enviar mensagem ao atendente.');
            });
        } else {
            // Envia mensagem para o bot normalmente
            fetch('/ChatBot/GetResponse?message=' + encodeURIComponent(message) + (sessaoId ? ('&sessaoId=' + sessaoId) : ''))
                .then(res => res.text())
                .then(data => {
                    // Insere a resposta do bot
                    const botMsg = document.createElement('div');
                    botMsg.innerHTML = data;
                    chatMessages.appendChild(botMsg);
                    chatMessages.scrollTop = chatMessages.scrollHeight;

                    // NOVO: Atualiza o sessaoId se existir no HTML retornado
                    const waitingDiv = botMsg.querySelector('.chat-waiting');
                    if (waitingDiv && waitingDiv.dataset.sessao) {
                        document.getElementById('sessaoId').value = waitingDiv.dataset.sessao;
                        sessaoId = waitingDiv.dataset.sessao;
                        // Se já estiver conectado ao SignalR, entre no grupo da sessão
                        if (connection && connection.state === 'Connected') {
                            connection.invoke('EntrarSessao', sessaoId);
                        }
                    }
                })
                .catch(err => {
                    exibirMensagem('Bot', 'Erro ao conectar com o servidor.');
                });
        }
    }
});