<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Londres_Obito.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Londres_Obito" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Protocolo de Londres</title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style1 {
            color: black;
            width: 737px;
        }

        .auto-style2 {
            color: black;
            width: 54px;
        }

        .auto-style3 {
            color: black;
            width: 218px;
        }

        .auto-style4 {
            color: black;
            width: 218px;
        }

        .auto-style5 {
            color: black;
            width: 541px;            

        }
        
        .auto-style7 {
            color: black;
            width: 220px;
        }
        .auto-style9 {
            height: 10px;
        }

        .textarea {
            /*resize: none;*/
            resize: vertical;
            overflow: auto;
        }

        /* teste*/
        table {
            border: 0;
        }

        .auto-style18 {
            color: black;
            width: 92px;
        }

        
    </style>

    <!-- Calendario-->
    <%--<link rel="stylesheet" href="http://code.jquery.com/ui/1.9.0/themes/base/jquery-ui.css" />--%>
    <%--<script src="http://code.jquery.com/jquery-1.8.2.js"></script>--%>
    <%--<script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>--%>

    <link rel="stylesheet" href="Css/jquery-ui-1.11.4.custom/jquery-ui.css" />
    <script src="Javascript/jquery-1.12.4.js"></script>
    <script src="Css/jquery-ui-1.11.4.custom/jquery-ui.js"></script>


    <script>

        $(function () {
            $("#dt_Prot_Lond_O").datepicker({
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

        function limitTextareaLine(e) {
            if (e.keyCode == 13 && $(this).val().split("\n").length >= $(this).attr('rows'))
            {
                return false;
            }
        }


        //$(document).ready(function () {
        //    var MaxLength = 250;
        //    $('#Tx_Obito_Laudo,#Tx_Obito_Cronologia,#Tx_Obito_Aspectos,#Tx_Obito_Fatores_Paciente,#Tx_Obito_Fatores_Tarefa,#Tx_Obito_Fatores_Individuais,#Tx_Obito_Fatores_Equipe,#Tx_Obito_Fatores_Ambiente_Trabalho,#Tx_Obito_Fatores_Organizacionais,#Tx_Mudancas').keypress(function (e) {
        //        if ($(this).val().length >= MaxLength) {
        //            e.preventDefault();
        //        }
        //    });
        //    $('textarea').keydown(limitTextareaLine);
        //});

        //$(document).ready(function () {
        //    var MaxLength = 500;
        //    $('#Tx_Obito_Obs').keypress(function (e) {
        //        if ($(this).val().length >= MaxLength) {
        //            e.preventDefault();
        //        }
        //    });
        //    $('textarea').keydown(limitTextareaLine);
        //});

        //$(document).ready(function () {
        //    var MaxLength = 500;
        //    $('#Tx_Obito_Avaliadora').keypress(function (e) {
        //        if ($(this).val().length >= MaxLength) {
        //            e.preventDefault();
        //        }
        //    });
        //    $('textarea').keydown(limitTextareaLine);
        //});




    </script>
    <!-- Fim Calendario-->

</head>

<body>
    <form id="form1" runat="server">       
        </br>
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


       <%-- <div>
            <table style="width: 100%">
                <tr>
                    <td id="td2" class="auto-style2">
                        <table border="1" style="width: 100%">
                            <tr>
                                <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%">
                                    <asp:Literal ID="Literal_Londres_Obito" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;font-size:14px">
                        <asp:Literal ID="Literal_Londres_Obito" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>


        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="LiteralCab1" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>


        <%--IDENTIFICAÇÃO DO PACIENTE--%>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Identidicacao" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table border="1" style="width: 100%">
            <%--Linha 1--%>
            <tr>
                <td class="Label" width="55%">Nome Completo:               
                    <asp:Label ID="ds_nome" runat="server" />
                </td>
                <td class="Label" width="20%">Prontuário:                
                    
                    <asp:Label ID="nr_prontuario" runat="server" />
                </td>
                <td class="Label" width="25%">Atendimento:
                    <asp:Label ID="nr_atendimento" runat="server" />
                </td>
            </tr>
        </table>

        <%--Linha 2--%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="25%">Data de Nascimento:           
                        <asp:Label ID="dt_nascimento" runat="server" />
                </td>
                <td class="Label" width="15%">Sexo:           
                        <asp:Label ID="dt_sexo" runat="server" />
                </td>
                <td class="Label" width="25%">Data de Internação:
                <asp:Label ID="dt_internacao" runat="server" />
                </td>
                <td class="Label" width="20%">Hora:
                <asp:Label ID="ds_hora" runat="server" />
                </td>
                <td class="Label" width="25%">Idade:
                <asp:Label ID="dt_idade" runat="server" />
                </td>
            </tr>
        </table>

        <%--Linha 3--%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="20%">Data do Óbito:
                <asp:Label ID="dt_obito" runat="server" />
                </td>
                <td class="Label" width="15%">Hora:
               <asp:Label ID="dt_obtio_hr" runat="server" />
                </td>
                <td class="Label" width="20%">Nº do atestado:
                <asp:Label ID="nr_atestado" runat="server" />
                </td>
                <td class="Label" width="25%">Constatado por:
                <asp:Label ID="nm_medico" runat="server" />
                </td>
                <td class="Label" width="20%" align="left">CRM:
                <asp:Label ID="nr_crm" runat="server" />
                </td>
            </tr>
        </table>

        <%-- Linha 4 --%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="100%">Causa básica do óbito:
                <asp:Label ID="ds_causa_obito" runat="server" />
                </td>
            </tr>
        </table>

        <%-- Linha 5 --%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="100%">Causas secundárias descritas no atestado: 
                <asp:Label ID="ds_causa_secundaria" runat="server" />
                </td>
            </tr>
        </table>

        <%-- Linha 6 --%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="60%">&nbsp;
                </td>
                <td class="Label" width="40%">Setor da ocorrência do óbito: 
                <asp:Label ID="ds_setor" runat="server" />
                </td>
            </tr>
        </table>


        <%-- Linha 7 --%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="80%">Diagnóstico de Internação:
                    <asp:Label ID="ds_diag" runat="server" />
                </td>
                <td class="Label" width="20%">CID:
                <asp:Label ID="nr_cid" runat="server" />
                </td>
            </tr>
        </table>

        <%-- Linha 8 --%>
        <table border="1" width="100%">
            <tr>
                <td class="Label" width="80%">Diagnósticos secundários:
                    <asp:Label ID="ds_diag_sec" runat="server" />
                </td>
            </tr>
        </table>

        <%-- Linha 9 --%>
        <table border="1" width="100%">
            <tr>
                <td class="auto-style18">Notificação:</td>
                <td>
                    <asp:Label ID="nr_notificacao" runat="server" Visible="false" />
                    <asp:Label ID="nr_prodecente" runat="server" />
                </td>
            </tr>
        </table>

        <div></div>
        <div>
            <hr />
        </div>
        

        <div>
            <hr />
        </div>

        <%--FASE I – RELATÓRIO DE VERIFICAÇÃO DE ÓBITOS--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Fase1" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

       
            <table border="0" style="width: 100%; height: 71px;">
                <tr>
                    <td class="auto-style1">O Óbito se deu antes do início do tratamento?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Inicio_Tratamento" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>                            
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">O Óbito ocorreu durante ato cirúrgico ou anestésico?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Cirurgico_Anestesico" runat="server"  
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">O Óbito ocorreu no pós operatório imediato?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Operatório_Imediato" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">Foi solicitada avaliação ou parecer do paciente para o atendimento emergencial?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Atendimento_Emergencial" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="3">Não se Aplica</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <span class="auto-style1" style="width: 183px; text-align: right">Se sim. Qual(is):&nbsp;
                        </span>
                        <span>
                            <asp:TextBox ID="Tx_Obito_Atendimento_Emergencial" runat="server" 
                                MaxLength="200" Width="87%"
                                ></asp:TextBox>
                        </span>
                    </td>
                </tr>


                <tr>
                    <td class="auto-style1">Houve dificuldade de acesso ou ausência de medidas para evitar a causa?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Evitar_Causa" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">As medidas para evitar a causa foram tomadas?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Causa_Foram_Tomadas" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">A família quis que medidas para evitar a causa fossem tomadas?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Causa_Fossem_Tomadas" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">Se não. Houve registro específico no prontuário?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Especifico_Prontuario" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="3">Não se Aplica</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">Há probabilidade que manifestações da causa pudessem ter sido reconhecidas antes?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Reconhecidas_Antes" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">As manifestações da causa foram reconhecidas / comunicadas com evidência do desencadeamento da morte?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Desencadeamento_Morte" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">O diagnóstico era tratável?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Diagnóstico_Tratavel" runat="server"
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style1">O relato no prontuário da assistência ao óbito estava inconsistente?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Inconsistente" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>

            <table border="0" style="width: 100%">
                <tr>
                    <td style="color: black; width: 620px">A assistência ao paciente, quando ocorrido o óbito foi considerada:</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Foi_Considerada" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb2">
                            <asp:ListItem Value="1">Inconclusiva</asp:ListItem>
                            <asp:ListItem Value="2">Insatisfatória</asp:ListItem>
                            <asp:ListItem Value="3">Satisfatória</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>

            <table border="0" style="width: 100%">

                <tr>
                    <td class="auto-style1">O óbito foi considerado</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_considerado" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb3">
                            <asp:ListItem Value="1">Justificado</asp:ListItem>
                            <asp:ListItem Value="2">Inesperado</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Encaminhado para necropsia?</td>
                    <td style="position: relative;color:black;text-align:right">
                        <asp:RadioButtonList ID="Rd_Obito_Necropsia" runat="server" 
                            RepeatDirection="Horizontal" Class="posicao_rb">
                            <asp:ListItem Value="2">Não</asp:ListItem>
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>

            </table>
        </BR>

        <table border="1" style="width: 100%">
            <tr>
                <td class="auto-style3">Laudo</td>
                <td>
                    <asp:TextBox ID="Tx_Obito_Laudo" runat="server" 
                         TextMode="multiline" Rows="3" CssClass ="textarea"
                        Width="860px"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td class="auto-style3">Observações</td>
                <td>
                    <asp:TextBox ID="Tx_Obito_Obs" runat="server" 
                        TextMode="multiline" Rows="5" CssClass ="textarea"
                        Width="860px"></asp:TextBox>
                </td>
                <%--<td>                    
                        <asp:TextBox ID="Tx_Obito_Obs" runat="server" Width="860px" MaxLength="770" Rows="7"
                            TextMode="multiline" CssClass ="textarea"></asp:TextBox>                   
                </td>--%>

            </tr>
        </table>

        <%--FASE II - INVESTIGAÇÃO--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Fase2"  runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">

                <tr>
                    <td class="auto-style4">Cronologia do evento</td>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Obito_Cronologia" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%" ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style4">Aspectos Relevantes</td>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Obito_Aspectos" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%"></asp:TextBox>
                    </td>
                </tr>

            </table>
        </div>

        <%--FASE II - INVESTIGAÇÃO--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td colspan="2" width="71%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Fase2_2" runat="server"></asp:Literal>
                    </td>
                    <td colspan="1" width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Fase2_22" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">

                <tr>
                    <td class="auto-style7">Fatores do Paciente</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Obito_Fatores_Paciente" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="98%"
                           ></asp:TextBox>
                    </td>
                    <td>
                    <asp:TextBox ID="Tx_Obito_Fatores_Paciente_Rec" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%"
                            ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style7">Fatores da Tarefa</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Obito_Fatores_Tarefa" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="98%" 
                            ></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="Tx_Obito_Fatores_Tarefa_Rec" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%"
                            ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style7">Fatores Individuais (dos profissionais)</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Obito_Fatores_Individuais" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="98%"
                            ></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="Tx_Obito_Fatores_Individuais_Rec" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%" 
                            ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style7">Fatores da Equipe</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Obito_Fatores_Equipe" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="98%"
                            ></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="Tx_Obito_Fatores_Equipe_Rec" runat="server"
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%" 
                            ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style7">Fatores do Ambiente de Trabalho</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Obito_Fatores_Ambiente_Trabalho" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="98%" 
                            ></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="Tx_Obito_Fatores_Ambiente_Trabalho_Rec" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%"
                            ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style7">Fatores Organizacionais e Administrativos</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Obito_Fatores_Organizacionais" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="98%" 
                           ></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="Tx_Obito_Fatores_Organizacionais_Rec" runat="server" 
                            TextMode="multiline" Rows="3" CssClass ="textarea"
                            Width="100%" 
                            ></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>




        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Conclusao" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        





        <div>
            <table  border="0" style="width: 100%; height: 31px;">
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Inconclusivo" runat="server" Text="&nbsp;Inconclusivo" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Inevitavel" runat="server" Text="&nbsp;Inevitável" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Evidencias" runat="server" Text="&nbsp;Com evidências para a evitabilidade" /></span>
                        <span class="Largura1"></span>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Evitavel" runat="server" Text="&nbsp;Evitável" /></span>
                    </td>
                </tr>
            </table>
        </div>

         <table border="1" style="width: 100%">
            <tr>
                <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                    <asp:Literal ID="Literal_Fase3" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%;">
            <tr>
                <td>
                    <span class="Resp1">
                        <asp:TextBox ID="Tx_Mudancas" runat="server" Width="1079px" Rows="7"
                            TextMode="MultiLine"  CssClass ="textarea"></asp:TextBox>
                        <%--TextMode="MultiLine"  CssClass ="textarea" onpaste="return false;"></asp:TextBox>--%>
                    </span>
                </td>
            </tr>
        </table>

         <table border="1" style="width: 100%">
            <tr>
                <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                    <asp:Literal ID="Literal_Avaliadora" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%;">
            <tr>
                <td>
                    <span class="Resp1">
                        <asp:TextBox ID="Tx_Obito_Avaliadora" runat="server" Width="1079px" Rows="7"
                            TextMode="MultiLine"  CssClass ="textarea"
                            ></asp:TextBox>
                        <%--TextMode="MultiLine"  CssClass ="textarea" onpaste="return false;"></asp:TextBox>--%>
                    </span>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td></td>
                <td></td>
                <td style="Width: 20%">
                    <asp:Label ID="Label1" runat="server" Text="Rio de Janeiro:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="dt_Prot_Lond_O" runat="server" Width="90px"></asp:TextBox>
                </td>
            </tr>
        </table>

        <%--Botões--%>
        <table>
            <tr>
                <td>
                    <asp:button id="bt_gravar" cssclass="Botao" runat="server" text="Salvar" onclick="bt_gravar_Click"
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown" />
                </td>

                <td>
                    <asp:button id="bt_enviar_qualidade" cssclass="Botao" runat="server" text="Enviar" onclick="bt_enviar_Click"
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
