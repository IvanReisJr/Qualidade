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
    public partial class Ql_Notificacao_Lista_DQ_Conduta : System.Web.UI.Page
    {
        private int uid;
        private int cd_setor;
        private string ds_login;
        string CdEstabelecimento;
        private string ReturnPegaSetor;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (((Usuario)Session["Usuario"]) != null)
            {

                /*--- PEGAR SETOR DO USUARIO LOGADO DA TABELA --*/
                //cd_setor = ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento;
                CdEstabelecimento = Convert.ToString(Session["cd_estabelecimento"]);
                ds_login = ((Usuario)Session["Usuario"]).Login;
                ReturnPegaSetor = this.PegaSetor(ds_login);
                

                /* Para carregar o grid somente na primeira vez que a página for carregada */
                if (!this.IsPostBack)
                {
                    this.Carrega_Grid(string.Empty, "2 DESC NULLS LAST,X.DT_DESVIO DESC");                    
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Menu.aspx')", true);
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
                string sql = " SELECT  " +
                                " decode(CD_SETOR_NOTIFICADO,0,'X',null,'X',  " +
                                "  ( SELECT NVL(MAX('S'), 'N')   " +
                                "      FROM    PERI_NOTIFICACAO_DESVIOQ PN " +
                                "               , (   " +
                                "                  SELECT PND.ID_DESVIOCONDUTA ID_RESPOSTA, PND.ID_DESVIOQ, 'D' IE_TIPO   " +
                                "                         FROM PERI_NOTIFICACAO_DESVIOCONDUTA PND                " +
                                "                 ) VISAO   " +
                                "      WHERE PN.ID_DESVIOQ = VISAO.ID_DESVIOQ   " +
                                "      AND   PN.ID_DESVIOQ = X.ID_DESVIOQ        " +
                                "  )) IE_RESPOSTA_SETOR_1   " +
                                "    " +
                                "  , X.*  " +
                                "     " +
                                "  FROM (  " +
                                "  SELECT  " +
                                " A.ID_DESVIOQ,  " +
                                " A.CD_ESTABELECIMENTO,  " +
                                " A.CD_SETOR_NOTIFICADO,  " +
                                " DECODE(A.CD_SETOR_NOTIFICADO,   " +
                                "         '',(SELECT C.DS_NOTIFICACAO_SETOR   " +
                                "                    FROM PERI_NOTIFICACAO_SETOR C   " +
                                "                    WHERE C.ID_NOTIFICACAO_SETOR =   " +
                                "                    CD_SETOR_NOTIFICADO),   " +
                                "         '-1', (SELECT C.DS_NOTIFICACAO_SETOR   " +
                                "                    FROM PERI_NOTIFICACAO_SETOR C   " +
                                "                    WHERE C.ID_NOTIFICACAO_SETOR =   " +
                                "                    CD_SETOR_NOTIFICADO),   " +
                                "         (SELECT C.DS_NOTIFICACAO_SETOR   " +
                                "            FROM PERI_NOTIFICACAO_SETOR C   " +
                                "            WHERE C.ID_NOTIFICACAO_SETOR =   " +
                                "            A.CD_SETOR_NOTIFICADO)  " +
                                "       ) DS_SETOR_NOTIFICADO,   " +
                                "   " +
                                " A.IE_LOCAL,  " +
                                " A.IE_TIPO,  " +
                                " DECODE(A.IE_TIPO,'1','Queixa Técnica','2','Reação Adversa') DS_TIPO, " +
                                " A.DT_DESVIO DT_DESVIO_UP_DOWN, " +
                                " TO_CHAR(A.DT_DESVIO, 'DD/MM/YYYY') DT_DESVIO,  " +
                                " A.IE_REINCIDENTE,  " +
                                " A.IE_CLASSIFICACAO,  " +
                                " DECODE(A.IE_CLASSIFICACAO,'1','Medicamento','2','Produto para Saúde','3','Saneante','4','Cosmético','5','Equipamento médicos hospitalares','6','Material') DS_IE_CLASSIFICACAO, " +
                                " A.DS_MATERIAL_NOME,  " +
                                " A.DS_MATERIAL_MARCA,  " +
                                " A.DS_MATERIAL_LOTE,  " +
                                " TO_CHAR(A.DT_MATERIAL_FABRICACAO, 'DD/MM/YYYY') DT_MATERIAL_FABRICACAO,   " +
                                " TO_CHAR(A.DT_MATERIAL_VALIDADE, 'DD/MM/YYYY') DT_MATERIAL_VALIDADE,   " +
                                " A.DS_EQUIPAMENTO_NOME,  " +
                                " A.DS_EQUIPAMENTO_MARCA,  " +
                                " A.DS_EQUIPAMENTO_MODELO,  " +
                                " A.DS_EQUIPAMENTO_SERIE,  " +
                                " A.DS_EQUIPAMENTO_TAG,  " +
                                " A.IE_FALHA,  " +
                                " A.DS_MEDICAMENTO_NOME,  " +
                                " A.DS_MEDICAMENTO_DOSE,  " +
                                " A.DS_MEDICAMENTO_VIA,  " +
                                " A.DS_MEDICAMENTO_FABRICANTE,  " +
                                " A.DS_MEDICAMENTO_LOTE,  " +
                                " TO_CHAR(A.DT_MEDICAMENTO_VALIDADE, 'DD/MM/YYYY') DT_MEDICAMENTO_VALIDADE,   " +
                                " A.DS_MEDICAMENTO_PRESCRICAO,  " +
                                " A.DS_DESCRICAO,  " +
                                " A.NR_ATENDIMENTO,  " +
                                " SUBSTR(OBTER_NOME_PACIENTE(A.NR_ATENDIMENTO), 1, 280) DS_NOME, " +
                                " A.DT_INCLUSAO DT_INCLUSAO_UP_DOWN, " +
                                " TO_CHAR(A.DT_INCLUSAO, 'DD/MM/YYYY') DT_INCLUSAO, " +
                                " A.CD_SETOR_A_NOTIFICAR, " +
                                " RTRIM(TO_CHAR( SUBSTR(A.NR_DESVIOQ, 5, 9) , 'FM999999999999990.99'), '.') NR_DESVIOQ, " +
                                " CASE A.IE_PROCEDENTE " +
                                " WHEN 'S' THEN 'Sim' " +
                                " WHEN 'N' THEN 'Não' " +
                                " ELSE ' ' END DS_VALIDADO, " +
                                " A.IE_PROCEDENTE " +
                                "                 " +
                                " FROM PERI_NOTIFICACAO_DESVIOQ A   " +
                                " WHERE A.IE_SITUACAO = 'A'  " +
                                " AND A.CD_SETOR_A_NOTIFICAR IN (    " +
                                " (SELECT REGEXP_SUBSTR('" + ReturnPegaSetor + "', '[^,]+', 1, LEVEL) FROM DUAL " +
                                " CONNECT BY REGEXP_SUBSTR('" + ReturnPegaSetor + "', '[^,]+', 1, LEVEL) IS NOT NULL)) " +
                                " AND A.CD_ESTABELECIMENTO = '" + CdEstabelecimento + "' " +
                                " ";
                                //" AND A.IE_PROCEDENTE = 'S' " ;
                                

                if (Filtro != string.Empty)
                {
                    sql += " AND substr(upper(obter_nome_paciente(a.NR_ATENDIMENTO)), 1, 280) LIKE '%"
                           + Filtro.ToUpper() + "%' ";
                }

                sql += " ) X ";
                sql += "ORDER BY " + Ordenacao + " ";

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

                    this.Carrega_Grid(string.Empty, "18 DESC NULLS LAST, 5");
                    this.tx_pesquisa.Text = string.Empty;
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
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

        protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // #33FF00 verde
                //#ff0000 red
                string valor1 = DataBinder.Eval(e.Row.DataItem, "IE_RESPOSTA_SETOR_1").ToString();

                if (valor1 == "S")
                {
                    e.Row.Cells[6].BackColor = ColorTranslator.FromHtml("#33FF00");
                }
                else
                {
                    e.Row.Cells[8].BackColor = ColorTranslator.FromHtml("#ff0000");
                }

            }
        }

        protected void bt_visualizar_Click(object sender, EventArgs e) // VERIFICAR
        {
            //var Notificacao = ((ImageButton)sender).CommandArgument;            
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
            //                   "window.open('Ql_Notificacao_DQ_Conduta.aspx?ID_NOTIFICACAO=" + Notificacao + "');", true);
        }

        protected void bt_visualizar_2_Click(object sender, EventArgs e) // VERIFICAR
        {
            string id_notif;
            string id_setor;

            id_notif = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0];
            id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];


            var Notificacao = ((ImageButton)sender).CommandArgument;

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect",
                               "window.open('Ql_Notificacao_Rel_Desvio_Qualidade.aspx?id=" + id_notif + "&setor=" + id_setor + "');", true);           

        }

        protected void bt_editar_Click(object sender, ImageClickEventArgs e)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            string id_notif;
            string id_setor;

            id_notif = ((ImageButton)sender).CommandArgument.ToString().Split(';')[0];
            id_setor = ((ImageButton)sender).CommandArgument.ToString().Split(';')[1];

            try
            {
                conn.Open();

                string sql2 =
                " SELECT PND.* " +
                " FROM  " +
                " PERI_NOTIFICACAO_DESVIOQ PND " +
                " WHERE 1=1 AND PND.ID_DESVIOQ = " + id_notif + "";
                //" WHERE 1=1 AND PND.ID_DESVIOQ = " + ((ImageButton)sender).CommandArgument;

                OleDbCommand comm = new OleDbCommand(sql2, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                comm.ExecuteNonQuery();

                /* ----- Verifica qual Plano de Ação chamar, de acordo com as informações gravadas  ------ */
                /* Opção (x) Medicamento    #1 Rd_Classificacao
                 * e     (x) Reação adversa #2 - Rd_Tipo 
                 * deverá ter a resposta da segunda 
                 * parte do formulário + algoritmo de Naranjo
                 * */

                /* IE_CLASSIFICACAO,'1','Medicamento' */
                if (dtdados.Rows[0]["IE_CLASSIFICACAO"].ToString() == "1" && dtdados.Rows[0]["IE_TIPO"].ToString() == "2")
                {
                    /* CD_SETOR_NOTIFICADO = 50 UTI Neonatal*/
                    if (dtdados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString() == "50")
                    {
                        //Response.Redirect("Ql_Notificacao_Farmaco_UtiNeo.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                        Response.Redirect("Ql_Notificacao_Farmaco_UtiNeo.aspx?id=" + id_notif + "&setor=" + id_setor);
                    }
                    else
                    {
                        //Response.Redirect("Ql_Notificacao_DQ_Conduta_Naranjo.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                        Response.Redirect("Ql_Notificacao_DQ_Conduta_Naranjo.aspx?id=" + id_notif + "&setor=" + id_setor);
                    }
                }
                else
                {
                    //Response.Redirect("Ql_Notificacao_DQ_Conduta.aspx?id=" + ((ImageButton)sender).CommandArgument, false);
                    Response.Redirect("Ql_Notificacao_DQ_Conduta.aspx?id=" + id_notif + "&setor=" + id_setor);
                }


            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao carregar o Desvio de Qualidade!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        private string PegaSetor(string ds_login)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT  " +
                            " PERI_LISTAGG(US.ID_NOTIFICACAO_SETOR) ID_NOTIFICACAO_SETOR   " +                            
                            " FROM PERI_NOTIFICACAO_USU_SETOR US " +
                            " WHERE 1 = 1 " +
                            " AND IE_SITUACAO = 'A'" +
                            " AND US.DS_LOGIN =  '" + ds_login + "'" + 
                            " AND US.CD_ESTABELECIMENTO = " + CdEstabelecimento + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaSetor = dtdados.Rows[0]["ID_NOTIFICACAO_SETOR"].ToString();
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            return ReturnPegaSetor;
        }

        protected bool ShowHideButton()
        {
            if (((Usuario)Session["Usuario"]).Nivel_Permissao == 3)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        protected void bt_Notificacao_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "2, 2");
            updateBts(sender, e);
        }

        protected void bt_Notificacao_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "2 DESC NULLS LAST, 2");
            updateBts(sender, e);
        }

        protected void bt_Dt_Desvio_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_DESVIO_UP_DOWN DESC,2 DESC");
            updateBts(sender, e);
        }

        protected void bt_Dt_Desvio_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_DESVIO_UP_DOWN ASC,2 ASC");
            updateBts(sender, e);
        }

        protected void bt_Dt_Inclusao_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCLUSAO_UP_DOWN DESC,2 ASC");
            updateBts(sender, e);
        }

        protected void bt_Dt_Inclusao_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DT_INCLUSAO_UP_DOWN ASC,2 DESC");
            updateBts(sender, e);
        }

        protected void bt_Ds_Tipo_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DS_TIPO DESC NULLS LAST, 2");
            updateBts(sender, e);
        }

        protected void bt_Ds_Tipo_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DS_TIPO ASC, 2");
            updateBts(sender, e);
        }

        protected void bt_Classificacao_up_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DS_IE_CLASSIFICACAO DESC, 2");
            updateBts(sender, e);
        }

        protected void bt_Classificacao_down_Click(object sender, EventArgs e)
        {
            this.Carrega_Grid(this.tx_pesquisa.Text.Trim(), "DS_IE_CLASSIFICACAO ASC, 2");
            updateBts(sender, e);
        }
    }
}