using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_GestaoQualidade : System.Web.UI.Page
    {
        private int uid;
        //private string cd_pessoa_fisica;
        private string Nr_Seq_cd_procedente;
        private int ExisteProcedente;
        private string cd_estabelecimento_p;
        private string estab_p;
        private Boolean UpdateOk = false;
        private string Analista_Laranj_p = "Késia de Souza Melo";


        protected void Page_Load(object sender, EventArgs e)
        {
 
            this.Literal_Titulo.Text = "Uso EXCLUSIVO da GESTÃO DA QUALIDADE";
            //this.LiteralMenu.Text = "Bem vindo! &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp";
            //this.LiteralData.Text = DateTime.Today.ToShortDateString();

            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);


            if (!this.IsPostBack)
            {
                this.CarregaComboSetor();
                this.CarregaDadosEdicao(uid);
                if (this.Rd_Procedente.SelectedIndex == -1) 
                {
                    this.Rd_Procedente.SelectedIndex = 0;                     
                }
            }
        }

        private void CarregaDadosEdicao(int uid)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = "SELECT A.ID_NOTIFICACAO, A.NR_ATENDIMENTO," +
                                            " TO_CHAR(A.DT_INCIDENTE_EVENTO, 'DD/MM/YYYY') dt_data_incidente, " +
                                            " TO_CHAR(A.DT_INCLUSAO, 'DD/MM/YYYY') dt_data_receb_notif, " +
                                            " SUBSTR(obter_nome_paciente(A.NR_ATENDIMENTO), 1, 280) DS_NOME," +
                                            " A.CD_SETOR_NOTIFICADO_1 CD_SETOR_NOTIFICADO_1, " +
                                            " A.CD_SETOR_NOTIFICADO_2 CD_SETOR_NOTIFICADO_2, " +
                                            " A.CD_SETOR_NOTIFICADO_3 CD_SETOR_NOTIFICADO_3, " +
                                            " A.CD_SETOR_NOTIFICADO_4 CD_SETOR_NOTIFICADO_4, " +
                                            " ie_gq_reuniao,ie_gq_risco,ie_gq_miss,ie_gq_sem_dano,ie_gq_adverso, " +
                                            " ie_gq_danoleve,ie_gq_dano_moderado,ie_gq_dano_grave,ie_gq_obito,ie_gq_farmacovigilancia, " +
                                            " ie_gq_tecnovigilancia,ie_gq_hemovigilancia, " +
                                            " cd_gq_setor_1,cd_gq_notificacao_1,cd_gq_setor_2,cd_gq_notificacao_2, " +
                                            " cd_gq_setor_3,cd_gq_notificacao_3, " +
                                            " cd_gq_setor_4,cd_gq_notificacao_4, " +
                                            " ds_gq_classificado, " +
                                            " ie_gq_procedente," +
                                            " ds_gq_nao_procedente," +
                                            " cd_procedente," +
                                            " ie_gq_reab_cir," +
                                            " ie_gq_prazo_resposta " +
                                            " FROM   PERI_NOTIFICACAO A " +
                                            " WHERE  A.IE_SITUACAO = 'A' " +
                                            " AND A.ID_NOTIFICACAO = " + this.uid;
                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    this.TextBox1.Text = dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.TextBox2.Text = dtdados.Rows[0]["ds_nome"].ToString();
                    this.dt_incidente.Text = dtdados.Rows[0]["dt_data_incidente"].ToString();
                    this.dt_recebimento.Text = dtdados.Rows[0]["dt_data_receb_notif"].ToString();


                    int Setor_1 = 0;
                    if (dtdados.Rows[0]["CD_SETOR_NOTIFICADO_1"].ToString() != string.Empty)
                    {
                        Setor_1 = Convert.ToInt32(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_1"].ToString());
                    }

                    int Setor_2 = 0;
                    if (dtdados.Rows[0]["CD_SETOR_NOTIFICADO_2"].ToString() != string.Empty)
                    {
                        Setor_2 = Convert.ToInt32(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_2"].ToString());
                    }

                    int Setor_3 = 0;
                    if (dtdados.Rows[0]["CD_SETOR_NOTIFICADO_3"].ToString() != string.Empty)
                    {
                        Setor_3 = Convert.ToInt32(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_3"].ToString());
                    }

                    int Setor_4 = 0;
                    if (dtdados.Rows[0]["CD_SETOR_NOTIFICADO_4"].ToString() != string.Empty)
                    {
                        Setor_4 = Convert.ToInt32(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_4"].ToString());
                    }

                    int gq_Setor_1 = 0;
                    if (dtdados.Rows[0]["cd_gq_setor_1"].ToString() != string.Empty)
                    {
                        gq_Setor_1 = Convert.ToInt32(dtdados.Rows[0]["cd_gq_setor_1"]);
                    }

                    int gq_Setor_2 = 0;
                    if (dtdados.Rows[0]["cd_gq_setor_2"].ToString() != string.Empty)
                    {
                        gq_Setor_2 = Convert.ToInt32(dtdados.Rows[0]["cd_gq_setor_2"]);
                    }

                    int gq_Setor_3 = 0;
                    if (dtdados.Rows[0]["cd_gq_setor_3"].ToString() != string.Empty)
                    {
                        gq_Setor_3 = Convert.ToInt32(dtdados.Rows[0]["cd_gq_setor_3"]);
                    }

                    int gq_Setor_4 = 0;
                    if (dtdados.Rows[0]["cd_gq_setor_4"].ToString() != string.Empty)
                    {
                        gq_Setor_4 = Convert.ToInt32(dtdados.Rows[0]["cd_gq_setor_4"]);
                    }

                    if (dtdados.Rows[0]["ie_gq_reuniao"].ToString() == "S")
                    {
                        this.ch_Reuniao.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_risco"].ToString() == "S")
                    {
                        this.ch_Risco.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_miss"].ToString() == "S")
                    {
                        this.ch_Miss.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_sem_dano"].ToString() == "S")
                    {
                        this.ch_SemDano.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_adverso"].ToString() == "S")
                    {
                        this.ch_Adverso.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_danoleve"].ToString() == "S")
                    {
                        this.ch_DanoLeve.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_dano_moderado"].ToString() == "S")
                    {
                        this.ch_DanoModerado.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_dano_grave"].ToString() == "S")
                    {
                        this.ch_DanoGrave.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_obito"].ToString() == "S")
                    {
                        this.ch_Obito.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_farmacovigilancia"].ToString() == "S")
                    {
                        this.ch_Farma.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_tecnovigilancia"].ToString() == "S")
                    {
                        this.ch_Tecno.Checked = true;
                    }
                    if (dtdados.Rows[0]["ie_gq_hemovigilancia"].ToString() == "S")
                    {
                        this.ch_Hemo.Checked = true;
                    }

                    if (dtdados.Rows[0]["ie_gq_procedente"].ToString() != "")
                    {
                        this.Rd_Procedente.Items.FindByValue(dtdados.Rows[0]["ie_gq_procedente"].ToString()).Selected = true;
                    }

                    this.tx_nao_procedente.Text = dtdados.Rows[0]["ds_gq_nao_procedente"].ToString();
                    /*-------- Habilita _procedente -------- */
                    if (this.Rd_Procedente.SelectedValue.ToString() == "2")
                    {
                        Label14.Visible = true;
                        tx_nao_procedente.Visible = true;
                    }

                    /*-------- Usa dados do Setor Noficidado Tela 1 -------- */
                    if (Setor_1 != 0
                        && gq_Setor_1 == 0)
                    {
                        this.dl_setor1.SelectedIndex = this.dl_setor1.Items.IndexOf(this.dl_setor1.Items.FindByValue(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_1"].ToString()));
                    }
                    else
                    {
                        this.dl_setor1.SelectedIndex = this.dl_setor1.Items.IndexOf(this.dl_setor1.Items.FindByValue(dtdados.Rows[0]["cd_gq_setor_1"].ToString()));
                    }

                    if (Setor_2 != 0
                        && gq_Setor_2 == 0)
                    {
                        this.dl_setor2.SelectedIndex = this.dl_setor2.Items.IndexOf(this.dl_setor2.Items.FindByValue(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_2"].ToString()));
                    }
                    else
                    {
                        this.dl_setor2.SelectedIndex = this.dl_setor2.Items.IndexOf(this.dl_setor2.Items.FindByValue(dtdados.Rows[0]["cd_gq_setor_2"].ToString()));
                    }

                    if (Setor_3 != 0
                        && gq_Setor_3 == 0)
                    {
                        this.dl_setor3.SelectedIndex = this.dl_setor3.Items.IndexOf(this.dl_setor3.Items.FindByValue(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_3"].ToString()));
                    }
                    else
                    {
                        this.dl_setor3.SelectedIndex = this.dl_setor3.Items.IndexOf(this.dl_setor3.Items.FindByValue(dtdados.Rows[0]["cd_gq_setor_3"].ToString()));
                    }

                    if (Setor_4 != 0
                        && gq_Setor_4 == 0)
                    {
                        this.dl_setor4.SelectedIndex = this.dl_setor4.Items.IndexOf(this.dl_setor4.Items.FindByValue(dtdados.Rows[0]["CD_SETOR_NOTIFICADO_4"].ToString()));
                    }
                    else
                    {
                        this.dl_setor4.SelectedIndex = this.dl_setor4.Items.IndexOf(this.dl_setor4.Items.FindByValue(dtdados.Rows[0]["cd_gq_setor_4"].ToString()));
                    }


                    this.tx_notificacao1.Text = dtdados.Rows[0]["cd_gq_notificacao_1"].ToString();
                    this.tx_notificacao2.Text = dtdados.Rows[0]["cd_gq_notificacao_2"].ToString();
                    this.tx_notificacao3.Text = dtdados.Rows[0]["cd_gq_notificacao_3"].ToString();
                    this.tx_notificacao3.Text = dtdados.Rows[0]["cd_gq_notificacao_4"].ToString();

                    this.tx_classificado.Text = dtdados.Rows[0]["ds_gq_classificado"].ToString();

                    if (cd_estabelecimento_p == "11")
                    {
                        if (dtdados.Rows[0]["ds_gq_classificado"].ToString() == "")
                        {
                            this.tx_classificado.Text = Analista_Laranj_p;
                        }
                    }                   

                    this.dl_prazo_resposta.SelectedIndex = this.dl_prazo_resposta.Items.IndexOf(this.dl_prazo_resposta.Items.FindByValue(dtdados.Rows[0]["ie_gq_prazo_resposta"].ToString()));

                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }

        private void CarregaComboSetor()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT DISTINCT ID_NOTIFICACAO_SETOR CD_SETOR_ATENDIMENTO, DS_NOTIFICACAO_SETOR DS_SETOR_ATENDIMENTO " +
                            " FROM   PERI_NOTIFICACAO_SETOR " +
                            " WHERE  ie_situacao = 'A' " +
                            " ORDER BY DS_SETOR_ATENDIMENTO";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                /* Criar nova linha com a estrutura da tabela (2 colunas) */
                DataRow dr = dtdados.NewRow();
                dr[0] = 0;
                dr[1] = "-- Selecione o Setor --";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);

                this.dl_setor1.DataSource = dtdados;
                this.dl_setor1.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_setor1.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_setor1.DataBind();

                this.dl_setor2.DataSource = dtdados;
                this.dl_setor2.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_setor2.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_setor2.DataBind();

                this.dl_setor3.DataSource = dtdados;
                this.dl_setor3.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_setor3.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_setor3.DataBind();

                this.dl_setor4.DataSource = dtdados;
                this.dl_setor4.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_setor4.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_setor4.DataBind();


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

        protected void Rd_Procedente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Rd_Procedente.SelectedValue.ToString() == "2")
            {
                Label14.Visible = true;
                tx_nao_procedente.Visible = true;
                bt_enviar_Email.Enabled = false;
            }
            else
            {
                Label14.Visible = false;
                tx_nao_procedente.Visible = false;
                bt_enviar_Email.Enabled = true;
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            string IeRetornoOk = "OK";

            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    IeRetornoOk = "S";                   
                }
            }
            catch (Exception Ex)
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }

            if (IeRetornoOk == "S")
            {
                Response.Redirect("Ql_Notificacao_Incidente_Lista.aspx");
            }

        }

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    this.IncluirNotificacao();
                }
                
                if (this.bool_enviar_email.Value == "true")
                {
                    EnviaEmailsParaSetores();
                }

                this.bool_enviar_email.Value = "false";
            }
            catch 
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }				            
        }

        private void IncluirNotificacao()
        {

            if (this.Rd_Procedente.SelectedValue.ToString() == "1" && this.tx_nao_procedente.Text != null)
            {
                this.tx_nao_procedente.Text = null;
            }

            /*-- VERIFICA SE EXISTE NRO PROCEDENTE -- */
            string converter = Convert.ToString(uid);
            Nr_Seq_cd_procedente = this.Verificaprocedente(converter);

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                

                string sql = "UPDATE PERI_NOTIFICACAO SET " +
                            "dt_gq_recebimento_notificacao = (TO_DATE('" + this.dt_recebimento.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')), " +
                            "ie_gq_reuniao          = " + Convert.ToString(this.ch_Reuniao.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_risco            = " + Convert.ToString(this.ch_Risco.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_miss             = " + Convert.ToString(this.ch_Miss.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_sem_dano         = " + Convert.ToString(this.ch_SemDano.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_adverso          = " + Convert.ToString(this.ch_Adverso.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_danoleve         = " + Convert.ToString(this.ch_DanoLeve.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_dano_moderado    = " + Convert.ToString(this.ch_DanoModerado.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_dano_grave       = " + Convert.ToString(this.ch_DanoGrave.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_obito            = " + Convert.ToString(this.ch_Obito.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_farmacovigilancia = " + Convert.ToString(this.ch_Farma.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_tecnovigilancia  = " + Convert.ToString(this.ch_Tecno.Checked ? "'S'" : "'N'") + ", " +
                            "ie_gq_hemovigilancia   = " + Convert.ToString(this.ch_Hemo.Checked ? "'S'" : "'N'") + ", " +
                            "cd_gq_setor_1          = '" + this.dl_setor1.SelectedValue.ToString() + "', " +
                            "cd_setor_notificado_1  = '" + this.dl_setor1.SelectedValue.ToString() + "', " +
                            "cd_gq_notificacao_1    = '" + Convert.ToString(this.tx_notificacao1.Text.Trim()) + "', " +
                            "cd_gq_setor_2          = '" + this.dl_setor2.SelectedValue.ToString() + "', " +
                            "cd_setor_notificado_2  = '" + this.dl_setor2.SelectedValue.ToString() + "', " +
                            "cd_gq_notificacao_2    = '" + Convert.ToString(this.tx_notificacao2.Text.Trim()) + "', " +
                            "cd_gq_setor_3          = '" + this.dl_setor3.SelectedValue.ToString() + "', " +
                            "cd_setor_notificado_3  = '" + this.dl_setor3.SelectedValue.ToString() + "', " +
                            "cd_gq_setor_4          = '" + this.dl_setor4.SelectedValue.ToString() + "', " +
                            "cd_setor_notificado_4  = '" + this.dl_setor4.SelectedValue.ToString() + "', " +
                            "cd_gq_notificacao_3    = '" + Convert.ToString(this.tx_notificacao3.Text.Trim()) + "', " +
                            "cd_gq_notificacao_4    = '" + Convert.ToString(this.tx_notificacao4.Text.Trim()) + "', " +
                            "ds_gq_classificado     = '" + Convert.ToString(this.tx_classificado.Text.Trim()) + "', " +
                            "ie_gq_procedente        = '" + this.Rd_Procedente.SelectedValue.ToString() + "', " +
                            "ds_gq_nao_procedente   = '" + Convert.ToString(this.tx_nao_procedente.Text.Trim()) + "', " +
                            "ie_gq_reab_cir         = 	DECODE('" + this.Rd_Reab_Cirurgica.SelectedValue.ToString() + "','1','S','N'), " +
                            "dt_alteracao           = SYSDATE, " +
                            "cd_procedente          ='" + Nr_Seq_cd_procedente + "'," +
                            " ie_gq_prazo_resposta	= 	DECODE('" + this.dl_prazo_resposta.SelectedValue.ToString() + "','0',NULL,'"
                                                                  + this.dl_prazo_resposta.SelectedValue.ToString() + "'), " +
                            "ID_USU_ALTERACAO       = " + ((Usuario)Session["Usuario"]).Id + " " +
                            "WHERE ID_NOTIFICACAO   = " + this.uid;

                OleDbCommand comm_sql = new OleDbCommand(sql, conn);
                comm_sql.ExecuteNonQuery();
               

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            finally
            {
                UpdateOk = true;
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        private string Verificaprocedente(int uid)
        {
            throw new NotImplementedException();
        }

        protected void bt_enviar_Email_Click(object sender, EventArgs e)
        {
            EnviaEmailsParaSetores();
        }

        private void EnviaEmailsParaSetores()
        {
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    Boolean EnviaEmailOk = false;

                    if (this.dl_setor1.SelectedValue.ToString() != "0")
                    {
                        EnviaEmail(Convert.ToInt32(this.dl_setor1.SelectedValue.ToString()));
                        EnviaEmailOk = true;
                    }

                    if (this.dl_setor2.SelectedValue.ToString() != "0")
                    {
                        EnviaEmail(Convert.ToInt32(this.dl_setor2.SelectedValue.ToString()));
                        EnviaEmailOk = true;
                    }

                    if (this.dl_setor3.SelectedValue.ToString() != "0")
                    {
                        EnviaEmail(Convert.ToInt32(this.dl_setor3.SelectedValue.ToString()));
                        EnviaEmailOk = true;
                    }
                    if (EnviaEmailOk == true)
                    {
                        UtilClasse.Mensagem(this, "Mensagem enviada com sucesso!", null);
                    }

                    if (this.dl_setor4.SelectedValue.ToString() != "0")
                    {
                        EnviaEmail(Convert.ToInt32(this.dl_setor4.SelectedValue.ToString()));
                        EnviaEmailOk = true;
                    }
                    if (EnviaEmailOk == true)
                    {
                        UtilClasse.Mensagem(this, "Mensagem enviada com sucesso!", null);
                    }
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        private void EnviaEmail(int IdSetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                string sql = " SELECT ID_NOTIFICACAO_SETOR " +
                            "        , TESTE " +
                            "        , TRIM(SUBSTR(TESTE, 1, INSTR(TESTE, '#', 1, 1)-1 )) DS_EMAIL_1 " +
                            "        , DECODE (INSTR(TESTE, '#', 1, 2) " +
                            "             , 0 , NULL " +
                            "             , NULL , NULL " +
                            "             , TRIM(SUBSTR(TESTE, (INSTR(TESTE, '#', 1, 1)+1 ), INSTR( SUBSTR(TESTE,(INSTR(TESTE, '#', 1, 1)+1 ),255), '#', 1, 1)-1 ))  " +
                            "          ) DS_EMAIL_2 " +
                            "        , DECODE (INSTR(TESTE, '#', 1, 3) " +
                            "             , 0 , NULL " +
                            "             , NULL , NULL " +
                            "             , TRIM(SUBSTR(TESTE, (INSTR(TESTE, '#', 1, 2)+1 ), INSTR( SUBSTR(TESTE,(INSTR(TESTE, '#', 1, 2)+1 ),255), '#', 1, 1)-1 )) " +
                            "          ) DS_EMAIL_3 " +
                            "        , DECODE (INSTR(TESTE, '#', 1, 4) " +
                            "             , 0 , NULL " +
                            "             , NULL , NULL " +
                            "             , TRIM(SUBSTR(TESTE, (INSTR(TESTE, '#', 1, 3)+1 ), INSTR( SUBSTR(TESTE,(INSTR(TESTE, '#', 1, 3)+1 ),255), '#', 1, 1)-1 )) " +
                            "          ) DS_EMAIL_4 " +
                            "         " +
                            " FROM  " +
                            " ( " +
                            " SELECT ID_NOTIFICACAO_SETOR, LISTAGG(DS_EMAIL, '#') WITHIN GROUP (ORDER BY DS_NOME_DO_GESTOR)||'#' TESTE " +
                            " FROM ( " +
                            " SELECT DISTINCT GESTAO.ID_NOTIFICACAO_SETOR, " +
                            "        GESTAO.CD_ESTABELECIMENTO, " +
                            "        GESTAO.DS_NOME_DO_GESTOR, " +
                            "        GESTAO.DS_EMAIL        " +
                            "   FROM PERI_NOTIFICACAO_SETOR X " +
                            "        ,PERI_NOTIFICACAO_GESTORES GESTAO " +
                            "        ,PERI_NOTIFICACAO A " +
                            "  WHERE 1=1 " +
                            "  AND   GESTAO.ID_NOTIFICACAO_SETOR = X.ID_NOTIFICACAO_SETOR " +
                            "  AND   A.CD_ESTABELECIMENTO = GESTAO.CD_ESTABELECIMENTO " +
                            " AND X.ID_NOTIFICACAO_SETOR  = " + IdSetor +
                            " AND A.CD_ESTABELECIMENTO = " + cd_estabelecimento_p +
                            " AND GESTAO.FK_ID_LOGIN IS NOT NULL " +
                            " AND A.ID_NOTIFICACAO = " + this.uid +
                            "  AND GESTAO.IE_SITUACAO = 'A' " +
                            " ) WHERE 1=1 " +
                            " GROUP BY ID_NOTIFICACAO_SETOR " +
                            " )           ";


                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count > 0)
                {
                    /* ----- verifica se email é nulo ----- */
                    if (Convert.ToString(dtdados.Rows[0]["ds_email_1"]) != string.Empty)
                    {
                        /*-- outros E-Mails  --*/
                        var Email1 = dtdados.Rows[0]["ds_email_1"].ToString();
                        var Email2 = dtdados.Rows[0]["ds_email_2"].ToString();
                        var Email3 = dtdados.Rows[0]["ds_email_3"].ToString();
                        var Email4 = dtdados.Rows[0]["ds_email_4"].ToString();
                        


                        /* ----- verifica se email é válido e possui caracter @ ----- */
                        if (Convert.ToString(dtdados.Rows[0]["ds_email_1"]).IndexOf("@") != -1)
                        {
                            /* Função 
                             * PERI_NOTIFICACAO_INCIDENTE
                             * Dados que foram clicados na Notificação */
                            string sql1 = " SELECT " +
                                        " A.ID_NOTIFICACAO  " +
                                        " ,TO_CHAR(A.DT_INCIDENTE_EVENTO, 'DD/MM/YYYY') DT_DATA_INCIDENTE " +
                                        " ,A.NR_ATENDIMENTO " +
                                        " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(A.NR_ATENDIMENTO, ''), 1, 280) DS_NOME " +
                                        " ,PERI_CONCAT_CHAR_F(' - ',  " +
                                        " decode(A.Cd_Gq_Setor_1 ,'',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                    FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                    WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1)  " +
                                        "                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                      FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                      WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1)  " +
                                        "                        ,(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                 FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                 WHERE C.ID_NOTIFICACAO_SETOR = A.Cd_Gq_Setor_1)),  " +
                                        " decode(A.Cd_Gq_Setor_2 ,'',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                    FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                    WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2)  " +
                                        "                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                      FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                      WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2)   " +
                                        "                        ,(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                 FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                 WHERE C.ID_NOTIFICACAO_SETOR = A.Cd_Gq_Setor_2)),  " +
                                        " decode(A.Cd_Gq_Setor_3 ,'',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                    FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                      WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3)  " +
                                        "                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                      FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                      WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3)  " +
                                        "                        ,(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                 FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                 WHERE C.ID_NOTIFICACAO_SETOR = A.Cd_Gq_Setor_3)),   " +
                                        " decode(A.Cd_Gq_Setor_4 ,'',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                    FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                      WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_4)  " +
                                        "                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                      FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                      WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_4)  " +
                                        "                        ,(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "                                 FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "                                 WHERE C.ID_NOTIFICACAO_SETOR = A.Cd_Gq_Setor_4))   " +
                                        " ) CD_SETOR_NOTIFICADO  " +
                                        " ,CD_ESTABELECIMENTO" +
                                        //" ,PERI_NOTIFICACAO_INCIDENTE('" + this.uid + "') TIPO_INCIDENTE " +
                                        " ,'' TIPO_INCIDENTE " +
                                        " ,PERI_CONCAT_CHAR_F(' - ' " +
                                        "                      , DECODE(A.IE_MATERIAL_SANEANTE,'S','Material/Produto/Saneante','') " +
                                        "                      , DECODE(A.IE_EQUIP_MEDICO,'S','Equipamento Médico','') " +
                                        "                      , DECODE(A.IE_MEDICAMENTO,'S','Medicamento','') " +
                                        "                      ) NOT_DESVIO " +
                                        " ,A.DS_DESCRICAO_EVENTO,A.DS_CORRECAO_IMEDIATA, " +
                                        " A.CD_PROCEDENTE,A.IE_GQ_PROCEDENTE,A.IE_GQ_REUNIAO,A.IE_GQ_RISCO,A.IE_GQ_MISS,A.IE_GQ_SEM_DANO, " +
                                        " A.IE_GQ_ADVERSO,A.IE_GQ_DANOLEVE,A.IE_GQ_DANO_MODERADO,A.IE_GQ_DANO_GRAVE, " +
                                        " A.IE_GQ_OBITO,A.IE_GQ_FARMACOVIGILANCIA,A.IE_GQ_TECNOVIGILANCIA,A.IE_GQ_HEMOVIGILANCIA, " +
                                        " DECODE (A.IE_GQ_PRAZO_RESPOSTA,'1','24 Horas','2','7 dias','3','15 dias','0',NULL ) PRAZO, " +
                                        " A.IE_GQ_PRAZO_RESPOSTA, " +
                                        " A.CD_TURNO" +
                                        " FROM   PERI_NOTIFICACAO A  " +
                                        " WHERE  A.IE_SITUACAO = 'A'  " +
                                        " AND A.ID_NOTIFICACAO = " + this.uid;

                            OleDbCommand comm1 = new OleDbCommand(sql1, conn);

                            OleDbDataAdapter msda1 = new OleDbDataAdapter(comm1);
                            DataTable dtdados1 = new DataTable();
                            msda1.Fill(dtdados1);
                            if (dtdados1.Rows.Count > 0)
                            {
                                string strMessage = "";                                
                                strMessage += "Prezado (a) Sr (a), " + "\n\n";                                
                                strMessage += "Segue uma notificação de incidente /evento " + "\n\n";                                                                
                                strMessage += "para sua  análise e resposta na intranet do hospital. Favor clicar no link, ";
                                if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "11")
                                {
                                    strMessage += "http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=1&cd_estabelecimento=11";
                                }
                                else if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "12")
                                {
                                    strMessage += "http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=1&cd_estabelecimento=12";
                                }

                                strMessage += "\n\n";
                                strMessage += " e inserir seu login e senha. " + "\n\n";

                                strMessage += "Notificação incidentes e Análise gestor. " + "\n\n";
                                strMessage += "Notificação Nº " + dtdados1.Rows[0]["CD_PROCEDENTE"].ToString() + "\n\n";                                
                                strMessage += "Data do Incidente em , " + dtdados1.Rows[0]["DT_DATA_INCIDENTE"].ToString() + " ";

                                if (dtdados1.Rows[0]["CD_TURNO"].ToString() == "1")
                                {
                                    strMessage += " ,realizada a notificação no turno da manhã." + "\n\n";
                                }
                                else if (dtdados1.Rows[0]["CD_TURNO"].ToString() == "2")
                                {
                                    strMessage += " ,realizada a notificação no turno da noite." + "\n\n";
                                }

                                strMessage += "Local do Incidente: " + "\n\n";
                                strMessage += "Setores Notificados: " + dtdados1.Rows[0]["CD_SETOR_NOTIFICADO"].ToString() + "\n";
                                strMessage += "----------------------" + "\n";
                                
                                if (dtdados1.Rows[0]["DS_DESCRICAO_EVENTO"].ToString() != "")
                                {
                                    strMessage += "----------------------------" + "\n";
                                    strMessage += "Descrição do Incidente: " + "\n";
                                    strMessage += "----------------------------" + "\n\n";
                                    strMessage += dtdados1.Rows[0]["DS_DESCRICAO_EVENTO"].ToString() + "\n\n";
                                }

                                if (dtdados1.Rows[0]["DS_CORRECAO_IMEDIATA"].ToString() != "")
                                {
                                    strMessage += "-------------------------------------" + "\n";
                                    strMessage += "Medida de Correção Imediata? " + "\n";
                                    strMessage += "-------------------------------------" + "\n\n";
                                    strMessage += dtdados1.Rows[0]["DS_CORRECAO_IMEDIATA"].ToString() + "\n\n";
                                }

                                if (dtdados1.Rows[0]["NOT_DESVIO"].ToString() != "")
                                {
                                    strMessage += "-----------------------------------" + "\n";
                                    strMessage += "Notificação de Desvio de Qualidade: " + "\n";
                                    strMessage += "-----------------------------------" + "\n\n";
                                    strMessage += dtdados1.Rows[0]["NOT_DESVIO"].ToString() + "\n\n";
                                }

                                /* Dados vindo do Setor de Qualidade*/
                                if (dtdados1.Rows[0]["IE_GQ_PROCEDENTE"].ToString() == "1")
                                {
                                    strMessage += "É procedente? Sim" + "\n\n";
                                }
                                if (dtdados1.Rows[0]["IE_GQ_REUNIAO"].ToString() == "S")
                                {
                                    strMessage += "Reunião com o Núcleo de Segurança do Paciente. ? Sim" + "\n\n";
                                }

                                if (dtdados1.Rows[0]["IE_GQ_RISCO"].ToString() == "S" ||
                                    dtdados1.Rows[0]["IE_GQ_MISS"].ToString() == "S" ||
                                    dtdados1.Rows[0]["IE_GQ_SEM_DANO"].ToString() == "S" ||
                                    dtdados1.Rows[0]["IE_GQ_ADVERSO"].ToString() == "S")
                                {
                                    strMessage += "------------------------------------------------" + "\n";
                                    strMessage += "Classificação de Incidentes e/ou  Evento" + "\n";
                                    strMessage += "------------------------------------------------" + "\n\n";
                                    if (dtdados1.Rows[0]["IE_GQ_RISCO"].ToString() == "S")
                                    {
                                        strMessage += "Circunstâncias de Risco. ? Sim" + "\n\n";
                                    }
                                    if (dtdados1.Rows[0]["IE_GQ_MISS"].ToString() == "S")
                                    {
                                        strMessage += " NEAR MISS ? Sim" + "\n\n";
                                    }
                                    if (dtdados1.Rows[0]["IE_GQ_SEM_DANO"].ToString() == "S")
                                    {
                                        strMessage += "Evento SEM dano ? Sim" + "\n\n";
                                    }
                                    if (dtdados1.Rows[0]["IE_GQ_ADVERSO"].ToString() == "S")
                                    {
                                        strMessage += "Evento Adverso ? Sim" + "\n";

                                        if (dtdados1.Rows[0]["IE_GQ_DANOLEVE"].ToString() == "S")
                                        {
                                            strMessage += "Com Dano Leve ? Sim" + "\n\n";
                                        }
                                        if (dtdados1.Rows[0]["IE_GQ_DANO_MODERADO"].ToString() == "S")
                                        {
                                            strMessage += "Com Dano Moderado ? Sim" + "\n\n";
                                        }
                                        if (dtdados1.Rows[0]["IE_GQ_DANO_GRAVE"].ToString() == "S")
                                        {
                                            strMessage += "Com Dano Grave ? Sim" + "\n\n";
                                        }
                                        if (dtdados1.Rows[0]["IE_GQ_OBITO"].ToString() == "S")
                                        {
                                            strMessage += "Com Óbito ? Sim" + "\n\n";
                                        }
                                    }
                                }

                                if (dtdados1.Rows[0]["IE_GQ_PRAZO_RESPOSTA"].ToString() != "")
                                {
                                    strMessage += "--------------------------" + "\n";
                                    strMessage += "Prazo para Resposta: " + "\n";
                                    strMessage += "--------------------------" + "\n\n";
                                    strMessage += dtdados1.Rows[0]["PRAZO"].ToString() + "\n\n";
                                }

                                strMessage += "" + "\n\n";
                                strMessage += "Para mais informações ou esclarecimentos, favor contatar através do email " + "\n";

                                if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "11")
                                {
                                    strMessage += "qualidadelaranjeiras@perinatal.com.br ou nos seguintes telefones: " + "\n";
                                    strMessage += "Perinatal Laranjeiras: Tel.(21) 2102-2300 Ramal 2022" + "\n\n";
                                    strMessage += "Atenciosamente, " + "\n";
                                    strMessage += "Gestão da Qualidade Laranjeiras " + "\n";
                                }
                                if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "12")
                                {
                                    strMessage += "qualidadebarra@perinatal.com.br ou nos seguintes telefones: " + "\n\n";
                                    strMessage += "Perinatal Barra: Tel.(21) 3722-2039 Ramal 32039  " + "\n\n";
                                    strMessage += "Atenciosamente, " + "\n";
                                    strMessage += "Gestão da Qualidade Barra " + "\n";
                                }

                                System.Net.Mail.MailMessage oEmail = new System.Net.Mail.MailMessage();                                
                                
                                MailAddress sDe = new MailAddress("qualidade@perinatal.com.br");

                                /* enviar cópia oculta para */
                                oEmail.Bcc.Add(Convert.ToString(dtdados.Rows[0]["ds_email_1"]));

                                if (Email2 != string.Empty)
                                {                                                                        
                                    oEmail.Bcc.Add(Email2);
                                }
                                if (Email3 != string.Empty)
                                {                                                                        
                                    oEmail.Bcc.Add(Email3);
                                }
                                if (Email4 != string.Empty)
                                {                                                                        
                                    oEmail.Bcc.Add(Email4);
                                }

                                if (!Constant.IS_DEBUG)
                                {
                                    //oEmail.Bcc.Add("ivan.reis@exporj.com.br");
                                    oEmail.From = sDe;
                                    oEmail.Priority = System.Net.Mail.MailPriority.Normal;
                                    oEmail.IsBodyHtml = false;
                                    oEmail.Subject = "Perinatal Notificação de Qualidade";
                                    oEmail.Body = strMessage;
                                    SmtpClient oEnviar = new SmtpClient();
                                    oEnviar.Host = "2k12r2-exch01.laranjeiras.com.br";
                                    /* -- Enviando E-Mail */
                                    oEnviar.Send(oEmail);                                   
                                    oEmail.Dispose();
                                }
                            }
                        }
                        else
                        {
                            UtilClasse.Mensagem(this, "Usuário não identificado. E-mail não foi enviado!", null);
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

        private string Verificaprocedente(string converter)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            if (this.Rd_Procedente.SelectedValue.ToString() == "1")
            {

                string sqlProc = "SELECT CD_PROCEDENTE NR_PROXIMO_SEQ FROM PERI_NOTIFICACAO PN " +
                                 " where 1 = 1 " +
                                 " AND PN.ID_NOTIFICACAO = " + this.uid + "" +
                                 " AND PN.CD_ESTABELECIMENTO = " + cd_estabelecimento_p + "";
                OleDbCommand comm00 = new OleDbCommand(sqlProc, conn);
                OleDbDataAdapter msda00 = new OleDbDataAdapter(comm00);
                DataTable dtdados00 = new DataTable();
                msda00.Fill(dtdados00);

                /* Se vazio */
                if (dtdados00.Rows[0]["NR_PROXIMO_SEQ"].ToString() == string.Empty)
                {
                    string sql00 = "SELECT NVL(MAX(CD_PROCEDENTE)+1,1) NR_PROXIMO_SEQ FROM PERI_NOTIFICACAO PN" +
                                   " where 1 = 1 " +
                                   " AND PN.CD_ESTABELECIMENTO = " + cd_estabelecimento_p + "";                    
                    OleDbCommand comm = new OleDbCommand(sql00, conn);
                    OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                    DataTable dtdados = new DataTable();
                    msda.Fill(dtdados);
                    this.Nr_Seq_cd_procedente = dtdados.Rows[0]["NR_PROXIMO_SEQ"].ToString();
                }
                else
                {
                    this.Nr_Seq_cd_procedente = dtdados00.Rows[0]["NR_PROXIMO_SEQ"].ToString();
                }
            }
            else
            {
                this.Nr_Seq_cd_procedente = null;
            }
            return Nr_Seq_cd_procedente;
        }

        public string converter { get; set; }

        protected void ch_FalseTrue_I_CheckedChanged(object sender, EventArgs e)
        {

            if (ch_Miss.Checked == true)
            {
                this.ch_Adverso.Enabled = false;
                this.ch_DanoLeve.Enabled = false;
                this.ch_DanoModerado.Enabled = false;
                this.ch_DanoGrave.Enabled = false;
                dl_prazo_resposta.Items[1].Attributes.Add("disabled", "disabled");

            }
            else if (ch_Risco.Checked == true)
            {
                this.ch_Adverso.Enabled = false;
                this.ch_DanoLeve.Enabled = false;
                this.ch_DanoModerado.Enabled = false;
                this.ch_DanoGrave.Enabled = false;
                dl_prazo_resposta.Items[1].Attributes.Add("disabled", "disabled");
            }
            else if (ch_SemDano.Checked == true)
            {
                this.ch_Adverso.Enabled = false;
                this.ch_DanoLeve.Enabled = false;
                this.ch_DanoModerado.Enabled = false;
                this.ch_DanoGrave.Enabled = false;
                dl_prazo_resposta.Items[1].Attributes.Add("disabled", "disabled");
            }
            else
            {
                this.ch_Adverso.Enabled = true;
                this.ch_DanoLeve.Enabled = true;
                this.ch_DanoModerado.Enabled = true;
                this.ch_DanoGrave.Enabled = true;
            }
        }

        protected void ch_FalseTrue_L_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Adverso.Checked == true)
            {
                this.ch_Miss.Enabled = false;
                this.ch_Risco.Enabled = false;
                this.ch_SemDano.Enabled = false;
            }
            if (ch_DanoLeve.Checked == true)
            {
                this.ch_Miss.Enabled = false;
                this.ch_Risco.Enabled = false;
                this.ch_SemDano.Enabled = false;

                dl_prazo_resposta.Items[2].Attributes.Add("disabled", "disabled");
                dl_prazo_resposta.Items[3].Attributes.Add("disabled", "disabled");
            }
            if (ch_DanoModerado.Checked == true)
            {
                this.ch_Miss.Enabled = false;
                this.ch_Risco.Enabled = false;
                this.ch_SemDano.Enabled = false;

                dl_prazo_resposta.Items[2].Attributes.Add("disabled", "disabled");
                dl_prazo_resposta.Items[3].Attributes.Add("disabled", "disabled");
            }
            if (ch_DanoGrave.Checked == true)
            {
                this.ch_Miss.Enabled = false;
                this.ch_Risco.Enabled = false;
                this.ch_SemDano.Enabled = false;

                dl_prazo_resposta.Items[2].Attributes.Add("disabled", "disabled");
                dl_prazo_resposta.Items[3].Attributes.Add("disabled", "disabled");
            }
            if (ch_Obito.Checked == true)
            {
                this.ch_Miss.Enabled = false;
                this.ch_Risco.Enabled = false;
                this.ch_SemDano.Enabled = false;

                dl_prazo_resposta.Items[2].Attributes.Add("disabled", "disabled");
                dl_prazo_resposta.Items[3].Attributes.Add("disabled", "disabled");

            }

            this.ch_Miss.Enabled = true;
            this.ch_Risco.Enabled = true;
            this.ch_SemDano.Enabled = true;
        }

        protected void Rd_Reab_Cirurgica_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Rd_Reab_Cirurgica
            if (this.Rd_Reab_Cirurgica.SelectedValue.ToString() == "1")
            {
                this.ch_Miss.Enabled = false;
                this.ch_Risco.Enabled = false;
                this.ch_SemDano.Enabled = false;
                this.ch_Adverso.Enabled = false;
                this.ch_DanoLeve.Enabled = false;
                this.ch_DanoModerado.Enabled = false;
                this.ch_DanoGrave.Enabled = false;
                this.ch_Obito.Enabled = false;
                dl_prazo_resposta.Items[1].Attributes.Add("disabled", "disabled");
                dl_prazo_resposta.Items[2].Attributes.Add("disabled", "disabled");
                dl_prazo_resposta.Items[3].Attributes.Add("disabled", "disabled");
            }
            else
            {
                this.ch_Miss.Enabled = true;
                this.ch_Risco.Enabled = true;
                this.ch_SemDano.Enabled = true;
                this.ch_Adverso.Enabled = true;
                this.ch_DanoLeve.Enabled = true;
                this.ch_DanoModerado.Enabled = true;
                this.ch_DanoGrave.Enabled = true;
                this.ch_Obito.Enabled = true;
                dl_prazo_resposta.Items[1].Attributes.Remove("disabled");
                dl_prazo_resposta.Items[2].Attributes.Remove("disabled");
                dl_prazo_resposta.Items[3].Attributes.Remove("disabled");
            }
        }

        protected void ch_Farma_CheckedChanged(object sender, EventArgs e)
        {
            //Rd_Reab_Cirurgica
            //if (ch_Farma.Checked == true)            
            //{
            //    this.ch_Tecno.Enabled = false;
            //    this.ch_Tecno.Checked = false;
            //    this.ch_Hemo.Enabled = false;
            //    this.ch_Hemo.Checked = false;
            //    this.ch_Miss.Enabled = false;
            //    this.ch_Miss.Checked = false;
            //    this.ch_Risco.Enabled = false;
            //    this.ch_Risco.Checked = false;
            //    this.ch_SemDano.Enabled = false;
            //    this.ch_SemDano.Checked = false;
            //    this.ch_Adverso.Enabled = false;
            //    this.ch_Adverso.Checked = false;
            //    this.ch_DanoLeve.Enabled = false;
            //    this.ch_DanoLeve.Checked = false;
            //    this.ch_DanoModerado.Enabled = false;
            //    this.ch_DanoModerado.Checked = false;
            //    this.ch_DanoGrave.Enabled = false;
            //    this.ch_DanoGrave.Checked = false;
            //    this.ch_Obito.Enabled = false;
            //    this.ch_Obito.Checked = false;
            //    dl_prazo_resposta.Items[1].Attributes.Add("disabled", "disabled");
            //    dl_prazo_resposta.Items[2].Attributes.Add("disabled", "disabled");
            //    dl_prazo_resposta.Items[3].Attributes.Add("disabled", "disabled");
            //}else{
            //    this.ch_Tecno.Enabled = true;
            //    this.ch_Hemo.Enabled = true;
            //    this.ch_Miss.Enabled = true;
            //    this.ch_Risco.Enabled = true;
            //    this.ch_SemDano.Enabled = true;
            //    this.ch_Adverso.Enabled = true;
            //    this.ch_DanoLeve.Enabled = true;
            //    this.ch_DanoModerado.Enabled = true;
            //    this.ch_DanoGrave.Enabled = true;
            //    this.ch_Obito.Enabled = true;
            //    dl_prazo_resposta.Items[1].Attributes.Remove("disabled");
            //    dl_prazo_resposta.Items[2].Attributes.Remove("disabled");
            //    dl_prazo_resposta.Items[3].Attributes.Remove("disabled");
            //}
        }

        protected void ch_DanoLeve_CheckedChanged(object sender, EventArgs e)
        {

        }

    }

}