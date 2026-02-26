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
    public partial class Ql_Notificacao_Editar_Desvio_Qualidade : System.Web.UI.Page
    {

        private int uid;
        private int usetor;
        string FocusCampo = "";
        private string cd_estabelecimento_p;

        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo como parametro do Grid */
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            //this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            if (!this.IsPostBack)
            {
                this.CarregaDadosEdicao(uid);
            }
        }

        private void CarregaDadosEdicao(int uid)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " SELECT ID_DESVIOQ,CD_ESTABELECIMENTO,CD_SETOR_NOTIFICADO " +
                                " ,IE_TIPO " +
                                " ,RTRIM(TO_CHAR( SUBSTR(NR_DESVIOQ, 5, 9) , 'FM999999999999990.99'), '.') NR_DESVIOQ " +
                                " ,TO_CHAR(DT_DESVIO, 'DD/MM/YYYY') DT_DESVIO " +
                                " ,IE_REINCIDENTE " +
                                " ,IE_CLASSIFICACAO " +
                                " ,DS_MATERIAL_NOME " +
                                " ,DS_MATERIAL_MARCA " +
                                " ,DS_MATERIAL_LOTE " +
                                " ,TO_CHAR(DT_MATERIAL_FABRICACAO, 'DD/MM/YYYY') DT_MATERIAL_FABRICACAO " +
                                " ,TO_CHAR(DT_MATERIAL_VALIDADE, 'DD/MM/YYYY') DT_MATERIAL_VALIDADE " +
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
                                " ,TO_CHAR(DT_MEDICAMENTO_VALIDADE, 'DD/MM/YYYY') DT_MEDICAMENTO_VALIDADE " +
                                " ,DS_MEDICAMENTO_PRESCRICAO " +
                                " ,DS_DESCRICAO " +
                                " ,NR_ATENDIMENTO, " +
                                " (select obter_nome_paciente(PND.nr_atendimento)  " +
                                "        from atendimento_paciente " +
                                "        where nr_atendimento = PND.nr_atendimento)   DS_NOME " +
                                " ,PND.DS_NOME DS_USUARIO " +
                                " FROM PERI_NOTIFICACAO_DESVIOQ PND " +
                                " WHERE 1=1 " +

                                " AND CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                                " AND ID_DESVIOQ            = " + this.uid;

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_DESVIOQ"].ToString();

                    if (dtdados.Rows[0]["IE_TIPO"].ToString() != "")
                    {
                        this.Rd_Tipo.Items.FindByValue(dtdados.Rows[0]["IE_TIPO"].ToString()).Selected = true;
                    }
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }

        private bool Update()
        {
            bool tempValue = false;

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                /* -- Verifica CD_SETOR_A_NOTIFICAR --*/
                string SetoraNotificar = "";
                var IeClassificacao = "";
                var SetoraNotificarUpdate = "";

                var DesvioqEstab = this.Rd_Tipo.SelectedValue.ToString();

                string sqlproximo1 = " SELECT CD_SETOR_A_NOTIFICAR ,IE_CLASSIFICACAO FROM PERI_NOTIFICACAO_DESVIOQ " +
                                     " WHERE   1=1 " +
                                     " AND     ID_DESVIOQ                = " + uid +
                                     " AND    CD_ESTABELECIMENTO         = '" + cd_estabelecimento_p + "' ";

                OleDbCommand comm_proximo1 = new OleDbCommand(sqlproximo1, conn);
                OleDbDataAdapter msda2 = new OleDbDataAdapter(comm_proximo1);
                DataTable dtdados2 = new DataTable();
                msda2.Fill(dtdados2);

                SetoraNotificar = dtdados2.Rows[0]["CD_SETOR_A_NOTIFICAR"].ToString();
                IeClassificacao = dtdados2.Rows[0]["IE_CLASSIFICACAO"].ToString();

                if (this.Rd_Tipo.SelectedValue.ToString() == "2") //Reação Adversa
                {
                    if (IeClassificacao == "1" ||
                    IeClassificacao == "2" ||
                    IeClassificacao == "3" ||
                    IeClassificacao == "4" ||
                    IeClassificacao == "6")
                    {                        
                        SetoraNotificarUpdate  = "22";                        
                    }
                }
                if (this.Rd_Tipo.SelectedValue.ToString() == "1") // Desvio de Qualidade
                {
                    if (IeClassificacao == "1")
                    {
                        SetoraNotificarUpdate = "22";     
                    }
                    if (IeClassificacao == "2" ||
                    IeClassificacao == "3" ||
                    IeClassificacao == "4" ||
                    IeClassificacao == "6")
                    {
                        SetoraNotificarUpdate = "2";
                    }
                    if (IeClassificacao == "5")
                    {
                        SetoraNotificarUpdate = "20";
                    }
                }

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_DESVIOQ SET " +
                                " IE_TIPO		                    = '" + this.Rd_Tipo.SelectedValue.ToString() + "', " +
                                " CD_SETOR_A_NOTIFICAR              = '" + SetoraNotificarUpdate  + "', " +
                                " dt_alteracao			            = SYSDATE, " +
                                " id_usu_alteracao		            = " + ((Usuario)Session["Usuario"]).Id +
                                " WHERE   1=1 " +
                                " AND     ID_DESVIOQ                = " + uid +
                                " AND    CD_ESTABELECIMENTO         = '" + cd_estabelecimento_p + "' ";


                OleDbCommand comm_sqlUpdate = new OleDbCommand(sqlUpdate, conn);
                comm_sqlUpdate.ExecuteNonQuery();

                tempValue = true;

                Response.Redirect("Ql_Notificacao_Lista_QueixaReacao.aspx");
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

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Lista_QueixaReacao.aspx");
        }


        private bool ValidaForm()
        {
            bool ResultadoValida = true;
            string Mensagem = ValidaRespostas();

            if (Mensagem != "")
            {
                UtilClasse.Mensagem(this, "É obrigatório responder alguns campos sem resposta: " + Mensagem, null);
                ResultadoValida = false;
            }

            return ResultadoValida;
        }

        protected string ValidaRespostas()
        {
            string Mensagem = "";
            return Mensagem;

        }

        protected void bt_enviar_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidaForm())
                {
                    this.Update();                    
                }
                else
                {
                    
                }
            }
            catch
            {
            }
        }
        
    }
}