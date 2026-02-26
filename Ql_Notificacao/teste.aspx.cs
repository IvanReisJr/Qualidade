using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;//Adicionado para utilizar o Sleep

namespace QL_Notificacao
{
    public partial class teste : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //Pausa de 2 segundos somente para simular tempo de
            //requisição da página.
            System.Threading.Thread.Sleep(2000);

            Label1.Text = "UpdatePanel!";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //Pausa de 2 segundos somente para simular tempo de
            //requisição da página.
            System.Threading.Thread.Sleep(2000);

            Label1.Text = "Sem o update panel.";
        }
    }
}