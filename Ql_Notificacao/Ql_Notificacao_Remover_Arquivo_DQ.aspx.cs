using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Remover_Arquivo_DQ : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string filePath = Request.QueryString["filePath"];

            //String fullPath = @"Z:\Notificacoes_Desvio_Docs\";
            String fullPath = @"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Desvio_Docs\";

            string[] filePaths = System.IO.Directory.GetFiles(fullPath + Session["IdNotifAnexo_p"]);
            string fileName = fullPath + filePath;

            if ((System.IO.File.Exists(fileName)))
            {
                System.IO.File.Delete(fileName);
                Response.Write("Arquivo removido com sucesso!");
            }
            else { Response.Write("Arquivo " + fileName + " não encontrado"); }

        }
    }
}