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
    public partial class Ql_Notificacao_Resposta : System.Web.UI.Page
    {
        private int uid;
        private string RetornaTipo;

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


                /* Para carregar o grid somente na primeira vez que a página for carregada */
                if (!this.IsPostBack)
                {
                    this.Carrega_Grid(string.Empty);
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Incidente_Lista.aspx')", true);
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
                string sql =    " SELECT PN.ID_NOTIFICACAO " +
                                "       , PN.CD_PROCEDENTE " +
                                "       , RTRIM(TO_CHAR( SUBSTR(PN.NR_NOTIFICACAO, 5, 9) , 'FM999999999999990.99'), '.') NR_NOTIFICACAO " +
                                "       , (select setor.ds_notificacao_setor from PERI_NOTIFICACAO_SETOR SETOR " +
                                "            where setor.id_notificacao_setor = visao.cd_setor_notificado " +
                                "         )  ds_Setor_notificado       " +
                                "       , VISAO.* " +
                                "       , LOGIN.DS_NOME " +
                                " FROM   PERI_NOTIFICACAO PN " +
                                "       , " +
                                " ( " +
                                "       SELECT I.ID_NOTIFICACAO, I.CD_SETOR_NOTIFICADO, I.ID_ISHIKAWA ID_RESPOSTA, 'I' IE_TIPO,id_usu_inclusao,id_usu_alteracao " +
                                "       FROM PERI_NOTIFICACAO_ISHIKAWA I " +
                                "       WHERE I.IE_SITUACAO = 'A' " +
                                "       UNION ALL " +
                                "       SELECT L.ID_NOTIFICACAO, L.CD_SETOR_NOTIFICADO, L.ID_LONDRES ID_RESPOSTA, 'L' IE_TIPO,id_usu_inclusao,id_usu_alteracao " +
                                "       FROM PERI_NOTIFICACAO_LONDRES L " +
                                "       WHERE L.IE_SITUACAO = 'A' " +
                                "       UNION ALL " +
                                "       SELECT R.ID_NOTIFICACAO, R.CD_SETOR_NOTIFICADO, R.ID_REABORDAGENS ID_RESPOSTA, 'R' IE_TIPO,id_usu_inclusao,id_usu_alteracao " +
                                "       FROM PERI_NOTIFICACAO_REABORDAGENS R " +
                                "       WHERE R.IE_SITUACAO = 'A' " +
                                "       UNION ALL " +
                                "       SELECT  LO.ID_NOTIFICACAO, LO.CD_SETOR_NOTIFICADO, LO.ID_LONDRES_OBITO ID_RESPOSTA, 'LO' IE_TIPO,id_usu_inclusao,id_usu_alteracao " +
                                "       FROM PERI_NOTIFICACAO_LONDRES_OBITO LO " +
                                "       WHERE LO.IE_SITUACAO = 'A' " +
                                "       UNION ALL " +
                                "       SELECT FA.ID_NOTIFICACAO, FA.CD_SETOR_NOTIFICADO, FA.ID_FARMACO   ID_RESPOSTA, 'FA' IE_TIPO,id_usu_inclusao,id_usu_alteracao  " +
                                "       FROM PERI_NOTIFICACAO_FARMACO FA " +
                                "       WHERE FA.IE_SITUACAO = 'A' " +
                                " ) VISAO, " +
                                " PERI_QL_LISTMEDICO_LOGIN login " +
                                "  " +
                                " WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO " +                                
                                " AND   ( (VISAO.ID_USU_ALTERACAO = LOGIN.ID_LOGIN AND VISAO.ID_USU_ALTERACAO IS NOT NULL) OR " +
                                "        (VISAO.ID_USU_INCLUSAO = LOGIN.ID_LOGIN AND VISAO.ID_USU_ALTERACAO IS NULL)) " +                                
                                " AND   PN.ID_NOTIFICACAO = " + this.uid;
                sql +=      " ORDER BY VISAO.CD_SETOR_NOTIFICADO";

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

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Incidente_Lista.aspx");
        }

        protected void bt_visualizar_Click(object sender, ImageClickEventArgs e)
        {

            //var Notificacao = ((ImageButton)sender).CommandArgument;
            string Notificacao;
            string id_setor;
            string id_procedente;

            Notificacao = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0]; //ID_NOTIFICACAO
            id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];
            id_procedente = ((ImageButton)sender).CommandArgument.ToString().Split(';')[2];




            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
            
                string sql = " SELECT PN.ID_NOTIFICACAO " +
                            "       , PN.CD_PROCEDENTE " +                            
                            "       , (select setor.ds_notificacao_setor from PERI_NOTIFICACAO_SETOR SETOR  " +
                            "             where setor.id_notificacao_setor = visao.cd_setor_notificado " +
                            "          )  ds_Setor_notificado       " +
                            "       , VISAO.* " +
                            " FROM   PERI_NOTIFICACAO PN " +
                            "       , " +
                            " ( " +
                            " SELECT I.ID_NOTIFICACAO, I.CD_SETOR_NOTIFICADO, I.ID_ISHIKAWA ID_RESPOSTA, 'I' IE_TIPO " +
                            " FROM PERI_NOTIFICACAO_ISHIKAWA I " +
                            " UNION ALL " +
                            " SELECT L.ID_NOTIFICACAO, L.CD_SETOR_NOTIFICADO, L.ID_LONDRES ID_RESPOSTA, 'L' IE_TIPO " +
                            " FROM PERI_NOTIFICACAO_LONDRES L " +
                            " UNION ALL " +
                            " SELECT R.ID_NOTIFICACAO, R.CD_SETOR_NOTIFICADO, R.ID_REABORDAGENS ID_RESPOSTA, 'R' IE_TIPO " +
                            " FROM PERI_NOTIFICACAO_REABORDAGENS R " +
                            " UNION ALL " +
                            " SELECT LO.ID_NOTIFICACAO, LO.CD_SETOR_NOTIFICADO, LO.ID_LONDRES_OBITO ID_RESPOSTA, 'LO' IE_TIPO " +
                            " FROM PERI_NOTIFICACAO_LONDRES_OBITO LO " +
                            " UNION ALL " +
                            " SELECT FA.ID_NOTIFICACAO, FA.CD_SETOR_NOTIFICADO, FA.ID_FARMACO   ID_RESPOSTA, 'FA' IE_TIPO " +
                            " FROM PERI_NOTIFICACAO_FARMACO FA " +
                            " ) VISAO " +
                            " WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO" +
                            " AND VISAO.CD_SETOR_NOTIFICADO = " + id_setor + 
                            " AND PN.ID_NOTIFICACAO = " + Notificacao + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    RetornaTipo = dtdados.Rows[0]["IE_TIPO"].ToString();
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }

            if (RetornaTipo == "I") 
            {
                
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Ishikawa.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "L")
            {                
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Londres.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "R")
            {                
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Reabordagens.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "LO")
            {                
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Londres_Obito.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "FA")
            {                
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Farmaco.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }

        }

        public string Notificacao { get; set; }
    }
}