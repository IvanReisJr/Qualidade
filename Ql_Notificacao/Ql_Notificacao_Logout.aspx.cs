using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["Usuario"] = null;            
            Response.Redirect("http://intranet/nova/index.asp");
        }
    }
}