using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Literal_Titulo.Text = "Gestão da Qualidade " + Session["ds_estabelecimento"];

            if (((Usuario)Session["Usuario"]) != null)
            {
                if (((Usuario)Session["Usuario"]).Nivel_Permissao == 1)
                {

                    this.LiteralOpcoes.Text = "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Incidente_Lista.aspx')\">Gestão da Qualidade</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Lista_QueixaReacao.aspx')\">Desvio de Qualidade</a></div></td></tr>" +                        
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Usuario_Lista.aspx')\">Usuário</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Altera_Senha.aspx?id=-1')\">Alterar Senha</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:LogOut()\">Sair</a></div></td></tr>";
                }

                if (((Usuario)Session["Usuario"]).Nivel_Permissao == 2)
                {

                    this.LiteralOpcoes.Text = "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Incidente_Lista_Usu.aspx')\">Notificação de Incidente</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Lista_DQ_Conduta.aspx')\">Desvio de Qualidade</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Altera_Senha.aspx?id=-1')\">Alterar Senha</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:LogOut()\">Sair</a></div></td></tr>";
                }

                if (((Usuario)Session["Usuario"]).Nivel_Permissao == 3)
                {

                    this.LiteralOpcoes.Text = "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Incidente_Lista.aspx')\">Gestão da Qualidade</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Lista_QueixaReacao.aspx')\">Desvio de Qualidade</a></div></td></tr>" +                                              
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:MudaFrame('Ql_Notificacao_Altera_Senha.aspx?id=-1')\">Alterar Senha</a></div></td></tr>" +
                                              "<tr><td valign=\"top\"><div class=\"menu\"><a href=\"javascript:LogOut()\">Sair</a></div></td></tr>";
                }

                this.LiteralMenu.Text = "Bem vindo <b><u>" + ((Usuario)Session["Usuario"]).Nome + "</u></b> (" + ((Usuario)Session["Usuario"]).Email + ")";
                this.LiteralData.Text = DateTime.Today.ToShortDateString();

                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.ExibeIdentificacaoMenu();", true);
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.MudaFrame('Ql_Notificacao_Login.aspx');", true);

            }
        }
    }
}