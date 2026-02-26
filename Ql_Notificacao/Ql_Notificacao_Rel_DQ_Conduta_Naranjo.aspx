<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_DQ_Conduta_Naranjo.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_DQ_Conduta_Naranjo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="Grid.js" type="text/javascript"></script>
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

            alert('Concluído, Obrigado!');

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

        .tddesfecho {
            text-align: center;
        }

        .auto-style9 {
            color: black;
            width: 398px;
        }

        .auto-style16 {
            width: 289px;
        }

        .auto-style17 {
            width: 12px;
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

        @page { 
        size: landscape;
        margin: 9mm 0mm 0mm 0mm;
        }

        .auto-style23 {
            width: 289px;
            height: 38px;
        }

        .auto-style25 {
            width: 61px;
        }

        .auto-style26 {
            width: 5px;
        }

        .auto-style27 {
            width: 446px;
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
        <table border="0" cellpadding="0" cellspacing="0" id="Table1" style="width: 100%; height: 50%;" class="MainTable">
            <tr>
                <td colspan="3" style="text-align: center; height:50px;background-color:#A74660; ">
                   <%-- <td colspan="3" style="text-align: center;" class="Cabecalho">--%>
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
                    <asp:TextBox ID="Dt_Recebimento" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    <%--<asp:TextBox ID="TextBox1" Class="datepicker" runat="server" Width="90px" OnTextChanged="Dt_Recebimento_TextChanged"></asp:TextBox>--%>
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
                        <asp:CheckBox ID="Ch_Analise" runat="server" Text="&nbsp; Análise interna:&nbsp;" Enabled="false" />
                    </span>
                    <asp:TextBox ID="Dt_Analise" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                </td>

            </tr>
            <tr>

                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_distribuidor" runat="server" Text="&nbsp; Notificado ao Fornecedor/distribuidor" Enabled="false" />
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
                        <asp:TextBox ID="Dt_distribuidor" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    </span>
                </td>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="Tx_distribuidor_nome" runat="server" Width="98%" Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td class="auto-style9">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Anvisa" runat="server" Text="&nbsp;  Notificado à ANVISA:&nbsp;" Enabled="false" />
                    </span>
                    <asp:TextBox ID="Dt_Anvisa" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                </td>

            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Recolhimento" runat="server" Text="&nbsp; Recolhimento do material/equipamento: " Enabled="false" /></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Perinatal" runat="server" Text="&nbsp;Perinatal " Enabled="false" /></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Fornecedor" runat="server" Text="&nbsp; pelo Fornecedor " Enabled="false" /></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Anvisa" runat="server" Text="&nbsp;Pela Anvisa " Enabled="false" /></span>
                    <span class="Largura1"></span>
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;Quantidade:&nbsp;
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Quantidade" runat="server" MaxLength="6" Width="4%" Enabled="false"></asp:TextBox>
                    </span>
                </td>
            </tr>
        </table>


        <table border="0" style="width: 100%">
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Analise_Lab" runat="server" Text="&nbsp;  Envio para Análise Laboratorial, se produto&nbsp;&nbsp;&nbsp;" Enabled="false" />
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Analise_Lab" runat="server" Width="300px" MaxLength="43" Enabled="false"></asp:TextBox>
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
                        <%--<asp:TextBox ID="Tx_Desfecho" runat="server"
                            TextMode="multiline" Rows="2" CssClass="textarea"
                            Width="99%"
                            onpaste="return false;" Enabled="false"></asp:TextBox>--%>

                        <asp:TextBox ID="Tx_Desfecho" runat="server"
                            TextMode="multiline" Rows="15" CssClass="textarea"
                            Width="99%"  MaxLength="555" Enabled="false"></asp:TextBox>
                    </td>

                </tr>
            </table>
        </div>

        <%--Naranjo--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Naranjo" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>


        <div>
            <table border="1" style="width: 100%">
                <%--Linha 1--%>
                <tr>
                    <td style="width: 372px"></td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_1" runat="server" Width="132px" MaxLength="19" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_2" runat="server" Width="132px" MaxLength="19" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_3" runat="server" Width="132px" MaxLength="19" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_4" runat="server" Width="132px" MaxLength="19" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_5" runat="server" Width="132px" MaxLength="19" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <%--Linha 1--%>
                <tr>
                    <td style="color: black;" class="auto-style16">1.Existem notificações conclusivas sobre esta reação?</td>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_1_1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_1_2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_1_3" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_1_4" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_1_5" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 2--%>
                <tr>
                    <td style="color: black;" class="auto-style16">2.A reação apareceu após a administraçãodo farmaco?</td>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_2_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_2_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_2_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_2_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_2_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 3--%>
                <tr>
                    <td style="color: black;" class="auto-style16">3.A reação melhorou quando o farmaco foi suspenso?</td>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_3_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_3_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_3_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_3_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_3_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 4--%>
                <tr>
                    <td style="color: black;" class="auto-style16">4.A reação reapareceu quando da sua re-admninistração ?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_4" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_4_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_4_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_4_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_4_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_4_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 5--%>
                <tr>
                    <td style="color: black;" class="auto-style16">5.Existem causas Alternativas (até mesmo outro farmaco)?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_5" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_5_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_5_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_5_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_5_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_5_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 6--%>
                <tr>
                    <td style="color: black;" class="auto-style16">6.A reação reaparece com a introduçãode um placebo?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_6" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_6_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_6_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_6_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_6_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_6_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>


                <%--Linha 7--%>
                <tr>
                    <td style="color: black;" class="auto-style16">7.A concentração plasmática está em nível tóxico?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_7" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_7_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_7_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_7_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_7_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_7_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 8--%>
                <tr>
                    <td style="color: black;" class="auto-style16">8.A reação aumentou com dose maior ou reduziu com dose menor?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_8" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_8_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_8_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_8_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_8_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_8_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 9--%>
                <tr>
                    <td style="color: black;" class="auto-style16">9.O paciente já experimentou semelhante reação anteriormente com medicamentos de mesmo fármaco?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_9" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_9_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_9_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_9_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_9_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_9_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 10--%>
                <tr>
                    <td style="color: black;" class="auto-style16">10.A reação  foi confirmada por qualquer evidência objetiva?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_10" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_10_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_1_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_10_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_2_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width: 80px">
                        <asp:DropDownList ID="dl_resposta_10_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_3_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_10_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_4_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                        <asp:DropDownList ID="dl_resposta_10_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_5_SelectedIndexChanged" Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>

                </tr>
            </table>
        </div>

        <%--SOMA--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="width: 375px"></td>

                    <td style="width: 136px">
                        <asp:TextBox ID="Tx_Soma_1" runat="server" Width="20px" ReadOnly="True" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="Tx_Soma_2" runat="server" Width="20px" ReadOnly="True" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="Tx_Soma_3" runat="server" Width="20px" ReadOnly="True" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="Tx_Soma_4" runat="server" Width="20px" ReadOnly="True" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="Tx_Soma_5" runat="server" Width="20px" ReadOnly="True" Enabled="false"></asp:TextBox>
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
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown" visible="False" />
                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" Visible="False" />
                </td>
            </tr>
        </table>

    </form>
</body>
</html>
