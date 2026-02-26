<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Notificados_Lista.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Notificados_Lista" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title><script src="Grid.js" type="text/javascript"></script>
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
    <link href="Css/jquery-ui.css" rel="stylesheet" type="text/css" />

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
                
            var setor1 = $("td.IE_RESPOSTA_SETOR_1");
            $.each(setor1, function (key, value) {
                var r = $(this).html();
                $(this).html('');
                light($(this), r);
            });
        });

        function light(objeto, resposta) {
            if (resposta == 'S') {
                $(objeto).append("<span class='green_light'></span>");
            } else if (resposta == 'N') {
                $(objeto).append("<span class='red_light'></span>");
            } else if (resposta == 'X') {
                $(objeto).append("<span class='regular_light'></span>");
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

        /*-- FIM --*/

        /*-- teste de cores --*/
        .red_light, .green_light, .regular_light {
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

        .IE_RESPOSTA_SETOR_1 {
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
        .auto-style1 {
            width: 398px;
        }

        /*-- Olho --*/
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
            padding-right: 5px;
        }
    </style>
</head>
<body class="Conteudo">
    <form id="form1" runat="server">
        <div>
            <table border="1" style="width: 100%;">
                <tr>
                    <%--  <td align="center" class="CabecalhoLista">Listar Incidentes
                    </td>--%>
                    <td align="center" class="CabecalhoLista"
                        <%--<asp:Literal ID="Literal_Titulo" runat="server"></asp:Literal>--%>
                        style="color: white;">Feedback de Análises
                    </td>
                </tr>
            </table>
            </br>
                <table border="0" style="width: 100%;">
                    <tr>
                        <td class="tdMenu">
                            <table>
                                <tr>
                                    <td style="color: white;">Pesquisa Descrição:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="tx_pesquisa" runat="server" style="width: 174px;height: 21px"></asp:TextBox>                                       
                                    </td> 
                                    <td class="auto-style1"> <span class="Largura1"></span>
                                    
                                        <asp:Button ID="bt_pesquisar" CssClass="Botao" Width="80px" runat="server" Text="Pesquisar" OnClick="bt_pesquisar_Click" />
                                        <asp:Button ID="bt_limpar"    CssClass="Botao" Width="80px" runat="server" Text="Limpar"    OnClick="bt_limpar_Click"/>
                                    </td>
                                    
                                </tr>

                            </table>
                        </td>
                    </tr>
                </table>
            <div class="tdMenu" style="padding-top: 9px; padding-bottom: 30px;">                
                <label style="color: white;">&nbsp;&nbsp;Setor Notificante:</label>
                <asp:DropDownList ID="dl_setor_notificante" runat="server" OnSelectedIndexChanged="dl_setor_notificante_SelectedIndexChanged">
                </asp:DropDownList>                
                <label style="width: 132px;color: white;">Setor Notificado:&nbsp;&nbsp;</label>
                <asp:DropDownList ID="dl_setor_notificado" runat="server" OnSelectedIndexChanged="dl_setor_notificado_SelectedIndexChanged">
                </asp:DropDownList>
            </div>

            <table border="0" style="width: 100%;">
                <tr>
                    <td class="tdMenu">
                        <table>
                            <tr>
                                <td style="padding-top: 9px;">
                                    <label style="width: 132px;color: white;">Incidente:</label>
                                    <asp:TextBox ID="dt_ini_incidente" CssClass="datepicker" runat="server" Width="90" 
                                        color="black" Height="22" MaxLength="10" ToolTip="Período em relação à data do incidente.">
                                    </asp:TextBox>
                                    <label style="width: 32px;color: white;">até</label>
                                    <asp:TextBox ID="dt_fim_incidente" CssClass="datepicker" runat="server" Width="90" 
                                        color="black" Height="22" MaxLength="10" ToolTip="Período em relação à data do incidente.">
                                    </asp:TextBox>                                                                        
                                </td>
                                    
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <%-- Setas do GRID --%>
            <div id="btBlock" style="display: none;">               
                <span>
                    <asp:LinkButton ID="bt_notificacao_up" CssClass="bt_notificacao_up up selected"
                        CommandName="bt_notificacao_up"
                        OnClick="bt_notificacao_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Procedente"> 
                    <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_notificacao_down" CssClass="bt_notificacao_down down"
                        CommandName="bt_notificacao_down"
                        OnClick="bt_notificacao_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Procedente"> 
                    <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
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

                <span></span>

                <span></span>
                  <span>
                    <asp:LinkButton ID="bt_Dt_Incidente_up" CssClass="bt_Dt_Incidente_up up selected"
                        CommandName="bt_Dt_Incidente_up"
                        OnClick="bt_Dt_Incidente_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Data"> 
                        <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_Dt_Incidente_down" CssClass="bt_Dt_Incidente_down down"
                        CommandName="bt_Dt_Incidente_down"
                        OnClick="bt_Dt_Incidente_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Data"> 
                        <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
                </span>

                <%--<span>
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
                </span>--%>
                <%--<span>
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
                <span></span>--%>
              
                <%--<span>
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
                </span>--%>
            </div>
            <%-- FIM --%>

            <table border="0" style="width: 100%;">
                <tr>
                    <td>
                        <asp:GridView CssClass="gridview" 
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
                            OnSelectedIndexChanged="GridViewData_SelectedIndexChanged1">
                            <Columns>
                               
                                <asp:BoundField HeaderText="Notificação"
                                    DataField="ID_NOTIFICACAO"   
                                    Visible="false"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="8%" />

                                 <asp:BoundField HeaderText="Procedente"
                                    DataField="CD_PROCEDENTE"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="8%" />

                                <asp:BoundField HeaderText="CD Notificante"
                                    DataField="CD_SETOR_NOTIFICANTE"
                                    Visible="false"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="30px" />

                                <asp:BoundField HeaderText="Setor Notificante"
                                    DataField="DS_SETOR_NOTIFICANTE"
                                    ItemStyle-Width="203px" />
                                
                                <asp:BoundField HeaderText="Responsável pela Análise"
                                    DataField="CD_SETOR_NOTIFICADO"
                                    Visible="false"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="1%" />

                                <asp:BoundField HeaderText="Responsável pela Análise"
                                    DataField="DS_SETOR_NOTIFICADO"
                                    ItemStyle-Width="204px" />
                                
                                <asp:BoundField HeaderText="Nome do Paciente"
                                    DataField="ds_nome"
                                    ItemStyle-Width="220px" />

                                <asp:BoundField HeaderText="Data Incidente"
                                    DataField="dt_incidente"
                                    ItemStyle-HorizontalAlign="Center"
                                     ItemStyle-Width="9%"
                                    />

                                <asp:BoundField HeaderText="Classificação"
                                    DataField="CASE_CLASSIFICACAO"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="11%" />


                                <%--USO EM Desvio de Conduta--%>
                                <asp:BoundField HeaderText="ie_tipo"
                                    DataField="IE_TIPO"
                                    Visible="false"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="1%" />
                                <asp:BoundField HeaderText="ie_classificacao"
                                    DataField="IE_CLASSIFICACAO"
                                    Visible="false"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="1%" />


                                <%--<asp:BoundField HeaderText="Classificação"
                                    DataField="CASE_CLASSIFICACAO"
                                    ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="11%" />--%>

                              <%--  <asp:TemplateField HeaderText="Descrição"
                                    HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="left"
                                    ItemStyle-Width="14%"
                                    ItemStyle-CssClass="Descricao">
                                    <ItemTemplate>
                                        <div
                                            style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis; width: 140px;">
                                            <%#Eval("DS_DESCRICAO_EVENTO") %>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

<%--                                <asp:BoundField DataField="DS_DESCRICAO_EVENTO"
                                    ItemStyle-CssClass="DS_DESCRICAO_EVENTO"
                                    Visible="true" />--%>

                                <%--<asp:TemplateField ItemStyle-Width="10px" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btn" runat="server">
                                        <span class="glyphicon glyphicon-eye-open"></span>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>



                                <%-- Status --%>
                                <%--<asp:BoundField HeaderText="" DataField="IE_RESPOSTA_SETOR_1"
                                    ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemStyle CssClass="IE_RESPOSTA_SETOR_1"></ItemStyle>
                                </asp:BoundField>--%>
                                <%-- Fim  --%>



                                <asp:TemplateField HeaderText="Descrição"
                                    HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="left"
                                    ItemStyle-Width="14%"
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

                                <asp:TemplateField ItemStyle-Width="10px" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btn" runat="server">
                                        <span class="glyphicon glyphicon-eye-open"></span>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>




                                <%--ÍCONES--%>
                                <asp:TemplateField HeaderText="" ItemStyle-Width="7%" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                         <%-- Relatorio de notificação --%>

                                        <asp:ImageButton runat="server"
                                            ID="bt_notificacao"
                                            OnClick="bt_notificacao_Click"
                                            ImageUrl="Images/visualizar.png"
                                            ToolTip='<%# Eval("DS_DESCRICAO_EVENTO") %>'
                                            CommandArgument='<%# Eval("ID_NOTIFICACAO") + ";" + Eval("CASE_CLASSIFICACAO") + ";" + Eval("CD_PROCEDENTE") + ";" + Eval("CD_SETOR_NOTIFICANTE") %>' />


                                        <%--<asp:ImageButton runat="server"
                                            ID="bt_notificacao"
                                            OnClick="bt_notificacao_Click"
                                            ImageUrl="Images/visualizar.png"
                                            ToolTip='<%# Eval("DS_DESCRICAO_EVENTO") %>'
                                            CommandArgument='<%# Eval("ID_NOTIFICACAO","{0}") %>' />--%>

                                       <%-- <asp:ImageButton runat="server"
                                            ID="bt_notificacao"
                                            CommandArgument='<%# Eval("ID_NOTIFICACAO") + ";" + Eval("CD_SETOR_NOTIFICADO") + ";" + Eval("CD_PROCEDENTE") %>'
                                            OnClick="bt_notificacao_Click"
                                            ImageUrl="Images/edit.png" />--%>

                                        <%--Relatorio para impressão da página--%>
                                        <asp:ImageButton
                                            runat="server"
                                            ID="bt_resposta_notificacao"
                                            OnClick="bt_resposta_notificacao_Click"
                                            ImageUrl="Images/impressora.png"
                                            CommandArgument='<%# Eval("ID_NOTIFICACAO") 
                                                            + ";" + Eval("CD_SETOR_NOTIFICADO") 
                                                            + ";" + Eval("CD_PROCEDENTE") 
                                                            + ";" + Eval("CD_SETOR_NOTIFICANTE")
                                                            + ";" + Eval("CASE_CLASSIFICACAO")
                                                            + ";" + Eval("IE_TIPO")
                                                            + ";" + Eval("IE_CLASSIFICACAO")
                                                            %>' />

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
