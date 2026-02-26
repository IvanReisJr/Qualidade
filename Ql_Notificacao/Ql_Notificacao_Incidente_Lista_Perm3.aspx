<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Incidente_Lista_Perm3.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Incidente_Lista_Perm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="Grid.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />

    <script src="scripts/jquery-1.11.3.min.js"></script>
    <script src="bootstrap/3.3.5/js/bootstrap.js"></script>
    <script src="scripts/bootstrap-datepicker.js"></script>
    <script src="scripts/bootstrap-datepicker-globalize.js"></script>
    <script src="scripts/locales/bootstrap-datepicker.pt-BR.min.js"></script>
    <script src="scripts/jquery.maskedinput.js"></script>
    <script src="scripts/jquery.priceformat.js"></script>
    <link href="bootstrap/3.3.5/css/bootstrap.css" rel="stylesheet" />
    <link href="scripts/datepicker/css/datepicker.css" rel="stylesheet" />

    <script type="text/javascript" src="scripts/jquery.min.js"></script>
    <script src="scripts/jquery-ui.js" type="text/javascript"></script>
    <link href="Css/jquery-ui-1.11.4.custom/jquery-ui.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">
        jQuery(function () {
            var btBlockArr = jQuery('#btBlock').children();
            var numOfBlock = btBlockArr.length;
            var thTitle = jQuery('th');
            for (x = 0; x < numOfBlock; x++) {
                $(thTitle[x]).append($(btBlockArr[x]).html());
            }

            jQuery('.gridCursor a').click(function () {
                jQuery(this).addClass('clicked');
            });

            var setor1 = $("td.IE_COR_1");
            var setor2 = $("td.IE_COR_2");
            var setor3 = $("td.IE_COR_3");
            var setor4 = $("td.IE_COR_4");

            $.each(setor1, function (key, value) {
                var r = $(this).html();
                $(this).html('');
                //console.log(r);
                light($(this), r);
            });

            $.each(setor2, function (key, value) {
                var r = $(this).html();
                $(this).html('');
                light($(this), r);
            });

            $.each(setor3, function (key, value) {
                var r = $(this).html();
                $(this).html('');
                light($(this), r);
            });

            $.each(setor4, function (key, value) {
                var r = $(this).html();
                $(this).html('');
                light($(this), r);
            });
        });

        function light(objeto, resposta) {
            if (resposta == 'Verde') {
                $(objeto).append("<span class='green_light'></span>");
            } else if (resposta == 'Vermelho') {
                $(objeto).append("<span class='red_light'></span>");
            } else if (resposta == 'Transparente') {
                $(objeto).append("<span class='regular_light'></span>");
            } else if (resposta == 'Amarelo') {
                $(objeto).append("<span class='yellow_light'></span>");
            } else if (resposta == 'Cinza') {
                $(objeto).append("<span class='gray_light'></span>");
            }
        }


        $(document).on("click", "[id*=btn]", function () {
            $("#description").html($(".DS_DESCRICAO_EVENTO", $(this).closest('tr')).html());
            $("#dialog").dialog({
                title: "Detalhes",
                width: 550,
                buttons: {
                    Ok: function () {
                        $(this).dialog('close');
                    }
                },
                modal: true
            });
            return false;
        });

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
        });
    </script>
    <%--/*-- FIM --*/--%>

    <style>
        .gridview {
            width: 100%;
            word-wrap: break-word;
            table-layout: auto;
        }

        /* -- Campo Up Down no GRID --*/
        .glyphicon-arrow-down, .glyphicon-arrow-up {
            font-size: 0.75em !important;
        }

        .glyphicon-sort-by-alphabet, .glyphicon-sort-by-alphabet-alt {
            font-size: 1.1em !important;
        }

        .BotaoNovo .glyphicon {
            color: #504788 !important;
            font-size: 1.5em !important;
            opacity: 1.0 !important;
            filter: alpha(opacity=100) !important;
        }

            .BotaoNovo .glyphicon:hover {
                opacity: 0.7 !important;
                filter: alpha(opacity=70) !important;
            }

        .gridCursor .glyphicon {
            color: #fff;
            font-size: 1.0em;
            opacity: 0.4;
            filter: alpha(opacity=40);
        }

        .selected .glyphicon {
            opacity: 1.0 !important;
            filter: alpha(opacity=100) !important;
            color: #fff !important;
        }

        .gridCursor .up span {
            margin-left: 5px;
        }

        .gridview .glyphicon:hover {
            opacity: 1.0 !important;
            filter: alpha(opacity=100) !important;
            color: #fff;
        }

        .glyphiconClick {
            color: #504788 !important;
            font-size: 1.5em !important;
            opacity: 1.0 !important;
            filter: alpha(opacity=100) !important;
        }

        .gridview .glyphiconClick:hover {
            opacity: 0.7 !important;
            filter: alpha(opacity=70) !important;
        }

        .pict {
            -webkit-border-radius: 9px;
            -moz-border-radius: 9px;
            border-radius: 9px;
        }

        .ui-datepicker {
            width: 13.1em !important;
        }

        /*-- FIM --*/

        /*-- teste de cores --*/
        .red_light, .green_light, .regular_light, .yellow_light, .gray_light {
            margin: 0px;
            width: 15px;
            height: 15px;
            display: inline-block;
            border: 1px solid;
            border-radius: 100%;
        }

        .red_light {
            background: #e74c3c;
            border-color: red;
        }

        .green_light {
            background: #1abc9c;
            border-color: green;
        }

        .regular_light {
            background: #f0f0f0;
            border-color: #5f5f5f;
        }

        .yellow_light {
            background: #ffe000;
            border-color: yellow;
        }

        .gray_light {
            background: #7A7676;
            border-color: gray;
        }

        .IE_COR_1, .IE_COR_2, .IE_COR_3, .IE_COR_4 {
            font-size: 1px;
        }

        .Conteudo th {
            text-align: left;
            font-size: 0.72em;
            /*padding: 5px 9px;*/
            padding-left: 5px;
            border-width: 0px;
            border-style: initial;
            border-color: initial;
            border-image: initial;
        }

        .DS_DESCRICAO_EVENTO {
            display: none;
        }

        .ui-widget-header {
            background-image: none !important;
            background-color: #A74660 !important;
            border: 2px solid #A74660 !important;
        }

        .ui-state-default {
            background-image: none !important;
            background-color: #A74660 !important;
            border: 1px solid #A74660 !important;
        }

            .ui-state-default:focus {
                color: white !important;
            }

        .ui-state-hover .ui-icon {
            background-image: none;
        }

        .ui-dialog-titlebar-close {
            display: none;
        }

        .ui-state-highlight, .ui-widget-content .ui-state-highlight, .ui-widget-header .ui-state-highlight {
            color: #060606 !important;
        }

        .glyphicon-eye-open {
            color: black !important;
            padding-left: 5px;
        }
    </style>
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <table border="1" style="width: 100%;">
                <tr>
                    <td align="center" class="CabecalhoLista">
                        <asp:Literal ID="Literal_Titulo" runat="server"></asp:Literal>
                    </td>

                </tr>
            </table>

            <table border="0" style="width: 100%;">
                <tr>
                    <td class="tdMenu">
                        <table>
                            <tr>
                                <td style="color: white;">Pesquisa Descrição:
                                </td>
                                <td>
                                    <asp:TextBox Style="width: 255px;" ID="tx_pesquisa" runat="server"></asp:TextBox>
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <asp:Button ID="bt_pesquisar" CssClass="Botao" runat="server" Text="Pesquisar" OnClick="bt_pesquisar_Click" />
                                </td>

                                <td>
                                    <asp:Button ID="bt_limpar" CssClass="Botao" runat="server" Text="Limpar Pesquisa" OnClick="bt_limpar_Click" />
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>


            <div class="tdMenu" style="padding-top: 9px; padding-bottom: 19px;">
                <label style="width: 132px; color: white;">Responável pela Análise:&nbsp;&nbsp;</label>
                <asp:DropDownList ID="dl_setor_notificado" runat="server" OnSelectedIndexChanged="dl_setor_notificado_SelectedIndexChanged">
                </asp:DropDownList>
                <label style="color: white;">&nbsp;&nbsp;Setor Notificante:</label>
                <asp:DropDownList ID="dl_setor_notificante" runat="server" OnSelectedIndexChanged="dl_setor_notificante_SelectedIndexChanged">
                </asp:DropDownList>
                <label style="color: white;">&nbsp;&nbsp;Classificação:</label>
                <asp:DropDownList ID="dl_classificacao" Width="245" runat="server">
                    <asp:ListItem Text="Todas" Value="T" />
                    <asp:ListItem Text="Circunstâncias de Risco" Value="Circunstâncias de Risco" />
                    <asp:ListItem Text="Evento SEM dano" Value="Evento SEM dano" />
                    <asp:ListItem Text="Evento Adverso Dano Leve" Value="Evento Adverso Dano Leve" />
                    <asp:ListItem Text="Evento Adverso Dano Moderado" Value="Evento Adverso Dano Moderado" />
                    <asp:ListItem Text="Evento Adverso Dano Grave" Value="Evento Adverso Dano Grave" />
                    <asp:ListItem Text="Evento Adverso Óbito" Value="Evento Adverso Óbito" />
                    <asp:ListItem Text="NEAR MISS" Value="NEAR MISS" />

                </asp:DropDownList>
            </div>

            <table border="0" style="width: 100%;">
                <tr>
                    <td class="tdMenu">
                        <table style="width: 62%;">
                            <tr>
                                <td style="padding-top: 9px;">
                                    <label style="width: 132px; color: white;">Incidente:</label>
                                    <asp:TextBox ID="dt_ini_incidente" CssClass="datepicker" runat="server" Width="90" color="black" Height="22" MaxLength="10" ToolTip="Período em relação à data do incidente."></asp:TextBox>
                                    <label style="width: 32px; padding-left: 6px; color: white;">até</label>
                                    <asp:TextBox ID="dt_fim_incidente" CssClass="datepicker" runat="server" Width="90" color="black" Height="22" MaxLength="10" ToolTip="Período em relação à data do incidente."></asp:TextBox>
                                    <asp:CheckBox ID="ch_Reuniao" runat="server" Style="color: white; padding-left: 27px;" Text="&nbsp;Núcleo de Segurança" />
                                </td>
                                <td style="padding-top: 9px; padding-left: 47px;">
                                    <label style="color: white;">Período de Notificações:</label>
                                    <asp:TextBox ID="tx_dt_ini" Class="datepicker" runat="server" Width="90" color="black" Height="22" MaxLength="10" ToolTip="Período em relação à Notificação."></asp:TextBox>
                                    <label style="width: 32px; padding-left: 6px; color: white;">até</label>
                                    <asp:TextBox ID="tx_dt_fim" Class="datepicker" runat="server" Width="90" color="black" Height="22" MaxLength="10" ToolTip="Período em relação à Notificação."></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <%-- Botões do GRID --%>
            <div id="btBlock" style="display: none;">
                <span>
                    <asp:LinkButton ID="bt_Notificacao_up" CssClass="bt_Notificacao_up up selected"
                        CommandName="bt_Notificacao_up"
                        OnClick="bt_Notificacao_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Notificação">                         
                        <span class="glyphicon glyphicon-triangle-top"></span>                        
                    </asp:LinkButton>

                    <asp:LinkButton ID="bt_Notificacao_down" CssClass="bt_Notificacao_down down"
                        CommandName="bt_Notificacao_down"
                        OnClick="bt_Notificacao_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Notificação"> 
                        <span class="glyphicon glyphicon-triangle-bottom"></span>                                                
                    </asp:LinkButton>
                </span>

                <span>
                    <asp:LinkButton ID="bt_Procedente_up" CssClass="bt_Procedente_up up selected"
                        CommandName="bt_Procedente_up"
                        OnClick="bt_Procedente_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Procedente"> 
                        <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_Procedente_down" CssClass="bt_Procedente_down down"
                        CommandName="bt_Procedente_down"
                        OnClick="bt_Procedente_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Procedente"> 
                        <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
                </span>

                <span>
                    <asp:LinkButton ID="bt_Setor_Notificado_up" CssClass="bt_Setor_Notificado_up up selected"
                        CommandName="bt_Setor_Notificado_up"
                        OnClick="bt_Setor_Notificado_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Setor"> 
                        <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_Setor_Notificado_down" CssClass="bt_Setor_Notificado_down down"
                        CommandName="bt_Setor_Notificado_down"
                        OnClick="bt_Setor_Notificado_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Setor"> 
                        <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
                </span>

                <span>
                    <asp:LinkButton ID="bt_Setor_Notificante_up" CssClass="bt_Setor_Notificante_up up selected"
                        CommandName="bt_Setor_Notificante_up"
                        OnClick="bt_Setor_Notificante_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Setor"> 
                        <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_Setor_Notificante_down" CssClass="bt_Setor_Notificante_down down"
                        CommandName="bt_Setor_Notificante_down"
                        OnClick="bt_Setor_Notificante_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Setor"> 
                        <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
                </span>
                <span></span>
                <span></span>
                <span></span>
                <span>
                    <asp:LinkButton ID="bt_Classificacao_up" CssClass="bt_Classificacao_up up selected"
                        CommandName="bt_Classificacao_up"
                        OnClick="bt_Classificacao_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Setor"> 
                        <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_Classificacao_down" CssClass="bt_Classificacao_down down"
                        CommandName="bt_Classificacao_down"
                        OnClick="bt_Classificacao_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Setor"> 
                        <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
                </span>

            </div>
            <%-- FIM --%>



            <table border="0" style="width: 100%;">
                <tr>
                    <td>
                        <asp:GridView CssClass="gridview gridCursor"
                            ID="GridViewData"
                            runat="server"
                            BackColor="White"
                            EmptyDataText="<span class='message'>Sem registros para a pesquisa</span>"
                            ForeColor="Black"
                            BorderColor="#CCCCCC"
                            BorderStyle="None"
                            BorderWidth="1px"
                            CellPadding="3"
                            EnableModelValidation="True"
                            AutoGenerateColumns="false"
                            OnSelectedIndexChanged="GridViewData_SelectedIndexChanged">
                            <Columns>

                                <asp:BoundField HeaderText="Id"
                                    DataField="NR_NOTIFICACAO"
                                    Visible="true"
                                    ItemStyle-CssClass="Id"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="6%" />

                                <asp:BoundField HeaderText="Procedente"
                                    DataField="CD_PROCEDENTE"
                                    Visible="true"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="108px" />

                                <asp:BoundField HeaderText="Responsável pela Análise"
                                    DataField="CD_SETOR_NOTIFICADO"
                                    ItemStyle-Width="12%" />

                                <asp:BoundField HeaderText="Setor Notificante"
                                    DataField="CD_SETOR_NOTIFICANTE"
                                    ItemStyle-Width="148px" />

                                <asp:TemplateField HeaderText="Nome do Paciente"
                                    HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="left"
                                    ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <div
                                            style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis; width: 140px;">
                                            <%#Eval("ds_nome") %>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField HeaderText="Data Incidente"
                                    DataField="dt_data_incidente"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="10px" />

                                <asp:BoundField HeaderText="Notificado em"
                                    DataField="dt_data_receb_notif"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="10px" />

                                <asp:BoundField HeaderText="Classificação"
                                    DataField="CASE_CLASSIFICACAO"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="138px" />

                                <asp:TemplateField HeaderText="Descrição"
                                    HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="left"
                                    ItemStyle-Width="10%"
                                    ItemStyle-CssClass="Descricao">
                                    <ItemTemplate>
                                        <div
                                            style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis; width: 140px;">
                                            <%#Eval("DS_DESCRICAO_EVENTO") %>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="DS_DESCRICAO_EVENTO"
                                    ItemStyle-CssClass="DS_DESCRICAO_EVENTO"
                                    Visible="true" />

                                <asp:TemplateField ItemStyle-Width="10px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btn" runat="server">
                                        <span class="glyphicon glyphicon-eye-open"></span>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="0%">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="HiddenFieldDifferentUsers" Value='<%# Eval("ID_NOTIFICACAO") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField HeaderText="" DataField="IE_COR_1"
                                    ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemStyle CssClass="IE_COR_1"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField HeaderText="" DataField="IE_COR_2"
                                    ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemStyle CssClass="IE_COR_2"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField HeaderText="" DataField="IE_COR_3"
                                    ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemStyle CssClass="IE_COR_3"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField HeaderText="" DataField="IE_COR_4"
                                    ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemStyle CssClass="IE_COR_4"></ItemStyle>
                                </asp:BoundField>

                                <%-- Fim  --%>


                                <asp:TemplateField HeaderText="" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Left">
                                    <ItemTemplate>
                                        <asp:ImageButton runat="server"
                                            ID="bt_editar"
                                            OnClientClick='<%# Eval("ID_NOTIFICACAO","Javascript:return RedirecionaParaEdicao(\"Ql_Notificacao_GestaoQualidade\", \"{0}\");") %>'
                                            ImageUrl="Images/edit.png"
                                            Visible="<%#ShowHideButton()%>" />
                                        <asp:ImageButton runat="server"
                                            ID="bt_visualizar"
                                            OnClick="bt_visualizar_Click"
                                            ToolTip='<%# Eval("DS_DESCRICAO_EVENTO") %>'
                                            ImageUrl="Images/visualizar.png"
                                            CommandArgument='<%# Eval("ID_NOTIFICACAO","{0}") %>' />
                                        <asp:ImageButton runat="server"
                                            ID="bt_resposta"
                                            OnClientClick='<%# Eval("ID_NOTIFICACAO","Javascript:return RedirecionaParaEdicao(\"Ql_Notificacao_Resposta\", \"{0}\");") %>'
                                            ImageUrl="Images/resposta.png" />
                                        <%-- Anexo --%>
                                        <asp:ImageButton runat="server"
                                            ID="bt_anexo"
                                            OnClientClick='<%# Eval("ID_NOTIFICACAO","Javascript:return RedirecionaParaEdicao(\"Ql_Notificacao_Anexo\", \"{0}\");") %>'
                                            ImageUrl="Images/clip.png" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <div id="dialog" style="display: none">
                            <br />
                            <b>Evento:</b> <span id="description"></span>
                        </div>

                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
