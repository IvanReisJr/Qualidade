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
    public partial class Ql_Notificacao_Incidente_Lista_Usu : System.Web.UI.Page
    {
        private int uid;
        private int cd_setor;
        private string ds_login;
        string CdEstabelecimento;
        private string RetornaTipo;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (((Usuario)Session["Usuario"]) != null)
            {

                /*--- PEGAR SETOR DO USUARIO LOGADO DA TABELA  
                            " A.CD_SETOR_ATENDIMENTO " +
                             "FROM   PERI_QL_LISTMEDICO_LOGIN A --*/

                ds_login = ((Usuario)Session["Usuario"]).Login;
                //cd_setor = ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento;
                CdEstabelecimento = Convert.ToString(Session["cd_estabelecimento"]);

                if (CdEstabelecimento == "11")
                {
                    this.Literal_Titulo.Text = "Listar Incidentes - Perinatal Laranjeiras";
                }

                if (CdEstabelecimento == "12")
                {
                    this.Literal_Titulo.Text = "Listar Incidentes - Perinatal Barra";
                }

                /* Para carregar o grid somente na primeira vez que a página for carregada */
                if (!this.IsPostBack)
                {
                    CarregaSetorUsu();
                    CarregaSetorNotificante();
                    this.Carrega_Grid(string.Empty, "DT_INCIDENTE desc,ID_NOTIFICACAO DESC");

                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Menu.aspx')", true);
            }
        }

        private void CarregaSetorUsu() {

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
                this.dl_setor_notificado.DataSource     = dtdados;
                this.dl_setor_notificado.DataTextField  = "DS_SETOR_USUARIO";
                this.dl_setor_notificado.DataValueField = "CD_SETOR_USUARIO";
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

        private void CarregaSetorNotificante()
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
                this.dl_setor_notificante.DataSource = dtdados;
                this.dl_setor_notificante.DataTextField = "DS_SETOR_NOTIFICANTE";
                this.dl_setor_notificante.DataValueField = "CD_SETOR_NOTIFICANTE";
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

                string sql = "select distinct * from ( " +                     
                            " SELECT  " +
                            " decode(NOTIF.CD_SETOR_NOTIFICADO_FINAL,0,'X',null,'X', " +
                            "       ( SELECT NVL(MAX('S'), 'N')  " +
                            "       FROM   PERI_NOTIFICACAO PN  " +
                            "       , (  " +
                            "         SELECT I.ID_NOTIFICACAO, I.CD_SETOR_NOTIFICADO, I.ID_ISHIKAWA ID_RESPOSTA, 'I' IE_TIPO  " +
                            "         FROM PERI_NOTIFICACAO_ISHIKAWA I  " +
                            "         WHERE  I.IE_SITUACAO != 'R'" +
                            "         UNION ALL  " +
                            "         SELECT L.ID_NOTIFICACAO, L.CD_SETOR_NOTIFICADO, L.ID_LONDRES ID_RESPOSTA, 'L' IE_TIPO  " +
                            "         FROM PERI_NOTIFICACAO_LONDRES L  " +
                            "         WHERE L.IE_SITUACAO != 'R' " +
                            "         UNION ALL  " +
                            "         SELECT R.ID_NOTIFICACAO, R.CD_SETOR_NOTIFICADO, R.ID_REABORDAGENS ID_RESPOSTA, 'R' IE_TIPO  " +
                            "         FROM PERI_NOTIFICACAO_REABORDAGENS R  " +
                            "         WHERE R.IE_SITUACAO != 'R' " +
                            "         UNION ALL  " +
                            "         SELECT LO.ID_NOTIFICACAO, LO.CD_SETOR_NOTIFICADO, LO.ID_LONDRES_OBITO ID_RESPOSTA, 'LO' IE_TIPO  " +
                            "         FROM PERI_NOTIFICACAO_LONDRES_OBITO LO  " +
                            "         WHERE LO.IE_SITUACAO != 'R' " +
                            "         UNION ALL  " +
                            "         SELECT FA.ID_NOTIFICACAO, FA.CD_SETOR_NOTIFICADO, FA.ID_FARMACO   ID_RESPOSTA, 'FA' IE_TIPO  " +
                            "         FROM PERI_NOTIFICACAO_FARMACO FA  " +
                            "         WHERE FA.IE_SITUACAO != 'R' " +
                            "       ) VISAO  " +
                            "            WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO  " +
                            "            AND   PN.ID_NOTIFICACAO = NOTIF.ID_NOTIFICACAO " +
                            "            AND   VISAO.CD_SETOR_NOTIFICADO = NOTIF.CD_SETOR_NOTIFICADO_FINAL " +
                            "        )) IE_RESPOSTA_SETOR_1 , " +
                            "        NOTIF.ID_NOTIFICACAO, " +
                            "        NOTIF.CD_PROCEDENTE, " +
                            "        NOTIF.DT_INCIDENTE, " +                            
                            "        to_char(NOTIF.DT_INCIDENTE, 'DD/MM/YYYY') dt_data_incidente, " +
                            "        NOTIF.NR_ATENDIMENTO, " +
                            "        obter_nome_paciente(NOTIF.NR_ATENDIMENTO) DS_NOME," +
                            "        NOTIF.DS_DESCRICAO_EVENTO," +
                            "        NOTIF.CD_ESTABELECIMENTO, " +
                            "        NOTIF.CD_SETOR_NOTIFICANTE, " +
                            "        NOTIF.DS_SETOR_NOTIFICANTE, " +
                            "        NOTIF.CD_SETOR_NOTIFICADO_FINAL, " +
                            "        (SELECT S.DS_NOTIFICACAO_SETOR " +
                            "           FROM PERI_NOTIFICACAO_SETOR S " +
                            "          WHERE S.ID_NOTIFICACAO_SETOR = NOTIF.CD_SETOR_NOTIFICADO_FINAL) DS_SETOR_NOTIFICADO, " +
                            "        USU_SETOR.DS_LOGIN, " +
                            "        NOTIF.CASE_CLASSIFICACAO " +
                            "   FROM (SELECT A.ID_NOTIFICACAO, " +
                            "                A.CD_PROCEDENTE, " +
                            "                TRUNC(A.DT_INCIDENTE_EVENTO) DT_INCIDENTE, " +
                            "                A.CD_GQ_SETOR_1, " +
                            "                A.CD_GQ_SETOR_2, " +
                            "                A.CD_GQ_SETOR_3, " +
                            "                A.CD_GQ_SETOR_4, " +
                            "                A.CD_ESTABELECIMENTO, " +
                            "                A.CD_SETOR_NOTIFICANTE, " +
                            "                A.NR_ATENDIMENTO, " +
                            "                A.DS_DESCRICAO_EVENTO," +
                            "                (SELECT S.DS_NOTIFICACAO_SETOR " +
                            "                   FROM PERI_NOTIFICACAO_SETOR S " +
                            "                   WHERE S.ID_NOTIFICACAO_SETOR = A.CD_SETOR_NOTIFICANTE) DS_SETOR_NOTIFICANTE, " +
                            "                CASE  " +
                            "                  WHEN  A.IE_GQ_RISCO = 'S'         THEN 'Circunstâncias de Risco'  " +
                            "                  WHEN  A.IE_GQ_MISS = 'S'          THEN 'NEAR MISS'   " +
                            "                  WHEN  A.IE_GQ_SEM_DANO = 'S'      THEN 'Evento SEM dano'  " +
                            "                  WHEN A.IE_GQ_DANOLEVE= 'S'        THEN 'Evento Adverso Dano Leve' " +
                            "                  WHEN A.IE_GQ_DANO_MODERADO= 'S'   THEN 'Evento Adverso Dano Moderado' " +
                            "                  WHEN A.IE_GQ_DANO_GRAVE= 'S'      THEN 'Evento Adverso Dano Grave' " +
                            "                  WHEN A.IE_GQ_OBITO= 'S'           THEN 'Evento Adverso Óbito'  " +
                            "                ELSE  ''  " +
                            "                END CASE_CLASSIFICACAO " +
                            "         FROM PERI_NOTIFICACAO A " +
                            "         WHERE A.IE_SITUACAO = 'A' " +
                            "         AND A.CD_PROCEDENTE IS NOT NULL) UNPIVOT(CD_SETOR_NOTIFICADO_FINAL FOR CD_GQ_ORIGINAL IN(CD_GQ_SETOR_1, " +
                            "                                                                                                     CD_GQ_SETOR_2, " +
                            "                                                                                                     CD_GQ_SETOR_3, " +
                            "                                                                                                     CD_GQ_SETOR_4)) NOTIF, " +
                            "        PERI_NOTIFICACAO_USU_SETOR USU_SETOR " +
                            "  WHERE 1 = 1 " +
                            "  AND NOTIF.CD_SETOR_NOTIFICADO_FINAL = USU_SETOR.ID_NOTIFICACAO_SETOR " +
                            "  AND NOTIF.CD_ESTABELECIMENTO = USU_SETOR.CD_ESTABELECIMENTO" +
                            "  AND   USU_SETOR.IE_SITUACAO = 'A'" +
                            "  AND   USU_SETOR.DS_LOGIN = '" + ds_login + "'" +
                            "  AND   NOTIF.CD_ESTABELECIMENTO = '" + CdEstabelecimento + "'";


                if (Filtro != string.Empty)
                {
                    //sql += " AND substr(upper(obter_nome_paciente(NR_ATENDIMENTO)), 1, 280) LIKE '%"
                    //       + Filtro.ToUpper() + "%' ";
                    sql += " AND (Upper(DS_DESCRICAO_EVENTO) LIKE '%" + Filtro.ToUpper() + "%') ";

                }

                if (this.dl_setor_notificado.SelectedIndex > 0)
                {
                    sql += "AND NOTIF.CD_SETOR_NOTIFICADO_FINAL = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + " ";
                }
                if (this.dl_setor_notificante.SelectedIndex > 0)
                {
                    sql += "AND NOTIF.CD_SETOR_NOTIFICANTE = " + Convert.ToInt32(this.dl_setor_notificante.SelectedValue.ToString()) + " ";
                }
                if (this.dl_classificacao.SelectedIndex > 0)
                {
                    if (this.dl_classificacao.SelectedItem.ToString() != "T")
                    {
                        sql += " AND NOTIF.CASE_CLASSIFICACAO = '" + this.dl_classificacao.SelectedValue.ToString() + "' ";
                    }
                }

                sql += " )  WHERE 1 = 1 ";

                if (Convert.ToString(this.dt_ini_incidente.Text.ToString()) != string.Empty)
                {
                    if (Convert.ToString(this.dt_fim_incidente.Text.ToString()) != string.Empty)
                    {
                        sql += " AND DT_INCIDENTE BETWEEN TO_DATE('" + this.dt_ini_incidente.Text.ToString() + "','DD/MM/YYYY') AND TO_DATE('" + this.dt_fim_incidente.Text.ToString() + "','DD/MM/YYYY')";
                    }
                }

                sql += " ORDER BY " + Ordenacao + " ";                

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
             try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {                    
                    this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "7 DESC NULLS LAST, DT_INCIDENTE");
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
                    dl_classificacao.SelectedIndex = 0;
                    this.dt_ini_incidente.Text = string.Empty;
                    this.dt_fim_incidente.Text = string.Empty;
                    Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCIDENTE desc,ID_NOTIFICACAO DESC");
                    
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        protected void GridViewData_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void bt_editar_Click(object sender, ImageClickEventArgs e)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            string id_notif;
            string id_setor;
            string id_procedente;

            id_notif = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0];
            id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];
            id_procedente = ((ImageButton)sender).CommandArgument.ToString().Split(';')[2];


            try
            {
                conn.Open();

                string sql2 =
                " SELECT " +
                " PN.Id_Notificacao " +
                " ,PN.ie_gq_risco " +
                " ,PN.ie_gq_miss " +
                " ,PN.ie_gq_sem_dano " +
                " ,PN.ie_gq_adverso " +
                " ,PN.ie_gq_danoleve " +
                " ,PN.ie_gq_dano_moderado " +
                " ,PN.ie_gq_dano_grave " +
                " ,PN.ie_gq_adverso " +
                " ,PN.ie_gq_obito   " +
                " ,PN.ie_gq_prazo_resposta " +
                " ,PN.ie_gq_reab_cir" +
                    //" ,PN.ie_gq_farmacovigilancia" +
                    //" ,PN.ie_gq_tecnovigilancia" +
                    //" ,PN.ie_gq_hemovigilancia" +
                " FROM  " +
                " PERI_NOTIFICACAO PN " +
                " WHERE pn.id_notificacao = " + id_notif + "";
                //" WHERE pn.id_notificacao = " + ((ImageButton)sender).CommandArgument;

                OleDbCommand comm = new OleDbCommand(sql2, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                comm.ExecuteNonQuery();

                /* ----- Verifica qual Plano de Ação chamar, de acordo com as informações gravadas na Notificação ------ */

                /*
                 Ishikawa
                 ********
                 * ch_Risco			ie_gq_risco
                 * ch_Miss		    ie_gq_miss
                 * ch_SemDano			ie_gq_sem_dano
                 * dl_prazo_resposta	ie_gq_prazo_resposta
                 * "7 dias" Value="2"
                 * "15 dias" Value="3"
                */

                if (dtdados.Rows[0]["ie_gq_reab_cir"].ToString() == "N")
                {
                    if (dtdados.Rows[0]["ie_gq_risco"].ToString() == "S" ||
                        dtdados.Rows[0]["ie_gq_miss"].ToString() == "S" ||
                        dtdados.Rows[0]["ie_gq_sem_dano"].ToString() == "S"
                       )
                    {
                        if (dtdados.Rows[0]["ie_gq_prazo_resposta"].ToString() == "2" ||
                            dtdados.Rows[0]["ie_gq_prazo_resposta"].ToString() == "3")
                        {
                            //Response.Redirect("Ql_Notificacao_Ishikawa.aspx?id=" + ((ImageButton)sender).CommandArgument,false);
                            Response.Redirect("Ql_Notificacao_Ishikawa.aspx?id=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente);
                        }
                    }
                }

                /*
                 Londres
                 ********
                 * ch_Adverso
                 * ** ch_DanoLeve
                 * ** ch_DanoModerado
                 * ** ch_DanoGrave
                 * dl_prazo_resposta	ie_gq_prazo_resposta
                 * "24 Horas" Value="1"                 
                */

                if (dtdados.Rows[0]["ie_gq_reab_cir"].ToString() == "N")
                {
                    if (dtdados.Rows[0]["ie_gq_adverso"].ToString() == "S")
                    {
                        if (dtdados.Rows[0]["ie_gq_danoleve"].ToString() == "S" ||
                            dtdados.Rows[0]["ie_gq_dano_moderado"].ToString() == "S" ||
                            dtdados.Rows[0]["ie_gq_dano_grave"].ToString() == "S")
                        {
                            if (dtdados.Rows[0]["ie_gq_obito"].ToString() == "N")
                            {
                                if (dtdados.Rows[0]["ie_gq_prazo_resposta"].ToString() == "1")
                                {
                                    //Response.Redirect("Ql_Notificacao_Londres.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                                    Response.Redirect("Ql_Notificacao_Londres.aspx?id=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente);
                                }
                            }
                        }
                    }
                }

                /*
                 Londres Óbito
                 *************
                 * ch_Adverso
                 * ch_Obito
                 * dl_prazo_resposta	ie_gq_prazo_resposta
                 * "24 Horas" Value="1"
                */
                if (dtdados.Rows[0]["ie_gq_reab_cir"].ToString() == "N")
                {
                    if (dtdados.Rows[0]["ie_gq_adverso"].ToString() == "S")
                    {
                        if (dtdados.Rows[0]["ie_gq_obito"].ToString() == "S")
                        {
                            if (dtdados.Rows[0]["ie_gq_prazo_resposta"].ToString() == "1")
                            {
                                //Response.Redirect("Ql_Notificacao_Londres_Obito.aspx?id=" + ((ImageButton)sender).CommandArgument, false);                            
                                Response.Redirect("Ql_Notificacao_Londres_Obito.aspx?id=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente);
                            }
                        }
                    }
                }

                /*
                 Reabordagem Cirurgica
                 *********************
                 *Rd_Reab_Cirurgica
                 */
                if (dtdados.Rows[0]["ie_gq_reab_cir"].ToString() == "S")
                {
                    //Response.Redirect("Ql_Notificacao_Reabordagens.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                    Response.Redirect("Ql_Notificacao_Reabordagens.aspx?id=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente);
                }

                /*
                 Farmacovigilancia
                 *****************
                 **ie_gq_farmacovigilancia
                 */
                //if (dtdados.Rows[0]["ie_gq_farmacovigilancia"].ToString() == "S")
                //{
                //    Response.Redirect("Ql_Notificacao_Farmaco.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                //}

                /*
                 Farmacovigilancia / tecnovigilancia
                 ***********************************
                 **ie_gq_tecnovigilancia
                 */
                //if (dtdados.Rows[0]["ie_gq_tecnovigilancia"].ToString() == "S")
                //{
                //    Response.Redirect("Ql_Notificacao_Farmaco.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                //}

                /*
                 Farmacovigilancia / hemovigilancia 
                 **********************************
                 **ie_gq_hemovigilancia
                 */
                //if (dtdados.Rows[0]["ie_gq_hemovigilancia"].ToString() == "S")
                //{
                //    Response.Redirect("Ql_Notificacao_Farmaco.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                //}

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao carregar avaliação!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        protected void bt_visualizar_Click(object sender, ImageClickEventArgs e)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            /* Impressão */            
            string id_notif;
            string id_setor;
            string id_procedente;

            id_notif = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0];
            id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];
            id_procedente = ((ImageButton)sender).CommandArgument.ToString().Split(';')[2];

            try
            {
                conn.Open();

                string sqlimp = "  SELECT PN.ID_NOTIFICACAO " +
                                "       , PN.CD_PROCEDENTE " +
                                "       , PN.CD_ESTABELECIMENTO" +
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
                                " WHERE PN.ID_NOTIFICACAO = VISAO.ID_NOTIFICACAO " +
                                " AND VISAO.CD_SETOR_NOTIFICADO = " + id_setor +
                                " AND PN.ID_NOTIFICACAO = " + id_notif + 
                                " AND PN.CD_ESTABELECIMENTO = '" + CdEstabelecimento + "'";

                OleDbCommand comm = new OleDbCommand(sqlimp, conn);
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
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }

            if (RetornaTipo == "I")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Ishikawa.aspx?ID_NOTIFICACAO=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);

            }
            if (RetornaTipo == "L")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Londres.aspx?ID_NOTIFICACAO=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "R")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Reabordagens.aspx?ID_NOTIFICACAO=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "LO")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Londres_Obito.aspx?ID_NOTIFICACAO=" + id_notif + "&setor=" + id_setor + "&idprocedente=" + id_procedente + "');", true);
            }
            if (RetornaTipo == "FA")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                                "window.open('Ql_Notificacao_Rel_Farmaco.aspx?ID_NOTIFICACAO=" + id_notif + "');", true);
            }

        }

        protected void bt_notificacao_Click(object sender, ImageClickEventArgs e)
        {
            var Notificacao = ((ImageButton)sender).CommandArgument;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                            "window.open('Ql_Notificacao_Relatorio.aspx?ID_NOTIFICACAO=" + Notificacao + "');", true);
        }

        protected void bt_Procedente_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_PROCEDENTE, TO_NUMBER( ID_NOTIFICACAO )");
            updateBts(sender, e);
        }

        protected void bt_Procedente_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_PROCEDENTE DESC NULLS LAST, TO_NUMBER( ID_NOTIFICACAO )");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificado_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICADO_FINAL DESC, CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificado_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICADO_FINAL ASC, CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificante_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICANTE DESC, CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificante_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICANTE ASC, CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Dt_Incidente_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCIDENTE DESC,ID_NOTIFICACAO DESC");
            updateBts(sender, e);
        }

        protected void bt_Dt_Incidente_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCIDENTE ASC,ID_NOTIFICACAO DESC");
            updateBts(sender, e);
        }

        protected void bt_Classificacao_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CASE_CLASSIFICACAO DESC, CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Classificacao_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CASE_CLASSIFICACAO ASC, CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void dl_setor_notificado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void dl_setor_notificante_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}