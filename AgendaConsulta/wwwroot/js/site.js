// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function () {

    // Aplica a máscara de entrada no campo de processo
    $('.mascara-processo').inputmask({
        mask: "9999.999999/9999-99[[-C9]]"
    });

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/atendimentoHub")
        .build();

    connection.start().then(function () {
        connection.invoke("JoinAtendentesGroup");
    }).catch(function (err) {
        console.error(err.toString());
    });

    // Escutar novas solicitações
    connection.on("NovasolicitacaoAtendimento", function (filaItem) {
        adicionarItemFila(filaItem);
        mostrarNotificacao("Nova solicitação de atendimento");
    });


    function aceitarAtendimento(filaId) {
        fetch('/Atendimento/AceitarAtendimento', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ filaId: filaId })
        })
            .then(response => response.json())
            .then(data => {
                // Carregar conversa
                carregarConversa(filaId);
            });
    }
});