<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Rel_Ishikawa.aspx.cs" Inherits="QL_Notificacao.Ql_Rel_Ishikawa" 
   %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="reportTable">
        <button class="btPrint" onclick="window.print();">Imprimir relatório</button>
        <asp:Literal ID="lt_relatorio" runat="server"></asp:Literal>
    </div>
</asp:Content>--%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <%--<link href="Css/Estilos.css" rel="stylesheet" type="text/css" />--%>
        <script>
        function Imprimir(idobj) {
            document.getElementById(idobj).style.display = 'none';
            window.print();
            document.getElementById(idobj).style.display = 'block';
        }
    </script>
    <style>
        /*.total {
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
        }*/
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

        .tabela ul {        
            margin: 0;
            padding-left: 20px;
        }

        .cabecalho {            
            font-weight: bolder;
            text-transform:uppercase;
        }

        .fundocinza {
            background-color: #D5969F;
            /*background-color:#A74660;*/    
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