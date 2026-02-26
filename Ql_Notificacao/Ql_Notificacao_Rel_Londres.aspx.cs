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
    public partial class Ql_Notificacao_Rel_Londres : System.Web.UI.Page
    {
        private int uid;
        private int usetor;
        private int uidprocedente;
        private string cd_estabelecimento_p;
        private char existeLondres;
        private int EdicaoLondres;
        private int ReturnPegaIdLondres;

        protected void Page_Load(object sender, EventArgs e)
        {
                        
            /* Recebendo de Ql_Notificacao_Resposta como parametro do Grid */
            this.uid = Convert.ToInt32(Request.QueryString["Id_Notificacao"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uidprocedente = Convert.ToInt32(Request.QueryString["idprocedente"]); 

            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            this.Literal_Londres_Cab.Text = "<span style='color:black'><strong>Avaliação de Notificação de Incidente</strong></span>";
            this.Literal_Londres.Text = "<span style='color:black'><strong>Protocolo de Londres</strong></span>";
            this.Literal_Id.Text = "<span style='color:black'>IDENTIFICAÇÃO DA PACIENTE:</span>";
            this.Literal_Fase1.Text = "<span style='color:black'>FASE 1 – INVESTIGAÇÃO:</span>";
            this.Literal_Fase2.Text = "<span style='color:black'>FASE 2 - IDENTIFICAÇÃO DOS FATORES CONTRIBUINTES</span>:";
            this.Literal_Fase22.Text = "<span style='color:black'>RECOMENDAÇÕES:</span>";
            this.Literal_Fase3.Text = "<span style='color:black'>FASE 3 - PRINCIPAIS MUDANÇAS IMPLEMENTADAS:</span>";
            this.Literal_Avaliadora.Text = "<span style='color:black'>EQUIPE AVALIADORA:</span>";

            existeLondres = this.VerificaLondres(uid, usetor);
            ReturnPegaIdLondres = this.PegaIdLondres(uid, usetor);

            if (!this.IsPostBack)
            {
                if (this.existeLondres == 'S')
                {
                    this.CarregaDadosEdicao(uid); // mostra dados ja existentes 
                    this.bt_enviar.Text = "Editar";
                }
                else
                {
                    this.CarregaDadosInsert(uid);
                    this.bt_enviar.Text = "Cadastrar";
                }
            }
            this.Tx_Fase1_Historia.Focus();

        }

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
            if (this.ValidaForm())
            {
                if (this.existeLondres == 'S')
                { 
                    this.Update();
                    UtilClasse.Mensagem(this, "Dados atualizados com sucesso!", null);
                }
                else
                {
                    this.Salvar();
                    UtilClasse.Mensagem(this, "Dados arquivados com sucesso!", null);
                }

                Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
            }
            else
            {
                UtilClasse.Mensagem(this, "Formulário possui campos inválidos!", null);
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
        }

        private bool ValidaForm()
        {
            bool ResultadoValida = true;
            return ResultadoValida;
        }

        private void Update()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_LONDRES SET " +

                                //" cd_setor_notificado		= " + ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                " cd_setor_notificado		= " + this.usetor + ", " +
                                " ds_londres_historia		= '" + this.Tx_Fase1_Historia.Text.ToString() + "', " +
                                " ds_londres_protocolos 	= '" + this.Tx_Fase1_Protocolos.Text.ToString() + "', " +
                                " ds_londres_obs			= '" + this.Tx_Fase1_Obs.Text.ToString() + "', " +
                                " ds_londres_entrevistas	= '" + this.Tx_Fase1_Entrevistas.Text.ToString() + "', " +
                                " ds_londres_evidencias	    = '" + this.Tx_Fase1_Evidencias.Text.ToString() + "', " +
                                " ds_londres_aspectos		= '" + this.Tx_Fase1_Aspectos.Text.ToString() + "', " +
                                " ds_londres_paciente		= '" + this.Tx_Fase2_Paciente.Text.ToString() + "', " +
                                " ds_londres_tarefa		    = '" + this.Tx_Fase2_Tarefa.Text.ToString() + "', " +
                                " ds_londres_individuais	= '" + this.Tx_Fase2_Individuais.Text.ToString() + "', " +
                                " ds_londres_equipe		    = '" + this.Tx_Fase2_Equipe.Text.ToString() + "', " +
                                " ds_londres_ambiente		= '" + this.Tx_Fase2_Ambiente.Text.ToString() + "', " +
                                " ds_londres_organizacionais	= '" + this.Tx_Fase2_Organizacionais.Text.ToString() + "', " +
                                " ds_londres_paciente_rec	    = '" + this.Tx_Fase2_Paciente_Rec.Text.ToString() + "', " +
                                " ds_londres_tarefa_rec	        = '" + this.Tx_Fase2_Tarefa_Rec.Text.ToString() + "', " +
                                " ds_londres_individuais_rec	= '" + this.Tx_Fase2_Individuais_Rec.Text.ToString() + "', " +
                                " ds_londres_equipe_rec	        = '" + this.Tx_Fase2_Equipe_Rec.Text.ToString() + "', " +
                                " ds_londres_ambiente_rec	    = '" + this.Tx_Fase2_Ambiente_Rec.Text.ToString() + "', " +
                                " ds_londres_organizacionais_rec	= '" + this.Tx_Fase2_Organizacionais_Rec.Text.ToString() + "', " +
                                " ds_londres_anotacoes	            = '" + this.Tx_Anotacoes.Text.ToString() + "', " +
                                " ds_londres_equipe_avaliadora	    = '" + this.Tx_Equipe_Avaliadora.Text.ToString() + "', " +
                                " dt_londres_data 		            = (TO_DATE('" + this.dt_Prot_Lond.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                " ie_situacao				        = 'A', " +
                                " dt_alteracao			            = SYSDATE, " +
                                " id_usu_alteracao		            = " + ((Usuario)Session["Usuario"]).Id +
                                " WHERE id_londres                  = " + this.ReturnPegaIdLondres;

                OleDbCommand comm_sqlUpdate = new OleDbCommand(sqlUpdate, conn);
                comm_sqlUpdate.ExecuteNonQuery();
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao salvar a Edição!", Ex.ToString());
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

                Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_LONDRES),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_LONDRES";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_LONDRES(ID_LONDRES ,ID_NOTIFICACAO " +
                                   " ,CD_SETOR_NOTIFICADO,DS_LONDRES_HISTORIA,DS_LONDRES_PROTOCOLOS,DS_LONDRES_OBS,DS_LONDRES_ENTREVISTAS " +
                                   " ,DS_LONDRES_EVIDENCIAS,DS_LONDRES_ASPECTOS,DS_LONDRES_PACIENTE,DS_LONDRES_TAREFA,DS_LONDRES_INDIVIDUAIS " +
                                   " ,DS_LONDRES_EQUIPE,DS_LONDRES_AMBIENTE,DS_LONDRES_ORGANIZACIONAIS,DS_LONDRES_PACIENTE_REC,DS_LONDRES_TAREFA_REC " +
                                   " ,DS_LONDRES_INDIVIDUAIS_REC,DS_LONDRES_EQUIPE_REC,DS_LONDRES_AMBIENTE_REC,DS_LONDRES_ORGANIZACIONAIS_REC " +
                                   " ,DS_LONDRES_ANOTACOES,DS_LONDRES_EQUIPE_AVALIADORA,DT_LONDRES_DATA " +
                                   " ,IE_SITUACAO,DT_INCLUSAO,ID_USU_INCLUSAO,DT_ALTERACAO,ID_USU_ALTERACAO,DT_EXCLUSAO,ID_USU_EXCLUSAO) " +
                                   "VALUES("
                                   + IdNotificacaoNew + ", " +
                                   "" + Convert.ToInt32(this.nr_notificacao.Text.ToString()) + ", " +
                                    this.usetor + ", " +
                                    //((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                   "'" + this.Tx_Fase1_Historia.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase1_Protocolos.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase1_Obs.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase1_Entrevistas.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase1_Evidencias.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase1_Aspectos.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Paciente.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Tarefa.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Individuais.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Equipe.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Ambiente.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Organizacionais.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Paciente_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Tarefa_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Individuais_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Equipe_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Ambiente_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Fase2_Organizacionais_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Anotacoes.Text.ToString() + "', " +
                                   "'" + this.Tx_Equipe_Avaliadora.Text.ToString() + "', " +
                                   " (TO_DATE('" + this.dt_Prot_Lond.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                   "'A'," +
                                   "SYSDATE, "
                                   + ((Usuario)Session["Usuario"]).Id +
                                   ", NULL,NULL,NULL,NULL)";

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

        private char VerificaLondres(int uid, int usetor)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_NOTIFICACAO, X.CD_SETOR_NOTIFICADO, X.ID_LONDRES " +
                            " from PERI_NOTIFICACAO_LONDRES X " +
                            " where 1=1  " +
                            " AND x.ID_NOTIFICACAO = " + this.uid + 
                            " AND X.CD_SETOR_NOTIFICADO = " + this.usetor + "";                            

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.existeLondres = 'S';
                }
                else
                {
                    this.existeLondres = 'N';
                }

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }

            return existeLondres;

        }

        private int PegaIdLondres(int uid, int usetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT  NL.ID_LONDRES,NL.ID_NOTIFICACAO " +
                            " FROM " +
                            "         PERI_NOTIFICACAO          PE," +
                            "         PERI_NOTIFICACAO_LONDRES NL" +
                            " WHERE 1 = 1   " +
                            " AND PE.ID_NOTIFICACAO = NL.ID_NOTIFICACAO" +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NL.CD_SETOR_NOTIFICADO =" + this.usetor + "";
                
                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdLondres = Convert.ToInt32(dtdados.Rows[0]["ID_LONDRES"].ToString());
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            return ReturnPegaIdLondres;
        }

        private void CarregaDadosEdicao(int uid)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql =
                            " SELECT  PE.ID_NOTIFICACAO,AP.NR_ATENDIMENTO,AP.CD_PESSOA_FISICA,AP.DT_NASCIMENTO " +
                            "  " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(AP.CD_PESSOA_FISICA, ''), 1, 280) PACIENTE  " +
                            " ,SUBSTR(OBTER_NOME_SETOR(AP.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR  " +                            
                            " ,ap.DT_ENTRADA, " +
                            " to_char(AP.DT_ENTRADA, 'dd/mm/yyyy') DT_INTERNACAO, " +
                            " to_char(AP.DT_ENTRADA, 'hh24:mi') HR_ENTRADA " +
                            "  " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            " FROM PERI_NOTIFICACAO_SETOR S " +
                            " WHERE S.ID_NOTIFICACAO_SETOR = NL.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(NVL(AP.CD_MEDICO_RESP,'0'), NULL),1,120) NM_MEDICO_RESP " +
                            " ,NL.ID_LONDRES " +
                            " ,NL.ID_NOTIFICACAO " +
                            " ,NL.CD_SETOR_NOTIFICADO " +
                            " ,NL.DS_LONDRES_HISTORIA " +
                            " ,NL.DS_LONDRES_PROTOCOLOS " +
                            " ,NL.DS_LONDRES_OBS " +
                            " ,NL.DS_LONDRES_ENTREVISTAS " +
                            " ,NL.DS_LONDRES_EVIDENCIAS " +
                            " ,NL.DS_LONDRES_ASPECTOS " +
                            " ,NL.DS_LONDRES_PACIENTE " +
                            " ,NL.DS_LONDRES_TAREFA " +
                            " ,NL.DS_LONDRES_INDIVIDUAIS " +
                            " ,NL.DS_LONDRES_EQUIPE " +
                            " ,NL.DS_LONDRES_AMBIENTE " +
                            " ,NL.DS_LONDRES_ORGANIZACIONAIS " +
                            " ,DS_LONDRES_PACIENTE_REC " +
                            " ,DS_LONDRES_TAREFA_REC " +
                            " ,DS_LONDRES_INDIVIDUAIS_REC " +
                            " ,DS_LONDRES_EQUIPE_REC " +
                            " ,DS_LONDRES_AMBIENTE_REC " +
                            " ,DS_LONDRES_ORGANIZACIONAIS_REC " +
                            " ,NL.DS_LONDRES_ANOTACOES " +
                            " ,NL.DS_LONDRES_EQUIPE_AVALIADORA " +
                            " ,NL.IE_SITUACAO " +
                            " ,NL.DT_INCLUSAO " +
                            " ,NL.ID_USU_INCLUSAO " +
                            " ,NL.DT_ALTERACAO " +
                            " ,NL.ID_USU_ALTERACAO " +
                            " ,NL.DT_EXCLUSAO " +
                            " ,NL.ID_USU_EXCLUSAO " +
                            " ,TO_CHAR(NL.DT_LONDRES_DATA, 'DD/MM/YYYY') DT_LONDRES_DATA " +
                            " FROM ATENDIMENTO_PACIENTE_V AP  " +
                            "      ,PERI_NOTIFICACAO PE " +
                            "      ,PERI_NOTIFICACAO_LONDRES NL " +
                            " WHERE 1=1 " +                            
                            " AND PE.NR_ATENDIMENTO = AP.NR_ATENDIMENTO(+) " +
                            " AND PE.ID_NOTIFICACAO = NL.ID_NOTIFICACAO(+) " +
                            " AND pe.ID_NOTIFICACAO = " + this.uid +
                            " AND NL.CD_SETOR_NOTIFICADO = " + this.usetor +                               
                            " AND PE.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    var IdProcedente = Convert.ToString(this.uidprocedente);
                    this.EdicaoLondres = Convert.ToInt32(dtdados.Rows[0]["ID_LONDRES"].ToString());

                    /* cabeçalho */
                    this.ds_nome.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    this.dt_nascimento.Text = dtdados.Rows[0]["DT_NASCIMENTO"].ToString();
                    this.nr_atendimento.Text = dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.dt_internacao.Text = dtdados.Rows[0]["DT_INTERNACAO"].ToString();
                    this.ds_hora.Text = dtdados.Rows[0]["HR_ENTRADA"].ToString();
                    this.nm_medico.Text = dtdados.Rows[0]["NM_MEDICO_RESP"].ToString();
                    this.ds_ocorrencia.Text = dtdados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString();
                    this.nr_notificacao.Text = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    this.nr_prodecente.Text = IdProcedente;
                    this.ds_nome.Attributes["style"] = "color:black;";
                    this.dt_nascimento.Attributes["style"] = "color:black;";
                    this.nr_atendimento.Attributes["style"] = "color:black;";
                    this.dt_internacao.Attributes["style"] = "color:black;";
                    this.ds_hora.Attributes["style"] = "color:black;";
                    this.nm_medico.Attributes["style"] = "color:black;";
                    this.ds_ocorrencia.Attributes["style"] = "color:black;";
                    this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";
                    this.nr_prodecente.Attributes["style"] = "color:red; font-weight:bold;";

                    /*-- LONDRES --*/

                    this.Tx_Fase1_Historia.Text = dtdados.Rows[0]["DS_LONDRES_HISTORIA"].ToString();
                    this.Tx_Fase1_Protocolos.Text = dtdados.Rows[0]["DS_LONDRES_PROTOCOLOS"].ToString();
                    this.Tx_Fase1_Obs.Text = dtdados.Rows[0]["DS_LONDRES_OBS"].ToString();
                    this.Tx_Fase1_Entrevistas.Text = dtdados.Rows[0]["DS_LONDRES_ENTREVISTAS"].ToString();
                    this.Tx_Fase1_Evidencias.Text = dtdados.Rows[0]["DS_LONDRES_EVIDENCIAS"].ToString();
                    this.Tx_Fase1_Aspectos.Text = dtdados.Rows[0]["DS_LONDRES_ASPECTOS"].ToString();
                    this.Tx_Fase2_Paciente.Text = dtdados.Rows[0]["DS_LONDRES_PACIENTE"].ToString();
                    this.Tx_Fase2_Tarefa.Text = dtdados.Rows[0]["DS_LONDRES_TAREFA"].ToString();
                    this.Tx_Fase2_Individuais.Text = dtdados.Rows[0]["DS_LONDRES_INDIVIDUAIS"].ToString();
                    this.Tx_Fase2_Equipe.Text = dtdados.Rows[0]["DS_LONDRES_EQUIPE"].ToString();
                    this.Tx_Fase2_Ambiente.Text = dtdados.Rows[0]["DS_LONDRES_AMBIENTE"].ToString();
                    this.Tx_Fase2_Organizacionais.Text = dtdados.Rows[0]["DS_LONDRES_ORGANIZACIONAIS"].ToString();
                    this.Tx_Fase2_Paciente_Rec.Text = dtdados.Rows[0]["DS_LONDRES_PACIENTE_REC"].ToString();
                    this.Tx_Fase2_Tarefa_Rec.Text = dtdados.Rows[0]["DS_LONDRES_TAREFA_REC"].ToString();
                    this.Tx_Fase2_Individuais_Rec.Text = dtdados.Rows[0]["DS_LONDRES_INDIVIDUAIS_REC"].ToString();
                    this.Tx_Fase2_Equipe_Rec.Text = dtdados.Rows[0]["DS_LONDRES_EQUIPE_REC"].ToString();
                    this.Tx_Fase2_Ambiente_Rec.Text = dtdados.Rows[0]["DS_LONDRES_AMBIENTE_REC"].ToString();
                    this.Tx_Fase2_Organizacionais_Rec.Text = dtdados.Rows[0]["DS_LONDRES_ORGANIZACIONAIS_REC"].ToString();
                    this.Tx_Anotacoes.Text = dtdados.Rows[0]["DS_LONDRES_ANOTACOES"].ToString();
                    this.Tx_Equipe_Avaliadora.Text = dtdados.Rows[0]["DS_LONDRES_EQUIPE_AVALIADORA"].ToString();
                    this.dt_Prot_Lond.Text = dtdados.Rows[0]["DT_LONDRES_DATA"].ToString();

                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }

        private void CarregaDadosInsert(int uid)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select  PE.ID_NOTIFICACAO " +
                            "         ,ap.NR_ATENDIMENTO " +
                            "         ,ap.cd_pessoa_fisica, " +
                            " substr(obter_nome_pessoa_fisica(ap.cd_pessoa_fisica, ''), 1, 280) PACIENTE  " +
                            " ,AP.DT_NASCIMENTO " +
                            " ,SUBSTR(OBTER_NOME_SETOR(Ap.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR  " +
                            " ,AP.DT_INTERNACAO,AP.HR_ENTRADA " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            " FROM PERI_NOTIFICACAO_SETOR S " +
                            " WHERE S.ID_NOTIFICACAO_SETOR = PE.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP " +
                            " from atendimento_paciente_v ap  " +
                            "      ,PERI_NOTIFICACAO pe" +
                            " where 1=1 " +                            
                            " and pe.nr_atendimento = ap.NR_ATENDIMENTO(+) " +
                            " AND pe.ID_NOTIFICACAO = " + this.uid +
                            " AND PE.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    var IdProcedente = Convert.ToString(this.uidprocedente);

                    this.ds_nome.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    this.dt_nascimento.Text = dtdados.Rows[0]["DT_NASCIMENTO"].ToString();
                    this.nr_atendimento.Text = dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.dt_internacao.Text = dtdados.Rows[0]["DT_INTERNACAO"].ToString();
                    this.ds_hora.Text = dtdados.Rows[0]["HR_ENTRADA"].ToString();
                    this.nm_medico.Text = dtdados.Rows[0]["NM_MEDICO_RESP"].ToString();
                    this.ds_ocorrencia.Text = dtdados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString();
                    this.nr_notificacao.Text = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    this.nr_prodecente.Text = IdProcedente;
                    this.ds_nome.Attributes["style"] = "color:black;";
                    this.dt_nascimento.Attributes["style"] = "color:black;";
                    this.nr_atendimento.Attributes["style"] = "color:black;";
                    this.dt_internacao.Attributes["style"] = "color:black;";
                    this.ds_hora.Attributes["style"] = "color:black;";
                    this.nm_medico.Attributes["style"] = "color:black;";
                    this.ds_ocorrencia.Attributes["style"] = "color:black;";
                    this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";
                    this.nr_prodecente.Attributes["style"] = "color:red; font-weight:bold;";
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao carregar CarregaDadosInsert do Banco de Dados!", Ex.ToString());
            }
        }


    }
}