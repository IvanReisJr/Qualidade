<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Expirado.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Expirado" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="Grid.js" type="text/javascript"></script>

    <script type="text/javascript">
        function fechatudo() {
            var oMe = window.self;
            oMe.opener = window.self;
            oMe.close();
        }
    </script>

    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">Notificações
                    </td>
                </tr>
            </table>
            </br></br></br></br></br></br>
                <table border="0" style="width: 100%;"  align="center">
                    <tr>
                        <td>
                            <table align="center">
                                <tr>
                                    <td align="center" class="Mensagem">
                                        <asp:Literal ID="Lt_Mensagem" runat="server" Text=""></asp:Literal>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:Button ID="bt_ok" CssClass="Botao" runat="server" Text="Ok" Width="150" Height="40" Font-Size="Large" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
        </div>
    </form>
</body>
</html>