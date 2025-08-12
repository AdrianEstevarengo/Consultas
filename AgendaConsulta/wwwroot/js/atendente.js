let connection = null;
let currentSessionId = null;
let conversations = {};
let isConnected = false;

document.addEventListener('DOMContentLoaded', async function () {
    await iniciarSignalRAtendente();
    await loadConversations();
    setInterval(loadConversations, 30000); // Atualiza a cada 30s
});

async function iniciarSignalRAtendente() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/atendimentoHub")
        .withAutomaticReconnect()
        .build();

    // ✅ LISTENERS DO ATENDENTE
    connection.on("NovasolicitacaoAtendimento", function (filaItem) {
        console.log("🆕 Nova solicitação:", filaItem);
        loadConversations(); // Recarrega a lista
    });

    connection.on("MensagemRecebida", function (mensagem) {
        if (currentSessionId === mensagem.sessaoChatId) {
            addMessageToChat(mensagem);
        }
        updateConversationPreview(mensagem);
    });

    connection.on("AtendimentoEncerrado", function (sessaoId) {
        if (currentSessionId === sessaoId) {
            showEmptyState();
        }
        loadConversations();
    });

    try {
        await connection.start();
        await connection.invoke("JoinAtendentesGroup");
        isConnected = true;
        console.log("🔗 Conectado ao SignalR como atendente.");
    } catch (err) {
        console.error("Erro ao conectar SignalR:", err);
    }
}

function updateConnectionStatus(status, message) {
    const statusEl = document.getElementById('connectionStatus');
    statusEl.className = `connection-status ${status}`;
    statusEl.innerHTML = `<i class="bi bi-wifi"></i> ${message}`;

    if (status === 'connected') {
        setTimeout(() => {
            statusEl.style.display = 'none';
        }, 3000);
    } else {
        statusEl.style.display = 'block';
    }
}

function updateNotificationCount() {
    const badge = document.getElementById('notificationBadge');
    const items = document.querySelectorAll('.conversation-item');

    let unreadCount = 0;

    items.forEach(item => {
        const status = item.querySelector('.conversation-status');
        if (status && status.textContent.trim().toLowerCase() === 'aguardando') {
            unreadCount++;
        }
    });

    if (unreadCount > 0) {
        badge.innerText = unreadCount;
        badge.style.display = 'inline-block';
    } else {
        badge.innerText = '0';
        badge.style.display = 'none';
    }
}

async function loadConversations() {

    try {
        const response = await fetch('/Atendimento/ObterFilaAtendimento');
        if (!response.ok) throw new Error('Erro ao carregar conversas');

        const filaItens = await response.json();
        renderConversations(filaItens);
        updateNotificationCount();
    } catch (error) {
        console.error('Erro ao carregar conversas:', error);
        showError('Erro ao carregar conversas. Tente novamente.');
    }
}

function renderConversations(filaItens) {
    const listContainer = document.getElementById('conversationsList');

    if (filaItens.length === 0) {
        listContainer.innerHTML = `
                     <div class="empty-state" style="padding: 2rem; text-align: center; color: #64748b;">
                         <div style="font-size: 2rem; margin-bottom: 1rem;">📭</div>
                         <h4>Nenhuma conversa na fila</h4>
                         <p>Aguardando novas solicitações de atendimento</p>
                     </div>`;
        return;
    }

    listContainer.innerHTML = '';

    filaItens.forEach(item => {
        const conversationEl = createConversationElement(item);
        // duplo-clique abre também:
        conversationEl.ondblclick = () => selectConversation(item.id);

        listContainer.appendChild(conversationEl);
        conversations[item.id] = item;
    });

}

