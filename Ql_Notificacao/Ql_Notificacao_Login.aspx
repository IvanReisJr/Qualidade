<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Login.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <script>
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
    </script>
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
        </div>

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
                <td align="left" valign="middle" style="height: 40px; color: #A74660; font-size: 12pt; font-weight: bold">
                    <div style="margin-top: 25px; margin-left: 25px;"><u>&nbsp;Log In&nbsp;</u></div>
                </td>
            </tr>
            <tr>
                <td align="left" valign="middle" style="color: #A74660; font-size: 11pt;">
                    <div style="margin-top: 25px; margin-left: 25px;">
                        Digite seu nome de usuário e senha.<br />
                        Caso você não tenha uma conta, entre em contato com a TI.
                    </div>
                </td>
            </tr>

            <tr>
                <td align="left" valign="middle" style="width: 80%;">
                    <div style="margin-top: 25px; margin-left: 25px;">
                        <fieldset style="margin-top: 25px; width: 350px; height: 180px;">
                            <legend style="color: #A74660; font-size: 11pt; font-weight: 600">Informações da Conta</legend>
                            <table border="0" cellpadding="0" cellspacing="0" style="margin: 20px">
                                <tr>
                                    <td style="color: #A74660; font-size: 10pt">Usuário:</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="tx_login" CssClass="TextBox" runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td style="color: #A74660; font-size: 10pt">Senha:</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="tx_senha" CssClass="TextBox" TextMode="Password" runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td align="right" valign="bottom" style="height: 40px">
                                        <asp:Button ID="bt_enviar" CssClass="Botao" runat="server" Text="Entrar"
                                            OnClientClick="javascript:return ValidaLogin()" OnClick="bt_enviar_Click" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="height: 200px;"></td>
            </tr>
        </table>
    </form>
</body>
</html>
