<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Usuario_Lista.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Usuario_Lista" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="Grid.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <style>
        .gridview {
            width: 100%;
            word-wrap: break-word;
            table-layout: auto;
        }
    </style>
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">Listar Usuário
                    </td>
                </tr>
            </table>
            </br>
                <table border="0" style="width: 100%;">
                    <tr>
                        <td class="tdMenu">
                            <table>
                                <tr>
                                    <td>Pesquisa por Nome:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="tx_pesquisa" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Button ID="bt_pesquisar" CssClass="Botao" runat="server" Text="Pesquisar" OnClick="bt_pesquisar_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="bt_limpar" CssClass="Botao" runat="server" Text="Limpar Pesquisa" OnClick="bt_limpar_Click" />
                                    </td>
                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    </td>
                                    <td>
                                        <asp:Button ID="bt_novo" CssClass="Botao" runat="server" Text="Novo" OnClick="bt_novo_Click" />
                                    </td>

                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:GridView CssClass="gridview" ID="GridViewData" runat="server" BackColor="White" 
                                EmptyDataText="Sem registros para a pesquisa." BorderColor="#CCCCCC" BorderStyle="None" 
                                BorderWidth="1px" CellPadding="3" EnableModelValidation="True" AutoGenerateColumns="false">
                                <EmptyDataRowStyle BackColor="White" Font-Bold="True" ForeColor="Black" />

                                <Columns>
                                    <asp:BoundField HeaderText="Id" DataField="id_login" Visible="false" ItemStyle-Width="60px" />
                                    <asp:BoundField HeaderText="Nome do Usuário" DataField="ds_nome" ItemStyle-Width="200px" />
                                    <asp:BoundField HeaderText="Login" DataField="ds_login" ItemStyle-Width="200px" />
                                    <asp:BoundField HeaderText="Nível de Permissão" DataField="ds_nivel_permissao" ItemStyle-Width="100px" />

                                    <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:ImageButton runat="server" ID="bt_editar" OnClientClick='<%# Eval("id_login","Javascript:return RedirecionaParaEdicao(\"Ql_Notificacao_Usuario\", \"{0}\");") %>' ImageUrl="Images/edit.png" />
                                            <asp:ImageButton runat="server" ID="bt_excluir" OnClientClick="return ConfirmDelete()" 
                                                ImageUrl="Images/delete.png" 
                                                CommandArgument='<%# Eval("id_login","{0}") %>' OnClick="ButtonDelete_Click" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>

                            </asp:GridView>
                        </td>
                    </tr>
                </table>

        </div>
    </form>
</body>
</html>
