<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_Desvio_Qualidade.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_Desvio_Qualidade" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Desvio de Qualidade e Reação Adversa</title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        #Rd_Falha {
            display: inline-table;
        }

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
            width: 327px;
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

        @media print {
            .auto-style11 {
                width: 140px;
            }

            body {
                display: table;
                table-layout: fixed;
                padding-bottom: 2.5cm;
                height: auto;
            }
        }


        .auto-style23 {
            width: 16%;
            height: 28px;
        }

        .auto-style24 {
            width: 34%;
            height: 28px;
        }

        .auto-style25 {
            width: 37%;
            height: 28px;
        }


        .auto-style26 {
            color: black;
            height: 20px;
        }

        .auto-style27 {
            height: 20px;
        }
    </style>

    <!-- Calendario-->
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.0/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>
    <script>

        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
        }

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
            $('#Tx_Descricao,#Tx_Desfecho').keydown(limitTextareaLine);
        });

        $(document).ready(function () {
            var MaxLength = 250;
            $('#Tx_Descricao,#Tx_Desfecho').keypress(function (e) {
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

        function ValidaForm() {
            alert('Obrigado por completar o Formulário.')
            return true;
        }

    </script>
    <!-- Fim Calendario-->



</head>

<body>
    <form id="form2" runat="server">

        <div>
            <asp:ImageButton CssClass="btPrint" runat="server" ID="bt_imprimir"
                OnClientClick="Imprimir('bt_imprimir');"
                ImageUrl="Images/impressora1.png" ToolTip="Imprimir avaliação na impressora." />
        </div>

        <table border="0" cellpadding="0" cellspacing="0" id="Table1" style="width: 100%; height: 100%;" class="MainTable">
            <tr>
                <td colspan="3" style="text-align: center;" class="Cabecalho">
                    <table border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <%--<td>&nbsp;&nbsp;</td>--%>
                            <td align="left" valign="middle" class="auto-style3">
                                <img src="images/logo.png" alt="Perinatal - 20 Anos" width="100px" height="80px" />
                            </td>
                            <td>&nbsp;&nbsp;</td>

                            <td align="right" valign="middle" class="Titulo">
                                <asp:Literal ID="Literal_Titulo" runat="server" Mode="PassThrough"></asp:Literal>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%--<tr>
                <td colspan="3" id="td_identificacao" class="auto-style2">
                    <table border="0">
                        <tr>
                            <td align="left" style="padding: 0px 3px 10px 3px;">
                                <asp:Literal ID="LiteralMenu" runat="server"></asp:Literal>
                            </td>
                            <td width="100%"></td>
                            <td style="padding: 0px 3px 10px 3px;text-align:right">
                                <asp:Literal ID="LiteralData" runat="server"></asp:Literal>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>--%>


            <%--<tr>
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
            </tr>--%>
        </table>


        <div style="display: none">
            <table style="width: 100%">
                <tr>
                    <td id="td2" class="auto-style2">
                        <table border="1" style="width: 100%">
                            <tr>
                                <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%">
                                    <asp:Literal ID="Literal_Adverso" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table border="1" style="width: 100%">
            <tr>
                <td class="auto-style8">
                    <asp:Label ID="Label4" runat="server" Text="Unidade:" ForeColor="Black"></asp:Label></td>
                <td style="color: black; text-align: left; top: 2px; left: 257px; width: 200px;">
                    <asp:RadioButtonList ID="Rd_Local" runat="server" Enabled="false"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="12">Barra</asp:ListItem>
                        <asp:ListItem Value="11">Laranjeiras</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td style="color: black; text-align: left; top: 2px; left: 257px; width: 95px;">Notificação:</td>
                <td colspan="1">
                    <asp:Label ID="nr_notificacao" runat="server" Visible="false" />
                    <asp:Label ID="nr_desvioq" runat="server" Visible="true" />

                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td class="auto-style8">
                    <asp:Label ID="Label3" runat="server" Text="Tipo:" ForeColor="Black"></asp:Label>
                </td>
                <td style="color: black; text-align: left; top: 2px; left: 257px;">
                    <asp:RadioButtonList ID="Rd_Tipo" runat="server" Enabled="false"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1"> Queixa Técnica </asp:ListItem>
                        <asp:ListItem Value="2"> Reação Adversa - preencher Formulário de notificação se evento adverso</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td class="auto-style11">
                    <asp:Label ID="Label5" runat="server" Text="Setor onde ocorreu:" ForeColor="Black"></asp:Label>
                </td>
                <td>
                    <%--<asp:Label ID="ds_ocorrencia" runat="server" />--%>
                    <asp:DropDownList ID="dl_setor" runat="server" OnSelectedIndexChanged="dl_setor_SelectedIndexChanged" Enabled="false">
                    </asp:DropDownList>
                </td>

                <td class="auto-style13">
                    <asp:Label ID="Label6" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="Dt_Desvio" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                </td>

                <td class="auto-style8">
                    <asp:Label ID="Label7" runat="server" Text="Reincidente:" ForeColor="Black"></asp:Label></td>
                <td style="color: black; text-align: left; top: 2px; left: 257px; width: 200px;">
                    <asp:RadioButtonList ID="Rd_Reincidente" runat="server" Enabled="false"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1">Sim </asp:ListItem>
                        <asp:ListItem Value="2">Não </asp:ListItem>
                    </asp:RadioButtonList>
                </td>


            </tr>
        </table>

        <%----%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Paciente" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table border="1" style="width: 100%">
            <tr>
                <td style="color: black; width: 15%">Nº do atendimento:</td>
                <td>
                    <asp:TextBox ID="cd_atendimento" runat="server" Width="35%"
                        onkeydown="return (!((event.keyCode>=65 && event.keyCode <= 95) || event.keyCode >= 106) && event.keyCode!=32);"
                        AutoPostBack="true" OnTextChanged="cd_atendimento_TextChanged" Enabled="false"></asp:TextBox>
                </td>

            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td style="color: black; width: 50%">Nome completo do Paciente:</td>
                <td style="color: black; width: 50%">Nome completo do Notificante: </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="Tx_paciente" runat="server" Width="98%" ReadOnly="True" BackColor="Silver"></asp:TextBox>
                </td>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="Tx_nome" runat="server" Width="98%" Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td style="color: black; text-align: left; width: 10%">
                    <asp:Label ID="Label8" runat="server" Text="Classificação:" ForeColor="Black"></asp:Label></td>
                <td style="color: black; text-align: left; top: 2px; left: 257px; width: 90%;">
                    <asp:RadioButtonList ID="Rd_Classificacao" runat="server" Enabled="false"
                        RepeatDirection="Horizontal"
                        RepeatColumns="3">
                        <asp:ListItem Value="1">Medicamento</asp:ListItem>
                        <asp:ListItem Value="2">Produto para Saúde</asp:ListItem>
                        <asp:ListItem Value="3">Saneante</asp:ListItem>
                        <asp:ListItem Value="4">Cosmético</asp:ListItem>
                        <asp:ListItem Value="5">Equipamento médicos hospitalares</asp:ListItem>
                        <asp:ListItem Value="6">Material</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="50%" align="center" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Mat" runat="server"></asp:Literal>
                    </td>
                    <td width="50%" align="center" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Equip" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>


        <div>
            <%--<table border="1" style="width: 100%">
                <tr>
                    <td style="width:8%;">
                        <asp:Label ID="Label9" runat="server" Text="Nome:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td style="width:42%;">
                        <asp:TextBox ID="Tx_Material_Nome" runat="server" Width="285px" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width:8%;">
                        <asp:Label ID="Label10" runat="server" Text="Nome:" ForeColor="Black"></asp:Label>
                    </td>
                    <td style="width:42%;">
                        <asp:TextBox ID="Tx_Equipamento_Nome" runat="server" Width="285px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td style="width:8%;">
                        <asp:Label ID="Label11" runat="server" Text="Marca:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td style="width:42%;">
                        <asp:TextBox ID="Tx_Material_Marca" runat="server" Width="285px" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width:8%;">
                        <asp:Label ID="Label12" runat="server" Text="Marca:" ForeColor="Black"></asp:Label>
                    </td>
                    <td style="width:42%;">
                        <asp:TextBox ID="Tx_Equipamento_Marca" runat="server" Width="285px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>

            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="width:22%;">
                        <asp:Label ID="Label13" runat="server" Text="Lote nº:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td style="width:28%;">
                        <asp:TextBox ID="Tx_Material_Lote" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width:22%;">
                        <asp:Label ID="Label14" runat="server" Text="Modelo:" ForeColor="Black"></asp:Label>
                    </td>
                    <td style="width:28%;">
                        <asp:TextBox ID="Tx_Equipamento_Modelo" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>


        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="width:22%;">
                        <asp:Label ID="Label15" runat="server" Text="Data de fabricação:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td style="width:28%;">
                        <asp:TextBox ID="Dt_Material_fabricação" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width:22%;">
                        <asp:Label ID="Label16" runat="server" Text="Nº de Série" ForeColor="Black"></asp:Label>
                    </td>
                    <td style="width:28%;">
                        <asp:TextBox ID="Tx_Equipamento_Serie" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="width:22%;">
                        <asp:Label ID="Label17" runat="server" Text="Data de Validade:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td style="width:28%;">
                        <asp:TextBox ID="Dt_Material_Validade" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width:22%;">
                        <asp:Label ID="Label18" runat="server" Text="Nº da etiqueta (TAG):" ForeColor="Black"></asp:Label>
                    </td>
                    <td style="width:28%;">
                        <asp:TextBox ID="Tx_Equipamento_Tag" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>--%>


            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style13">
                        <asp:Label ID="Label9" runat="server" Text="Nome:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td class="auto-style22">
                        <asp:TextBox ID="Tx_Material_Nome" runat="server" Width="302px" Enabled="false"></asp:TextBox>
                    </td>
                    <td class="auto-style13">
                        <asp:Label ID="Label10" runat="server" Text="Nome:" ForeColor="Black"></asp:Label>
                    </td>
                    <td class="auto-style19">
                        <asp:TextBox ID="Tx_Equipamento_Nome" runat="server" Width="309px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style13">
                        <asp:Label ID="Label11" runat="server" Text="Marca:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td class="auto-style22">
                        <asp:TextBox ID="Tx_Material_Marca" runat="server" Width="302px" Enabled="false"></asp:TextBox>
                    </td>
                    <td class="auto-style13">
                        <asp:Label ID="Label12" runat="server" Text="Marca:" ForeColor="Black"></asp:Label>
                    </td>
                    <td class="auto-style19">
                        <asp:TextBox ID="Tx_Equipamento_Marca" runat="server" Width="309px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style13">
                        <asp:Label ID="Label13" runat="server" Text="Lote nº:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td class="auto-style22">
                        <asp:TextBox ID="Tx_Material_Lote" runat="server" Width="302px" Enabled="false"></asp:TextBox>
                    </td>
                    <td class="auto-style13">
                        <asp:Label ID="Label14" runat="server" Text="Modelo:" ForeColor="Black"></asp:Label>
                    </td>
                    <td class="auto-style19">
                        <asp:TextBox ID="Tx_Equipamento_Modelo" runat="server" Width="308px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style13">
                        <asp:Label ID="Label15" runat="server" Text="Data de fabricação:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td class="auto-style22">
                        <asp:TextBox ID="Dt_Material_fabricação" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    </td>
                    <td class="auto-style13">
                        <asp:Label ID="Label16" runat="server" Text="Nº de Série" ForeColor="Black"></asp:Label>
                    </td>
                    <td class="auto-style19">
                        <asp:TextBox ID="Tx_Equipamento_Serie" runat="server" Width="309px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style13">
                        <asp:Label ID="Label17" runat="server" Text="Data de Validade:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                    </td>
                    <td class="auto-style22">
                        <asp:TextBox ID="Dt_Material_Validade" Class="datepicker" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    </td>
                    <td class="auto-style13">
                        <asp:Label ID="Label18" runat="server" Text="Nº da etiqueta (TAG):" ForeColor="Black"></asp:Label>
                    </td>
                    <td class="auto-style19">
                        <asp:TextBox ID="Tx_Equipamento_Tag" runat="server" Width="309px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>

        </div>

        <div>
            <%--<table border="0" style="width: 100%">
                <tr>
                    <td class="auto-style25"></td>
                    <td class="auto-style15">
                        <asp:Label ID="Label19" runat="server" Text="Falha apresentada :" ForeColor="Black"></asp:Label></td>
                    <td style="color: black; text-align: left; top: 2px; left: 257px; width: 200px;">
                        <asp:RadioButtonList ID="Rd_Falha" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Width="308px">
                            <asp:ListItem Value="1"> no equipamento </asp:ListItem>
                            <asp:ListItem Value="1"> no acessório </asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>--%>

            <table border="1" style="width: 100%">
                <tr>
                    <td style="width: 50%"></td>
                    <td class="auto-style15">
                        <asp:Label ID="Label19" runat="server" Text="Falha apresentada :" ForeColor="Black"></asp:Label></td>
                    <td style="color: black; text-align: left; top: 2px; left: 257px; width: 200px;">
                        <asp:RadioButtonList ID="Rd_Falha" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Width="308px">
                            <asp:ListItem Value="1"> no equipamento </asp:ListItem>
                            <asp:ListItem Value="1"> no acessório </asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>

        </div>


        <%-- Medicamento --%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Med" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="color: black;" class="auto-style16">Nome:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Nome" runat="server" Width="99%" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: black;" class="auto-style16">Dose e Forma Farmacêutica:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Dose" runat="server" Style="width: 99%" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: black;" class="auto-style16">Via de administração:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Via" runat="server" Style="width: 99%" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: black;" class="auto-style16">Fabricante:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Fabricante" runat="server" Style="width: 99%" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: black;" class="auto-style16">Lote do medicamento:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Lote" runat="server" Style="width: 99%" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: black;" class="auto-style16">Data da Validade:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Dt_Medicamento_Validade" Class="datepicker" runat="server" Style="width: 90px" Enabled="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: black;" class="auto-style23">Número da prescrição:</td>
                    <td class="auto-style24">
                        <asp:TextBox ID="Tx_Medicamento_prescricao" runat="server" Style="width: 99%" Enabled="false"></asp:TextBox>
                    </td>
                </tr>

            </table>
        </div>

        <%--2-Descrição detalhada:--%>
        <%--<div>
            <table id="Fase3">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Desc" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>--%>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Desc" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>



        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Descricao" runat="server" Enabled="false"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="99%"
                            onpaste="return false;"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>


        </br>
        <%--Botões--%>
        <table>
            <tr>
                <td>
                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Gravar" onclick="bt_enviar_Click"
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
