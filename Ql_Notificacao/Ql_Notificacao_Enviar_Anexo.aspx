<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ql_Notificacao_Enviar_Anexo.aspx.cs" Inherits="QL_Notificacao.Ql_Notificacao_Enviar_Anexo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title> 
    <link href="Css/Estilos.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="javascript/jquery-ui.css" />
    <script src="javascript/jquery-1.12.4.js"></script>
    <script src="javascript/jquery-ui.js"></script>
    <%--caixa de diágolo--%>
    <script src="javascript/jquery.min.js"></script>
    <script src="javascript/zebra_dialog.js"></script>
    <link rel="stylesheet" href="Css/classic/zebra_dialog.css" type="text/css"/>


    <script>
        $(function () {
            function messageToFillUloadFileName(value) {
                if (value != '') {
                    var FileUpload1Name = jQuery('#FileUpload1').val();
                    return messageToInformUloadFile(FileUpload1Name);
                } else {
                    jQuery('.labelMessage').text('Favor informar o tipo de arquivo.');
                    return false;
                }
            }

            function messageToInformUloadFile(value) {
                console.log('messageToInformUloadFile value:' + value);
                if (value != '') {
                    jQuery('.labelMessage').text('');
                    return true;
                } else {
                    jQuery('.labelMessage').text('Favor informar o caminho do arquivo.');
                    return false;
                }
            }
            jQuery('#uploadFileName').change(function () {
                var value = jQuery(this).val();
                messageToFillUloadFileName(value)
            });
            SubmitClick = function () {
                var uploadFileName = jQuery('#uploadFileName').val();
                ShowProgress();
                return messageToFillUloadFileName(uploadFileName);
            }
        });

        function fileRemove(url, id, label, tiponotif) {
            if (confirm('Deseja remover o arquivo ' + label + '?')) {
                $.get("Ql_Notificacao_Remover_Arquivo.aspx", { filePath: url , notif: tiponotif })
                    .done(function (data) {
                        jQuery('#' + id).remove();
                        alert(data);
                    });
            }
        }

        //function fileRemove(url, id, label) {
        //    if (confirm('Deseja remover o arquivo ' + label + '?')) {
        //        $.get("Ql_Notificacao_Remover_Arquivo.aspx", { filePath: url })
        //            .done(function (data) {
        //                jQuery('#' + id).remove();
        //                alert(data);
        //            });
        //    }
        //}

        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });                
            }, 200);
        }
    </script>
   

    <style type="text/css">
        .tdMenu {
            height: 30px;
            background-color: #D5969F;
            white-space: nowrap;
            padding: 3px 3px 3px 3px;
            font-size: 20px;
        }

        .auto-style1 {
            height: 6px;
            width: auto;
        }

        .checkB label {
            position: relative;
            top: -2px;
        }

        .auto-style2 {
            background-color: #D5969F;
            white-space: nowrap;
            padding: 3px 3px 3px 3px;
            font-size: 15px;
        }

        .auto-style3 {
            width: 155px;
        }

        .auto-style4 {
            height: 6px;
            width: 324px;
        }

        .auto-style5 {
            height: 6px;
            width: 280px;
        }

        #uploadMod .container {
            width:100%;
            margin-top:9px;
            padding-top: 5px;
            padding-left:9px;
            padding-bottom:27px;
            position:relative;
        }
        #uploadMod .container .left {
            float:left;
            width: 50%;
        }
        #uploadMod .container .right {
            float:left;
            width:49%;
            border-left:solid 1px #040119;
            min-height:162px;
        }
        #uploadMod .container .right h1 {
            margin-left: 18px;
        }
        #uploadMod h1 {
            font-size: 14px;
            font-weight:bold;
            color: black
        }
        #uploadMod .container .labelMessage {
            color: red;
            font-size: 12px;
        }
        
        .auto-style12 {
            height: 6px;
            width: 190px;
        }
        .removeFile {
            font-size: 11px;
            color: #e00 !important;
        }

        .divPhoto {position:absolute; top:90px; left:522px;}

        .divPhoto img {
            height: 180px;
            border: solid 1px #ddd;
            -webkit-border-radius: 90px;
            -moz-border-radius: 90px;
            border-radius: 90px;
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
            background-color: White;
            z-index: 999;
        }

        #uploadMod .container .filesList {overflow: auto; height: 136px;}
        #uploadMod .container .filesList a {color: #504788}
        #uploadMod .container .filesList a:hover {color: #78719f}
    </style>
</head>
<body>
    <form id="form1" runat="server">
       <table id="Table3" runat="server" height="100px" width="100%">
             <tr>
                <td colspan="3" align="center" class="tdMenu">Enviar arquivo (Somente jpg, pdf ou txt)</td>
            </tr>
           </table>
         <div>
            <div id="uploadMod" >           
            <div class="container" style="border: 5px;">
                <div class="left" style="border-bottom: solid 1px black;/* border-right: solid 1px black; */border-top: solid 1px black;border-left: solid 1px black;height: 172px;">
                    <asp:DropDownList ID="uploadFileName" runat="server"></asp:DropDownList>
                    <div id="Titulo">
                        <h1 id="testetitulo" runat="server"></h1>
                        <br /> <br /> <br />
                    </div>
                    <div>
                        <asp:Label runat="server" ID="lblArquivo"  
                            Text="Informe o caminho do arquivo:" ForeColor="Black"></asp:Label>                        
                        <asp:FileUpload ID="FileUpload1" Style="margin-left: 30px;" ForeColor="Black" runat="server" />
                        <br /> <br /> <br /><br /> <br /> <br />
                        <asp:Button ID="button1" CssClass="buttonSend" runat="server" Text="Enviar arquivo" 
                            OnClick="button1_Click" OnClientClick="return SubmitClick();"
                        /><td>&nbsp;&nbsp;</td>
                        <asp:Button ID="Button2" CssClass="buttonSend" runat="server" Text="Finalizar"
                            OnClick="bt_voltar_Click" style="width: 119px" />
                        <td>&nbsp;&nbsp;</td>
                        <asp:Label Text="" CssClass="labelMessage" ID="Statuslbl" runat="server" />
                        
                    </div>
                </div>
                <div class="right" style="border-bottom: solid 1px black; border-right: solid 1px black; border-top: solid 1px black;">
                    <h1>Arquivos anexados</h1>
                    <div id="anexos" runat="server" style="color: black;">
                    </div>
                    <div id="divPhoto_" class="divPhoto_" runat="server"></div>
                    <div id="filesList" class="filesList" runat="server"></div>
                </div>

                <div class="loading" align="center" forecolor="Black">
                    <br />
                    <img src="images/enviando.gif" alt="" />
                    <%--<img src="images/carregando.gif" alt="" />--%>
                </div>

            </div>
        </div>
        </div>
    </form>
</body>
</html>
