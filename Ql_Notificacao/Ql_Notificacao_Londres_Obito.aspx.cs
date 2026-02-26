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
    public partial class Ql_Notificacao_Londres_Obito : System.Web.UI.Page
    {
        private int uid;
        private int usetor;
        private int uidprocedente;
        private char existeLondres;
        private int EdicaoLondres;
        private int ReturnPegaIdLondres;
        private string cd_estabelecimento_p;

        protected void Page_Load(object sender, EventArgs e)
        {
            
            /* Recebendo de Ql_Notificacao_Incidente_Lista_Usu como parametro do Grid*/
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uidprocedente = Convert.ToInt32(Request.QueryString["idprocedente"]); 
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            this.Literal_Londres_Obito.Text = "<strong>Avaliação de óbitos</strong>";
            this.LiteralCab1.Text = "<strong>Comissão de Análise e Revisão de Óbito</strong>";
            this.Literal_Fase1.Text = "Fase I – Relatório de verificação de óbitos";
            this.Literal_Fase2.Text = "Fase II - Investigação:";
            this.Literal_Fase2_2.Text = "Fase II - Identificação dos fatores contribuintes";
            this.Literal_Fase2_22.Text = "Recomendações";
            this.Literal_Fase3.Text = "Fase III - Principais mudanças implementadas";
            this.Literal_Avaliadora.Text = "EQUIPE AVALIADORA:";
            this.Literal_Conclusao.Text = "Conclusão";
            this.Literal_Identidicacao.Text = "Identificação do paciente";
            this.bt_enviar_qualidade.Visible = true;



            existeLondres = this.VerificaLondres(uid, usetor);
            ReturnPegaIdLondres = this.PegaIdLondres(uid, usetor);

            if (!this.IsPostBack)
            {
                //DefaultStatus();

                if (this.dt_Prot_Lond_O.Text.ToString() == string.Empty)
                {
                    this.dt_Prot_Lond_O.Text = DateTime.Today.ToShortDateString();
                }

                if (this.existeLondres == 'S')
                {   /* mostra dados ja existentes */
                    this.CarregaDadosEdicao(uid); 
                    //this.bt_enviar.Text = "Editar";
                }
                else
                {
                    this.CarregaDadosInsert(uid);
                    //this.bt_enviar.Text = "Cadastrar";
                }
            }
            this.Rd_Obito_Inicio_Tratamento.Focus();
        }

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
            string IeIncluirOk = "OK";
            string IeRetornoOk = "OK";

            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    if (this.existeLondres == 'S')
                    {
                        if (this.Update())
                        { 
                        IeIncluirOk = "S";
                        IeRetornoOk = "S";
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
                        IeRetornoOk = "S";
                        }
                        else
                        {
                            IeIncluirOk = "N";
                        }
                    }
                }      
            }
            catch 
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }


            if (IeIncluirOk == "S" || IeRetornoOk == "S")
            {
                UtilClasse.Mensagem(this, "Formulário gravado com sucesso!!", null);
            }
            if (IeIncluirOk == "N")
            {
                // UtilClasse.Mensagem(this, "Formulário possui campos inválidos!", null);
                Response.Redirect("Ql_Notificacao_Mensagem_Retorno_Menu.aspx?msg=Ocorreu um erro ao gravar o Formulário! Entre em contato com a Qualidade e os informe!", false);
            }

            //if (IeRetornoOk == "S")
            //{
            //    Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
            //}



        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
                }
            }
            catch
            {
                //Response.Redirect("Ql_Notificacao_Expirado.aspx");
                //Response.Redirect("Ql_Notificacao_Mensagem_Retorno_Menu.aspx?msg=Sessão expirada! Feche esta página e faça novo login na aplicação!", false);
            }
        }

        private bool ValidaForm()
        {
            bool ResultadoValida = true;

            if (Rd_Obito_Atendimento_Emergencial.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Avaliação ou parecer do paciente para o atendimento emergencial!", null);
                this.Rd_Obito_Atendimento_Emergencial.Focus();
                return ResultadoValida;
            }            
            if (Rd_Obito_Especifico_Prontuario.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Houve registro específico no prontuário?", null);
                this.Rd_Obito_Especifico_Prontuario.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Foi_Considerada.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Quando ocorrido o óbito foi considerada", null);
                this.Rd_Obito_Foi_Considerada.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_considerado.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Óbito foi considerado", null);
                this.Rd_Obito_considerado.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Inicio_Tratamento.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Óbito se deu antes do início do tratamento?", null);
                this.Rd_Obito_Inicio_Tratamento.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Cirurgico_Anestesico.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Óbito ocorreu durante ato cirúrgico ou anestésico?", null);
                this.Rd_Obito_Cirurgico_Anestesico.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Operatório_Imediato.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Óbito ocorreu no pós operatório imediato?", null);
                this.Rd_Obito_Operatório_Imediato.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Evitar_Causa.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Ausência de medidas para evitar a causa?", null);
                this.Rd_Obito_Evitar_Causa.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Causa_Foram_Tomadas.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Medidas para evitar a causa foram tomadas?", null);
                this.Rd_Obito_Causa_Foram_Tomadas.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Causa_Fossem_Tomadas.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Medidas para evitar a causa fossem tomadas?", null);
                this.Rd_Obito_Causa_Fossem_Tomadas.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Reconhecidas_Antes.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Causa pudessem ter sido reconhecidas antes?", null);
                this.Rd_Obito_Reconhecidas_Antes.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Desencadeamento_Morte.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Comunicadas com evidência do desencadeamento da morte?", null);
                this.Rd_Obito_Desencadeamento_Morte.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Diagnóstico_Tratavel.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Diagnóstico era tratável?", null);
                this.Rd_Obito_Diagnóstico_Tratavel.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Inconsistente.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Assistência ao óbito estava inconsistente?", null);
                this.Rd_Obito_Inconsistente.Focus();
                return ResultadoValida;
            }
            if (Rd_Obito_Necropsia.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Encaminhado para necropsia?", null);
                this.Rd_Obito_Necropsia.Focus();
                return ResultadoValida;
            }

            /* -- Verificação de Limite de campo --*/
            if (this.Tx_Obito_Avaliadora.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Equipe Avaliadora passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Avaliadora.Text.Length + "", null);
                this.Tx_Obito_Avaliadora.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Mudancas.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Principais mudanças implementadas passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Mudancas.Text.Length + "", null);
                this.Tx_Mudancas.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Laudo.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Laudo passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Laudo.Text.Length + "", null);
                this.Tx_Obito_Laudo.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Obs.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Observações passou do limite de 3900 caracteres permitidos para o campo, " + this.Tx_Obito_Obs.Text.Length + "", null);
                this.Tx_Obito_Obs.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Cronologia.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Cronologia do evento passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Cronologia.Text.Length + "", null);
                this.Tx_Obito_Cronologia.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Aspectos.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Aspectos Relevantes passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Aspectos.Text.Length + "", null);
                this.Tx_Obito_Aspectos.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Paciente.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Fatores do Paciente passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Paciente.Text.Length + "", null);
                this.Tx_Obito_Fatores_Paciente.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Tarefa.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Fatores da Tarefa passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Tarefa.Text.Length + "", null);
                this.Tx_Obito_Fatores_Tarefa.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Individuais.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Fatores Individuais (dos profissionais) passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Individuais.Text.Length + "", null);
                this.Tx_Obito_Fatores_Individuais.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Equipe.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Fatores da Equipe passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Equipe.Text.Length + "", null);
                this.Tx_Obito_Fatores_Equipe.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Ambiente_Trabalho.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Fatores do Ambiente de Trabalho passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Ambiente_Trabalho.Text.Length + "", null);
                this.Tx_Obito_Fatores_Ambiente_Trabalho.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Organizacionais.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Fatores Organizacionais e Administrativos passou do limite de 3980 caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Organizacionais.Text.Length + "", null);
                this.Tx_Obito_Fatores_Organizacionais.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Paciente_Rec.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Recomendações Fatores do Paciente passou do limite de 3980  caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Paciente_Rec.Text.Length + "", null);
                this.Tx_Obito_Fatores_Paciente_Rec.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Tarefa_Rec.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Recomendações Fatores da Tarefa passou do limite de 3980  caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Tarefa_Rec.Text.Length + "", null);
                this.Tx_Obito_Fatores_Tarefa_Rec.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Individuais_Rec.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Recomendações Fatores Individuais passou do limite de 3980  caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Individuais_Rec.Text.Length + "", null);
                this.Tx_Obito_Fatores_Individuais_Rec.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Equipe_Rec.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Recomendações Fatores da Equipe passou do limite de 3980  caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Equipe_Rec.Text.Length + "", null);
                this.Tx_Obito_Fatores_Equipe_Rec.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Ambiente_Trabalho_Rec.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Recomendações Fatores do Ambiente passou do limite de 3980  caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Ambiente_Trabalho_Rec.Text.Length + "", null);
                this.Tx_Obito_Fatores_Ambiente_Trabalho_Rec.Focus();
                return ResultadoValida;
            }

            if (this.Tx_Obito_Fatores_Organizacionais_Rec.Text.Length > 3980)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo Recomendações Fatores Organizacionais e Administrativos passou do limite de 3980  caracteres permitidos para o campo, " + this.Tx_Obito_Fatores_Organizacionais_Rec.Text.Length + "", null);
                this.Tx_Obito_Fatores_Organizacionais_Rec.Focus();
                return ResultadoValida;
            }

            return ResultadoValida;
        }

        protected void bt_enviar_Click(object sender, EventArgs e) 
        {
            string IeIncluirOk = "N";

            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
                {
                    if (this.ValidaForm())
                    {
                        if (this.existeLondres == 'S')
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

                string sql1 = " UPDATE PERI_NOTIFICACAO_LONDRES_OBITO SET " +
                                " IE_SITUACAO = 'A' " +
                                " WHERE ID_LONDRES_OBITO = " + this.ReturnPegaIdLondres +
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

        private bool Update()
        {
            bool tempValue = false;

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_LONDRES_OBITO SET " +
                    " cd_setor_notificado		= " + this.usetor + ", " +
                    "IE_INICIO_TRATAMENTO       = '" + this.Rd_Obito_Inicio_Tratamento.SelectedValue.ToString() + "', " +
                    "IE_CIRURGICO_ANESTESICO    = '" + this.Rd_Obito_Cirurgico_Anestesico.SelectedValue.ToString() + "', " +
                    "IE_OPERATÓRIO_IMEDIATO     = '" + this.Rd_Obito_Operatório_Imediato.SelectedValue.ToString() + "', " +
                    "IE_ATENDIMENTO_EMERGENCIAL = '" + this.Rd_Obito_Atendimento_Emergencial.SelectedValue.ToString() + "', " +
                    "DS_ATENDIMENTO_EMERGENCIAL = '" + this.Tx_Obito_Atendimento_Emergencial.Text.ToString() + "', " +
                    "IE_EVITAR_CAUSA            = '" + this.Rd_Obito_Evitar_Causa.SelectedValue.ToString() + "', " +
                    "IE_CAUSA_FORAM_TOMADAS     = '" + this.Rd_Obito_Causa_Foram_Tomadas.SelectedValue.ToString() + "', " +
                    "IE_CAUSA_FOSSEM_TOMADAS    = '" + this.Rd_Obito_Causa_Fossem_Tomadas.SelectedValue.ToString() + "', " +
                    "IE_ESPECIFICO_PRONTUARIO   = '" + this.Rd_Obito_Especifico_Prontuario.SelectedValue.ToString() + "', " +
                    "IE_RECONHECIDAS_ANTES      = '" + this.Rd_Obito_Reconhecidas_Antes.SelectedValue.ToString() + "', " +
                    "IE_DESENCADEAMENTO_MORTE   = '" + this.Rd_Obito_Desencadeamento_Morte.SelectedValue.ToString() + "', " +
                    "IE_DIAGNÓSTICO_TRATAVEL    = '" + this.Rd_Obito_Diagnóstico_Tratavel.SelectedValue.ToString() + "', " +
                    "IE_INCONSISTENTE           = '" + this.Rd_Obito_Inconsistente.SelectedValue.ToString() + "', " +
                    "IE_FOI_CONSIDERADA         = '" + this.Rd_Obito_Foi_Considerada.SelectedValue.ToString() + "', " +
                    "IE_CONSIDERADO             = '" + this.Rd_Obito_considerado.SelectedValue.ToString() + "', " +
                    "IE_NECROPSIA         = '" + this.Rd_Obito_Necropsia.SelectedValue.ToString() + "', " +
                    "DS_LAUDO             = '" + this.Tx_Obito_Laudo.Text.ToString() + "', " +
                    "DS_OBS               = '" + this.Tx_Obito_Obs.Text.ToString() + "', " +
                    "DS_CRONOLOGIA        = '" + this.Tx_Obito_Cronologia.Text.ToString() + "', " +
                    "DS_ASPECTOS          = '" + this.Tx_Obito_Aspectos.Text.ToString() + "', " +
                    "DS_FAT_PACIENTE  = '" + this.Tx_Obito_Fatores_Paciente.Text.ToString() + "', " +
                    "DS_FAT_PACIENTE_REC  = '" + this.Tx_Obito_Fatores_Paciente_Rec.Text.ToString() + "', " +
                    "DS_FAT_TAREFA        = '" + this.Tx_Obito_Fatores_Tarefa.Text.ToString() + "', " +
                    "DS_FAT_TAREFA_REC    = '" + this.Tx_Obito_Fatores_Tarefa_Rec.Text.ToString() + "', " +
                    "DS_FAT_INDIVIDUAIS   = '" + this.Tx_Obito_Fatores_Individuais.Text.ToString() + "', " +
                    "DS_FAT_INDIVIDUAIS_REC   = '" + this.Tx_Obito_Fatores_Individuais_Rec.Text.ToString() + "', " +
                    "DS_FAT_EQUIPE            = '" + this.Tx_Obito_Fatores_Equipe.Text.ToString() + "', " +
                    "DS_FAT_EQUIPE_REC        = '" + this.Tx_Obito_Fatores_Equipe_Rec.Text.ToString() + "', " +
                    "DS_FAT_AMBIENTE_TRAB = '" + this.Tx_Obito_Fatores_Ambiente_Trabalho.Text.ToString() + "', " +
                    "DS_FAT_AMBIENTE_TRAB_REC = '" + this.Tx_Obito_Fatores_Ambiente_Trabalho_Rec.Text.ToString() + "', " +
                    "DS_FAT_ORGANIZACIONAIS       = '" + this.Tx_Obito_Fatores_Organizacionais.Text.ToString() + "', " +
                    "DS_FAT_ORGANIZACIONAIS_REC   = '" + this.Tx_Obito_Fatores_Organizacionais_Rec.Text.ToString() + "', " +
                    "IE_INCONCLUSIVO	        = " + Convert.ToString(this.Ch_Inconclusivo.Checked ? "'S'" : "'N'") + ", " +
                    "IE_INEVITAVEL	            = " + Convert.ToString(this.Ch_Inevitavel.Checked ? "'S'" : "'N'") + ", " +
                    "IE_EVIDENCIAS	            = " + Convert.ToString(this.Ch_Evidencias.Checked ? "'S'" : "'N'") + ", " +
                    "IE_EVITAVEL	            = " + Convert.ToString(this.Ch_Evitavel.Checked ? "'S'" : "'N'") + ", " +
                    "DS_MUDANCAS                = '" + this.Tx_Mudancas.Text.ToString() + "', " +
                    "DS_AVALIADORA              = '" + this.Tx_Obito_Avaliadora.Text.ToString() + "', " +
                    "DT_PROT_LOND_O	            = (TO_DATE('" + this.dt_Prot_Lond_O.Text.ToString() + "', 'DD/MM/YYYY')), " +
                    " dt_alteracao			    = SYSDATE, " +
                    " id_usu_alteracao		    = " + ((Usuario)Session["Usuario"]).Id +
                    " WHERE ID_LONDRES_OBITO    = " + this.ReturnPegaIdLondres +
                    " AND CD_SETOR_NOTIFICADO	= " + this.usetor + 
                     "AND    CD_ESTABELECIMENTO = '" + cd_estabelecimento_p + "' ";
                    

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

        private bool Salvar()
        {
            bool tempValue = false;

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_LONDRES_OBITO),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_LONDRES_OBITO";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                /* -- verificar
                 *    PERI_NOTIFICACAO_LONDRES_OBITO.IE_SITUACAO = 'A' Ativo
                 *    PERI_NOTIFICACAO_LONDRES_OBITO.IE_SITUACAO = 'R' Respondendo           
                --*/

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_LONDRES_OBITO " +
                                " (ID_LONDRES_OBITO " +
                                " ,ID_NOTIFICACAO " +
                                " ,CD_SETOR_NOTIFICADO  " +
                                " ,IE_INICIO_TRATAMENTO " +
                                " ,IE_CIRURGICO_ANESTESICO " +
                                " ,IE_OPERATÓRIO_IMEDIATO " +
                                " ,IE_ATENDIMENTO_EMERGENCIAL " +
                                " ,DS_ATENDIMENTO_EMERGENCIAL " +
                                " ,IE_EVITAR_CAUSA " +
                                " ,IE_CAUSA_FORAM_TOMADAS " +
                                " ,IE_CAUSA_FOSSEM_TOMADAS " +
                                " ,IE_ESPECIFICO_PRONTUARIO " +
                                " ,IE_RECONHECIDAS_ANTES " +
                                " ,IE_DESENCADEAMENTO_MORTE " +
                                " ,IE_DIAGNÓSTICO_TRATAVEL " +
                                " ,IE_INCONSISTENTE " +
                                " ,IE_FOI_CONSIDERADA " +
                                " ,IE_CONSIDERADO " +
                                " ,IE_NECROPSIA " +
                                " ,DS_LAUDO " +
                                " ,DS_OBS " +
                                " ,DS_CRONOLOGIA " +
                                " ,DS_ASPECTOS " +
                                " ,DS_FAT_PACIENTE " +
                                " ,DS_FAT_PACIENTE_REC " +
                                " ,DS_FAT_TAREFA " +
                                " ,DS_FAT_TAREFA_REC " +
                                " ,DS_FAT_INDIVIDUAIS " +
                                " ,DS_FAT_INDIVIDUAIS_REC " +
                                " ,DS_FAT_EQUIPE " +
                                " ,DS_FAT_EQUIPE_REC " +
                                " ,DS_FAT_AMBIENTE_TRAB " +
                                " ,DS_FAT_AMBIENTE_TRAB_REC " +
                                " ,DS_FAT_ORGANIZACIONAIS " +
                                " ,DS_FAT_ORGANIZACIONAIS_REC " +
                                " ,IE_INCONCLUSIVO " +
                                " ,IE_INEVITAVEL " +
                                " ,IE_EVIDENCIAS " +
                                " ,IE_EVITAVEL " +
                                " ,DS_MUDANCAS " +
                                " ,DS_AVALIADORA " +
                                " ,DT_PROT_LOND_O " +
                                " ,IE_SITUACAO " +
                                " ,DT_INCLUSAO " +
                                " ,ID_USU_INCLUSAO " +
                                " ,DT_ALTERACAO " +
                                " ,ID_USU_ALTERACAO " +
                                " ,DT_EXCLUSAO " +
                                " ,ID_USU_EXCLUSAO" +
                                ",CD_ESTABELECIMENTO" +
                                " ) " +
                            " VALUES("
                                   + IdNotificacaoNew + ", " +                                                                      
                                   "" + this.uid + ", " +
                                    this.usetor + ", " +
                                   //((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                   "'" + this.Rd_Obito_Inicio_Tratamento.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Cirurgico_Anestesico.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Operatório_Imediato.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Atendimento_Emergencial.SelectedValue.ToString() + "', " +
                                   "'" + this.Tx_Obito_Atendimento_Emergencial.Text.ToString() + "', " +
                                   "'" + this.Rd_Obito_Evitar_Causa.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Causa_Foram_Tomadas.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Causa_Fossem_Tomadas.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Especifico_Prontuario.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Reconhecidas_Antes.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Desencadeamento_Morte.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Diagnóstico_Tratavel.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Inconsistente.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Foi_Considerada.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_considerado.SelectedValue.ToString() + "', " +
                                   "'" + this.Rd_Obito_Necropsia.SelectedValue.ToString() + "', " +
                                   "'" + this.Tx_Obito_Laudo.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Obs.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Cronologia.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Aspectos.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Paciente.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Paciente_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Tarefa.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Tarefa_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Individuais.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Individuais_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Equipe.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Equipe_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Ambiente_Trabalho.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Ambiente_Trabalho_Rec.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Organizacionais.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Fatores_Organizacionais_Rec.Text.ToString() + "', " +
                                   "" + Convert.ToString(this.Ch_Inconclusivo.Checked ? "'S'" : "'N'") + ", " +
                                   "" + Convert.ToString(this.Ch_Inevitavel.Checked ? "'S'" : "'N'") + ", " +
                                   "" + Convert.ToString(this.Ch_Evidencias.Checked ? "'S'" : "'N'") + ", " +
                                   "" + Convert.ToString(this.Ch_Evitavel.Checked ? "'S'" : "'N'") + ", " +
                                   "'" + this.Tx_Mudancas.Text.ToString() + "', " +
                                   "'" + this.Tx_Obito_Avaliadora.Text.ToString() + "', " +
                                   " (TO_DATE('" + this.dt_Prot_Lond_O.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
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

        private char VerificaLondres(int uid, int usetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_NOTIFICACAO, X.CD_SETOR_NOTIFICADO, X.ID_LONDRES_OBITO " +
                            " from PERI_NOTIFICACAO_LONDRES_OBITO X " +
                            " where 1=1  " +
                            " AND x.ID_NOTIFICACAO      = " + this.uid +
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

                string sql = " SELECT  NL.ID_LONDRES_OBITO,NL.ID_NOTIFICACAO " +
                            " FROM " +
                            "         PERI_NOTIFICACAO          PE," +
                            "         PERI_NOTIFICACAO_LONDRES_OBITO NL" +
                            " WHERE 1 = 1   " +
                            " AND PE.ID_NOTIFICACAO = NL.ID_NOTIFICACAO" +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NL.CD_SETOR_NOTIFICADO =" + this.usetor + "";
                            //" AND NL.CD_SETOR_NOTIFICADO =" +
                            // ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + "";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdLondres = Convert.ToInt32(dtdados.Rows[0]["ID_LONDRES_OBITO"].ToString());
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
                            " SELECT  PE.ID_NOTIFICACAO,AP.NR_ATENDIMENTO,AP.CD_PESSOA_FISICA" +
                            " ,TO_CHAR(AP.DT_NASCIMENTO , 'DD/MM/YYYY') DT_NASCIMENTO  " +
                            " ,AP.DS_SEXO,AP.DS_IDADE " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(AP.CD_PESSOA_FISICA, ''), 1, 280) PACIENTE  " +
                            " ,SUBSTR(OBTER_NOME_SETOR(AP.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR,  " +
                            " ap.DT_ENTRADA, " +
                            " to_char(AP.DT_ENTRADA, 'dd/mm/yyyy') DT_INTERNACAO, " +
                            " to_char(AP.DT_ENTRADA, 'hh24:mi') HR_ENTRADA " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            "       FROM PERI_NOTIFICACAO_SETOR S " +
                            "       WHERE S.ID_NOTIFICACAO_SETOR = NL.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(NVL(AP.CD_MEDICO_RESP,'0'), NULL),1,120) NM_MEDICO_RESP, " +
                            "NL.ID_LONDRES_OBITO, " +
                            "NL.ID_NOTIFICACAO, " +
                            "NL.CD_SETOR_NOTIFICADO, " +
                            "NL.IE_INICIO_TRATAMENTO, " +
                            "NL.IE_CIRURGICO_ANESTESICO, " +
                            "NL.IE_OPERATÓRIO_IMEDIATO, " +
                            "NL.IE_ATENDIMENTO_EMERGENCIAL, " +
                            "NL.DS_ATENDIMENTO_EMERGENCIAL, " +
                            "NL.IE_EVITAR_CAUSA, " +
                            "NL.IE_CAUSA_FORAM_TOMADAS, " +
                            "NL.IE_CAUSA_FOSSEM_TOMADAS, " +
                            "NL.IE_ESPECIFICO_PRONTUARIO, " +
                            "NL.IE_RECONHECIDAS_ANTES, " +
                            "NL.IE_DESENCADEAMENTO_MORTE, " +
                            "NL.IE_DIAGNÓSTICO_TRATAVEL, " +
                            "NL.IE_INCONSISTENTE, " +
                            "NL.IE_FOI_CONSIDERADA, " +
                            "NL.IE_CONSIDERADO, " +
                            "NL.IE_NECROPSIA, " +
                            "NL.DS_LAUDO, " +
                            "NL.DS_OBS, " +
                            "NL.DS_CRONOLOGIA, " +
                            "NL.DS_ASPECTOS, " +
                            "NL.DS_FAT_PACIENTE, " +
                            "NL.DS_FAT_PACIENTE_REC, " +
                            "NL.DS_FAT_TAREFA, " +
                            "NL.DS_FAT_TAREFA_REC, " +
                            "NL.DS_FAT_INDIVIDUAIS, " +
                            "NL.DS_FAT_INDIVIDUAIS_REC, " +
                            "NL.DS_FAT_EQUIPE, " +
                            "NL.DS_FAT_EQUIPE_REC, " +
                            "NL.DS_FAT_AMBIENTE_TRAB, " +
                            "NL.DS_FAT_AMBIENTE_TRAB_REC, " +
                            "NL.DS_FAT_ORGANIZACIONAIS, " +
                            "NL.DS_FAT_ORGANIZACIONAIS_REC, " +
                            "NL.IE_INCONCLUSIVO, " +
                            "NL.IE_INEVITAVEL, " +
                            "NL.IE_EVIDENCIAS, " +
                            "NL.IE_EVITAVEL, " +
                            "NL.DS_MUDANCAS, " +
                            "NL.DS_AVALIADORA, " +                            
                            "NL.IE_SITUACAO,  " +
                            "NL.DT_INCLUSAO, " +
                            "NL.ID_USU_INCLUSAO, " +
                            "NL.DT_ALTERACAO, " +
                            "NL.ID_USU_ALTERACAO, " +
                            "NL.DT_EXCLUSAO, " +
                            "NL.ID_USU_EXCLUSAO " +
                            " ,TO_CHAR(NL.DT_PROT_LOND_O, 'DD/MM/YYYY') DT_PROT_LOND_O, " +
                            "SUBSTR(OBTER_NOME_PF(A.CD_MEDICO), 1, 100) NM_MEDICO," +
                            "SUBSTR(OBTER_CRM_MEDICO(A.CD_MEDICO), 1, 100) DS_CRM," +
                            "A.NR_DECLARACAO," +
                            "TO_CHAR(A.DT_OBITO, 'DD/MM/YYYY') DT_OBITO, " +
                            "TO_CHAR(A.DT_OBITO, 'HH24:MI:SS') DT_HORA,  " +
                            "SUBSTR(OBTER_DESC_CID(A.CD_CID_DIRETA),1,100) DS_CID_DIR," +                            
                            "PERI_CONCAT_CHAR_F(' - '," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_1),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_1),1,100))," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_2),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_2),1,100))," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_3),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_3),1,100))," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_4),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_4),1,100)) " +
                            "   ) CD_CAUSA_SECUNDARIA," +
                            "substr(obter_desc_cid(a.cd_cid_basica),1,100) ds_cid_basica," +
                            "(SELECT SUBSTR(OBTER_NOME_SETOR(B.CD_SETOR_OBITO),1,100) " +
                            "   FROM ATENDIMENTO_PACIENTE B" +
                            "   WHERE B.NR_ATENDIMENTO	= PE.NR_ATENDIMENTO) DS_SETOR_OBITO," +
                            "   OBTER_DIAGNOSTICO_ATENDIMENTO(AP.NR_ATENDIMENTO) DS_DIAGNOSTICO," +
                            "   OBTER_CID_ATENDIMENTO(AP.NR_ATENDIMENTO,'P') CD_CID " +
                            " FROM ATENDIMENTO_PACIENTE_V AP  " +
                            "      ,PERI_NOTIFICACAO PE " +
                            "      ,PERI_NOTIFICACAO_LONDRES_OBITO NL " +
                            "      ,DECLARACAO_OBITO A " +
                            " WHERE 1=1 " +                            
                             "AND PE.NR_ATENDIMENTO = AP.NR_ATENDIMENTO(+) " +
                            " AND PE.ID_NOTIFICACAO = NL.ID_NOTIFICACAO(+) " +
                            " AND PE.NR_ATENDIMENTO = A.NR_ATENDIMENTO(+) " +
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

                    this.EdicaoLondres = Convert.ToInt32(dtdados.Rows[0]["ID_LONDRES_OBITO"].ToString());

                    /* cabeçalho */
                    this.ds_nome.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    this.nr_atendimento.Text =  dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.nr_prontuario.Text = dtdados.Rows[0]["CD_PESSOA_FISICA"].ToString();
                    this.dt_nascimento.Text = dtdados.Rows[0]["DT_NASCIMENTO"].ToString();
                    this.dt_sexo.Text = dtdados.Rows[0]["DS_SEXO"].ToString();
                    this.dt_internacao.Text = dtdados.Rows[0]["DT_INTERNACAO"].ToString();
                    this.ds_hora.Text = dtdados.Rows[0]["HR_ENTRADA"].ToString();
                    this.dt_idade.Text = dtdados.Rows[0]["DS_IDADE"].ToString();
                    this.dt_obito.Text = dtdados.Rows[0]["DT_OBITO"].ToString();
                    this.dt_obtio_hr.Text = dtdados.Rows[0]["DT_HORA"].ToString();
                    this.nr_atestado.Text = dtdados.Rows[0]["NR_DECLARACAO"].ToString();
                    this.nm_medico.Text = dtdados.Rows[0]["NM_MEDICO"].ToString();
                    this.nr_crm.Text = dtdados.Rows[0]["DS_CRM"].ToString();
                    this.ds_causa_obito.Text = dtdados.Rows[0]["DS_CID_DIR"].ToString();
                    this.ds_causa_secundaria.Text = dtdados.Rows[0]["CD_CAUSA_SECUNDARIA"].ToString();
                    this.ds_setor.Text = dtdados.Rows[0]["DS_SETOR_OBITO"].ToString();
                    this.ds_diag.Text = dtdados.Rows[0]["DS_DIAGNOSTICO"].ToString();                    
                    this.nr_notificacao.Text = Convert.ToString(this.uid);
                    this.nr_prodecente.Text = IdProcedente;
                    this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";
                    this.nr_prodecente.Attributes["style"] = "color:red; font-weight:bold;";

                    //this.ds_nome.Attributes["style"] = "color:black;";
                    //this.dt_nascimento.Attributes["style"] = "color:black;";
                    //this.nr_atendimento.Attributes["style"] = "color:black;";
                    //this.dt_internacao.Attributes["style"] = "color:black;";
                    //this.ds_hora.Attributes["style"] = "color:black;";
                    //this.nm_medico.Attributes["style"] = "color:black;";
                    //this.ds_ocorrencia.Attributes["style"] = "color:black;";
                    

                    /*-- LONDRES OBITO--*/
                    if (dtdados.Rows[0]["IE_INICIO_TRATAMENTO"].ToString() != "")
                    {                     
                    this.Rd_Obito_Inicio_Tratamento.Items.FindByValue(dtdados.Rows[0]["IE_INICIO_TRATAMENTO"].ToString()).Selected = true;
                    }

                    if (dtdados.Rows[0]["IE_CIRURGICO_ANESTESICO"].ToString() != "")
                    {
                        this.Rd_Obito_Cirurgico_Anestesico.Items.FindByValue(dtdados.Rows[0]["IE_CIRURGICO_ANESTESICO"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_OPERATÓRIO_IMEDIATO"].ToString() != "")
                    {
                        this.Rd_Obito_Operatório_Imediato.Items.FindByValue(dtdados.Rows[0]["IE_OPERATÓRIO_IMEDIATO"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_ATENDIMENTO_EMERGENCIAL"].ToString() != "")
                    {
                        this.Rd_Obito_Atendimento_Emergencial.Items.FindByValue(dtdados.Rows[0]["IE_ATENDIMENTO_EMERGENCIAL"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_EVITAR_CAUSA"].ToString() != "")
                    {
                        this.Rd_Obito_Evitar_Causa.Items.FindByValue(dtdados.Rows[0]["IE_EVITAR_CAUSA"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_CAUSA_FORAM_TOMADAS"].ToString() != "")
                    {
                        this.Rd_Obito_Causa_Foram_Tomadas.Items.FindByValue(dtdados.Rows[0]["IE_CAUSA_FORAM_TOMADAS"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_CAUSA_FOSSEM_TOMADAS"].ToString() != "")
                    {
                        this.Rd_Obito_Causa_Fossem_Tomadas.Items.FindByValue(dtdados.Rows[0]["IE_CAUSA_FOSSEM_TOMADAS"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_ESPECIFICO_PRONTUARIO"].ToString() != "")
                    {
                        this.Rd_Obito_Especifico_Prontuario.Items.FindByValue(dtdados.Rows[0]["IE_ESPECIFICO_PRONTUARIO"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_RECONHECIDAS_ANTES"].ToString() != "")
                    {
                        this.Rd_Obito_Reconhecidas_Antes.Items.FindByValue(dtdados.Rows[0]["IE_RECONHECIDAS_ANTES"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_DESENCADEAMENTO_MORTE"].ToString() != "")
                    {
                        this.Rd_Obito_Desencadeamento_Morte.Items.FindByValue(dtdados.Rows[0]["IE_DESENCADEAMENTO_MORTE"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_DIAGNÓSTICO_TRATAVEL"].ToString() != "")
                    {
                        this.Rd_Obito_Diagnóstico_Tratavel.Items.FindByValue(dtdados.Rows[0]["IE_DIAGNÓSTICO_TRATAVEL"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_INCONSISTENTE"].ToString() != "")
                    {
                        this.Rd_Obito_Inconsistente.Items.FindByValue(dtdados.Rows[0]["IE_INCONSISTENTE"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_FOI_CONSIDERADA"].ToString() != "")
                    {
                        this.Rd_Obito_Foi_Considerada.Items.FindByValue(dtdados.Rows[0]["IE_FOI_CONSIDERADA"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_CONSIDERADO"].ToString() != "")
                    {
                        this.Rd_Obito_considerado.Items.FindByValue(dtdados.Rows[0]["IE_CONSIDERADO"].ToString()).Selected = true;		
                    }
                    if (dtdados.Rows[0]["IE_NECROPSIA"].ToString() != "")
                    {
                        this.Rd_Obito_Necropsia.Items.FindByValue(dtdados.Rows[0]["IE_NECROPSIA"].ToString()).Selected = true;
                    }

                    this.Tx_Obito_Atendimento_Emergencial.Text = dtdados.Rows[0]["DS_ATENDIMENTO_EMERGENCIAL"].ToString();

                    this.Tx_Obito_Laudo.Text = dtdados.Rows[0]["DS_LAUDO"].ToString();
                    this.Tx_Obito_Obs.Text = dtdados.Rows[0]["DS_OBS"].ToString();

                    this.Tx_Obito_Cronologia.Text = dtdados.Rows[0]["DS_CRONOLOGIA"].ToString();
                    this.Tx_Obito_Aspectos.Text = dtdados.Rows[0]["DS_ASPECTOS"].ToString();

                    this.Tx_Obito_Fatores_Paciente.Text = dtdados.Rows[0]["DS_FAT_PACIENTE"].ToString();
                    this.Tx_Obito_Fatores_Paciente_Rec.Text = dtdados.Rows[0]["DS_FAT_PACIENTE_REC"].ToString();
                    this.Tx_Obito_Fatores_Tarefa.Text = dtdados.Rows[0]["DS_FAT_TAREFA"].ToString();
                    this.Tx_Obito_Fatores_Tarefa_Rec.Text = dtdados.Rows[0]["DS_FAT_TAREFA_REC"].ToString();
                    this.Tx_Obito_Fatores_Individuais.Text = dtdados.Rows[0]["DS_FAT_INDIVIDUAIS"].ToString();
                    this.Tx_Obito_Fatores_Individuais_Rec.Text = dtdados.Rows[0]["DS_FAT_INDIVIDUAIS_REC"].ToString();
                    this.Tx_Obito_Fatores_Equipe.Text = dtdados.Rows[0]["DS_FAT_EQUIPE"].ToString();
                    this.Tx_Obito_Fatores_Equipe_Rec.Text = dtdados.Rows[0]["DS_FAT_EQUIPE_REC"].ToString();
                    this.Tx_Obito_Fatores_Ambiente_Trabalho.Text = dtdados.Rows[0]["DS_FAT_AMBIENTE_TRAB"].ToString();
                    this.Tx_Obito_Fatores_Ambiente_Trabalho_Rec.Text = dtdados.Rows[0]["DS_FAT_AMBIENTE_TRAB_REC"].ToString();
                    this.Tx_Obito_Fatores_Organizacionais.Text = dtdados.Rows[0]["DS_FAT_ORGANIZACIONAIS"].ToString();
                    this.Tx_Obito_Fatores_Organizacionais_Rec.Text = dtdados.Rows[0]["DS_FAT_ORGANIZACIONAIS_REC"].ToString();

                    this.Ch_Inconclusivo.Checked = (dtdados.Rows[0]["IE_INCONCLUSIVO"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_Inevitavel.Checked = (dtdados.Rows[0]["IE_INEVITAVEL"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_Evidencias.Checked = (dtdados.Rows[0]["IE_EVIDENCIAS"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_Evitavel.Checked = (dtdados.Rows[0]["IE_EVITAVEL"].ToString().ToUpper() == "S") ? true : false;

                    this.Tx_Mudancas.Text = dtdados.Rows[0]["DS_MUDANCAS"].ToString();
                    this.Tx_Obito_Avaliadora.Text = dtdados.Rows[0]["DS_AVALIADORA"].ToString();
                    this.dt_Prot_Lond_O.Text = dtdados.Rows[0]["DT_PROT_LOND_O"].ToString();
                    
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
                            " ,TO_CHAR(AP.DT_NASCIMENTO , 'DD/MM/YYYY') DT_NASCIMENTO  " +
                            " ,AP.DS_SEXO,AP.DS_IDADE " +
                            " ,SUBSTR(OBTER_NOME_SETOR(Ap.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR  " +
                            " ,substr(AP.DT_INTERNACAO , 1,10) DT_INTERNACAO  " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            "        FROM PERI_NOTIFICACAO_SETOR S " +
                            "        WHERE S.ID_NOTIFICACAO_SETOR = PE.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,substr(AP.DT_INTERNACAO, -8,5) HR_ENTRADA " +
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
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP, " +                           
                            "SUBSTR(OBTER_NOME_PF(A.CD_MEDICO), 1, 100) NM_MEDICO," +
                            "SUBSTR(OBTER_CRM_MEDICO(A.CD_MEDICO), 1, 100) DS_CRM," +
                            "A.NR_DECLARACAO," +
                            "TO_CHAR(A.DT_OBITO, 'DD/MM/YYYY') DT_OBITO, " +
                            "TO_CHAR(A.DT_OBITO, 'HH24:MI:SS') DT_HORA,  " +
                            "SUBSTR(OBTER_DESC_CID(A.CD_CID_DIRETA),1,100) DS_CID_DIR," +
                            "PERI_CONCAT_CHAR_F(' - '," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_1),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_1),1,100))," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_2),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_2),1,100))," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_3),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_3),1,100))," +
                            "   DECODE(substr(obter_desc_cid(a.cd_cid_adic_4),1,100)," +
                            "       '','',substr(obter_desc_cid(a.cd_cid_adic_4),1,100)) " +
                            "   ) CD_CAUSA_SECUNDARIA," +
                            "substr(obter_desc_cid(a.cd_cid_basica),1,100) ds_cid_basica," +
                            "(SELECT SUBSTR(OBTER_NOME_SETOR(B.CD_SETOR_OBITO),1,100) " +
                            "   FROM ATENDIMENTO_PACIENTE B" +
                            "   WHERE B.NR_ATENDIMENTO	= PE.NR_ATENDIMENTO) DS_SETOR_OBITO," +
                            "   OBTER_DIAGNOSTICO_ATENDIMENTO(AP.NR_ATENDIMENTO) DS_DIAGNOSTICO," +
                            "   OBTER_CID_ATENDIMENTO(AP.NR_ATENDIMENTO,'P') CD_CID " +

                            " from atendimento_paciente_v ap  " +
                            "      ,PERI_NOTIFICACAO pe" +
                            "      ,DECLARACAO_OBITO A " +
                            " where 1=1 " +
                            " and pe.nr_atendimento = ap.NR_ATENDIMENTO(+) " +
                            " AND PE.NR_ATENDIMENTO = A.NR_ATENDIMENTO(+) " +
                            " AND pe.ID_NOTIFICACAO = " + this.uid +
                            " AND PE.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' ";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdProcedente = Convert.ToString(this.uidprocedente);

                    /* --  cabeçalho -- */
                    this.ds_nome.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    this.nr_atendimento.Text = dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.nr_prontuario.Text = dtdados.Rows[0]["CD_PESSOA_FISICA"].ToString();
                    this.dt_nascimento.Text = dtdados.Rows[0]["DT_NASCIMENTO"].ToString();
                    this.dt_sexo.Text = dtdados.Rows[0]["DS_SEXO"].ToString();
                    this.dt_internacao.Text = dtdados.Rows[0]["DT_INTERNACAO"].ToString();
                    this.ds_hora.Text = dtdados.Rows[0]["HR_ENTRADA"].ToString();
                    this.dt_idade.Text = dtdados.Rows[0]["DS_IDADE"].ToString();
                    this.dt_obito.Text = dtdados.Rows[0]["DT_OBITO"].ToString();
                    this.dt_obtio_hr.Text = dtdados.Rows[0]["DT_HORA"].ToString();
                    this.nr_atestado.Text = dtdados.Rows[0]["NR_DECLARACAO"].ToString();
                    this.nm_medico.Text = dtdados.Rows[0]["NM_MEDICO"].ToString();
                    this.nr_crm.Text = dtdados.Rows[0]["DS_CRM"].ToString();
                    this.ds_causa_obito.Text = dtdados.Rows[0]["DS_CID_DIR"].ToString();
                    this.ds_causa_secundaria.Text = dtdados.Rows[0]["CD_CAUSA_SECUNDARIA"].ToString();
                    this.ds_setor.Text = dtdados.Rows[0]["DS_SETOR_OBITO"].ToString();
                    this.ds_diag.Text = dtdados.Rows[0]["DS_DIAGNOSTICO"].ToString();                    
                    this.nr_notificacao.Text = Convert.ToString(this.uid);
                    this.nr_prodecente.Text = IdProcedente;
                    this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";
                    this.nr_prodecente.Attributes["style"] = "color:red; font-weight:bold;";


                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao carregar CarregaDadosInsert do Banco de Dados!", Ex.ToString());
            }
        }

        private void DefaultStatus()
        {
        /*-- Deixar padrão respostas como Não -- */
            if (Rd_Obito_Inicio_Tratamento.SelectedIndex == -1) 
            {
                Rd_Obito_Inicio_Tratamento.SelectedValue = "2";                 
            }
            if (Rd_Obito_Cirurgico_Anestesico.SelectedIndex == -1) 
            {
                Rd_Obito_Cirurgico_Anestesico.SelectedValue = "2";
            }
            if (Rd_Obito_Operatório_Imediato.SelectedIndex == -1) 
            {
                Rd_Obito_Operatório_Imediato.SelectedValue = "2";
            }
            if (Rd_Obito_Evitar_Causa.SelectedIndex == -1)
            {
                Rd_Obito_Evitar_Causa.SelectedValue = "2";
            }
            if (Rd_Obito_Causa_Foram_Tomadas.SelectedIndex == -1)
            {
                Rd_Obito_Causa_Foram_Tomadas.SelectedValue = "2";
            }
            if (Rd_Obito_Causa_Fossem_Tomadas.SelectedIndex == -1)
            {
                Rd_Obito_Causa_Fossem_Tomadas.SelectedValue = "2";
            }
            if (Rd_Obito_Reconhecidas_Antes.SelectedIndex == -1)
            {
                Rd_Obito_Reconhecidas_Antes.SelectedValue = "2";
            }
            if (Rd_Obito_Desencadeamento_Morte.SelectedIndex == -1)
            {
                Rd_Obito_Desencadeamento_Morte.SelectedValue = "2";
            }
            if (Rd_Obito_Diagnóstico_Tratavel.SelectedIndex == -1)
            {
                Rd_Obito_Diagnóstico_Tratavel.SelectedValue = "2";
            }
            if (Rd_Obito_Inconsistente.SelectedIndex == -1)
            {
                Rd_Obito_Inconsistente.SelectedValue = "2";
            }
            if (Rd_Obito_Necropsia.SelectedIndex == -1)
            {
                Rd_Obito_Necropsia.SelectedValue = "2";
            }

        }


    }
}