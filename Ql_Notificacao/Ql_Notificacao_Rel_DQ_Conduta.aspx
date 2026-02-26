<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_DQ_Conduta.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_DQ_Conduta" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title><script src="Grid.js" type="text/javascript"></script>
    <script src="Util.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="Css/jquery-ui-1.11.4.custom/jquery-ui.css" />
    <script src="scripts/jquery-1.11.3.min.js"></script>
    <script src="Css/jquery-ui-1.11.4.custom/jquery-ui.js"></script>

    <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
        }
    </script>

    <script type="text/javascript">

        function ValidaForm() {
            if (document.getElementById('Dt_Recebimento').value.trim() == '') {
                alert('Atenção: Data do Recebimento da Notificação é obrigatório!');
                document.getElementById('Dt_Recebimento').focus();
                return false;
            }

            //Ch_Analise Dt_Analise            
            if (document.getElementById('Ch_Analise').checked == false) {
                if (document.getElementById('Dt_Analise').value.trim() != '') {
                    alert('Atenção: Para ter a data em Análise interna, o mesmo tem que estar clicado!');
                    document.getElementById('Ch_Analise').focus();
                    return false;
                }
            }

            //Ch_distribuidor Dt_distribuidor
            if (document.getElementById('Ch_distribuidor').checked == false) {
                if (document.getElementById('Dt_distribuidor').value.trim() != '') {
                    alert('Atenção: Para ter a data em Notificado ao Fornecedor/distribuidor, o mesmo tem que estar clicado!');
                    document.getElementById('Ch_distribuidor').focus();
                    return false;
                }
            }

            //Ch_Anvisa	 Dt_Anvisa
            if (document.getElementById('Ch_Anvisa').checked == false) {
                if (document.getElementById('Dt_Anvisa').value.trim() != '') {
                    alert('Atenção: Para ter a data em Notificado à ANVISA, o mesmo tem que estar clicado!');
                    document.getElementById('Ch_Anvisa').focus();
                    return false;
                }
            }


        }
    </script>


    <script>
        $(function () {
            $(".datepicker").datepicker({
                'setDate': new Date(),
                dateFormat: 'dd/mm/yy',
                dayNames: ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado', 'Domingo'],
                dayNamesMin: ['D', 'S', 'T', 'Q', 'Q', 'S', 'S', 'D'],
                dayNamesShort: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb', 'Dom'],
                monthNames: ['Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho', 'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'],
                monthNamesShort: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez']
            });
            $('#Tx_Desfecho').keydown(limitTextareaLine);
        });

        $(document).ready(function () {
            var MaxLength = 250;
            $('#Tx_Desfecho').keypress(function (e) {
                if ($(this).val().length >= MaxLength) {
                    e.preventDefault();
                }
            });
        });

        function limitTextareaLine(e) {
            if (e.keyCode == 13 && $(this).val().split("\n").length >= $(this).attr('rows')) {
                return false;
            }
        }
    </script>




    <style type="text/css">
        .textarea {
            resize: none;
        }

        .auto-style1 {
            color: black;
            width: 747px;
        }

        .auto-style5 {
            color: black;
            width: 541px;
        }

        .auto-style8 {
            width: 49px;
        }

        .tddesfecho {
            text-align: center;
        }

        .auto-style9 {
            color: black;
            width: 398px;
        }

        .auto-style11 {
            width: 171px;
            height: 32px;
        }

        .auto-style13 {
            width: 16%;
        }

        .auto-style15 {
            width: 144px;
        }

        .auto-style16 {
            width: 115px;
        }

        .auto-style17 {
            width: 12px;
        }

        .auto-style19 {
            width: 37%;
        }

        .auto-style22 {
            width: 34%;
        }

        #Fase3 {
            border: 1px;
            width: 100%;
        }

        @media print {
            #Fase3 {
                margin-top: 200px;
            }
        }

        .auto-style23 {
            width: 115px;
            height: 38px;
        }

        .auto-style24 {
            color: black;
            width: 541px;
            height: 38px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div>
            <asp:ImageButton CssClass="btPrint" runat="server" ID="bt_imprimir"
                OnClientClick="Imprimir('bt_imprimir');"
                ImageUrl="Images/impressora1.png" ToolTip="Imprimir avaliação na impressora." />
        </div>

        </br>
        
        <table border="0" cellpadding="0" cellspacing="0" id="Table1" style="width: 100%; height: 100%;" class="MainTable">
            <tr>
                <%--<td colspan="3" style="text-align: center;" class="Cabecalho">--%>
                    <td colspan="3" style="text-align: center; height:50px;background-color:#A74660; ">
                    <table border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td width="30%">&nbsp;&nbsp;</td>
                            <td align="left" valign="middle" class="Titulo">
                                <asp:Literal ID="Literal_Titulo" runat="server"></asp:Literal>
                            </td>
                            <td width="30%">&nbsp;&nbsp;</td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td style="Width: 20%">
                    <asp:Label ID="Label20" runat="server" Text="Data do Recebimento da Notificação:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="Dt_Recebimento" Class="datepicker" runat="server" Width="90px" OnTextChanged="Dt_Recebimento_TextChanged"  Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <%--Conduta Imediata--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Conduta" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table border="0" style="width: 100%">
            <tr>
                <td class="auto-style9">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Analise" runat="server" Text="&nbsp; Análise interna:&nbsp;"  Enabled="false"/>
                    </span>
                    <asp:TextBox ID="Dt_Analise" Class="datepicker" runat="server" Width="90px"  Enabled="false"></asp:TextBox>
                </td>

            </tr>
            <tr>

                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_distribuidor" runat="server" Text="&nbsp; Notificado ao Fornecedor/distribuidor"  Enabled="false"/>
                    </span>

                </td>
                <td style="color: black; width: 50%">Nome completo do responsável: </td>
            </tr>
        </table>


        <table border="0" style="width: 100%">
            <tr>
                <td style="color: black; width: 50%">
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;Em:&nbsp;
                    </span>
                    <span>
                        <asp:TextBox ID="Dt_distribuidor" Class="datepicker" runat="server" Width="90px"  Enabled="false"></asp:TextBox>
                    </span>
                </td>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="Tx_distribuidor_nome" runat="server" Width="98%"  Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td class="auto-style9">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Anvisa" runat="server" Text="&nbsp;  Notificado à ANVISA:&nbsp;"  Enabled="false"/>
                    </span>
                    <asp:TextBox ID="Dt_Anvisa" Class="datepicker" runat="server" Width="90px"  Enabled="false"></asp:TextBox>
                </td>

            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Recolhimento" runat="server" Text="&nbsp; Recolhimento do material/equipamento: "  Enabled="false"/></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Perinatal" runat="server" Text="&nbsp;Perinatal "  Enabled="false" /></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Fornecedor" runat="server" Text="&nbsp; pelo Fornecedor "  Enabled="false" /></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Anvisa" runat="server" Text="&nbsp;Pela Anvisa "  Enabled="false" /></span>
                    <span class="Largura1"></span>
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;Quantidade:&nbsp;
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Quantidade" runat="server" MaxLength="6" Width="4%"  Enabled="false"></asp:TextBox>
                    </span>
                </td>
            </tr>
        </table>


        <table border="0" style="width: 100%">
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Analise_Lab" runat="server" Text="&nbsp;  Envio para Análise Laboratorial, se produto&nbsp;&nbsp;&nbsp;"  Enabled="false"/>
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Analise_Lab" runat="server" Width="300px" MaxLength="43"  Enabled="false"></asp:TextBox>
                    </span>
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;(nome do Laboratório)
                    </span>
                </td>
            </tr>
        </table>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="color: black;" class="auto-style17">Desfecho:</td>

                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Desfecho" runat="server"
                            TextMode="multiline" Rows="2" CssClass="textarea"
                            Width="99%"
                            onpaste="return false;"  Enabled="false"></asp:TextBox>
                    </td>

                </tr>
            </table>
        </div>
        </br>
        <%--Botões--%>
        <table>
            <tr>
                <td>
                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Cadastrar" onclick="bt_gravar_Click"
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown" Visible="False"/>
                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" Visible="False"/>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
