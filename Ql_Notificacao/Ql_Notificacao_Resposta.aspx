<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Resposta.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Resposta" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">Lista de Setores que responderam a Notificação
                    </td>
            </tr>
            </table>
            </br>
                <table border="0" style="width: 100%;">
                    <tr>
                        <td>
                            <asp:GridView CssClass="gridview" ID="GridViewData" runat="server" BackColor="White" EmptyDataText="Sem registros para a pesquisa." BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" EnableModelValidation="True" AutoGenerateColumns="false">

                                <Columns>
                                    <asp:BoundField HeaderText="Id" DataField="ID_NOTIFICACAO" ItemStyle-Width="60px" Visible="false" />

                                    <asp:BoundField HeaderText="Id"
                                    DataField="NR_NOTIFICACAO"
                                    Visible="true"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="30px"/>

                                    <asp:BoundField HeaderText="Notificação"
                                        DataField="CD_PROCEDENTE"                                        
                                        ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-Width="10px" />


                                    <asp:BoundField HeaderText="Nome do Usuário" DataField="DS_NOME" ItemStyle-Width="200px" />
                                    <asp:BoundField HeaderText="Setor" DataField="ds_Setor_notificado" ItemStyle-Width="200px" />
                                    <asp:BoundField HeaderText="Setor Notificado"
                                        DataField="CD_SETOR_NOTIFICADO"                                        
                                        Visible="false"
                                        />
                                    <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:ImageButton
                                                runat="server"
                                                ID="bt_editar"
                                                OnClick="bt_visualizar_Click"
                                                ImageUrl="Images/visualizar.png"
                                                CommandArgument='<%# Eval("ID_NOTIFICACAO") + ";" + Eval("CD_SETOR_NOTIFICADO") + ";" + Eval("CD_PROCEDENTE") %>' 
                                            />                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
        </br>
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
