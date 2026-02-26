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
    public partial class Ql_Notificacao_Usuario_Lista : System.Web.UI.Page
    {
        private int cd_estabelecimento_p;

        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo como parametro*/
            this.cd_estabelecimento_p = Convert.ToInt32(Session["cd_estabelecimento"]);

            if (((Usuario)Session["Usuario"]) != null)
            {
                /* Para carregar o grid somente na primeira vez que a página for carregada */
                if (!this.IsPostBack)
                {
                    this.Carrega_Grid(string.Empty);
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Menu.aspx')", true);
            }
        }

        private void Carrega_Grid(string Filtro)
        {
            #region DefineGrid

            this.GridViewData.AlternatingRowStyle.BackColor = Color.White;
            this.GridViewData.AlternatingRowStyle.ForeColor = Color.FromArgb(0x28, 0x47, 0x75);
            this.GridViewData.AlternatingRowStyle.Font.Size = 9;
            this.GridViewData.EditRowStyle.BackColor = Color.FromArgb(0x99, 0x99, 0x99);
            this.GridViewData.FooterStyle.BackColor = Color.FromArgb(0x5d, 0x7b, 0x9d);
            this.GridViewData.FooterStyle.Font.Bold = true;
            this.GridViewData.FooterStyle.ForeColor = Color.White;
            this.GridViewData.HeaderStyle.BackColor = Color.FromArgb(167, 70, 96);
            this.GridViewData.HeaderStyle.Font.Bold = true;
            this.GridViewData.HeaderStyle.Font.Size = 11;
            this.GridViewData.HeaderStyle.ForeColor = Color.White;
            this.GridViewData.PagerStyle.BackColor = Color.FromArgb(0x28, 0x47, 0x75);
            this.GridViewData.PagerStyle.ForeColor = Color.White;
            this.GridViewData.PagerStyle.HorizontalAlign = HorizontalAlign.Center;
            this.GridViewData.RowStyle.BackColor = Color.FromArgb(0xf7, 0xf6, 0xf3);
            this.GridViewData.RowStyle.ForeColor = Color.FromArgb(0x33, 0x33, 0x33);
            this.GridViewData.RowStyle.Font.Size = 9;
            this.GridViewData.SelectedRowStyle.BackColor = Color.FromArgb(0xe2, 0xde, 0xd6);
            this.GridViewData.SelectedRowStyle.Font.Bold = true;
            this.GridViewData.SelectedRowStyle.ForeColor = Color.FromArgb(0x33, 0x33, 0x33);
            this.GridViewData.SortedAscendingCellStyle.BackColor = Color.FromArgb(0xe9, 0xe7, 0xe2);
            this.GridViewData.SortedAscendingHeaderStyle.BackColor = Color.FromArgb(0x50, 0x6c, 0x8c);
            this.GridViewData.SortedDescendingCellStyle.BackColor = Color.FromArgb(0xff, 0xfd, 0xf8);
            this.GridViewData.SortedDescendingHeaderStyle.BackColor = Color.FromArgb(0x6f, 0x8d, 0xae);

            #endregion DefineGrid

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                string sql = " SELECT DISTINCT LL.ID_LOGIN, LL.DS_NOME, LL.DS_LOGIN, NG.CD_ESTABELECIMENTO," +
                             " CASE   LL.IE_NIVEL_PERMISSAO " +
                             "        WHEN '1' THEN 'Gestor' " +
                             "        WHEN '2' THEN 'Operacional' " +
                             "        WHEN '3' THEN 'Assistente da Qualidade' END DS_NIVEL_PERMISSAO " +
                             " FROM   PERI_QL_LISTMEDICO_LOGIN LL " +
                             "        ,PERI_NOTIFICACAO_USU_SETOR NG " +
                             " WHERE 1=1  " +
                             " AND LL.ID_LOGIN = NG.FK_ID_LOGIN " +
                             " AND LL.IE_SITUACAO = 'A'" +
                             " AND NG.IE_SITUACAO = 'A'" +
                             " AND NG.CD_ESTABELECIMENTO = " + cd_estabelecimento_p + " ";

                if (Filtro != string.Empty)
                {
                    sql += " AND UPPER(LL.DS_NOME) LIKE '%" + Filtro.ToUpper() + "%' ";
                }

                sql += " ORDER BY LL.DS_NOME, LL.DS_LOGIN";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                this.GridViewData.DataSource = dtdados;
                this.GridViewData.DataBind();

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        protected void bt_pesquisar_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim());
        }

        protected void bt_limpar_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(string.Empty);
            this.tx_pesquisa.Text = string.Empty;
        }

        protected void ButtonDelete_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
                          
                string sql3 = " UPDATE PERI_NOTIFICACAO_GESTORES NG "  + 
                              " SET NG.IE_SITUACAO= 'I' " +
                              " WHERE NG.FK_ID_LOGIN = " + ((ImageButton)sender).CommandArgument +
                              " AND NG.CD_ESTABELECIMENTO = " + cd_estabelecimento_p + " ";
                OleDbCommand comm3 = new OleDbCommand(sql3, conn);
                comm3.ExecuteNonQuery();

                string sql4 = " UPDATE PERI_NOTIFICACAO_USU_SETOR NU " + 
                              " SET NU.IE_SITUACAO= 'I' " +
                              " WHERE NU.FK_ID_LOGIN = " + ((ImageButton)sender).CommandArgument +
                              " AND NU.CD_ESTABELECIMENTO = " + cd_estabelecimento_p + " ";
                OleDbCommand comm4 = new OleDbCommand(sql4, conn);
                comm4.ExecuteNonQuery();

                Response.Redirect("Ql_Notificacao_Usuario_Lista.aspx");
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao excluir Usuário!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        protected void bt_novo_Click(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Usuario.aspx?id=-1");
        }


    } // public partial class
}