<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Editar_Desvio_Qualidade.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Editar_Desvio_Qualidade" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function ValidaForm() {

            //if (document.getElementById('tx_nome').value.trim() == '') {
            //    alert('Informe o nome do Usuário!');
            //    document.getElementById('tx_nome').focus();
            //    return false;
            //}
            //else if (document.getElementById('tx_login').value.trim() == '') {
            //    alert('Informe o login do Usuário!');
            //    document.getElementById('tx_login').focus();
            //    return false;
            //}
            //else if (document.getElementById('tx_email').value.trim() == '') {
            //    alert('Informe o E-mail do Usuário!');
            //    document.getElementById('tx_email').focus();
            //    return false;
            //}
            //else if (document.getElementById('Ch_ResetaSenha').checked == true) {                
            //    alert('Senha ressetada para o padrão 123!');
            //    return true;
            //}

            //return true;
        }

        function HabilitaListaSetores() {
            //document.getElementById("tx_setores").disabled = true;
            //document.getElementById("dl_setores").style.display = "block";
        }

        function DesabilitaListaSetores() {

            //var lista1 = document.getElementById("dl_setores");

            //var ds_Setores;

            //ds_Setores = "";

            //for (var x = 0; x < lista1.length; x++) {
            //    if (lista1[x].selected == true) {
            //        ds_Setores = ds_Setores + lista1[x].text.trim() + ",";
            //    }

            //}

            //ds_Setores = ds_Setores.substring(0, ds_Setores.length - 1);

            //document.getElementById("tx_setores").disabled = false;
            //document.getElementById("tx_setores").value = ds_Setores;
            //document.getElementById("dl_setores").style.display = "none";

        }




    </script>
    <style type="text/css">
        .auto-style1 {
            width: 124px;
        }
    </style>
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">Edição Desvio de Qualidade
                    </td>
                </tr>
            </table>
            </br>
            <table border="0" style="width: 100%;" class="tdMenu">

                <tr><td></td></tr>

                <%--<tr>
                    <td class="auto-style1">Nome:
                    </td>
                    <td>
                        <asp:TextBox ID="tx_nome" runat="server" Width="300" MaxLength="40"></asp:TextBox>
                    </td>
                </tr>--%>
                <%--<tr>
                    <td class="auto-style1">Login:
                    </td>
                    <td>
                        <asp:TextBox ID="tx_login" runat="server" Width="300" MaxLength="20"></asp:TextBox>
                    </td>
                </tr>--%>
                <%--<tr>
                    <td class="auto-style1">E-mail:
                    </td>
                    <td>
                        <asp:TextBox ID="tx_email" runat="server" Width="300" MaxLength="80"></asp:TextBox>
                    </td>
                </tr>--%>

               
               <%-- <tr>
                    <td>Setores:
                    </td>
                    <td>
                        <asp:TextBox ID="tx_setores" runat="server" Width="700" onFocus="HabilitaListaSetores();"
                            ToolTip="Selecione na lista até 4 especialidades do médico. Utilize a tecla 'Ctrl' para marcar ou desmarcar quando houver mais de uma especialidade"
                            TabIndex="40"></asp:TextBox>
                    </td>
                </tr>--%>

                <%--<tr>
                    <td></td>
                    <td>
                        <asp:ListBox ID="dl_setores" Style="display: none;"
                            onBlur="DesabilitaListaSetores();" runat="server" Rows="10" Width="600"
                            SelectionMode="Multiple"
                            ToolTip="Selecione na lista até 4 especialidades do médico. Utilize a tecla 'Ctrl' para marcar ou desmarcar quando houver mais de uma especialidade."
                            TabIndex="41"></asp:ListBox>
                    </td>
                </tr>--%>
                
                
                <%--<tr>
                    <td></td>
                    <td>
                        <span class="Resp_Check" style="color:white">
                        <asp:CheckBox ID="Ch_ResetaSenha" runat="server" Text="Resetar Senha" /></span>
                    </td>
                </tr>--%>

                <tr>
                   <%-- <td>Nível de permissão:
                    </td>
                    <td>
                        <asp:DropDownList ID="dl_permissao" runat="server"></asp:DropDownList>
                    </td>--%>

                    <td>Tipo:</td>
                <td style="text-align: left; top: 2px; left: 257px;">
                    <asp:RadioButtonList ID="Rd_Tipo" runat="server"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1"> Queixa Técnica </asp:ListItem>
                        <asp:ListItem Value="2"> Reação Adversa</asp:ListItem>
                    </asp:RadioButtonList>
                </td>

                </tr>
            </table>
            </br>
            <table>
                <tr>
                    <td>
                        <asp:Button ID="bt_enviar" CssClass="Botao" runat="server" Text="Enviar"
                            OnClientClick="return ValidaForm();" OnClick="bt_enviar_Click"/>
                    </td>
                    <td>
                        <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
