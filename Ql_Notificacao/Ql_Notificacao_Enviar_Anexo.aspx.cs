using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Enviar_Anexo : System.Web.UI.Page
    {
        String fullPath;
        const string MapPathPeri = "//2k12r2-fs01/GrupoPerinatal/DOCS/TASY/Qualidade_Notificacao";


        public List<FileObject> attachments = new List<FileObject>();
        private int IdNotificacao_p;
        private string Tiponotif;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Vindo de Desvio de Qualidade
            this.Tiponotif = Convert.ToString(Request.QueryString["TipoNotif"]);

            if (Tiponotif == "DQ")
            {
                //fullPath = @"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\Notificacoes_Desvio_Docs";                
                //fullPath = "@" + MapPathPeri + " /Notificacoes_Desvio_Docs";
                fullPath = @"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Desvio_Docs";
            }
            else
            {
                //fullPath = Server.MapPath("/Notificacoes_Docs/");
                //fullPath = @"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\Notificacoes_Docs";
                fullPath = @"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Docs";
            }


            this.IdNotificacao_p = Convert.ToInt32(Request.QueryString["ID_NOTIFICACAO"]);
            GetFilesList();

            if (IsPostBack)
            {
                Session["IdNotificacao_p"] = this.IdNotificacao_p;                
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "alert", " $.Zebra_Dialog('Direcionando para tela de inclusão de anexo. Caso não tenha o que anexar, clicar em finalizar. Obrigado');", true);

                PopulaSelectArquivos();
            }
        }

        private void PopulaSelectArquivos()
        {
            SortedDictionary<string, string> FilesType = new SortedDictionary<string, string>();
            FilesType.Add("", "Selecione o tipo de arquivo");
            FilesType.Add("Foto", "Foto");
            FilesType.Add("Texto", "Texto");
            FilesType.Add("PDF", "PDF");
            uploadFileName.DataSource = FilesType;
            uploadFileName.DataValueField = "Key";
            uploadFileName.DataTextField = "Value";
            uploadFileName.DataBind();
        }

        private bool UploadArquivo()
        {
            if (FileUpload1.HasFile)
            {
                string fileExt = System.IO.Path.GetExtension(FileUpload1.FileName);

                if(Constant.IsAttachmentExtensionAllowed(fileExt))
                {
                    if ((uploadFileName.SelectedValue == "Texto" && fileExt != ".txt") ||
                        (uploadFileName.SelectedValue == "PDF" && fileExt != ".pdf") ||
                        (uploadFileName.SelectedValue == "Foto" && !(fileExt == ".jpeg" || fileExt == ".jpg" 
                        || fileExt == ".JPEG" || fileExt == ".JPG")))
                    {

                        Statuslbl.Text = "Extensão não bate";
                        return false;
                    }
                    FolderCreate(IdNotificacao_p); // Cria um folder, dentro da pasta download, com o número do ID .
                    String newName = @"" + FileUpload1.FileName.ToString();       // pega o nome do dropdonwlist     
                    newName = newName.Split('.')[0];
                    //FileUpload1.SaveAs(@"" + Server.MapPath("/download/" + Session["IdMedico_p"] + "/") + newName + fileExt);
                    //fullPath = @"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Docs";
                    //FileUpload1.SaveAs(@"" + Server.MapPath("/Notificacoes_Docs/" + IdNotificacao_p + "/") + newName + fileExt);


                    if (Tiponotif == "DQ")
                    {
                        FileUpload1.SaveAs(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Desvio_Docs\" + IdNotificacao_p + "/" + newName + fileExt);
                        //FileUpload1.SaveAs(@"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\\Notificacoes_Desvio_Docs\" + IdNotificacao_p + "/" + newName + fileExt);                        
                    }
                    else{
                        FileUpload1.SaveAs(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\Notificacoes_Docs\" + IdNotificacao_p + "/" + newName + fileExt);
                        //FileUpload1.SaveAs(@"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\\Notificacoes_Docs\" + IdNotificacao_p + "/" + newName + fileExt);
                    }

                    uploadFileName.SelectedValue = "";
                    GetFilesList();
                    return true;
                }
                else
                {
                    Statuslbl.Text = "Somente arquivos do tipo .jpeg, .jpg, .txt ou .pdf";
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private void GetFilesList()
        {
            try
            {
                string[] filePaths = System.IO.Directory.GetFiles(fullPath + "/" +  IdNotificacao_p);
                string listAux = "<ul>";

                for (int i = 0; i < filePaths.LongCount(); i++)
                {
                    string[] words = filePaths[i].Split('\\');

                    if (Tiponotif == "DQ")
                    {
                        string[] folder = filePaths[i].ToString().Split(new string[] { "Notificacoes_Desvio_Docs" }, StringSplitOptions.None);
                        string url = "http://intranet/nova/intranet/Qualidade_Notificacao/Notificacoes_Desvio_Docs/" + folder[1];
                        listAux += "<li id='file" + i + "' style='color:black'><a href='" + url + "' target='_blank'>" + words[words.Length - 1] + "</a> - <a href='#' class='removeFile' onclick='fileRemove(\"" + folder[1].Replace("\\", "/").Substring(1) + "\", \"file" + i + "\", \"" + words[words.Length - 1] + "\", \"" + "DQ"  + "\")'>remover</a></li>";
                    }
                    else
                    {
                        string[] folder = filePaths[i].ToString().Split(new string[] { "Notificacoes_Docs" }, StringSplitOptions.None);
                        string url = "http://intranet/nova/intranet/Qualidade_Notificacao/Notificacoes_Docs/" + folder[1];
                        listAux += "<li id='file" + i + "' style='color:black'><a href='" + url + "' target='_blank'>" + words[words.Length - 1] + "</a> - <a href='#' class='removeFile' onclick='fileRemove(\"" + folder[1].Replace("\\", "/").Substring(1) + "\", \"file" + i + "\", \"" + words[words.Length - 1] + "\")'>remover</a></li>";
                    }
                    
                    //string beforeFolder = "";
                    string mainUrl = HttpContext.Current.Request.Url.Host;                    
                    //string url = beforeFolder + "Notificacoes_Docs" + folder[1];
                    //string url = "http://intranet/nova/intranet/Qualidade_Notificacao/Notificacoes_Docs/" + folder[1];

                    //listAux += "<li id='file" + i + "' style='color:black'><a href='" + url + "' target='_blank'>" + words[words.Length - 1] + "</a> - <a href='#' class='removeFile' onclick='fileRemove(\"" + folder[1].Replace("\\", "/").Substring(1) + "\", \"file" + i + "\", \"" + words[words.Length - 1] + "\")'>remover</a></li>";
                }
                filesList.InnerHtml = listAux.ToString() + "</ul>";
            }
            catch (Exception)
            {
                filesList.InnerHtml = "<span class='message'>Não existem arquivos a serem baixados.</span>";
            }
        }

       

        private void FolderCreate(object idNotificacao)
        {

            if (Tiponotif == "DQ")
            {
                string subPath = "/Notificacoes_Desvio_Docs/" + idNotificacao;
                bool exists = System.IO.Directory.Exists(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);
                //bool exists = System.IO.Directory.Exists(@"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\" + subPath);
                try
                {
                    if (!exists)
                    {
                        System.IO.Directory.CreateDirectory(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);
                        //System.IO.Directory.CreateDirectory(@"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\" + subPath);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                string subPath = "/Notificacoes_Docs/" + idNotificacao;
                bool exists = System.IO.Directory.Exists(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);
                //bool exists = System.IO.Directory.Exists(@"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\" + subPath);
                try
                {
                    if (!exists)
                    {
                        System.IO.Directory.CreateDirectory(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);
                        //System.IO.Directory.CreateDirectory(@"\\10.20.0.144\docs$\TASY\Qualidade_Notificacao\" + subPath);
                    }
                }
                catch (Exception)
                {
                    throw;
                }

            }

            //string subPath = "/Notificacoes_Docs/" + idNotificacao;
            //bool exists = System.IO.Directory.Exists(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);

            //try
            //{
            //    if (!exists)
            //    {
            //        System.IO.Directory.CreateDirectory(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);
            //    }
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
        }

        protected void button1_Click(object sender, EventArgs e)
        {
            UploadArquivo();
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("http://intranet.laranjeiras.com.br/nova/qualidade/qualidade_menu.asp");
        }

    }
}