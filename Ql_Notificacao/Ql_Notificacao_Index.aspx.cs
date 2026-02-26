using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ql_Notificacao
{
    public partial class Ql_Notificacao_Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["Usuario"] = null;
            string ie_tipo_chamada_p = Convert.ToString(Request.QueryString["ie_tipo_chamada"]);
            string cd_estabelecimento_p = Convert.ToString(Request.QueryString["cd_estabelecimento"]);

            //string ie_tipo_chamada_p = "0";

            //http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=1&cd_estabelecimento=11 
            //http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=1&cd_estabelecimento=12 
            //http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=0 
            //http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=3 

            
            if (cd_estabelecimento_p != null)
            {
                if (cd_estabelecimento_p == "12")
                {
                    Session["cd_estabelecimento"] = 12;
                    Session["ds_estabelecimento"] = " - Perinatal Barra";
                }
                else
                {
                    Session["cd_estabelecimento"] = 11;
                    Session["ds_estabelecimento"] = " - Perinatal Laranjeiras";
                }
            }
            else
            {
                Session["cd_estabelecimento"] = "11";
                Session["ds_estabelecimento"] = "Perinatal LARANJEIRAS";
                //Session["cd_estabelecimento"] = "12";
                //Session["ds_estabelecimento"] = "Perinatal BARRA";
            }


            if (ie_tipo_chamada_p != null)
            {

                if (ie_tipo_chamada_p == "0")
                {
                    Session["ie_tipo_chamada"] = 0;
                    Session["ie_tipo_chamada"] = "Notificação de Incidentes";
                    Response.Redirect("Ql_Notificacao_Notificacao.aspx");
                }
                if (ie_tipo_chamada_p == "1")
                {
                    Session["ie_tipo_chamada"] = 1;
                    Session["ie_tipo_chamada"] = "Gestão da Qualidade";
                    Response.Redirect("Ql_Notificacao_Login.aspx");
                }
                if (ie_tipo_chamada_p == "3")
                {
                    Session["ie_tipo_chamada"] = 3;
                    Session["ie_tipo_chamada"] = "Desvio de Qualidade e Reação Adversa";
                    Response.Redirect("Ql_Notificacao_Desvio_Qualidade.aspx"); // Naranjo
                }
            }
            else
            {
                Session["ie_tipo_chamada"] = "1";
                Session["ie_tipo_chamada"] = "Gestão da Qualidade";
            }

           Response.Redirect("Ql_Notificacao_Login.aspx");
            
            //Response.Redirect("Ql_Notificacao_Notificacao.aspx");
            //Response.Redirect("Ql_Notificacao_Desvio_Qualidade.aspx");
            //Response.Redirect("Ql_Notificacao_DQ_Conduta_Naranjo.aspx");

            //this.Literal_Titulo.Text = "Formulário para Notificação de Incidentes / Eventos";
            //this.LiteralMenu.Text = "Bem vindo! &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp";
            //this.LiteralData.Text = DateTime.Today.ToShortDateString();
        }
    }

}