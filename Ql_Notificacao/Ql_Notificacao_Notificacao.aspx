<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Notificacao.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Notificacao" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <%--<meta http-equiv="REFRESH" content="60" />--%>
    <script src="Grid.js" type="text/javascript"></script>
    <script src="Util.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />

    <%-- Método de JS dentro do projeto --%>        
    <link rel="stylesheet" href="javascript/jquery-ui.css" />
    <script src="javascript/jquery-1.12.4.js"></script>
    <script src="javascript/jquery-ui.js"></script>

    <!-- Calendario-->
    <script>
        $(function () {
            $("#dt_evento").datepicker({
                dateFormat: 'dd/mm/yy',
                dayNames: ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado', 'Domingo'],
                dayNamesMin: ['D', 'S', 'T', 'Q', 'Q', 'S', 'S', 'D'],
                dayNamesShort: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb', 'Dom'],
                monthNames: ['Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho', 'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'],
                monthNamesShort: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez']
            });
        });
    </script>
    <!-- Fim Calendario-->

    <!-- Message Box -->
    <script type="text/javascript">
        var isSubmitted = false;



        function validateFormAndPreventDoubleClick() {
            var isFormValid = ValidaForm();
            var shouldSendForm = false;

            if (isFormValid && !isSubmitted) {
                shouldSendForm = preventMultipleSubmissions();
            }

            return shouldSendForm;
        }

        function ValidaForm() {
            var msg = '';
            if (document.getElementById('dt_evento').value.trim() == '') {
                msg = msg + 'Data é obrigatória! \n';
                document.getElementById('dt_evento').focus();
            }
            if (document.getElementById('tx_descevento').value.trim() == '') {
                msg = msg + 'Descrição do incidente / evento é um campo obrigatório! \n';
                document.getElementById('tx_descevento').focus();
            }
            if (document.getElementById('tx_correcao').value.trim() == '') {
                msg = msg + 'Medida de correção imediata é um campo obrigatório! \n';
                document.getElementById('tx_correcao').focus();
            }
            if (document.getElementById('dl_estabelecimento').value.trim() == '-1') {
                msg = msg + 'Estabelecimento é obrigatório! \n';
                document.getElementById('dl_estabelecimento').focus();
            }
            if (document.getElementById('dl_notificante').value.trim() == '-1') {
                msg = msg + 'Setor que nofiticou o evento é obrigatório! \n';
                document.getElementById('dl_notificante').focus();
            }
            if (document.getElementById('dl_notificado_multiple').value.trim() == '' || document.getElementById('dl_notificado_multiple').value.trim() == '-1') {
                msg = msg + 'Setor notificado é obrigatório! \n';
                document.getElementById('dl_notificado_multiple').focus();
            }
            if (document.getElementById('ch_Qst41').checked == true && document.getElementById('tx_Qst41').value.trim() == '') {
                msg = msg + 'Campo Especificar é obrigatório já que Outros (Especificar) está clicado! \n';
                document.getElementById('tx_Qst41').focus();
            }
            if (document.getElementById('dl_Turno').value.trim() == '0') {
                msg = msg + 'Turno da  nofiticação do evento é obrigatório! \n';
                document.getElementById('dl_Turno').focus();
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

        function preventMultipleSubmissions() {

            if (!isSubmitted) {                
                $('#bt_enviar').val('Enviando.. Favor aguardar..');
                isSubmitted = true;    
                return true;                    
            }
            else {
                return false;
            }

        }

    </script>
    
    <style type="text/css">
        .auto-style1 {
            height: 6px;
            width: auto;
        }

        .checkB label {
            position: relative;
            top: -2px;
        }

        .auto-style2 {
            background-color: #D5969F;
            white-space: nowrap;
            padding: 3px 3px 3px 3px;
            font-size: 15px;
        }

        .auto-style3 {
            width: 155px;
        }

        .auto-style4 {
            height: 6px;
            width: 324px;
        }

        .auto-style5 {
            height: 6px;
            width: 280px;
        }

        .auto-style7 {
            width: 757px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>

        <table border="0" cellpadding="0" cellspacing="0" id="Table1" style="width: 100%; height: 100%;" class="MainTable">
            <tr>
                <td colspan="3" style="text-align: center;" class="Cabecalho">
                    <table border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>&nbsp;&nbsp;</td>
                            <td align="left" valign="middle" class="auto-style3">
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
            </tr>
        </table>

        <table id="Table2" runat="server" height="159px" width="100%">

            <%--Linha 01--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst4" runat="server" Text="Acidente do colaborador com material biológico" ForeColor="Black" 
                    onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst3" runat="server" Text="Erro na administração de hemoderivados" ForeColor="Black"
                    onchange ="ch_Classificacao(this);"/>
                </td>
                 <td class="auto-style1">
                <%--    <asp:CheckBox ID="ch_Qst41" runat="server" Text="Outros (Especificar)" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst41_CheckedChanged" /></td>--%>
                <asp:CheckBox ID="ch_Qst41" runat="server" Text="Outros (Especificar)" ForeColor="Black" 
                    onchange ="ch_Classificacao(this);" />
                </td>
               
            </tr>
            <%--Linha 02--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst31" runat="server" Text="Broncoaspiração" ForeColor="Black" 
                    onchange ="ch_Classificacao(this);"/></td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst26" runat="server" Text="Extubação acidental" ForeColor="Black" 
                     onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <%--<asp:TextBox ID="tx_Qst41" runat="server" Width="100%" Visible="False"></asp:TextBox></td>--%>
                    <asp:TextBox ID="tx_Qst41" runat="server" Width="90%" Visible="True" Enabled="false" Height="22px"></asp:TextBox>
                </td>
            </tr>
            <%--Linha 03--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst2" runat="server" Text="Circulação de pessoas sem identificação" ForeColor="Black" 
                     onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst38" runat="server" Text="Falha na identificação de bebês" ForeColor="Black" 
                    onchange ="ch_Classificacao(this);"/>
                </td>
                 <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst40" runat="server" Text="Parto no leito" ForeColor="Black"
                     onchange ="ch_Classificacao(this);"/>
                </td>
            </tr>
            <%--Linha 04--%>
            <tr>
                <td class="auto-style1">
                    <%--<asp:CheckBox ID="ch_Qst9" runat="server" Text="Cirurgia:" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst9_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst9" runat="server" Text="Cirurgia:" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);" Enabled="True" onclick="return false;" CssClass="checkbox_disabled"/>
                                       
                    <%--<asp:CheckBox ID="ch_Qst10" runat="server" Text="paciente errado" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst10_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst10" runat="server" Text="paciente errado" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst11" runat="server" Text="sítio errado" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst11_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst11" runat="server" Text="sítio errado" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>
                </td>

                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst46" runat="server" Text="Falta de luz com falha no gerador" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <%--<asp:CheckBox ID="ch_Qst42" runat="server" Text="Parto sem assistência: " AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst42_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst42" runat="server" Text="Parto sem assistência: " ForeColor="Black"
                        CssClass="checkbox_disabled" Enabled="true"
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst45" runat="server" Text="anestesista" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst45_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst45" runat="server" Text="anestesista" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst43" runat="server" Text="obstetra" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst43_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst43" runat="server" Text="obstetra" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst44" runat="server" Text="pediatra" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst44_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst44" runat="server" Text="pediatra" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);" CssClass="checkbox_filho"/>
                </td>
            </tr>
            <%--Linha 05--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst1" runat="server" Text="Demora na avaliação das Especialidades" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst21" runat="server" Text="Flebite" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst29" runat="server" Text="Perda ou dano de dispositivo (SNE, TOT, AVP, TQT, etc.)" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
            </tr>
            <%--Linha 06--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst39" runat="server" Text="Demora na entrega de exames laboratoriais" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst28" runat="server" Text="Incêndio" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <%--<asp:CheckBox ID="ch_Qst22" runat="server" Text="Queda: " ForeColor="Black" />--%>
                    <asp:CheckBox ID="ch_Qst22" runat="server" Text="Queda: " ForeColor="Black" 
                        CssClass="checkbox_disabled" Enabled="true"
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst23" runat="server" Text="paciente" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst23_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst23" runat="server" Text="paciente" ForeColor="Black"
                         onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst24" runat="server" Text="outro" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst24_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst24" runat="server" Text="outro" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>

                </td>
            </tr>
            <%--Linha 07--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst8" runat="server" Text="Desabastecimento de gases (ar comprimido / oxigênio medicinal)" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst25" runat="server" Text="Infusão de solução enteral em via parenteral" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst13" runat="server" Text="Queimadura" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
            </tr>
            <%--Linha 08--%>
            <tr>
                <td class="auto-style1">
                    <%--<asp:CheckBox ID="ch_Qst33" runat="server" Text="Equipamento de suporte à vida" ForeColor="Black" />--%>
                    <asp:CheckBox ID="ch_Qst33" runat="server" Text="Equipamento de suporte à vida" ForeColor="Black"  
                    Enabled="True" onclick="return false;" CssClass="checkbox_disabled"
                    onchange ="ch_Classificacao(this);" />

                    <%--<asp:CheckBox ID="ch_Qst34" runat="server" Text="Falha" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst34_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst34" runat="server" Text="Falha"  ForeColor="Black" 
                    onchange ="ch_Classificacao(this);" />

                    <%--<asp:CheckBox ID="ch_Qst35" runat="server" Text="Falta" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst35_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst35" runat="server" Text="Falta"  ForeColor="Black" 
                    onchange ="ch_Classificacao(this);" />

                </td>

                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst27" runat="server" Text="Lesões de septo nasal provocadas por CPAP" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst5" runat="server" Text="Reações transfusionais" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
            </tr>
            <%--Linha 09--%>
            <tr>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst12" runat="server" Text="Erro de dieta (Especificar)" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst20" runat="server" Text="Lesão por pressão" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst32" runat="server" Text="Sequestro de RN" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
            </tr>
            <%--Linha 10--%>
            <tr>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_Qst12" runat="server" Width="90%" Visible="True" Enabled="false" Height="22px"></asp:TextBox>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst30" runat="server" Text="Material / medicamento com validade vencida" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst7" runat="server" Text="Transmissão cruzada de infecção por multirresistentes" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                
            </tr>
            <%--Linha 11--%>
            <tr>
                <td class="auto-style1">
                    <%--<asp:CheckBox ID="ch_Qst14" runat="server" Text="Erro de medicação:" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst14_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst14" runat="server" Text="Erro de medicação:" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);" CssClass="checkbox_disabled" Enabled="true" />

                    <%--<asp:CheckBox ID="ch_Qst19" runat="server" Text="dose" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst19_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst19" runat="server" Text="dose" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst16" runat="server" Text="droga" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst16_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst16" runat="server" Text="droga" ForeColor="Black"
                        onchange ="ch_Classificacao(this);" />

                    <%--<asp:CheckBox ID="ch_Qst17" runat="server" Text="horário" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst17_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst17" runat="server" Text="horário" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);"/>

                    <%--<asp:CheckBox ID="ch_Qst15" runat="server" Text="paciente" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst15_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst15" runat="server" Text="paciente" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);" />

                    <%--<asp:CheckBox ID="ch_Qst18" runat="server" Text="via" AutoPostBack="true" ForeColor="Black" OnCheckedChanged="ch_Qst18_CheckedChanged" />--%>
                    <asp:CheckBox ID="ch_Qst18" runat="server" Text="via" ForeColor="Black" 
                        onchange ="ch_Classificacao(this);" />
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst6" runat="server" Text="Morte ou dano relacionado à falta / demora no atendimento" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>
                               <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst36" runat="server" Text="Troca de RN" ForeColor="Black" 
                         onchange ="ch_Classificacao(this);"/>
                </td>

                <td class="auto-style1"></td>
            </tr>
            <%--Linha 12--%>
            <tr>
                <td class="auto-style1">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    &nbsp;              
                </td>
                
                <td class="auto-style1"></td>
            </tr>

            <tr>
                <td colspan="3" align="center" class="tdMenu">Descrever onde o incidente /evento foi identificado.</td>
            </tr>
        </table>

        <table>
            <tr>
                <td colspan="2">
                    <asp:Label ID="Label1" runat="server" Text="Data do Incidente:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="dt_evento" runat="server" Width="90px"
                        OnTextChanged="dt_evento_TextChanged"
                        ></asp:TextBox>                        
                </br></br>
                    <asp:Label ID="LblTurno" runat="server" Text="Ocorrido em que turno?" ForeColor="Black"></asp:Label>
                    <asp:DropDownList ID="dl_Turno" runat="server" OnSelectedIndexChanged="dl_Turno_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Diurno"  Value="1" />
                            <asp:ListItem Text="Noturno" Value="2" />                            
                    </asp:DropDownList>
                </td>

                <td>
                    <asp:Label ID="Label9" runat="server" Text="&nbsp;&nbsp;&nbsp;Estabelecimento:" ForeColor="Black"></asp:Label>
                    <asp:DropDownList ID="dl_estabelecimento" runat="server" OnSelectedIndexChanged="dl_estabelecimento_SelectedIndexChanged"></asp:DropDownList>
                    <%--<asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_estabelecimento_SelectedIndexChanged"></asp:DropDownList>--%>
                </td>

                <td style="margin-left: 40px">
                    <asp:Label ID="Label3" runat="server" Text="&nbsp;&nbsp;&nbsp;Setor que nofiticou o evento:" ForeColor="Black"></asp:Label>
                    <asp:DropDownList ID="dl_notificante" runat="server" OnSelectedIndexChanged="dl_notificante_SelectedIndexChanged"></asp:DropDownList>
                </td>
                <td>
                    <asp:Label ID="Label10" runat="server" Text="Setor notificado:" ForeColor="Black"
                        Style="text-align: center; height: 104px">
                    </asp:Label>
                </td>
                <td>
                    <asp:ListBox ID="dl_notificado_multiple" runat="server" SelectionMode="Multiple"
                        
                        OnSelectedIndexChanged="dl_notificado_multiple_SelectedIndexChanged"
                        ToolTip="Selecione na lista até 4 setores notificados. Utilize a tecla 'Ctrl' para marcar ou desmarcar quando houver mais de um setor."
                        Rows="6" Width="300px" TabIndex="95"></asp:ListBox>
                </td>
            </tr>
        </table>

        <table id="Table3" runat="server" height="159px" width="100%">
            <tr>
                <td colspan="3" align="center" class="tdMenu">Descrição do incidente / evento:(Descrever detalhadamente o evento ocorrido) / Foi identificada alguma causa do incidente?</td>
            </tr>

            <tr>
                <td colspan="3" class="auto-style2">
                    <asp:TextBox ID="tx_descevento" runat="server" Rows="5" Width="99%" Height="60px" TextMode="MultiLine"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center" class="tdMenu">Foi realizada uma medida de correção imediata? (Por você ou qualquer outra pessoa)</td>
            </tr>
            <tr>
                <td colspan="3" class="auto-style2">
                    <asp:TextBox ID="tx_correcao" runat="server" Rows="5" Width="99%" Height="50px" TextMode="MultiLine"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center" class="tdMenu">Dados do PACIENTE</td>
            </tr>
            <tr>

                <td class="auto-style5">
                    <asp:Label ID="Label7" runat="server" Text="Nº do Atendimento:" ForeColor="Black"></asp:Label>

                    <asp:TextBox ID="cd_prontuario" runat="server" Width="35%"
                        onkeydown="return (!((event.keyCode>=65 && event.keyCode <= 95) || event.keyCode >= 106) && event.keyCode!=32);"
                        AutoPostBack="true"
                        OnTextChanged="cd_prontuario_TextChanged"></asp:TextBox>
                     <%--AutoPostBack="true" OnTextChanged="cd_prontuario_TextChanged"></asp:TextBox>--%>
                </td>

                <td class="auto-style4">
                    <asp:Label ID="Label4" runat="server" Text="Nome:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_paciente" runat="server" Width="70%" ReadOnly="True" BackColor="Silver"></asp:TextBox>
                </td>

                <td class="auto-style4">
                    <asp:Label ID="Label8" runat="server" Text="Local da Internação:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_locint" runat="server" Width="60%" ReadOnly="True" BackColor="Silver"></asp:TextBox>
                </td>

            </tr>
            <tr>
                <td colspan="3" align="center" class="tdMenu">Notificação de Desvio de Qualidade</td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:CheckBox ID="ch_Qst47" runat="server" Text="Material/produto/saneante" ForeColor="Black" /></td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst48" runat="server" Text="Equipamento Médico" ForeColor="Black" /></td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Qst49" runat="server" Text="Medicamento" ForeColor="Black" /></td>
            </tr>
            <tr>
                <td colspan="3" align="center" class="tdMenu">Nome completo e E-mail do Notificante:</td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:Label ID="Label5" runat="server" Text="Nome" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_nome" runat="server" Width="80%" OnTextChanged="tx_nome_TextChanged"></asp:TextBox>
                </td>
                <td>
                    <asp:Label ID="Label6" runat="server" Text="E-mail: " ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_email" runat="server" Width="50%"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td class="auto-style4">
                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Gravar" onclick="bt_enviar_Click"
                         xmlns:asp="#unknown" height="30px"      
                    onclientclick="return validateFormAndPreventDoubleClick();" />
                    <%--    onclientclick="return ValidaForm();" />--%>
                    
                        <%--onclientclick="return Check();" />--%>

                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" Height="30px" />
                    &nbsp;</td>
            </tr>

        </table>

    </form>

    <script>        

        //function desmarcar_checkbox(id) {
        //    $("#" + id).prop("checked", false);
        //}        
        //function enable_checkbox(id) {
        //    $("#" + id).attr("disabled", false);
        //}
        function disable_checkbox(id) {
            //document.getElementById(id).checked = false;
        }

        function marcar_checkbox(id) {
            document.getElementById(id).checked = true;
        }

        function ch_Classificacao(e) {
            var elemento = $(e).find("input");
            var idElemento = $(e).find("input").attr("id");
            console.log(elemento);
            
            /* habilitando todos os checkbox */
            $("#Table2").find("input[type=checkbox]:checked").attr("disabled", false);

            /*o que esta checado volta ao default*/
            $("#Table2").find("input[type=checkbox]:checked").attr("checked", false);

            /* apaga o conteúdo dos campos do tipo text e desabilita */
            $("#Table2").find("input[type=text]").val("");
            //$("#Table2").find("input[type=text]").attr("disabled",true);

            /* desabilita o input clicado e marca ele como checked porque desmarcamos ali em cima */
            $(elemento).prop("checked", true);
            //$(elemento).prop("disabled", true);
            
            /* desabilita todos os checkbox que são alterados automaticamente */
            //$(".checkbox_disabled").find(':input').prop('disabled', true);
            
            switch (idElemento) {
                case "ch_Qst10":
                case "ch_Qst11":
                    marcar_checkbox("ch_Qst9");
                    break;

                case "ch_Qst34":
                case "ch_Qst35":
                    marcar_checkbox("ch_Qst33");
                    break;

                case "ch_Qst19":
                case "ch_Qst16":
                case "ch_Qst17":
                case "ch_Qst15":
                case "ch_Qst18":
                    marcar_checkbox("ch_Qst14");
                    break;

                case "ch_Qst45":
                case "ch_Qst43":
                case "ch_Qst44":                
                    marcar_checkbox("ch_Qst42");
                    break;

                case "ch_Qst23":
                case "ch_Qst24":                
                    marcar_checkbox("ch_Qst22");
                    break;

                case "ch_Qst12":
                    $("#tx_Qst12").attr("disabled", false);
                    break;

                case "ch_Qst41":
                    $("#tx_Qst41").attr("disabled", false);
                    break;
            }
        }
    </script>        


</body>
</html>
