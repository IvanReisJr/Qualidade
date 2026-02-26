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
    public partial class Ql_Notificacao_Ishikawa : System.Web.UI.Page
    {
        private int  uid;
        private int usetor;
        private int uidprocedente;
        private char existeIshikawa;
        private int  EdicaoIshikawa;
        private int ReturnPegaIdIshikawa;
        private string cd_estabelecimento_p;

        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo de Ql_Notificacao_Incidente_Lista_Usu como parametro do Grid*/
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uidprocedente = Convert.ToInt32(Request.QueryString["idprocedente"]); 
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            this.Literal_Plano.Text = "PLANO DE AÇÃO DE MELHORIAS";
            this.Literal_Efeito.Text = "Diagrama de Ishikawa";
            this.Literal_Id.Text = "IDENTIFICAÇÃO DA PACIENTE:";
            this.bt_enviar_qualidade.Visible = true;

            existeIshikawa = this.VerificaIshikawa(uid,usetor);
            ReturnPegaIdIshikawa = this.PegaIdIshikawa(uid,usetor);
            
            if (!this.IsPostBack)
            {                            
                if (this.existeIshikawa == 'S')
                {
                    this.CarregaDadosEdicao(uid);
                   
                }
                else
                {
                    this.dl_ishikawa_causa_1.SelectedIndex = 0;
                    this.dl_ishikawa_causa_2.SelectedIndex = 0;
                    this.dl_ishikawa_causa_3.SelectedIndex = 0;
                    this.dl_ishikawa_causa_4.SelectedIndex = 0;
                    this.dl_ishikawa_causa_5.SelectedIndex = 0;                    
                    this.CarregaDadosInsert(uid);
                }               
            }
            this.dl_ishikawa_causa_1.Focus();
        }

        protected void dl_ishikawa_causa_1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }       

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
            string IeIncluirOk = "N";

            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    if (this.ValidaForm())
                    {
                        IeIncluirOk = "S";

                        if (this.existeIshikawa == 'S')
                        {
                            if (this.Update())
                            {
                                IeIncluirOk = "S";
                            }
                            else
                            {
                                IeIncluirOk = "N";
                            }                            
                        }
                        else
                        {
                            if (this.Salvar())
                            {
                                IeIncluirOk = "S";
                            }
                            else
                            {
                                IeIncluirOk = "N";
                            }                            
                        }                                                
                    }                    
                }      
            }
            catch 
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }

            if (IeIncluirOk == "S")
            {
                UtilClasse.Mensagem(this, "Formulário gravado com sucesso!!", null);
                //Response.Redirect("Ql_Notificacao_Mensagem_Retorno_Menu.aspx?msg=Formulário gravado com sucesso!", false);                
            }

            if (IeIncluirOk == "N")
            {
                Response.Redirect("Ql_Notificacao_Mensagem_Retorno_Menu.aspx?msg=Ocorreu um erro ao gravar o Formulário! Entre em contato com a Qualidade e os informe!", false);
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)  //bt_gravar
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
                Response.Redirect("Ql_Notificacao_Expirado.aspx",false);
            }

            if (IeRetornoOk == "S")
            {
                Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
            }

            
        }

        protected void bt_enviar_Click(object sender, EventArgs e) //bt_enviar_qualidade
        {
            string IeIncluirOk = "N";

            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    if (this.ValidaForm())
                    {
                        if (this.existeIshikawa == 'S')
                        {
                            IeIncluirOk = "S";

                            if (this.Update())
                            {
                                AlterarStatus();
                                IeIncluirOk = "S";
                                Response.Redirect("Ql_Notificacao_Mensagem_Retorno_Menu.aspx?msg=Formulário enviado ao setor de Qualidade com sucesso!", false);
                            }
                            else
                            {
                                IeIncluirOk = "N";
                                Response.Redirect("Ql_Notificacao_Mensagem_Retorno_Menu.aspx?msg=Ocorreu um erro ao enviar o Formulário! Entre em contato com a Qualidade e os informe!", false);
                            }
                        }
                        else 
                        {
                            UtilClasse.Mensagem(this, "Favor salvar antes de enviar!", null);                        
                        }
                    }
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        private void AlterarStatus()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql1 =   " UPDATE PERI_NOTIFICACAO_ISHIKAWA SET " +
                                " IE_SITUACAO = 'A' " +
                                " WHERE ID_ISHIKAWA = " + this.ReturnPegaIdIshikawa +
                                " AND CD_SETOR_NOTIFICADO = " + this.usetor +
                                " AND CD_ESTABELECIMENTO = '" + cd_estabelecimento_p + "' ";

                OleDbCommand comm1 = new OleDbCommand(sql1, conn);
                comm1.ExecuteNonQuery();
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

        private bool ValidaForm()
        { 
            bool ResultadoValida = true;

            /* -- Verificação de Limite de campo --*/
            if (this.tx_efeito.Text.Length > 235)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Efeito passou do limite de 235 caracteres permitidos para o campo, " + this.tx_efeito.Text.Length + "", null);
                this.tx_efeito.Focus();
                return ResultadoValida;
            }



            return ResultadoValida;
        }

        private bool Salvar()
        {
            bool tempValue = false;

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {

            conn.Open();

            Int32 IdNotificacaoNew;

            string sqlproximo = "SELECT NVL(MAX(ID_ISHIKAWA),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_ISHIKAWA";
            OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
            OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
            DataTable dtdados1 = new DataTable();
            msda1.Fill(dtdados1);

            IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

            /* -- verificar
             *    PERI_NOTIFICACAO_ISHIKAWA.IE_SITUACAO = 'A' Ativo
             *    PERI_NOTIFICACAO_ISHIKAWA.IE_SITUACAO = 'R' Respondendo           
            --*/

            string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_ISHIKAWA(ID_ISHIKAWA ,ID_NOTIFICACAO " + 
                            ",IE_ISHIKAWA_CAUSA_1,DS_ISHIKAWA_CAUSA_1_COL1,DS_ISHIKAWA_CAUSA_1_COL2 ,DS_ISHIKAWA_CAUSA_1_COL3 " +
                            ",IE_ISHIKAWA_CAUSA_2,DS_ISHIKAWA_CAUSA_2_COL1,DS_ISHIKAWA_CAUSA_2_COL2 ,DS_ISHIKAWA_CAUSA_2_COL3 " +
                            ",IE_ISHIKAWA_CAUSA_3,DS_ISHIKAWA_CAUSA_3_COL1,DS_ISHIKAWA_CAUSA_3_COL2 ,DS_ISHIKAWA_CAUSA_3_COL3 " +
                            ",IE_ISHIKAWA_CAUSA_4,DS_ISHIKAWA_CAUSA_4_COL1,DS_ISHIKAWA_CAUSA_4_COL2 ,DS_ISHIKAWA_CAUSA_4_COL3 " +
                            ",IE_ISHIKAWA_CAUSA_5,DS_ISHIKAWA_CAUSA_5_COL1,DS_ISHIKAWA_CAUSA_5_COL2 ,DS_ISHIKAWA_CAUSA_5_COL3 " +
                            ",IE_ISHIKAWA_CAUSA_6,DS_ISHIKAWA_CAUSA_6_COL1,DS_ISHIKAWA_CAUSA_6_COL2 ,DS_ISHIKAWA_CAUSA_6_COL3 " +
                            ",DS_ISHIKAWA_ACAO_LIN1,DS_ISHIKAWA_ACAO_LIN2,DS_ISHIKAWA_ACAO_LIN3,DS_ISHIKAWA_ACAO_LIN4,DS_ISHIKAWA_ACAO_LIN5 " +
                            ",DS_ISHIKAWA_JUST_LIN1,DS_ISHIKAWA_JUST_LIN2,DS_ISHIKAWA_JUST_LIN3,DS_ISHIKAWA_JUST_LIN4,DS_ISHIKAWA_JUST_LIN5 " +
                            ",DS_ISHIKAWA_ONDE_LIN1,DS_ISHIKAWA_ONDE_LIN2,DS_ISHIKAWA_ONDE_LIN3,DS_ISHIKAWA_ONDE_LIN4,DS_ISHIKAWA_ONDE_LIN5 " +
                            ",DS_ISHIKAWA_RESP_LIN1,DS_ISHIKAWA_RESP_LIN2,DS_ISHIKAWA_RESP_LIN3,DS_ISHIKAWA_RESP_LIN4,DS_ISHIKAWA_RESP_LIN5 " +
                            ",DS_ISHIKAWA_PRAZO_LIN1,DS_ISHIKAWA_PRAZO_LIN2,DS_ISHIKAWA_PRAZO_LIN3,DS_ISHIKAWA_PRAZO_LIN4,DS_ISHIKAWA_PRAZO_LIN5 " +
                            ",DS_ISHIKAWA_COMO_LIN1,DS_ISHIKAWA_COMO_LIN2,DS_ISHIKAWA_COMO_LIN3,DS_ISHIKAWA_COMO_LIN4,DS_ISHIKAWA_COMO_LIN5 " +
                            ",DS_ISHIKAWA_CUSTO_LIN1,DS_ISHIKAWA_CUSTO_LIN2,DS_ISHIKAWA_CUSTO_LIN3,DS_ISHIKAWA_CUSTO_LIN4,DS_ISHIKAWA_CUSTO_LIN5 " +
                            ",DS_ISHIKAWA_CONCL_LIN1,DS_ISHIKAWA_CONCL_LIN2,DS_ISHIKAWA_CONCL_LIN3,DS_ISHIKAWA_CONCL_LIN4,DS_ISHIKAWA_CONCL_LIN5 " +
                            ",DS_ISHIKAWA_STATUS_LIN1,DS_ISHIKAWA_STATUS_LIN2,DS_ISHIKAWA_STATUS_LIN3,DS_ISHIKAWA_STATUS_LIN4,DS_ISHIKAWA_STATUS_LIN5 " +
                            ",CD_SETOR_NOTIFICADO" +
                            ",DS_ISHIKAWA_EFEITO" +
                            ",DS_ISHIKAWA_ELABORADO" +
                            ",DS_ISHIKAWA_APROVADO" +
                            ",DT_ISHIKAWA_DATA" +
                            ",IE_SITUACAO ,DT_INCLUSAO,ID_USU_INCLUSAO,DT_ALTERACAO,ID_USU_ALTERACAO,DT_EXCLUSAO,ID_USU_EXCLUSAO" +
                            ",CD_ESTABELECIMENTO)" +
                        "VALUES(" 
                        + IdNotificacaoNew + ", " +
                        "'" + this.nr_notificacao.Text.ToString() + "', " +
                        " DECODE('" + this.dl_ishikawa_causa_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_ishikawa_causa_1.SelectedValue.ToString() + "'), " + 
                        "'" + this.tx_causa1_1.Text.ToString() + "', " +
                        "'" + this.tx_causa1_2.Text.ToString() + "', " +
                        "'" + this.tx_causa1_3.Text.ToString() + "', " +
                        " DECODE('" + this.dl_ishikawa_causa_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_ishikawa_causa_2.SelectedValue.ToString() + "'), " + 
                        "'" + this.tx_causa2_1.Text.ToString() + "', " +
                        "'" + this.tx_causa2_2.Text.ToString() + "', " +
                        "'" + this.tx_causa2_3.Text.ToString() + "', " +
                        " DECODE('" + this.dl_ishikawa_causa_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_ishikawa_causa_3.SelectedValue.ToString() + "'), " + 
                        "'" + this.tx_causa3_1.Text.ToString() + "', " +
                        "'" + this.tx_causa3_2.Text.ToString() + "', " +
                        "'" + this.tx_causa3_3.Text.ToString() + "', " +
                        " DECODE('" + this.dl_ishikawa_causa_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_ishikawa_causa_4.SelectedValue.ToString() + "'), " + 
                        "'" + this.tx_causa4_1.Text.ToString() + "', " +
                        "'" + this.tx_causa4_2.Text.ToString() + "', " +
                        "'" + this.tx_causa4_3.Text.ToString() + "', " +
                        " DECODE('" + this.dl_ishikawa_causa_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_ishikawa_causa_5.SelectedValue.ToString() + "'), " + 
                        "'" + this.tx_causa5_1.Text.ToString() + "', " +
                        "'" + this.tx_causa5_2.Text.ToString() + "', " +
                        "'" + this.tx_causa5_3.Text.ToString() + "', " +
                        " DECODE('" + this.dl_ishikawa_causa_6.SelectedValue.ToString() + "','0',NULL,'" + this.dl_ishikawa_causa_6.SelectedValue.ToString() + "'), " + 
                        "'" + this.tx_causa6_1.Text.ToString() + "', " +
                        "'" + this.tx_causa6_2.Text.ToString() + "', " +
                        "'" + this.tx_causa6_3.Text.ToString() + "', " +
                        "'" + this.tx_acao_1.Text.ToString() + "', " +
                        "'" + this.tx_acao_2.Text.ToString() + "', " +
                        "'" + this.tx_acao_3.Text.ToString() + "', " +
                        "'" + this.tx_acao_4.Text.ToString() + "', " +
                        "'" + this.tx_acao_5.Text.ToString() + "', " +
                        "'" + this.tx_just_1.Text.ToString() + "', " +
                        "'" + this.tx_just_2.Text.ToString() + "', " +
                        "'" + this.tx_just_3.Text.ToString() + "', " +
                        "'" + this.tx_just_4.Text.ToString() + "', " +
                        "'" + this.tx_just_5.Text.ToString() + "', " +
                        "'" + this.tx_onde_1.Text.ToString() + "', " +
                        "'" + this.tx_onde_2.Text.ToString() + "', " +
                        "'" + this.tx_onde_3.Text.ToString() + "', " +
                        "'" + this.tx_onde_4.Text.ToString() + "', " +
                        "'" + this.tx_onde_5.Text.ToString() + "', " +
                        "'" + this.tx_resp_1.Text.ToString() + "', " +
                        "'" + this.tx_resp_2.Text.ToString() + "', " +
                        "'" + this.tx_resp_3.Text.ToString() + "', " +
                        "'" + this.tx_resp_4.Text.ToString() + "', " +
                        "'" + this.tx_resp_5.Text.ToString() + "', " +
                        "'" + this.tx_prazo_1.Text.ToString() + "', " +
                        "'" + this.tx_prazo_2.Text.ToString() + "', " +
                        "'" + this.tx_prazo_3.Text.ToString() + "', " +
                        "'" + this.tx_prazo_4.Text.ToString() + "', " +
                        "'" + this.tx_prazo_5.Text.ToString() + "', " +
                        "'" + this.tx_como_1.Text.ToString() + "', " +
                        "'" + this.tx_como_2.Text.ToString() + "', " +
                        "'" + this.tx_como_3.Text.ToString() + "', " +
                        "'" + this.tx_como_4.Text.ToString() + "', " +
                        "'" + this.tx_como_5.Text.ToString() + "', " +
                        "'" + this.tx_custo_1.Text.ToString() + "', " +
                        "'" + this.tx_custo_2.Text.ToString() + "', " +
                        "'" + this.tx_custo_3.Text.ToString() + "', " +
                        "'" + this.tx_custo_4.Text.ToString() + "', " +
                        "'" + this.tx_custo_5.Text.ToString() + "', " +
                        "'" + this.tx_concl_1.Text.ToString() + "', " +
                        "'" + this.tx_concl_2.Text.ToString() + "', " +
                        "'" + this.tx_concl_3.Text.ToString() + "', " +
                        "'" + this.tx_concl_4.Text.ToString() + "', " +
                        "'" + this.tx_concl_5.Text.ToString() + "', " +
                        "'" + this.tx_status_1.Text.ToString() + "', " +
                        "'" + this.tx_status_2.Text.ToString() + "', " +
                        "'" + this.tx_status_3.Text.ToString() + "', " +
                        "'" + this.tx_status_4.Text.ToString() + "', " +
                        "'" + this.tx_status_5.Text.ToString() + "', " +                        
                        this.usetor + ", " +
                        "'" + this.tx_efeito.Text.ToString() + "', " +
                        "'" + this.tx_elaborado.Text.ToString() + "', " +
                        "'" + this.tx_aprovado.Text.ToString() + "', " +
                        " (TO_DATE('" + this.dt_plano_acao.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')), " +                                                
                        "'R'," +
                        "SYSDATE, "
                        + ((Usuario)Session["Usuario"]).Id + 
                        ", NULL,NULL,NULL,NULL," +
                        cd_estabelecimento_p + ")";

            OleDbCommand comm_sqltab02 = new OleDbCommand(sqltab02, conn);
            comm_sqltab02.ExecuteNonQuery();

            tempValue = true;
            }
            catch (Exception Ex)
            {
                tempValue = false;

                UtilClasse.Mensagem(this, "Erro ao salvar avaliação!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }

            return tempValue;
        }

        private bool Update()
        {
            bool tempValue = false;

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {

                conn.Open();

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_ISHIKAWA SET " +
                                    " ID_NOTIFICACAO			= '" + this.nr_notificacao.Text.ToString() + "', " +
                                    " IE_ISHIKAWA_CAUSA_1		= 	DECODE('" + this.dl_ishikawa_causa_1.SelectedValue.ToString() + "','0',NULL,'" 
                                                                                  + this.dl_ishikawa_causa_1.SelectedValue.ToString() + "'), " +
                                    " DS_ISHIKAWA_CAUSA_1_COL1	= '" +	this.tx_causa1_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_1_COL2	= '" +	this.tx_causa1_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_1_COL3	= '" +	this.tx_causa1_3.Text.ToString() + "', " +
                                    " IE_ISHIKAWA_CAUSA_2		= 	DECODE('" + this.dl_ishikawa_causa_2.SelectedValue.ToString() + "','0',NULL,'" 
                                                                                  + this.dl_ishikawa_causa_2.SelectedValue.ToString() + "'), " +
                                    " DS_ISHIKAWA_CAUSA_2_COL1	= '" +	this.tx_causa2_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_2_COL2	= '" +	this.tx_causa2_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_2_COL3	= '" +	this.tx_causa2_3.Text.ToString() + "', " +
                                    " IE_ISHIKAWA_CAUSA_3		= 	DECODE('" + this.dl_ishikawa_causa_3.SelectedValue.ToString() + "','0',NULL,'" 
                                                                                  + this.dl_ishikawa_causa_3.SelectedValue.ToString() + "'), " +
                                    " DS_ISHIKAWA_CAUSA_3_COL1	= '" +	this.tx_causa3_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_3_COL2	= '" +	this.tx_causa3_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_3_COL3	= '" +	this.tx_causa3_3.Text.ToString() + "', " +
                                    " IE_ISHIKAWA_CAUSA_4		=   DECODE('" + this.dl_ishikawa_causa_4.SelectedValue.ToString() + "','0',NULL,'" 
                                                                              + this.dl_ishikawa_causa_4.SelectedValue.ToString() + "'), " +
                                    " DS_ISHIKAWA_CAUSA_4_COL1	= '" +	this.tx_causa4_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_4_COL2	= '" +	this.tx_causa4_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_4_COL3	= '" +	this.tx_causa4_3.Text.ToString() + "', " +
                                    " IE_ISHIKAWA_CAUSA_5		=   DECODE('" + this.dl_ishikawa_causa_5.SelectedValue.ToString() + "','0',NULL,'" 
                                                                              + this.dl_ishikawa_causa_5.SelectedValue.ToString() + "'), " +
                                    " DS_ISHIKAWA_CAUSA_5_COL1	= '" +	this.tx_causa5_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_5_COL2	= '" +	this.tx_causa5_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_5_COL3	= '" +	this.tx_causa5_3.Text.ToString() + "', " +
                                    " IE_ISHIKAWA_CAUSA_6		=   DECODE('" + this.dl_ishikawa_causa_6.SelectedValue.ToString() + "','0',NULL,'" 
                                                                              + this.dl_ishikawa_causa_6.SelectedValue.ToString() + "'), " +
                                    " DS_ISHIKAWA_CAUSA_6_COL1	= '" +	this.tx_causa6_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_6_COL2	= '" +	this.tx_causa6_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CAUSA_6_COL3	= '" +	this.tx_causa6_3.Text.ToString() + "', " +
                                    " DT_ALTERACAO = SYSDATE, " + 
                                    " ID_USU_ALTERACAO = " + ((Usuario)Session["Usuario"]).Id + ", " +
                                    " DS_ISHIKAWA_ACAO_LIN1	= '" +	this.tx_acao_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ACAO_LIN2	= '" +	this.tx_acao_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ACAO_LIN3	= '" +	this.tx_acao_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ACAO_LIN4	= '" +	this.tx_acao_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ACAO_LIN5	= '" +	this.tx_acao_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_JUST_LIN1	= '" +	this.tx_just_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_JUST_LIN2	= '" +	this.tx_just_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_JUST_LIN3	= '" +	this.tx_just_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_JUST_LIN4	= '" +	this.tx_just_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_JUST_LIN5	= '" +	this.tx_just_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ONDE_LIN1	= '" +	this.tx_onde_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ONDE_LIN2	= '" +	this.tx_onde_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ONDE_LIN3	= '" +	this.tx_onde_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ONDE_LIN4	= '" +	this.tx_onde_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ONDE_LIN5	= '" +	this.tx_onde_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_RESP_LIN1	= '" +	this.tx_resp_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_RESP_LIN2	= '" +	this.tx_resp_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_RESP_LIN3	= '" +	this.tx_resp_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_RESP_LIN4	= '" +	this.tx_resp_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_RESP_LIN5	= '" +	this.tx_resp_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_PRAZO_LIN1	= '" +	this.tx_prazo_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_PRAZO_LIN2	= '" +	this.tx_prazo_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_PRAZO_LIN3	= '" +	this.tx_prazo_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_PRAZO_LIN4	= '" +	this.tx_prazo_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_PRAZO_LIN5	= '" +	this.tx_prazo_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_COMO_LIN1	    = '" +	this.tx_como_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_COMO_LIN2	    = '" +	this.tx_como_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_COMO_LIN3	    = '" +	this.tx_como_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_COMO_LIN4	    = '" +	this.tx_como_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_COMO_LIN5	    = '" +	this.tx_como_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CUSTO_LIN1	= '" +	this.tx_custo_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CUSTO_LIN2	= '" +	this.tx_custo_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CUSTO_LIN3	= '" +	this.tx_custo_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CUSTO_LIN4	= '" +	this.tx_custo_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CUSTO_LIN5	= '" +	this.tx_custo_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CONCL_LIN1	= '" +	this.tx_concl_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CONCL_LIN2	= '" +	this.tx_concl_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CONCL_LIN3	= '" +	this.tx_concl_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CONCL_LIN4	= '" +	this.tx_concl_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_CONCL_LIN5	= '" +	this.tx_concl_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_STATUS_LIN1	= '" +	this.tx_status_1.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_STATUS_LIN2	= '" +	this.tx_status_2.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_STATUS_LIN3	= '" +	this.tx_status_3.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_STATUS_LIN4	= '" +	this.tx_status_4.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_STATUS_LIN5	= '" +	this.tx_status_5.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_EFEITO = '" + this.tx_efeito.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_ELABORADO	= '" + this.tx_elaborado.Text.ToString() + "', " +
                                    " DS_ISHIKAWA_APROVADO	= '" + this.tx_aprovado.Text.ToString() + "', " +                                    
                                    " DT_ISHIKAWA_DATA = (TO_DATE('" + this.dt_plano_acao.Text.ToString() + "', 'DD/MM/YYYY')), " +                                    
                                    " CD_SETOR_NOTIFICADO		= " + this.usetor + 
                                    " WHERE ID_ISHIKAWA         = " + this.ReturnPegaIdIshikawa +
                                    " AND CD_SETOR_NOTIFICADO		= " + this.usetor + 
                                    " AND CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";


                OleDbCommand comm_sqlUpdate = new OleDbCommand(sqlUpdate, conn);
                comm_sqlUpdate.ExecuteNonQuery();

                tempValue = true;
            }
            catch (Exception Ex)
            {
                tempValue = false;

                UtilClasse.Mensagem(this, "Erro ao salvar a Edição!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }

            return tempValue;
        }

        private char VerificaIshikawa(int uid, int usetor)  
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_NOTIFICACAO, X.CD_SETOR_NOTIFICADO, X.ID_ISHIKAWA " +
                            " from PERI_NOTIFICACAO_ISHIKAWA X " +
                            " where 1=1  " +
                            " AND x.ID_NOTIFICACAO = " + this.uid +
                            " AND X.CD_SETOR_NOTIFICADO = " + this.usetor + "";

                
                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.existeIshikawa = 'S';
                }
                else {
                    this.existeIshikawa = 'N';
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }

            return existeIshikawa;

        }

        private int PegaIdIshikawa(int uid,int usetor) 
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
                string sql = " SELECT  NI.ID_ISHIKAWA,NI.ID_NOTIFICACAO " +
                            " FROM " +
                            "         PERI_NOTIFICACAO          PE," +
                            "         PERI_NOTIFICACAO_ISHIKAWA NI" +
                            " WHERE 1 = 1   " +
                            " AND PE.ID_NOTIFICACAO = NI.ID_NOTIFICACAO" +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NI.CD_SETOR_NOTIFICADO =" + this.usetor + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdIshikawa = Convert.ToInt32(dtdados.Rows[0]["ID_ISHIKAWA"].ToString());                    
                }                
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            } 
            return ReturnPegaIdIshikawa;            
        }
                 
        private void CarregaDadosEdicao(int uid)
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
                            " WHERE S.ID_NOTIFICACAO_SETOR = NI.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP " +
                            ",ni.ID_ISHIKAWA " +
                            ",ni.ID_NOTIFICACAO " +
                            ",ni.IE_ISHIKAWA_CAUSA_1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_1_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_1_COL2 " +
                            ",ni.DS_ISHIKAWA_CAUSA_1_COL3 " +
                            ",ni.IE_ISHIKAWA_CAUSA_2 " +
                            ",ni.DS_ISHIKAWA_CAUSA_2_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_2_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_2_COL3 " +
                            ",ni.IE_ISHIKAWA_CAUSA_3 " +
                            ",ni.DS_ISHIKAWA_CAUSA_3_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_3_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_3_COL3 " +
                            ",ni.IE_ISHIKAWA_CAUSA_4 " +
                            ",ni.DS_ISHIKAWA_CAUSA_4_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_4_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_4_COL3 " +
                            ",ni.IE_ISHIKAWA_CAUSA_5 " +
                            ",ni.DS_ISHIKAWA_CAUSA_5_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_5_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_5_COL3 " +
                            ",ni.IE_ISHIKAWA_CAUSA_6 " +
                            ",ni.DS_ISHIKAWA_CAUSA_6_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_6_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_6_COL3 " +
                            ",ni.IE_SITUACAO  " +
                            ",ni.DT_INCLUSAO " +
                            ",ni.ID_USU_INCLUSAO " +
                            ",ni.DT_ALTERACAO " +
                            ",ni.ID_USU_ALTERACAO " +
                            ",ni.DT_EXCLUSAO " +
                            ",ni.ID_USU_EXCLUSAO " +
                            ",ni.DS_ISHIKAWA_ACAO_LIN1 " +
                            ",ni.DS_ISHIKAWA_ACAO_LIN2 " +
                            ",ni.DS_ISHIKAWA_ACAO_LIN3 " +
                            ",ni.DS_ISHIKAWA_ACAO_LIN4 " +
                            ",ni.DS_ISHIKAWA_ACAO_LIN5 " +
                            ",ni.DS_ISHIKAWA_JUST_LIN1 " +
                            ",ni.DS_ISHIKAWA_JUST_LIN2 " +
                            ",ni.DS_ISHIKAWA_JUST_LIN3 " +
                            ",ni.DS_ISHIKAWA_JUST_LIN4 " +
                            ",ni.DS_ISHIKAWA_JUST_LIN5 " +
                            ",ni.DS_ISHIKAWA_ONDE_LIN1 " +
                            ",ni.DS_ISHIKAWA_ONDE_LIN2 " +
                            ",ni.DS_ISHIKAWA_ONDE_LIN3 " +
                            ",ni.DS_ISHIKAWA_ONDE_LIN4 " +
                            ",ni.DS_ISHIKAWA_ONDE_LIN5 " +
                            ",ni.DS_ISHIKAWA_RESP_LIN1 " +
                            ",ni.DS_ISHIKAWA_RESP_LIN2 " +
                            ",ni.DS_ISHIKAWA_RESP_LIN3 " +
                            ",ni.DS_ISHIKAWA_RESP_LIN4 " +
                            ",ni.DS_ISHIKAWA_RESP_LIN5 " +
                            ",ni.DS_ISHIKAWA_PRAZO_LIN1 " +
                            ",ni.DS_ISHIKAWA_PRAZO_LIN2 " +
                            ",ni.DS_ISHIKAWA_PRAZO_LIN3 " +
                            ",ni.DS_ISHIKAWA_PRAZO_LIN4 " +
                            ",ni.DS_ISHIKAWA_PRAZO_LIN5 " +
                            ",ni.DS_ISHIKAWA_COMO_LIN1 " +
                            ",ni.DS_ISHIKAWA_COMO_LIN2 " +
                            ",ni.DS_ISHIKAWA_COMO_LIN3 " +
                            ",ni.DS_ISHIKAWA_COMO_LIN4 " +
                            ",ni.DS_ISHIKAWA_COMO_LIN5 " +
                            ",ni.DS_ISHIKAWA_CUSTO_LIN1 " +
                            ",ni.DS_ISHIKAWA_CUSTO_LIN2 " +
                            ",ni.DS_ISHIKAWA_CUSTO_LIN3 " +
                            ",ni.DS_ISHIKAWA_CUSTO_LIN4 " +
                            ",ni.DS_ISHIKAWA_CUSTO_LIN5 " +
                            ",ni.DS_ISHIKAWA_CONCL_LIN1 " +
                            ",ni.DS_ISHIKAWA_CONCL_LIN2 " +
                            ",ni.DS_ISHIKAWA_CONCL_LIN3 " +
                            ",ni.DS_ISHIKAWA_CONCL_LIN4 " +
                            ",ni.DS_ISHIKAWA_CONCL_LIN5 " +
                            ",ni.DS_ISHIKAWA_STATUS_LIN1 " +
                            ",ni.DS_ISHIKAWA_STATUS_LIN2 " +
                            ",ni.DS_ISHIKAWA_STATUS_LIN3 " +
                            ",ni.DS_ISHIKAWA_STATUS_LIN4 " +
                            ",ni.DS_ISHIKAWA_STATUS_LIN5  " +
                            ",ni.DS_ISHIKAWA_EFEITO  " +
                            ",ni.DS_ISHIKAWA_ELABORADO " +
                            ",ni.DS_ISHIKAWA_APROVADO " +
                            ",TO_CHAR(ni.DT_ISHIKAWA_DATA, 'DD/MM/YYYY') DT_ISHIKAWA_DATA" +
                            ",RTRIM(TO_CHAR( SUBSTR(PE.NR_NOTIFICACAO, 5, 9) , 'FM999999999999990.99'), '.') NR_NOTIFICACAO " +
                            " from atendimento_paciente_v ap  " +
                            "      ,PERI_NOTIFICACAO pe  " + 
                            "      ,PERI_NOTIFICACAO_ISHIKAWA NI " +
                            " where 1=1 " +
                            //" AND ni.IE_SITUACAO = 'A'"+
                            " and pe.nr_atendimento = ap.NR_ATENDIMENTO(+) " +
                            " and pe.id_notificacao = ni.id_notificacao(+)" +
                            " AND pe.ID_NOTIFICACAO = " + this.uid +
                            " AND NI.CD_SETOR_NOTIFICADO = " + this.usetor +                            
                            " AND PE.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";
                

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao   = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();

                    /* -- Numeração separada por Notificação/Estabelecimento -- */
                    var IdNotificacaoEstab = dtdados.Rows[0]["NR_NOTIFICACAO"].ToString();

                    this.EdicaoIshikawa = Convert.ToInt32(dtdados.Rows[0]["ID_ISHIKAWA"].ToString());

                    var IdProcedente    = Convert.ToString(this.uidprocedente);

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

                    /*-- ISHI --*/

                    this.dl_ishikawa_causa_1.SelectedIndex = this.dl_ishikawa_causa_1.Items.IndexOf(this.dl_ishikawa_causa_1.Items.FindByValue(dtdados.Rows[0]["IE_ISHIKAWA_CAUSA_1"].ToString()));
                    this.dl_ishikawa_causa_2.SelectedIndex = this.dl_ishikawa_causa_2.Items.IndexOf(this.dl_ishikawa_causa_2.Items.FindByValue(dtdados.Rows[0]["IE_ISHIKAWA_CAUSA_2"].ToString()));
                    this.dl_ishikawa_causa_3.SelectedIndex = this.dl_ishikawa_causa_3.Items.IndexOf(this.dl_ishikawa_causa_3.Items.FindByValue(dtdados.Rows[0]["IE_ISHIKAWA_CAUSA_3"].ToString()));
                    this.dl_ishikawa_causa_4.SelectedIndex = this.dl_ishikawa_causa_4.Items.IndexOf(this.dl_ishikawa_causa_4.Items.FindByValue(dtdados.Rows[0]["IE_ISHIKAWA_CAUSA_4"].ToString()));
                    this.dl_ishikawa_causa_5.SelectedIndex = this.dl_ishikawa_causa_5.Items.IndexOf(this.dl_ishikawa_causa_5.Items.FindByValue(dtdados.Rows[0]["IE_ISHIKAWA_CAUSA_5"].ToString()));
                    this.dl_ishikawa_causa_6.SelectedIndex = this.dl_ishikawa_causa_6.Items.IndexOf(this.dl_ishikawa_causa_6.Items.FindByValue(dtdados.Rows[0]["IE_ISHIKAWA_CAUSA_6"].ToString()));

                    this.tx_causa1_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL1"].ToString();
                    this.tx_causa1_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL2"].ToString();
                    this.tx_causa1_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL3"].ToString();
                    this.tx_causa2_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL1"].ToString();
                    this.tx_causa2_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL2"].ToString();
                    this.tx_causa2_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL3"].ToString();
                    this.tx_causa3_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL1"].ToString();
                    this.tx_causa3_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL2"].ToString();
                    this.tx_causa3_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL3"].ToString();
                    this.tx_causa4_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL1"].ToString();
                    this.tx_causa4_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL2"].ToString();
                    this.tx_causa4_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL3"].ToString();
                    this.tx_causa5_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL1"].ToString();
                    this.tx_causa5_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL2"].ToString();
                    this.tx_causa5_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL3"].ToString();
                    this.tx_causa6_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL1"].ToString();
                    this.tx_causa6_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL2"].ToString();
                    this.tx_causa6_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL3"].ToString();

                    this.tx_acao_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_ACAO_LIN1"].ToString();
                    this.tx_acao_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_ACAO_LIN2"].ToString();
                    this.tx_acao_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_ACAO_LIN3"].ToString();
                    this.tx_acao_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_ACAO_LIN4"].ToString();
                    this.tx_acao_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_ACAO_LIN5"].ToString();
                    this.tx_just_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_JUST_LIN1"].ToString();
                    this.tx_just_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_JUST_LIN2"].ToString();
                    this.tx_just_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_JUST_LIN3"].ToString();
                    this.tx_just_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_JUST_LIN4"].ToString();
                    this.tx_just_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_JUST_LIN5"].ToString();
                    this.tx_onde_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_ONDE_LIN1"].ToString();
                    this.tx_onde_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_ONDE_LIN2"].ToString();
                    this.tx_onde_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_ONDE_LIN3"].ToString();
                    this.tx_onde_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_ONDE_LIN4"].ToString();
                    this.tx_onde_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_ONDE_LIN5"].ToString();
                    this.tx_resp_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_RESP_LIN1"].ToString();
                    this.tx_resp_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_RESP_LIN2"].ToString();
                    this.tx_resp_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_RESP_LIN3"].ToString();
                    this.tx_resp_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_RESP_LIN4"].ToString();
                    this.tx_resp_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_RESP_LIN5"].ToString();
                    this.tx_prazo_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN1"].ToString();
                    this.tx_prazo_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN2"].ToString();
                    this.tx_prazo_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN3"].ToString();
                    this.tx_prazo_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN4"].ToString();
                    this.tx_prazo_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN5"].ToString();
                    this.tx_como_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_COMO_LIN1"].ToString();
                    this.tx_como_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_COMO_LIN2"].ToString();
                    this.tx_como_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_COMO_LIN3"].ToString();
                    this.tx_como_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_COMO_LIN4"].ToString();
                    this.tx_como_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_COMO_LIN5"].ToString();
                    this.tx_custo_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN1"].ToString();
                    this.tx_custo_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN2"].ToString();
                    this.tx_custo_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN3"].ToString();
                    this.tx_custo_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN4"].ToString();
                    this.tx_custo_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN5"].ToString();
                    this.tx_concl_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_CONCL_LIN1"].ToString();
                    this.tx_concl_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_CONCL_LIN2"].ToString();
                    this.tx_concl_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_CONCL_LIN3"].ToString();
                    this.tx_concl_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_CONCL_LIN4"].ToString();
                    this.tx_concl_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_CONCL_LIN5"].ToString();
                    this.tx_status_1.Text = dtdados.Rows[0]["DS_ISHIKAWA_STATUS_LIN1"].ToString();
                    this.tx_status_2.Text = dtdados.Rows[0]["DS_ISHIKAWA_STATUS_LIN2"].ToString();
                    this.tx_status_3.Text = dtdados.Rows[0]["DS_ISHIKAWA_STATUS_LIN3"].ToString();
                    this.tx_status_4.Text = dtdados.Rows[0]["DS_ISHIKAWA_STATUS_LIN4"].ToString();
                    this.tx_status_5.Text = dtdados.Rows[0]["DS_ISHIKAWA_STATUS_LIN5"].ToString();
                    this.tx_efeito.Text = dtdados.Rows[0]["DS_ISHIKAWA_EFEITO"].ToString();
                    this.tx_elaborado.Text = dtdados.Rows[0]["DS_ISHIKAWA_ELABORADO"].ToString();
                    this.tx_aprovado.Text = dtdados.Rows[0]["DS_ISHIKAWA_APROVADO"].ToString();
                    this.dt_plano_acao.Text = dtdados.Rows[0]["DT_ISHIKAWA_DATA"].ToString();

                    /*  se IE_SITUACAO = A -> Enviado a Qualidade ,botão salvar desabilitado*/
                    String IE_Situacao_Envio = dtdados.Rows[0]["IE_SITUACAO"].ToString();
                    if (IE_Situacao_Envio == "A")
                    {
                        this.bt_gravar.Enabled = false;
                    } 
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
                            " ,SUBSTR(OBTER_NOME_SETOR(Ap.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR,  " +
                            " ap.DT_ENTRADA, " +
                            " to_char(AP.DT_ENTRADA, 'dd/mm/yyyy') DT_INTERNACAO, " +
                            " to_char(AP.DT_ENTRADA, 'hh24:mi') HR_ENTRADA, " +
                            " (SELECT S.DS_NOTIFICACAO_SETOR " +
                            " FROM PERI_NOTIFICACAO_SETOR S " +
                            " WHERE S.ID_NOTIFICACAO_SETOR = PE.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP " +
                            " ,RTRIM(TO_CHAR( SUBSTR(PE.NR_NOTIFICACAO, 5, 9) , 'FM999999999999990.99'), '.') NR_NOTIFICACAO " +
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
                    /* -- Numeração separada por Notificação/Estabelecimento -- */
                    var IdNotificacaoEstab = dtdados.Rows[0]["NR_NOTIFICACAO"].ToString();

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
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }

        
    }
}