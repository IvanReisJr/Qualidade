<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Ql_Notificacao_Rel_Ishikawa.aspx.cs"
    Inherits="QL_Notificacao.Ql_Notificacao_Rel_Ishikawa" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />

    <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
        }
    </script>
    <style type="text/css">
        .auto-style1 {
            width: 726px;
        }

        .auto-style2 {
            width: 578px;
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

        @page {
            margin: 0;
        }


        /*- Efeito PlaceHolder-*/
        #tx_efeito {
            text-align: center;
        }
        /*--*/
        .auto-style23 {
            width: 160px;
        }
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

        function ValidaForm() {

            if (document.getElementById('dl_ishikawa_causa_1').selectedIndex != 0) {
                if ((document.getElementById('tx_causa1_1').value.trim() == '') ||
                     (document.getElementById('tx_causa1_2').value.trim() == '') ||
                     (document.getElementById('tx_causa1_3').value.trim() == '')) {
                    alert('Informação da causa linha 1 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_1').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa1_1').value.trim() != '') ||
                     (document.getElementById('tx_causa1_2').value.trim() != '') ||
                     (document.getElementById('tx_causa1_3').value.trim() != '')) {
                    alert('Informação da causa linha 1 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_1').focus();
                    return false;
                }
            }

            if (document.getElementById('dl_ishikawa_causa_2').selectedIndex != 0) {
                if ((document.getElementById('tx_causa2_1').value.trim() == '') &&
                    (document.getElementById('tx_causa2_2').value.trim() == '') &&
                     (document.getElementById('tx_causa2_3').value.trim() == '')) {
                    alert('Informação da causa linha 2(1) é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_2').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa2_1').value.trim() != '') ||
                     (document.getElementById('tx_causa2_2').value.trim() != '') ||
                     (document.getElementById('tx_causa2_3').value.trim() != '')) {
                    alert('Informação da causa linha 2(2) é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_2').focus();
                    return false;
                }
            }

            if (document.getElementById('dl_ishikawa_causa_3').selectedIndex != 0) {
                if ((document.getElementById('tx_causa3_1').value.trim() == '') &&
                     (document.getElementById('tx_causa3_2').value.trim() == '') &&
                     (document.getElementById('tx_causa3_3').value.trim() == '')) {
                    alert('Informação da causa linha 3 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_3').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa3_1').value.trim() != '') ||
                         (document.getElementById('tx_causa3_2').value.trim() != '') ||
                         (document.getElementById('tx_causa3_3').value.trim() != '')) {
                    alert('Informação da causa linha 3 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_3').focus();
                    return false;
                }
            }

            if (document.getElementById('dl_ishikawa_causa_4').selectedIndex != 0) {
                if ((document.getElementById('tx_causa4_1').value.trim() == '') &&
                     (document.getElementById('tx_causa4_2').value.trim() == '') &&
                     (document.getElementById('tx_causa4_3').value.trim() == '')) {
                    alert('Informação da causa linha 4 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_4').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa4_1').value.trim() != '') ||
                         (document.getElementById('tx_causa4_2').value.trim() != '') ||
                         (document.getElementById('tx_causa4_3').value.trim() != '')) {
                    alert('Informação da causa linha 4 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_4').focus();
                    return false;
                }
            }

            if (document.getElementById('dl_ishikawa_causa_5').selectedIndex != 0) {
                if ((document.getElementById('tx_causa5_1').value.trim() == '') &&
                     (document.getElementById('tx_causa5_2').value.trim() == '') &&
                     (document.getElementById('tx_causa5_3').value.trim() == '')) {
                    alert('Informação da causa linha 5 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_5').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa5_1').value.trim() != '') ||
                         (document.getElementById('tx_causa5_2').value.trim() != '') ||
                         (document.getElementById('tx_causa5_3').value.trim() != '')) {
                    alert('Informação da causa linha 5 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_5').focus();
                    return false;
                }
            }


            if (document.getElementById('dl_ishikawa_causa_6').selectedIndex != 0) {
                if ((document.getElementById('tx_causa6_1').value.trim() == '') &&
                     (document.getElementById('tx_causa6_2').value.trim() == '') &&
                     (document.getElementById('tx_causa6_3').value.trim() == '')) {
                    alert('Informação da causa linha 6 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_6').focus();
                    return false;
                }
            } else {
                if ((document.getElementById('tx_causa6_1').value.trim() != '') ||
                     (document.getElementById('tx_causa6_2').value.trim() != '') ||
                     (document.getElementById('tx_causa6_3').value.trim() != '')) {
                    alert('Informação da causa linha 6 é obrigatório!');
                    document.getElementById('dl_ishikawa_causa_6').focus();
                    return false;
                }
            }

            alert('Obrigado por completar o Formulário.')
            return true;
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
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <asp:ImageButton CssClass="btPrint" runat="server" ID="bt_imprimir"
                OnClientClick="Imprimir('bt_imprimir');"
                ImageUrl="Images/impressora1.png" ToolTip="Imprimir avaliação na impressora." />
        </div>

        </br>

        <div>
            
            <%--CabecalhoFuncionario--%>                        
            <tr>
                <td colspan="2" style="text-align: center;" class="CabecalhoFuncionario">

                    <table border="0" cellpadding="0" cellspacing="0" style="background-color:#A74660;width:100%">
                        <tr>
                            <td>&nbsp;&nbsp;</td>
                            <td align="left" valign="middle" class="auto-style23" >
                                <img src="images/logo.png" alt="Perinatal - 20 Anos" width="100px" height="80px" />
                            </td>
                            <td>&nbsp;&nbsp;</td>
                            <td align="left" valign="middle" class="Titulo" style="color: black;font-weight: bold;
                                 padding-left:210px">
                                <asp:Literal ID="Literal_Titulo" runat="server"></asp:Literal>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            

            </br>

            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;">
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
                                <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;color: black;">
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
                        <%--<asp:TextBox ID="tx_efeito" runat="server" Rows="5" Width="100%" TextMode="MultiLine" placeholder="EFEITO"
                        onKeyUp="javascript:Count(this);" onChange="javascript:Count(this);"></asp:TextBox>--%>


                        <asp:TextBox ID="tx_efeito" runat="server" Rows="5" Width="100%" TextMode="MultiLine" placeholder="EFEITO"
                            onkeyup="if($(this).val()==''){ $(this).css({'text-align':'center'})} else{ $(this).css({'text-align':'left'})};javascript:Count(this);"
                            onChange="javascript:Count(this);"
                            CssClass="textarea"
                            Enabled="false">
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
                        <asp:DropDownList ID="dl_ishikawa_causa_1" runat="server" Enabled="false">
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
                        <asp:TextBox ID="tx_causa1_1" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa1_2" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa1_3" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td class="auto-style4">
                        <asp:DropDownList ID="dl_ishikawa_causa_2" runat="server" Enabled="false">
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
                        <asp:TextBox ID="tx_causa2_1" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa2_2" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa2_3" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td class="auto-style4">
                        <asp:DropDownList ID="dl_ishikawa_causa_3" runat="server" Enabled="false">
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
                        <asp:TextBox ID="tx_causa3_1" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa3_2" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa3_3" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td class="auto-style4">
                        <asp:DropDownList ID="dl_ishikawa_causa_4" runat="server" Enabled="false">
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
                        <asp:TextBox ID="tx_causa4_1" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa4_2" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa4_3" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td class="auto-style4">
                        <asp:DropDownList ID="dl_ishikawa_causa_5" runat="server" Enabled="false">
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
                        <asp:TextBox ID="tx_causa5_1" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa5_2" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa5_3" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style4">
                        <asp:DropDownList ID="dl_ishikawa_causa_6" runat="server" Enabled="false">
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
                        <asp:TextBox ID="tx_causa6_1" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa6_2" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="tx_causa6_3" runat="server" Width="90%" Visible="True" Rows="3" CssClass="textarea"
                            TextMode="MultiLine" onkeypress="return ValidateLines(this,2,69)" Enabled="false"></asp:TextBox></td>
                </tr>
            </table>

            <tr>
                <td colspan="3" id="td1" class="auto-style2">
                    <table border="1" style="width: 100%">
                        <tr>
                            <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;color: black;">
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
                        <asp:TextBox ID="tx_acao_1" runat="server" Visible="True" Height="59px" CssClass="textarea"  
                            TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_just_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_onde_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_resp_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_prazo_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_como_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="135px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_custo_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_concl_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_status_1" runat="server" Visible="True" Height="59px" CssClass="textarea"
                            TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td>
                        <asp:TextBox ID="tx_acao_2" runat="server" Visible="True" Height="59px" CssClass="textarea" TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_just_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_onde_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_resp_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_prazo_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_como_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="135px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_custo_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_concl_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_status_2" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td>
                        <asp:TextBox ID="tx_acao_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_just_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_onde_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_resp_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px"  Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_prazo_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_como_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="135px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_custo_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_concl_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_status_3" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td>
                        <asp:TextBox ID="tx_acao_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_just_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_onde_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_resp_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_prazo_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_como_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="135px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_custo_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_concl_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_status_4" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                </tr>

                <tr>
                    <td>
                        <asp:TextBox ID="tx_acao_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_just_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_onde_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="140px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_resp_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_prazo_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_como_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="135px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_custo_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="99px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_concl_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                    <td>
                        <asp:TextBox ID="tx_status_5" runat="server" Visible="True" Height="59px" CssClass="textarea"  TextMode="MultiLine" Width="80px" Enabled="false"></asp:TextBox></td>
                </tr>
            </table>


            <table id="Table_Elaborado" runat="server" width="100%">
                <tr>
                    <td>
                        <asp:Label ID="Lb_elaborado" runat="server" Text="Elaborado por:" ForeColor="Black" ></asp:Label>
                        <asp:TextBox ID="tx_elaborado" runat="server" Width="50%" Enabled="false"></asp:TextBox>
                    </td>

                    <td>
                        <asp:Label ID="Lb_aprovado" runat="server" Text="Aprovado por:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="tx_aprovado" runat="server" Width="50%" Enabled="false"></asp:TextBox>
                    </td>

                    <td style="Width: 20%">
                        <asp:Label ID="Label1" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="dt_plano_acao" runat="server" Width="90px" Enabled="false"></asp:TextBox>
                    </td>

                </tr>
            </table>



            <%--Botões--%>
            <table>
                <tr>
                    <td>
                        <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Cadastrar" onclick="bt_gravar_Click"
                            onclientclick="return ValidaForm();" xmlns:asp="#unknown" 
                            Visible="False" />
                    </td>
                    <td>
                        <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click"
                             Visible="False" />
                    </td>
                </tr>
            </table>
            </br>
        </div>
    </form>
</body>
</html>
