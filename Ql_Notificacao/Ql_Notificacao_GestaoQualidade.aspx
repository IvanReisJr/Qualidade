<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Ql_Notificacao_GestaoQualidade.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_GestaoQualidade" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<meta http-equiv="REFRESH" content="60" />--%>
    <script src="Grid.js" type="text/javascript"></script>
    <script src="Util.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />


    <!--TESTE -->

     <%--<script src="bootstrap/3.3.5/js/bootstrap.js"></script>--%>
    <%--<link rel="stylesheet" href="http://localhost:52502/code.jquery.com/ui/1.11.4/themes/smoothness/jquery-ui.css" />--%>
    <%--<link rel="stylesheet" href="/resources/demos/style.css" />--%>
    <%--<script src="https://ajax.googleapis.com/ajax/libs/jquery/1.11.3/jquery.min.js"></script>--%>
    <%--<script src="//code.jquery.com/ui/1.11.4/jquery-ui.js"></script>--%>

    <link rel="stylesheet" href="Css/jquery-ui-1.11.4.custom/jquery-ui.css"/>   
    <script src="scripts/jquery-1.11.3.min.js"></script>
    <script src="Css/jquery-ui-1.11.4.custom/jquery-ui.js"></script>
    
    <!--FIM TESTE -->

    <!-- Calendario-->


    <style type="text/css">
        .auto-style1 {
            width: 278px;
        }

        .auto-style3 {
            width: 473px;
        }

        .auto-style4 {
            width: 380px;
        }

        .auto-style5 {
            width: 210px;
        }
        /*Barra de status*/
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            opacity: 0.3;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 3px solid #A74660;
            /*67CFF5*/
            width: 200px;
            height: 50px;
            display: none;
            position: fixed;
            text-align: justify;
            background-color: White;
            z-index: 999;
        }
        /* Fim Barra de status*/
        .auto-style6 {
            width: 311px;
        }
    </style>
    <script>
        $(function () {
            $("#dt_recebimento").datepicker({
                dateFormat: 'dd/mm/yy',
                dayNames: ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado', 'Domingo'],
                dayNamesMin: ['D', 'S', 'T', 'Q', 'Q', 'S', 'S', 'D'],
                dayNamesShort: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb', 'Dom'],
                monthNames: ['Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho', 'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'],
                monthNamesShort: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez']
            });

            $("#<% =dl_prazo_resposta.ClientID %> > option[value=0]").attr("disabled", "disabled")

            if (($("input[name=ch_Adverso]:checked").val() != "on"))
            {
                $("#ch_DanoLeve").attr("disabled", true);
                $("#ch_DanoModerado").attr("disabled", true);
                $("#ch_DanoGrave").attr("disabled", true);
                $("#ch_Obito").attr("disabled", true);
            }
        });

        $(document).ready(function () {
            $("input[id$='bt_enviar_Email']").click(function () {
                ShowProgress();
            });
        });

        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal).delay(10);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 20);
        }
    </script>

    <script type="text/javascript">

        function Check() {
            var deveEnviarEmail = false;
            var formularioValido = false;
            var deveGravar = confirm("Deseja gravar?");

            if (deveGravar) {
                formularioValido = ValidaForm();
                if (formularioValido) {
                    deveEnviarEmail = confirm("Deseja enviar e-mail?");

                    if (deveEnviarEmail) {
                        $("#bool_enviar_email").val("true");
                    }
                }
            }
            return deveGravar && formularioValido;
        }

        function ValidaForm() {

            if (document.getElementById('dt_recebimento').value.trim() == '') {
                alert('Data é obrigatória!');
                document.getElementById('dt_recebimento').focus();
                return false;
            } else {
                alert('Formulário concluído.')
                return true;
            }
        }
    </script>

    <!-- Fim Calendario-->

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

        <table id="Table2" runat="server" width="100%">
            <td colspan="8">
                <%--Linha 01--%>

                <tr>
                    <td colspan="1">
                        <asp:Label ID="Label11" runat="server" Text="Atendimento:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="TextBox1" runat="server" Width="20%" ReadOnly="True"></asp:TextBox>
                    </td>
                    <td colspan="3">
                        <asp:Label ID="Label12" runat="server" Text="Paciente:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="TextBox2" runat="server" Width="80%" ReadOnly="True"></asp:TextBox>
                    </td>

                    <td colspan="1" class="auto-style6" style="text-align: right;">
                        <asp:Label ID="Label13" runat="server" Text="Procedente: " ForeColor="Black"></asp:Label>
                    </td>
                    <td>
                        <asp:RadioButtonList ID="Rd_Procedente" runat="server" RepeatDirection="Horizontal"
                            ForeColor="Black" AutoPostBack="true"                            
                            OnSelectedIndexChanged="Rd_Procedente_SelectedIndexChanged">
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="2">Não</asp:ListItem>
                        </asp:RadioButtonList>

                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label19" runat="server" Text="Data do Incidente:" ForeColor="Black" Width="247px"></asp:Label>
                        <asp:TextBox ID="dt_incidente" runat="server" Width="79px" ReadOnly="True"></asp:TextBox>
                    </td>

                    <td colspan="5">
                        <asp:Label ID="Label14" runat="server" Text="Motivo:&nbsp;&nbsp;&nbsp;" ForeColor="Black" Visible="False"></asp:Label>
                        <asp:TextBox ID="tx_nao_procedente" runat="server" Width="80%" Visible="False"></asp:TextBox>
                    </td>

                    
                </tr>

                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label10" runat="server" Text="Data do Recebimento da Notificação:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="dt_recebimento" runat="server" Width="79px"></asp:TextBox>
                    </td>

                    <td class="auto-style1" colspan="3">
                        <asp:CheckBox ID="ch_Reuniao" runat="server" Text="Reunião com o Núcleo de Segurança do Paciente. " ForeColor="Black" /></td>
                    <td>&nbsp;&nbsp;
                    </td>
                </tr>

                <tr>
                    <td colspan="6"></td>
                </tr>
        </table>

        <table id="classificacao" runat="server" width="100%">

            <tr>
                <td class="auto-style3" style="text-align: right">
                    <asp:Label ID="Label1" runat="server" Text="Classificação de Incidentes e/ou  Evento:" ForeColor="Black"></asp:Label></td>
                <td class="auto-style4">
                    <asp:CheckBox ID="ch_Risco" runat="server" Text="Circunstâncias de Risco" ForeColor="Black"
                        onchange ="ch_ClassificacaoDois(this);"/></td>
                <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_I_CheckedChanged" --%>
                <td class="auto-style5">
                    <asp:CheckBox ID="ch_Miss" runat="server" Text="NEAR MISS" ForeColor="Black"                        
                        onchange ="ch_ClassificacaoDois(this);"/></td>
                <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_I_CheckedChanged" --%>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_SemDano" runat="server" Text="Evento SEM dano" ForeColor="Black"
                        onchange ="ch_ClassificacaoUm(this);"/></td>
                        <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_I_CheckedChanged"--%>
                <td class="auto-style6">
                    <asp:CheckBox ID="ch_Adverso" runat="server" Text="Evento Adverso:" ForeColor="Black"
                        onchange ="ch_EventoAdverso(this);"/></td>
                        <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_L_CheckedChanged" --%>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_DanoLeve" runat="server" Text="Dano Leve" ForeColor="Black"                        
                        onchange ="ch_Dano(this);" OnCheckedChanged="ch_DanoLeve_CheckedChanged"/></td>
                        <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_L_CheckedChanged" --%>
            </tr>

            <tr>
                <td>&nbsp;&nbsp;
                </td>
                <td class="auto-style4">&nbsp;&nbsp;
                </td>
                <td class="auto-style5">&nbsp;&nbsp;
                </td>
                <td>&nbsp;&nbsp;
                </td>
                <td class="auto-style6">&nbsp;&nbsp;
                    &nbsp;&nbsp;
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_DanoModerado" runat="server" Text="Dano Moderado" ForeColor="Black"
                        onchange ="ch_Dano(this);"/></td>
                        <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_L_CheckedChanged" --%>
            </tr>

            <tr>
                <td colspan="1" style="text-align: right">
                    <asp:Label ID="Label15" runat="server" Text="Reabordagem Cirúrgica:"
                        ForeColor="Black">
                    </asp:Label>
                </td>
                <td style="text-align: left">
                    <asp:RadioButtonList ID="Rd_Reab_Cirurgica" runat="server"
                        RepeatDirection="Horizontal" ForeColor="Black"
                        onchange ="Rd_Reab_Cirurgica();">         
                        <asp:ListItem Value="1">Sim</asp:ListItem>
                        <asp:ListItem Selected="True" Value="2">Não</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td class="auto-style4">&nbsp;&nbsp;
                </td>
                <td class="auto-style5">&nbsp;&nbsp;
                </td>
                <td class="auto-style6">&nbsp;&nbsp;
                </td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_DanoGrave" runat="server" Text="Dano Grave" ForeColor="Black"
                        onchange ="ch_Dano(this);"/></td>
                        <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_L_CheckedChanged"--%>
            </tr>

            <tr>
                <td>&nbsp;&nbsp;
                </td>
                <td class="auto-style4">&nbsp;&nbsp;
                </td>
                <td class="auto-style5">&nbsp;&nbsp;
                </td>
                <td></td>
                <td class="auto-style6"></td>
                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Obito" runat="server" Text="Óbito" ForeColor="Black"
                        onchange ="ch_Dano(this);"/></td>
                        <%--AutoPostBack="true" OnCheckedChanged="ch_FalseTrue_L_CheckedChanged"--%> 
            </tr>

            <tr>
                <td colspan="6"></td>
            </tr>

            <tr>
                <td class="auto-style3" style="text-align: right">
                    <asp:Label ID="Label2" runat="server" Text="Fluxo para tratamento da ocorrência:" ForeColor="Black"></asp:Label></td>
                <td class="auto-style4">
                    <asp:CheckBox ID="ch_Farma" runat="server" Text="Farmacovigilância" ForeColor="Black" />
                </td>
                <%--onchange ="ch_Farmacovigilancia();"/></td>--%>

                <td class="auto-style5">
                    <asp:CheckBox ID="ch_Tecno" runat="server" Text="Tecnovigilância" ForeColor="Black" />
                </td>
                <%--onchange ="ch_Tecnovigilancia();"/></td>--%>

                <td class="auto-style1">
                    <asp:CheckBox ID="ch_Hemo" runat="server" Text="Hemovigilância" ForeColor="Black" />
                </td>
                <%--onchange ="ch_Hemovigilancia();"/></td>--%>
            </tr>

            <tr>
                <td colspan="2"></td>
                <td colspan="3" style="text-align: right">
                    <asp:Label ID="Label16" runat="server" Text="Prazo de Resposta:" ForeColor="Black"></asp:Label></td>
                <td class="auto-style4" colspan="1">
                    <asp:DropDownList ID="dl_prazo_resposta" runat="server">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                        <asp:ListItem Text="24 Horas" Value="1" />
                        <asp:ListItem Text="7 dias" Value="2" />
                        <asp:ListItem Text="15 dias" Value="3" />
                    </asp:DropDownList>
                </td>
            </tr>
        </table>

        <table id="Table4" runat="server" width="100%">
            <tr>
                <td colspan="6"></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Setor:" ForeColor="Black"></asp:Label>
                    <asp:DropDownList ID="dl_setor1" runat="server"></asp:DropDownList>
                </td>
                <td colspan="2">
                    <asp:Label ID="Label4" runat="server" Text="Nº da Notificação:" ForeColor="Black" Visible="False"></asp:Label>
                    <asp:TextBox ID="tx_notificacao1" runat="server" Width="30%" Visible="False"></asp:TextBox>
                </td>


                <%--<td class="auto-style5">&nbsp;&nbsp;
                        <asp:Button ID="Button1" CssClass="Botao" runat="server"
                            Text="Enviar E-Mail" OnClientClick="return ValidaForm();" OnClick ="bt_enviar_Email_Click"/>
                    </td>--%>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Text="Setor:" ForeColor="Black" ></asp:Label>
                    <asp:DropDownList ID="dl_setor2" runat="server"></asp:DropDownList>
                </td>
                <td colspan="2">
                    <asp:Label ID="Label6" runat="server" Text="Nº da Notificação:" ForeColor="Black" Visible="False"></asp:Label>
                    <asp:TextBox ID="tx_notificacao2" runat="server" Width="30%" Visible="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label7" runat="server" Text="Setor:" ForeColor="Black"></asp:Label>
                    <asp:DropDownList ID="dl_setor3" runat="server"></asp:DropDownList>
                </td>
                <td colspan="2">
                    <asp:Label ID="Label8" runat="server" Text="Nº da Notificação:" ForeColor="Black" Visible="False"></asp:Label>
                    <asp:TextBox ID="tx_notificacao3" runat="server" Width="30%" Visible="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label17" runat="server" Text="Setor:" ForeColor="Black"></asp:Label>
                    <asp:DropDownList ID="dl_setor4" runat="server"></asp:DropDownList>
                </td>
                <td colspan="2">
                    <asp:Label ID="Label18" runat="server" Text="Nº da Notificação:" ForeColor="Black" Visible="False"></asp:Label>
                    <asp:TextBox ID="tx_notificacao4" runat="server" Width="30%" Visible="False"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td colspan="6"></td>
            </tr>

            <tr>
                <td colspan="3">
                    <asp:Label ID="Label9" runat="server" Text="Classificado por:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="tx_classificado" runat="server" Width="80%"></asp:TextBox>
                    <asp:HiddenField ID="bool_enviar_email" Value="false" runat="server"/>
                </td>
            </tr>
        </table>

        <!-- Barra de Status -->
        <%-- Barra de status--%>
        <div class="loading" align="center" forecolor="Black">
            <br />
            <img src="images/enviando.gif" alt="" />
        </div>
        <%-- Fim Barra de status --%>
        <!-- Fim Barra de Status -->

        <table>
            <tr>
                <td colspan="6"></td>
            </tr>
            <tr>
                <td colspan="6"></td>
            </tr>
            <tr>
                <td colspan="6"></td>
            </tr>
            <tr>
                <td colspan="6"></td>
            </tr>
            <tr>
                <td>

                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Gravar" onclick="bt_gravar_Click" 
                    onclientclick="return Check();" xmlns:asp="#unknown"/>                                                     
                    
                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" />
                </td>

                <%--E-MAIL--%>
                <td class="auto-style5" style="text-align: center">
                    <asp:Button ID="bt_enviar_Email" CssClass="Botao" runat="server"
                        Text="Enviar E-Mail" OnClick="bt_enviar_Email_Click"/>
                </td>
            </tr>
        </table>
    </form>

    
    <script>        
        function Rd_Reab_Cirurgica() {
            if ($("input[name=Rd_Reab_Cirurgica]:checked").val() == "1") {
                /* Precisa liberar para classificar o evento, E-mail 19/06*/
                //$("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                //$("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                /* Habilita 24 Horas*/
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(2)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('1');
                
                //$("#dl_prazo_resposta").attr("disabled", "disabled");
                //$("#dl_prazo_resposta").val('0');
            }
            else if ($("input[name=Rd_Reab_Cirurgica]:checked").val() == "2") {
                    ReabilitaOpcoes();
                    //$("#classificacao").find("input[type=checkbox]").attr("disabled", false);
                    //$("#dl_prazo_resposta").attr("disabled", false);
                    //$("#dl_prazo_resposta").val('0');
            }
        }

        function ch_Farmacovigilancia() {
            if ($("input[name=ch_Farma]:checked").val() == "on") {
                $("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                $("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                $("#dl_prazo_resposta").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('0');
                $("input[name=ch_Farma]").attr("disabled", false);
                $("input[name=ch_Farma]").prop("checked",true);
            } else {
                ReabilitaOpcoes();
            }
        }

        function ch_Tecnovigilancia() {
            if ($("input[name=ch_Tecno]:checked").val() == "on") {
                $("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                $("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                $("#dl_prazo_resposta").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('0');
                $("input[name=ch_Tecno]").attr("disabled", false);
                $("input[name=ch_Tecno]").prop("checked", true);
            } else {
                ReabilitaOpcoes();
            }
        } 

        function ch_Hemovigilancia() {
            if ($("input[name=ch_Hemo]:checked").val() == "on") {
                $("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                $("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                $("#dl_prazo_resposta").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('0');
                $("input[name=ch_Hemo]").attr("disabled", false);
                $("input[name=ch_Hemo]").prop("checked", true);
            } else {
                ReabilitaOpcoes();
            }
        }
           
        function ch_ClassificacaoDois(e) {

            if (($("input[name=ch_Risco]:checked").val() == "on") || ($("input[name=ch_Miss]:checked").val() == "on")) {
                $("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                $("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                $("#dl_prazo_resposta").val('3');
                var elemento = $(e).find("input");
                $(elemento).prop("checked", true);
                $(elemento).attr("disabled", false);
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(1)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(2)").attr("disabled", "disabled");
            } else {
                ReabilitaOpcoes();                
            }
        }

        function ch_ClassificacaoUm(e) {

            if (($("input[name=ch_SemDano]:checked").val() == "on")) {
                $("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                $("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                $("#dl_prazo_resposta").val('2');
                var elemento = $(e).find("input");
                $(elemento).prop("checked", true);
                $(elemento).attr("disabled", false);
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(1)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", "disabled");
            } else {
                $("#classificacao").find("input[type=checkbox]").attr("disabled", false);
                $("#dl_prazo_resposta").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(1)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", false);
                $("#dl_prazo_resposta").val('0');
            }
        }
   
        function ch_EventoAdverso(e) {

            if (($("input[name=ch_Adverso]:checked").val() == "on")) {
                $("#classificacao").find("input[type=checkbox]:checked").attr("checked", false);
                $("#classificacao").find("input[type=checkbox]").attr("disabled", true);
                $("#ch_DanoLeve").attr("disabled", false);
                $("#ch_DanoModerado").attr("disabled", false);
                $("#ch_DanoGrave").attr("disabled", false);
                $("#ch_Obito").attr("disabled", false);
                var elemento = $(e).find("input");
                $(elemento).prop("checked", true);
                $(elemento).attr("disabled", false);               
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(2)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('1');
            } else {
                $("#classificacao").find("input[type=checkbox]").attr("disabled", false);
                $("#ch_DanoLeve").attr("disabled", "disabled");
                $("#ch_DanoModerado").attr("disabled", "disabled");
                $("#ch_DanoGrave").attr("disabled", "disabled");
                $("#ch_Obito").attr("disabled", "disabled");
                $("#dl_prazo_resposta").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(1)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", false);
                $("#dl_prazo_resposta").val('0');
            }

        }

        function ch_Dano(e) {

            var elemento = $(e).find("input:checked");
            var checado = $(e).find("input:checked").val();
            console.log(elemento);           

            if (  (checado == "on")  ) {

                $("#ch_DanoLeve").attr("disabled", "disabled");
                $("#ch_DanoModerado").attr("disabled", "disabled");
                $("#ch_DanoGrave").attr("disabled", "disabled");
                $("#ch_Obito").attr("disabled", "disabled");
                $(elemento).attr("disabled", false);

                //$("#ch_DanoLeve").attr("disabled", false);

                $("#ch_DanoLeve").prop("checked", false);
                $("#ch_DanoModerado").prop("checked", false);
                $("#ch_DanoGrave").prop("checked", false);
                $("#ch_Obito").prop("checked", false);
                $(elemento).prop("checked", true);

                $("#dl_prazo_resposta option:eq(0)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(2)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('1');
            } else {
                $("#ch_DanoLeve").attr("disabled", false);
                $("#ch_DanoModerado").attr("disabled", false);
                $("#ch_DanoGrave").attr("disabled", false);
                $("#ch_Obito").attr("disabled", false);
                
                $("#dl_prazo_resposta").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(1)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", false);
                $("#dl_prazo_resposta").val('0');
            }

        }

        function ch_DanoModerado(e) {

            // ch_DanoModerado ch_DanoLeve
            var elemento = $(e);
            console.log(elemento);

            if (($("input[name=ch_DanoModerado]:checked").val() == "on")) {

                $("#ch_DanoLeve").attr("disabled", "disabled");
                $("#ch_DanoGrave").attr("disabled", "disabled");
                $("#ch_Obito").attr("disabled", "disabled");
                $("#ch_DanoModerado").attr("disabled", false);

                $("#ch_DanoLeve").prop("checked", false);
                $("#ch_DanoGrave").prop("checked", false);
                $("#ch_Obito").prop("checked", false);

                $("#dl_prazo_resposta option:eq(0)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(2)").attr("disabled", "disabled");
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", "disabled");
                $("#dl_prazo_resposta").val('1');
            } else {
                $("#ch_DanoLeve").attr("disabled", false);
                $("#ch_DanoModerado").attr("disabled", false);
                $("#ch_DanoGrave").attr("disabled", false);
                $("#ch_Obito").attr("disabled", false);

                $("#dl_prazo_resposta").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(0)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(1)").attr("disabled", false);
                $("#dl_prazo_resposta option:eq(3)").attr("disabled", false);
                $("#dl_prazo_resposta").val('0');
            }
        }

        function ReabilitaOpcoes() {
            
            $("#classificacao").find("input[type=checkbox]").attr("disabled", false);
            $("#dl_prazo_resposta").attr("disabled", false);
            $("#dl_prazo_resposta option:eq(0)").attr("disabled", false);
            $("#dl_prazo_resposta option:eq(1)").attr("disabled", false);
            $("#dl_prazo_resposta option:eq(2)").attr("disabled", false);
            $("#dl_prazo_resposta option:eq(3)").attr("disabled", false);
            $("#dl_prazo_resposta").val('0');

            $("#ch_DanoLeve").attr("disabled", true);
            $("#ch_DanoModerado").attr("disabled", true);
            $("#ch_DanoGrave").attr("disabled", true);
            $("#ch_Obito").attr("disabled", true);
        }


    </script>

</body>
</html>
