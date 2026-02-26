using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Mensagem_Retorno_Menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["msg"] != string.Empty)
            {
                Lt_Mensagem.Text = Request.QueryString["msg"];
            }
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
        }
        
    }
}