<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Ishikawa.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Ishikawa" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style1 {
            width: 726px;
        }

        .auto-style2 {
            width: 578px;
        }

        .auto-style3 {
            width: 187px;
        }

        .auto-style5 {
            color: black;
            width: 143px;
        }

        .auto-style9 {
            width: 145px;
        }

        .auto-style10 {
            color: black;
            width: 86px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style11 {
            color: black;
            width: 117px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style14 {
            color: black;
            width: 116px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style17 {
            color: black;
            width: 150px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style18 {
            color: black;
            width: 25px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style19 {
            color: black;
            width: 139px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style20 {
            color: black;
            width: 153px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style21 {
            color: black;
            width: 101px;
            text-align: center;
            font-size: 95%;
        }

        .auto-style22 {
            color: black;
            width: 137px;
            text-align: center;
            font-size: 95%;
        }

        .textarea {
            resize: none;
        }


        .Botao:disabled {
        color:darkgray;
        border: 1px solid darkgray;        
        }


        /*- Efeito PlaceHolder-*/
        #tx_efeito{
            text-align:center
        }
        /*--*/

    </style>


    <!-- Calendario-->
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.0/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>
    <script>
        $(function () {
            $("#dt_plano_acao").datepicker({
               'setDate': new Date(),
                maxDate: new Date(),
                dateFormat: 'dd/mm/yy',
                dayNames: ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado', 'Domingo'],
                dayNamesMin: ['D', 'S', 'T', 'Q', 'Q', 'S', 'S', 'D'],
                dayNamesShort: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb', 'Dom'],
                monthNames: ['Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho', 'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'],
                monthNamesShort: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez']
            });

            var plano_acao = $("#dt_plano_acao").val();
            if (plano_acao == '') {
                $("#dt_plano_acao").datepicker("setDate", new Date());
            }

        });
    </script>
    <!-- Fim Calendario-->

    <script type="text/javascript">

        function isNullOrEmpty(value) {
            return (value == undefined || value == null || (value.trim().length == 0));
        }

        function atLeastOneFieldFilled(fields) {
            for (var i = 0; i < fields.length; i++) {
                const field = fields[i];

                if (!isNullOrEmpty(document.getElementById(field).value)) { return true; }
            }

            return false;
        }

        function createGroup(id, pickerPrefix, answerPrefix, answerCount) {
            const workAnswerArray = [];

            for (let i = 1; i <= answerCount; i++) {
                const workAnswer = (answerPrefix + id + "_" + i);

                workAnswerArray.push(workAnswer);
            }

            return {
                picker: (pickerPrefix + id),
                answerArray: workAnswerArray,
                error1: ('Alguma informação da causa da linha ' + id + ' é obrigatório!'),
                error2: ('Atenção: pelo menos um causa da linha ' + id + ' é obrigatório!'),

                isValid      : function () { return (this.isPickerValid() && this.isAnswerValid()); },
                isPickerValid: function () { return (document.getElementById(this.picker).selectedIndex != 0); },
                isAnswerValid: function () { return atLeastOneFieldFilled(this.answerArray); },

                focus: function () { document.getElementById(this.picker).focus(); },

                showError: function() {
                         if (!this.isPickerValid()) { alert(this.error1); }
                    else if (!this.isAnswerValid()) { alert(this.error2); }
                },
            };
        }

        function groupsActionPlanForImprovement(id) {
            const fieldNames = [
                ('tx_acao_' + id),
                ('tx_just_' + id),
                ('tx_onde_' + id),
                ('tx_resp_' + id),
                ('tx_prazo_' + id),
                ('tx_como_' + id),
                ('tx_custo_' + id),
                ('tx_concl_' + id),
                ('tx_status_' + id),
            ];

            return {
                fields: fieldNames,

                isValid: function () {
                    for (var i = 0; i < this.fields.length; i++) {
                        if (isNullOrEmpty(document.getElementById(this.fields[i]).value)) { return false; }
                    }

                    return true;
                },

                isAnyFieldFilled: function () {
                    /*for (var i = 0; i < this.fields.length; i++) {
                        if (isNullOrEmpty(this.fields[i].value)) { return true; }
                    }
                    */
                    return atLeastOneFieldFilled(this.fields);
                },

                showError: function() {
                    alert('O preenchimento total da linha ' + id + ' é obrigatório!');
                },
            };
        }

        function ValidaForm() {

            //if (document.getElementById('dl_ishikawa_causa_1').selectedIndex != 0) {
            //    if ((document.getElementById('tx_causa1_1').value.trim() == '') &&
            //         (document.getElementById('tx_causa1_2').value.trim() == '') &&
            //         (document.getElementById('tx_causa1_3').value.trim() == '')) {
            //        alert('Atenção: pelo menos um causa da linha 1 é obrigatório!');
            //        document.getElementById('dl_ishikawa_causa_1').focus();                    
            //        return false;
            //    }
            //} else {
            //    if ((document.getElementById('tx_causa1_1').value.trim() != '') ||
            //         (document.getElementById('tx_causa1_2').value.trim() != '') ||
            //         (document.getElementById('tx_causa1_3').value.trim() != ''))
            //    {                    
            //        alert('Alguma informação da causa da linha 1 é obrigatório!');
            //        document.getElementById('dl_ishikawa_causa_1').focus();
            //        return false;
            //    }
            //}

                /* se tiver informação no DropDownList */
            //if (document.getElementById('dl_ishikawa_causa_1').selectedIndex != 0) {
            //    if (!atLeastOneFieldFilled('tx_causa1_1', 'tx_causa1_2', 'tx_causa1_3')) {
            //        alert('Atenção: pelo menos um causa da linha 1 é obrigatório!');
            //        document.getElementById('dl_ishikawa_causa_1').focus();

            //        return false;
            //    }
            //} else {
            //    alert('Alguma informação da causa da linha 1 é obrigatório!');
            //    document.getElementById('dl_ishikawa_causa_1').focus();

            //    return false;
            //}
            
               /* se tiver informação no DropDownList */

            let groupsBeingValidated = [];
            let groups = [];

            groups = [
                createGroup(1, 'dl_ishikawa_causa_', 'tx_causa', 3),
                createGroup(2, 'dl_ishikawa_causa_', 'tx_causa', 3),
                createGroup(3, 'dl_ishikawa_causa_', 'tx_causa', 3),
                createGroup(4, 'dl_ishikawa_causa_', 'tx_causa', 3),
                createGroup(5, 'dl_ishikawa_causa_', 'tx_causa', 3),
                createGroup(6, 'dl_ishikawa_causa_', 'tx_causa', 3),
            ];

            groups.map((group) => { if (group.isPickerValid() || group.isAnswerValid()) { groupsBeingValidated.push(group); } });

            if (groupsBeingValidated.length == 0) {
                alert("PREENCHA OS CAMPOS DO DIAGRAMA DE ISHIKAWA");

                return false;
            }

            for (var i = 0; i < groupsBeingValidated.length; i++) {
                const group = groupsBeingValidated[i];

                if (!group.isValid()) {
                    group.showError();
                    group.focus();

                    return false;
                }
            }

            //-----SEGUNDA VERIFICAÇÃO
            groupsBeingValidated = [];

            groups = [
                groupsActionPlanForImprovement(1),
                groupsActionPlanForImprovement(2),
                groupsActionPlanForImprovement(3),
                groupsActionPlanForImprovement(4),
                groupsActionPlanForImprovement(5),
            ];

            groups.map((group) => { if (group.isAnyFieldFilled()) { groupsBeingValidated.push(group); } });

            if (groupsBeingValidated.length == 0) {
                alert("PREENCHA OS CAMPOS DE PLANO DE AÇÃO DE MELHORIAS");
                return false;
            }

            for (var i = 0; i < groupsBeingValidated.length; i++) {
                const group = groupsBeingValidated[i];

                if (!group.isValid()) {
                    group.showError();

                    return false;
                }
            }


            alert('Obrigado por completar o Formulário.');

            return true;





            /*






            if (document.getElementById('dl_ishikawa_causa_2').selectedIndex != 0)
            {
                if ((document.getElementById('tx_causa2_1').value.trim() == '') &&
                    (document.getElementById('tx_causa2_2').value.trim() == '') &&
                     (document.getElementById('tx_causa2_3').value.trim() == '') )
                {
                    alert('Atenção: pelo menos um causa da linha 2 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_2').focus();
                    return false;
                }            
            }else { 
                if ((document.getElementById('tx_causa2_1').value.trim() != '') ||
                     (document.getElementById('tx_causa2_2').value.trim() != '') ||
                     (document.getElementById('tx_causa2_3').value.trim() != '')) {
                    alert('Alguma informação da causa da linha 2 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_2').focus();
                    return false;
                }
            }

            if (document.getElementById('dl_ishikawa_causa_3').selectedIndex != 0) {
                if ((document.getElementById('tx_causa3_1').value.trim() == '') &&
                     (document.getElementById('tx_causa3_2').value.trim() == '') &&
                     (document.getElementById('tx_causa3_3').value.trim() == '')) {
                    alert('Atenção: pelo menos um causa da linha 3 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_3').focus();
                    return false;
                }
            }else {
                if ((document.getElementById('tx_causa3_1').value.trim() != '') ||
                         (document.getElementById('tx_causa3_2').value.trim() != '') ||
                         (document.getElementById('tx_causa3_3').value.trim() != '')) {
                    alert('Alguma informação da causa da linha 3 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_3').focus();
                    return false;
                }                        
            }

            if (document.getElementById('dl_ishikawa_causa_4').selectedIndex != 0)
            {
                if ((document.getElementById('tx_causa4_1').value.trim() == '') &&
                     (document.getElementById('tx_causa4_2').value.trim() == '') &&
                     (document.getElementById('tx_causa4_3').value.trim() == '')) {
                    alert('Atenção: pelo menos um causa da linha 4 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_4').focus();
                    return false;
                }
            }else {
                if ((document.getElementById('tx_causa4_1').value.trim() != '') ||
                         (document.getElementById('tx_causa4_2').value.trim() != '') ||
                         (document.getElementById('tx_causa4_3').value.trim() != '')) {
                    alert('Alguma informação da causa da linha 4 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_4').focus();
                    return false;
                }
            }

            if (document.getElementById('dl_ishikawa_causa_5').selectedIndex != 0)
            {
                if ((document.getElementById('tx_causa5_1').value.trim() == '') &&
                     (document.getElementById('tx_causa5_2').value.trim() == '') &&
                     (document.getElementById('tx_causa5_3').value.trim() == '')) {
                    alert('Atenção: pelo menos um causa da linha 5 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_5').focus();
                    return false;
                }
            }else {            
                if ((document.getElementById('tx_causa5_1').value.trim() != '') ||
                         (document.getElementById('tx_causa5_2').value.trim() != '') ||
                         (document.getElementById('tx_causa5_3').value.trim() != '')) {
                    alert('Alguma informação da causa da linha 5 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_5').focus();
                    return false;
                }
            }


            if (document.getElementById('dl_ishikawa_causa_6').selectedIndex != 0) {
                if ((document.getElementById('tx_causa6_1').value.trim() == '') &&
                     (document.getElementById('tx_causa6_2').value.trim() == '') &&
                     (document.getElementById('tx_causa6_3').value.trim() == '')) {
                    alert('Atenção: pelo menos um causa da linha 6 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_6').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa6_1').value.trim() != '') ||
                     (document.getElementById('tx_causa6_2').value.trim() != '') ||
                     (document.getElementById('tx_causa6_3').value.trim() != '')) {
                    alert('Alguma informação da causa da linha 6 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_6').focus();
                    return false;
                }
            }
            
            //alert('Obrigado por completar o Formulário.')            
            return true;           */ 
        }

        function Count(text) {
            //asp.net textarea maxlength doesnt work; do it by hand
            var maxlength = 300; //set your value here (or add a parm and pass it in)
            var object = document.getElementById(text.id)  //get your object
            if (object.value.length > maxlength) {
                object.focus(); //set focus to prevent jumping
                object.value = text.value.substring(0, maxlength); //truncate the value
                object.scrollTop = object.scrollHeight; //scroll to the end to prevent jumping
                return false;
            }
            return true;
        }

        function ValidateLines(e, max, chrln) {
            var text = e.value.replace(/\s+$/g, ""); var split = text.split("\n");
            if (split.length <= max && text.length <= chrln) {
                return true;
            }
            else if (split.length >= max || e.value.length >= chrln) {
                return false;
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div></div>
        <%-- <table border="0" cellpadding="0" cellspacing="0" id="Table1" style="width: 100%; height: 100%;" class="MainTable">           
            <tr>--%>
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
        <%-- </tr>--%>
        <%-- </table>--%>


         <table border="1" style="width: 100%">
            <tr>
                <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;">
                    <asp:Literal ID="Literal_Id" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <%--Identificação do Paciente / Setor--%>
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
                <td class="auto-style5" align="right">Prontuário:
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
                <td class="auto-style5" align="right">Setor de Internação:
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
                <td class="auto-style5" align="right">Notificação:</td>
                <td colspan="1">
                    <asp:Label ID="nr_notificacao" runat="server" Visible="false" />
                    <asp:Label ID="nr_prodecente" runat="server" />
                </td>
            </tr>
        </table>

        <div></div>
        <div>
            <hr />
        </div>
        <table style="width: 100%">
            <tr>
                <td colspan="3" id="td2" class="auto-style2">
                    <table border="1" style="width: 100%">
                        <tr>
                            <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                                <asp:Literal ID="Literal_Efeito" runat="server"></asp:Literal>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <div>
            <hr />
        </div>

        <table id="TableEfeito" runat="server" width="100%">
            <tr>
                <td style="Width: 33%"></td>
                <td style="Width: 33%">
                    <asp:TextBox ID="tx_efeito" runat="server" Rows="5" Width="100%" TextMode="MultiLine" placeholder="EFEITO"
                        onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                        onChange="javascript:Count(this);"
                        CssClass ="textarea" MaxLength="235">
                    </asp:TextBox>
                </td>
                <td style="Width: 33%"></td>
            </tr>
        </table>

        <table id="Table1" runat="server" width="100%">
            <tr>
                <td codspan="3" style="color: black;">Causa com múltipla escolha :</td>
            </tr>
        </table>

        <table id="Table2" runat="server" height="159px" width="100%">
            <tr>
                <td class="auto-style4">
                    <%--<asp:Label ID="Label9" runat="server" Text="&nbsp;Nome do Campo:" ForeColor="Black"></asp:Label>--%>
                    <asp:DropDownList ID="dl_ishikawa_causa_1" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="Mão de Obra" Value="1" />
                        <asp:ListItem Text="Meio Ambiente" Value="2" />
                        <asp:ListItem Text="Método" Value="3" />
                        <asp:ListItem Text="Medida" Value="4" />
                        <asp:ListItem Text="Material" Value="5" />
                        <asp:ListItem Text="Máquina" Value="6" />
                    </asp:DropDownList>
                </td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa1_1" runat="server" Width="90%" Visible="True" Rows="3"
                        TextMode="MultiLine"                         
                        onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <%--onkeypress="return this.value.length<=105"--%>

                    <asp:TextBox ID="tx_causa1_2" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa1_3" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
            </tr>

            <tr>
                <td class="auto-style4">
                    <asp:DropDownList ID="dl_ishikawa_causa_2" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="Mão de Obra" Value="1" />
                        <asp:ListItem Text="Meio Ambiente" Value="2" />
                        <asp:ListItem Text="Método" Value="3" />
                        <asp:ListItem Text="Medida" Value="4" />
                        <asp:ListItem Text="Material" Value="5" />
                        <asp:ListItem Text="Máquina" Value="6" />
                    </asp:DropDownList>
                </td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa2_1" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa2_2" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa2_3" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
            </tr>

            <tr>
                <td class="auto-style4">
                    <asp:DropDownList ID="dl_ishikawa_causa_3" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="Mão de Obra " Value="1" />
                        <asp:ListItem Text="Meio Ambiente " Value="2" />
                        <asp:ListItem Text="Método " Value="3" />
                        <asp:ListItem Text="Medida " Value="4" />
                        <asp:ListItem Text="Material " Value="5" />
                        <asp:ListItem Text="Máquina " Value="6" />
                    </asp:DropDownList>
                </td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa3_1" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa3_2" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa3_3" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
            </tr>

            <tr>
                <td class="auto-style4">
                    <asp:DropDownList ID="dl_ishikawa_causa_4" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="Mão de Obra " Value="1" />
                        <asp:ListItem Text="Meio Ambiente " Value="2" />
                        <asp:ListItem Text="Método " Value="3" />
                        <asp:ListItem Text="Medida " Value="4" />
                        <asp:ListItem Text="Material " Value="5" />
                        <asp:ListItem Text="Máquina " Value="6" />
                    </asp:DropDownList>
                </td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa4_1" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa4_2" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa4_3" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
            </tr>

            <tr>
                <td class="auto-style4">
                    <asp:DropDownList ID="dl_ishikawa_causa_5" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="Mão de Obra " Value="1" />
                        <asp:ListItem Text="Meio Ambiente " Value="2" />
                        <asp:ListItem Text="Método " Value="3" />
                        <asp:ListItem Text="Medida " Value="4" />
                        <asp:ListItem Text="Material " Value="5" />
                        <asp:ListItem Text="Máquina " Value="6" />
                    </asp:DropDownList>

                </td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa5_1" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa5_2" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa5_3" runat="server" Width="90%" Visible="True" Rows="3" 
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:DropDownList ID="dl_ishikawa_causa_6" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="Mão de Obra " Value="1" />
                        <asp:ListItem Text="Meio Ambiente " Value="2" />
                        <asp:ListItem Text="Método " Value="3" />
                        <asp:ListItem Text="Medida " Value="4" />
                        <asp:ListItem Text="Material " Value="5" />
                        <asp:ListItem Text="Máquina " Value="6" />
                    </asp:DropDownList>

                </td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa6_1" runat="server" Width="90%" Visible="True" Rows="3"
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa6_2" runat="server" Width="90%" Visible="True" Rows="3"
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
                <td class="auto-style1">
                    <asp:TextBox ID="tx_causa6_3" runat="server" Width="90%" Visible="True" Rows="3"
                        TextMode="MultiLine" onkeypress="return ValidateLines(this,2,109)"
                        CssClass="textarea"></asp:TextBox></td>
            </tr>
        </table>

        <tr>
            <td colspan="3" id="td1" class="auto-style2">
                <table border="1" style="width: 100%">
                    <tr>
                        <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                            <asp:Literal ID="Literal_Plano" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <table>
            <tr>
                <td colspan="6" class="auto-style9"></td>
            </tr>
            <tr>
                <td class="auto-style17">Ação - O que fazer?</td>
                <td class="auto-style19">Por que fazer?</td>
                <td class="auto-style20">Onde se realiza?</td>
                <td class="auto-style21">Responsável</td>
                <td class="auto-style10">Prazo</td>
                <td class="auto-style22">Como fazer?</td>
                <td class="auto-style11">Haverá custo?</td>
                <td class="auto-style18">Concluído</td>
                <td class="auto-style14">Status</td>
            </tr>
            <tr>
                <td class="auto-style17">(What)</td>
                <td class="auto-style19">Justificatica (Why)</td>
                <td class="auto-style20">Local (Where)</td>
                <td class="auto-style21">(Who)</td>
                <td class="auto-style10">(When)</td>
                <td class="auto-style22">(How)</td>
                <td class="auto-style11">(How much)</td>
                <td class="auto-style18">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;em?</td>
            </tr>
        </table>

        <table>

            <tr>
                <td>
                    <asp:TextBox ID="tx_acao_1" runat="server" Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_just_1" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_onde_1" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_resp_1" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px" 
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_prazo_1" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_como_1" runat="server" Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="135px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_custo_1" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px" 
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_concl_1" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px" 
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_status_1" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px" 
                        ></asp:TextBox></td>
            </tr>

            <tr>
                <td>
                    <asp:TextBox ID="tx_acao_2" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_just_2" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_onde_2" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_resp_2" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px" 
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_prazo_2" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px" 
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_como_2" runat="server" Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="135px"
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_custo_2" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px" 
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_concl_2" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_status_2" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                         
                        ></asp:TextBox></td>
            </tr>

            <tr>
                <td>
                    <asp:TextBox ID="tx_acao_3" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                       
                       ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_just_3" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                       
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_onde_3" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                       
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_resp_3" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_prazo_3" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_como_3" runat="server" Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="135px"                      
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_custo_3" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_concl_3" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_status_3" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                       ></asp:TextBox></td>
            </tr>

            <tr>
                <td>
                    <asp:TextBox ID="tx_acao_4" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                       
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_just_4" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_onde_4" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_resp_4" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_prazo_4" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_como_4" runat="server" Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="135px"                       
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_custo_4" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px"                       
                       ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_concl_4" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                       ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_status_4" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                       ></asp:TextBox></td>
            </tr>

            <tr>
                <td>
                    <asp:TextBox ID="tx_acao_5" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                       
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_just_5" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                       
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_onde_5" runat="server"  Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="140px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_resp_5" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_prazo_5" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_como_5" runat="server" Visible="True" Rows="4" 
                        TextMode="MultiLine" Width="135px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_custo_5" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="99px"                        
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_concl_5" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                         
                        ></asp:TextBox></td>
                <td>
                    <asp:TextBox ID="tx_status_5" runat="server" Visible="True" Rows="4"  
                        TextMode="MultiLine" Width="80px"                        
                        ></asp:TextBox></td>
            </tr>
        </table>


        <table id="Table_Elaborado" runat="server" width="100%">
            <tr>
                <td>
                    <asp:Label ID="Lb_elaborado" runat="server" Text="Elaborado por:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_elaborado" runat="server" Width="50%"></asp:TextBox>
                </td>

                <td>
                    <asp:Label ID="Lb_aprovado" runat="server" Text="Aprovado por:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_aprovado" runat="server" Width="50%"></asp:TextBox>
                </td>

                <td style="Width: 20%">
                    <asp:Label ID="Label1" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="dt_plano_acao" runat="server" Width="90px"></asp:TextBox>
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
