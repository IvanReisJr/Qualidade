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
    public partial class Ql_Notificacao_Rel_Farmaco_UtiNeo : System.Web.UI.Page
    {
        private int Total;
        private int uid;
        private int usetor;
        private string cd_estabelecimento_p;
        private string Nr_Seq_Conduta;
        private char ExisteConduta;
        private int ReturnPegaIdConduta;
        private int Valor;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Literal_Algoritimo.Text = "Algorítimo para detecção e classificação de reação adversa a medicamentos (ram) em pacientes de unidade de terapia intensiva neonatal";
            this.Literal_Titulo.Text = "Uso exclusivo da Comissão de Padronização";
            this.Literal_Conduta.Text = "Conduta Imediata";
            this.Literal_Gatilho.Text = "Gatilho";

            /* Recebendo de Ql_Notificacao_Incidente_Lista_Usu como parametro do Grid*/
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            ExisteConduta = this.VerificaConduta(uid, usetor);
            ReturnPegaIdConduta = this.PegaIdConduta(uid, usetor);

            if (!this.IsPostBack)
            {
                //ExisteConduta = this.VerificaConduta(uid, usetor);
                //ReturnPegaIdConduta = this.PegaIdConduta(uid, usetor);
                this.Tx_Soma_1.Text = "0";
                this.Tx_Soma_2.Text = "0";
                this.Tx_Soma_3.Text = "0";
                this.Tx_Soma_4.Text = "0";
                this.Tx_Soma_5.Text = "0";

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

                string sql = " SELECT C.ID_NARANJO_NEO, " +
                                " C.ID_NOTIFICACAO_FK, " +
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
                                " C.DS_DESFECHO, " +
                                /*- Gatilho -*/
                                " C.IE_GATILHO_1 , " +
                                " C.IE_GATILHO_2 , " +
                                " C.IE_GATILHO_3 , " +
                                " C.IE_GATILHO_4 , " +
                                " C.IE_GATILHO_5 , " +
                                " C.IE_GATILHO_6 , " +
                                " C.IE_GATILHO_7 , " +
                                " C.IE_GATILHO_8 , " +
                                " C.IE_GATILHO_9 , " +
                                " C.IE_GATILHO_10 , " +
                                " C.IE_GATILHO_11 , " +
                                " C.IE_GATILHO_12 , " +
                                " C.IE_GATILHO_13 , " +
                                " C.IE_GATILHO_14 , " +
                                " C.IE_GATILHO_15 , " +
                                " C.IE_GATILHO_16 , " +
                                " C.IE_GATILHO_17 , " +
                                /*- Algorítmo -*/
                                " C.DS_MEDICAMENTO_1, " +
                                " C.DS_MEDICAMENTO_2, " +
                                " C.DS_MEDICAMENTO_3, " +
                                " C.DS_MEDICAMENTO_4, " +
                                " C.DS_MEDICAMENTO_5, " +
                                " C.IE_RESPOSTA_1_1 , " +
                                " C.IE_RESPOSTA_2_1 , " +
                                " C.IE_RESPOSTA_3_1 , " +
                                " C.IE_RESPOSTA_4_1 , " +
                                " C.IE_RESPOSTA_5_1 , " +
                                " C.IE_RESPOSTA_6_1 , " +
                                " C.IE_RESPOSTA_7_1 , " +
                                " C.IE_RESPOSTA_8_1 , " +
                                " C.IE_RESPOSTA_9_1 , " +
                                " C.IE_RESPOSTA_10_1, " +
                                " C.IE_RESPOSTA_11_1, " +
                                " C.IE_RESPOSTA_12_1, " +
                                " C.IE_RESPOSTA_13_1, " +
                                " C.IE_RESPOSTA_1_2 , " +
                                " C.IE_RESPOSTA_2_2 , " +
                                " C.IE_RESPOSTA_3_2 , " +
                                " C.IE_RESPOSTA_4_2 , " +
                                " C.IE_RESPOSTA_5_2 , " +
                                " C.IE_RESPOSTA_6_2 , " +
                                " C.IE_RESPOSTA_7_2 , " +
                                " C.IE_RESPOSTA_8_2 , " +
                                " C.IE_RESPOSTA_9_2 , " +
                                " C.IE_RESPOSTA_10_2 , " +
                                " C.IE_RESPOSTA_11_2 , " +
                                " C.IE_RESPOSTA_12_2 , " +
                                " C.IE_RESPOSTA_13_2 , " +
                                " C.IE_RESPOSTA_1_3, " +
                                " C.IE_RESPOSTA_2_3, " +
                                " C.IE_RESPOSTA_3_3, " +
                                " C.IE_RESPOSTA_4_3, " +
                                " C.IE_RESPOSTA_5_3, " +
                                " C.IE_RESPOSTA_6_3, " +
                                " C.IE_RESPOSTA_7_3, " +
                                " C.IE_RESPOSTA_8_3, " +
                                " C.IE_RESPOSTA_9_3, " +
                                " C.IE_RESPOSTA_10_3, " +
                                " C.IE_RESPOSTA_11_3, " +
                                " C.IE_RESPOSTA_12_3, " +
                                " C.IE_RESPOSTA_13_3, " +
                                " C.IE_RESPOSTA_1_4, " +
                                " C.IE_RESPOSTA_2_4, " +
                                " C.IE_RESPOSTA_3_4, " +
                                " C.IE_RESPOSTA_4_4, " +
                                " C.IE_RESPOSTA_5_4, " +
                                " C.IE_RESPOSTA_6_4, " +
                                " C.IE_RESPOSTA_7_4, " +
                                " C.IE_RESPOSTA_8_4, " +
                                " C.IE_RESPOSTA_9_4, " +
                                " C.IE_RESPOSTA_10_4, " +
                                " C.IE_RESPOSTA_11_4, " +
                                " C.IE_RESPOSTA_12_4, " +
                                " C.IE_RESPOSTA_13_4, " +
                                " C.IE_RESPOSTA_1_5, " +
                                " C.IE_RESPOSTA_2_5, " +
                                " C.IE_RESPOSTA_3_5, " +
                                " C.IE_RESPOSTA_4_5, " +
                                " C.IE_RESPOSTA_5_5, " +
                                " C.IE_RESPOSTA_6_5, " +
                                " C.IE_RESPOSTA_7_5, " +
                                " C.IE_RESPOSTA_8_5, " +
                                " C.IE_RESPOSTA_9_5, " +
                                " C.IE_RESPOSTA_10_5, " +
                                " C.IE_RESPOSTA_11_5, " +
                                " C.IE_RESPOSTA_12_5, " +
                                " C.IE_RESPOSTA_13_5, " +
                                " C.DS_SOMA_1, " +
                                " C.DS_SOMA_2, " +
                                " C.DS_SOMA_3, " +
                                " C.DS_SOMA_4, " +
                                " C.DS_SOMA_5 " +
                                " C.DS_ELABORADO, " +
                                " TO_CHAR(C.DT_ELABORADO, 'DD/MM/YYYY') DT_ELABORADO " +
                                " FROM   PERI_NOTIFICACAO_NARANJO_NEO C " +
                                " WHERE  1=1 " +
                                " AND C.IE_SITUACAO = 'A' " +
                                " AND C.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                                " AND C.CD_SETOR_NOTIFICADO = " + this.usetor +
                                " AND C.ID_NOTIFICACAO_FK = " + this.uid;


                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count == 1)
                {
                    this.Dt_Recebimento.Text = dtdados.Rows[0]["DT_RECEBIMENTO"].ToString();

                    this.Ch_Analise.Checked = (dtdados.Rows[0]["IE_ANALISE"].ToString().ToUpper() == "S") ? true : false;
                    this.Dt_Analise.Text = dtdados.Rows[0]["DT_ANALISE"].ToString();
                    /* -- Fazer a regra para inativar o campo ao clicar em Não. Só deve ficar habilitado se escolher “Sim”. -- */
                    if (this.Ch_Analise.Checked == false)
                    {
                        this.Dt_Analise.Enabled = false;
                        this.Dt_Analise.Text = string.Empty;
                    }
                    else
                    {
                        this.Dt_Analise.Enabled = true;
                    }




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
                    /*- Gatilho -*/
                    this.Ch_gatilho_1.Checked = (dtdados.Rows[0]["IE_GATILHO_1"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_2.Checked = (dtdados.Rows[0]["IE_GATILHO_2"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_3.Checked = (dtdados.Rows[0]["IE_GATILHO_3"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_4.Checked = (dtdados.Rows[0]["IE_GATILHO_4"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_5.Checked = (dtdados.Rows[0]["IE_GATILHO_5"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_6.Checked = (dtdados.Rows[0]["IE_GATILHO_6"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_7.Checked = (dtdados.Rows[0]["IE_GATILHO_7"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_8.Checked = (dtdados.Rows[0]["IE_GATILHO_8"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_9.Checked = (dtdados.Rows[0]["IE_GATILHO_9"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_10.Checked = (dtdados.Rows[0]["IE_GATILHO_10"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_11.Checked = (dtdados.Rows[0]["IE_GATILHO_11"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_12.Checked = (dtdados.Rows[0]["IE_GATILHO_12"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_13.Checked = (dtdados.Rows[0]["IE_GATILHO_13"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_14.Checked = (dtdados.Rows[0]["IE_GATILHO_14"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_15.Checked = (dtdados.Rows[0]["IE_GATILHO_15"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_16.Checked = (dtdados.Rows[0]["IE_GATILHO_16"].ToString().ToUpper() == "S") ? true : false;
                    this.Ch_gatilho_17.Checked = (dtdados.Rows[0]["IE_GATILHO_17"].ToString().ToUpper() == "S") ? true : false;
                    /*- Algorítmo -*/
                    this.tx_medicamento_1.Text = dtdados.Rows[0]["DS_MEDICAMENTO_1"].ToString();
                    this.tx_medicamento_2.Text = dtdados.Rows[0]["DS_MEDICAMENTO_2"].ToString();
                    this.tx_medicamento_3.Text = dtdados.Rows[0]["DS_MEDICAMENTO_3"].ToString();
                    this.tx_medicamento_4.Text = dtdados.Rows[0]["DS_MEDICAMENTO_4"].ToString();
                    this.tx_medicamento_5.Text = dtdados.Rows[0]["DS_MEDICAMENTO_5"].ToString();
                    this.dl_resposta_1_1.SelectedIndex = this.dl_resposta_1_1.Items.IndexOf(this.dl_resposta_1_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_1_1"].ToString()));
                    this.dl_resposta_2_1.SelectedIndex = this.dl_resposta_2_1.Items.IndexOf(this.dl_resposta_2_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_2_1"].ToString()));
                    this.dl_resposta_3_1.SelectedIndex = this.dl_resposta_3_1.Items.IndexOf(this.dl_resposta_3_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_3_1"].ToString()));
                    this.dl_resposta_4_1.SelectedIndex = this.dl_resposta_4_1.Items.IndexOf(this.dl_resposta_4_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_4_1"].ToString()));
                    this.dl_resposta_5_1.SelectedIndex = this.dl_resposta_5_1.Items.IndexOf(this.dl_resposta_5_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_5_1"].ToString()));
                    this.dl_resposta_6_1.SelectedIndex = this.dl_resposta_6_1.Items.IndexOf(this.dl_resposta_6_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_6_1"].ToString()));
                    this.dl_resposta_7_1.SelectedIndex = this.dl_resposta_7_1.Items.IndexOf(this.dl_resposta_7_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_7_1"].ToString()));
                    this.dl_resposta_8_1.SelectedIndex = this.dl_resposta_8_1.Items.IndexOf(this.dl_resposta_8_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_8_1"].ToString()));
                    this.dl_resposta_9_1.SelectedIndex = this.dl_resposta_9_1.Items.IndexOf(this.dl_resposta_9_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_9_1"].ToString()));
                    this.dl_resposta_10_1.SelectedIndex = this.dl_resposta_10_1.Items.IndexOf(this.dl_resposta_10_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_10_1"].ToString()));
                    //
                    this.dl_resposta_11_1.SelectedIndex = this.dl_resposta_11_1.Items.IndexOf(this.dl_resposta_11_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_11_1"].ToString()));
                    this.dl_resposta_12_1.SelectedIndex = this.dl_resposta_12_1.Items.IndexOf(this.dl_resposta_12_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_12_1"].ToString()));
                    this.dl_resposta_13_1.SelectedIndex = this.dl_resposta_13_1.Items.IndexOf(this.dl_resposta_13_1.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_13_1"].ToString()));
                    //
                    this.dl_resposta_1_2.SelectedIndex = this.dl_resposta_1_2.Items.IndexOf(this.dl_resposta_1_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_1_2"].ToString()));
                    this.dl_resposta_2_2.SelectedIndex = this.dl_resposta_2_2.Items.IndexOf(this.dl_resposta_2_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_2_2"].ToString()));
                    this.dl_resposta_3_2.SelectedIndex = this.dl_resposta_3_2.Items.IndexOf(this.dl_resposta_3_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_3_2"].ToString()));
                    this.dl_resposta_4_2.SelectedIndex = this.dl_resposta_4_2.Items.IndexOf(this.dl_resposta_4_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_4_2"].ToString()));
                    this.dl_resposta_5_2.SelectedIndex = this.dl_resposta_5_2.Items.IndexOf(this.dl_resposta_5_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_5_2"].ToString()));
                    this.dl_resposta_6_2.SelectedIndex = this.dl_resposta_6_2.Items.IndexOf(this.dl_resposta_6_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_6_2"].ToString()));
                    this.dl_resposta_7_2.SelectedIndex = this.dl_resposta_7_2.Items.IndexOf(this.dl_resposta_7_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_7_2"].ToString()));
                    this.dl_resposta_8_2.SelectedIndex = this.dl_resposta_8_2.Items.IndexOf(this.dl_resposta_8_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_8_2"].ToString()));
                    this.dl_resposta_9_2.SelectedIndex = this.dl_resposta_9_2.Items.IndexOf(this.dl_resposta_9_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_9_2"].ToString()));
                    this.dl_resposta_10_2.SelectedIndex = this.dl_resposta_10_2.Items.IndexOf(this.dl_resposta_10_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_10_2"].ToString()));
                    //
                    this.dl_resposta_11_2.SelectedIndex = this.dl_resposta_11_2.Items.IndexOf(this.dl_resposta_11_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_11_2"].ToString()));
                    this.dl_resposta_12_2.SelectedIndex = this.dl_resposta_12_2.Items.IndexOf(this.dl_resposta_12_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_12_2"].ToString()));
                    this.dl_resposta_13_2.SelectedIndex = this.dl_resposta_13_2.Items.IndexOf(this.dl_resposta_13_2.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_13_2"].ToString()));
                    //

                    this.dl_resposta_1_3.SelectedIndex = this.dl_resposta_1_3.Items.IndexOf(this.dl_resposta_1_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_1_3"].ToString()));
                    this.dl_resposta_2_3.SelectedIndex = this.dl_resposta_2_3.Items.IndexOf(this.dl_resposta_2_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_2_3"].ToString()));
                    this.dl_resposta_3_3.SelectedIndex = this.dl_resposta_3_3.Items.IndexOf(this.dl_resposta_3_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_3_3"].ToString()));
                    this.dl_resposta_4_3.SelectedIndex = this.dl_resposta_4_3.Items.IndexOf(this.dl_resposta_4_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_4_3"].ToString()));
                    this.dl_resposta_5_3.SelectedIndex = this.dl_resposta_5_3.Items.IndexOf(this.dl_resposta_5_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_5_3"].ToString()));
                    this.dl_resposta_6_3.SelectedIndex = this.dl_resposta_6_3.Items.IndexOf(this.dl_resposta_6_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_6_3"].ToString()));
                    this.dl_resposta_7_3.SelectedIndex = this.dl_resposta_7_3.Items.IndexOf(this.dl_resposta_7_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_7_3"].ToString()));
                    this.dl_resposta_8_3.SelectedIndex = this.dl_resposta_8_3.Items.IndexOf(this.dl_resposta_8_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_8_3"].ToString()));
                    this.dl_resposta_9_3.SelectedIndex = this.dl_resposta_9_3.Items.IndexOf(this.dl_resposta_9_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_9_3"].ToString()));
                    this.dl_resposta_10_3.SelectedIndex = this.dl_resposta_10_3.Items.IndexOf(this.dl_resposta_10_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_10_3"].ToString()));
                    //
                    this.dl_resposta_11_3.SelectedIndex = this.dl_resposta_11_3.Items.IndexOf(this.dl_resposta_11_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_11_3"].ToString()));
                    this.dl_resposta_12_3.SelectedIndex = this.dl_resposta_12_3.Items.IndexOf(this.dl_resposta_12_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_12_3"].ToString()));
                    this.dl_resposta_13_3.SelectedIndex = this.dl_resposta_13_3.Items.IndexOf(this.dl_resposta_13_3.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_13_3"].ToString()));
                    //
                    this.dl_resposta_1_4.SelectedIndex = this.dl_resposta_1_4.Items.IndexOf(this.dl_resposta_1_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_1_4"].ToString()));
                    this.dl_resposta_2_4.SelectedIndex = this.dl_resposta_2_4.Items.IndexOf(this.dl_resposta_2_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_2_4"].ToString()));
                    this.dl_resposta_3_4.SelectedIndex = this.dl_resposta_3_4.Items.IndexOf(this.dl_resposta_3_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_3_4"].ToString()));
                    this.dl_resposta_4_4.SelectedIndex = this.dl_resposta_4_4.Items.IndexOf(this.dl_resposta_4_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_4_4"].ToString()));
                    this.dl_resposta_5_4.SelectedIndex = this.dl_resposta_5_4.Items.IndexOf(this.dl_resposta_5_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_5_4"].ToString()));
                    this.dl_resposta_6_4.SelectedIndex = this.dl_resposta_6_4.Items.IndexOf(this.dl_resposta_6_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_6_4"].ToString()));
                    this.dl_resposta_7_4.SelectedIndex = this.dl_resposta_7_4.Items.IndexOf(this.dl_resposta_7_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_7_4"].ToString()));
                    this.dl_resposta_8_4.SelectedIndex = this.dl_resposta_8_4.Items.IndexOf(this.dl_resposta_8_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_8_4"].ToString()));
                    this.dl_resposta_9_4.SelectedIndex = this.dl_resposta_9_4.Items.IndexOf(this.dl_resposta_9_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_9_4"].ToString()));
                    this.dl_resposta_10_4.SelectedIndex = this.dl_resposta_10_4.Items.IndexOf(this.dl_resposta_10_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_10_4"].ToString()));
                    //
                    this.dl_resposta_11_4.SelectedIndex = this.dl_resposta_11_4.Items.IndexOf(this.dl_resposta_11_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_11_4"].ToString()));
                    this.dl_resposta_12_4.SelectedIndex = this.dl_resposta_12_4.Items.IndexOf(this.dl_resposta_12_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_12_4"].ToString()));
                    this.dl_resposta_13_4.SelectedIndex = this.dl_resposta_13_4.Items.IndexOf(this.dl_resposta_13_4.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_13_4"].ToString()));
                    //
                    this.dl_resposta_1_5.SelectedIndex = this.dl_resposta_1_5.Items.IndexOf(this.dl_resposta_1_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_1_5"].ToString()));
                    this.dl_resposta_2_5.SelectedIndex = this.dl_resposta_2_5.Items.IndexOf(this.dl_resposta_2_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_2_5"].ToString()));
                    this.dl_resposta_3_5.SelectedIndex = this.dl_resposta_3_5.Items.IndexOf(this.dl_resposta_3_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_3_5"].ToString()));
                    this.dl_resposta_4_5.SelectedIndex = this.dl_resposta_4_5.Items.IndexOf(this.dl_resposta_4_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_4_5"].ToString()));
                    this.dl_resposta_5_5.SelectedIndex = this.dl_resposta_5_5.Items.IndexOf(this.dl_resposta_5_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_5_5"].ToString()));
                    this.dl_resposta_6_5.SelectedIndex = this.dl_resposta_6_5.Items.IndexOf(this.dl_resposta_6_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_6_5"].ToString()));
                    this.dl_resposta_7_5.SelectedIndex = this.dl_resposta_7_5.Items.IndexOf(this.dl_resposta_7_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_7_5"].ToString()));
                    this.dl_resposta_8_5.SelectedIndex = this.dl_resposta_8_5.Items.IndexOf(this.dl_resposta_8_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_8_5"].ToString()));
                    this.dl_resposta_9_5.SelectedIndex = this.dl_resposta_9_5.Items.IndexOf(this.dl_resposta_9_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_9_5"].ToString()));
                    this.dl_resposta_10_5.SelectedIndex = this.dl_resposta_10_5.Items.IndexOf(this.dl_resposta_10_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_10_5"].ToString()));
                    //
                    this.dl_resposta_11_5.SelectedIndex = this.dl_resposta_11_5.Items.IndexOf(this.dl_resposta_11_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_11_5"].ToString()));
                    this.dl_resposta_12_5.SelectedIndex = this.dl_resposta_12_5.Items.IndexOf(this.dl_resposta_12_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_12_5"].ToString()));
                    this.dl_resposta_13_5.SelectedIndex = this.dl_resposta_13_5.Items.IndexOf(this.dl_resposta_13_5.Items.FindByValue(dtdados.Rows[0]["IE_RESPOSTA_13_5"].ToString()));
                    //
                    this.tx_elaborado.Text = dtdados.Rows[0]["DS_ELABORADO"].ToString();
                    this.dt_elaborado.Text = dtdados.Rows[0]["DT_ELABORADO"].ToString();

                    if (dtdados.Rows[0]["DS_SOMA_1"].ToString() != string.Empty)
                    {
                        this.Tx_Soma_1.Text = dtdados.Rows[0]["DS_SOMA_1"].ToString();
                    }
                    else
                    {
                        this.Tx_Soma_1.Text = "0";
                    }

                    if (dtdados.Rows[0]["DS_SOMA_2"].ToString() != string.Empty)
                    {
                        this.Tx_Soma_2.Text = dtdados.Rows[0]["DS_SOMA_2"].ToString();
                    }
                    else
                    {
                        this.Tx_Soma_2.Text = "0";
                    }

                    if (dtdados.Rows[0]["DS_SOMA_3"].ToString() != string.Empty)
                    {
                        this.Tx_Soma_3.Text = dtdados.Rows[0]["DS_SOMA_3"].ToString();
                    }
                    else
                    {
                        this.Tx_Soma_3.Text = "0";
                    }

                    if (dtdados.Rows[0]["DS_SOMA_4"].ToString() != string.Empty)
                    {
                        this.Tx_Soma_4.Text = dtdados.Rows[0]["DS_SOMA_4"].ToString();
                    }
                    else
                    {
                        this.Tx_Soma_4.Text = "0";
                    }

                    if (dtdados.Rows[0]["DS_SOMA_5"].ToString() != string.Empty)
                    {
                        this.Tx_Soma_5.Text = dtdados.Rows[0]["DS_SOMA_5"].ToString();
                    }
                    else
                    {
                        this.Tx_Soma_5.Text = "0";
                    }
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

        private char VerificaConduta(int uid, int usetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select X.ID_NARANJO_NEO,x.ID_NOTIFICACAO_FK" +
                            " from PERI_NOTIFICACAO_NARANJO_NEO X " +
                            " where 1=1  " +
                            " AND x.ID_NOTIFICACAO_FK = " + this.uid +
                            " AND X.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                            " AND X.CD_SETOR_NOTIFICADO = " + this.usetor + "";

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

                string sqlUpdate = "UPDATE PERI_NOTIFICACAO_NARANJO_NEO SET" +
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
                                    /*- Gatilho -*/
                                    "IE_GATILHO_1 	            = " + Convert.ToString(this.Ch_gatilho_1.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_2 	            = " + Convert.ToString(this.Ch_gatilho_2.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_3 	            = " + Convert.ToString(this.Ch_gatilho_3.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_4 	            = " + Convert.ToString(this.Ch_gatilho_4.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_5 	            = " + Convert.ToString(this.Ch_gatilho_5.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_6 	            = " + Convert.ToString(this.Ch_gatilho_6.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_7 	            = " + Convert.ToString(this.Ch_gatilho_7.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_8 	            = " + Convert.ToString(this.Ch_gatilho_8.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_9 	            = " + Convert.ToString(this.Ch_gatilho_9.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_10	            = " + Convert.ToString(this.Ch_gatilho_10.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_11	            = " + Convert.ToString(this.Ch_gatilho_11.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_12	            = " + Convert.ToString(this.Ch_gatilho_12.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_13	            = " + Convert.ToString(this.Ch_gatilho_13.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_14	            = " + Convert.ToString(this.Ch_gatilho_14.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_15	            = " + Convert.ToString(this.Ch_gatilho_15.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_16	            = " + Convert.ToString(this.Ch_gatilho_16.Checked ? "'S'" : "'N'") + ", " +
                                    "IE_GATILHO_17	            = " + Convert.ToString(this.Ch_gatilho_17.Checked ? "'S'" : "'N'") + ", " +
                                    /*- Algorítimo  -*/
                                    " DS_MEDICAMENTO_1	= '" + this.tx_medicamento_1.Text.ToString() + "', " +
                                    " DS_MEDICAMENTO_2	= '" + this.tx_medicamento_2.Text.ToString() + "', " +
                                    " DS_MEDICAMENTO_3	= '" + this.tx_medicamento_3.Text.ToString() + "', " +
                                    " DS_MEDICAMENTO_4	= '" + this.tx_medicamento_4.Text.ToString() + "', " +
                                    " DS_MEDICAMENTO_5	= '" + this.tx_medicamento_5.Text.ToString() + "', " +
                                    " IE_RESPOSTA_1_1   	= DECODE('" + this.dl_resposta_1_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_2_1   	= DECODE('" + this.dl_resposta_2_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_3_1   	= DECODE('" + this.dl_resposta_3_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_4_1   	= DECODE('" + this.dl_resposta_4_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_5_1   	= DECODE('" + this.dl_resposta_5_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_6_1   	= DECODE('" + this.dl_resposta_6_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_7_1   	= DECODE('" + this.dl_resposta_7_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_8_1   	= DECODE('" + this.dl_resposta_8_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_9_1   	= DECODE('" + this.dl_resposta_9_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_10_1  	= DECODE('" + this.dl_resposta_10_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_1.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_11_1  	= DECODE('" + this.dl_resposta_11_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_12_1  	= DECODE('" + this.dl_resposta_12_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_1.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_13_1  	= DECODE('" + this.dl_resposta_13_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_1.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_1_2   	= DECODE('" + this.dl_resposta_1_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_2_2   	= DECODE('" + this.dl_resposta_2_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_3_2   	= DECODE('" + this.dl_resposta_3_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_4_2   	= DECODE('" + this.dl_resposta_4_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_5_2   	= DECODE('" + this.dl_resposta_5_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_6_2   	= DECODE('" + this.dl_resposta_6_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_7_2   	= DECODE('" + this.dl_resposta_7_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_8_2   	= DECODE('" + this.dl_resposta_8_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_9_2   	= DECODE('" + this.dl_resposta_9_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_10_2  	= DECODE('" + this.dl_resposta_10_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_2.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_11_2  	= DECODE('" + this.dl_resposta_11_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_12_2  	= DECODE('" + this.dl_resposta_12_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_2.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_13_2  	= DECODE('" + this.dl_resposta_13_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_2.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_1_3   	= DECODE('" + this.dl_resposta_1_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_2_3   	= DECODE('" + this.dl_resposta_2_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_3_3   	= DECODE('" + this.dl_resposta_3_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_4_3   	= DECODE('" + this.dl_resposta_4_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_5_3   	= DECODE('" + this.dl_resposta_5_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_6_3   	= DECODE('" + this.dl_resposta_6_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_7_3   	= DECODE('" + this.dl_resposta_7_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_8_3   	= DECODE('" + this.dl_resposta_8_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_9_3   	= DECODE('" + this.dl_resposta_9_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_10_3  	= DECODE('" + this.dl_resposta_10_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_3.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_11_3  	= DECODE('" + this.dl_resposta_11_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_12_3  	= DECODE('" + this.dl_resposta_12_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_3.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_13_3  	= DECODE('" + this.dl_resposta_13_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_3.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_1_4   	= DECODE('" + this.dl_resposta_1_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_2_4   	= DECODE('" + this.dl_resposta_2_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_3_4   	= DECODE('" + this.dl_resposta_3_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_4_4   	= DECODE('" + this.dl_resposta_4_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_5_4   	= DECODE('" + this.dl_resposta_5_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_6_4   	= DECODE('" + this.dl_resposta_6_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_7_4   	= DECODE('" + this.dl_resposta_7_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_8_4   	= DECODE('" + this.dl_resposta_8_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_9_4   	= DECODE('" + this.dl_resposta_9_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_10_4  	= DECODE('" + this.dl_resposta_10_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_4.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_11_4  	= DECODE('" + this.dl_resposta_11_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_12_4  	= DECODE('" + this.dl_resposta_12_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_4.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_13_4  	= DECODE('" + this.dl_resposta_13_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_4.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_1_5   	= DECODE('" + this.dl_resposta_1_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_2_5   	= DECODE('" + this.dl_resposta_2_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_3_5   	= DECODE('" + this.dl_resposta_3_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_4_5   	= DECODE('" + this.dl_resposta_4_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_5_5   	= DECODE('" + this.dl_resposta_5_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_6_5   	= DECODE('" + this.dl_resposta_6_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_7_5   	= DECODE('" + this.dl_resposta_7_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_8_5   	= DECODE('" + this.dl_resposta_8_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_9_5   	= DECODE('" + this.dl_resposta_9_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_10_5  	= DECODE('" + this.dl_resposta_10_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_5.SelectedValue.ToString() + "'), " +
                                    //
                                    " IE_RESPOSTA_11_5  	= DECODE('" + this.dl_resposta_11_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_12_5  	= DECODE('" + this.dl_resposta_12_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_5.SelectedValue.ToString() + "'), " +
                                    " IE_RESPOSTA_13_5  	= DECODE('" + this.dl_resposta_13_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_5.SelectedValue.ToString() + "'), " +
                                    //
                                    " DS_SOMA_1			= '" + this.Tx_Soma_1.Text.ToString() + "', " +
                                    " DS_SOMA_2			= '" + this.Tx_Soma_2.Text.ToString() + "', " +
                                    " DS_SOMA_3			= '" + this.Tx_Soma_3.Text.ToString() + "', " +
                                    " DS_SOMA_4			= '" + this.Tx_Soma_4.Text.ToString() + "', " +
                                    " DS_SOMA_5			= '" + this.Tx_Soma_5.Text.ToString() + "', " +
                                    //
                                    " DT_ELABORADO	            = (TO_DATE('" + this.dt_elaborado.Text.ToString() + "', 'DD/MM/YYYY')), " +
                                    " DS_ELABORADO	            = '" + this.tx_elaborado.Text.ToString() + "', " +
                                    " ie_situacao			    = 'A', " +
                                    " DT_ALTERACAO              = SYSDATE, " +
                                    " ID_USU_ALTERACAO	        = " + ((Usuario)Session["Usuario"]).Id + "," +
                                    " CD_SETOR_NOTIFICADO		= " + this.usetor +
                                    " WHERE 1=1 " +
                                    " AND ID_NOTIFICACAO_FK     = " + this.uid +
                                    " AND CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                                    " AND ID_NARANJO_NEO        = " + ReturnPegaIdConduta + "";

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

                string sqlproximo = "SELECT NVL(MAX(ID_NARANJO_NEO),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_NARANJO_NEO";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdCondutaNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_NARANJO_NEO " +
                                    " (ID_NARANJO_NEO " +
                                    " ,ID_NOTIFICACAO_FK " +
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
                                    /*- Gatilho -*/
                                    " ,IE_GATILHO_1  " +
                                    " ,IE_GATILHO_2  " +
                                    " ,IE_GATILHO_3  " +
                                    " ,IE_GATILHO_4  " +
                                    " ,IE_GATILHO_5  " +
                                    " ,IE_GATILHO_6  " +
                                    " ,IE_GATILHO_7  " +
                                    " ,IE_GATILHO_8  " +
                                    " ,IE_GATILHO_9  " +
                                    " ,IE_GATILHO_10  " +
                                    " ,IE_GATILHO_11  " +
                                    " ,IE_GATILHO_12  " +
                                    " ,IE_GATILHO_13  " +
                                    " ,IE_GATILHO_14  " +
                                    " ,IE_GATILHO_15  " +
                                    " ,IE_GATILHO_16  " +
                                    " ,IE_GATILHO_17  " +
                                    /* -- Algorítimo  -- */
                                    " ,DS_MEDICAMENTO_1 " +
                                    " ,DS_MEDICAMENTO_2 " +
                                    " ,DS_MEDICAMENTO_3 " +
                                    " ,DS_MEDICAMENTO_4 " +
                                    " ,DS_MEDICAMENTO_5 " +
                                    " ,IE_RESPOSTA_1_1  " +
                                    " ,IE_RESPOSTA_2_1  " +
                                    " ,IE_RESPOSTA_3_1  " +
                                    " ,IE_RESPOSTA_4_1  " +
                                    " ,IE_RESPOSTA_5_1  " +
                                    " ,IE_RESPOSTA_6_1  " +
                                    " ,IE_RESPOSTA_7_1  " +
                                    " ,IE_RESPOSTA_8_1  " +
                                    " ,IE_RESPOSTA_9_1  " +
                                    " ,IE_RESPOSTA_10_1 " +
                                    //
                                    " ,IE_RESPOSTA_11_1 " +
                                    " ,IE_RESPOSTA_12_1 " +
                                    " ,IE_RESPOSTA_13_1 " +
                                    //
                                    " ,IE_RESPOSTA_1_2  " +
                                    " ,IE_RESPOSTA_2_2  " +
                                    " ,IE_RESPOSTA_3_2  " +
                                    " ,IE_RESPOSTA_4_2  " +
                                    " ,IE_RESPOSTA_5_2  " +
                                    " ,IE_RESPOSTA_6_2  " +
                                    " ,IE_RESPOSTA_7_2  " +
                                    " ,IE_RESPOSTA_8_2  " +
                                    " ,IE_RESPOSTA_9_2  " +
                                    " ,IE_RESPOSTA_10_2 " +
                                    //
                                    " ,IE_RESPOSTA_11_2 " +
                                    " ,IE_RESPOSTA_12_2 " +
                                    " ,IE_RESPOSTA_13_2 " +
                                    //
                                    " ,IE_RESPOSTA_1_3  " +
                                    " ,IE_RESPOSTA_2_3  " +
                                    " ,IE_RESPOSTA_3_3  " +
                                    " ,IE_RESPOSTA_4_3  " +
                                    " ,IE_RESPOSTA_5_3  " +
                                    " ,IE_RESPOSTA_6_3  " +
                                    " ,IE_RESPOSTA_7_3  " +
                                    " ,IE_RESPOSTA_8_3  " +
                                    " ,IE_RESPOSTA_9_3  " +
                                    " ,IE_RESPOSTA_10_3 " +
                                    //
                                    " ,IE_RESPOSTA_11_3 " +
                                    " ,IE_RESPOSTA_12_3 " +
                                    " ,IE_RESPOSTA_13_3 " +
                                    //
                                    " ,IE_RESPOSTA_1_4  " +
                                    " ,IE_RESPOSTA_2_4  " +
                                    " ,IE_RESPOSTA_3_4  " +
                                    " ,IE_RESPOSTA_4_4  " +
                                    " ,IE_RESPOSTA_5_4  " +
                                    " ,IE_RESPOSTA_6_4  " +
                                    " ,IE_RESPOSTA_7_4  " +
                                    " ,IE_RESPOSTA_8_4  " +
                                    " ,IE_RESPOSTA_9_4  " +
                                    " ,IE_RESPOSTA_10_4 " +
                                    //
                                    " ,IE_RESPOSTA_11_4 " +
                                    " ,IE_RESPOSTA_12_4 " +
                                    " ,IE_RESPOSTA_13_4 " +
                                    //
                                    " ,IE_RESPOSTA_1_5  " +
                                    " ,IE_RESPOSTA_2_5  " +
                                    " ,IE_RESPOSTA_3_5  " +
                                    " ,IE_RESPOSTA_4_5  " +
                                    " ,IE_RESPOSTA_5_5  " +
                                    " ,IE_RESPOSTA_6_5  " +
                                    " ,IE_RESPOSTA_7_5  " +
                                    " ,IE_RESPOSTA_8_5  " +
                                    " ,IE_RESPOSTA_9_5  " +
                                    " ,IE_RESPOSTA_10_5 " +
                                    //
                                    " ,IE_RESPOSTA_11_5 " +
                                    " ,IE_RESPOSTA_12_5 " +
                                    " ,IE_RESPOSTA_13_5 " +
                                    //
                                    " ,DS_SOMA_1 " +
                                    " ,DS_SOMA_2 " +
                                    " ,DS_SOMA_3 " +
                                    " ,DS_SOMA_4 " +
                                    " ,DS_SOMA_5 " +
                                    //
                                    " ,DS_ELABORADO " +
                                    " ,DT_ELABORADO " +
                                    //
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
                                    this.usetor + ", " +
                                    " (TO_DATE('" + this.Dt_Recebimento.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "" + Convert.ToString(this.Ch_Analise.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_Analise.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "" + Convert.ToString(this.Ch_distribuidor.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_distribuidor.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "'" + UtilClasse.TrataTexto(this.Tx_distribuidor_nome.Text.ToString()) + "', " +
                                    "" + Convert.ToString(this.Ch_Anvisa.Checked ? "'S'" : "'N'") + ", " +
                                    " (TO_DATE('" + this.Dt_Anvisa.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    "" + Convert.ToString(this.Ch_Recolhimento.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_Rec_Perinatal.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_Rec_Fornecedor.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_Rec_Anvisa.Checked ? "'S'" : "'N'") + ", " +
                                    "'" + this.Tx_Quantidade.Text.ToString() + "', " +
                                    "" + Convert.ToString(this.Ch_Analise_Lab.Checked ? "'S'" : "'N'") + ", " +
                                    "'" + UtilClasse.TrataTexto(this.Tx_Analise_Lab.Text.ToString()) + "', " +
                                    "'" + UtilClasse.TrataTexto(this.Tx_Desfecho.Text.ToString()) + "', " +
                                    /*-- Gatilho --*/
                                    "" + Convert.ToString(this.Ch_gatilho_1.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_2.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_3.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_4.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_5.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_6.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_7.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_8.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_9.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_10.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_11.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_12.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_13.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_14.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_15.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_16.Checked ? "'S'" : "'N'") + ", " +
                                    "" + Convert.ToString(this.Ch_gatilho_17.Checked ? "'S'" : "'N'") + ", " +
                                    "'" + UtilClasse.TrataTexto(this.tx_medicamento_1.Text.ToString()) + "', " +
                                    "'" + UtilClasse.TrataTexto(this.tx_medicamento_2.Text.ToString()) + "', " +
                                    "'" + UtilClasse.TrataTexto(this.tx_medicamento_3.Text.ToString()) + "', " +
                                    "'" + UtilClasse.TrataTexto(this.tx_medicamento_4.Text.ToString()) + "', " +
                                    "'" + UtilClasse.TrataTexto(this.tx_medicamento_5.Text.ToString()) + "', " +
                                    " DECODE('" + this.dl_resposta_1_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_2_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_3_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_4_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_5_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_6_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_7_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_8_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_9_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_10_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_1.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_11_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_12_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_1.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_13_1.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_1.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_1_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_2_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_3_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_4_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_5_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_6_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_7_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_8_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_9_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_10_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_2.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_11_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_12_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_2.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_13_2.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_2.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_1_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_2_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_3_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_4_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_5_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_6_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_7_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_8_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_9_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_10_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_3.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_11_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_12_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_3.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_13_3.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_3.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_1_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_2_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_3_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_4_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_5_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_6_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_7_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_8_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_9_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_10_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_4.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_11_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_12_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_4.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_13_4.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_4.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_1_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_1_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_2_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_2_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_3_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_3_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_4_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_4_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_5_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_5_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_6_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_6_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_7_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_7_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_8_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_8_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_9_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_9_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_10_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_10_5.SelectedValue.ToString() + "'), " +
                                    //
                                    " DECODE('" + this.dl_resposta_11_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_11_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_12_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_12_5.SelectedValue.ToString() + "'), " +
                                    " DECODE('" + this.dl_resposta_13_5.SelectedValue.ToString() + "','0',NULL,'" + this.dl_resposta_13_5.SelectedValue.ToString() + "'), " +
                                    //
                                    "'" + this.Tx_Soma_1.Text.ToString() + "', " +
                                    "'" + this.Tx_Soma_2.Text.ToString() + "', " +
                                    "'" + this.Tx_Soma_3.Text.ToString() + "', " +
                                    "'" + this.Tx_Soma_4.Text.ToString() + "', " +
                                    "'" + this.Tx_Soma_5.Text.ToString() + "', " +
                                    //
                                    "'" + UtilClasse.TrataTexto(this.tx_elaborado.Text.ToString()) + "', " +
                                    " (TO_DATE('" + this.dt_elaborado.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')) , " +
                                    //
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

        private int PegaIdConduta(int uid, int usetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                /*            PERI_NOTIFICACAO_NARANJO_NEO (ID_NARANJO_NEO,ID_NOTIFICACAO_FK)
                 Notificação: PERI_NOTIFICACAO_DESVIOQ       (ID_NOTIFICACAO_FK)
                 */

                string sql = " SELECT  PND.ID_NARANJO_NEO,PND.ID_NOTIFICACAO_FK " +
                            " FROM " +
                            "         PERI_NOTIFICACAO_DESVIOQ        PNE," +
                            "         PERI_NOTIFICACAO_NARANJO_NEO    PND" +
                            " WHERE 1 = 1   " +
                            " AND PND.ID_NOTIFICACAO_FK     = PNE.ID_DESVIOQ" +
                            " AND PND.ID_NOTIFICACAO_FK        = " + this.uid +
                            " AND PND.CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                            " AND PND.CD_SETOR_NOTIFICADO   = " + this.usetor + "";


                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    this.ReturnPegaIdConduta = Convert.ToInt32(dtdados.Rows[0]["ID_NARANJO_NEO"].ToString());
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

        protected void dl_resposta_1_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1,1, Convert.ToInt32(this.dl_resposta_1_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_2_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 2, Convert.ToInt32(this.dl_resposta_2_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_3_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 3, Convert.ToInt32(this.dl_resposta_3_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_4_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 4, Convert.ToInt32(this.dl_resposta_4_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_5_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 5, Convert.ToInt32(this.dl_resposta_5_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_6_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 6, Convert.ToInt32(this.dl_resposta_6_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_7_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 7, Convert.ToInt32(this.dl_resposta_7_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_8_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 8, Convert.ToInt32(this.dl_resposta_8_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_9_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 9, Convert.ToInt32(this.dl_resposta_9_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_10_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
            //SomaTotal(1, 10, Convert.ToInt32(this.dl_resposta_10_1.SelectedValue.ToString()));
        }

        protected void dl_resposta_11_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
        }

        protected void dl_resposta_12_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
        }

        protected void dl_resposta_13_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(1);
        }

        protected void dl_resposta_1_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 1, Convert.ToInt32(this.dl_resposta_1_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_2_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 2, Convert.ToInt32(this.dl_resposta_2_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_3_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 3, Convert.ToInt32(this.dl_resposta_3_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_4_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 4, Convert.ToInt32(this.dl_resposta_4_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_5_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 5, Convert.ToInt32(this.dl_resposta_5_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_6_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 6, Convert.ToInt32(this.dl_resposta_6_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_7_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 7, Convert.ToInt32(this.dl_resposta_7_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_8_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 8, Convert.ToInt32(this.dl_resposta_8_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_9_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 9, Convert.ToInt32(this.dl_resposta_9_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_10_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
            //SomaTotal(2, 10, Convert.ToInt32(this.dl_resposta_10_2.SelectedValue.ToString()));
        }

        protected void dl_resposta_11_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
        }

        protected void dl_resposta_12_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
        }

        protected void dl_resposta_13_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(2);
        }

        protected void dl_resposta_1_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 1, Convert.ToInt32(this.dl_resposta_1_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_2_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 2, Convert.ToInt32(this.dl_resposta_2_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_3_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 3, Convert.ToInt32(this.dl_resposta_3_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_4_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 4, Convert.ToInt32(this.dl_resposta_4_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_5_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 5, Convert.ToInt32(this.dl_resposta_5_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_6_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 6, Convert.ToInt32(this.dl_resposta_6_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_7_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 7, Convert.ToInt32(this.dl_resposta_7_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_8_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 8, Convert.ToInt32(this.dl_resposta_8_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_9_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 9, Convert.ToInt32(this.dl_resposta_9_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_10_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
            //SomaTotal(3, 10, Convert.ToInt32(this.dl_resposta_10_3.SelectedValue.ToString()));
        }

        protected void dl_resposta_11_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
        }

        protected void dl_resposta_12_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
        }

        protected void dl_resposta_13_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(3);
        }

        protected void dl_resposta_1_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 1, Convert.ToInt32(this.dl_resposta_1_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_2_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 2, Convert.ToInt32(this.dl_resposta_2_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_3_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 3, Convert.ToInt32(this.dl_resposta_3_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_4_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 4, Convert.ToInt32(this.dl_resposta_4_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_5_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 5, Convert.ToInt32(this.dl_resposta_5_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_6_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 6, Convert.ToInt32(this.dl_resposta_6_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_7_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 7, Convert.ToInt32(this.dl_resposta_7_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_8_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 8, Convert.ToInt32(this.dl_resposta_8_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_9_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 9, Convert.ToInt32(this.dl_resposta_9_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_10_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
            //SomaTotal(4, 10, Convert.ToInt32(this.dl_resposta_10_4.SelectedValue.ToString()));
        }

        protected void dl_resposta_11_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
        }

        protected void dl_resposta_12_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
        }

        protected void dl_resposta_13_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(4);
        }

        protected void dl_resposta_1_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 1, Convert.ToInt32(this.dl_resposta_1_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_2_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 2, Convert.ToInt32(this.dl_resposta_2_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_3_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 3, Convert.ToInt32(this.dl_resposta_3_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_4_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 4, Convert.ToInt32(this.dl_resposta_4_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_5_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 5, Convert.ToInt32(this.dl_resposta_5_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_6_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 6, Convert.ToInt32(this.dl_resposta_6_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_7_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 7, Convert.ToInt32(this.dl_resposta_7_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_8_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 8, Convert.ToInt32(this.dl_resposta_8_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_9_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 9, Convert.ToInt32(this.dl_resposta_9_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_10_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
            //SomaTotal(5, 10, Convert.ToInt32(this.dl_resposta_10_5.SelectedValue.ToString()));
        }

        protected void dl_resposta_11_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
        }

        protected void dl_resposta_12_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
        }

        protected void dl_resposta_13_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalcula(5);
        }

        private void Soma_1()
        {
        }

        private void AcumulaSoma1(int NrMedicamento_p, int Valor_p)
        {

            if (NrMedicamento_p == 1)
            {
                Total = Convert.ToInt32(Tx_Soma_1.Text.ToString());
                Total = Total + Valor_p;
                Tx_Soma_1.Text = Convert.ToString(Total);
            }
            if (NrMedicamento_p == 2)
            {
                Total = Convert.ToInt32(Tx_Soma_2.Text.ToString());
                Total = Total + Valor_p;
                Tx_Soma_2.Text = Convert.ToString(Total);
            }
            if (NrMedicamento_p == 3)
            {
                Total = Convert.ToInt32(Tx_Soma_3.Text.ToString());
                Total = Total + Valor_p;
                Tx_Soma_3.Text = Convert.ToString(Total);
            }
            if (NrMedicamento_p == 4)
            {
                Total = Convert.ToInt32(Tx_Soma_4.Text.ToString());
                Total = Total + Valor_p;
                Tx_Soma_4.Text = Convert.ToString(Total);
            }
            if (NrMedicamento_p == 5)
            {
                Total = Convert.ToInt32(Tx_Soma_5.Text.ToString());
                Total = Total + Valor_p;
                Tx_Soma_5.Text = Convert.ToString(Total);
            }
        }


        private void Recalcula(int NrMedicamento_p)
        {

            decimal Total = 0;
            decimal Valor;

            if (NrMedicamento_p == 1)
            {
                int Resposta1 = Convert.ToInt32(this.dl_resposta_1_1.SelectedValue.ToString());
                if (Resposta1 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 1, Resposta1);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta2 = Convert.ToInt32(this.dl_resposta_2_1.SelectedValue.ToString());
                if (Resposta2 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 2, Resposta2);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta3 = Convert.ToInt32(this.dl_resposta_3_1.SelectedValue.ToString());
                if (Resposta3 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 3, Resposta3);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta4 = Convert.ToInt32(this.dl_resposta_4_1.SelectedValue.ToString());
                if (Resposta4 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 4, Resposta4);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta5 = Convert.ToInt32(this.dl_resposta_5_1.SelectedValue.ToString());
                if (Resposta5 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 5, Resposta5);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta6 = Convert.ToInt32(this.dl_resposta_6_1.SelectedValue.ToString());
                if (Resposta6 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 6, Resposta6);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta7 = Convert.ToInt32(this.dl_resposta_7_1.SelectedValue.ToString());
                if (Resposta7 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 7, Resposta7);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta8 = Convert.ToInt32(this.dl_resposta_8_1.SelectedValue.ToString());
                if (Resposta8 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 8, Resposta8);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta9 = Convert.ToInt32(this.dl_resposta_9_1.SelectedValue.ToString());
                if (Resposta9 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 9, Resposta9);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta10 = Convert.ToInt32(this.dl_resposta_10_1.SelectedValue.ToString());
                if (Resposta10 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 10, Resposta10);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta11 = Convert.ToInt32(this.dl_resposta_11_1.SelectedValue.ToString());
                if (Resposta11 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 11, Resposta11);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta12 = Convert.ToInt32(this.dl_resposta_12_1.SelectedValue.ToString());
                if (Resposta12 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 12, Resposta12);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta13 = Convert.ToInt32(this.dl_resposta_13_1.SelectedValue.ToString());
                if (Resposta13 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 13, Resposta13);
                    Total = Total + Valor;
                    Valor = 0;
                }

                Tx_Soma_1.Text = Convert.ToString(Total);

            }

            /* -- Medicamento 2 --*/
            if (NrMedicamento_p == 2)
            {
                int Resposta1 = Convert.ToInt32(this.dl_resposta_1_1.SelectedValue.ToString());
                if (Resposta1 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 1, Resposta1);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta2 = Convert.ToInt32(this.dl_resposta_2_2.SelectedValue.ToString());
                if (Resposta2 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 2, Resposta2);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta3 = Convert.ToInt32(this.dl_resposta_3_2.SelectedValue.ToString());
                if (Resposta3 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 3, Resposta3);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta4 = Convert.ToInt32(this.dl_resposta_4_2.SelectedValue.ToString());
                if (Resposta4 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 4, Resposta4);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta5 = Convert.ToInt32(this.dl_resposta_5_2.SelectedValue.ToString());
                if (Resposta5 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 5, Resposta5);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta6 = Convert.ToInt32(this.dl_resposta_6_2.SelectedValue.ToString());
                if (Resposta6 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 6, Resposta6);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta7 = Convert.ToInt32(this.dl_resposta_7_2.SelectedValue.ToString());
                if (Resposta7 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 7, Resposta7);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta8 = Convert.ToInt32(this.dl_resposta_8_2.SelectedValue.ToString());
                if (Resposta8 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 8, Resposta8);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta9 = Convert.ToInt32(this.dl_resposta_9_2.SelectedValue.ToString());
                if (Resposta9 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 9, Resposta9);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta10 = Convert.ToInt32(this.dl_resposta_10_2.SelectedValue.ToString());
                if (Resposta10 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 10, Resposta10);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta11 = Convert.ToInt32(this.dl_resposta_11_2.SelectedValue.ToString());
                if (Resposta11 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 11, Resposta11);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta12 = Convert.ToInt32(this.dl_resposta_12_2.SelectedValue.ToString());
                if (Resposta12 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 12, Resposta12);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta13 = Convert.ToInt32(this.dl_resposta_13_2.SelectedValue.ToString());
                if (Resposta13 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 13, Resposta13);
                    Total = Total + Valor;
                    Valor = 0;
                }


                Tx_Soma_2.Text = Convert.ToString(Total);

            }

            /* -- Medicamento 3 --*/
            if (NrMedicamento_p == 3)
            {
                int Resposta1 = Convert.ToInt32(this.dl_resposta_1_3.SelectedValue.ToString());
                if (Resposta1 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 1, Resposta1);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta2 = Convert.ToInt32(this.dl_resposta_2_3.SelectedValue.ToString());
                if (Resposta2 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 2, Resposta2);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta3 = Convert.ToInt32(this.dl_resposta_3_3.SelectedValue.ToString());
                if (Resposta3 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 3, Resposta3);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta4 = Convert.ToInt32(this.dl_resposta_4_3.SelectedValue.ToString());
                if (Resposta4 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 4, Resposta4);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta5 = Convert.ToInt32(this.dl_resposta_5_3.SelectedValue.ToString());
                if (Resposta5 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 5, Resposta5);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta6 = Convert.ToInt32(this.dl_resposta_6_3.SelectedValue.ToString());
                if (Resposta6 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 6, Resposta6);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta7 = Convert.ToInt32(this.dl_resposta_7_3.SelectedValue.ToString());
                if (Resposta7 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 7, Resposta7);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta8 = Convert.ToInt32(this.dl_resposta_8_3.SelectedValue.ToString());
                if (Resposta8 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 8, Resposta8);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta9 = Convert.ToInt32(this.dl_resposta_9_3.SelectedValue.ToString());
                if (Resposta9 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 9, Resposta9);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta10 = Convert.ToInt32(this.dl_resposta_10_3.SelectedValue.ToString());
                if (Resposta10 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 10, Resposta10);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta11 = Convert.ToInt32(this.dl_resposta_11_3.SelectedValue.ToString());
                if (Resposta11 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 11, Resposta11);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta12 = Convert.ToInt32(this.dl_resposta_12_3.SelectedValue.ToString());
                if (Resposta12 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 12, Resposta12);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta13 = Convert.ToInt32(this.dl_resposta_13_3.SelectedValue.ToString());
                if (Resposta13 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 13, Resposta13);
                    Total = Total + Valor;
                    Valor = 0;
                }

                Tx_Soma_3.Text = Convert.ToString(Total);

            }

            /* -- Medicamento 4 --*/
            if (NrMedicamento_p == 4)
            {
                int Resposta1 = Convert.ToInt32(this.dl_resposta_1_4.SelectedValue.ToString());
                if (Resposta1 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 1, Resposta1);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta2 = Convert.ToInt32(this.dl_resposta_2_4.SelectedValue.ToString());
                if (Resposta2 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 2, Resposta2);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta3 = Convert.ToInt32(this.dl_resposta_3_4.SelectedValue.ToString());
                if (Resposta3 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 3, Resposta3);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta4 = Convert.ToInt32(this.dl_resposta_4_4.SelectedValue.ToString());
                if (Resposta4 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 4, Resposta4);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta5 = Convert.ToInt32(this.dl_resposta_5_4.SelectedValue.ToString());
                if (Resposta5 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 5, Resposta5);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta6 = Convert.ToInt32(this.dl_resposta_6_4.SelectedValue.ToString());
                if (Resposta6 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 6, Resposta6);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta7 = Convert.ToInt32(this.dl_resposta_7_4.SelectedValue.ToString());
                if (Resposta7 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 7, Resposta7);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta8 = Convert.ToInt32(this.dl_resposta_8_4.SelectedValue.ToString());
                if (Resposta8 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 8, Resposta8);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta9 = Convert.ToInt32(this.dl_resposta_9_4.SelectedValue.ToString());
                if (Resposta9 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 9, Resposta9);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta10 = Convert.ToInt32(this.dl_resposta_10_4.SelectedValue.ToString());
                if (Resposta10 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 10, Resposta10);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta11 = Convert.ToInt32(this.dl_resposta_11_4.SelectedValue.ToString());
                if (Resposta11 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 11, Resposta11);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta12 = Convert.ToInt32(this.dl_resposta_12_4.SelectedValue.ToString());
                if (Resposta12 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 12, Resposta12);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta13 = Convert.ToInt32(this.dl_resposta_13_4.SelectedValue.ToString());
                if (Resposta13 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 13, Resposta13);
                    Total = Total + Valor;
                    Valor = 0;
                }

                Tx_Soma_4.Text = Convert.ToString(Total);

            }

            /* -- Medicamento 5 --*/
            if (NrMedicamento_p == 5)
            {
                int Resposta1 = Convert.ToInt32(this.dl_resposta_1_5.SelectedValue.ToString());
                if (Resposta1 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 1, Resposta1);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta2 = Convert.ToInt32(this.dl_resposta_2_5.SelectedValue.ToString());
                if (Resposta2 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 2, Resposta2);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta3 = Convert.ToInt32(this.dl_resposta_3_5.SelectedValue.ToString());
                if (Resposta3 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 3, Resposta3);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta4 = Convert.ToInt32(this.dl_resposta_4_5.SelectedValue.ToString());
                if (Resposta4 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 4, Resposta4);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta5 = Convert.ToInt32(this.dl_resposta_5_5.SelectedValue.ToString());
                if (Resposta5 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 5, Resposta5);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta6 = Convert.ToInt32(this.dl_resposta_6_5.SelectedValue.ToString());
                if (Resposta6 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 6, Resposta6);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta7 = Convert.ToInt32(this.dl_resposta_7_5.SelectedValue.ToString());
                if (Resposta7 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 7, Resposta7);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta8 = Convert.ToInt32(this.dl_resposta_8_5.SelectedValue.ToString());
                if (Resposta8 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 8, Resposta8);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta9 = Convert.ToInt32(this.dl_resposta_9_5.SelectedValue.ToString());
                if (Resposta9 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 9, Resposta9);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta10 = Convert.ToInt32(this.dl_resposta_10_5.SelectedValue.ToString());
                if (Resposta10 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 10, Resposta10);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta11 = Convert.ToInt32(this.dl_resposta_11_5.SelectedValue.ToString());
                if (Resposta11 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 11, Resposta11);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta12 = Convert.ToInt32(this.dl_resposta_12_5.SelectedValue.ToString());
                if (Resposta12 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 12, Resposta12);
                    Total = Total + Valor;
                    Valor = 0;
                }

                int Resposta13 = Convert.ToInt32(this.dl_resposta_13_5.SelectedValue.ToString());
                if (Resposta13 != 0)
                {
                    Valor = ObterValor(NrMedicamento_p, 13, Resposta13);
                    Total = Total + Valor;
                    Valor = 0;
                }

                Tx_Soma_5.Text = Convert.ToString(Total);
            }
        }

        private int ObterValor(int NrMedicamento, int NrQuestao, int NrResposta)
        {

            if (NrQuestao == 1)
            {
                if (NrResposta == 1) //Sim
                {
                    Valor = 6;
                }
                if (NrResposta == 2) //Não
                {
                    Valor = -7;
                }
                if (NrResposta == 3) // Desconhecido
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 2)
            {
                if (NrResposta == 1)
                {
                    Valor = 0;
                }
                if (NrResposta == 2)
                {
                    Valor = -6;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 3)
            {
                if (NrResposta == 1)
                {
                    Valor = 4;
                }
                if (NrResposta == 2)
                {
                    Valor = -4;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 4)
            {
                if (NrResposta == 1)
                {
                    Valor = -3;
                }
                if (NrResposta == 2)
                {
                    Valor = 7;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 5)
            {
                if (NrResposta == 1)
                {
                    Valor = -3;
                }
                if (NrResposta == 2)
                {
                    Valor = 2;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 6)
            {
                if (NrResposta == 1)
                {
                    Valor = -3;
                }
                if (NrResposta == 2)
                {
                    Valor = 3;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 7)
            {
                if (NrResposta == 1)
                {
                    Valor = 4;
                }
                if (NrResposta == 2)
                {
                    Valor = -1;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 8)
            {
                if (NrResposta == 1)
                {
                    Valor = 4;
                }
                if (NrResposta == 2)
                {
                    Valor = -2;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 9)
            {
                if (NrResposta == 1)
                {
                    Valor = 3;
                }
                if (NrResposta == 2)
                {
                    Valor = -1;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 10)
            {
                if (NrResposta == 1)
                {
                    Valor = -2;
                }
                if (NrResposta == 2)
                {
                    Valor = 1;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 11)
            {
                if (NrResposta == 1)
                {
                    Valor = 9;
                }
                if (NrResposta == 2)
                {
                    Valor = -1;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 12)
            {
                if (NrResposta == 1)
                {
                    Valor = 4;
                }
                if (NrResposta == 2)
                {
                    Valor = -2;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }

            if (NrQuestao == 13)
            {
                if (NrResposta == 1)
                {
                    Valor = 4;
                }
                if (NrResposta == 2)
                {
                    Valor = -4;
                }
                if (NrResposta == 3)
                {
                    Valor = 0;
                }
            }
            return Valor;
        }

        protected void Ch_Analise_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Ch_Analise.Checked == false)
            {
                this.Dt_Analise.Enabled = false;
                this.Dt_Analise.Text = string.Empty;
            }
            else
            {
                this.Dt_Analise.Enabled = true;
                this.Dt_Analise.Enabled = true;
            }
        }

        protected void Ch_distribuidor_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Ch_distribuidor.Checked == false)
            {
                this.Dt_distribuidor.Enabled = false;
                this.Dt_distribuidor.Text = string.Empty;
            }
            else
            {
                this.Dt_distribuidor.Enabled = true;
                this.Dt_distribuidor.Enabled = true;
            }
        }

        protected void Ch_Anvisa_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Ch_Anvisa.Checked == false)
            {
                this.Dt_Anvisa.Enabled = false;
                this.Dt_Anvisa.Text = string.Empty;
            }
            else
            {
                this.Dt_Anvisa.Enabled = true;
                this.Dt_Anvisa.Enabled = true;
            }

        }
    }
}