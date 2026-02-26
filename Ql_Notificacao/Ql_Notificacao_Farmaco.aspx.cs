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
    public partial class Ql_Notificacao_Farmaco : System.Web.UI.Page
    {
        private int uid;        
        private int usetor;        
        private string cd_estabelecimento_p;
        private char existeFarmaco;
        private int EdicaoFarmaco;
        private int ReturnPegaIdFarmaco;

        protected void Page_Load(object sender, EventArgs e)
        {            
            this.LiteralForm.Text       = "Formulário de Notificação  DESVIO DE QUALIDADE e REAÇÃO ADVERSA ";
            this.Literal1.Text          = "Identificação da Paciente:";
            this.Literal_Paciente.Text  = "Caso o evento tenha envolvido um paciente, informar:";
            this.Literal_Mat.Text       = "Material / produto/Saneante/Cosmético";
            this.Literal_Equip.Text     = "Equipamento Médico";
            this.Literal_Med.Text       = "Medicamento";
            this.Literal_Desc.Text      = "Descrição detalhada:";
            this.Literal_Comissao.Text  = "Uso exclusivo da Comissão de Padronização";
            this.Literal_Conduta.Text   = "Conduta Imediata:";

            /* Recebendo de Ql_Notificacao_Incidente_Lista_Usu como parametro do Grid*/
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            existeFarmaco       = this.VerificaFarmaco(uid);
            ReturnPegaIdFarmaco = this.PegaIdFarmaco(uid);

            if (!this.IsPostBack)
            {
                //if (this.Dt_ReabData.Text.ToString() == string.Empty)
                //{
                //    this.Dt_ReabData.Text = DateTime.Today.ToShortDateString();
                //}

                if (this.existeFarmaco == 'S')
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
            this.Rd_Local.Focus();
        }

        protected void bt_gravar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
	            {
                    if (this.ValidaForm())
                    {
                        if (this.existeFarmaco == 'S')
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
                    Response.Redirect("Ql_Notificacao_Incidente_Lista_Usu.aspx");
                }
            }
            catch
            {
                Response.Redirect("Ql_Notificacao_Expirado.aspx");
            }
        }

        private void Update()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_FARMACO SET " +
                                //" cd_setor_notificado		= " + ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                " CD_SETOR_NOTIFICADO		= " + this.usetor + 
                                " IE_LOCAL	                = '" + this.Rd_Local.SelectedValue.ToString() + "', " +
                                " IE_TIPO	                = '" + this.Rd_Tipo.SelectedValue.ToString() + "', " +
                                " DT_DESVIO	                = (TO_DATE('" + this.Dt_Desvio.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                " IE_REINCIDENTE	        = '" + this.Rd_Reincidente.SelectedValue.ToString() + "', " +
                                " IE_CLASSIFICACAO	        = '" + this.Rd_Classificacao.SelectedValue.ToString() + "', " +
                                " DS_MATERIAL_NOME 	        = '" + this.Tx_Material_Nome.Text.ToString() + "', " +
                                " DS_MATERIAL_MARCA	        = '" + this.Tx_Material_Marca.Text.ToString() + "', " +
                                " DS_MATERIAL_LOTE  	    = '" + this.Tx_Material_Lote.Text.ToString() + "', " +
                                " DT_MATERIAL_FABRICACAO	= (TO_DATE('" + this.Dt_Material_fabricação.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                " DT_MATERIAL_VALIDADE	    = (TO_DATE('" + this.Dt_Material_Validade.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                " DS_EQUIPAMENTO_NOME 	    = '" + this.Tx_Equipamento_Nome.Text.ToString() + "', " +
                                " DS_EQUIPAMENTO_MARCA	    = '" + this.Tx_Equipamento_Marca.Text.ToString() + "', " +
                                " DS_EQUIPAMENTO_MODELO	    = '" + this.Tx_Equipamento_Modelo.Text.ToString() + "', " +
                                " DS_EQUIPAMENTO_SERIE	    = '" + this.Tx_Equipamento_Serie.Text.ToString() + "', " +
                                " DS_EQUIPAMENTO_TAG	    = '" + this.Tx_Equipamento_Tag.Text.ToString() + "', " +
                                " IE_FALHA	                = '" + this.Rd_Falha.SelectedValue.ToString() + "', " +
                                " DS_MEDICAMENTO_NOME	    = '" + this.Tx_Medicamento_Nome.Text.ToString() + "', " +
                                " DS_MEDICAMENTO_DOSE	    = '" + this.Tx_Medicamento_Dose.Text.ToString() + "', " +
                                " DS_MEDICAMENTO_VIA 	    = '" + this.Tx_Medicamento_Via.Text.ToString() + "', " +
                                " DS_MEDICAMENTO_FABRICANTE	= '" + this.Tx_Medicamento_Fabricante.Text.ToString() + "', " +
                                " DS_MEDICAMENTO_LOTE 	    = '" + this.Tx_Medicamento_Lote.Text.ToString() + "', " +
                                " DT_MEDICAMENTO_VALIDADE 	= (TO_DATE('" + this.Dt_Medicamento_Validade.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                " DS_MEDICAMENTO_PRESCRICAO	= '" + this.Tx_Medicamento_prescricao.Text.ToString() + "', " +
                                " DS_DESCRICAO 	            = '" + this.Tx_Descricao.Text.ToString() + "', " +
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
                                " ID_USU_ALTERACAO	        = " + ((Usuario)Session["Usuario"]).Id +
                                " WHERE ID_FARMACO          = " + this.ReturnPegaIdFarmaco +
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

        private void Salvar()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_FARMACO),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_FARMACO";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_FARMACO " +                    
                                    " (ID_FARMACO " +
                                    " ,ID_NOTIFICACAO " +
                                    " ,CD_SETOR_NOTIFICADO " +
                                    " ,CD_ESTABELECIMENTO " +
                                    " ,IE_LOCAL " +
                                    " ,IE_TIPO " +
                                    " ,DT_DESVIO " +
                                    " ,IE_REINCIDENTE " +
                                    " ,IE_CLASSIFICACAO " +
                                    " ,DS_MATERIAL_NOME " +
                                    " ,DS_MATERIAL_MARCA " +
                                    " ,DS_MATERIAL_LOTE " +
                                    " ,DT_MATERIAL_FABRICACAO " +
                                    " ,DT_MATERIAL_VALIDADE " +
                                    " ,DS_EQUIPAMENTO_NOME " +
                                    " ,DS_EQUIPAMENTO_MARCA " +
                                    " ,DS_EQUIPAMENTO_MODELO " +
                                    " ,DS_EQUIPAMENTO_SERIE " +
                                    " ,DS_EQUIPAMENTO_TAG " +
                                    " ,IE_FALHA " +
                                    " ,DS_MEDICAMENTO_NOME " +
                                    " ,DS_MEDICAMENTO_DOSE " +
                                    " ,DS_MEDICAMENTO_VIA " +
                                    " ,DS_MEDICAMENTO_FABRICANTE " +
                                    " ,DS_MEDICAMENTO_LOTE " +
                                    " ,DT_MEDICAMENTO_VALIDADE " +
                                    " ,DS_MEDICAMENTO_PRESCRICAO " +
                                    " ,DS_DESCRICAO " +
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
                                    " ,ID_USU_EXCLUSAO) " +
                                    " VALUES("
                                    + IdNotificacaoNew + ", " +
                                    "" + this.uid + ", " +
                                    //((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + ", " +
                                    this.usetor + ", " +
                                    this.cd_estabelecimento_p + ", " +
                                    /*-- --*/
                                    "'" + this.Rd_Local.SelectedValue.ToString() + "', " +
                                    "'" + this.Rd_Tipo.SelectedValue.ToString() + "', " +
                                    " (TO_DATE('" + this.Dt_Desvio.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "'" + this.Rd_Reincidente.SelectedValue.ToString() + "', " +
                                    "'" + this.Rd_Classificacao.SelectedValue.ToString() + "', " +
                                    "'" + this.Tx_Material_Nome.Text.ToString() + "', " +
                                    "'" + this.Tx_Material_Marca.Text.ToString() + "', " +
                                    "'" + this.Tx_Material_Lote.Text.ToString() + "', " +
                                    " (TO_DATE('" + this.Dt_Material_fabricação.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    " (TO_DATE('" + this.Dt_Material_Validade.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "'" + this.Tx_Equipamento_Nome.Text.ToString() + "', " +
                                    "'" + this.Tx_Equipamento_Marca.Text.ToString() + "', " +
                                    "'" + this.Tx_Equipamento_Modelo.Text.ToString() + "', " +
                                    "'" + this.Tx_Equipamento_Serie.Text.ToString() + "', " +
                                    "'" + this.Tx_Equipamento_Tag.Text.ToString() + "', " +
                                    "'" + this.Rd_Falha.SelectedValue.ToString() + "', " +
                                    "'" + this.Tx_Medicamento_Nome.Text.ToString() + "', " +
                                    "'" + this.Tx_Medicamento_Dose.Text.ToString() + "', " +
                                    "'" + this.Tx_Medicamento_Via.Text.ToString() + "', " +
                                    "'" + this.Tx_Medicamento_Fabricante.Text.ToString() + "', " +
                                    "'" + this.Tx_Medicamento_Lote.Text.ToString() + "', " +
                                    " (TO_DATE('" + this.Dt_Medicamento_Validade.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "'" + this.Tx_Medicamento_prescricao.Text.ToString() + "', " +
                                    "'" + this.Tx_Descricao.Text.ToString() + "', " +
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
                                    ",NULL,NULL,NULL,NULL" +
                                    ")";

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

        private char VerificaFarmaco(int uid)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_NOTIFICACAO, X.CD_SETOR_NOTIFICADO, X.ID_FARMACO" +
                            " from PERI_NOTIFICACAO_FARMACO X " +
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
                    this.existeFarmaco = 'S';
                }
                else
                {
                    this.existeFarmaco = 'N';
                }

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }

            return existeFarmaco;

        }

        private int PegaIdFarmaco(int uid)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT  NF.ID_FARMACO,NF.ID_NOTIFICACAO " +
                            " FROM " +
                            "         PERI_NOTIFICACAO          PE," +
                            "         PERI_NOTIFICACAO_FARMACO NF" +
                            " WHERE 1 = 1   " +
                            " AND PE.ID_NOTIFICACAO = NF.ID_NOTIFICACAO" +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NF.CD_SETOR_NOTIFICADO =" + this.usetor + "";
                            //" AND NF.CD_SETOR_NOTIFICADO =" +
                            // ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento + "";


                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdFarmaco = Convert.ToInt32(dtdados.Rows[0]["ID_FARMACO"].ToString());
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            return ReturnPegaIdFarmaco;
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
                            " ,AP.DT_INTERNACAO,AP.HR_ENTRADA " +
                            "  " +
                            " ,PERI_CONCAT_CHAR_F(' - ', " +
                            "   DECODE(PE.CD_GQ_SETOR_1 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                                FROM PERI_NOTIFICACAO_SETOR C " +
                            "                                WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            "                         ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR                       " +
                            "                                FROM PERI_NOTIFICACAO_SETOR C                           " +
                            "                                WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            "                         ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                           FROM PERI_NOTIFICACAO_SETOR C " +
                            "                           WHERE C.ID_NOTIFICACAO_SETOR = PE.CD_GQ_SETOR_1)) " +
                            "           " +
                            " ,DECODE(PE.CD_GQ_SETOR_2 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                               FROM PERI_NOTIFICACAO_SETOR C " +
                            "                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2) " +
                            "                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                               FROM PERI_NOTIFICACAO_SETOR C " +
                            "                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2)  " +
                            "                        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                          FROM PERI_NOTIFICACAO_SETOR C " +
                            "                           WHERE C.ID_NOTIFICACAO_SETOR = PE.CD_GQ_SETOR_2)) " +
                            "           " +
                            " ,DECODE(PE.CD_GQ_SETOR_3 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                               FROM PERI_NOTIFICACAO_SETOR C " +
                            "                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            "                        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                               FROM PERI_NOTIFICACAO_SETOR C " +
                            "                               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            "                        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                          FROM PERI_NOTIFICACAO_SETOR C " +
                            "                          WHERE C.ID_NOTIFICACAO_SETOR = PE.CD_GQ_SETOR_3))  " +
                            " ) CD_SETOR_NOTIFICADO   " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(NVL(AP.CD_MEDICO_RESP,'0'), NULL),1,120) NM_MEDICO_RESP " +

                            /*-- Campo da tela--*/
                            ",NF.IE_LOCAL " +
                            ",NF.IE_TIPO " +                            
                            " ,TO_CHAR(NF.DT_DESVIO, 'DD/MM/YYYY') DT_DESVIO " +
                            ",NF.IE_REINCIDENTE " +
                            ",NF.IE_CLASSIFICACAO " +
                            ",NF.DS_MATERIAL_NOME " +
                            ",NF.DS_MATERIAL_MARCA " +
                            ",NF.DS_MATERIAL_LOTE " +                            
                            " ,TO_CHAR(NF.DT_MATERIAL_FABRICACAO, 'DD/MM/YYYY') DT_MATERIAL_FABRICACAO " +                            
                            " ,TO_CHAR(NF.DT_MATERIAL_VALIDADE, 'DD/MM/YYYY') DT_MATERIAL_VALIDADE " +
                            ",NF.DS_EQUIPAMENTO_NOME " +
                            ",NF.DS_EQUIPAMENTO_MARCA " +
                            ",NF.DS_EQUIPAMENTO_MODELO " +
                            ",NF.DS_EQUIPAMENTO_SERIE " +
                            ",NF.DS_EQUIPAMENTO_TAG " +
                            ",NF.IE_FALHA " +
                            ",NF.DS_MEDICAMENTO_NOME " +
                            ",NF.DS_MEDICAMENTO_DOSE " +
                            ",NF.DS_MEDICAMENTO_VIA " +
                            ",NF.DS_MEDICAMENTO_FABRICANTE " +
                            ",NF.DS_MEDICAMENTO_LOTE " +                            
                            " ,TO_CHAR(NF.DT_MEDICAMENTO_VALIDADE, 'DD/MM/YYYY') DT_MEDICAMENTO_VALIDADE " +
                            ",NF.DS_MEDICAMENTO_PRESCRICAO " +
                            ",NF.DS_DESCRICAO " +                            
                            " ,TO_CHAR(NF.DT_RECEBIMENTO, 'DD/MM/YYYY') DT_RECEBIMENTO " +
                            ",NF.IE_ANALISE " +                           
                            " ,TO_CHAR(NF.DT_ANALISE, 'DD/MM/YYYY') DT_ANALISE " +
                            ",NF.IE_DISTRIBUIDOR " +                            
                            " ,TO_CHAR(NF.DT_DISTRIBUIDOR, 'DD/MM/YYYY') DT_DISTRIBUIDOR " +
                            ",NF.DS_DISTRIBUIDOR_NOME " +
                            ",NF.IE_ANVISA " +                            
                            ",TO_CHAR(NF.DT_ANVISA, 'DD/MM/YYYY') DT_ANVISA " +
                            ",NF.IE_RECOLHIMENTO " +
                            ",NF.IE_REC_PERINATAL " +
                            ",NF.IE_REC_FORNECEDOR " +
                            ",NF.IE_REC_ANVISA " +                            
                            ",NF.DS_QUANTIDADE " +
                            ",NF.IE_ANALISE_LAB " +
                            ",NF.DS_ANALISE_LAB " +
                            ",NF.DS_DESFECHO " +
                            ",NF.IE_SITUACAO " +                            
                            " ,TO_CHAR(NF.DT_INCLUSAO, 'DD/MM/YYYY') DT_INCLUSAO " +
                            ",NF.ID_USU_INCLUSAO " +                            
                            " ,TO_CHAR(NF.DT_ALTERACAO, 'DD/MM/YYYY') DT_ALTERACAO " +
                            ",NF.ID_USU_ALTERACAO " +                            
                            " ,TO_CHAR(NF.DT_EXCLUSAO, 'DD/MM/YYYY') DT_EXCLUSAO " +
                            ",NF.ID_USU_EXCLUSAO " +
                            /*----*/                            
                            " FROM ATENDIMENTO_PACIENTE_V           AP " +
                            "      ,PERI_NOTIFICACAO                PE " +
                            "      ,PERI_NOTIFICACAO_FARMACO        NF " +
                            " WHERE 1=1 " +                    
                            " AND PE.NR_ATENDIMENTO = AP.NR_ATENDIMENTO(+) " +
                            " AND PE.ID_NOTIFICACAO = NF.ID_NOTIFICACAO(+) " +
                            " AND PE.ID_NOTIFICACAO = " + this.uid +
                            " AND NF.CD_ESTABELECIMENTO    = " + cd_estabelecimento_p + "";
                            //" AND NF.CD_SETOR_NOTIFICADO = " + ((Usuario)Session["Usuario"]).Cd_Setor_Atendimento;


                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();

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
                    this.ds_nome.Attributes["style"] = "color:black;";
                    this.dt_nascimento.Attributes["style"] = "color:black;";
                    this.nr_atendimento.Attributes["style"] = "color:black;";
                    this.dt_internacao.Attributes["style"] = "color:black;";
                    this.ds_hora.Attributes["style"] = "color:black;";
                    this.nm_medico.Attributes["style"] = "color:black;";
                    this.ds_ocorrencia.Attributes["style"] = "color:black;";
                    this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";

                    /*-- FARMACO --*/

                    if (dtdados.Rows[0]["IE_LOCAL"].ToString() != "")
                    {
                        this.Rd_Local.Items.FindByValue(dtdados.Rows[0]["IE_LOCAL"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_TIPO"].ToString() != "")
                    {
                        this.Rd_Tipo.Items.FindByValue(dtdados.Rows[0]["IE_TIPO"].ToString()).Selected = true;
                    }

                    this.Dt_Desvio.Text = dtdados.Rows[0]["DT_DESVIO"].ToString();

                    if (dtdados.Rows[0]["IE_REINCIDENTE"].ToString() != "")
                    {
                        this.Rd_Reincidente.Items.FindByValue(dtdados.Rows[0]["IE_REINCIDENTE"].ToString()).Selected = true;
                    }
                    if (dtdados.Rows[0]["IE_CLASSIFICACAO"].ToString() != "")
                    {
                        this.Rd_Classificacao.Items.FindByValue(dtdados.Rows[0]["IE_CLASSIFICACAO"].ToString()).Selected = true;
                    }

                    this.Tx_Material_Nome.Text          = dtdados.Rows[0]["DS_MATERIAL_NOME"].ToString();				
                    this.Tx_Material_Marca.Text         = dtdados.Rows[0]["DS_MATERIAL_MARCA"].ToString();				
                    this.Tx_Material_Lote.Text          = dtdados.Rows[0]["DS_MATERIAL_LOTE"].ToString();				
                    this.Dt_Material_fabricação.Text    = dtdados.Rows[0]["DT_MATERIAL_FABRICACAO"].ToString();				
                    this.Dt_Material_Validade.Text      = dtdados.Rows[0]["DT_MATERIAL_VALIDADE"].ToString();								
                    this.Tx_Equipamento_Nome.Text       = dtdados.Rows[0]["DS_EQUIPAMENTO_NOME"].ToString();				
                    this.Tx_Equipamento_Marca.Text      = dtdados.Rows[0]["DS_EQUIPAMENTO_MARCA"].ToString();				
                    this.Tx_Equipamento_Modelo.Text     = dtdados.Rows[0]["DS_EQUIPAMENTO_MODELO"].ToString();				
                    this.Tx_Equipamento_Serie.Text      = dtdados.Rows[0]["DS_EQUIPAMENTO_SERIE"].ToString();				
                    this.Tx_Equipamento_Tag.Text        = dtdados.Rows[0]["DS_EQUIPAMENTO_TAG"].ToString();

                    if (dtdados.Rows[0]["IE_FALHA"].ToString() != "")
                    {
                        this.Rd_Falha.Items.FindByValue(dtdados.Rows[0]["IE_FALHA"].ToString()).Selected = true;
                    }

                    this.Tx_Medicamento_Nome.Text           = dtdados.Rows[0]["DS_MEDICAMENTO_NOME"].ToString();				
                    this.Tx_Medicamento_Dose.Text           = dtdados.Rows[0]["DS_MEDICAMENTO_DOSE"].ToString();				
                    this.Tx_Medicamento_Via.Text            = dtdados.Rows[0]["DS_MEDICAMENTO_VIA"].ToString();				
                    this.Tx_Medicamento_Fabricante.Text     = dtdados.Rows[0]["DS_MEDICAMENTO_FABRICANTE"].ToString();				
                    this.Tx_Medicamento_Lote.Text           = dtdados.Rows[0]["DS_MEDICAMENTO_LOTE"].ToString();				
                    this.Dt_Medicamento_Validade.Text       = dtdados.Rows[0]["DT_MEDICAMENTO_VALIDADE"].ToString();				
                    this.Tx_Medicamento_prescricao.Text     = dtdados.Rows[0]["DS_MEDICAMENTO_PRESCRICAO"].ToString();								
                    this.Tx_Descricao.Text                  = dtdados.Rows[0]["DS_DESCRICAO"].ToString();								
                    this.Dt_Recebimento.Text                = dtdados.Rows[0]["DT_RECEBIMENTO"].ToString();    
                    this.Ch_Analise.Checked                 = (dtdados.Rows[0]["IE_ANALISE"].ToString().ToUpper() == "S") ? true : false;				
                    this.Dt_Analise.Text                    = dtdados.Rows[0]["DT_ANALISE"].ToString();								
                    this.Ch_distribuidor.Checked            = (dtdados.Rows[0]["IE_DISTRIBUIDOR"].ToString().ToUpper() == "S") ? true : false;				
                    this.Dt_distribuidor.Text               = dtdados.Rows[0]["DT_DISTRIBUIDOR"].ToString();				
                    this.Tx_distribuidor_nome.Text          = dtdados.Rows[0]["DS_DISTRIBUIDOR_NOME"].ToString();								
                    this.Ch_Anvisa.Checked                  = (dtdados.Rows[0]["IE_ANVISA"].ToString().ToUpper() == "S") ? true : false;				
                    this.Dt_Anvisa.Text                     = dtdados.Rows[0]["DT_ANVISA"].ToString();								
                    this.Ch_Recolhimento.Checked            = (dtdados.Rows[0]["IE_RECOLHIMENTO"].ToString().ToUpper() == "S") ? true : false;				
                    this.Ch_Rec_Perinatal.Checked           = (dtdados.Rows[0]["IE_REC_PERINATAL"].ToString().ToUpper() == "S") ? true : false;				
                    this.Ch_Rec_Fornecedor.Checked          = (dtdados.Rows[0]["IE_REC_FORNECEDOR"].ToString().ToUpper() == "S") ? true : false;				
                    this.Ch_Rec_Anvisa.Checked              = (dtdados.Rows[0]["IE_REC_ANVISA"].ToString().ToUpper() == "S") ? true : false;				
                    this.Tx_Quantidade.Text                 = dtdados.Rows[0]["DS_QUANTIDADE"].ToString();								
                    this.Ch_Analise_Lab	.Checked            = (dtdados.Rows[0]["IE_ANALISE_LAB"].ToString().ToUpper() == "S") ? true : false;				
                    this.Tx_Analise_Lab.Text                = dtdados.Rows[0]["DS_ANALISE_LAB"].ToString();								
                    this.Tx_Desfecho.Text                   = dtdados.Rows[0]["DS_DESFECHO"].ToString();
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
                            " ,PERI_CONCAT_CHAR_F(' - ', " +
                            " decode(PE.Cd_Gq_Setor_1 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                              FROM PERI_NOTIFICACAO_SETOR C " +
                            "                              WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            "        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "               FROM PERI_NOTIFICACAO_SETOR C " +
                            "               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_1) " +
                            "        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "          FROM PERI_NOTIFICACAO_SETOR C " +
                            "          WHERE C.ID_NOTIFICACAO_SETOR = PE.Cd_Gq_Setor_1)), " +
                            " decode(PE.Cd_Gq_Setor_2 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                              FROM PERI_NOTIFICACAO_SETOR C " +
                            "                              WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2) " +
                            "        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "               FROM PERI_NOTIFICACAO_SETOR C " +
                            "               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_2)  " +
                            "        ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "          FROM PERI_NOTIFICACAO_SETOR C " +
                            "           WHERE C.ID_NOTIFICACAO_SETOR = PE.Cd_Gq_Setor_2)), " +
                            " decode(PE.Cd_Gq_Setor_3 ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                              FROM PERI_NOTIFICACAO_SETOR C " +
                            "                              WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            "        ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "               FROM PERI_NOTIFICACAO_SETOR C " +
                            "               WHERE C.ID_NOTIFICACAO_SETOR = CD_SETOR_NOTIFICADO_3) " +
                            "       ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "         FROM PERI_NOTIFICACAO_SETOR C " +
                            "         WHERE C.ID_NOTIFICACAO_SETOR = PE.Cd_Gq_Setor_3))  " +
                            " ) CD_SETOR_NOTIFICADO	 " +
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP " +
                            " from atendimento_paciente_v ap  " +
                            "      ,PERI_NOTIFICACAO pe" +
                            " where 1=1 " +
                            //" and pe.nr_atendimento = ap.CD_PESSOA_FISICA(+) " +
                            " and pe.nr_atendimento = ap.NR_ATENDIMENTO(+) " +
                            " AND pe.ID_NOTIFICACAO = " + this.uid;

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();

                    this.ds_nome.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    this.dt_nascimento.Text = dtdados.Rows[0]["DT_NASCIMENTO"].ToString();
                    this.nr_atendimento.Text = dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.dt_internacao.Text = dtdados.Rows[0]["DT_INTERNACAO"].ToString();
                    this.ds_hora.Text = dtdados.Rows[0]["HR_ENTRADA"].ToString();
                    this.nm_medico.Text = dtdados.Rows[0]["NM_MEDICO_RESP"].ToString();
                    this.ds_ocorrencia.Text = dtdados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString();
                    this.nr_notificacao.Text = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    this.ds_nome.Attributes["style"] = "color:black;";
                    this.dt_nascimento.Attributes["style"] = "color:black;";
                    this.nr_atendimento.Attributes["style"] = "color:black;";
                    this.dt_internacao.Attributes["style"] = "color:black;";
                    this.ds_hora.Attributes["style"] = "color:black;";
                    this.nm_medico.Attributes["style"] = "color:black;";
                    this.ds_ocorrencia.Attributes["style"] = "color:black;";
                    this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao carregar CarregaDadosInsert do Banco de Dados!", Ex.ToString());
            }
        }

        private bool ValidaForm()
        {
            bool ResultadoValida = true;

            if (Rd_Local.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Unidade Barra ou Laranjeiras?", null);
                this.Rd_Local.Focus();
            }

            if (Rd_Tipo.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Tipo Queixa Técnica ou Reação Adversa? ", null);
                this.Rd_Tipo.Focus();
            }

            if (Rd_Reincidente.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Reincidente? Sim ou Não? ", null);
                this.Rd_Reincidente.Focus();
            }

            if (Rd_Classificacao.SelectedIndex == -1)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Classificação ", null);
                this.Rd_Classificacao.Focus();
            }
            return ResultadoValida;
        }

    }
}