<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_Londres.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_Londres" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Protocolo de Londres Obito</title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
         .textarea {
            resize: none;
        }
        .auto-style1 {
            width: 531px;
        }

        .auto-style2 {
            color: black;
            width: 359px;
        }

        .auto-style3 {
            color: black;
            width: 214px;
        }
    </style>
    <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
        }
    </script>


    <!-- Calendario-->
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.0/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>
    <script>
        $(function () {
            $("#dt_Prot_Lond").datepicker({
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
    <!-- Fim Calendario-->

</head>
<body>
    <form id="form1" runat="server">

       <div>
            <asp:ImageButton CssClass="btPrint" runat="server" ID="bt_imprimir"
                OnClientClick="Imprimir('bt_imprimir');"
                ImageUrl="Images/impressora1.png" ToolTip="Imprimir avaliação na impressora." />
        </div>

        </br>

        <%--<td colspan="3" id="td_identificacao" class="auto-style2">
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
        </td>--%>
        <%--Cabecalho--%>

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
        <%-- </tr>--%>
        <%-- </table>--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;font-size:14px;color: black;">
                        <asp:Literal ID="Literal_Londres_Cab" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%;font-size:14px;color: black;">
                        <asp:Literal ID="Literal_Londres" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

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

        <div></div>
                
        <div>
            <hr />
        </div>

        <table border="1" style="width: 100%">
            <tr>
                <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;">
                    <asp:Literal ID="Literal_Fase1" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%;table-layout:fixed">
            <tr>
                <td class="Label" style="width:20px;">a.</td>
                <td class="Label" style="width:190px;">História Clínica Completa:</td>
                <td style="Width:699px">
                    <asp:TextBox ID="Tx_Fase1_Historia" runat="server" MaxLength="50" Width="689px" 
                        Rows="3" TextMode="MultiLine"
                        CssClass="textarea" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="Label">b.</td>
                <td class="Label">Protocolos Relacionados:</td>
                <td>
                    <asp:TextBox ID="Tx_Fase1_Protocolos" runat="server" MaxLength="50" Width="689px"
                        Rows="3" TextMode="MultiLine" 
                        CssClass="textarea" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="Label">c.</td>
                <td class="Label">Observações Imediatas:</td>
                <td>
                    <asp:TextBox ID="Tx_Fase1_Obs" runat="server" MaxLength="50" Width="689px"
                        Rows="3" TextMode="MultiLine" 
                        CssClass="textarea" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="Label">d.</td>
                <td class="Label">Entrevistas com os Envolvidos:</td>
                <td>
                    <asp:TextBox ID="Tx_Fase1_Entrevistas" runat="server" MaxLength="50" Width="689px"
                        Rows="3" TextMode="MultiLine" 
                        CssClass="textarea" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="Label">e.</td>
                <td class="Label">Evidências Físicas:</td>
                <td>
                    <asp:TextBox ID="Tx_Fase1_Evidencias" runat="server" MaxLength="50" Width="689px"
                        Rows="3" TextMode="MultiLine"
                        CssClass="textarea" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="Label">f.</td>
                <td class="Label">Aspectos Relevantes:</td>
                <td>
                    <asp:TextBox ID="Tx_Fase1_Aspectos" runat="server" MaxLength="50" Width="689px"
                        Rows="3" TextMode="MultiLine"             
                        CssClass="textarea" Enabled="false"></asp:TextBox></td>

        <table border="1" style="width: 100%">
            <tr>
                <td colspan="2" style="padding: INHERIT; background-color: #D5969F;
                    width:80%; text-align:left;color: black;">
                    <asp:Literal ID="Literal_Fase2" runat="server"></asp:Literal>
                </td>
                <td colspan="1" style="padding: INHERIT; background-color: #D5969F;
                    width:20%; text-align:center;color: black;">
                    <asp:Literal ID="Literal_Fase22" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td class="auto-style3">Fatores do Paciente</td>
                <td class="auto-style1">
                    <asp:TextBox ID="Tx_Fase2_Paciente" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="Tx_Fase2_Paciente_Rec" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style3">Fatores da Tarefa</td>
                <td class="auto-style1">
                    <asp:TextBox ID="Tx_Fase2_Tarefa" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="Tx_Fase2_Tarefa_Rec" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style3">Fatores Individuais (dos Profissionais)</td>
                <td class="auto-style1">
                    <asp:TextBox ID="Tx_Fase2_Individuais" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="Tx_Fase2_Individuais_Rec" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style3">Fatores da Equipe</td>
                <td class="auto-style1">
                    <asp:TextBox ID="Tx_Fase2_Equipe" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="Tx_Fase2_Equipe_Rec" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style3">Fatores do Ambiente de Trabalho</td>
                <td class="auto-style1">
                    <asp:TextBox ID="Tx_Fase2_Ambiente" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="Tx_Fase2_Ambiente_Rec" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style3">Fatores Organizacionais e Administrativos</td>
                <td class="auto-style1">
                    <asp:TextBox ID="Tx_Fase2_Organizacionais" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="Tx_Fase2_Organizacionais_Rec" runat="server" Width="100%" MaxLength="50"
                        Rows="4" TextMode="MultiLine" CssClass="textarea"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;">
                    <asp:Literal ID="Literal_Fase3" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td>               
                        <asp:TextBox ID="Tx_Anotacoes" runat="server" Width="99.99%" MaxLength="250" Rows="7" 
                            TextMode="MultiLine"
                            CssClass="textarea" Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td style="padding: INHERIT; background-color: #D5969F;  text-align:left;color: black;">
                    <asp:Literal ID="Literal_Avaliadora" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

        <table border="0" style="width:100%">
            <tr>
                <td>
                    <span>
                        <asp:TextBox ID="Tx_Equipe_Avaliadora" runat="server" Width="99.99%" MaxLength="250" Rows="3" 
                            TextMode="MultiLine"
                            CssClass="textarea" Enabled="false"></asp:TextBox>
                    </span>
                </td>
            </tr>
        </table>

        <table border="0" style="width:100%">
            <tr>
                <td></td>
                <td></td>
                <td style="Width: 30%; text-align:right">
                    <asp:Label ID="Label1" runat="server" Text="Rio de Janeiro:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="dt_Prot_Lond" runat="server" Width="90px" 
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <%--Botões--%>
        <table>
            <tr>
                <td>
                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Cadastrar" onclick="bt_gravar_Click"
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown"  
                        Visible="False"/>
                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click"  
                        Visible="False"/>
                </td>
            </tr>
        </table>


    </form>
</body>
</html>

