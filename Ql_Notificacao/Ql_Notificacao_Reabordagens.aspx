<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Reabordagens.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Reabordagens" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Análise de Reabordagens Cirúrgicas</title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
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
            $('#Tx_Investigacao,#Tx_Observacoes,#Tx_Laudo,#Tx_AnalisePaciente,#Tx_AnalisePacienteRec,#Tx_AnaliseTarefa,#Tx_AnaliseTarefaRec,#Tx_AnaliseEquipe,#Tx_AnaliseEquipeRec,#Tx_AnaliseIndividuais,#Tx_AnaliseIndividuaisRec,#Tx_AnaliseAmbiente,#Tx_AnaliseAmbienteRec,#Tx_AnaliseOrganizac,#Tx_AnaliseOrganizacRec,#Tx_Mudancas').keydown(limitTextareaLine);

            
        });


        $(document).ready(function () {
            var MaxLength = 250;
            $('#Tx_Investigacao,#Tx_Observacoes,#Tx_Laudo,#Tx_AnalisePaciente,#Tx_AnaliseTarefa,#Tx_AnaliseEquipe,#Tx_AnaliseIndividuais,#Tx_AnaliseAmbiente,#Tx_AnaliseOrganizac,#Tx_Mudancas').keypress(function (e) {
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
    <!-- Fim Calendario-->



</head>

<body>
    <form id="form1" runat="server">
        <div>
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
        </div>


        <div>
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
        </div>

        <%--Identificação do Paciente / Setor--%>
        <%--1-Identificação da Paciente:--%>
        <div >
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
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
                            Width="100%" 
                            Height="134px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <%--2-Investigação:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal2" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Investigacao" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%" 
                            ></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <%--3- Reabordagem Cirúrgica:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal3" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>

            <table border="0" style="width: 100%; height: 31px;">
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabAte48hr" runat="server" Text="&nbsp; Reabordagem em até <strong> 48 horas  </strong>após a primeira cirurgia." /></span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabEntre48hr" runat="server" Text="&nbsp; <strong>Reabordagem entre 48 horas e 14 dias após a primeira cirurgia</strong>" /></span>
                    </td>
                </tr>
            </table>
            <table border="0" style="width: 100%; height: 31px;">
                <tr>
                    <td style="Width: 20%">
                        <asp:Label ID="Label1" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="Dt_ReabData" runat="server" Width="90px"></asp:TextBox>
                    </td>
                    <td class="auto-style8">
                        <asp:Label ID="Label2" runat="server" Text="LOCAL:" ForeColor="Black"></asp:Label></td>
                    <%--<td style="position: relative; color: black; text-align: right; top: 2px; left: 246px; width: 714px;">--%>
                    <td style="color: black; text-align: left; top: 2px; left: 257px; width: 703px;">
                        <asp:RadioButtonList ID="Rd_Local" runat="server"
                            RepeatDirection="Horizontal">
                            <asp:ListItem Value="1">Perinatal Laranjeiras</asp:ListItem>
                            <asp:ListItem Value="2"> Perinatal Barra</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style9" colspan=" 3">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabNeonatal" runat="server" Text="&nbsp;Neonatal" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabCardiaca" runat="server" Text="&nbsp;Cardíaca" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabGinecologica" runat="server" Text="&nbsp;Ginecológica" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabObstetrica" runat="server" Text="&nbsp;Obstétrica" /></span>
                        <span class="Largura1"></span>
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_ReabPlastica" runat="server" Text="&nbsp;Plástica" /></span>
                        <span class="Largura1"></span>

                        <span class="auto-style1" style="width: 183px; color: black">Outras:&nbsp;<span>
                            <asp:TextBox ID="Tx_ReabOutras" runat="server" MaxLength="30" Width="200px"></asp:TextBox>
                        </span>
                </tr>
            </table>
        </div>

        <%--3.1 - Motivo do retorno da paciente ao Centro Cirúrgico:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal3_1" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>

            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_RetAnestesicas" runat="server" Text="&nbsp;Reabordagem devido a complicações anestésicas (Exemplos: Cefaleia Pós Raqui - Blood Patch)." /></span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; color: black">ESPECIFICAR::&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_RetAnestesicasEsp" runat="server" MaxLength="200" Width="89%"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_RetCirurgicas" runat="server" Text="&nbsp;Reabordagem devido a complicações cirurgicas (Exemplos: HTA, abscesso, hematoma, curetagem)." /></span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; color: black">ESPECIFICAR::&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_RetCirurgicasEsp" runat="server" MaxLength="200" Width="89%"></asp:TextBox>
                        </span>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Rethemotransfusao" runat="server" Text="&nbsp; Necessidade de hemotransfusão" /></span>
                        <%--<span class="auto-style1" style="color: black;text-align:center">QUAIS:&nbsp;--%>
                        <span class="Largura1"></span>
                        <span class="Perg1" style="color: black">QUAIS:&nbsp;                                    
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_RethemotransfusaoQual" runat="server" MaxLength="200" Width="763px"></asp:TextBox>
                        </span>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_RetEstrategico" runat="server" Text="&nbsp;Uso do estoque estratégico" /></span>
                    </td>
                </tr>
            </table>

            <%--4- Itens de Segurança conformes/checados na 1ª internação:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                            <asp:Literal ID="Literal4" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>



             <table border="0" style="width: 100%; height: 71px;">



                 <tr>
                     <td class="auto-style1">A) Exames trazidos na internação: </td>

                     <%---- teste ----%>
                     <%--<asp:ScriptManager runat="server" ID="sm">
                     </asp:ScriptManager>
                     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                         <ContentTemplate>--%>

                             <td style="position: relative; color: black; text-align: right">
                                 <asp:RadioButtonList ID="Rd_SegurancaA" runat="server"
                                     RepeatDirection="Horizontal" Class="posicao_rb"
                                     AutoPostBack="true" OnSelectedIndexChanged="Rd_SegurancaA_SelectedIndexChanged">
                                     <asp:ListItem Value="1">Sim</asp:ListItem>
                                     <asp:ListItem Value="3">Parcial</asp:ListItem>
                                     <asp:ListItem Value="2">Não</asp:ListItem>
                                 </asp:RadioButtonList>
                             </td>


                         <%--</ContentTemplate>
                     </asp:UpdatePanel>--%>

                 </tr>

                 <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Descrever quais:&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_SegurancaAObs" runat="server" MaxLength="200" Width="950px"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">B) Todos os termos de consentimentos assindados - TCLE - (Cirúrgico, Anestésico, Hemoterápico, Cesária):</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaB" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaC" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaD" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaE" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaF" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaG" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaH" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaI" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaJ" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            AutoPostBack="true" OnSelectedIndexChanged="Rd_SegurancaJ_SelectedIndexChanged">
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
                            <asp:TextBox ID="Tx_SegurancaJObs" runat="server" MaxLength="200" Width="950px"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">K) Ocorreu evento adverso no Centro Cirúrgico na primeira abordagem [descrever]:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaK" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            AutoPostBack="true" OnSelectedIndexChanged="Rd_SegurancaK_SelectedIndexChanged">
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
                            <asp:TextBox ID="Tx_SegurancaKObs" runat="server" MaxLength="200" Width="950px"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">L) Verificação de sinais vitais no pós operatório conforme o risco:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaL" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaM" runat="server"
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
                        <asp:RadioButtonList ID="Rd_SegurancaN" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            AutoPostBack="true" OnSelectedIndexChanged="Rd_SegurancaN_SelectedIndexChanged">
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
                            <asp:TextBox ID="Tx_SegurancaNObs" runat="server" MaxLength="200" Width="950px"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">O) Houve alteração laboratorial:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaO" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb"
                            AutoPostBack="true" OnSelectedIndexChanged="Rd_SegurancaO_SelectedIndexChanged">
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
                            <asp:TextBox ID="Tx_SegurancaOObs" runat="server" MaxLength="200" Width="950px"></asp:TextBox>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">P) Foi transfundida durante a internação:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaP" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="3">Parcial</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Q) Solicitação de prorrogação da alta.</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaQ" runat="server"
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
                            <asp:TextBox ID="Tx_SegurancaQDias" runat="server" MaxLength="10" Width="4%"></asp:TextBox>
                        </span>
                    </td>
                </tr>


                <tr>
                    <td class="auto-style1">R) Infecção de Sítio Cirúrgico - ISC:</td>
                    <td style="position: relative; color: black; text-align: right">
                        <asp:RadioButtonList ID="Rd_SegurancaR" runat="server"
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
                        <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                            <asp:Literal ID="Literal5" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>
            <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Observacoes" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%" 
                            Height="82px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

            <%--6 - Laudo da Patologia/Hipótese Diagnóstica:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="99%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                            <asp:Literal ID="Literal6" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>
            <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Laudo" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="100%"
                            Height="82px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

            <%--7- Desfecho do evento:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                            <asp:Literal ID="Literal7" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </div>

            <div>
                <table border="1" style="width: 100%">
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
                            <asp:TextBox  ID="Tx_DesfechoHta" runat="server" Width="39px"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoBakri" runat="server" Width="198px"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoSutura" runat="server" Width="39px"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoCuretagem" runat="server" Width="70px"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoParalisia" runat="server" Width="56px"></asp:TextBox>></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoSequelas" runat="server" Width="259px"></asp:TextBox></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoObito" runat="server" Width="106px"></asp:TextBox>></td>
                        <td class="tddesfecho">
                            <asp:TextBox ID="Tx_DesfechoOutros" runat="server" Width="39px"></asp:TextBox>></td>
                    </tr>--%>

                    <tr>
                    <td>
                            <asp:TextBox  ID="Tx_DesfechoHisterec" runat="server" Width="97%" MaxLength="14"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoBakri" runat="server" Width="97%" MaxLength="29"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoCuretagem" runat="server" Width="97%" MaxLength="11"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_Desfechoanestesico" runat="server" Width="97%" MaxLength="30"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_Desfechopcr" runat="server" Width="97%" MaxLength="6"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoLesao" runat="server" Width="97%" MaxLength="27"></asp:TextBox></td>
                    <td>
                            <asp:TextBox ID="Tx_DesfechoOutros" runat="server" Width="90%" MaxLength="22" Style="padding:0;border-spacing:0"></asp:TextBox>></td>
                    </tr>
                </table>
            </div>

            <%--8- Análise dos Fatores Contribuintes:--%>
            <div>
                <table border="1" style="width: 100%">
                    <tr>
                        <td colspan="2" width="71%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                            <asp:Literal ID="Literal8" runat="server"></asp:Literal>
                        </td>
                        <td colspan="1" width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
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
                                Width="99%" 
                                Height="60px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnalisePacienteRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                Height="60px"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores da Tarefa</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseTarefa" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%"
                                Height="60px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseTarefaRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                Height="60px"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores da Equipe</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseEquipe" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" 
                                Height="60px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseEquipeRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                Height="60px"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores Individuais</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseIndividuais" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" 
                                Height="60px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseIndividuaisRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                Height="60px"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores do Ambiente de Trabalho</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseAmbiente" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" 
                                Height="60px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseAmbienteRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                Height="60px"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style7">Fatores Organizacionais e Administrativos</td>
                        <td class="auto-style5">
                            <asp:TextBox ID="Tx_AnaliseOrganizac" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="99%" 
                                Height="60px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="Tx_AnaliseOrganizacRec" runat="server"
                                TextMode="multiline" Rows="3" CssClass="textarea"
                                Width="98%" MaxLength="50"
                                Height="60px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </div>


            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal9" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>

            <table border="0" style="width: 100%;">
                <tr>
                    <td>                        
                            <asp:TextBox ID="Tx_Mudancas" runat="server" Width="100%"  Rows="4"
                                TextMode="MultiLine" CssClass="textarea" ></asp:TextBox>                
                    </td>
                </tr>
            </table>

            <%--Botões--%>
            <table>
                <tr>
                    <td>
                        <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Salvar e Enviar" onclick="bt_gravar_Click"
                            onclientclick="return ValidaForm();" xmlns:asp="#unknown" />
                    </td>
                    <td>
                        <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" />
                    </td>
                </tr>
            </table>
    </form>
</body>
</html>
