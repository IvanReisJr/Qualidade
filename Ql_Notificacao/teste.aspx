<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="teste.aspx.cs" Inherits="QL_Notificacao.teste" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="height: 243px">
    
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    
    </div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />
                    
                    <table border="0" style="width: 100%">
            <tr>
                <td class="auto-style9">
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_Analise" runat="server" Text="&nbsp; Análise interna:&nbsp;" />
                    </span>
                    <asp:TextBox ID="Dt_Analise" Class="datepicker" runat="server" Width="90px"></asp:TextBox>
                </td>

            </tr>
            <tr>

                <td>
                    <span class="Resp_Check" style="color: black">
                        <asp:CheckBox ID="Ch_distribuidor" runat="server" Text="&nbsp; Notificado ao Fornecedor/distribuidor" />
                    </span>

                </td>
                <td style="color: black; width: 50%">Nome completo do responsável: </td>
            </tr>
        </table>

                <%--Naranjo--%>
        <div>
            <table border="1" style="width: 100%">
                <tr>
                    <td width="100%" align="center" style="padding: INHERIT; background-color: #D5969F;">
                        <asp:Literal ID="Literal_Naranjo" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>


        <div>
            <table border="1" style="width: 100%">
                <%--Linha 1--%>
                <tr>
                    <td style="width: 401px"></td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_1" runat="server" Width="132px" MaxLength="19"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_2" runat="server" Width="132px" MaxLength="19"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_3" runat="server" Width="132px" MaxLength="19"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_4" runat="server" Width="132px" MaxLength="19"></asp:TextBox>
                    </td>
                    <td style="width: 136px">
                        <asp:TextBox ID="tx_medicamento_5" runat="server" Width="132px" MaxLength="19"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <div>
            <table border="1" style="width: 100%">
                <%--Linha 1--%>
                <tr>
                    <td style="color: black;" class="auto-style16">1.Existem notificações conclusivas sobre esta reação?</td>     
                    <td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_1_1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_1_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>                           
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_1_2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_2_SelectedIndexChanged">                          
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_1_3" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dl_resposta_1_3_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_1_4" runat="server" AutoPostBack="True" OnSelectedIndexChanged ="dl_resposta_1_4_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_1_5" runat="server" AutoPostBack="True" OnSelectedIndexChanged ="dl_resposta_1_5_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 2--%>
                <tr>
                    <td style="color: black; " class="auto-style16">2.A reação apareceu após a administraçãodo farmaco?</td>             
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_2_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_1_SelectedIndexChanged">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_2_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_2_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_2_3" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_3_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_2_4" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_4_SelectedIndexChanged">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_2_5" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_2_5_SelectedIndexChanged">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>                  
                </tr>

                <%--Linha 3--%>
                <tr>
                    <td style="color: black; " class="auto-style16">3.A reação melhorou quando o farmaco foi suspenso?</td>                    
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_3_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_1_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_3_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_2_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_3_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_3_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_3_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_4_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td> 
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_3_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_3_5_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                   
                </tr>

                <%--Linha 4--%>
                <tr>
                    <td style="color: black; " class="auto-style16">4.A reação reapareceu quando da sua re-admninistração ?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_4" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_4_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_1_SelectedIndexChanged">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_4_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_2_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_4_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_3_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_4_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>   
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_4_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_4_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                 
                </tr>

                <%--Linha 5--%>
                <tr>
                    <td style="color: black; " class="auto-style16">5.Existem causas Alternativas (até mesmo outro farmaco)?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_5" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_5_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_1_SelectedIndexChanged">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" /> 
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_5_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_2_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_5_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_3_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_5_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_4_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>   
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_5_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_5_5_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>               
                </tr>

                <%--Linha 6--%>
                <tr>
                    <td style="color: black; " class="auto-style16">6.A reação reaparece com a introduçãode um placebo?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_6" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                    <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_6_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_1_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_6_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_2_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_6_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_3_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_6_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>         
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_6_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_6_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>          
                </tr>


                <%--Linha 7--%>
                <tr>
                    <td style="color: black; " class="auto-style16">7.A concentração plasmática está em nível tóxico?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_7" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_7_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_1_SelectedIndexChanged">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_7_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_2_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_7_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_3_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_7_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>   
                     <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_7_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_7_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                   
                </tr>

                <%--Linha 8--%>
                <tr>
                    <td style="color: black; " class="auto-style16">8.A reação aumentou com dose maior ou reduziu com dose menor?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_8" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_8_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_1_SelectedIndexChanged">
                        <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_8_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_2_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_8_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_3_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_8_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>                   
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_8_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_8_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                </tr>

                <%--Linha 9--%>
                <tr>
                    <td style="color: black; " class="auto-style16">9.O paciente já experimentou semelhante reação anteriormente com medicamentos de mesmo fármaco?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_9" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_9_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_1_SelectedIndexChanged">
                          <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_9_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_2_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_9_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_3_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_9_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_9_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_9_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <%--Linha 10--%>
                <tr>
                    <td style="color: black; " class="auto-style16">10.A reação  foi confirmada por qualquer evidência objetiva?</td>
                    <%--<td class="auto-style25">
                        <asp:DropDownList ID="dl_resposta_10" runat="server"   AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>--%>
                   <td class="auto-style25">
                       <asp:DropDownList ID="dl_resposta_10_1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_1_SelectedIndexChanged">
                         <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_10_2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_2_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td style="width:80px">
                       <asp:DropDownList ID="dl_resposta_10_3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_3_SelectedIndexChanged">
                           <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_10_4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_4_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>  
                    <td class="auto-style26">
                       <asp:DropDownList ID="dl_resposta_10_5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dl_resposta_10_5_SelectedIndexChanged">
                            <asp:ListItem Text="-- Selecione --" Value="0" />
                            <asp:ListItem Text="Sim" Value="1" />
                            <asp:ListItem Text="Não" Value="2" />
                            <asp:ListItem Text="Descohecido" Value="3" />
                        </asp:DropDownList>
                    </td>        
                              
                </tr>
            </table>            
        </div>

            </ContentTemplate>
        </asp:UpdatePanel>
        
        <asp:Button ID="Button2" runat="server" Text="Button" OnClick="Button2_Click" />
    </form>
</body>
</html>
