<%@ Page Language="C#" AutoEventWireup="true" 
    CodeBehind="Ql_Notificacao_Relatorio.aspx.cs" 
    Inherits="QL_Notificacao.Ql_Notificacao_Relatorio"  
%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style>
        .total {
            font: normal 13px tahoma;
            padding: 3px 3px 3px 3px;
        }
        .totalright {
            font: normal 13px tahoma;
            padding: 3px 3px 3px 3px;
            text-align: right;
        }
        .titulo {
            font: normal 14px tahoma;
            margin-top: 9px;
            padding: 9px, 9px 9px 9px;
        }
        .cabecalho {
            font: normal 13px tahoma;
            margin-top: 9px;
            padding: 9px, 9px 9px 9px;
        }
        .cabecalhoright {
            font: normal 13px tahoma;
            margin-top: 9px;
            padding: 9px, 9px 9px 9px;
            text-align: right;
        }
        .tabela  {
        
            width: 600px;
        }
        .fundocinza {
            
            border-bottom: 2px solid black;
        }
        .rodape {
            font: normal 12px tahoma;
            margin-top: 9px;
            padding: 9px, 9px 9px 9px;
        }
        .detalhe {
            font: normal 9px tahoma;
            padding: 3px 3px 3px 3px;
           
        }
        .detalhe2 {
            font: normal 9px tahoma;
            padding: 3px 3px 3px 3px;
        }
        .detalheright {
            font: normal 11px tahoma;
            padding: 3px 3px 3px 3px;
            text-align: right;
        }
        @media print {
            .nao_imprime {
                display: none;
            }
        }
    </style>

    <script>

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <button class="btPrint nao_imprime" onclick="window.print();">Imprimir relatório</button>
            <asp:Literal ID="li_relatorio" runat="server"></asp:Literal>
        </div>
    </form>
</body>
</html>






<%--<%@ Page Language="C#" AutoEventWireup="true" 
    CodeBehind="Ql_Notificacao_Relatorio.aspx.cs" 
    Inherits="QL_Notificacao.Ql_Notificacao_Relatorio"  
%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="reportTable">
        <button class="btPrint" onclick="window.print();">Imprimir relatório</button>
        <asp:Literal ID="lt_relatorio" runat="server"></asp:Literal>
    </div>
</asp:Content>--%>


