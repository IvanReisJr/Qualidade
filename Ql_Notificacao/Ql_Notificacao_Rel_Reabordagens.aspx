<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_Reabordagens.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_Reabordagens" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Análise da Reabordagem Cirúrgicas</title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />

    <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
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

        .auto-style7 {
            color: black;
            width: 220px;
        }
        .auto-style8 {
            width: 49px;
        }

        .tddesfecho  {
        text-align: center;
        }

        .Pagina2 {        
        border:0px;
        width: 100%; 
        height: 71px;
        }

        @media print {
            #Pagina2 {                
                margin-top: 200px;
            }
        }

    </style>
    <!-- Calendario-->
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.0/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>
    <script>
        $(function () {
            $("#Dt_ReabData").datepicker({
                'setDate': new Date(),
                maxDate: new Date(),
                dateFormat: 'dd/mm/yy',
                dayNames: ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado', 'Domingo'],
                dayNamesMin: ['D', 'S', 'T', 'Q', 'Q', 'S', 'S', 'D'],
                dayNamesShort: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb', 'Dom'],
                monthNames: ['Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho', 'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'],
                monthNamesShort: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez']
            });
        });
    </script>
</head>

<body>
    <form id="form1" runat="server">

        
        <div>
            <asp:ImageButton CssClass="btPrint" runat="server" ID="bt_imprimir"
                OnClientClick="Imprimir('bt_imprimir');"
                ImageUrl="Images/impressora1.png" ToolTip="Imprimir avaliação na impressora." />
        </div>

        <%--CabecalhoFuncionario--%>

        <div>
            <td colspan="2" style="text-align: center;" class="CabecalhoFuncionario">

                <table border="0" cellpadding="0" cellspacing="0" style="background-color: #A74660; width: 100%">
                    <tr>
                        <td>&nbsp;&nbsp;</td>
                        <td align="left" valign="middle">
                            <img src="images/logo.png" alt="Perinatal - 20 Anos" width="100px" height="80px" />
                        </td>
                        
                        <td align="left" valign="middle" class="Titulo" style="color: black; font-weight: bold;
                            padding-left:25px">
                            <asp:Literal ID="Literal_Titulo" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </td>
        </div>

        <%--<div>
            <td colspan="3" id="td_identificacao" class="auto-style2">
                <table border="0">
                    <tr>
                        <td align="left" style="padding: 0px 3px 10px 3px;">
                            <asp:Literal ID="LiteralMenu" runat="server"></asp:Literal>
                        </td>
                        <td width="100%">&nbsp;&nbsp;
                        </td>
                        <td align="right" style="padding: 0px 3px 10px 3px;">
                            <asp:Literal ID="LiteralData" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </td>
        </div>--%>


       <%-- <div>
            <table style="width: 100%">
                <tr>
                    <td id="td1" class="auto-style2">
                        <table border="1" style="width: 100%">
                            <tr>
                                <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%">
                                    <asp:Literal ID="LiteralForm" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>--%>

        <%--Identificação do Paciente / Setor--%>
        <%--1-Identificação da Paciente:--%>
        <div >
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table>
            <tr>
                <td class="Label">Nome Completo:</td>
                <td colspan="5">
                    <asp:Label ID="ds_nome" runat="server" />
                </td>
            </tr>
            <tr>
                <td class="Label">Data de Nascimento:
                </td>
                <td>
                    <asp:Label ID="dt_nascimento" runat="server" Width="150" />
                </td>
                <td class="Label" align="right">Número de Atendimento:
                </td>
                <td>
                    <asp:Label ID="nr_atendimento" runat="server" Width="150" />
                </td>
                <td class="Label" align="right">Prontuário:
                </td>
                <td>
                    <asp:Label ID="nr_prontuario" runat="server" Width="150" />
                </td>
            </tr>
            <%--Linha 3--%>
            <tr>
                <td class="Label">Data de Internação:</td>
                <td>
                    <asp:Label ID="dt_internacao" runat="server" />
                </td>
                <td class="Label" align="right">Hora:</td>
                <td>
                    <asp:Label ID="ds_hora" runat="server" />
                </td>
                <td class="Label" align="right">Setor de Internação:
                </td>
                <td>
                    <asp:Label ID="ds_internacao" runat="server" />
                </td>
            </tr>
            <%-- Linha 4 --%>
            <tr>
                <td class="Label">Médico Assistente:</td>
                <td colspan="5">
                    <asp:Label ID="nm_medico" runat="server" />
                </td>
            </tr>
            <%-- Linha 5 --%>
            <tr>
                <td class="Label">Local da Ocorrência:</td>
                <td colspan="3">
                    <asp:Label ID="ds_ocorrencia" runat="server" />
                </td>
                <td class="Label" align="right">Notificação:</td>
                <td colspan="1">
                    <asp:Label ID="nr_notificacao" runat="server" Visible="false" />
                    <asp:Label ID="nr_prodecente" runat="server" />
                </td>
            </tr>
        </table>

        <div style="display:none">
            <table style="width: 100%">
                <tr>
                    <td id="td2" class="auto-style2">
                        <table border="1" style="width: 100%">
                            <tr>
                                <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%">
                                    <asp:Literal ID="Literal_Londres" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>

        <div style="display:none">
            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Identificacao" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%" MaxLength="250"
                            Height="134px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <%--2-Investigação:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                        <asp:Literal ID="Literal2" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td>
                        <asp:TextBox ID="Tx_Investigacao" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%" MaxLength="250"
                            Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <%--3- Reabordagem Cirúrgica:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                        <asp:Literal ID="Literal3" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>

            <table border="0" style="width: 100%; height: 31px;">
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabAte48hr" runat="server" 
                                Text="&nbsp; Reabordagem em até <strong> 48 horas  </strong>após a primeira cirurgia." 
                                Enabled="false"/></span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabEntre48hr" runat="server" 
                                Text="&nbsp; <strong>Reabordagem entre 48 horas e 14 dias após a primeira cirurgia</strong>" 
                                Enabled="false"/></span>
                    </td>
                </tr>
            </table>
            <table border="0" style="width: 100%; height: 31px;">
                <tr>
                    <td style="Width: 20%">
                        <asp:Label ID="Label1" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="Dt_ReabData" runat="server" Width="90px"
                            Enabled="false"></asp:TextBox>
                    </td>
                    <td class="auto-style8">
                        <asp:Label ID="Label2" runat="server" Text="LOCAL:" ForeColor="Black"></asp:Label></td>
                    <%--<td style="position: relative; color: black; text-align: right; top: 2px; left: 246px; width: 714px;">--%>
                    <td style="color: black; text-align: left; top: 2px; left: 257px; width: 703px;">
                        <asp:RadioButtonList ID="Rd_Local" runat="server" Enabled="false"
                            RepeatDirection="Horizontal">
                            <asp:ListItem Value="1">Perinatal Laranjeiras</asp:ListItem>
                            <asp:ListItem Value="2"> Perinatal Barra</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style9" colspan=" 3">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabNeonatal" runat="server" Text="&nbsp;Neonatal" Enabled="false"/></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabCardiaca" runat="server" Text="&nbsp;Cardíaca" Enabled="false" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabGinecologica" runat="server" Text="&nbsp;Ginecológica" Enabled="false" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabObstetrica" runat="server" Text="&nbsp;Obstétrica" Enabled="false" /></span>
                        <span class="Largura1"></span>
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabPlastica" runat="server" Text="&nbsp;Plástica" Enabled="false" /></span>
                        <span class="Largura1"></span>

                        <span class="auto-style1" style="width: 183px; color: black">Outras:&nbsp;<span>
                            <asp:TextBox ID="Tx_ReabOutras" runat="server" MaxLength="30" Width="200px"
                                 Enabled="false"></asp:TextBox>
                        </span>
                </tr>
            </table>
        </div>

        <%--3.1 - Motivo do retorno da paciente ao Centro Cirúrgico:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                        <asp:Literal ID="Literal3_1" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>

            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_RetAnestesicas" runat="server" 
                                Text="&nbsp;Reabordagem devido a complicações anestésicas (Exemplos: Cefaleia Pós Raqui - Blood Patch)." 
                                 Enabled="false"/></span>
                    </td>
                </tr>
                <tr>
                    <td >
                        <span class="auto-style1" style="width: 20%; color: black">ESPECIFICAR:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_RetAnestesicasEsp" runat="server" 
                                MaxLength="200" Width="80%"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_RetCirurgicas" runat="server" 
                                Text="&nbsp;Reabordagem devido a complicações cirurgicas (Exemplos: HTA, abscesso, hematoma, curetagem)." 
                                 Enabled="false"/></span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 20%; color: black">ESPECIFICAR:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_RetCirurgicasEsp" runat="server" 
                                MaxLength="200" Width="80%"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Rethemotransfusao" runat="server"
                                Text="&nbsp; Necessidade de hemotransfusão"
                                Enabled="false" /></span>
                        <span class="Largura1"></span>
                        <span class="Perg1" style="color: black">QUAIS:&nbsp;                                    
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_RethemotransfusaoQual" runat="server"
                                MaxLength="200" Width="550px"
                                Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_RetEstrategico" runat="server" Text="&nbsp;Uso do estoque estratégico" 
                                 Enabled="false"/></span>
                    </td>
                </tr>
            </table>

            <%--4- Itens de Segurança conformes/checados na 1ª internação:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                            <asp:Literal ID="Literal4" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>



             <table border="0" style="width: 100%; height: 71px;">
                 <tr>
                     <td class="auto-style1">A) Exames trazidos na internação: </td>                   
                     <td style="position: relative; color: black; text-align: right">
                         <asp:RadioButtonList ID="Rd_SegurancaA" runat="server" Enabled="false"
                             RepeatDirection="Horizontal" Class="posicao_rb">
                             <asp:ListItem Value="1">Sim</asp:ListItem>
                             <asp:ListItem Value="3">Parcial</asp:ListItem>
                             <asp:ListItem Value="2">Não</asp:ListItem>
                         </asp:RadioButtonList>
                     </td>
                 </tr>

                 <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Descrever quais:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaAObs" runat="server" 
                                MaxLength="200" Width="950px"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">B) Todos os termos de consentimentos assindados - TCLE - (Cirúrgico, Anestésico, Hemoterápico, Cesária):</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaB" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">C) Protocolo de Streptococcus do Grupo B</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaC" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">D) Visita pré anestésica realizada:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaD" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">E) Classificação de risco para Hemorragia realizada e conduta de acordo com o risco (se gestantes):</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaE" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">F) Etapas de prevenção realizada no Centro Cirúrgico (se gestantes): Ocitocina + útero contraído</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaF" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">G) Antibiótico profilaxia realizada (escolha + tempo)</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaG" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">H) Perdas sanguíneas no Centro Cirúrgico > 500 ml no parto normal ou > 1000 ml na cesária:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaH" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">I) Uso de Hemocomponente do estoque estratégico:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaI" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">J) Anestesia prolongada e ou registro de evidências de eventos relacionados a anestesia [descrever]:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaJ" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            >
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Descrever quais:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaJObs" runat="server" 
                                MaxLength="200" Width="950px"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">K) Ocorreu evento adverso no Centro Cirúrgico na primeira abordagem [descrever]:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaK" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            >
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Descrever quais:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaKObs" runat="server" 
                                MaxLength="200" Width="950px"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">L) Verificação de sinais vitais no pós operatório conforme o risco:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaL" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">M) Houve chamado de emergência (Score de Instabilidade / TRR):</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaM" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">N) Realizado medicação Uterotônica durante a internação [medicamentos administrados e setor de internação.]</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaN" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            >
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Descrever quais:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaNObs" runat="server"
                                MaxLength="200" Width="950px"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">O) Houve alteração laboratorial:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaO" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            >
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Descrever quais:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaOObs" runat="server" 
                                MaxLength="200" Width="950px"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">P) Foi transfundida durante a internação:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaP" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                 </table>


                 <table id="Pagina2">

                <tr>
                    <td  class="auto-style1">Q) Solicitação de prorrogação da alta.</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaQ" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3" enabled="false">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Quantos dias:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaQDias" runat="server" 
                                MaxLength="10" Width="4%"
                                 Enabled="false"></asp:TextBox>
                        </span>
                    </td>
                </tr>


                <tr>
                    <td class="auto-style1">R) Infecção de Sítio Cirúrgico - ISC:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaR" runat="server" Enabled="false"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3"  enabled="false">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>

            </br>

            <%--5- Observações complementares:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                            <asp:Literal ID="Literal5" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>
            <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td>
                        <asp:TextBox ID="Tx_Observacoes" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%" MaxLength="250"
                             Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

            <%--6 - Laudo da Patologia/Hipótese Diagnóstica:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="99%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                            <asp:Literal ID="Literal6" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>
            <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td>
                        <asp:TextBox ID="Tx_Laudo" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%" MaxLength="250"
                             Enabled="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

            <%--7- Desfecho do evento:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                            <asp:Literal ID="Literal7" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>

            <div>
                <table border="1" style="width: 100%">
                    <%--<tr>
                        <th style="color: black">HTA</th>
                        <th style="color: black">Balão de Bakri Intra uterino</th>
                        <th style="color: black">Sutura</th>
                        <th style="color: black">Curetagem</th>
                        <th style="color: black">Paralisia</th>
                        <th style="color: black">Evento sem sequelas permanente</th>
                        <th style="color: black">Óbito Materno</th>
                        <th style="color: black">Outros</th>
                    </tr>--%>

                    <tr>
                        <th style="color: black;width:10%">Histerectomia / anexectomia.   (Especificar)</th>
                        <th style="color: black;width:20%">Realização de procedimento paliativo (Balão de Bakri Intra uterino, cirurgia de B-Linch, etc). (Especificar)</th>                        
                        <th style="color: black;width:8%">Curetagem</th>
                        <th style="color: black;width:21%">Evento anestésico (Depressão respiratória, choque, etc.)  -(Especificar)</th>
                        <th style="color: black;width:5%">PCR</th>
                        <th style="color: black;width:19%">Lesão de orgão - (especificar)</th>
                        <th style="color: black;width:29%">Outros</th>
                    </tr>





                    <%--<tr>
                        <td class="tddesfecho">
                            <asp:TextBox  ID="Tx_DesfechoHta" runat="server" Width="39px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoBakri" runat="server" Width="198px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoSutura" runat="server" Width="39px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoCuretagem" runat="server" Width="70px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoParalisia" runat="server" Width="56px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoSequelas" runat="server" Width="259px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoObito" runat="server" Width="106px" Enabled="false"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoOutros" runat="server" Width="39px" Enabled="false"></asp:TextBox></td>
                    </tr>--%>



                    <tr>
                    <td>
                            <asp:TextBox  ID="Tx_DesfechoHisterec" runat="server" Width="97%" MaxLength="14" Enabled="false"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoBakri" runat="server" Width="97%" MaxLength="29" Enabled="false"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoCuretagem" runat="server" Width="97%" MaxLength="11" Enabled="false"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_Desfechoanestesico" runat="server" Width="97%" MaxLength="30" Enabled="false"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_Desfechopcr" runat="server" Width="97%" MaxLength="6" Enabled="false"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoLesao" runat="server" Width="97%" MaxLength="27" Enabled="false"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoOutros" runat="server" Width="90%" MaxLength="22" Enabled="false" Style="padding:0;border-spacing:0"></asp:TextBox>></td>
                    </tr>
                </table>
            </div>

            <%--8- Análise dos Fatores Contribuintes:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td  style="width: 66%;padding: INHERIT; background-color: #D5969F;color: black; text-align:left">
                            <asp:Literal ID="Literal8" runat="server"></asp:Literal>
                        </td>
                        <td  style="width: 15%;padding: INHERIT; background-color: #D5969F;color: black; text-align:center">
                            <asp:Literal ID="Literal8_1" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>

            <div>
                <table border="1" style="width: 100%">

                    <tr>
                        <td class="auto-style7">Fatores do Paciente</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnalisePaciente" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" MaxLength="250"
                                 Enabled="false"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnalisePacienteRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores da Tarefa</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseTarefa" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" MaxLength="250"
                                 Enabled="false"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseTarefaRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores da Equipe</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseEquipe" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" MaxLength="250"
                                Enabled="false"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseEquipeRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores Individuais</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseIndividuais" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" MaxLength="250"
                                 Enabled="false"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseIndividuaisRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores do Ambiente de Trabalho</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseAmbiente" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" MaxLength="250"
                                 Enabled="false"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseAmbienteRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores Organizacionais e Administrativos</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseOrganizac" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" MaxLength="250"
                                 Enabled="false"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseOrganizacRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </div>


            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black">
                        <asp:Literal ID="Literal9" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>

            <table border="0" style="width: 100%;">
                <tr>
                    <td>                        
                            <asp:TextBox ID="Tx_Mudancas" runat="server" Width="100%" MaxLength="250" Rows="4"
                                TextMode="MultiLine" CssClass="textarea"  Enabled="false"></asp:TextBox>                        
                    </td>
                </tr>
            </table>

            <%--Botões--%>
            <table>
            <tr>
                <td>
                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Cadastrar" onclick="bt_gravar_Click"
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown" Visible="False" />
                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" Visible="False" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
