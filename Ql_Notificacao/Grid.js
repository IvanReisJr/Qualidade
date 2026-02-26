function RedirecionaParaEdicao(telacadastro, id) {
    window.location = telacadastro + '.aspx?id=' + id + '&nc=' + new Date().getTime();
    return false;
}

function ConfirmDelete(id) {
    return confirm("Deseja realmente excluir esse registro? Esta ação não poderá ser desfeita!");
}

function ConfirmaFinalizacao() {
    return confirm("Confirma finalização do checklist?");
}

function ConfirmaEnvio() {
    return confirm("Confirma o envio da notificação pata a Qualidade?");
}