function createConversationElement(item) {
    const div = document.createElement('div');
    div.className = `conversation-item ${item.status === 'Aguardando' ? 'unread' : ''}`;
    div.setAttribute('data-id', item.id);
    div.onclick = () => selectConversation(item.id);
    div.ondblclick = () => selectConversation(item.id);

    const lastMessage = item.sessaoChat?.mensagens?.slice(-1)[0];
    const preview = lastMessage ? lastMessage.conteudo : item.motivoSolicitacao;
    const time = formatTime(item.dataSolicitacao || new Date());
    const statusClass = item.status ? item.status.toLowerCase() : 'desconhecido';

    div.innerHTML = `
        <div class="conversation-header">
            <div class="conversation-user">${item.usuarioNome || 'Usuário'}</div>
            <div class="conversation-time">${time}</div>
        </div>
        <div class="conversation-preview">${preview}</div>
        <span class="conversation-status status-${statusClass}">${getStatusText(item.status)}</span>
        ${item.status === 'Aguardando'
            ? `<button class="btn btn-sm btn-primary mt-2 btn-aceitar" 
                      data-fila-id="${item.id}" 
                      onclick="event.stopPropagation(); aceitarAtendimento('${item.id}')">
                        Aceitar
                   </button>`
            : ''
        }
    `;

    return div;
}


// Função para selecionar conversa
async function selectConversation(filaId) {

    const conversation = conversations[filaId];
    if (!conversation) return;

    // Marcar como ativa
    document.querySelectorAll('.conversation-item').forEach(item => {
        item.classList.remove('active');
    });

    const selectedItem = document.querySelector(`[data-id="${filaId}"]`);
    if (selectedItem) {
        selectedItem.classList.add('active');
        selectedItem.classList.remove('unread');
    }

    // Definir sessão atual
    currentSessionId = conversation.sessaoChatId;

    // Atualizar header do chat
    updateChatHeader(conversation);

    // Carregar mensagens
    await loadMessages(conversation.sessaoChatId);

    // Mostrar área do chat
    document.getElementById('chatHeader').style.display = 'block';
    document.getElementById('chatInputArea').style.display = 'block';
    document.getElementById('emptyState').style.display = 'none';
    document.getElementById('encerrarBtn').style.display =
        conversation.status === 'EmAtendimento' ? 'block' : 'none';
}

function updateChatHeader(conversation) {
    const userAvatar = document.getElementById('userAvatar');
    const userName = document.getElementById('userName');
    const userStatus = document.getElementById('userStatus');

    const initials = (conversation.usuarioNome || 'U').split(' ').map(n => n[0]).join('').toUpperCase();
    userAvatar.textContent = initials;
    userName.textContent = conversation.usuarioNome || 'Usuário';
    userStatus.textContent = `${getStatusText(conversation.status)} • ${conversation.motivoSolicitacao}`;
}

async function loadMessages(sessaoId) {
    try {
        debugger;
        const response = await fetch(`/Atendimento/ObterMensagens?sessaoId=${sessaoId}`);
        if (!response.ok) throw new Error('Erro ao carregar mensagens');

        const mensagens = await response.json();
        renderMessages(mensagens);
    } catch (error) {
        console.error('Erro ao carregar mensagens:', error);
        showError('Erro ao carregar mensagens.');
    }
}

// Renderizar mensagens no chat
function renderMessages(mensagens) {
    const messagesContainer = document.getElementById('chatMessages');
    messagesContainer.innerHTML = '';

    mensagens.forEach(msg => addMessageToChat(msg));

    // Scroll para última mensagem
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

// Adicionar mensagem individual ao chat
function addMessageToChat(mensagem) {
    const messagesContainer = document.getElementById('chatMessages');
    const messageEl = document.createElement('div');
    messageEl.className = `message ${mensagem.remetente.toLowerCase()}`;

    const avatar = getAvatarText(mensagem.remetente);
    const time = formatTime(mensagem.dataEnvio);

    messageEl.innerHTML = `
                 <div class="message-avatar">${avatar}</div>
                 <div class="message-content">
                     <div class="message-text">${escapeHtml(mensagem.conteudo)}</div>
                     <div class="message-time">${time}</div>
                 </div>
             `;

    messagesContainer.appendChild(messageEl);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

// Enviar mensagem
async function sendMessage() {
    const input = document.getElementById('messageInput');
    const message = input.value.trim();

    if (!message || !currentSessionId) return;

    try {
        const response = await fetch('/Atendimento/EnviarMensagem', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                sessaoId: currentSessionId,
                conteudo: message
            })
        });

        if (!response.ok) throw new Error('Erro ao enviar mensagem');

        // Limpar input
        input.value = '';
        input.style.height = 'auto';

        // A mensagem será adicionada via SignalR quando retornar do servidor

    } catch (error) {
        console.error('Erro ao enviar mensagem:', error);
        showError('Erro ao enviar mensagem. Tente novamente.');
    }
}

