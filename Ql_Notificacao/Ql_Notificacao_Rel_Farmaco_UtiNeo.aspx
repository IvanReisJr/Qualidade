<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_Farmaco_UtiNeo.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_Farmaco_UtiNeo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="Grid.js" type="text/javascript"></script>
    <script src="Util.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="Css/jquery-ui-1.11.4.custom/jquery-ui.css" />
    <script src="scripts/jquery-1.11.3.min.js"></script>
    <script src="Css/jquery-ui-1.11.4.custom/jquery-ui.js"></script>

    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>

    <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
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

        .auto-style18 {
            width: 216px;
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
        <div>
        </div>
        <table border="0" cellpadding="0" cellspacing="0" id="Table1" style="width: 100%; height: 100%;" class="MainTable">
            <tr>
                <td colspan="3" style="text-align: center;" class="Cabecalho">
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
                    <asp:TextBox ID="Dt_Recebimento" Class="datepicker" runat="server" Width="90px" 
                        Enabled="false"></asp:TextBox>
                    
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
                        <asp:CheckBox ID="Ch_Analise" runat="server" Text="&nbsp; Análise interna:&nbsp;" 
                            AutoPostBack="true"
                            OnCheckedChanged="Ch_Analise_CheckedChanged"
                            Enabled="false"/>
                    </span>
                    <asp:TextBox ID="Dt_Analise" Class="datepicker" runat="server" Width="90px"
                        Enabled="false"></asp:TextBox>
                </td>

            </tr>
            <tr>

                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_distribuidor" runat="server" Text="&nbsp; Notificado ao Fornecedor/distribuidor" 
                            AutoPostBack="true"
                            OnCheckedChanged="Ch_distribuidor_CheckedChanged"
                            Enabled="false"
                            />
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
                        <asp:TextBox ID="Dt_distribuidor" Class="datepicker" runat="server" Width="90px"
                            Enabled="false"></asp:TextBox>
                    </span>
                </td>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="Tx_distribuidor_nome" runat="server" Width="98%"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td class="auto-style9">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Anvisa" runat="server" Text="&nbsp;  Notificado à ANVISA:&nbsp;"
                            AutoPostBack="true"
                            OnCheckedChanged="Ch_Anvisa_CheckedChanged" 
                            Enabled="false"/>
                    </span>
                    <asp:TextBox ID="Dt_Anvisa" Class="datepicker" runat="server" Width="90px"
                        Enabled="false"></asp:TextBox>
                </td>

            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Recolhimento" runat="server" Text="&nbsp; Recolhimento do material/equipamento: " 
                            Enabled="false"/></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Perinatal" runat="server" Text="&nbsp;Perinatal " 
                            Enabled="false"/></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Fornecedor" runat="server" Text="&nbsp; pelo Fornecedor " 
                            Enabled="false"/></span>
                    <span class="Largura1"></span>

                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Rec_Anvisa" runat="server" Text="&nbsp;Pela Anvisa " 
                            Enabled="false"/></span>
                    <span class="Largura1"></span>
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;Quantidade:&nbsp;
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Quantidade" runat="server" MaxLength="6" Width="4%"
                            Enabled="false"></asp:TextBox>
                    </span>
                </td>
            </tr>
        </table>


        <table border="0" style="width: 100%">
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Analise_Lab" runat="server" Text="&nbsp;  Envio para Análise Laboratorial, se produto&nbsp;&nbsp;&nbsp;" 
                            Enabled="false"/>
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Analise_Lab" runat="server" Width="300px" MaxLength="43"
                            Enabled="false"></asp:TextBox>
                    </span>
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;(nome do Laboratório)
                    </span>
                </td>
            </tr>
        </table>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F; color: black;">
                        <asp:Literal ID="Literal_Gatilho" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <%--Gatilho--%>
        <table id="TbGatilho" runat="server" style="width: 100%">
            <%--Linha 01--%>
            <tr>
                <td style="width: 35%">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_1" runat="server" Text="G1 — Uso de Naloxona (Narcan)" />
                    </span>
                </td>
                <td style="width: 23%">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_7" runat="server" Text="G7 — Taquicardia" />
                    </span>
                </td>
                <td style="width: 38%">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_13" runat="server" Text="G13 - Convulsão" />
                    </span>
                </td>
            </tr>

            <%--Linha 02--%>
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_2" runat="server" Text="G2 — Uso de Flumazenil (Lanexat)" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_8" runat="server" Text="G8 — Bradicardia" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_14" runat="server" Text="G14 - Depressão Respiratória ou Dificuldade Respiratória em pacientes estáveis." />
                    </span>
                </td>
            </tr>

            <%--Linha 03--%>
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_3" runat="server" Text="G3 — Uso de Fenobarbital" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_9" runat="server" Text="G9 — Hiperglicemia" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_15" runat="server" Text="G15 - Enterocolite Necrosante" />
                    </span>
                </td>
            </tr>

            <%--Linha 04--%>
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_4" runat="server" Text="G4 — Uso de Anticoagulantes Heparina (Liquemine), Enoxaparina (Clexane)" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_10" runat="server" Text="G10 — Hipoglicemia" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_16" runat="server" Text="G16 - Aumento de Nível Sérico de Creatina" />
                    </span>
                </td>
            </tr>

            <%--Linha 05--%>
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_5" runat="server" Text="G5 — Uso de Atropina IV" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_11" runat="server" Text="G11 — Hipertensão" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_17" runat="server" Text="G17 - Anormalidade Eletrolítica" />
                    </span>
                </td>
            </tr>

            <%--Linha 06--%>
            <tr>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_6" runat="server" Text="G6 — Uso de Neostigmina" />
                    </span>
                </td>
                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_gatilho_12" runat="server" Text="G12 — Hipotensão" />
                    </span>
                </td>
            </tr>

        </table>
        

        <%--Naranjo--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Algoritimo" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>


        <div>
            <table border="1" style="width: 100%">
                <%--Linha 1--%>
                <tr>
                    <td style="width: 362px;color: black;text-align: center;"><b>Questões</b></td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_1" runat="server" Width="132px" MaxLength="19"
                            placeholder="MEDICAMENTO"
                            onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                            onChange="javascript:Count(this);"
                            Enabled="false"></asp:TextBox>
                    </td>

                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_2" runat="server" Width="132px" MaxLength="19"
                            placeholder="MEDICAMENTO"
                            onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                            onChange="javascript:Count(this);"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_3" runat="server" Width="132px" MaxLength="19"
                            placeholder="MEDICAMENTO"
                            onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                            onChange="javascript:Count(this);"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_4" runat="server" Width="132px" MaxLength="19"
                            placeholder="MEDICAMENTO"
                            onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                            onChange="javascript:Count(this);"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_5" runat="server" Width="132px" MaxLength="19"
                            placeholder="MEDICAMENTO"
                            onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                            onChange="javascript:Count(this);"
                            Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <%--Linha 1--%>
                <tr>
                    <td style="color: black;" class="auto-style16">1.O tempo do Evento Adverso foi consistente com uma RAM para o medicamento suspeito?</td>     
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_1_1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_1_SelectedIndexChanged"
                            Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>                           
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_1_2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_2_SelectedIndexChanged"
                           Enabled="false">                          
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_1_3" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_3_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_1_4" runat="server" AutoPostBack="True" OnSelectedIndexChanged ="dl_resposta_1_4_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_1_5" runat="server" AutoPostBack="True" OnSelectedIndexChanged ="dl_resposta_1_5_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 2--%>
                <tr>
                    <td style="color: black; " class="auto-style16">2.O Evento Adverso é uma RAM bem documentada em associação ao medicamento suspeito?</td>             
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_2_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_1_SelectedIndexChanged"
                           Enabled="false">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_2_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_2_3" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_3_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_2_4" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_4_SelectedIndexChanged"
                           Enabled="false">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_2_5" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_5_SelectedIndexChanged"
                           Enabled="false">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>                  
                </tr>

                <%--Linha 3--%>
                <tr>
                    <td style="color: black; " class="auto-style16">3.Existem trabalhos publicados e específicos com recém-nascido sobre este Evento Adverso com o medicamento suspeito?</td>                    
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_3_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_1_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_3_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_2_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_3_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_3_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_3_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_4_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td> 
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_3_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_5_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                   
                </tr>

                <%--Linha 4--%>
                <tr>
                    <td style="color: black; " class="auto-style16">4.O Evento Adverso foi uma provável alteração (exacerbação, recorrência, complicação ou nova manifestação) em uma condição clínica pré-existente?</td>                  
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_4_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_1_SelectedIndexChanged"
                           Enabled="false">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_4_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_2_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_4_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_3_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_4_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>   
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_4_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                 
                </tr>

                <%--Linha 5--%>
                <tr>
                    <td style="color: black; " class="auto-style16">5.Existe algum outro candidato etiológico alternativo exceto a condição clínica pré-existente (ex.: uso concomitante de outro medicamento) que comumente cause este Evento Adverso.</td>                    
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_5_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_1_SelectedIndexChanged"
                           Enabled="false">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_5_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_5_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_3_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_5_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_4_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>   
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_5_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_5_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>               
                </tr>

                <%--Linha 6--%>
                <tr>
                    <td style="color: black; " class="auto-style16">6.O candidato etiológico alternativo foi confirmado por qualquer evidência objetiva?</td>              
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_6_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_1_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_6_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_6_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_3_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_6_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>         
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_6_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>          
                </tr>


                <%--Linha 7--%>
                <tr>
                    <td style="color: black; " class="auto-style16">7.Será que o Evento Adverso melhora após o medicamento suspeito ser descontinuado?</td>    
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_7_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_1_SelectedIndexChanged"
                           Enabled="false">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_7_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_2_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_7_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_3_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_7_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>   
                     <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_7_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                   
                </tr>

                <%--Linha 8--%>
                <tr>
                    <td style="color: black; " class="auto-style16">8.O Evento Adverso foi menos severo quando a dose do medicamento suspeito foi reduzida?</td>                 
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_8_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_1_SelectedIndexChanged"
                           Enabled="false">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_8_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_2_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_8_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_3_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_8_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                   
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_8_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                </tr>

                <%--Linha 9--%>
                <tr>
                    <td style="color: black; " class="auto-style16">9.Será que o Evento Adverso melhora após um antagonista específico para o medicamento suspeito ser administrado?</td>            
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_9_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_1_SelectedIndexChanged"
                           Enabled="false">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_9_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_9_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_3_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_9_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_9_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 10--%>
                <tr>
                    <td style="color: black; " class="auto-style16">10.Será que o Evento Adverso diminui significativamente ou desaparece enquanto o paciente ainda estava em uso do medicamento suspeito?</td>                    
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_10_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_1_SelectedIndexChanged"
                           Enabled="false">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_10_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_10_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_3_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_10_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_10_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                                      
                </tr>
                <%--Linha 11--%>
                <tr>
                    <td style="color: black; " class="auto-style16">11.Será que o Evento Adverso reaparece/piora quando o medicamento suspeito foi reintroduzido?</td>                    
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_11_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_11_1_SelectedIndexChanged"
                           Enabled="false">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_11_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_11_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_11_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_11_3_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_11_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_11_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_11_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_11_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                                      
                </tr>
                <%--Linha 12--%>
                <tr>
                    <td style="color: black; " class="auto-style16">12.O medicamento suspeito foi detectado no sangue ou outros fluidos em concentrações estabelecidas como tóxicas?</td>                    
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_12_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_12_1_SelectedIndexChanged"
                           Enabled="false">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_12_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_12_2_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_12_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_12_3_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_12_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_12_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_12_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_12_5_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                                      
                </tr>
                <%--Linha 13--%>
                <tr>
                    <td style="color: black; " class="auto-style16">13.Há evidências inequívocas de que a quantidade de medicamento suspeito recebido foi uma sobredose para este paciente?</td>                    
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_13_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_13_1_SelectedIndexChanged"
                           Enabled="false">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_13_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_13_2_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_13_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_13_3_SelectedIndexChanged"
                           Enabled="false">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_13_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_13_4_SelectedIndexChanged"
                           Enabled="false">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_13_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_13_5_SelectedIndexChanged"
                           Enabled="false">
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
                    <td style="color: black; " class="auto-style18"><b>Se TS ≥ 14 (Definitiva); Se 7 ≤ TS ≤ 13 (Provável);
                        Se 3 ≤ TS ≤ 6 (Possível); Se TS ≤ 2 (Indefinida).</b>
                    </td>                                        
                    <td style="width: 80px">
                        <asp:TextBox ID="Tx_Soma_1" runat="server" Width="20px" ReadOnly="True" 
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 80px">
                        <asp:TextBox ID="Tx_Soma_2" runat="server" Width="20px" ReadOnly="True"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td  style="width: 80px">
                        <asp:TextBox ID="Tx_Soma_3" runat="server" Width="20px" ReadOnly="True"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 80px">
                        <asp:TextBox ID="Tx_Soma_4" runat="server" Width="20px" ReadOnly="True"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td style="width: 80px">
                        <asp:TextBox ID="Tx_Soma_5" runat="server" Width="20px" ReadOnly="True"
                            Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="color: black;" class="auto-style17">Desfecho:</td>

                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Desfecho" runat="server"
                            TextMode="multiline" Rows="15" CssClass="textarea"
                            Width="99%"  MaxLength="1000"
                            Enabled="false"></asp:TextBox>                            
                    </td>
                </tr>
            </table>
        </div>

        <%--RODAPÉ--%>
        <div>
            <table border="1" style="width: 100%" >
                <tr>                   
                    <td colspan="6" style="color: black; font-size:10px;" >Du W, Lehr VT, Lieh-Lai M, Koo W, Ward RM, Rieder MJ, Van Den Anker JN,
                         Reeves JH, Mathew M, Lulic-Botica M, Aranda JV. An algorithm to detect adverse drug reactions in the neonatal 
                        intensive care unit. J Clin Pharmacol. 2013 Jan;53(1):87-95.
                    </td>                                        
                    
                </tr>
            </table>
        </div>

         </br>

        <table id="Table_Analise" runat="server" width="100%">
            <tr>
                <td>
                    <asp:Label ID="Lb_Elaborado" runat="server" Text="Analisado por:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_elaborado" runat="server" Width="50%" Enabled="false"></asp:TextBox>
                </td>
                <td style="Width: 20%" >
                    <asp:Label ID="Lb_Dt_Elaborado" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="dt_elaborado" Class="datepickerminDate" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <%--Botões--%>
        <table>
            <tr>
                <td>


                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Salvar e Enviar" onclick="bt_gravar_Click"
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown" visible="False" />


                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" visible="False" />
                </td>
            </tr>
        </table>

    </form>

    <script type="text/javascript">

        function ValidaForm() {
            var msg = '';

            if (document.getElementById('Dt_Analise').value.trim() != '')
            {
                if (!document.getElementById('Ch_Analise').checked)
                {
                    msg = msg + 'Atenção: Para ter a data em Análise interna, o mesmo tem que estar checado! \n';
                    document.getElementById('Dt_Analise').focus();
                }                
            }

            if (document.getElementById('Dt_distribuidor').value.trim() != '') {
                if (!document.getElementById('Ch_distribuidor').checked) {
                    msg = msg + 'Atenção: Para ter a data em Notificado ao Fornecedor/distribuidor, o mesmo tem que estar checado! \n';
                    document.getElementById('Dt_distribuidor').focus();
                }
            }
            
            if (document.getElementById('Dt_Anvisa').value.trim() != '') {
                if (!document.getElementById('Ch_Anvisa').checked) {
                    msg = msg + 'Atenção: Para ter a data em Notificado à ANVISA, o mesmo tem que estar checado! \n';
                    document.getElementById('Dt_Anvisa').focus();
                }
            }

            if (msg == '') {
                alert('Obrigado por completar o Formulário.')
                return true;
            }
            else {
                alert(msg)
                return false;
            }
        }
    </script>
</body>
</html>