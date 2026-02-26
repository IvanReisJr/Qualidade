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
    public partial class Ql_Notificacao_Reabordagens : System.Web.UI.Page
    {
            private int uid;
            private int usetor;
            private int uidprocedente;
            private string cd_estabelecimento_p;
            private char existeReabordagens;
            private int EdicaoReabordagens;
            private int ReturnPegaIdReabordagens;
            

        protected void Page_Load(object sender, EventArgs e)
        {
            
            /* Recebendo de Ql_Notificacao_Incidente_Lista_Usu como parametro do Grid*/
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uidprocedente = Convert.ToInt32(Request.QueryString["idprocedente"]); 
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            this.LiteralForm.Text = "Formulário de Análise de REABORDAGENS CIRÚRGICAS";
            this.Literal1.Text = "1-Identificação da Paciente:";
            this.Literal2.Text = "2-Investigação:";
            this.Literal3.Text = "3- Reabordagem Cirúrgica:";
            this.Literal3_1.Text = "3.1 - Motivo do retorno da paciente ao Centro Cirúrgico:";
            this.Literal4.Text = "4- Itens de Segurança conformes/checados na 1ª internação:";
            this.Literal5.Text = "5- Observações complementares:";
            this.Literal6.Text = "6 - Laudo da Patologia/Hipótese Diagnóstica:";
            this.Literal7.Text = "7- Desfecho do evento:";
            this.Literal8.Text = "8- Análise dos Fatores Contribuintes:";
            this.Literal8_1.Text = "Recomendações";
            this.Literal9.Text = "9- Mudanças implementadas:";

            //Reabordagens
            existeReabordagens = this.VerificaReabordagens(uid, usetor);
            ReturnPegaIdReabordagens = this.PegaIdReabordagens(uid, usetor);            

            if (!this.IsPostBack)
            {
                if (this.Dt_ReabData.Text.ToString() == string.Empty)
                {
                    this.Dt_ReabData.Text = DateTime.Today.ToShortDateString();
                }

                if (this.existeReabordagens == 'S')
                {
                    this.CarregaDadosEdicao(uid); 
                    this.bt_enviar.Text = "Editar";
                }
                else
                {
                    this.CarregaDadosInsert(uid);
                    this.bt_enviar.Text = "Cadastrar";
                }                
            }
            this.Tx_Investigacao.Focus();
        }

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
            string IeIncluirOk = "OK";
            string IeRetornoOk = "OK";

            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    if (this.ValidaForm())
                    {
                        if (this.existeReabordagens == 'S')
                        {
                            this.Update(); 
                            IeIncluirOk = "S";
                            IeRetornoOk = "S";
                            //UtilClasse.Mensagem(this, "Dados atualizados com sucesso!", null);
                        }
                        else
                        {                   
                            this.Salvar();
                            IeIncluirOk = "S";
                            IeRetornoOk = "S";
                            //UtilClasse.Mensagem(this, "Dados arquivados com sucesso!", null);
                        }

                        //Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
                    }
                    else
                    {
                        IeIncluirOk = "N"; 
                        //UtilClasse.Mensagem(this, "Formulário possui campos inválidos!", null);
                    }                                        
                }      
            }
            catch 
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }

            if (IeIncluirOk == "S")
            {
                UtilClasse.Mensagem(this, "Dados arquivados com sucesso!", null);
            }
            if (IeIncluirOk == "N")
            {
                UtilClasse.Mensagem(this, "Formulário possui campos inválidos!", null);
            }

            if (IeRetornoOk == "S")
            {
                Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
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
                    //Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
                }
            }
            catch (Exception Ex)
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }

            if (IeRetornoOk == "S")
            {
                Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
            }
        }

        private bool ValidaForm()
        {
            bool ResultadoValida = true;
            
            var xx = Rd_SegurancaA.SelectedIndex;

            if (Rd_SegurancaA.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item A de Segurança!", null);
                this.Rd_SegurancaA.Focus();
            }
            if (Rd_SegurancaB.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item B de Segurança!", null);
                this.Rd_SegurancaB.Focus();
            }
            if (Rd_SegurancaC.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item C de Segurança!", null);
                this.Rd_SegurancaC.Focus();
            }
            if (Rd_SegurancaD.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item D de Segurança!", null);
                this.Rd_SegurancaD.Focus();
            }
            if (Rd_SegurancaE.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item E de Segurança!", null);
                this.Rd_SegurancaE.Focus();
            }
            if (Rd_SegurancaF.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item F de Segurança!", null);
                this.Rd_SegurancaF.Focus();
            }
            if (Rd_SegurancaG.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item G de Segurança!", null);
                this.Rd_SegurancaG.Focus();
            }
            if (Rd_SegurancaH.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item H de Segurança!", null);
                this.Rd_SegurancaH.Focus();
            }
            if (Rd_SegurancaI.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item I de Segurança!", null);
                this.Rd_SegurancaI.Focus();
            }
            if (Rd_SegurancaJ.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item J de Segurança!", null);
                this.Rd_SegurancaJ.Focus();
            }
            if (Rd_SegurancaK.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item K de Segurança!", null);
                this.Rd_SegurancaK.Focus();
            }
            if (Rd_SegurancaL.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item L de Segurança!", null);
                this.Rd_SegurancaL.Focus();
            }
            if (Rd_SegurancaM.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item M de Segurança!", null);
                this.Rd_SegurancaM.Focus();
            }
            if (Rd_SegurancaN.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item N de Segurança!", null);
                this.Rd_SegurancaN.Focus();
            }
            if (Rd_SegurancaO.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item O de Segurança!", null);
                this.Rd_SegurancaO.Focus();
            }
            if (Rd_SegurancaP.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item P de Segurança!", null);
                this.Rd_SegurancaP.Focus();
            }
            if (Rd_SegurancaQ.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item Q de Segurança!", null);
                this.Rd_SegurancaQ.Focus();
            }
            if (Rd_SegurancaR.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido:  Item R de Segurança!", null);
                this.Rd_SegurancaR.Focus();
            }




            return ResultadoValida;
        }

        //Update
        private void Update()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_REABORDAGENS SET " +                                
                                " CD_SETOR_NOTIFICADO		= " + this.usetor + ", " +
                                " DS_IDENTIFICACAO          = '" + this.Tx_Identificacao.Text.ToString() + "', " +
                                " DS_INVESTIGACAO           = '" + this.Tx_Investigacao.Text.ToString() + "', " +
                                " IE_REABATE48HR            = " +	Convert.ToString(this.Ch_ReabAte48hr.Checked ? "'S'" : "'N'") + ", " +
                                " IE_REABENTRE48HR          = " + Convert.ToString(this.Ch_ReabEntre48hr.Checked ? "'S'" : "'N'") + ", " +
                                " DT_REABDATA               = (TO_DATE('" + this.Dt_ReabData.Text.ToString() + "', 'DD/MM/YYYY')), " +      
                                " IE_LOCAL                  = '" + this.	Rd_Local.SelectedValue.ToString() + "', " +
                                " IE_REABNEONATAL           = " +	Convert.ToString(this.Ch_ReabNeonatal.Checked ? "'S'" : "'N'") + ", " +
                                " IE_REABCARDIACA           = " +	Convert.ToString(this.Ch_ReabCardiaca.Checked ? "'S'" : "'N'") + ", " +
                                " IE_REABGINECOLOGICA       = " +	Convert.ToString(this.Ch_ReabGinecologica.Checked ? "'S'" : "'N'") + ", " +
                                " IE_REABOBSTETRICA         = " +	Convert.ToString(this.Ch_ReabObstetrica.Checked ? "'S'" : "'N'") + ", " +
                                " IE_REABPLASTICA           = " +	Convert.ToString(this.Ch_ReabPlastica.Checked ? "'S'" : "'N'") + ", " +
                                " DS_REABOUTRAS             = '" + this.Tx_ReabOutras.Text.ToString() + "', " +
                                " IE_RETANESTESICAS         = " +	Convert.ToString(this.Ch_RetAnestesicas.Checked ? "'S'" : "'N'") + ", " +
                                " DS_RETANESTESICASESP      = '" + this.Tx_RetAnestesicasEsp.Text.ToString() + "', " +
                                " IE_RETCIRURGICAS          = " +	Convert.ToString(this.Ch_RetCirurgicas.Checked ? "'S'" : "'N'") + ", " +
                                " DS_RETCIRURGICASESP       = '" + this.Tx_RetCirurgicasEsp.Text.ToString() + "', " +
                                " IE_RETHEMOTRANSFUSAO      = " +	Convert.ToString(this.Ch_Rethemotransfusao.Checked ? "'S'" : "'N'") + ", " +
                                " DS_RETHEMOTRANSFUSAOQUAL  = '" + this.Tx_RethemotransfusaoQual.Text.ToString() + "', " +
                                " IE_RETESTRATEGICO         = " +	Convert.ToString(this.Ch_RetEstrategico.Checked ? "'S'" : "'N'") + ", " +
                                " IE_SEGURANCAA             = '" + this.Rd_SegurancaA.SelectedValue.ToString() + "', " +
                                " DS_SEGURANCAAOBS          = '" + this.Tx_SegurancaAObs.Text.ToString() + "', " +
                                " IE_SEGURANCAB             = '" + this.Rd_SegurancaB.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAC             = '" + this.Rd_SegurancaC.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAD             = '" + this.Rd_SegurancaD.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAE             = '" + this.Rd_SegurancaE.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAF             = '" + this.Rd_SegurancaF.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAG             = '" + this.Rd_SegurancaG.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAH             = '" + this.Rd_SegurancaH.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAI             = '" + this.Rd_SegurancaI.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAJ             = '" + this.Rd_SegurancaJ.SelectedValue.ToString() + "', " +
                                " DS_SEGURANCAJOBS          = '" + this.Tx_SegurancaJObs.Text.ToString() + "', " +
                                " IE_SEGURANCAK             = '" + this.Rd_SegurancaK.SelectedValue.ToString() + "', " +
                                " DS_SEGURANCAKOBS          = '" + this.Tx_SegurancaKObs.Text.ToString() + "', " +
                                " IE_SEGURANCAL             = '" + this.Rd_SegurancaL.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAM             = '" + this.Rd_SegurancaM.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAN             = '" + this.Rd_SegurancaN.SelectedValue.ToString() + "', " +
                                " DS_SEGURANCANOBS          = '" + this.Tx_SegurancaNObs.Text.ToString() + "', " +
                                " IE_SEGURANCAO             = '" + this.Rd_SegurancaO.SelectedValue.ToString() + "', " +
                                " DS_SEGURANCAOOBS          = '" + this.Tx_SegurancaOObs.Text.ToString() + "', " +
                                " IE_SEGURANCAP             = '" + this.Rd_SegurancaP.SelectedValue.ToString() + "', " +
                                " IE_SEGURANCAQ             = '" + this.Rd_SegurancaQ.SelectedValue.ToString() + "', " +
                                " DS_SEGURANCAQDIAS         = '" + this.Tx_SegurancaQDias.Text.ToString() + "', " +
                                " IE_SEGURANCAR             = '" + this.Rd_SegurancaR.SelectedValue.ToString() + "', " +
                                //" DS_DESFECHOHTA            = '" + this.Tx_DesfechoHta.Text.ToString() + "', " +
                                //" DS_DESFECHOBAKRI          = '" + this.Tx_DesfechoBakri.Text.ToString() + "', " +
                                //" DS_DESFECHOSUTURA         = '" + this.Tx_DesfechoSutura.Text.ToString() + "', " +
                                //" DS_DESFECHOCURETAGEM      = '" + this.Tx_DesfechoCuretagem.Text.ToString() + "', " +
                                //" DS_DESFECHOPARALISIA      = '" + this.Tx_DesfechoParalisia.Text.ToString() + "', " +
                                //" DS_DESFECHOSEQUELAS       = '" + this.Tx_DesfechoSequelas.Text.ToString() + "', " +
                                //" DS_DESFECHOOBITO          = '" + this.Tx_DesfechoObito.Text.ToString() + "', " +
                                //" DS_DESFECHOOUTROS         = '" + this.Tx_DesfechoOutros.Text.ToString() + "', " +
                                " DS_DESFECHOHIST            = '" + this.Tx_DesfechoHisterec.Text.ToString() + "', " +
                                " DS_DESFECHOBAKRI          = '" + this.Tx_DesfechoBakri.Text.ToString() + "', " +
                                " DS_DESFECHOCURETAGEM      = '" + this.Tx_DesfechoCuretagem.Text.ToString() + "', " +
                                " DS_DESFECHOESTESICO      = '" + this.Tx_Desfechoanestesico.Text.ToString() + "', " +
                                " DS_DESFECHOPCR       		= '" + this.Tx_Desfechopcr.Text.ToString() + "', " +
                                " DS_DESFECHOLESAO          = '" + this.Tx_DesfechoLesao.Text.ToString() + "', " +
                                " DS_DESFECHOOUTROS         = '" + this.Tx_DesfechoOutros.Text.ToString() + "', " +
                                " DS_ANALISEPACIENTE        = '" + this.Tx_AnalisePaciente.Text.ToString() + "', " +
                                " DS_ANALISEPACIENTEREC     = '" + this.Tx_AnalisePacienteRec.Text.ToString() + "', " +
                                " DS_ANALISETAREFA          = '" + this.Tx_AnaliseTarefa.Text.ToString() + "', " +
                                " DS_ANALISETAREFAREC       = '" + this.Tx_AnaliseTarefaRec.Text.ToString() + "', " +
                                " DS_ANALISEEQUIPE          = '" + this.Tx_AnaliseEquipe.Text.ToString() + "', " +
                                " DS_ANALISEEQUIPEREC       = '" + this.Tx_AnaliseEquipeRec.Text.ToString() + "', " +
                                " DS_ANALISEINDIVIDUAIS     = '" + this.Tx_AnaliseIndividuais.Text.ToString() + "', " +
                                " DS_ANALISEINDIVIDUAISREC  = '" + this.Tx_AnaliseIndividuaisRec.Text.ToString() + "', " +
                                " DS_ANALISEAMBIENTE        = '" + this.Tx_AnaliseAmbiente.Text.ToString() + "', " +
                                " DS_ANALISEAMBIENTEREC     = '" + this.Tx_AnaliseAmbienteRec.Text.ToString() + "', " +
                                " DS_ANALISEORGANIZAC       = '" + this.Tx_AnaliseOrganizac.Text.ToString() + "', " +
                                " DS_ANALISEORGANIZACREC    = '" + this.Tx_AnaliseOrganizacRec.Text.ToString() + "', " +
                                " DS_MUDANCAS               = '" + this.Tx_Mudancas.Text.ToString() + "', " +
                                " DS_OBSERVACOES            = '" + this.Tx_Observacoes.Text.ToString() + "', " +
                                " DS_LAUDO                  = '" + this.Tx_Laudo.Text.ToString() + "', " +
                                " ie_situacao			    = 'A', " +
                                " DT_ALTERACAO              = SYSDATE, " +		
                                " ID_USU_ALTERACAO	        = " + ((Usuario)Session["Usuario"]).Id +                                
                                " WHERE ID_REABORDAGENS     = " + this.ReturnPegaIdReabordagens +
                                " AND CD_SETOR_NOTIFICADO		= " + this.usetor +                                 
                                " AND CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";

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

        //Salvar
        private void Salvar()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_REABORDAGENS),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_REABORDAGENS";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_REABORDAGENS " +
                                    /*--------*/
                                    " (ID_REABORDAGENS " +
                                    " ,ID_NOTIFICACAO " +
                                    " ,CD_SETOR_NOTIFICADO " +
                                    " ,DS_IDENTIFICACAO " +
                                    " ,DS_INVESTIGACAO " +
                                    " ,IE_REABATE48HR " +
                                    " ,IE_REABENTRE48HR " +
                                    " ,DT_REABDATA " +
                                    " ,IE_LOCAL " +
                                    " ,IE_REABNEONATAL " +
                                    " ,IE_REABCARDIACA " +
                                    " ,IE_REABGINECOLOGICA " +
                                    " ,IE_REABOBSTETRICA " +
                                    " ,IE_REABPLASTICA " +
                                    " ,DS_REABOUTRAS " +
                                    " ,IE_RETANESTESICAS " +
                                    " ,DS_RETANESTESICASESP " +
                                    " ,IE_RETCIRURGICAS " +
                                    " ,DS_RETCIRURGICASESP " +
                                    " ,IE_RETHEMOTRANSFUSAO " +
                                    " ,DS_RETHEMOTRANSFUSAOQUAL " +
                                    " ,IE_RETESTRATEGICO " +
                                    " ,IE_SEGURANCAA " +
                                    " ,DS_SEGURANCAAOBS " +
                                    " ,IE_SEGURANCAB " +
                                    " ,IE_SEGURANCAC " +
                                    " ,IE_SEGURANCAD " +
                                    " ,IE_SEGURANCAE " +
                                    " ,IE_SEGURANCAF " +
                                    " ,IE_SEGURANCAG " +
                                    " ,IE_SEGURANCAH " +
                                    " ,IE_SEGURANCAI " +
                                    " ,IE_SEGURANCAJ " +
                                    " ,DS_SEGURANCAJOBS " +
                                    " ,IE_SEGURANCAK " +
                                    " ,DS_SEGURANCAKOBS " +
                                    " ,IE_SEGURANCAL " +
                                    " ,IE_SEGURANCAM " +
                                    " ,IE_SEGURANCAN " +
                                    " ,DS_SEGURANCANOBS " +
                                    " ,IE_SEGURANCAO " +
                                    " ,DS_SEGURANCAOOBS " +
                                    " ,IE_SEGURANCAP " +
                                    " ,IE_SEGURANCAQ " +
                                    " ,DS_SEGURANCAQDIAS " +
                                    " ,IE_SEGURANCAR " +
                                    //" ,DS_DESFECHOHTA " +
                                    //" ,DS_DESFECHOBAKRI " +
                                    //" ,DS_DESFECHOSUTURA " +
                                    //" ,DS_DESFECHOCURETAGEM " +
                                    //" ,DS_DESFECHOPARALISIA " +
                                    //" ,DS_DESFECHOSEQUELAS " +
                                    //" ,DS_DESFECHOOBITO " +
                                    //" ,DS_DESFECHOOUTROS " +
                                    " ,DS_DESFECHOHIST " +
                                    " ,DS_DESFECHOBAKRI	 " +
                                    " ,DS_DESFECHOCURETAGEM " +
                                    " ,DS_DESFECHOESTESICO " +
                                    " ,DS_DESFECHOPCR " +
                                    " ,DS_DESFECHOLESAO " +
                                    " ,DS_DESFECHOOUTROS " +	
                                    " ,DS_ANALISEPACIENTE " +
                                    " ,DS_ANALISEPACIENTEREC " +
                                    " ,DS_ANALISETAREFA " +
                                    " ,DS_ANALISETAREFAREC " +
                                    " ,DS_ANALISEEQUIPE " +
                                    " ,DS_ANALISEEQUIPEREC " +
                                    " ,DS_ANALISEINDIVIDUAIS " +
                                    " ,DS_ANALISEINDIVIDUAISREC " +
                                    " ,DS_ANALISEAMBIENTE " +
                                    " ,DS_ANALISEAMBIENTEREC " +
                                    " ,DS_ANALISEORGANIZAC " +
                                    " ,DS_ANALISEORGANIZACREC " +
                                    " ,DS_MUDANCAS " +
                                    " ,DS_OBSERVACOES " +
                                    " ,DS_LAUDO " +
                                    " ,IE_SITUACAO " +
                                    " ,DT_INCLUSAO " +
                                    " ,ID_USU_INCLUSAO " +
                                    " ,DT_ALTERACAO " +
                                    " ,ID_USU_ALTERACAO " +
                                    " ,DT_EXCLUSAO " +
                                    " ,ID_USU_EXCLUSAO" +
                                    " ,CD_ESTABELECIMENTO)" + 
                                   " VALUES("
                                   + IdNotificacaoNew + ", " +
                                   "" + this.uid + ", " +
                                   //((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                   this.usetor + ", " +
                                    "'" + this.Tx_Identificacao.Text.ToString() + "', " +		
                                    "'" + this.Tx_Investigacao.Text.ToString() + "', " +		
                                    "" + Convert.ToString(this.Ch_ReabAte48hr.Checked ? "'S'" : "'N'") + ", " +		
                                    "" + Convert.ToString(this.Ch_ReabEntre48hr.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_ReabData.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "'" + this.	Rd_Local.SelectedValue.ToString() + "', " +		
                                    "" + Convert.ToString(this.Ch_ReabNeonatal.Checked ? "'S'" : "'N'") + ", " +		
                                    "" + Convert.ToString(this.Ch_ReabCardiaca.Checked ? "'S'" : "'N'") + ", " +		
                                    "" + Convert.ToString(this.Ch_ReabGinecologica.Checked ? "'S'" : "'N'") + ", " +		
                                    "" + Convert.ToString(this.Ch_ReabObstetrica.Checked ? "'S'" : "'N'") + ", " +		
                                    "" + Convert.ToString(this.Ch_ReabPlastica.Checked ? "'S'" : "'N'") + ", " +		
                                    "'" + this.	Tx_ReabOutras.Text.ToString() + "', " +		
                                    "" + Convert.ToString(this.Ch_RetAnestesicas.Checked ? "'S'" : "'N'") + ", " +		
                                    "'" + this.	Tx_RetAnestesicasEsp.Text.ToString() + "', " +		
                                    "" + Convert.ToString(this.Ch_RetCirurgicas.Checked ? "'S'" : "'N'") + ", " +		
                                    "'" + this.	Tx_RetCirurgicasEsp.Text.ToString() + "', " +		
                                    "" + Convert.ToString(this.Ch_Rethemotransfusao.Checked ? "'S'" : "'N'") + ", " +		
                                    "'" + this.	Tx_RethemotransfusaoQual.Text.ToString() + "', " +		
                                    "" + Convert.ToString(this.Ch_RetEstrategico.Checked ? "'S'" : "'N'") + ", " +		
                                    "'" + this.Rd_SegurancaA.SelectedValue.ToString() + "', " +		
                                    "'" + this.Tx_SegurancaAObs.Text.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaB.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaC.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaD.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaE.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaF.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaG.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaH.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaI.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaJ.SelectedValue.ToString() + "', " +		
                                    "'" + this.Tx_SegurancaJObs.Text.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaK.SelectedValue.ToString() + "', " +		
                                    "'" + this.Tx_SegurancaKObs.Text.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaL.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaM.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaN.SelectedValue.ToString() + "', " +		
                                    "'" + this.Tx_SegurancaNObs.Text.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaO.SelectedValue.ToString() + "', " +		
                                    "'" + this.Tx_SegurancaOObs.Text.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaP.SelectedValue.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaQ.SelectedValue.ToString() + "', " +		
                                    "'" + this.Tx_SegurancaQDias.Text.ToString() + "', " +		
                                    "'" + this.Rd_SegurancaR.SelectedValue.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoHta.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoBakri.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoSutura.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoCuretagem.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoParalisia.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoSequelas.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoObito.Text.ToString() + "', " +
                                    //"'" + this.Tx_DesfechoOutros.Text.ToString() + "', " +
                                    "'" + this.Tx_DesfechoHisterec.Text.ToString() + "', " +
                                    "'" + this.Tx_DesfechoBakri.Text.ToString() + "', " +
                                    "'" + this.Tx_DesfechoCuretagem.Text.ToString() + "', " +
                                    "'" + this.Tx_Desfechoanestesico.Text.ToString() + "', " +
                                    "'" + this.Tx_Desfechopcr.Text.ToString() + "', " +
                                    "'" + this.Tx_DesfechoLesao.Text.ToString() + "', " +
                                    "'" + this.Tx_DesfechoOutros.Text.ToString() + "', " +			
                                    "'" + this.Tx_AnalisePaciente.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnalisePacienteRec.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseTarefa.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseTarefaRec.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseEquipe.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseEquipeRec.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseIndividuais.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseIndividuaisRec.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseAmbiente.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseAmbienteRec.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseOrganizac.Text.ToString() + "', " +		
                                    "'" + this.Tx_AnaliseOrganizacRec.Text.ToString() + "', " +		
                                    "'" + this.Tx_Mudancas.Text.ToString() + "', " +
                                    "'" + this.Tx_Observacoes.Text.ToString() + "', " +
                                    "'" + this.Tx_Laudo.Text.ToString() + "', " +
                                    "'A'," +			
                                    "SYSDATE, " 				
                                    + ((Usuario)Session["Usuario"]).Id +
                                    ", NULL,NULL,NULL,NULL," +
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

        //VerificaReabordagens
        private char VerificaReabordagens(int uid, int usetor) 
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_NOTIFICACAO, X.CD_SETOR_NOTIFICADO, X.ID_REABORDAGENS" +
                            " from PERI_NOTIFICACAO_REABORDAGENS X " +
                            " where 1=1  " +
                            " AND x.ID_NOTIFICACAO = " + this.uid +
                            " AND X.CD_SETOR_NOTIFICADO = " + this.usetor + "";
                            //" AND X.CD_SETOR_NOTIFICADO = "
                            //+ ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.existeReabordagens = 'S';
                }
                else
                {
                    this.existeReabordagens = 'N';
                }

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }

            return existeReabordagens;

        }

        //PegaIdReabordagens
        private int PegaIdReabordagens(int uid, int usetor) 
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT  NR.ID_REABORDAGENS,NR.ID_NOTIFICACAO " +
                            " FROM " +
                            "         PERI_NOTIFICACAO          PE," +
                            "         PERI_NOTIFICACAO_REABORDAGENS NR" +
                            " WHERE 1 = 1   " +
                            " AND PE.ID_NOTIFICACAO = NR.ID_NOTIFICACAO" +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NR.CD_SETOR_NOTIFICADO =" + this.usetor + "";
                            //" AND NR.CD_SETOR_NOTIFICADO =" +
                            // ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdReabordagens = Convert.ToInt32(dtdados.Rows[0]["ID_REABORDAGENS"].ToString());
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            return ReturnPegaIdReabordagens;
        }

        //CarregaDadosEdicao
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
                            " ,AP.DT_INTERNACAO,AP.HR_ENTRADA " +
                            "  " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            " FROM PERI_NOTIFICACAO_SETOR S " +
                            " WHERE S.ID_NOTIFICACAO_SETOR = NR.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            //" ,PERI_CONCAT_CHAR_F(' - ', " +
                            //"   DECODE(PE.CD_GQ_SETOR_1 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                                FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                                WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            //"                         ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR                       " +
                            //"                                FROM PERI_NOTIFICACAO_SETOR C                           " +
                            //"                                WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            //"                         ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                           FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                           WHERE C.ID_NOTIFICACAO_SETOR = PE.CD_GQ_SETOR_1)) " +
                            //"           " +
                            //" ,DECODE(PE.CD_GQ_SETOR_2 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2) " +
                            //"                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2)  " +
                            //"                        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                          FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                           WHERE C.ID_NOTIFICACAO_SETOR = PE.CD_GQ_SETOR_2)) " +
                            //"           " +
                            //" ,DECODE(PE.CD_GQ_SETOR_3 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            //"                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            //"                        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                          FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                          WHERE C.ID_NOTIFICACAO_SETOR = PE.CD_GQ_SETOR_3))  " +
                            //" ) CD_SETOR_NOTIFICADO   " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(NVL(AP.CD_MEDICO_RESP,'0'), NULL),1,120) NM_MEDICO_RESP " +

                            /*-- Campo da tela--*/
                            " ,NR.DS_IDENTIFICACAO " +
                            " ,NR.DS_INVESTIGACAO " +
                            " ,NR.IE_REABATE48HR " +
                            " ,NR.IE_REABENTRE48HR " +
                            " ,TO_CHAR(NR.DT_REABDATA, 'DD/MM/YYYY') DT_REABDATA " +
                            " ,NR.IE_LOCAL " +
                            " ,NR.IE_REABNEONATAL " +
                            " ,NR.IE_REABCARDIACA " +
                            " ,NR.IE_REABGINECOLOGICA " +
                            " ,NR.IE_REABOBSTETRICA " +
                            " ,NR.IE_REABPLASTICA " +
                            " ,NR.DS_REABOUTRAS " +
                            " ,NR.IE_RETANESTESICAS " +
                            " ,NR.DS_RETANESTESICASESP " +
                            " ,NR.IE_RETCIRURGICAS " +
                            " ,NR.DS_RETCIRURGICASESP " +
                            " ,NR.IE_RETHEMOTRANSFUSAO " +
                            " ,NR.DS_RETHEMOTRANSFUSAOQUAL " +
                            " ,NR.IE_RETESTRATEGICO " +
                            " ,NR.IE_SEGURANCAA " +
                            " ,NR.DS_SEGURANCAAOBS " +
                            " ,NR.IE_SEGURANCAB " +
                            " ,NR.IE_SEGURANCAC " +
                            " ,NR.IE_SEGURANCAD " +
                            " ,NR.IE_SEGURANCAE " +
                            " ,NR.IE_SEGURANCAF " +
                            " ,NR.IE_SEGURANCAG " +
                            " ,NR.IE_SEGURANCAH " +
                            " ,NR.IE_SEGURANCAI " +
                            " ,NR.IE_SEGURANCAJ " +
                            " ,NR.DS_SEGURANCAJOBS " +
                            " ,NR.IE_SEGURANCAK " +
                            " ,NR.DS_SEGURANCAKOBS " +
                            " ,NR.IE_SEGURANCAL " +
                            " ,NR.IE_SEGURANCAM " +
                            " ,NR.IE_SEGURANCAN " +
                            " ,NR.DS_SEGURANCANOBS " +
                            " ,NR.IE_SEGURANCAO " +
                            " ,NR.DS_SEGURANCAOOBS " +
                            " ,NR.IE_SEGURANCAP " +
                            " ,NR.IE_SEGURANCAQ " +
                            " ,NR.DS_SEGURANCAQDIAS " +
                            " ,NR.IE_SEGURANCAR " +
                            //" ,NR.DS_DESFECHOHTA " +
                            //" ,NR.DS_DESFECHOBAKRI " +
                            //" ,NR.DS_DESFECHOSUTURA " +
                            //" ,NR.DS_DESFECHOCURETAGEM " +
                            //" ,NR.DS_DESFECHOPARALISIA " +
                            //" ,NR.DS_DESFECHOSEQUELAS " +
                            //" ,NR.DS_DESFECHOOBITO " +
                            //" ,NR.DS_DESFECHOOUTROS " +
                            " ,DS_DESFECHOHIST " +
                            " ,DS_DESFECHOBAKRI	 " +
                            " ,DS_DESFECHOCURETAGEM " +
                            " ,DS_DESFECHOESTESICO " +
                            " ,DS_DESFECHOPCR " +
                            " ,DS_DESFECHOLESAO " +
                            " ,DS_DESFECHOOUTROS " +	
                            " ,NR.DS_ANALISEPACIENTE " +
                            " ,NR.DS_ANALISEPACIENTEREC " +
                            " ,NR.DS_ANALISETAREFA " +
                            " ,NR.DS_ANALISETAREFAREC " +
                            " ,NR.DS_ANALISEEQUIPE " +
                            " ,NR.DS_ANALISEEQUIPEREC " +
                            " ,NR.DS_ANALISEINDIVIDUAIS " +
                            " ,NR.DS_ANALISEINDIVIDUAISREC " +
                            " ,NR.DS_ANALISEAMBIENTE " +
                            " ,NR.DS_ANALISEAMBIENTEREC " +
                            " ,NR.DS_ANALISEORGANIZAC " +
                            " ,NR.DS_ANALISEORGANIZACREC " +
                            " ,NR.DS_MUDANCAS " +
                            " ,NR.DS_OBSERVACOES " +
                            " ,NR.DS_LAUDO " +
                            " ,NR.IE_SITUACAO  " +
                            " ,NR.DT_INCLUSAO " +
                            " ,NR.ID_USU_INCLUSAO " +
                            " ,NR.DT_ALTERACAO " +
                            " ,NR.ID_USU_ALTERACAO " +
                            " ,NR.DT_EXCLUSAO " +
                            " ,NR.ID_USU_EXCLUSAO " +                            
                            " FROM ATENDIMENTO_PACIENTE_V           AP " +
                            "      ,PERI_NOTIFICACAO                PE " +
                            "      ,PERI_NOTIFICACAO_REABORDAGENS   NR " +
                            " WHERE 1=1 " +
                            //" AND PE.NR_ATENDIMENTO = AP.CD_PESSOA_FISICA(+) " +
                            "AND PE.NR_ATENDIMENTO = AP.NR_ATENDIMENTO(+) " +
                            " AND PE.ID_NOTIFICACAO = NR.ID_NOTIFICACAO(+) " +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NR.CD_SETOR_NOTIFICADO = " + this.usetor +
                            //" AND NR.CD_SETOR_NOTIFICADO = " + ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento +
                            " AND PE.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    var IdProcedente = Convert.ToString(this.uidprocedente);

                    //this.EdicaoReabordagens = Convert.ToInt32(dtdados.Rows[0]["ID_REABORDAGENS"].ToString());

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

                    /*-- REABORDAGENS --*/

                    if (dtdados.Rows[0]["IE_LOCAL"].ToString() != "")
                    {
                        this.Rd_Local.Items.FindByValue(dtdados.Rows[0]["IE_LOCAL"].ToString()).Selected = true;	
                    }	
                    if (dtdados.Rows[0]["IE_SEGURANCAA"].ToString() != "")
                    {
                        this.Rd_SegurancaA.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAA"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAB"].ToString() != "")
                    {
                        this.Rd_SegurancaB.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAB"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAC"].ToString() != "")
                    {
                        this.Rd_SegurancaC.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAC"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAD"].ToString() != "")
                    {
                        this.Rd_SegurancaD.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAD"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAE"].ToString() != "")
                    {
                        this.Rd_SegurancaE.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAE"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAF"].ToString() != "")
                    {
                        this.Rd_SegurancaF.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAF"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAG"].ToString() != "")
                    {
                    this.Rd_SegurancaG.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAG"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAH"].ToString() != "")
                    {
                        this.Rd_SegurancaH.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAH"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAI"].ToString() != "")
                    {
                        this.Rd_SegurancaI.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAI"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAJ"].ToString() != "")
                    {
                        this.Rd_SegurancaJ.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAJ"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAK"].ToString() != "")
                    {
                        this.Rd_SegurancaK.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAK"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAL"].ToString() != "")
                    {
                        this.Rd_SegurancaL.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAL"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAM"].ToString() != "")
                    {
                        this.Rd_SegurancaM.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAM"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAN"].ToString() != "")
                    {
                        this.Rd_SegurancaN.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAN"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAO"].ToString() != "")
                    {
                        this.Rd_SegurancaO.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAO"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAP"].ToString() != "")
                    {
                        this.Rd_SegurancaP.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAP"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAQ"].ToString() != "")
                    {
                        this.Rd_SegurancaQ.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAQ"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_SEGURANCAR"].ToString() != "")
                    {
                        this.Rd_SegurancaR.Items.FindByValue(dtdados.Rows[0]["IE_SEGURANCAR"].ToString()).Selected = true;
                    }
                    this.Tx_AnaliseAmbiente.Text = dtdados.Rows[0]["DS_ANALISEAMBIENTE"].ToString();
                    this.Tx_AnaliseAmbienteRec.Text = dtdados.Rows[0]["DS_ANALISEAMBIENTEREC"].ToString();
                    this.Tx_AnaliseEquipe.Text = dtdados.Rows[0]["DS_ANALISEEQUIPE"].ToString();
                    this.Tx_AnaliseEquipeRec.Text = dtdados.Rows[0]["DS_ANALISEEQUIPEREC"].ToString();
                    this.Tx_AnaliseIndividuais.Text = dtdados.Rows[0]["DS_ANALISEINDIVIDUAIS"].ToString();
                    this.Tx_AnaliseIndividuaisRec.Text = dtdados.Rows[0]["DS_ANALISEINDIVIDUAISREC"].ToString();
                    this.Tx_AnaliseOrganizac.Text = dtdados.Rows[0]["DS_ANALISEORGANIZAC"].ToString();
                    this.Tx_AnaliseOrganizacRec.Text = dtdados.Rows[0]["DS_ANALISEORGANIZACREC"].ToString();
                    this.Tx_AnalisePaciente.Text = dtdados.Rows[0]["DS_ANALISEPACIENTE"].ToString();
                    this.Tx_AnalisePacienteRec.Text = dtdados.Rows[0]["DS_ANALISEPACIENTEREC"].ToString();
                    this.Tx_AnaliseTarefa.Text = dtdados.Rows[0]["DS_ANALISETAREFA"].ToString();
                    this.Tx_AnaliseTarefaRec.Text = dtdados.Rows[0]["DS_ANALISETAREFAREC"].ToString();
                    //this.Tx_DesfechoBakri.Text = dtdados.Rows[0]["DS_DESFECHOBAKRI"].ToString();
                    //this.Tx_DesfechoCuretagem.Text = dtdados.Rows[0]["DS_DESFECHOCURETAGEM"].ToString();
                    //this.Tx_DesfechoHta.Text = dtdados.Rows[0]["DS_DESFECHOHTA"].ToString();
                    //this.Tx_DesfechoObito.Text = dtdados.Rows[0]["DS_DESFECHOOBITO"].ToString();
                    //this.Tx_DesfechoOutros.Text = dtdados.Rows[0]["DS_DESFECHOOUTROS"].ToString();
                    //this.Tx_DesfechoParalisia.Text = dtdados.Rows[0]["DS_DESFECHOPARALISIA"].ToString();
                    //this.Tx_DesfechoSequelas.Text = dtdados.Rows[0]["DS_DESFECHOSEQUELAS"].ToString();
                    //this.Tx_DesfechoSutura.Text = dtdados.Rows[0]["DS_DESFECHOSUTURA"].ToString();
                    this.Tx_DesfechoHisterec.Text = dtdados.Rows[0]["DS_DESFECHOHIST"].ToString();
                    this.Tx_DesfechoBakri.Text = dtdados.Rows[0]["DS_DESFECHOBAKRI"].ToString();
                    this.Tx_DesfechoCuretagem.Text = dtdados.Rows[0]["DS_DESFECHOCURETAGEM"].ToString();
                    this.Tx_Desfechoanestesico.Text = dtdados.Rows[0]["DS_DESFECHOESTESICO"].ToString();
                    this.Tx_Desfechopcr.Text = dtdados.Rows[0]["DS_DESFECHOPCR"].ToString();
                    this.Tx_DesfechoLesao.Text = dtdados.Rows[0]["DS_DESFECHOLESAO"].ToString();
                    this.Tx_DesfechoOutros.Text = dtdados.Rows[0]["DS_DESFECHOOUTROS"].ToString();
                    this.Tx_Investigacao.Text = dtdados.Rows[0]["DS_INVESTIGACAO"].ToString();
                    this.Tx_Mudancas.Text = dtdados.Rows[0]["DS_MUDANCAS"].ToString();
                    this.Tx_ReabOutras.Text = dtdados.Rows[0]["DS_REABOUTRAS"].ToString();
                    this.Tx_RetAnestesicasEsp.Text = dtdados.Rows[0]["DS_RETANESTESICASESP"].ToString();
                    this.Tx_RetCirurgicasEsp.Text = dtdados.Rows[0]["DS_RETCIRURGICASESP"].ToString();
                    this.Tx_RethemotransfusaoQual.Text = dtdados.Rows[0]["DS_RETHEMOTRANSFUSAOQUAL"].ToString();
                    this.Tx_Observacoes.Text = dtdados.Rows[0]["DS_OBSERVACOES"].ToString();
                    this.Tx_Laudo.Text = dtdados.Rows[0]["DS_LAUDO"].ToString();

                    if (this.Rd_SegurancaA.SelectedValue.ToString() == "2") 
                    {
                        Tx_SegurancaAObs.Enabled = false;
                        Tx_SegurancaAObs.Text = String.Empty;
                    }else
                    {
                        this.Tx_SegurancaAObs.Text = dtdados.Rows[0]["DS_SEGURANCAAOBS"].ToString();
                    }

                    if (this.Rd_SegurancaJ.SelectedValue.ToString() == "2")
                    {
                        Tx_SegurancaJObs.Enabled = false;
                        Tx_SegurancaJObs.Text = String.Empty;
                    }
                    else
                    {
                        this.Tx_SegurancaJObs.Text = dtdados.Rows[0]["DS_SEGURANCAJOBS"].ToString();
                    }

                    if (this.Rd_SegurancaK.SelectedValue.ToString() == "2")
                    {
                        Tx_SegurancaKObs.Enabled = false;
                        Tx_SegurancaKObs.Text = String.Empty;
                    }
                    else
                    {
                        this.Tx_SegurancaKObs.Text = dtdados.Rows[0]["DS_SEGURANCAKOBS"].ToString();
                    }

                    if (this.Rd_SegurancaN.SelectedValue.ToString() == "2")
                    {
                        Tx_SegurancaNObs.Enabled = false;
                        Tx_SegurancaNObs.Text = String.Empty;
                    }
                    else
                    {
                        this.Tx_SegurancaNObs.Text = dtdados.Rows[0]["DS_SEGURANCANOBS"].ToString();
                    }

                    
                    
                    this.Tx_SegurancaOObs.Text = dtdados.Rows[0]["DS_SEGURANCAOOBS"].ToString();
                    this.Tx_SegurancaQDias.Text = dtdados.Rows[0]["DS_SEGURANCAQDIAS"].ToString();
                    this.Ch_ReabAte48hr.Checked = (dtdados.Rows[0]["IE_REABATE48HR"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_ReabCardiaca.Checked = (dtdados.Rows[0]["IE_REABCARDIACA"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_ReabEntre48hr.Checked = (dtdados.Rows[0]["IE_REABENTRE48HR"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_ReabGinecologica.Checked = (dtdados.Rows[0]["IE_REABGINECOLOGICA"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_ReabNeonatal.Checked = (dtdados.Rows[0]["IE_REABNEONATAL"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_ReabObstetrica.Checked = (dtdados.Rows[0]["IE_REABOBSTETRICA"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_ReabPlastica.Checked = (dtdados.Rows[0]["IE_REABPLASTICA"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_RetAnestesicas.Checked = (dtdados.Rows[0]["IE_RETANESTESICAS"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_RetCirurgicas.Checked = (dtdados.Rows[0]["IE_RETCIRURGICAS"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_RetEstrategico.Checked = (dtdados.Rows[0]["IE_RETESTRATEGICO"].ToString().ToUpper() == "S") ? true : false;			
                    this.Ch_Rethemotransfusao.Checked = (dtdados.Rows[0]["IE_RETHEMOTRANSFUSAO"].ToString().ToUpper() == "S") ? true : false;
                    this.Dt_ReabData.Text = dtdados.Rows[0]["DT_REABDATA"].ToString();
                    /*----------------------------*/

                }
            }catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }

        //CarregaDadosInsert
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
                            //" ,PERI_CONCAT_CHAR_F(' - ', " +
                            //" decode(PE.Cd_Gq_Setor_1 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                              FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                              WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            //"        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            //"        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"          FROM PERI_NOTIFICACAO_SETOR C " +
                            //"          WHERE C.ID_NOTIFICACAO_SETOR = PE.Cd_Gq_Setor_1)), " +
                            //" decode(PE.Cd_Gq_Setor_2 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                              FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                              WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2) " +
                            //"        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2)  " +
                            //"        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"          FROM PERI_NOTIFICACAO_SETOR C " +
                            //"           WHERE C.ID_NOTIFICACAO_SETOR = PE.Cd_Gq_Setor_2)), " +
                            //" decode(PE.Cd_Gq_Setor_3 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"                              FROM PERI_NOTIFICACAO_SETOR C " +
                            //"                              WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            //"        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"               FROM PERI_NOTIFICACAO_SETOR C " +
                            //"               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            //"       ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            //"         FROM PERI_NOTIFICACAO_SETOR C " +
                            //"         WHERE C.ID_NOTIFICACAO_SETOR = PE.Cd_Gq_Setor_3))  " +
                            //" ) CD_SETOR_NOTIFICADO	 " +
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP " +
                            " from atendimento_paciente_v ap  " +
                            "      ,PERI_NOTIFICACAO pe" +
                            " where 1=1 " +
                            //" and pe.nr_atendimento = ap.CD_PESSOA_FISICA(+) " +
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

        protected void Rd_SegurancaA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Rd_SegurancaA.SelectedValue.ToString() == "2")
            {
                Tx_SegurancaAObs.Enabled = false;
                Tx_SegurancaAObs.Text = String.Empty;
            }
            else{
                Tx_SegurancaAObs.Enabled = true;
            }
        }

        protected void Rd_SegurancaJ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Rd_SegurancaJ.SelectedValue.ToString() == "2")
            {
                Tx_SegurancaJObs.Enabled = false;
                Tx_SegurancaJObs.Text = String.Empty;
            }
            else
            {
                Tx_SegurancaJObs.Enabled = true;
            }
        }

        protected void Rd_SegurancaK_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Rd_SegurancaK.SelectedValue.ToString() == "2")
            {
                Tx_SegurancaKObs.Enabled = false;
                Tx_SegurancaKObs.Text = String.Empty;
            }
            else
            {
                Tx_SegurancaKObs.Enabled = true;
            }
        }

        protected void Rd_SegurancaN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Rd_SegurancaN.SelectedValue.ToString() == "2")
            {
                Tx_SegurancaNObs.Enabled = false;
                Tx_SegurancaNObs.Text = String.Empty;
            }
            else
            {
                Tx_SegurancaNObs.Enabled = true;
            }
        }

        protected void Rd_SegurancaO_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Rd_SegurancaO.SelectedValue.ToString() == "2")
            {
                Tx_SegurancaOObs.Enabled = false;
                Tx_SegurancaOObs.Text = String.Empty;
            }
            else
            {
                Tx_SegurancaOObs.Enabled = true;
            }
        }

    }
}