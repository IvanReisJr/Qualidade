<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Rel_Farmaco.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Rel_Farmaco" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Farmacovigilância</title>
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.0/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="http://code.jquery.com/ui/1.9.0/jquery-ui.js"></script>
    <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
        }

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
            $('#Tx_Descricao,#Tx_Desfecho').keydown(limitTextareaLine);
        });

        $(document).ready(function () {
            var MaxLength = 250;
            $('#Tx_Descricao,#Tx_Desfecho').keypress(function (e) {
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

    <style type="text/css">

        #Rd_Falha {
        display:inline-table;
              
        }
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

        .auto-style8 {
            width: 49px;
        }

        .tddesfecho {
            text-align: center;
        }
        .auto-style9 {
            color: black;
            width: 398px;
        }
        .auto-style11 {
            width: 171px;
            height: 32px;
        }
        .auto-style13 {
            width: 16%;
        }
        .auto-style15 {
            width: 327px;
        }
        .auto-style16 {
            width: 115px;
        }
        .auto-style17 {
            width: 12px;
        }
        .auto-style19 {
            width: 37%;
        }
        .auto-style22 {
            width: 34%;
        }
        @media print {
            .auto-style11 {
            width: 140px;            
            }
        }


        .auto-style23 {
            width: 16%;
            height: 28px;
        }
        .auto-style24 {
            width: 34%;
            height: 28px;
        }
        .auto-style25 {
            width: 37%;
            height: 28px;
        }


        .auto-style26 {
            color: black;
            height: 20px;
        }
        .auto-style27 {
            height: 20px;
        }


        </style>
</head>

<body>
    <form id="form2" runat="server">


        <div>
            <asp:ImageButton CssClass="btPrint" runat="server" ID="bt_imprimir"
                OnClientClick="Imprimir('bt_imprimir');"
                ImageUrl="Images/impressora1.png" ToolTip="Imprimir avaliação na impressora." />
        </div>

        <%--CabecalhoFuncionario--%>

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

        <div>
            <table style="width: 100%">
                <tr>
                    <td id="td1" class="auto-style2">
                        <table border="1" style="width: 100%">
                            <tr>
                                <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%; color: black;">
                                    <asp:Literal ID="LiteralForm" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>

        <%--Identificação do Paciente / Setor--%>        
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;">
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
                <%--<td>
                    <asp:Label ID="nr_prontuario" runat="server" Width="150" />
                </td>--%>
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
                <td class="auto-style26">Médico Assistente:</td>
                <td colspan="5" class="auto-style27">
                    <asp:Label ID="nm_medico" runat="server" />
                </td>
            </tr>
            <%-- Linha 5 --%>
            <tr>
                <%--<td class="Label">Local da Ocorrência:</td>
                <td colspan="3">
                    <asp:Label ID="ds_ocorrencia" runat="server" />
                </td>--%>
                <%--    <td class="Label" align="right">Notificação:</td>
                    <td colspan="1">
                        <asp:Label ID="nr_notificacao" runat="server" />
                    </td>--%>
            </tr>
        </table>

        <div style="display: none">
            <table style="width: 100%">
                <tr>
                    <td id="td2" class="auto-style2">
                        <table border="1" style="width: 100%">
                            <tr>
                                <td align="center" style="padding: INHERIT; background-color: #D5969F; width: 100%">
                                    <asp:Literal ID="Literal_Adverso" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>


        <table border="1" style="width: 100%;">
            <tr>
                <td class="auto-style8">
                    <asp:Label ID="Label4" runat="server" Text="Unidade:" ForeColor="Black"></asp:Label></td>                
                <td style="color: black; text-align: left; top: 2px; left: 257px; width:200px;">
                    <asp:RadioButtonList ID="Rd_Local" runat="server"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="2">Barra</asp:ListItem>
                        <asp:ListItem Value="1">Laranjeiras</asp:ListItem>
                    </asp:RadioButtonList>
                </td>                                
                <td style="color: black; text-align: left; top: 2px; left: 257px; width:95px;">Notificação:</td>
                <td colspan="1">
                    <asp:Label ID="nr_notificacao" runat="server" />
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%;">
            <tr>
                <td class="auto-style8">
                    <asp:Label ID="Label3" runat="server" Text="Tipo:" ForeColor="Black"></asp:Label>
                </td>                
                <td style="color: black; text-align: left; top: 2px; left: 257px;">
                    <asp:RadioButtonList ID="Rd_Tipo" runat="server"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1"> Queixa Técnica </asp:ListItem>
                        <asp:ListItem Value="2"> Reação Adversa  - preencher Formulário de notificação se evento adverso  </asp:ListItem>
                    </asp:RadioButtonList>
                </td>               
            </tr>
        </table>

        <table border="1" style="width: 100%;">
            <tr>
                <td class="auto-style11">
                    <asp:Label ID="Label5" runat="server" Text="Setor onde ocorreu:" ForeColor="Black"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="ds_ocorrencia" runat="server" />
                </td>

                <td class="auto-style13">
                    <asp:Label ID="Label6" runat="server" Text="Data:" ForeColor="Black"></asp:Label>
                    <asp:TextBox ID="Dt_Desvio" Class="datepicker" runat="server" Width="65px"
                        Enabled="false"></asp:TextBox>
                </td>

                <td class="auto-style8">
                    <asp:Label ID="Label7" runat="server" Text="Reincidente:" ForeColor="Black"></asp:Label></td>                
                <td style="color: black; text-align: left; top: 2px; left: 257px; width:110px;">
                    <asp:RadioButtonList ID="Rd_Reincidente" runat="server" Enabled="false"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1">Sim </asp:ListItem>
                        <asp:ListItem Value="2">Não </asp:ListItem>
                    </asp:RadioButtonList>
                </td>  


            </tr>
        </table>

         <%----%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;text-align:center">
                        <asp:Literal ID="Literal_Paciente" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>
        
        <table border="1" style="width: 100%">
            <tr>               
                <td  style="color: black;width: 15%">Nº do prontuário:</td>   
                <asp:Label ID="nr_prontuario" runat="server" Width="30%" />                
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                 <td  style="color: black;width: 50%">Nome completo do Paciente:</td>
                <td style="color: black; width: 50%">Nome completo do Notificante: </td>             
            </tr>
        </table>

        <table border="0" style="width: 100%">
            <tr>
                <td style="color: black;width: 50%">
                    <asp:TextBox ID="TextBox27" runat="server" Width="98%"
                        Enabled="false"></asp:TextBox>                
                </td>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="TextBox2" runat="server" Width="98%"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td style="color: black; text-align: left;width:10%">
                    <asp:Label ID="Label8" runat="server" Text="Classificação:" ForeColor="Black"></asp:Label></td>                
                <td style="color: black; text-align: left; top: 2px; left: 257px; width:90%;">
                    <asp:RadioButtonList ID="Rd_Classificacao" runat="server" Enabled="false" Width="100%"
                        RepeatDirection="Horizontal"
                        RepeatColumns="3">
                        <asp:ListItem Value="1">Medicamento</asp:ListItem>
                        <asp:ListItem Value="2">Produto para Saúde</asp:ListItem>
                        <asp:ListItem Value="3">Saneante</asp:ListItem>
                        <asp:ListItem Value="4">Cosmético</asp:ListItem>
                        <asp:ListItem Value="5">Equipamento médicos hospitalares</asp:ListItem>
                        <asp:ListItem Value="6">Material</asp:ListItem>
                    </asp:RadioButtonList>
                </td>                                                
            </tr>
        </table>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="50%" align="center" style="padding: INHERIT; background-color: #D5969F;color: black;">
                        <asp:Literal ID="Literal_Mat" runat="server"></asp:Literal>
                    </td>
                    <td width="50%" align="center" style="padding: INHERIT; background-color: #D5969F;color: black;">
                        <asp:Literal ID="Literal_Equip" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table border="1" style="width: 100%">
            <tr>
                <td style="width:  10%">
                    <asp:Label ID="Label9" runat="server" Text="Nome:" ForeColor="Black" 
                        Style="color: black; text-align: left;"></asp:Label>
                </td>
                <td style="width:  40%">
                    <asp:TextBox ID="Tx_Material_Nome" runat="server" Width="100%"
                        Enabled="false"></asp:TextBox>
                </td>
                <td style="width:  10%">
                    <asp:Label ID="Label10" runat="server" Text="Nome:" ForeColor="Black"></asp:Label>
                </td>
                <td style="width:  40%">
                    <asp:TextBox ID="Tx_Equipamento_Nome" runat="server" Width="99.99%"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="width:  10%">
                    <asp:Label ID="Label11" runat="server" Text="Marca:" ForeColor="Black" Style="color: black; text-align: left;"></asp:Label>
                </td>
                <td style="width:  40%">
                    <asp:TextBox ID="Tx_Material_Marca" runat="server" Width="100%"
                        Enabled="false"></asp:TextBox>
                </td>
                <td style="width:  10%">
                    <asp:Label ID="Label12" runat="server" Text="Marca:" ForeColor="Black"></asp:Label>
                </td>
                <td style="width:  40%">
                    <asp:TextBox ID="Tx_Equipamento_Marca" runat="server" Width="99.99%"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
            </table>

        <table border="1" style="width: 100%">
            <tr>
                <td style="width:  25%">
                    <asp:Label ID="Label13" runat="server" Text="Lote nº:" ForeColor="Black" 
                        Style="color: black; text-align: left;"></asp:Label>
                </td>
                <td style="width:  25%" >
                    <asp:TextBox ID="Tx_Material_Lote" runat="server" Width="109px"
                        Enabled="false"></asp:TextBox>
                </td>
                <td style="width:  25%">
                    <asp:Label ID="Label14" runat="server" Text="Modelo:" ForeColor="Black"></asp:Label>
                </td>
                <td style="width:  25%">
                    <asp:TextBox ID="Tx_Equipamento_Modelo" runat="server" Width="100%"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td style="width:  25%">
                    <asp:Label ID="Label15" runat="server" Text="Data de fabricação:" ForeColor="Black" 
                        Style="color: black; text-align: left;"></asp:Label>
                </td>
                <td style="width:  25%" >
                    <asp:TextBox ID="Dt_Material_fabricação" Class="datepicker" runat="server" Width="65px"
                        Enabled="false"></asp:TextBox>
                </td>
                <td style="width:  25%">
                    <asp:Label ID="Label16" runat="server" Text="Nº de Série" ForeColor="Black"></asp:Label>
                </td>
                <td style="width:  25%">
                    <asp:TextBox ID="Tx_Equipamento_Serie" runat="server" Width="109px"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
            <tr>
                <td  style="width: 25%" colspan="1">
                    <asp:Label ID="Label17" runat="server" Text="Data de Validade:" ForeColor="Black" 
                        Style="color: black; text-align: left;"></asp:Label>
                </td>
                <td style="width:  25%" colspan="1">
                    <asp:TextBox ID="Dt_Material_Validade" Class="datepicker" runat="server" Width="65px"
                        Enabled="false" OnTextChanged="Dt_Material_Validade_TextChanged"></asp:TextBox>
                </td>
                <td  style="width:  25%" colspan="1">
                    <asp:Label ID="Label18" runat="server" Text="Nº da etiqueta (TAG):" ForeColor="Black"></asp:Label>
                </td>
                <td style="width:  25%" colspan="1">
                    <asp:TextBox ID="Tx_Equipamento_Tag" runat="server" Width="109px"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="1" style="width: 100%">
                <tr>
                    <td colspan="2" style="width: 50%;text-align:right">
                        <asp:Label ID="Label1" runat="server" Text="Falha apresentada :" ForeColor="Black"></asp:Label>
                    </td>
                    <td colspan="2" style="width: 50%;color: black; text-align: left; top: 2px;">
                        <asp:RadioButtonList ID="Rd_Falha" runat="server" Enabled="false" 
                            RepeatDirection="Horizontal" Width="308px">
                            <asp:ListItem Value="1"> no equipamento </asp:ListItem>
                            <asp:ListItem Value="1"> no acessório </asp:ListItem>
                        </asp:RadioButtonList>

                    </td>



                   <%-- <td class="auto-style15">
                    <asp:Label ID="Label19" runat="server" Text="Falha apresentada :" ForeColor="Black"></asp:Label></td>                

                <td style="color: black; text-align: left; top: 2px; left: 297px; width:200px;">
                    <asp:RadioButtonList ID="Rd_Falha" runat="server" Enabled="false"
                        RepeatDirection="Horizontal" Width="308px">
                        <asp:ListItem Value="1"> no equipamento </asp:ListItem>
                        <asp:ListItem Value="1"> no acessório </asp:ListItem>
                    </asp:RadioButtonList>
                </td>--%>

                </tr>
           </table>
      


        <%-- Medicamento --%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;text-align:center">
                        <asp:Literal ID="Literal_Med" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="color: black; " class="auto-style16">Nome:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Nome" runat="server" Width="99%"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td style="color: black; " class="auto-style16">Dose e Forma Farmacêutica:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Dose" runat="server" style="width:99%"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td style="color: black; " class="auto-style16">Via de administração:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Via" runat="server" style="width:99%"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td style="color: black; " class="auto-style16">Fabricante:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Fabricante" runat="server" style="width:99%"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td style="color: black; " class="auto-style16">Lote do medicamento:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_Lote" runat="server" style="width:99%"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td style="color: black; " class="auto-style16">Data da Validade:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Dt_Medicamento_Validade" Class="datepicker" runat="server" style="width:90px"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td style="color: black; " class="auto-style16">Número da prescrição:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="Tx_Medicamento_prescricao" runat="server" style="width:99%"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>

            </table>
        </div>

        <%--2-Descrição detalhada:--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;text-align:center">
                        <asp:Literal ID="Literal_Desc" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Descricao" runat="server"
                            TextMode="multiline" Rows="5" CssClass="textarea"
                            Width="99%"                             
                            Enabled="false"
                            onpaste="return false;"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <%--Uso exclusivo da Comissão de Padronização --%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="left" style="padding: INHERIT; background-color: #D5969F;color: black;text-align:center">
                        <asp:Literal ID="Literal_Comissao" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

        <table border="0" style="width: 100%;">
                <tr>
                    <td style="Width: 20%">
                        <asp:Label ID="Label20" runat="server" Text="Data do Recebimento da Notificação:" ForeColor="Black"></asp:Label>
                        <asp:TextBox ID="Dt_Recebimento" Class="datepicker" runat="server" Width="90px"
                            Enabled="false"></asp:TextBox>
                    </td>                    
                </tr>
            </table>

        <%--Conduta Imediata--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" style="padding: INHERIT; background-color: #FFFFFF;color: black; text-align:center">
                        <asp:Literal ID="Literal_Conduta" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>

         <table border="0" style="width: 100%;">
                <tr>
                    <td class="auto-style9">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Analise" runat="server" Enabled="false" Text="&nbsp; Análise interna:&nbsp;" />
                        </span>                    
                        <asp:TextBox ID="Dt_Analise" Class="datepicker" runat="server" Width="90px"
                            Enabled="false"></asp:TextBox>
                    </td>   
                                 
                </tr>
             <tr>

                 <td>
                     <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_distribuidor" runat="server" Enabled="false" Text="&nbsp; Notificado ao Fornecedor/distribuidor" />
                        </span> 

                 </td>
                 <td style="color: black; width: 50%">Nome completo do responsável: </td>   
             </tr>
            </table>
       

        <table border="0" style="width: 100%">
            <tr>
                <td style="color: black; width: 50%">
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;Em:&nbsp;
                    </span>
                    <span>
                        <asp:TextBox ID="Dt_distribuidor" Class="datepicker" runat="server" Width="90px"
                            Enabled="false"></asp:TextBox>
                    </span>
                </td>
                <td style="color: black; width: 50%">
                    <asp:TextBox ID="Tx_distribuidor_nome" runat="server" Width="98%"
                        Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>

        <table border="0" style="width: 100%;">
            <tr>
                <td class="auto-style9">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Anvisa" runat="server" Enabled="false" Text="&nbsp;  Notificado à ANVISA:&nbsp;" />
                    </span>
                    <asp:TextBox ID="Dt_Anvisa"  Class="datepicker" runat="server" Width="90px"
                        Enabled="false"></asp:TextBox>
                </td>

            </tr>
        </table>

         <table border="0" style="width: 100%;">
        <tr>
                    <td class="auto-style9" colspan=" 3">
                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Recolhimento" runat="server" 
                                Enabled="false"
                                Text="&nbsp; Recolhimento do material/equipamento: " /></span>
                        <%--<span class="Largura1"></span>--%>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Rec_Perinatal" runat="server" 
                                Enabled="false"
                                Text="&nbsp;Perinatal " /></span>
                      <%--  <span class="Largura1"></span>--%>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Rec_Fornecedor" runat="server" 
                                Enabled="false"
                                Text="&nbsp; pelo Fornecedor " /></span>
                       <%-- <span class="Largura1"></span>--%>

                        <span class="Resp_Check" style="color: black">
                            <asp:CheckBox ID="Ch_Rec_Anvisa" runat="server" 
                                Enabled="false"
                                Text="&nbsp;Pela Anvisa " /></span>
                        <%--<span class="Largura1"></span>--%>

                        <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;&nbsp;Quantidade:&nbsp;
                        </span>                        
                        <span>
                            <asp:TextBox ID="Tx_Quantidade" runat="server" MaxLength="10" Width="4%"
                                Enabled="false"></asp:TextBox>
                        </span>
                        </td>
                </tr>
             </table>


        <table border="0" style="width: 100%;">
            <tr>
                <td class="auto-style9" colspan=" 3">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Analise_Lab" runat="server" Enabled="false"
                            Text="&nbsp;  Envio para Análise Laboratorial, se produto&nbsp;&nbsp;&nbsp;" />
                    </span>
                    <span>
                        <asp:TextBox ID="Tx_Analise_Lab" runat="server" Width="300px"
                            Enabled="false"></asp:TextBox>
                    </span>
                    <span class="auto-style1" style="width: 183px; text-align: right">&nbsp;(nome do Laboratório)
                    </span>
                </td>
            </tr>
        </table>

        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td style="color: black;" class="auto-style17" >Desfecho:</td>
                   
                        <td class="auto-style1" colspan="2">
                        <asp:TextBox ID="Tx_Desfecho" runat="server"
                            TextMode="multiline" Rows="2" CssClass="textarea"
                            Width="99%"       
                            Enabled="false"                      
                            onpaste="return false;"></asp:TextBox>
                    </td>
                    
                </tr>
            </table>
        </div>
        </br>
        <%--Botões--%>
            <%--<table>
                <tr>
                    <td>
                        <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Cadastrar" onclick="bt_gravar_Click"
                            onclientclick="return ValidaForm();" xmlns:asp="#unknown" Visible="False" />
                    </td>
                    <td>
                        <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" Visible="False"/>
                    </td>
                </tr>
            </table>--%>

        <table>
            <tr>
                <td>
                    <asp:button id="bt_enviar" cssclass="Botao" runat="server" text="Cadastrar" onclick="bt_gravar_Click"
                        onclientclick="return ValidaForm();" xmlns:asp="#unknown" Visible="False" />
                </td>
                <td>
                    <asp:Button ID="bt_voltar" CssClass="Botao" runat="server" Text="Voltar" OnClick="bt_voltar_Click" Visible="False" />
                </td>
            </tr>
        </table>




    </form>
</body>
</html>