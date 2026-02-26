using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Expirado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Lt_Mensagem.Text = "Sessão expirada! Feche esta página e faça novo login na aplicação!!";

            Lt_Mensagem.Text = "<span style='color:black'><strong>Sessão expirada! Feche esta página e faça novo login na aplicação!!</strong></span>";

            this.bt_ok.Attributes.Add("OnClick", "fechatudo()");
        }
    }
}