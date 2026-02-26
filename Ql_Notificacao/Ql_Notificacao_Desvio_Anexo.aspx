<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Desvio_Anexo.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Desvio_Anexo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <style>
    .auto-style7 {
            width: 84px;
    }
    .filesList a {
        color:black        
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>

            <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">Lista de anexos para essa  Notificação"
                    </td>
                </tr>
                <tr></tr>
            </table>


            <table border="0" style="width: 100%;">
                <tbody>
                    <tr>

                        <%--ANEXOS--%>
                        <td style="color: black;" class="auto-style7">Anexo:</td>

                        <td>                            
                            <div id="filesList" class="filesList" runat="server"></div>
                        </td>

                        <td>&nbsp;</td>

                    </tr>
                    <tr></tr>
                </tbody>
            </table>

            <table>
                <tr>
                    <td>
                        <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
