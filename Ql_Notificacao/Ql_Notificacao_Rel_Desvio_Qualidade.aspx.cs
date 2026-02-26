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
    public partial class Ql_Notificacao_Rel_Desvio_Qualidade : System.Web.UI.Page
    {
        private int uid;
        private int usetor;
        string FocusCampo = "";
        private string cd_estabelecimento_p;

        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo como parametro do Grid */
            this.uid = Convert.ToInt32(Request.QueryString["id"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);            

            if (!this.IsPostBack)
            {

                this.Literal_Titulo.Text = "Notificação Desvio de Qualidade e Reação Adversa";
                this.Literal1.Text = "(Equipamentos, Materiais, Medicamentos e Produtos) ";
                //this.LiteralMenu.Text = "Bem vindo!";
                //this.LiteralData.Text = DateTime.Today.ToShortDateString();
                this.Literal_Paciente.Text = "Caso o evento tenha envolvido um paciente, informar:";
                this.Literal_Mat.Text = "Material / produto/Saneante/Cosmético";
                this.Literal_Equip.Text = "Equipamento Médico";
                this.Literal_Med.Text = "Medicamento";
                this.Literal_Desc.Text = "Descrição detalhada:";

                this.CarregaComboSetor();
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
                                "(select obter_nome_paciente(PND.nr_atendimento)  " +
                                "        from atendimento_paciente " +
                                "        where nr_atendimento = PND.nr_atendimento)   DS_NOME " +
                                " FROM PERI_NOTIFICACAO_DESVIOQ PND " +
                                " WHERE 1=1 " +
                                " AND ie_situacao			    = 'A' " +
                                " AND CD_SETOR_NOTIFICADO   =  " + this.usetor +
                                " AND CD_ESTABELECIMENTO    = '" + cd_estabelecimento_p + "' " +
                                " AND ID_DESVIOQ            = " + this.uid;

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_DESVIOQ"].ToString();

                    //this.nr_notificacao.Text = dtdados.Rows[0]["ID_DESVIOQ"].ToString();
                    //this.nr_notificacao.Attributes["style"] = "color:red; font-weight:bold;";
                    this.nr_desvioq.Text = dtdados.Rows[0]["NR_DESVIOQ"].ToString();
                    this.nr_desvioq.Attributes["style"] = "color:red; font-weight:bold;";
                   
                    /*-- FARMACO --*/

                    if (dtdados.Rows[0]["CD_ESTABELECIMENTO"].ToString() != "")
                    {
                        this.Rd_Local.Items.FindByValue(dtdados.Rows[0]["CD_ESTABELECIMENTO"].ToString()).Selected = true;
                    }

                    this.dl_setor.SelectedIndex = this.dl_setor.Items.IndexOf(this.dl_setor.Items.FindByValue(dtdados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString()));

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

                    this.cd_atendimento.Text            = dtdados.Rows[0]["NR_ATENDIMENTO"].ToString();
                    this.Tx_paciente.Text               = dtdados.Rows[0]["DS_NOME"].ToString();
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

                    this.Tx_Medicamento_Nome.Text = dtdados.Rows[0]["DS_MEDICAMENTO_NOME"].ToString();
                    this.Tx_Medicamento_Dose.Text = dtdados.Rows[0]["DS_MEDICAMENTO_DOSE"].ToString();
                    this.Tx_Medicamento_Via.Text = dtdados.Rows[0]["DS_MEDICAMENTO_VIA"].ToString();
                    this.Tx_Medicamento_Fabricante.Text = dtdados.Rows[0]["DS_MEDICAMENTO_FABRICANTE"].ToString();
                    this.Tx_Medicamento_Lote.Text = dtdados.Rows[0]["DS_MEDICAMENTO_LOTE"].ToString();
                    this.Dt_Medicamento_Validade.Text = dtdados.Rows[0]["DT_MEDICAMENTO_VALIDADE"].ToString();
                    this.Tx_Medicamento_prescricao.Text = dtdados.Rows[0]["DS_MEDICAMENTO_PRESCRICAO"].ToString();
                    this.Tx_Descricao.Text = dtdados.Rows[0]["DS_DESCRICAO"].ToString();                    
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }



        protected void bt_enviar_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidaForm())
                {
                    this.IncluirDesvioQualidade();
                    //UtilClasse.Mensagem(this, "Dados arquivados com sucesso!", null);
                    LimparTODOSTextBox(this);
                    Response.Redirect("Ql_Notificacao_Desvio_Qualidade.aspx");
                }
                else
                {
                    if (FocusCampo == "DataFocus")
                    {
                        this.Rd_Local.Focus();
                    }
                    if (FocusCampo == "SetorFocus")
                    {
                        this.dl_setor.Focus();
                    }
                    if (FocusCampo == "DataFocus")
                    {
                        this.Dt_Desvio.Focus();
                    }
                    if (FocusCampo == "NomeFocus")
                    {
                        this.Tx_nome.Focus();
                    }
                }
            }
            catch
            {
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("http://intranet.laranjeiras.com.br/nova/qualidade/qualidade_menu.asp");
        }

        private void IncluirDesvioQualidade()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {

                conn.Open();
                Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_DESVIOQ),0)+1 ID_DESVIOQ FROM PERI_NOTIFICACAO_DESVIOQ";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_DESVIOQ"]);

                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_DESVIOQ(ID_DESVIOQ,CD_ESTABELECIMENTO,CD_SETOR_NOTIFICADO " +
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
                                " ,NR_ATENDIMENTO " +
                                " ,IE_SITUACAO " +
                                " ,DT_INCLUSAO " +
                                " ) " +
                                " VALUES("
                                + IdNotificacaoNew + ", " +
                                "'" + this.Rd_Local.SelectedValue.ToString() + "', " +
                                " DECODE('" + this.dl_setor.SelectedValue.ToString() + "','-1',NULL,'" + this.dl_setor.SelectedValue.ToString() + "'), " +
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
                                "'" + this.cd_atendimento.Text.ToString() + "', " +
                                "'A'," +
                                "SYSDATE" +
                                ")";

                OleDbCommand comm_sqltab02 = new OleDbCommand(sqltab02, conn);
                comm_sqltab02.ExecuteNonQuery();
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao inserir os Dados!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        private void LimparTODOSTextBox(Control controle)
        {
            foreach (Control ctrle in controle.Controls)
            {
                if (ctrle is TextBox)
                {
                    ((TextBox)(ctrle)).Text = string.Empty;
                }
                else if (ctrle.Controls.Count > 0)
                {
                    LimparTODOSTextBox(ctrle);
                }
                if (ctrle is CheckBox)
                {
                    ((CheckBox)(ctrle)).Checked = false;
                }
                if (ctrle is DropDownList)
                {
                    ((DropDownList)(ctrle)).SelectedIndex = 0;
                }
                if (ctrle is RadioButtonList)
                {
                    ((RadioButtonList)(ctrle)).SelectedIndex = -1;
                }
            }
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

            if (this.Rd_Local.SelectedValue.ToString() == string.Empty)
            {
                Mensagem += "O Estabelecimento é obrigatório!; ";
                FocusCampo = "EstabelecimentoFocus";
            }
            else if (this.dl_setor.SelectedValue.ToString() == "-1")
            {
                Mensagem += "O Setor é obrigatório!; ";
                FocusCampo = "SetorFocus";
            }
            else if (this.Dt_Desvio.Text.ToString() == string.Empty)
            {
                Mensagem += "Data é obrigatória!; ";
                FocusCampo = "DataFocus";
            }
            else if (this.Tx_nome.Text.ToString() == string.Empty)
            {
                Mensagem += "Nome do Notificante é obrigatório!; ";
                FocusCampo = "NomeFocus";
            }








            return Mensagem;
        }

        protected void dl_setor_SelectedIndexChanged(object sender, EventArgs e)
        {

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
                dr[0] = -1;
                //dr[1] = "Todas os Setores";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);
                this.dl_setor.DataSource = dtdados;
                this.dl_setor.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_setor.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_setor.DataBind();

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

        protected void cd_atendimento_TextChanged(object sender, EventArgs e)
        {
            CarregaDadosPaciente();
        }

        private void CarregaDadosPaciente()
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                string sql = "select  ap.cd_pessoa_fisica" +
                             ",substr(obter_nome_pessoa_fisica(ap.cd_pessoa_fisica, ''), 1, 280) PACIENTE " +
                             ",SUBSTR(OBTER_NOME_SETOR(Ap.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR " +
                             "from atendimento_paciente_v ap " +
                             "where ap.NR_ATENDIMENTO = " + this.cd_atendimento.Text.Trim();


                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {

                    if (dtdados.Rows[0]["PACIENTE"].ToString() != "")
                    {
                        this.Tx_paciente.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    }

                    //if (dtdados.Rows[0]["DS_SETOR"].ToString() != "")
                    //{
                    //    this.tx_locint.Text = dtdados.Rows[0]["DS_SETOR"].ToString();
                    //}
                    this.Tx_nome.Focus();
                }
                else
                {
                    UtilClasse.Mensagem(this, "Sem dados para esse Atendimento!", null);
                    this.Tx_paciente.Text = String.Empty;
                    //this.tx_locint.Text = String.Empty;
                    this.cd_atendimento.Text = String.Empty;
                    this.cd_atendimento.Focus();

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




    }
}