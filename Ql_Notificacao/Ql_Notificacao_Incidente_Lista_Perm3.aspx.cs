using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Incidente_Lista_Perm3 : System.Web.UI.Page
    {
        string CdEstabelecimento;
        private string ds_login;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (((Usuario)Session["Usuario"]) != null)
            {
                ds_login = ((Usuario)Session["Usuario"]).Login;                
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
                    /* -- Perido de datas careregadas no Grid como Default -- */
                    DateTime DtAnterior = DateTime.Today;
                    DtAnterior = DtAnterior.AddDays(-32);


                    /* Ajustado para que o dia da data inicio venha de DtAnterior. Antes estava vindo
                       de Datetime.Now e isso gerava um erro quando o grid era carregado no dia 31 do mês.
                       Gerava uma data inválida: exemplo 31/05/2022 dt_ini ficava com 31/04/2022 (uma data inválida).
                       Linha anterior: this.tx_dt_ini.Text = DateTime.Now.Day.ToString().PadLeft(2, '0') + "/" +
                       Mesmo ajuste foi aplicado na linha: bt_limpar_Click(object sender, EventArgs e)
                       GLPI: chamado id=82414
                       Chincharo - 02/06/2022
                    */

                    this.tx_dt_ini.Text = DtAnterior.Day.ToString().PadLeft(2, '0') + "/" +
                                          DtAnterior.Month.ToString().PadLeft(2, '0') + "/" + DtAnterior.Year.ToString();
                    this.tx_dt_fim.Text = DateTime.Now.Day.ToString().PadLeft(2, '0') + "/" +
                                          DateTime.Now.Month.ToString().PadLeft(2, '0') + "/" + DateTime.Now.Year;

                    CarregaSetorNotificante();
                    CarregaSetorNotificado();
                    this.Carrega_Grid(string.Empty, "TO_NUMBER( NR_NOTIFICACAO ) DESC, X.CD_PROCEDENTE");                                        
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Menu.aspx')", true);
            }
        }

        private void CarregaSetorNotificante()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();
                string sql =    " SELECT DISTINCT ID_NOTIFICACAO_SETOR CD_SETOR_NOTIFICANTE " +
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

        private void CarregaSetorNotificado()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();
                string sql =    " SELECT DISTINCT ID_NOTIFICACAO_SETOR CD_SETOR_NOTIFICADO " +
                                "        , DS_NOTIFICACAO_SETOR        DS_SETOR_NOTIFICADO " +
                                " FROM   PERI_NOTIFICACAO_SETOR " +
                                " WHERE  ie_situacao = 'A' " +
                                " ORDER BY DS_SETOR_NOTIFICADO ASC";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                /* Criar nova linha com a estrutura da tabela (2 colunas) */
                DataRow dr = dtdados.NewRow();
                dr[0] = -1;
                dr[1] = "Selecione Notificado";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);
                this.dl_setor_notificado.DataSource = dtdados;
                this.dl_setor_notificado.DataTextField = "DS_SETOR_NOTIFICADO";
                this.dl_setor_notificado.DataValueField = "CD_SETOR_NOTIFICADO";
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
            string CdEstabelecimento = Convert.ToString(Session["cd_estabelecimento"]);
            try
            {
                conn.Open();
                string sql =    " SELECT " +
                                "  " +
                                " ID_NOTIFICACAO, " +
                                " NR_NOTIFICACAO NOTIFICACAO, " +
                                " DT_PRAZO_LIMITE, " +
                                "  " +
                                " CASE WHEN X.DT_PRAZO_LIMITE < SYSDATE " +
                                " THEN 'SIM'  " +
                                " ELSE 'NAO' " +
                                " END IE_ATRASADO, " +
                                "  " +
                                " DECODE(CD_GQ_SETOR_1, 0,  'Transparente' " +
                                "                        ,  PERI_NOTIF_OBTER_COR_RESULT_F(IE_VERDE_SETOR_1, " +
                                "                           IE_PRAZO_RESPOSTA, " +
                                "                           IE_AMARELO_SETOR_1,IE_CINZA)) AS IE_COR_1, " +                            
                                " DECODE(CD_GQ_SETOR_2, 0,  'Transparente' " +
                                "                        ,  PERI_NOTIF_OBTER_COR_RESULT_F(IE_VERDE_SETOR_2, " +
                                "                           IE_PRAZO_RESPOSTA, " +
                                "                           IE_AMARELO_SETOR_2,IE_CINZA) ) AS IE_COR_2, " +
                                " DECODE( CD_GQ_SETOR_3, 0, 'Transparente' " +
                                "                           , PERI_NOTIF_OBTER_COR_RESULT_F(IE_VERDE_SETOR_3, " +
                                "                           IE_PRAZO_RESPOSTA, " +
                                "                           IE_AMARELO_SETOR_3,IE_CINZA) ) AS IE_COR_3, " +
                                " DECODE( CD_GQ_SETOR_4, 0, 'Transparente' " +
                                "                           , PERI_NOTIF_OBTER_COR_RESULT_F(IE_VERDE_SETOR_4, " +
                                "                           IE_PRAZO_RESPOSTA, " +
                                "                           IE_AMARELO_SETOR_4,IE_CINZA) ) AS IE_COR_4, " +
                                "   " +
                                " X.* " +
                                "   " +
                                " FROM ( " +
                                "   " +
                                "       SELECT  " +
                                "         A.ID_NOTIFICACAO, " +
                                "         TO_CHAR(A.DT_INCIDENTE_EVENTO, 'DD/MM/YYYY') DT_DATA_INCIDENTE, " +
                                "         TO_CHAR(A.DT_INCLUSAO, 'DD/MM/YYYY') DT_DATA_RECEB_NOTIF, " +
                                "         TO_CHAR(A.DT_ENVIO_NOTIFICACAO, 'DD/MM/YYYY') DT_AVALIACAO,  " +
                                "         IE_GQ_PRAZO_RESPOSTA,                " +
                                "          " +
                                "         CASE WHEN IE_GQ_PRAZO_RESPOSTA = 1  " +
                                "         THEN TRUNC(A.DT_ENVIO_NOTIFICACAO) + 1  " +
                                "         WHEN IE_GQ_PRAZO_RESPOSTA = 2  " +
                                "         THEN TRUNC(A.DT_ENVIO_NOTIFICACAO) + 7 " +
                                "         WHEN IE_GQ_PRAZO_RESPOSTA = 3  " +
                                "         THEN TRUNC(A.DT_ENVIO_NOTIFICACAO) + 15                           " +
                                "         END AS DT_PRAZO_LIMITE,  " +
                                "         PERI_NOTIF_OBTER_SE_ATRASADO_F(IE_GQ_PRAZO_RESPOSTA,A.DT_ENVIO_NOTIFICACAO) IE_PRAZO_RESPOSTA,                " +
                                "         DECODE(A.IE_GQ_PROCEDENTE,2,'SIM','NAO')IE_CINZA, " +
                                "         OBTER_DESC_SETOR_ATEND(A.CD_SETOR_NOTIFICADO) DS_SETOR_NOTIFICADO, " +
                                "         SUBSTR(OBTER_NOME_PACIENTE(A.NR_ATENDIMENTO), 1, 280) DS_NOME, " +
                                "         DS_DESCRICAO_EVENTO, " +
                                "   " +
                                "         PERI_CONCAT_CHAR_F(' - ' " +
                                "           , PERI_NOTIF_OBTER_DESC_SETOR_F( NVL(A.CD_GQ_SETOR_1, A.CD_SETOR_NOTIFICADO_1) ) " +
                                "           , PERI_NOTIF_OBTER_DESC_SETOR_F( NVL(A.CD_GQ_SETOR_2, A.CD_SETOR_NOTIFICADO_2) ) " +
                                "           , PERI_NOTIF_OBTER_DESC_SETOR_F( NVL(A.CD_GQ_SETOR_3, A.CD_SETOR_NOTIFICADO_3) ) " +
                                "           , PERI_NOTIF_OBTER_DESC_SETOR_F( NVL(A.CD_GQ_SETOR_4, A.CD_SETOR_NOTIFICADO_4) ) " +
                                "         ) CD_SETOR_NOTIFICADO,  " +
                                "               " +
                                "         A.CD_GQ_SETOR_1, " +
                                "         A.CD_SETOR_NOTIFICADO_1, " +
                                "         PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_1) IE_RESPOSTA_SETOR_1, " +
                                "         DECODE(PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_1), 'S', 'SIM', 'NAO') IE_VERDE_SETOR_1, " +
                                "         CASE WHEN ( (A.CD_GQ_SETOR_1 IS NOT NULL AND A.CD_GQ_SETOR_1 <> 0) AND PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_1) = 'N') THEN 'SIM' " +
                                "         ELSE 'NAO' END IE_AMARELO_SETOR_1, " +
                                "          " +
                                "         A.CD_GQ_SETOR_2, " +
                                "         A.CD_SETOR_NOTIFICADO_2, " +
                                "         PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_2) IE_RESPOSTA_SETOR_2, " +
                                "         DECODE(PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_2), 'S', 'SIM', 'NAO') IE_VERDE_SETOR_2, " +
                                "         CASE WHEN ( (A.CD_GQ_SETOR_2 IS NOT NULL AND A.CD_GQ_SETOR_2 <> 0) AND PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_2) = 'N') THEN 'SIM' " +
                                "         ELSE 'NAO' END IE_AMARELO_SETOR_2, " +
                                "          " +
                                "         A.CD_GQ_SETOR_3, " +
                                "         A.CD_SETOR_NOTIFICADO_3, " +
                                "         PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_3) IE_RESPOSTA_SETOR_3, " +
                                "         DECODE(PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_3), 'S', 'SIM', 'NAO') IE_VERDE_SETOR_3, " +
                                "         CASE WHEN ( (A.CD_GQ_SETOR_3 IS NOT NULL AND A.CD_GQ_SETOR_3 <> 0) AND PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_3) = 'N') THEN 'SIM' " +
                                "         ELSE 'NAO' END IE_AMARELO_SETOR_3, " +
                                "          " +
                                "         A.CD_GQ_SETOR_4, " +
                                "         A.CD_SETOR_NOTIFICADO_4, " +
                                "         PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_4) IE_RESPOSTA_SETOR_4, " +
                                "         DECODE(PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_4), 'S', 'SIM', 'NAO') IE_VERDE_SETOR_4, " +
                                "         CASE WHEN ( (A.CD_GQ_SETOR_4 IS NOT NULL AND A.CD_GQ_SETOR_4 <> 0) AND PERI_NOTIF_SE_SETOR_RESPOSTA_F(ID_NOTIFICACAO, CD_GQ_SETOR_4) = 'N') THEN 'SIM' " +
                                "         ELSE 'NAO' END IE_AMARELO_SETOR_4, " +
                                "          " +
                                "         PERI_NOTIF_OBTER_DESC_SETOR_F( A.CD_SETOR_NOTIFICANTE ) CD_SETOR_NOTIFICANTE,   " +
                                "          " +
                                "         A.CD_PROCEDENTE,             " +
                                "         A.IE_GQ_REUNIAO, " +
                                "         A.CD_ESTABELECIMENTO, " +
                                "         RTRIM(TO_CHAR(SUBSTR(A.NR_NOTIFICACAO, 5, 9), 'FM999999999999990.99'), '.') NR_NOTIFICACAO, " +
                                "                " +
                                "          " +
                                "         CASE " +
                                "         WHEN A.IE_GQ_RISCO = 'S' THEN " +
                                "         'Circunstâncias de Risco' " +
                                "         WHEN A.IE_GQ_MISS = 'S' THEN " +
                                "         'NEAR MISS' " +
                                "         WHEN A.IE_GQ_SEM_DANO = 'S' THEN " +
                                "         'Evento SEM dano' " +
                                "         WHEN A.IE_GQ_DANOLEVE = 'S' THEN " +
                                "         'Evento Adverso Dano Leve' " +
                                "         WHEN A.IE_GQ_DANO_MODERADO = 'S' THEN " +
                                "         'Evento Adverso Dano Moderado' " +
                                "         WHEN A.IE_GQ_DANO_GRAVE = 'S' THEN " +
                                "         'Evento Adverso Dano Grave' " +
                                "         WHEN A.IE_GQ_OBITO = 'S' THEN " +
                                "         'Evento Adverso Óbito' " +
                                "         ELSE " +
                                "         '' " +
                                "         END CASE_CLASSIFICACAO " +
                                "          " +
                                "       FROM PERI_NOTIFICACAO A " +
                                "       WHERE A.IE_SITUACAO = 'A' " +                                
                                " 		AND    CD_ESTABELECIMENTO = '" + CdEstabelecimento + "' ";

                if (Filtro != string.Empty)
                {
                    sql += " AND (Upper(DS_DESCRICAO_EVENTO)LIKE '%" + Filtro.ToUpper() + "%') ";
                    //sql += " AND ((DS_DESCRICAO_EVENTO LIKE '%" + Filtro.ToUpper() + "%') OR (DS_DESCRICAO_EVENTO LIKE '%" + Filtro.ToLower() + "%')) ";

                }
                if (this.dl_setor_notificante.SelectedIndex > 0)
                {
                    sql += "AND A.CD_SETOR_NOTIFICANTE = " + Convert.ToInt32(this.dl_setor_notificante.SelectedValue.ToString()) + " ";
                }

                if (this.ch_Reuniao.Checked == true)
                {
                    sql += "AND A.IE_GQ_REUNIAO = 'S'";
                }								                

                if (this.dl_setor_notificado.SelectedIndex > 0)
                {
                    sql += " AND ((A.CD_GQ_SETOR_1  = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + ")" +
                            " OR (A.CD_GQ_SETOR_2   = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + ")" +
                            " OR  (A.CD_GQ_SETOR_3  = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + ")" +
                            " OR (A.CD_GQ_SETOR_4   = " + Convert.ToInt32(this.dl_setor_notificado.SelectedValue.ToString()) + "))";
                }

                if (Convert.ToString(this.dt_ini_incidente.Text.ToString()) != string.Empty)
                {
                    if (Convert.ToString(this.dt_fim_incidente.Text.ToString()) != string.Empty)
                    {                        
                        sql += " AND TRUNC(A.DT_INCIDENTE_EVENTO) BETWEEN TO_DATE('" + this.dt_ini_incidente.Text.ToString() + "','DD/MM/YYYY') AND FIM_DIA(TO_DATE('" + this.dt_fim_incidente.Text.ToString() + "','DD/MM/YYYY'))";                        
                    }
                }

                if (Convert.ToString(this.dt_ini_incidente.Text.ToString()) == string.Empty ||
                    Convert.ToString(this.dt_fim_incidente.Text.ToString()) == string.Empty)
                {
                    if (Convert.ToString(this.tx_dt_ini.Text.ToString()) != string.Empty)
                    {
                        if (Convert.ToString(this.tx_dt_fim.Text.ToString()) != string.Empty)
                        {
                            sql += " AND TRUNC(A.DT_INCLUSAO) BETWEEN TO_DATE('" + this.tx_dt_ini.Text.ToString() + "','DD/MM/YYYY') AND FIM_DIA(TO_DATE('" + this.tx_dt_fim.Text.ToString() + "','DD/MM/YYYY'))";
                        }
                    }
                }

                sql += " ) X ";

                if (this.dl_classificacao.SelectedIndex > 0) 
                {
                    if (this.dl_classificacao.SelectedItem.ToString() != "T")
                    {
                        sql += " WHERE  X.CASE_CLASSIFICACAO = '" + this.dl_classificacao.SelectedValue.ToString() + "' ";
                    }
                }


                sql += "ORDER BY " + Ordenacao + " ";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);

                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                this.GridViewData.DataSource = dtdados;
                this.GridViewData.DataBind();

                /*- Mostrar Icone de Anexo -*/
                foreach (GridViewRow row in GridViewData.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        if (row.FindControl("HiddenFieldDifferentUsers") is HiddenField theHiddenField)
                        {
                            string subPath = "/Notificacoes_Docs/" + theHiddenField.Value;
                            bool exists = System.IO.Directory.Exists(@"\\2k12r2-fs01\GrupoPerinatal\DOCS\TASY\Qualidade_Notificacao\" + subPath);
                            if (!exists)
                            {
                                row.Cells[16].FindControl("bt_anexo").Visible = false;
                            }
                        }
                    }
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

        }

        protected void bt_pesquisar_Click(object sender, EventArgs e)
        {
            try
            {

                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "18 DESC NULLS LAST, 5");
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
                    this.tx_pesquisa.Text = string.Empty;
                    this.dl_setor_notificante.SelectedIndex = 0;
                    this.dl_setor_notificado.SelectedIndex = 0;
                    this.dl_classificacao.SelectedIndex = 0;
                    this.dt_ini_incidente.Text = string.Empty;
                    this.dt_fim_incidente.Text = string.Empty;
                    this.ch_Reuniao.Checked = false;
                    DateTime DtAnterior = DateTime.Today;
                    DtAnterior = DtAnterior.AddDays(-32);

                    this.tx_dt_ini.Text = DtAnterior.Day.ToString().PadLeft(2, '0') + "/" +
                                          DtAnterior.Month.ToString().PadLeft(2, '0') + "/" + DtAnterior.Year.ToString();
                    this.tx_dt_fim.Text = DateTime.Now.Day.ToString().PadLeft(2, '0') + "/" +
                                          DateTime.Now.Month.ToString().PadLeft(2, '0') + "/" + DateTime.Now.Year;
                    this.Carrega_Grid(string.Empty, "TO_NUMBER( NR_NOTIFICACAO ) DESC, X.CD_PROCEDENTE");
                    
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        protected void ButtonDelete_Click(object sender, EventArgs e)
        {           
        }

        protected void bt_novo_Click(object sender, EventArgs e)
        {
            
        }

        protected void GridViewData_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void GridViewData_SelectedIndexChanged1(object sender, EventArgs e)
        {
        }

        protected void bt_visualizar_Click(object sender, EventArgs e) // VERIFICAR
        {
            var Notificacao = ((ImageButton)sender).CommandArgument;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                            "window.open('Ql_Notificacao_Relatorio.aspx?ID_NOTIFICACAO=" + Notificacao + "');", true);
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
            //this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "19, 5");
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "X.CD_PROCEDENTE, TO_NUMBER( NR_NOTIFICACAO )");
            updateBts(sender, e);
        }

        protected void bt_Procedente_down_Click(object sender, EventArgs e)
        {            
            //this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "19 DESC NULLS LAST, 5");
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "X.CD_PROCEDENTE DESC NULLS LAST, TO_NUMBER( NR_NOTIFICACAO )");
            updateBts(sender, e);
        }

        protected void bt_Notificacao_up_Click(object sender, EventArgs e)
        {                       
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "TO_NUMBER( NR_NOTIFICACAO ) DESC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Notificacao_down_Click(object sender, EventArgs e)
        {            
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "TO_NUMBER( NR_NOTIFICACAO ) ASC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificado_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICADO DESC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificado_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICADO ASC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificante_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICANTE DESC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Setor_Notificante_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CD_SETOR_NOTIFICANTE ASC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Classificacao_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CASE_CLASSIFICACAO DESC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        protected void bt_Classificacao_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "CASE_CLASSIFICACAO ASC, X.CD_PROCEDENTE");
            updateBts(sender, e);
        }

        private void CarregaComboResposta()
        {            
        }

        /// <summary>
        ///  TESTE
        ///  
        /// </summary>
        protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    // #33FF00 verde
            //    //#ff0000 red
            //    string valor1 = DataBinder.Eval(e.Row.DataItem, "IE_RESPOSTA_SETOR_1").ToString();
            //    string valor2 = DataBinder.Eval(e.Row.DataItem, "IE_RESPOSTA_SETOR_2").ToString();
            //    string valor3 = DataBinder.Eval(e.Row.DataItem, "IE_RESPOSTA_SETOR_3").ToString();
            //    string valor4 = DataBinder.Eval(e.Row.DataItem, "IE_RESPOSTA_SETOR_4").ToString();

            //    if (valor1 == "S")
            //    {
            //        e.Row.Cells[6].BackColor = ColorTranslator.FromHtml("#33FF00");
            //    }
            //    else {
            //        e.Row.Cells[6].BackColor = ColorTranslator.FromHtml("#ff0000");
            //    }
            //    if (valor2 == "S")
            //    {
            //        e.Row.Cells[7].BackColor = ColorTranslator.FromHtml("#33FF00");
            //    }
            //    else
            //    {
            //        e.Row.Cells[7].BackColor = ColorTranslator.FromHtml("#ff0000");
            //    }
            //    if (valor3 == "S")
            //    {
            //        e.Row.Cells[8].BackColor = ColorTranslator.FromHtml("#33FF00");
            //    }
            //    else
            //    {
            //        e.Row.Cells[8].BackColor = ColorTranslator.FromHtml("#ff0000");
            //    }
            
            //}
        }

        protected bool ShowHideButton()
        {
            if (((Usuario)Session["Usuario"]).Nivel_Permissao == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        protected void dl_setor_notificado_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void dl_setor_notificante_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}