async function encerrarAtendimento() {
    if (!currentSessionId) return;
    if (!confirm('Tem certeza que deseja encerrar este atendimento?')) return;

    try {
        const response = await fetch('/Atendimento/EncerrarAtendimento', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ sessaoId: currentSessionId })
        });

        if (!response.ok) throw new Error('Erro ao encerrar atendimento');

        showNotification('Atendimento encerrado com sucesso!');
        showEmptyState();
        loadConversations();
    } catch (error) {
        console.error('Erro ao encerrar atendimento:', error);
        showError('Erro ao encerrar atendimento. Tente novamente.');
    }
}

function showEmptyState() {
    currentSessionId = null;
    document.getElementById('chatHeader').style.display = 'none';
    document.getElementById('chatInputArea').style.display = 'none';
    document.getElementById('emptyState').style.display = 'flex';
}

function filterConversations(filter) {
    document.querySelectorAll('.filter-tab').forEach(tab => tab.classList.remove('active'));
    event.target.classList.add('active');

    const conversations = document.querySelectorAll('.conversation-item');
    conversations.forEach(conv => {
        const status = conv.querySelector('.conversation-status');
        const statusClass = status.className;

        if (filter === 'all') {
            conv.style.display = 'block';
        } else if (filter === 'fila' && statusClass.includes('status-aguardando')) {
            conv.style.display = 'block';
        } else if (filter === 'atendimento' && statusClass.includes('status-atendimento')) {
            conv.style.display = 'block';
        } else if (filter === 'encerrada' && statusClass.includes('status-encerrada')) {
            conv.style.display = 'block';
        } else {
            conv.style.display = 'none';
        }
    });
}

// Atualizar preview da conversa quando nova mensagem chegar
function updateConversationPreview(mensagem) {
    const conversationItem = document.querySelector(`[data-id="${mensagem.filaId}"]`);
    if (conversationItem) {
        const preview = conversationItem.querySelector('.conversation-preview');
        if (preview) {
            preview.textContent = mensagem.conteudo.substring(0, 50) + '...';
        }
    }
}

// Funções auxiliares
function getAvatarText(remetente) {
    return remetente === 'Usuario' ? 'U' : 'A';
}

function formatTime(dateString) {
    const date = new Date(dateString);
    return date.toLocaleTimeString('pt-BR', {
        hour: '2-digit',
        minute: '2-digit'
    });
}
function getStatusText(status) {
    if (!status) return 'Desconhecido';

    switch (status.toLowerCase()) {
        case 'aguardando':
            return 'Aguardando';
        case 'ematendimento':
            return 'Em Atendimento';
        case 'encerrada':
            return 'Encerrada';
        default:
            return status;
    }
}
function showNotification(message) {
    alert(message); // substitua isso por um modal ou toast, se quiser algo mais elegante
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function showError(message) {
    // Implementar notificação de erro
    console.error(message);
}

$(document).on('click', '.btn-aceitar', function (event) {
    event.preventDefault();   // Impede comportamento padrão
    event.stopPropagation();  // Evita que clique suba para o .conversation-item

    const filaId = $(this).data('fila-id');
    console.log('Clique detectado via jQuery - Fila ID:', filaId);
    aceitarAtendimento(filaId);
});

async function aceitarAtendimento(filaId) {
    if (!filaId) return console.error('filaId não encontrado');

    try {
        const formData = new URLSearchParams();
        formData.append('filaId', filaId);
        const response = await fetch('/Atendimento/AceitarAtendimento', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: formData.toString()
        });

        if (!response.ok) throw new Error('Erro ao aceitar atendimento');

        await loadConversations();
        selectConversation(filaId);
        showNotification('Atendimento aceito com sucesso!');
    } catch (error) {
        console.error('Erro ao aceitar atendimento:', error);
        showError('Erro ao aceitar atendimento. Tente novamente.');
    }
}