<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Lista_QueixaReacao.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Lista_QueixaReacao" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="Grid.js" type="text/javascript"></script>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />

    <%--/*-- teste --*/--%>
    <script src="scripts/jquery-1.11.3.min.js"></script>
    <script src="bootstrap/3.3.5/js/bootstrap.js"></script>
    <script src="scripts/bootstrap-datepicker.js"></script>
    <script src="scripts/bootstrap-datepicker-globalize.js"></script>
    <script src="scripts/locales/bootstrap-datepicker.pt-BR.min.js"></script>
    <script src="scripts/jquery.maskedinput.js"></script>
    <script src="scripts/jquery.priceformat.js"></script>
    <link href="bootstrap/3.3.5/css/bootstrap.css" rel="stylesheet" />
    <link href="scripts/datepicker/css/datepicker.css" rel="stylesheet" />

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

        .IE_RESPOSTA_SETOR_1, .IE_RESPOSTA_SETOR_2, .IE_RESPOSTA_SETOR_3, .IE_RESPOSTA_SETOR_4 {
            font-size: 1px;
        }

        .Esconder {
            visibility:hidden;
            font-size: 0px;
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
                        <%--style="color: white;">Desvio de Qualidade e Reação Adversa--%>
                    </td>
                </tr>
            </table>
            </br>
            <table border="0" style="width: 100%;">
                <tr>
                    <td class="tdMenu">
                        <table>
                            <tr>
                                <td style="color: white;">Pesquisa por Nome:
                                </td>
                                <td>
                                    <asp:TextBox ID="tx_pesquisa" runat="server"></asp:TextBox>
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;</td>
                                <td>
                                    <asp:Button ID="bt_pesquisar" CssClass="Botao" runat="server" Text="Pesquisar" OnClick="bt_pesquisar_Click" />
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;</td>
                                <td>
                                    <asp:Button ID="bt_limpar" CssClass="Botao" runat="server" Text="Limpar Pesquisa" OnClick="bt_limpar_Click" />
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <asp:Button ID="bt_atualizar" 
                                        CssClass="Botao" 
                                        runat="server" 
                                        Text="Atualizar" 
                                        OnClick="bt_atualizar_Click"
                                        Width="70" 
                                        ToolTip="Atualizar marcações de validação." />
                                </td>

                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <div id="btBlock" style="display: none;">

                <%--ID Setas--%>
                <span>
                    <asp:LinkButton ID="bt_Notificacao_up" CssClass="bt_Notificacao_up up selected"
                        CommandName="bt_Notificacao_up"
                        OnClick="bt_Notificacao_up_Click" runat="server"
                        ToolTip="Ordenação crescente por Notificação">
                                <span class="glyphicon glyphicon-triangle-top"></span></asp:LinkButton>

                    <asp:LinkButton ID="bt_Notificacao_down" CssClass="bt_Notificacao_down down"
                        CommandName="bt_Notificacao_down"
                        OnClick="bt_Notificacao_down_Click" runat="server"
                        ToolTip="Ordenação decrescente por Notificação">
                                <span class="glyphicon glyphicon-triangle-bottom"></span></asp:LinkButton>
                </span>

                <span></span>
                <span></span>
                <span></span>
                <span></span>
                <span></span>                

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
                            AutoGenerateColumns="false">
                            <Columns>

                                <asp:BoundField HeaderText="Id"
                                    DataField="NR_DESVIOQ"
                                    Visible="true"
                                    ItemStyle-HorizontalAlign="Center" />
                                    <%--ItemStyle-Width="30px" />--%>

                                <asp:BoundField HeaderText="Evento"
                                    DataField="DT_DESVIO"
                                    Visible="true"
                                    ItemStyle-HorizontalAlign="Center" />
                                    <%--ItemStyle-Width="8px" />--%>

                                <asp:BoundField HeaderText="Recebido"
                                    DataField="DT_INCLUSAO" />
                                    <%--ItemStyle-Width="120px" />--%>

                                <asp:BoundField HeaderText="Tipo"
                                    DataField="DS_TIPO" />
                                    <%--ItemStyle-Width="120px" />--%>

                                <asp:BoundField HeaderText="Classificação"
                                    DataField="DS_IE_CLASSIFICACAO" />
                                    <%--ItemStyle-Width="120px" />--%>

                                <asp:BoundField HeaderText="Setor onde ocorreu"
                                    DataField="DS_SETOR_NOTIFICADO"                                                                           
                                    Visible="True" />
                               <%-- ItemStyle-Width="120px"--%> 

                                <asp:BoundField HeaderText="Setor onde ocorreu"
                                        DataField="CD_SETOR_NOTIFICADO"                                        
                                        Visible="false"
                                />

                                <asp:BoundField HeaderText="Setor Notificado"
                                        DataField="SETOR_CLASSIFICADO"                                        
                                        Visible="true"
                                />


                                <%--TESTE DE PROCEDENTE--%>

                                <asp:TemplateField HeaderText="Procedente"  ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                <span>
                                <asp:CheckBox ID="ch_procedente" runat="server" CommandArgument='<%# Eval("ID_DESVIOQ","{0}") %>' ToolTip="Confirmar procedente" />
                                </span>
                                </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField HeaderText="Validado" DataField="DS_VALIDADO" ItemStyle-Width="60px" />

                                <%--TESTE DE PROCEDENTE FIM--%>



                                <%-- Status --%>

                                <asp:BoundField HeaderText="" DataField="IE_RESPOSTA_SETOR_1"
                                    ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemStyle CssClass="IE_RESPOSTA_SETOR_1"></ItemStyle>
                                </asp:BoundField>

                                <%-- Fim  --%>


                                <asp:TemplateField HeaderText="" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:ImageButton
                                            runat="server"
                                            ID="bt_visualizar"
                                            OnClick="bt_visualizar_Click"
                                            ImageUrl="Images/visualizar.png"                                            
                                            CommandArgument='<%# Eval("ID_DESVIOQ") + ";" + Eval("CD_SETOR_NOTIFICADO") %>' 
                                            /> 
                                       <asp:ImageButton 
                                            runat="server"
                                            ID="bt_resposta"
                                            OnClick="bt_visualizar_2_Click"
                                            ImageUrl="Images/resposta.png" 
                                            CommandArgument='<%# Eval("ID_DESVIOQ","{0}") %>' 
                                            /> 
                                  
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField 
                                    DataField="ID_DESVIOQ"
                                    Visible="true"                                                                                               
                                    ItemStyle-CssClass="Esconder" HeaderStyle-CssClass="Esconder"/>
                                



                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
