<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Menu.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Menu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="Grid.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <script>
        function MudaFrame(url) {
            if (url != "") {
                document.getElementById("FramePrincipal").src = url;
            }
        }

        function ExibeIdentificacaoMenu() {
            document.getElementById("td_menu").style.display = 'block';
        }

        function LogOut() {
            window.open("Ql_Notificacao_Logout.aspx", "_self");
        }

    </script>
    <style type="text/css">
        /*.auto-style1 {
            background-color: #E0E0E0;
            width: 1%;
        }*/
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table border="0" cellpadding="0" cellspacing="0" id="teste" style="width: 100%; height: 100%;" class="MainTable">
            <tr>
                <td colspan="2" style="text-align: center;" class="Cabecalho">

                    <table border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>&nbsp;&nbsp;</td>
                            <td align="left" valign="middle">
                                <img src="images/logo.png" alt="Perinatal - 20 Anos" width="100px" height="80px" />
                            </td>
                            <td>&nbsp;&nbsp;</td>
                            <td align="left" valign="middle" class="Titulo">
                                <asp:Literal ID="Literal_Titulo" runat="server"></asp:Literal>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td colspan="2" id="td_identificacao" class="tdMenu">&nbsp;&nbsp;
                    <table border="0">
                        <tr>
                            <td align="left" style="padding: 0px 3px 12px 3px;">
                                <asp:Literal ID="LiteralMenu" runat="server"></asp:Literal>
                            </td>
                            <td width="70%">&nbsp;&nbsp;
                            </td>
                            <td align="right" style="padding: 0px 3px 12px 3px;">
                                <asp:Literal ID="LiteralData" runat="server"></asp:Literal>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td id="td_menu" style="display: none" class="auto-style1">
                    <table align="center" valign="top">
                        <asp:Literal ID="LiteralOpcoes" runat="server"></asp:Literal>
                    </table>
                </td>

                <%--<td style="width: 80%; height: 100%;">--%>
                    <td style="width: 1300px; height: 100%;">
                    <iframe id="FramePrincipal" frameborder="0" style="width:100% ; height: 700px;" src="about:blank"></iframe>
                    <%--<iframe id="Iframe1" frameborder="0" style="width: 100%; height: 700px;" src="about:blank"></iframe>--%>
                    <%--<iframe id="Iframe1" frameborder="0" style="width: 100%; height: 700px;" src="about:blank"></iframe>--%>
                </td>
            </tr>
        </table>

        <div>
        </div>
    </form>
</body>
</html>
