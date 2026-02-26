<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Altera_Senha.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Altera_Senha" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <script>
        function ValidaForm() {

            if (document.getElementById('tx_senha_atual').value.trim() == '') {
                alert('Informe a senha atual!');
                document.getElementById('tx_senha_atual').focus();
                return false;
            }
            else if (document.getElementById('tx_nova_senha').value.trim() == '') {
                alert('Informe a nova senha!');
                document.getElementById('tx_nova_senha').focus();
                return false;
            }
            else if (document.getElementById('tx_nova_senha_confirma').value.trim() == '') {
                alert('Informe a confirmação da nova senha!');
                document.getElementById('tx_nova_senha_confirma').focus();
                return false;
            }
            else if (document.getElementById('tx_nova_senha').value.trim() != document.getElementById('tx_nova_senha_confirma').value.trim()) {
                alert('Confirmação é diferente da nova senha informada!');
                document.getElementById('tx_nova_senha_confirma').focus();
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">Alterar Senha de Usuário
                    </td>
                </tr>
            </table>
            </br>
            <table border="0" style="width: 100%;" class="tdMenu">
                <tr>
                    <td>Senha atual:</td>
                    <td>
                        <asp:TextBox ID="tx_senha_atual" TextMode="Password" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Nova senha:</td>
                    <td>
                        <asp:TextBox ID="tx_nova_senha" TextMode="Password" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width:20%">Confirme a Nova senha:</td>
                    <td>
                        <asp:TextBox ID="tx_nova_senha_confirma" TextMode="Password" runat="server"></asp:TextBox>
                    </td>
                </tr>
            </table>
            </br>
            <table>
                <tr>
                    <td>
                        <asp:Button ID="bt_enviar" CssClass="Botao" runat="server" Text="Atualizar" OnClientClick="return ValidaForm();" OnClick="bt_enviar_Click" />
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
