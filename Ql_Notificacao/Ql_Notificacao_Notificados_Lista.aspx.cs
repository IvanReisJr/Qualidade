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
    public partial class Ql_Notificacao_Notificados_Lista : System.Web.UI.Page
    {
        private int uid;
        private string RetornaTipo;
        private string RetornaTipoQueixaReacao;
        string CdEstabelecimento;
        private string ds_login;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (((Usuario)Session["Usuario"]) != null)
            {

                ds_login = ((Usuario)Session["Usuario"]).Login;
                CdEstabelecimento = Convert.ToString(Session["cd_estabelecimento"]);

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
                    CarregaSetorUsu();
                    CarregaSetorNotificado();
                    this.Carrega_Grid(string.Empty, "X.CD_PROCEDENTE DESC");
                    //this.Carrega_Grid(string.Empty, "VISAO.ID_NOTIFICACAO DESC");
                }
            }       
           else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Incidente_Lista.aspx')", true);
            }
        }
        private void Carrega_Grid(string Filtro, string Ordenacao)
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

                string sql =    " SELECT DISTINCT X.* " +
                                " FROM " +
                                " (  SELECT " +
                                "    PN.ID_NOTIFICACAO, " +
                                "    PN.CD_PROCEDENTE, " +
                                "    PN.CD_SETOR_NOTIFICANTE, " +
                                "    PN.CD_ESTABELECIMENTO, " +
                                "    ( SELECT  SETOR.DS_NOTIFICACAO_SETOR " +
                                "      FROM    PERI_NOTIFICACAO_SETOR SETOR " +
                                "      WHERE   SETOR.ID_NOTIFICACAO_SETOR = PN.CD_SETOR_NOTIFICANTE) DS_SETOR_NOTIFICANTE, " +
                                "    VISAO.CD_SETOR_NOTIFICADO, " +
                                "    ( SELECT  SETOR.DS_NOTIFICACAO_SETOR " +
                                "      FROM    PERI_NOTIFICACAO_SETOR SETOR " +
                                "      WHERE   SETOR.ID_NOTIFICACAO_SETOR = VISAO.CD_SETOR_NOTIFICADO) DS_SETOR_NOTIFICADO, " +
                                "    PN.DS_DESCRICAO_EVENTO, " +
                                "    PN.NR_ATENDIMENTO, " +
                                "    OBTER_NOME_PACIENTE(PN.NR_ATENDIMENTO) DS_NOME, " +
                                "    PN.DT_INCIDENTE_EVENTO, " +
                                "    TO_CHAR(PN.DT_INCIDENTE_EVENTO, 'DD/MM/YYYY') DT_INCIDENTE, " +
                                "    CASE " +
                                "        WHEN PN.IE_GQ_RISCO = 'S' THEN 'Circunstâncias de Risco' " +
                                "        WHEN PN.IE_GQ_MISS = 'S' THEN 'NEAR MISS' " +
                                "        WHEN PN.IE_GQ_SEM_DANO = 'S' THEN 'Evento SEM dano' " +
                                "        WHEN PN.IE_GQ_DANOLEVE = 'S' THEN 'Evento Adverso Dano Leve' " +
                                "        WHEN PN.IE_GQ_DANO_MODERADO = 'S' THEN 'Evento Adverso Dano Moderado' " +
                                "        WHEN PN.IE_GQ_DANO_GRAVE = 'S' THEN 'Evento Adverso Dano Grave' " +
                                "        WHEN PN.IE_GQ_OBITO = 'S' THEN 'Evento Adverso Óbito' " +
                                "        ELSE '' " +
                                "      END CASE_CLASSIFICACAO, " +
                                "   '' IE_TIPO, " +
                                "   '' IE_CLASSIFICACAO " +
                                "  FROM " +
                                "      PERI_NOTIFICACAO PN, " +
                                "      ( SELECT  I.ID_NOTIFICACAO, " +
                                "                I.CD_SETOR_NOTIFICADO, " +
                                "                I.ID_ISHIKAWA ID_RESPOSTA, " +
                                "                'I' IE_TIPO " +
                                "        FROM    PERI_NOTIFICACAO_ISHIKAWA I " +
                                "        WHERE   I.IE_SITUACAO != 'R' " +
                                "    UNION ALL " +
                                "        SELECT  L.ID_NOTIFICACAO, " +
                                "                L.CD_SETOR_NOTIFICADO, " +
                                "                L.ID_LONDRES ID_RESPOSTA, " +
                                "                'L' IE_TIPO " +
                                "        FROM    PERI_NOTIFICACAO_LONDRES L " +
                                "        WHERE   L.IE_SITUACAO != 'R' " +
                                "    UNION ALL " +
                                "      SELECT    R.ID_NOTIFICACAO, " +
                                "                R.CD_SETOR_NOTIFICADO, " +
                                "                R.ID_REABORDAGENS ID_RESPOSTA, " +
                                "                'R' IE_TIPO " +
                                "      FROM      PERI_NOTIFICACAO_REABORDAGENS R " +
                                "      WHERE     R.IE_SITUACAO != 'R' " +
                                "    UNION ALL " +
                                "      SELECT    LO.ID_NOTIFICACAO, " +
                                "                LO.CD_SETOR_NOTIFICADO, " +
                                "                LO.ID_LONDRES_OBITO ID_RESPOSTA, " +
                                "                'LO' IE_TIPO " +
                                "      FROM      PERI_NOTIFICACAO_LONDRES_OBITO LO " +
                                "      WHERE     LO.IE_SITUACAO != 'R' " +
                                "    UNION ALL " +
                                "      SELECT    FA.ID_NOTIFICACAO, " +
                                "                FA.CD_SETOR_NOTIFICADO, " +
                                "                FA.ID_FARMACO ID_RESPOSTA, " +
                                "                'FA' IE_TIPO " +
                                "      FROM      PERI_NOTIFICACAO_FARMACO FA " +
                                "      WHERE     FA.IE_SITUACAO != 'R' ) VISAO " +
                                " " +
                                "  WHERE " +
                                "    PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO " +
                                "    AND VISAO.CD_SETOR_NOTIFICADO NOT IN (PN.CD_SETOR_NOTIFICANTE) " +
                                "   " +
                                "  UNION ALL " +
                                "  SELECT " +
                                "      R.ID_DESVIOQ   ID_NOTIFICACAO " +
                                "      , TO_NUMBER(RTRIM(TO_CHAR( SUBSTR(N.NR_DESVIOQ, 5, 9) , 'FM999999999999990.99'), '.')) CD_PROCEDENTE " +
                                "      , N.CD_SETOR_NOTIFICADO CD_SETOR_NOTIFICANTE " +
                                "      ,n.cd_estabelecimento " +
                                "      ,(SELECT SETOR.DS_NOTIFICACAO_SETOR " +
                                "        FROM   PERI_NOTIFICACAO_SETOR SETOR " +
                                "        WHERE  SETOR.ID_NOTIFICACAO_SETOR = N.CD_SETOR_NOTIFICADO) DS_SETOR_NOTIFICANTE " +
                                "      , N.CD_SETOR_A_NOTIFICAR " +
                                "      ,(SELECT SETOR.DS_NOTIFICACAO_SETOR " +
                                "        FROM   PERI_NOTIFICACAO_SETOR SETOR " +
                                "        WHERE  SETOR.ID_NOTIFICACAO_SETOR = N.CD_SETOR_A_NOTIFICAR) DS_SETOR_NOTIFICADO " +
                                "      , N.DS_DESCRICAO DS_DESCRICAO_EVENTO " +
                                "      , N.NR_ATENDIMENTO " +
                                "      , OBTER_NOME_PACIENTE(N.NR_ATENDIMENTO) DS_NOME " +
                                "      , N.DT_DESVIO DT_INCIDENTE_EVENTO " +
                                "      , TO_CHAR(N.DT_DESVIO, 'DD/MM/YYYY') DT_INCIDENTE " +
                                "      , 'Queixa Técnica/Reação Adversa' CASE_CLASSIFICACAO " +
                                "      , N.IE_TIPO " +
                                "      , N.IE_CLASSIFICACAO " +                                
                                " " +
                                "  FROM PERI_NOTIFICACAO_DESVIOQ  N " +
                                "     ,PERI_NOTIFICACAO_DESVIOCONDUTA R " +
                                " " +
                                "  WHERE 1=1 " +
                                "  AND N.ID_DESVIOQ = R.ID_DESVIOQ " +
                                "  AND ((R.IE_SITUACAO != 'R') AND (R.IE_SITUACAO != 'I')) " +
                                "  AND N.CD_SETOR_NOTIFICADO NOT IN (N.CD_SETOR_A_NOTIFICAR) " +
                                " " +
                                " ) X " +
                                " , PERI_NOTIFICACAO_USU_SETOR USU_SETOR " +
                                " " +
                                " where 1=1 " +
                                " AND X.CD_SETOR_NOTIFICANTE = USU_SETOR.ID_NOTIFICACAO_SETOR " +
                                " AND USU_SETOR.IE_SITUACAO = 'A' " +
                                " AND X.CD_ESTABELECIMENTO = USU_SETOR.CD_ESTABELECIMENTO " +
                                " AND X.CD_ESTABELECIMENTO = '" + CdEstabelecimento + "'" +
                                " AND USU_SETOR.DS_LOGIN = '" + ds_login + "'";

                if (Filtro != string.Empty)
                {
                    //sql += " AND (Upper(DS_DESCRICAO_EVENTO) LIKE '%" + Filtro.ToUpper() + "%') ";
                }
                if (this.dl_setor_notificado.SelectedIndex > 0)
                {
                    sql += " AND  X.CD_SETOR_NOTIFICADO = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + " ";
                }
                if (this.dl_setor_notificante.SelectedIndex > 0)
                {
                    sql += " AND  X.CD_SETOR_NOTIFICANTE = " + Convert.ToInt32(this.dl_setor_notificante.SelectedValue.ToString()) + " ";
                }
                if (Convert.ToString(this.dt_ini_incidente.Text.ToString()) != string.Empty)
                {
                    if (Convert.ToString(this.dt_fim_incidente.Text.ToString()) != string.Empty)
                    {
                        sql += " AND X.DT_INCIDENTE_EVENTO BETWEEN TO_DATE('" + this.dt_ini_incidente.Text.ToString() + "','DD/MM/YYYY') AND TO_DATE('" + this.dt_fim_incidente.Text.ToString() + "','DD/MM/YYYY')";
                    }
                }

                sql += " ORDER BY " + Ordenacao + " ";



                //string sql =    " SELECT    PN.ID_NOTIFICACAO," +
                //                " 		    PN.CD_PROCEDENTE," +
                //                " 		    PN.CD_SETOR_NOTIFICANTE," +
                //                " 		    (SELECT SETOR.DS_NOTIFICACAO_SETOR" +
                //                " 			    FROM PERI_NOTIFICACAO_SETOR SETOR" +
                //                " 			    WHERE SETOR.ID_NOTIFICACAO_SETOR = PN.CD_SETOR_NOTIFICANTE) DS_SETOR_NOTIFICANTE," +
                //                "           VISAO.CD_SETOR_NOTIFICADO," +
                //                " 		    (SELECT SETOR.DS_NOTIFICACAO_SETOR" +
                //                " 			    FROM PERI_NOTIFICACAO_SETOR SETOR" +
                //                " 			    WHERE SETOR.ID_NOTIFICACAO_SETOR = VISAO.CD_SETOR_NOTIFICADO) DS_SETOR_NOTIFICADO," +
                //                "           PN.DS_DESCRICAO_EVENTO, " +
                //                "           PN.NR_ATENDIMENTO, " +
                //                "           obter_nome_paciente(PN.NR_ATENDIMENTO) DS_NOME," +
                //                "           PN.DT_INCIDENTE_EVENTO," +
                //                "           TO_CHAR(PN.DT_INCIDENTE_EVENTO, 'DD/MM/YYYY') DT_INCIDENTE," +
                //                "                CASE  " +
                //                "                  WHEN  PN.IE_GQ_RISCO = 'S'         THEN 'Circunstâncias de Risco'  " +
                //                "                  WHEN  PN.IE_GQ_MISS = 'S'          THEN 'NEAR MISS'   " +
                //                "                  WHEN  PN.IE_GQ_SEM_DANO = 'S'      THEN 'Evento SEM dano'  " +
                //                "                  WHEN  PN.IE_GQ_DANOLEVE= 'S'       THEN 'Evento Adverso Dano Leve' " +
                //                "                  WHEN  PN.IE_GQ_DANO_MODERADO= 'S'  THEN 'Evento Adverso Dano Moderado' " +
                //                "                  WHEN  PN.IE_GQ_DANO_GRAVE= 'S'     THEN 'Evento Adverso Dano Grave' " +
                //                "                  WHEN  PN.IE_GQ_OBITO= 'S'          THEN 'Evento Adverso Óbito'  " +
                //                "                ELSE  ''  " +
                //                "                END CASE_CLASSIFICACAO, " +
                //                " 		    VISAO.*" +
                //                " " +
                //                " FROM PERI_NOTIFICACAO PN," +
                //                "          (SELECT I.ID_NOTIFICACAO,I.CD_SETOR_NOTIFICADO,I.ID_ISHIKAWA ID_RESPOSTA,'I' IE_TIPO" +
                //                "           	FROM PERI_NOTIFICACAO_ISHIKAWA I" +
                //                "         		WHERE  I.IE_SITUACAO != 'R'" +
                //                "           UNION ALL" +
                //                "           SELECT L.ID_NOTIFICACAO,L.CD_SETOR_NOTIFICADO,L.ID_LONDRES ID_RESPOSTA,'L' IE_TIPO" +
                //                "           	FROM PERI_NOTIFICACAO_LONDRES L" +
                //                "         		WHERE  L.IE_SITUACAO != 'R'" +
                //                "           UNION ALL" +
                //                "           SELECT R.ID_NOTIFICACAO,R.CD_SETOR_NOTIFICADO,R.ID_REABORDAGENS ID_RESPOSTA,'R' IE_TIPO" +
                //                "           	FROM PERI_NOTIFICACAO_REABORDAGENS R" +
                //                "         		WHERE  R.IE_SITUACAO != 'R'" +
                //                "           UNION ALL" +
                //                "           SELECT LO.ID_NOTIFICACAO,LO.CD_SETOR_NOTIFICADO,LO.ID_LONDRES_OBITO ID_RESPOSTA,'LO' IE_TIPO" +
                //                "            	FROM PERI_NOTIFICACAO_LONDRES_OBITO LO" +
                //                "         		WHERE  LO.IE_SITUACAO != 'R'" +
                //                "           UNION ALL" +
                //                "           SELECT FA.ID_NOTIFICACAO,FA.CD_SETOR_NOTIFICADO,FA.ID_FARMACO ID_RESPOSTA,'FA' IE_TIPO" +
                //                "           	FROM PERI_NOTIFICACAO_FARMACO FA" +
                //                "         		WHERE  FA.IE_SITUACAO != 'R'" +
                //                "       ) VISAO" +
                //                "       , PERI_NOTIFICACAO_USU_SETOR USU_SETOR" +
                //                " " +
                //                " WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO" +
                //                " AND   PN.CD_ESTABELECIMENTO = USU_SETOR.CD_ESTABELECIMENTO" +
                //                " AND   USU_SETOR.IE_SITUACAO = 'A'" +
                //                " AND   PN.CD_SETOR_NOTIFICANTE = USU_SETOR.ID_NOTIFICACAO_SETOR" +
                //                " AND   VISAO.CD_SETOR_NOTIFICADO NOT IN (PN.CD_SETOR_NOTIFICANTE)" +
                //                " AND   PN.CD_ESTABELECIMENTO = '" + CdEstabelecimento + "'" +
                //                " AND   USU_SETOR.DS_LOGIN = '" + ds_login + "'";

                //if (Filtro != string.Empty)
                //{

                //    //sql += " AND (Upper(DS_DESCRICAO_EVENTO) LIKE '%" + Filtro.ToUpper() + "%') ";

                //}
                //if (this.dl_setor_notificado.SelectedIndex > 0)
                //{
                //    sql += "AND  VISAO.CD_SETOR_NOTIFICADO = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + " ";
                //}
                //if (this.dl_setor_notificante.SelectedIndex > 0)
                //{
                //    sql += "AND  PN.CD_SETOR_NOTIFICANTE = " + Convert.ToInt32(this.dl_setor_notificante.SelectedValue.ToString()) + " ";
                //}
                //if (Convert.ToString(this.dt_ini_incidente.Text.ToString()) != string.Empty)
                //{
                //    if (Convert.ToString(this.dt_fim_incidente.Text.ToString()) != string.Empty)
                //    {
                //        sql += " AND DT_INCIDENTE_EVENTO BETWEEN TO_DATE('" + this.dt_ini_incidente.Text.ToString() + "','DD/MM/YYYY') AND TO_DATE('" + this.dt_fim_incidente.Text.ToString() + "','DD/MM/YYYY')";
                //    }
                //}

                //sql += " ORDER BY " + Ordenacao + " ";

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

        private void CarregaSetorUsu()
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                string sql = " select PERI_SETOR.Id_Notificacao_Setor CD_SETOR_USUARIO " +
                            " , PERI_SETOR.Ds_Notificacao_Setor DS_SETOR_USUARIO " +
                            " from PERI_NOTIFICACAO_USU_SETOR USU_SETOR " +
                            " , PERI_NOTIFICACAO_SETOR PERI_SETOR " +
                            " where 1=1 " +
                            " AND USU_SETOR.DS_LOGIN = '" + ds_login + "'" +
                            " AND USU_SETOR.IE_SITUACAO = 'A' " +
                            " AND PERI_SETOR.IE_SITUACAO = 'A' " +
                            " AND USU_SETOR.CD_ESTABELECIMENTO = '" + CdEstabelecimento + "'" +
                            " AND PERI_SETOR.ID_NOTIFICACAO_SETOR = usu_setor.id_notificacao_setor ";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                /* Criar nova linha com a estrutura da tabela (2 colunas) */
                DataRow dr = dtdados.NewRow();
                dr[0] = -1;
                dr[1] = "Selecione";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);
                this.dl_setor_notificante.DataSource = dtdados;
                this.dl_setor_notificante.DataTextField = "DS_SETOR_USUARIO";
                this.dl_setor_notificante.DataValueField = "CD_SETOR_USUARIO";
                this.dl_setor_notificante.DataBind();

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

        private void CarregaSetorNotificado()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();
                string sql = " SELECT DISTINCT ID_NOTIFICACAO_SETOR CD_SETOR_NOTIFICANTE " +
                                "        , DS_NOTIFICACAO_SETOR        DS_SETOR_NOTIFICANTE " +
                                " FROM   PERI_NOTIFICACAO_SETOR " +
                                " WHERE  ie_situacao = 'A' " +
                                " ORDER BY DS_SETOR_NOTIFICANTE ASC";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                /* Criar nova linha com a estrutura da tabela (2 colunas) */
                DataRow dr = dtdados.NewRow();
                dr[0] = -1;
                dr[1] = "Selecione";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);
                this.dl_setor_notificado.DataSource = dtdados;
                this.dl_setor_notificado.DataTextField = "DS_SETOR_NOTIFICANTE";
                this.dl_setor_notificado.DataValueField = "CD_SETOR_NOTIFICANTE";
                this.dl_setor_notificado.DataBind();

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
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "1 DESC NULLS LAST, DT_INCIDENTE");
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        protected void bt_limpar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    tx_pesquisa.Text = string.Empty;
                    dl_setor_notificado.SelectedIndex = 0;
                    dl_setor_notificante.SelectedIndex = 0;                    
                    this.dt_ini_incidente.Text = string.Empty;
                    this.dt_fim_incidente.Text = string.Empty;
                    Carrega_Grid(this.tx_pesquisa.Text.Trim(), "PN.CD_PROCEDENTE  DESC NULLS LAST, TO_NUMBER(VISAO.ID_NOTIFICACAO)");

                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        protected void bt_editar_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void bt_visualizar_Click(object sender, ImageClickEventArgs e)
        {

        }
        protected void GridViewData_SelectedIndexChanged1(object sender, EventArgs e)
        {

        }

        protected void updateBts(object sender, EventArgs e)
        {
            LinkButton lb = sender as LinkButton; // cast the sender as LinkButton
            String linkId = lb.ID;
            int ndx = linkId.IndexOf("up");

            string script = @"
                                jQuery('#btBlock a').removeClass('selected');
                                jQuery('." + linkId + @"').addClass('selected');
                                if (" + ndx + @" < 0){ // Cliquei no down
                                
                                };
                            ";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "its working", script, true);
        }

        protected void bt_Procedente_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "PN.CD_PROCEDENTE, TO_NUMBER(VISAO.ID_NOTIFICACAO)");
            updateBts(sender, e);
        }

        protected void bt_Procedente_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "PN.CD_PROCEDENTE DESC NULLS LAST, TO_NUMBER(VISAO.ID_NOTIFICACAO )");
            updateBts(sender, e);
        }
        protected void bt_notificacao_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "TO_NUMBER(VISAO.ID_NOTIFICACAO),PN.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_notificacao_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "TO_NUMBER(VISAO.ID_NOTIFICACAO ) DESC NULLS LAST,PN.CD_PROCEDENTE  ");
            updateBts(sender, e);
        }

        protected void bt_notificacao_Click(object sender, ImageClickEventArgs e)
        {
            var Notificacao = ((ImageButton)sender).CommandArgument;

            string ds_case_classificacao;
            string id_procedente;
            string id_setor;
            Notificacao = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0]; //ID_NOTIFICACAO
            ds_case_classificacao = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];
            id_procedente = ((ImageButton)sender).CommandArgument.ToString().Split(';')[2];
            id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[3];

            if (ds_case_classificacao == "Queixa Técnica/Reação Adversa")
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                              "window.open('Ql_Notificacao_Rel_Desvio_Qualidade.aspx?id=" + Notificacao + "&setor=" + id_setor + "');", true);
            }
            else {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                            "window.open('Ql_Notificacao_Relatorio.aspx?ID_NOTIFICACAO=" + Notificacao + "');", true);
            }

            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
            //                "window.open('Ql_Notificacao_Relatorio.aspx?ID_NOTIFICACAO=" + Notificacao + "');", true);

        }

        protected void bt_resposta_notificacao_Click(object sender, ImageClickEventArgs e)
        {
            string Notificacao;
            string id_setor;
            string id_procedente;            
            string ds_case_classificacao;
            string ie_tipo;
            string ie_classificacao;

            Notificacao = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0]; //ID_NOTIFICACAO
            //id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];
            id_procedente = ((ImageButton)sender).CommandArgument.ToString().Split(';')[2];
            //id_setor_dc = ((ImageButton)sender).CommandArgument.ToString().Split(';')[3];
            ds_case_classificacao = ((ImageButton)sender).CommandArgument.ToString().Split(';')[4];
            ie_tipo = ((ImageButton)sender).CommandArgument.ToString().Split(';')[5];
            ie_classificacao = ((ImageButton)sender).CommandArgument.ToString().Split(';')[6];

            if (ds_case_classificacao == "Queixa Técnica/Reação Adversa")
            { id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[3]; } else { id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1]; }
              



                OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql =    " SELECT  * " +
                                " FROM  " +
                                " ( " +
                                " " +
                                "       SELECT PN.ID_NOTIFICACAO, " +
                                "              PN.CD_PROCEDENTE, " +
                                "              (select setor.ds_notificacao_setor " +
                                "                 from PERI_NOTIFICACAO_SETOR SETOR " +
                                "                where setor.id_notificacao_setor = visao.cd_setor_notificado) ds_Setor_notificado " +
                                "              ,VISAO.ID_NOTIFICACAO ID_VISAO " +
                                "              ,VISAO.CD_SETOR_NOTIFICADO " +
                                "              ,VISAO.ID_RESPOSTA " +
                                "              ,VISAO.IE_TIPO " +
                                "         FROM PERI_NOTIFICACAO PN, " +
                                "              (SELECT I.ID_NOTIFICACAO, " +
                                "                      I.CD_SETOR_NOTIFICADO, " +
                                "                      I.ID_ISHIKAWA ID_RESPOSTA, " +
                                "                      'I' IE_TIPO " +
                                "                 FROM PERI_NOTIFICACAO_ISHIKAWA I " +
                                "                WHERE I.IE_SITUACAO != 'R' " +
                                "               UNION ALL " +
                                "               SELECT L.ID_NOTIFICACAO, " +
                                "                      L.CD_SETOR_NOTIFICADO, " +
                                "                      L.ID_LONDRES ID_RESPOSTA, " +
                                "                      'L' IE_TIPO " +
                                "                 FROM PERI_NOTIFICACAO_LONDRES L " +
                                "                WHERE L.IE_SITUACAO != 'R' " +
                                "               UNION ALL " +
                                "               SELECT R.ID_NOTIFICACAO, " +
                                "                      R.CD_SETOR_NOTIFICADO, " +
                                "                      R.ID_REABORDAGENS ID_RESPOSTA, " +
                                "                      'R' IE_TIPO " +
                                "                 FROM PERI_NOTIFICACAO_REABORDAGENS R " +
                                "                WHERE R.IE_SITUACAO != 'R' " +
                                "               UNION ALL " +
                                "               SELECT LO.ID_NOTIFICACAO, " +
                                "                      LO.CD_SETOR_NOTIFICADO, " +
                                "                      LO.ID_LONDRES_OBITO ID_RESPOSTA, " +
                                "                      'LO' IE_TIPO " +
                                "                 FROM PERI_NOTIFICACAO_LONDRES_OBITO LO " +
                                "                WHERE LO.IE_SITUACAO != 'R' " +
                                "               UNION ALL " +
                                "               SELECT FA.ID_NOTIFICACAO, " +
                                "                      FA.CD_SETOR_NOTIFICADO, " +
                                "                      FA.ID_FARMACO ID_RESPOSTA, " +
                                "                      'FA' IE_TIPO " +
                                "                 FROM PERI_NOTIFICACAO_FARMACO FA " +
                                "                WHERE FA.IE_SITUACAO != 'R') VISAO " +
                                "        WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO " +
                                " " +
                                "        UNION ALL " +
                                "         SELECT " +
                                "             R.ID_DESVIOQ   ID_NOTIFICACAO " +
                                "             , TO_NUMBER(RTRIM(TO_CHAR( SUBSTR(N.NR_DESVIOQ, 5, 9) , 'FM999999999999990.99'), '.')) CD_PROCEDENTE " +                                
                                "             , (SELECT SETOR.DS_NOTIFICACAO_SETOR " +
                                "                FROM   PERI_NOTIFICACAO_SETOR SETOR " +
                                "                WHERE  SETOR.ID_NOTIFICACAO_SETOR = R.CD_SETOR_NOTIFICADO) ds_Setor_notificado " +
                                "             , R.ID_DESVIOQ   ID_VISAO " +
                                "             , R.CD_SETOR_NOTIFICADO " +
                                "             , R.id_desvioconduta " +
                                "             , 'DC' IE_TIPO " +
                                "              " +
                                "         FROM PERI_NOTIFICACAO_DESVIOQ  N " +
                                "              ,PERI_NOTIFICACAO_DESVIOCONDUTA R " +
                                "         WHERE 1=1 " +
                                "         AND N.ID_DESVIOQ = R.ID_DESVIOQ " +
                                "         AND ((R.IE_SITUACAO != 'R') AND (R.IE_SITUACAO != 'I')) " +
                                " ) X " +
                                " WHERE 1=1 " +
                                " AND X.CD_SETOR_NOTIFICADO = " + id_setor +
                                " AND X.ID_NOTIFICACAO = " + Notificacao + "";




                //string sql = " SELECT PN.ID_NOTIFICACAO " +
                //            "       , PN.CD_PROCEDENTE " +
                //            "       , (select setor.ds_notificacao_setor from PERI_NOTIFICACAO_SETOR SETOR  " +
                //            "             where setor.id_notificacao_setor = visao.cd_setor_notificado " +
                //            "          )  ds_Setor_notificado       " +
                //            "       , VISAO.* " +
                //            " FROM   PERI_NOTIFICACAO PN " +
                //            "       , " +
                //            " ( " +
                //            " SELECT I.ID_NOTIFICACAO, I.CD_SETOR_NOTIFICADO, I.ID_ISHIKAWA ID_RESPOSTA, 'I' IE_TIPO " +
                //            " FROM PERI_NOTIFICACAO_ISHIKAWA I " +
                //            "         		WHERE  I.IE_SITUACAO != 'R'" +
                //            " UNION ALL " +
                //            " SELECT L.ID_NOTIFICACAO, L.CD_SETOR_NOTIFICADO, L.ID_LONDRES ID_RESPOSTA, 'L' IE_TIPO " +
                //            " FROM PERI_NOTIFICACAO_LONDRES L " +
                //            "         		WHERE  L.IE_SITUACAO != 'R'" +
                //            " UNION ALL " +
                //            " SELECT R.ID_NOTIFICACAO, R.CD_SETOR_NOTIFICADO, R.ID_REABORDAGENS ID_RESPOSTA, 'R' IE_TIPO " +
                //            " FROM PERI_NOTIFICACAO_REABORDAGENS R " +
                //            "         		WHERE  R.IE_SITUACAO != 'R'" +
                //            " UNION ALL " +
                //            " SELECT LO.ID_NOTIFICACAO, LO.CD_SETOR_NOTIFICADO, LO.ID_LONDRES_OBITO ID_RESPOSTA, 'LO' IE_TIPO " +
                //            " FROM PERI_NOTIFICACAO_LONDRES_OBITO LO " +
                //            "         		WHERE  LO.IE_SITUACAO != 'R'" +
                //            " UNION ALL " +
                //            " SELECT FA.ID_NOTIFICACAO, FA.CD_SETOR_NOTIFICADO, FA.ID_FARMACO   ID_RESPOSTA, 'FA' IE_TIPO " +
                //            " FROM PERI_NOTIFICACAO_FARMACO FA " +
                //            "         		WHERE  FA.IE_SITUACAO != 'R'" +
                //            " ) VISAO " +
                //            " WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO" +
                //            " AND VISAO.CD_SETOR_NOTIFICADO = " + id_setor +
                //            " AND PN.ID_NOTIFICACAO = " + Notificacao + "";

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
                                "window.open('Ql_Rel_Ishikawa.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "L")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Rel_Londres.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "R")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Reabordagens.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "LO")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Rel_Londres_Obito.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "FA")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Farmaco.aspx?ID_NOTIFICACAO=" + Notificacao + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "DC") {

                if (ie_tipo == "2")              // 1, Queixa Técnica  2, Reação Adversa
                {
                    if (ie_classificacao == "1") // 1, 'Medicamento',2,'Produto para Saúde', 3, 'Saneante',4,'Cosmético', 5, 'Equipamento médicos hospitalares',6,'Material'
                    {
                        if (id_setor == "50")
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                  "window.open('Ql_Notificacao_Rel_Farmaco_UtiNeo.aspx?id=" + Notificacao + "&setor=" + id_setor + "');", true);
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                  "window.open('Ql_Notificacao_Rel_DQ_Conduta_Naranjo.aspx?id=" + Notificacao + "&setor=" + id_setor + "');", true);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                  "window.open('Ql_Notificacao_Rel_DQ_Conduta.aspx?id=" + Notificacao + "&setor=" + id_setor + "');", true);
                }

            }

        }

        protected void dl_setor_notificado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void dl_setor_notificante_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void bt_Dt_Incidente_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCIDENTE_EVENTO DESC,PN.CD_PROCEDENTE DESC");
            updateBts(sender, e);
        }

        protected void bt_Dt_Incidente_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCIDENTE_EVENTO ASC,PN.CD_PROCEDENTE DESC");
            updateBts(sender, e);
        }
    }
}