using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Desvio_Anexo : System.Web.UI.Page
    {
        private int uid;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (((Usuario)Session["Usuario"]) != null)
            {

                if (Request.QueryString["id"] != string.Empty)
                {
                    this.uid = Convert.ToInt32(Request.QueryString["id"]);
                }
                else
                {
                    this.uid = -1;
                }
                GetFilesList(uid);
            }
        }
        private void GetFilesList(int uid)
        {
            String fullPath;

            //fullPath = @"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\Notificacoes_Desvio_Docs";

            fullPath = @"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Desvio_Docs";
            
            try
            {
                //string[] filePaths = Directory.GetFiles(fullPath + uid);
                string[] filePaths = System.IO.Directory.GetFiles(fullPath + "/" + uid);

                string listAux = "<ul>";

                for (int i = 0; i < filePaths.LongCount(); i++)
                {

                    string fileExtension = System.IO.Path.GetExtension(System.IO.Path.GetFileName(filePaths[i]));

                    if (Constant.IsAttachmentExtensionAllowed(fileExtension))
                    {
                        string[] words = filePaths[i].Split('\\');
                        string[] folder = filePaths[i].ToString().Split(new string[] { "Notificacoes_Desvio_Docs" }, StringSplitOptions.None);

                        //string url = fullPath + folder[1];

                        string url = "http://intranet/nova/intranet/Qualidade_Notificacao/Notificacoes_Desvio_Docs/" + folder[1];

                        listAux += "<li id='file" + i + "' style='color:black'><a href='" + url + "' target=\'_blank'>"
                            + words[words.Length - 1] + "</a></li>";
                    }
                }
                filesList.InnerHtml = listAux.ToString() + "</ul>";
            }
            catch (Exception)
            {
                filesList.InnerHtml = "<span class='message'>Não existem arquivos a serem visuzualizados.</span>";
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Lista_DQ_Conduta.aspx");
        }

    }
}