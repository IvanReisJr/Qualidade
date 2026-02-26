function MudaFrame(url) {
    if (url != "") {
        document.getElementById("FramePrincipal").src = url;
    }
}

function TrocaMenuTop(page) {
    if (!page) {
        page = 1;
    }
    window.open('gcpdt_menu.aspx?page=' + page, '_top');
}

function ExibeIdentificacaoMenu() {
    try{
        document.getElementById("td_menu").style.display = 'block';
    } catch (e) { }
}

function LogOut() {
    window.open("gcpdt_logout.aspx", "_self");
}

function ValidaLogin() {
    if (document.getElementById("tx_login").value.toString() == "") {
        alert("Informe o Login!");
        document.getElementById("tx_login").focus();
        return false;
    }
    if (document.getElementById("tx_senha").value.toString() == "") {
        alert("Informe a Senha!");
        document.getElementById("tx_senha").focus();
        return false;
    }
    return true;
}

function RedirecionaParaEdicao(telacadastro, id) {
    window.location = telacadastro + '.aspx?id=' + id + '&nc=' + new Date().getTime();
    return false;
}

function ConfirmDelete(id) {
    return confirm("Deseja realmente excluir esse registro? Esta ação não poderá ser desfeita!");
}

function Confirma() {
    return confirm("Confirma o arquivamento dos dados?");
}

function ValidaForm() {

    if (document.getElementById('tx_nome').value.trim() == '') {
        alert('Informe o nome do Cargo!');
        document.getElementById('tx_nome').focus();
        return false;
    }
    else {
        return true;
    }
}