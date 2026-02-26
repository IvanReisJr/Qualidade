using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_DQ_Conduta : System.Web.UI.Page
    {
        private int uid;
        private int usetor;
        private string cd_estabelecimento_p;
        private string Nr_Seq_Conduta;
        private char ExisteConduta;
        private int ReturnPegaIdConduta;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Literal_Titulo.Text = "Uso exclusivo da Comissão de Padronização";
            this.Literal_Conduta.Text = "Conduta Imediata";

            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);


            ExisteConduta = this.VerificaConduta(uid);
            ReturnPegaIdConduta = this.PegaIdConduta(uid);

            if (!this.IsPostBack)
            {
                //ExisteConduta = this.VerificaConduta(uid);
                //ReturnPegaIdConduta = this.PegaIdConduta(uid);

                if (this.ExisteConduta == 'S')
                {
                    this.CarregaDadosEdicao(uid);
                    this.bt_enviar.Text = "Editar";
                }
                else
                {
                    this.bt_enviar.Text = "Cadastrar";
                }
            }
        }

        private void CarregaDadosEdicao(int uid)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT C.ID_DESVIOCONDUTA, " +
                                " C.ID_DESVIOQ, " +
                                " C.CD_SETOR_NOTIFICADO, " +
                                " TO_CHAR(C.DT_RECEBIMENTO, 'DD/MM/YYYY') DT_RECEBIMENTO, " +
                                " C.IE_ANALISE, " +
                                " TO_CHAR(C.DT_ANALISE, 'DD/MM/YYYY') DT_ANALISE, " +
                                " C.IE_DISTRIBUIDOR, " +
                                " TO_CHAR(C.DT_DISTRIBUIDOR, 'DD/MM/YYYY') DT_DISTRIBUIDOR, " +
                                " C.DS_DISTRIBUIDOR_NOME, " +
                                " C.IE_ANVISA, " +
                                " TO_CHAR(C.DT_ANVISA, 'DD/MM/YYYY') DT_ANVISA, " +
                                " C.IE_RECOLHIMENTO, " +
                                " C.IE_REC_PERINATAL, " +
                                " C.IE_REC_FORNECEDOR, " +
                                " C.IE_REC_ANVISA, " +
                                " C.DS_QUANTIDADE, " +
                                " C.IE_ANALISE_LAB, " +
                                " C.DS_ANALISE_LAB, " +
                                " C.DS_DESFECHO " +
                                " FROM   PERI_NOTIFICACAO_DESVIOCONDUTA C " +
                                " WHERE  C.IE_SITUACAO = 'A' " +
                                " AND C.ID_DESVIOQ = " + this.uid +
                                " AND C.CD_ESTABELECIMENTO    = " + cd_estabelecimento_p + " "; 


                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.Dt_Recebimento.Text = dtdados.Rows[0]["DT_RECEBIMENTO"].ToString();
                    this.Ch_Analise.Checked = (dtdados.Rows[0]["IE_ANALISE"].ToString().ToUpper() == "S") ? true : false;
                    this.Dt_Analise.Text = dtdados.Rows[0]["DT_ANALISE"].ToString();
                    this.Ch_distribuidor.Checked = (dtdados.Rows[0]["IE_DISTRIBUIDOR"].ToString().ToUpper() == "S") ? true : false;
                    this.Dt_distribuidor.Text = dtdados.Rows[0]["DT_DISTRIBUIDOR"].ToString();
                    this.Tx_distribuidor_nome.Text = dtdados.Rows[0]["DS_DISTRIBUIDOR_NOME"].ToString();
                    this.Ch_Anvisa.Checked = (dtdados.Rows[0]["IE_ANVISA"].ToString().ToUpper() == "S") ? true : false;
                    this.Dt_Anvisa.Text = dtdados.Rows[0]["DT_ANVISA"].ToString();
                    this.Ch_Recolhimento.Checked = (dtdados.Rows[0]["IE_RECOLHIMENTO"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_Rec_Perinatal.Checked = (dtdados.Rows[0]["IE_REC_PERINATAL"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_Rec_Fornecedor.Checked = (dtdados.Rows[0]["IE_REC_FORNECEDOR"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_Rec_Anvisa.Checked = (dtdados.Rows[0]["IE_REC_ANVISA"].ToString().ToUpper() == "S") ? true : false;
                    this.Tx_Quantidade.Text = dtdados.Rows[0]["DS_QUANTIDADE"].ToString();
                    this.Ch_Analise_Lab.Checked = (dtdados.Rows[0]["IE_ANALISE_LAB"].ToString().ToUpper() == "S") ? true : false;
                    this.Tx_Analise_Lab.Text = dtdados.Rows[0]["DS_ANALISE_LAB"].ToString();
                    this.Tx_Desfecho.Text = dtdados.Rows[0]["DS_DESFECHO"].ToString();
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
             try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    if (this.ValidaForm())
                    {
                        if (this.ExisteConduta == 'S')
                        {
                            this.Update();
                            UtilClasse.Mensagem(this, "Dados atualizados com sucesso!", null);
                        }
                        else
                        {
                            this.Salvar();
                            UtilClasse.Mensagem(this, "Dados arquivados com sucesso!", null);
                        }

                        Response.Redirect("Ql_Notificacao_Lista_DQ_Conduta.aspx");
                    }
                    else
                    {
                        UtilClasse.Mensagem(this, "Formulário possui campos inválidos!", null);
                    }                
                }
            }
             catch
             {
                 Response.Redirect("Ql_Notificacao_Expirado.aspx");
             }	
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    Response.Redirect("Ql_Notificacao_Lista_DQ_Conduta.aspx");
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }

        }

        private bool ValidaForm()
        {
            bool ResultadoValida = true;
            return ResultadoValida;
        }

        private char VerificaConduta(int uid)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_DESVIOCONDUTA,x.ID_DESVIOQ" +
                            " from PERI_NOTIFICACAO_DESVIOCONDUTA X " +
                            " where 1=1  " +
                            " AND x.ID_DESVIOQ = " + this.uid + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.ExisteConduta = 'S';
                }
                else
                {
                    this.ExisteConduta = 'N';
                }

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }

            return ExisteConduta;

        }

        private void Update()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_DESVIOCONDUTA SET" +
                                    " DT_RECEBIMENTO 	        = (TO_DATE('" + this.Dt_Recebimento.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                    " IE_ANALISE 	            = " + Convert.ToString(this.Ch_Analise.Checked ? "'S'" : "'N'") + ", " +
                                    " DT_ANALISE 	            = (TO_DATE('" + this.Dt_Analise.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                    " IE_DISTRIBUIDOR 	        = " + Convert.ToString(this.Ch_distribuidor.Checked ? "'S'" : "'N'") + ", " +
                                    " DT_DISTRIBUIDOR	        = (TO_DATE('" + this.Dt_distribuidor.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                    " DS_DISTRIBUIDOR_NOME	    = '" + this.Tx_distribuidor_nome.Text.ToString() + "', " +
                                    " IE_ANVISA 	            = " + Convert.ToString(this.Ch_Anvisa.Checked ? "'S'" : "'N'") + ", " +
                                    " DT_ANVISA	                = (TO_DATE('" + this.Dt_Anvisa.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                    " IE_RECOLHIMENTO 	        = " + Convert.ToString(this.Ch_Recolhimento.Checked ? "'S'" : "'N'") + ", " +
                                    " IE_REC_PERINATAL 	        = " + Convert.ToString(this.Ch_Rec_Perinatal.Checked ? "'S'" : "'N'") + ", " +
                                    " IE_REC_FORNECEDOR 	    = " + Convert.ToString(this.Ch_Rec_Fornecedor.Checked ? "'S'" : "'N'") + ", " +
                                    " IE_REC_ANVISA 	        = " + Convert.ToString(this.Ch_Rec_Anvisa.Checked ? "'S'" : "'N'") + ", " +
                                    " DS_QUANTIDADE	           = '" + this.Tx_Quantidade.Text.ToString() + "', " +
                                    " IE_ANALISE_LAB	        = " + Convert.ToString(this.Ch_Analise_Lab.Checked ? "'S'" : "'N'") + ", " +
                                    " DS_ANALISE_LAB	        = '" + this.Tx_Analise_Lab.Text.ToString() + "', " +
                                    " DS_DESFECHO	            = '" + this.Tx_Desfecho.Text.ToString() + "', " +
                                    " ie_situacao			    = 'A', " +
                                    " DT_ALTERACAO              = SYSDATE, " +
                                    " ID_USU_ALTERACAO	        = " + ((Usuario)Session["Usuario"]).Id + "," +
                                    //" CD_SETOR_NOTIFICADO       = " + ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento +
                                    " CD_SETOR_NOTIFICADO		= " + this.usetor + 
                                    " WHERE 1=1 " +
                                    " AND ID_DESVIOQ            = " + this.uid +
                                    " AND CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                                    " AND ID_DESVIOCONDUTA      = " + ReturnPegaIdConduta + "";

                OleDbCommand comm_sqlUpdate = new OleDbCommand(sqlUpdate, conn);
                comm_sqlUpdate.ExecuteNonQuery();
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao Atualizar os Dados!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }

        }

        private void Salvar()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                Int32 IdCondutaNew;

                string sqlproximo = "SELECT NVL(MAX(ID_DESVIOCONDUTA),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_DESVIOCONDUTA";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdCondutaNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_DESVIOCONDUTA " +
                                    " (ID_DESVIOCONDUTA " +
                                    " ,ID_DESVIOQ " +
                                    " ,CD_SETOR_NOTIFICADO " +
                                    " ,DT_RECEBIMENTO " +
                                    " ,IE_ANALISE " +
                                    " ,DT_ANALISE " +
                                    " ,IE_DISTRIBUIDOR " +
                                    " ,DT_DISTRIBUIDOR " +
                                    " ,DS_DISTRIBUIDOR_NOME " +
                                    " ,IE_ANVISA " +
                                    " ,DT_ANVISA " +
                                    " ,IE_RECOLHIMENTO " +
                                    " ,IE_REC_PERINATAL " +
                                    " ,IE_REC_FORNECEDOR " +
                                    " ,IE_REC_ANVISA " +
                                    " ,DS_QUANTIDADE " +
                                    " ,IE_ANALISE_LAB " +
                                    " ,DS_ANALISE_LAB " +
                                    " ,DS_DESFECHO " +
                                    " ,IE_SITUACAO " +
                                    " ,DT_INCLUSAO " +
                                    " ,ID_USU_INCLUSAO " +
                                    " ,DT_ALTERACAO " +
                                    " ,ID_USU_ALTERACAO " +
                                    " ,DT_EXCLUSAO " +
                                    " ,ID_USU_EXCLUSAO " +
                                    " ,CD_ESTABELECIMENTO)" +
                                    " VALUES("
                                    + IdCondutaNew + ", " +
                                    "" + this.uid + ", " +
                                    //((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                    this.usetor + ", " +
                                    /*---Uso exclusivo da Comissão de Padronização ----*/
                                    " (TO_DATE('" + this.Dt_Recebimento.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "" + Convert.ToString(this.Ch_Analise.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_Analise.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "" + Convert.ToString(this.Ch_distribuidor.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_distribuidor.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "'" + this.Tx_distribuidor_nome.Text.ToString() + "', " +
                                    "" + Convert.ToString(this.Ch_Anvisa.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_Anvisa.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "" + Convert.ToString(this.Ch_Recolhimento.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_Rec_Perinatal.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_Rec_Fornecedor.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_Rec_Anvisa.Checked ? "'S'" : "'N'") + ", " +
                                    "'" + this.Tx_Quantidade.Text.ToString() + "', " +
                                    "" + Convert.ToString(this.Ch_Analise_Lab.Checked ? "'S'" : "'N'") + ", " +
                                    "'" + this.Tx_Analise_Lab.Text.ToString() + "', " +
                                    "'" + this.Tx_Desfecho.Text.ToString() + "', " +
                                    /*-------*/
                                    "'A'," +
                                    "SYSDATE, "
                                    + ((Usuario)Session["Usuario"]).Id +
                                    ",NULL,NULL,NULL,NULL," +
                                    cd_estabelecimento_p + ")";	

                OleDbCommand comm_sqltab02 = new OleDbCommand(sqltab02, conn);
                comm_sqltab02.ExecuteNonQuery();
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao salvar avaliação!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        private int PegaIdConduta(int uid)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                /*            PERI_NOTIFICACAO_DESVIOCONDUTA (ID_DESVIOCONDUTA,ID_DESVIOQ)
                 Notificação: PERI_NOTIFICACAO_DESVIOQ       (ID_DESVIOQ)
                 */

                string sql = " SELECT  PND.ID_DESVIOCONDUTA,PND.ID_DESVIOQ " +
                            " FROM " +
                            "         PERI_NOTIFICACAO_DESVIOQ          PNE," +
                            "         PERI_NOTIFICACAO_DESVIOCONDUTA    PND" +
                            " WHERE 1 = 1   " +
                            " AND PNE.ID_DESVIOQ = PND.ID_DESVIOQ" +
                            " AND PND.ID_DESVIOQ = " + this.uid +
                            " AND PND.CD_SETOR_NOTIFICADO =" + this.usetor + "";
                            //" AND PND.CD_SETOR_NOTIFICADO =" +
                            // ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdConduta = Convert.ToInt32(dtdados.Rows[0]["ID_DESVIOCONDUTA"].ToString());
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            return ReturnPegaIdConduta;
        }

        protected void Dt_Recebimento_TextChanged(object sender, EventArgs e)
        {

        }
    }
}