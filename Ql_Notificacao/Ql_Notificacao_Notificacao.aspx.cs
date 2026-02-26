using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Notificacao : System.Web.UI.Page
    {       
        Int32 IdNotificacao;
        string FocusCampo = "";
        string ValorResposta = "";
        string dataPermitidaMensagem = "";

        protected void Page_Load(object sender, EventArgs e)
        {            
                if (!this.IsPostBack)
                {
                    this.CarregaEstabelecimento();
                    this.CarregaComboSetor();
                    this.dt_evento.Text = DateTime.Today.ToShortDateString();                    
                }
            
            this.Literal_Titulo.Text = "Formulário para Notificação de Incidentes / Eventos";
            this.LiteralMenu.Text = "Bem vindo! &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp";
            this.LiteralData.Text = DateTime.Today.ToShortDateString();
            this.ch_Qst1.Focus();
            
        }

        protected void ch_Qst9_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst9.Checked == false)
            {
                if (ch_Qst10.Checked == true || ch_Qst11.Checked == true)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta ser aceita, favor clicar em cirurgia!", null);
                    this.ch_Qst9.Focus();
                }
            }
        }

        protected void ch_Qst10_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst10.Checked == true)
            {
                if (ch_Qst9.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em cirurgia!", null);
                    this.ch_Qst9.Focus();
                }
            }
        }

        protected void ch_Qst11_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst11.Checked == true) { 
                if (ch_Qst9.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em cirurgia!", null);
                    this.ch_Qst9.Focus();
                }
            }

        }

        protected void ch_Qst12_CheckedChanged(object sender, EventArgs e)
        {            

            // Habilita CampoTexto Especificar
            if (ch_Qst12.Checked == true)
            {
                tx_Qst12.Visible = true;
            }
            else {
                tx_Qst12.Visible = false;
                tx_Qst12.Text = "";
            }

        }

        protected void ch_Qst14_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst14.Checked == false)
            {
                if (ch_Qst15.Checked == true || ch_Qst16.Checked == true || ch_Qst17.Checked == true
                    || ch_Qst18.Checked == true || ch_Qst19.Checked == true)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta ser aceita, favor clicar em Erro de medicação!", null);
                    this.ch_Qst14.Focus();
                }
            }
        }

        protected void ch_Qst15_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst15.Checked == true)
            {
                if (ch_Qst14.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Erro de medicação!", null);
                    this.ch_Qst14.Focus();
                }
            }
        }

        protected void ch_Qst16_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst16.Checked == true)
            {
                if (ch_Qst14.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Erro de medicação!", null);
                    this.ch_Qst14.Focus();
                }
            }
        }

        protected void ch_Qst17_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst17.Checked == true)
            {
                if (ch_Qst14.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Erro de medicação!", null);
                    this.ch_Qst14.Focus();
                }
            }
        }

        protected void ch_Qst18_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst18.Checked == true)
            {
                if (ch_Qst14.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Erro de medicação!", null);
                    this.ch_Qst14.Focus();
                }
            }
        }

        protected void ch_Qst19_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst19.Checked == true)
            {
                if (ch_Qst14.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Erro de medicação!", null);
                    this.ch_Qst14.Focus();
                }
            }
        }

        protected void ch_Qst22_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst22.Checked == false)
            {
                if (ch_Qst23.Checked == true || ch_Qst24.Checked == true)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta ser aceita, favor clicar em queda!", null);
                    this.ch_Qst22.Focus();
                }
            }
        }

        protected void ch_Qst23_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst23.Checked == true)
            {
                if (ch_Qst22.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Queda!", null);
                    this.ch_Qst22.Focus();
                }
            }
        }

        protected void ch_Qst24_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst24.Checked == true)
            {
                if (ch_Qst22.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Queda!", null);
                    this.ch_Qst22.Focus();
                }
            }
        }

        protected void ch_Qst33_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst33.Checked == false)
            {
                if (ch_Qst34.Checked == true || ch_Qst35.Checked == true)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta ser aceita, favor clicar em suporte à vida!", null);
                    this.ch_Qst9.Focus();
                }
            }
        }

        protected void ch_Qst34_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst34.Checked == true)
            {
                if (ch_Qst33.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Equipamento de suporte à vida!", null);
                    this.ch_Qst33.Focus();
                }
            }
        }

        protected void ch_Qst35_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst35.Checked == true)
            {
                if (ch_Qst33.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Equipamento de suporte à vida!", null);
                    this.ch_Qst33.Focus();
                }
            }
        }
        
        protected void ch_Qst41_CheckedChanged(object sender, EventArgs e)
        {
            // Habilita CampoTexto Especificar
            if (ch_Qst41.Checked == true){

                tx_Qst41.Visible = true;
            }
            else {
                tx_Qst41.Visible = false;
                tx_Qst41.Text = "";
            }
        }

        protected void ch_Qst42_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst42.Checked == false)
            {
                if (ch_Qst43.Checked == true || ch_Qst44.Checked == true || ch_Qst45.Checked == true)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta ser aceita, favor clicar em Parto sem assistência!", null);
                    this.ch_Qst42.Focus();
                }
            }
        }

        protected void ch_Qst43_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst43.Checked == true)
            {
                if (ch_Qst42.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Parto sem assistência!", null);
                    this.ch_Qst42.Focus();
                }
            }
        }

        protected void ch_Qst44_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst44.Checked == true)
            {
                if (ch_Qst42.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Parto sem assistência!", null);
                    this.ch_Qst42.Focus();
                }
            }
        }

        protected void ch_Qst45_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_Qst45.Checked == true)
            {
                if (ch_Qst42.Checked == false)
                {
                    UtilClasse.Mensagem(this, "Para essa reposta, favor clicar em Parto sem assistência!", null);
                    this.ch_Qst42.Focus();
                }
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("http://intranet.laranjeiras.com.br/nova/qualidade/qualidade_menu.asp");            
        }

        private void CarregaEstabelecimento()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
                
                string sql = "SELECT estab.cd_estabelecimento as cd_estabelecimento, " +
                             " SUBSTR(OBTER_NOME_FANTASIA_ESTAB(estab.cd_estabelecimento),1,255) ds_estabelecimento " +
                             " FROM   estabelecimento estab " +
                             " where estab.cd_estabelecimento in (12,11) " +
                             " order by SUBSTR(OBTER_NOME_FANTASIA_ESTAB(estab.cd_estabelecimento),1,255)"; 


                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                /* Criar nova linha com a estrutura da tabela (2 colunas) */
                DataRow dr = dtdados.NewRow();
                dr[0] = -1;
                dr[1] = "-- Selecione Estabelecimento --";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);

                this.dl_estabelecimento.DataSource = dtdados;
                this.dl_estabelecimento.DataTextField = "ds_estabelecimento";
                this.dl_estabelecimento.DataValueField = "cd_estabelecimento";
                this.dl_estabelecimento.DataBind();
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
        
        private void CarregaComboSetor()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
                //string sql0 = "SELECT DISTINCT CD_SETOR_ATENDIMENTO CD_SETOR_ATENDIMENTO, DS_SETOR_ATENDIMENTO DS_SETOR_ATENDIMENTO " +
                //             " FROM   SETOR_ATENDIMENTO " +
                //             " WHERE  ie_situacao = 'A' " +
                //             " AND CD_ESTABELECIMENTO = " + IdEstabelecimento +
                //             "ORDER BY DS_SETOR_ATENDIMENTO";

                //string sql1 = "select *  " +
                //                "from ( " +
                //                "  SELECT DISTINCT CD_SETOR_ATENDIMENTO CD_SETOR_ATENDIMENTO " +
                //                "      , DS_SETOR_ATENDIMENTO DS_SETOR_ATENDIMENTO " +
                //                "      , CD_ESTABELECIMENTO " +
                //                "      , DECODE (cd_ESTABELECIMENTO, 13, 11, 11, 11, 12, 12, null) ie_test " +
                //                "  FROM   SETOR_ATENDIMENTO " +
                //                "  WHERE  IE_SITUACAO = 'A' " +
                //                "  AND ( (11 = " + IdEstabelecimento + " AND (CD_ESTABELECIMENTO IN (11,13))) " +
                //                "         OR (12 = " + IdEstabelecimento + " AND (CD_ESTABELECIMENTO = 12))) " +
                //                "     ) where cd_estabelecimento = ie_test  " +
                //                " ORDER BY DS_SETOR_ATENDIMENTO";


                //string sql2 = "SELECT DISTINCT   " +
                //               " CD_SETOR_ATENDIMENTO CD_SETOR_ATENDIMENTO   " +
                //               " ,DS_SETOR_ATENDIMENTO SETOR  " +
                //               " ,CD_ESTABELECIMENTO   " +
                //               " ,DECODE (cd_ESTABELECIMENTO, 13, 13, 11, 11, 12, 12, null) ie_test   " +
                //               " ,decode(cd_estabelecimento, 11, DS_SETOR_ATENDIMENTO || ' - LAR', 12, DS_SETOR_ATENDIMENTO || ' - BAR',   " +
                //               "                             13, DS_SETOR_ATENDIMENTO || ' - NAP',NULL,NULL) DS_SETOR_ATENDIMENTO  " +
                //               " FROM   SETOR_ATENDIMENTO   " +
                //               " WHERE  IE_SITUACAO = 'A'  " +
                //               " AND    (CD_ESTABELECIMENTO IN (11,12,13))" +
                //               " ORDER BY DS_SETOR_ATENDIMENTO";


                //string sql = "SELECT CD_SETOR_ATENDIMENTO, DS_SETOR_ATENDIMENTO AS SETOR, SA.CD_ESTABELECIMENTO , " +
                //                " CASE 	  " +
                //                " WHEN  " +
                //                " CD_SETOR_ATENDIMENTO = 49 " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Laranj') ||  '(Laranjeiras) I' " +
                //                " WHEN  " +
                //                " CD_SETOR_ATENDIMENTO = 682 " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Laranj') ||  '(Laranjeiras) II' " +
                //                " WHEN  " +
                //                " CD_SETOR_ATENDIMENTO = 683 " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Laranj') ||  '(Laranjeiras) III' " +
                //                " WHEN  " +
                //                " UPPER(DS_SETOR_ATENDIMENTO) LIKE '%LARANJ%' AND CD_ESTABELECIMENTO = 11  " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Lara') || '(Laranjeiras)' " +
                //                " WHEN  " +
                //                " UPPER(DS_SETOR_ATENDIMENTO) LIKE '%BARRA%' AND CD_ESTABELECIMENTO = 12  " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Barra') || '(Barra)' " +
                //                " WHEN  " +
                //                " UPPER(DS_SETOR_ATENDIMENTO) NOT LIKE '%BARRA%' " +
                //                " AND UPPER(DS_SETOR_ATENDIMENTO) NOT LIKE '%LARANJ%'  " +
                //                " AND CD_ESTABELECIMENTO = 11  " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Laranj') || '(Laranjeiras)' " +
                //                " WHEN  " +
                //                " UPPER(DS_SETOR_ATENDIMENTO) NOT LIKE '%BARRA%' " +
                //                " AND UPPER(DS_SETOR_ATENDIMENTO) NOT LIKE '%LARANJ%'  " +
                //                " AND CD_ESTABELECIMENTO = 12  " +
                //                " THEN PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'Barra') || '(Barra)' " +
                //                " WHEN  " +
                //                " UPPER(DS_SETOR_ATENDIMENTO) NOT LIKE '%BARRA%' " +
                //                " AND UPPER(DS_SETOR_ATENDIMENTO) NOT LIKE '%LARANJ%' " + 
                //                " AND CD_ESTABELECIMENTO = 13  " +
                //                " THEN replace(PERI_QUEBRAR_STRING_CHAR_F(ds_setor_atendimento, 1, 'NAP'),'(') || '(NAP)' " +
                //                " ELSE '0' " +
                //                " END DS_SETOR_ATENDIMENTO " +
                //                " FROM SETOR_ATENDIMENTO SA " +
                //                " WHERE CD_ESTABELECIMENTO IN (11,12,13) AND IE_SITUACAO = 'A' " +
                //                " ORDER BY DS_SETOR_ATENDIMENTO";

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

                this.dl_notificado_multiple.DataSource = dtdados;
                this.dl_notificado_multiple.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_notificado_multiple.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_notificado_multiple.DataBind();

                //this.dl_notificado.DataSource = dtdados;
                //this.dl_notificado.DataTextField = "DS_SETOR_ATENDIMENTO";
                //this.dl_notificado.DataValueField = "CD_SETOR_ATENDIMENTO";
                //this.dl_notificado.DataBind();

                this.dl_notificante.DataSource = dtdados;
                this.dl_notificante.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_notificante.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_notificante.DataBind();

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

        protected void dl_notificado_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void dl_notificante_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void dl_estabelecimento_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (!String.IsNullOrEmpty(dl_estabelecimento.SelectedValue))
            {
                //CarregaComboSetor(int.Parse(dl_estabelecimento.SelectedValue));
            }

        }

        protected void dt_evento_TextChanged(object sender, EventArgs e)
        {
            /* -- verificar data até 30 dias */
            DateTime dataDigitada = DateTime.Parse(this.dt_evento.Text.ToString());
            DateTime dataPermitida = DateTime.Now.AddDays(-30);

            if (dataDigitada < dataPermitida)
            {
                string Mensagem = "Notificação com mais de 30 dias, só para sua informação! ";
                UtilClasse.Mensagem(this, "" + Mensagem  + "", string.Empty);
            }
        }

        protected void bt_enviar_Click(object sender, EventArgs e) {
            
            try {                                   

                if (this.ValidaForm())
                {
                    if (!Constant.IS_DEBUG)
                    {
                        this.IncluirNotificacao();
                    }

                    //this.EnviaEmailParaSetor();
                    LimparTODOSTextBox(this);
                   
                    Response.Redirect("Ql_Notificacao_Notificacao.aspx");                    
                }
                else {
                    if (FocusCampo == "DataFocus")
                    {
                        this.dt_evento.Focus();
                    }
                    if (FocusCampo == "NomeFocus")
                    {
                        this.tx_nome.Focus();
                    }
                    if (FocusCampo == "EMailFocus")
                    {
                        this.tx_email.Focus();
                    }
                    if (FocusCampo == "EstabelecimentoFocus")
                    {
                        this.dl_estabelecimento.Focus();
                    }
                    if (FocusCampo == "NotificanteFocus")
                    {
                        this.dl_notificante.Focus();
                    }
                    if (FocusCampo == "NotificadoFocus")
                    {
                        this.dl_notificado_multiple.Focus();
                    }
                    
                }
            }
            catch { }
            finally {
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
            else{
                UtilClasse.Mensagem(this, "Obrigado por completar o Formulário.", string.Empty);
                ResultadoValida = true;

            }
            return ResultadoValida;
        }

        protected string ValidaRespostas() {

            string Mensagem = "";
            
            if (this.dt_evento.Text.ToString() == string.Empty)
            {   /* Passado para JavaScript */
                //Mensagem += "Data é obrigatória!; ";
                //FocusCampo = "DataFocus";
            }
            else if (this.dl_estabelecimento.SelectedValue.ToString() == "-1")
            {   /* Passado para JavaScript */
                //Mensagem += "Estabelecimento é obrigatório!; ";
                //FocusCampo = "EstabelecimentoFocus";
            }
            else if (this.dl_notificante.SelectedValue.ToString() == "-1")
            {   /* Passado para JavaScript */
                //Mensagem += "Setor que nofiticou o evento é obrigatório!; ";
                //FocusCampo = "NotificanteFocus";
            }
            else if (this.dl_notificado_multiple.SelectedValue.ToString() == string.Empty)
            {   /* Passado para JavaScript */
                //Mensagem += "Setor notificado é obrigatório!; ";
                //FocusCampo = "NotificadoFocus";
            }
            else if (this.tx_nome.Text.ToString() == string.Empty)
            {
                //Mensagem += "Nome do Notificante é obrigatório!; ";
                //FocusCampo = "NomeFocus";
            }
            else if (this.tx_email.Text.ToString() == string.Empty)
            {
                //Mensagem += "E-mail é obrigatório!; ";
                //FocusCampo = "EMailFocus";
            }
            
            return Mensagem;
        }

        //protected void bt_enviar_Click(object sender, EventArgs e)
        //{

        //    //UtilClasse.Mensagem(this, "Notificação com mais de 30 dias, só para sua informação", string.Empty);

        //    /* -- verificar data até 30 dias */
        //    string dateInString = this.dt_evento.Text.ToString();

        //    DateTime startDate = DateTime.Parse(dateInString);
        //    DateTime expiryDate = startDate.AddDays(-30);

        //    if (DateTime.Now > expiryDate)
        //    {
        //        this.Label11.Visible = true;
        //        UtilClasse.Mensagem(this, "Notificação com mais de 30 dias, só para sua informação", string.Empty);

        //    }



        //    //if (DateTime.Now > expiryDate)
        //    //{
        //    //   //var myStringVariable = "Notificação com mais de 30 dias, só para sua informação";
        //    //   //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + myStringVariable + "');", true);
               
        //    //    //UtilClasse.Mensagem(this, "Notificação com mais de 30 dias, só para sua informação", string.Empty);
        //    //    //UtilClasse.Mensagem(this, "Não é possível mesclar essas opções ao mesmo tempo!", string.Empty);

        //    //   //MessageBox.Show(myStringVariable);
        //    //   //ScriptManager.RegisterClientScriptBlock(Page, typeof(Page), "ClientScript", "alert('Notificação com mais de 30 dias, só para sua informação')", true);
        //    //    //this.Label11.Visible = true;


        //    //}


        //    /* ------ */

        //    //this.IncluirNotificacao();
        //    //LimparTODOSTextBox(this);            
        //   ////this.RessetarCampos(this);            
        //   ////ResetAllControls(this);
        //    Response.Redirect("Ql_Notificacao_Notificacao.aspx");

        //}

        private void LimparTODOSTextBox(Control controle )
        {
            foreach (Control ctrle in controle.Controls) 
            {
                if (ctrle is TextBox)
                {
                    ((TextBox)(ctrle)).Text = string.Empty;
                }else if(ctrle.Controls.Count>0)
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
            }
        }

        private void IncluirNotificacao()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
                /* -- Numeração por Notificação -- */
                Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_NOTIFICACAO),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO";
                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);
      
                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                /* -- Numeração separada por Notificação/Estabelecimento -- */
                Int32 IdNotificacaoEstab;

                var NotificacaoEstab = this.dl_estabelecimento.SelectedValue.ToString();

                string sqlproximo1 = " SELECT NVL(MAX(NR_NOTIFICACAO),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO " +
                                     " WHERE CD_ESTABELECIMENTO = " + NotificacaoEstab +
                                     " AND IE_SITUACAO = 'A' ";

                OleDbCommand comm_proximo1 = new OleDbCommand(sqlproximo1, conn);
                OleDbDataAdapter msda2 = new OleDbDataAdapter(comm_proximo1);
                DataTable dtdados2 = new DataTable();
                msda2.Fill(dtdados2);

                IdNotificacaoEstab = Convert.ToInt32(dtdados2.Rows[0]["ID_PROXIMO"]);

                /* -- Pegar Setores Notificantes Clicados --*/
                string ListaNotificado      = null;
                string ListaNotificadoDesc  = null;

                for (int i = dl_notificado_multiple.Items.Count - 1; i >= 0; i--)
                {
                    if (dl_notificado_multiple.Items[i].Selected == true)
                    {
                        ListaNotificado += "," + dl_notificado_multiple.Items[i].Value.ToString();
                        ListaNotificadoDesc += "," + dl_notificado_multiple.Items[i].Text.ToString();
                    }
                }
                ListaNotificado     = ListaNotificado.Substring(1, ListaNotificado.Length - 1);
                ListaNotificadoDesc = ListaNotificadoDesc.Substring(1, ListaNotificadoDesc.Length - 1);
                string[] setores        = ListaNotificado.Split(new Char[] { ',' });
                string[] setoresDesc    = ListaNotificadoDesc.Split(new Char[] { ',' });

                string setor_1 = null;
                string setor_2 = null;
                string setor_3 = null;

                var exists_1 = setores.ElementAtOrDefault(0) != null;
                var exists_2 = setores.ElementAtOrDefault(1) != null;
                var exists_3 = setores.ElementAtOrDefault(2) != null;

                if (exists_1 ==true)
                {
                    setor_1 = setores[0];
                }
                else
                {
                    setor_1 = string.Empty;
                }

                if (exists_2 == true)
                {
                    setor_2 = setores[1];
                }
                else
                {
                    setor_2 = string.Empty;
                }

                if (exists_3 == true)
                {
                    setor_3 = setores[2];
                }
                else {
                    setor_3 = string.Empty;
                }

                /* --- TAB PERI_NOTIFICACAO --- */                
                string sqltab02 = " INSERT INTO PERI_NOTIFICACAO(ID_NOTIFICACAO,DT_INCIDENTE_EVENTO, " +
                                " CD_SETOR_NOTIFICANTE,	DS_DESCRICAO_EVENTO,DS_CORRECAO_IMEDIATA, NR_ATENDIMENTO, " +
                                " IE_MATERIAL_SANEANTE,IE_EQUIP_MEDICO,IE_MEDICAMENTO, DS_NOME_NOTIFICANTE,DS_EMAIL_NOTIFICANTE, " +
                                " IE_SITUACAO, DT_INCLUSAO," +
                                " CD_SETOR_NOTIFICADO_1,CD_SETOR_NOTIFICADO_2,CD_SETOR_NOTIFICADO_3, " +
                                " CD_ESTABELECIMENTO, NR_NOTIFICACAO,CD_TURNO" +
                                " )	" +
                                "VALUES(" + IdNotificacaoNew + ", " +
                                " (TO_DATE('" + this.dt_evento.Text.ToString() + "', 'DD/MM/YYYY HH24:MI:SS')), " +                                
                                " DECODE('" + this.dl_notificante.SelectedValue.ToString() + "','-1',NULL,'" + this.dl_notificante.SelectedValue.ToString() + "'), " +
                                "'" + this.tx_descevento.Text.ToString() + "', " +
                                "'" + this.tx_correcao.Text.ToString() + "', " +
                                "'" + this.cd_prontuario.Text.ToString() + "', " +
                                " " + Convert.ToString(this.ch_Qst47.Checked ? "'S'" : "'N'") + ", " +
                                " " + Convert.ToString(this.ch_Qst48.Checked ? "'S'" : "'N'") + ", " +
                                " " + Convert.ToString(this.ch_Qst49.Checked ? "'S'" : "'N'") + ", " +
                                "'" + this.tx_nome.Text.ToString() + "', " +
                                "'" + this.tx_email.Text.ToString() + "', " +
                                "'A'," +                                
                                "SYSDATE, "  +                              
                                " DECODE('" + setor_1 + "','',NULL,'" + setor_1 + "'), "  +
                                " DECODE('" + setor_2 + "','',NULL,'" + setor_2 + "'), "  +
                                " DECODE('" + setor_3 + "','',NULL,'" + setor_3 + "')," +
                                " DECODE('" + this.dl_estabelecimento.SelectedValue.ToString() + "','-1',NULL,'" + this.dl_estabelecimento.SelectedValue.ToString() + "'), "
                                + IdNotificacaoEstab + ", " +
                                " DECODE('" + this.dl_Turno.SelectedValue.ToString() + "','0',NULL,'" + this.dl_Turno.SelectedValue.ToString() + "')"
                                + ") ";                               

                OleDbCommand comm_sqltab02 = new OleDbCommand(sqltab02, conn);
                comm_sqltab02.ExecuteNonQuery();		

                /* --- TAB PERI_NOTIFICACAO_ITENS --- */
                this.CarregaID(ref IdNotificacao);
                string sql1 =   "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                                " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                                 "VALUES(" + IdNotificacao + ", " +
                                " " + IdNotificacaoNew + "," + 
                                " 1, " 
                                + Convert.ToString(this.ch_Qst1.Checked ? "'S'" : "'N'") + ", " 
                                + " NULL " + " )";
                OleDbCommand comm1 = new OleDbCommand(sql1, conn);
                comm1.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql2 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                              "  " + " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                              " VALUES(" + IdNotificacao + ", " +
                              " " + IdNotificacaoNew + "," +
                              " 2, "
                              + Convert.ToString(this.ch_Qst2.Checked ? "'S'" : "'N'") + ", "
                              + " NULL " + " )";
                OleDbCommand comm2 = new OleDbCommand(sql2, conn);
                comm2.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql3 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                              "  " + " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                              " VALUES(" + IdNotificacao + ", " +
                              " " + IdNotificacaoNew + "," +
                              " 3, "
                              + Convert.ToString(this.ch_Qst3.Checked ? "'S'" : "'N'") + ", "
                              + " NULL " + " )";
                OleDbCommand comm3 = new OleDbCommand(sql3, conn);
                comm3.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql4 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                              "  " + " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                              " VALUES(" + IdNotificacao + ", " +
                              " " + IdNotificacaoNew + "," +
                              " 4, "
                              + Convert.ToString(this.ch_Qst4.Checked ? "'S'" : "'N'") + ", "
                              + " NULL " + " )";
                OleDbCommand comm4 = new OleDbCommand(sql4, conn);
                comm4.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql5 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                              "  " + " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                              " VALUES(" + IdNotificacao + ", " +
                              " " + IdNotificacaoNew + "," +
                              " 5, "
                              + Convert.ToString(this.ch_Qst5.Checked ? "'S'" : "'N'") + ", "
                              + " NULL " + " )";
                OleDbCommand comm5 = new OleDbCommand(sql5, conn);
                comm5.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql6 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                              "  " + " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                              " VALUES(" + IdNotificacao + ", " +
                              IdNotificacaoNew + "," +
                              " 6, " 
                              + Convert.ToString(this.ch_Qst6.Checked ? "'S'" : "'N'") + ", " 
                              + " NULL " + " )";
                OleDbCommand comm6 = new OleDbCommand(sql6, conn);
                comm6.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql7 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                              " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                              " VALUES(" + IdNotificacao + ", " + 
                              IdNotificacaoNew + "," + 
                              " 7, " 
                              + Convert.ToString(this.ch_Qst7.Checked ? "'S'" : "'N'") + ", " 
                              + " NULL " + " )";
                OleDbCommand comm7 = new OleDbCommand(sql7, conn);
                comm7.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql8 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                              " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                              " VALUES(" + IdNotificacao + ", " + 
                              IdNotificacaoNew + "," + 
                              " 8, " 
                              + Convert.ToString(this.ch_Qst8.Checked ? "'S'" : "'N'") + ", " 
                              + " NULL " + " )";
                OleDbCommand comm8 = new OleDbCommand(sql8, conn);
                comm8.ExecuteNonQuery();

                /* Cirurgia */
                if (this.ch_Qst10.Checked || this.ch_Qst11.Checked)
                {
                    ValorResposta = "S";
                }
                else
                {
                    ValorResposta = "N";
                }
                this.CarregaID(ref IdNotificacao);
                string sql9 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                              " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                              " VALUES(" + IdNotificacao + ", " + 
                              IdNotificacaoNew + "," + 
                              " 9, " 
                              //+ Convert.ToString(this.ch_Qst9.Checked ? "'S'" : "'N'") + ", " 
                              + "'" + ValorResposta + "', " 
                              + " NULL " + " )";
                OleDbCommand comm9 = new OleDbCommand(sql9, conn);
                comm9.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql10 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                               " VALUES(" + IdNotificacao + ", " +
                               IdNotificacaoNew + "," +
                               " 10, "
                               + Convert.ToString(this.ch_Qst10.Checked ? "'S'" : "'N'") + ", "
                               + " NULL " + " )";
                OleDbCommand comm10 = new OleDbCommand(sql10, conn);
                comm10.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql11 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                               " VALUES(" + IdNotificacao + ", " +
                               IdNotificacaoNew + ", " +
                               " 11, "
                               + Convert.ToString(this.ch_Qst11.Checked ? "'S'" : "'N'") + ", "
                               + " NULL " + " )";
                OleDbCommand comm11 = new OleDbCommand(sql11, conn);
                comm11.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql12 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                               " VALUES(" + IdNotificacao + ", " +
                               IdNotificacaoNew + ", " +
                               " 12, "
                               + Convert.ToString(this.ch_Qst12.Checked ? "'S'" : "'N'") + ", " 
                               + " '" + this.tx_Qst12.Text.ToString() + "')";
                OleDbCommand comm12 = new OleDbCommand(sql12, conn);
                comm12.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql13 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + "," + 
                               " 13, " 
                               + Convert.ToString(this.ch_Qst13.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm13 = new OleDbCommand(sql13, conn);
                comm13.ExecuteNonQuery();


                /* Erro de medicação */
                this.CarregaID(ref IdNotificacao);

                if (this.ch_Qst15.Checked || this.ch_Qst16.Checked || this.ch_Qst17.Checked || this.ch_Qst18.Checked || this.ch_Qst19.Checked)
                {
                    ValorResposta = "S";
                }
                else
                {
                    ValorResposta = "N";
                }
                string sql14 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 14, " 
                               //+ Convert.ToString(this.ch_Qst14.Checked ? "'S'" : "'N'") + ", " 
                               + "'" + ValorResposta + "', " 
                               + " NULL " + " )";
                OleDbCommand comm14 = new OleDbCommand(sql14, conn);
                comm14.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql15 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 15, " 
                               + Convert.ToString(this.ch_Qst15.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm15 = new OleDbCommand(sql15, conn);
                comm15.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql16 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 16, " 
                               + Convert.ToString(this.ch_Qst16.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm16 = new OleDbCommand(sql16, conn);
                comm16.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql17 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 17, " 
                               + Convert.ToString(this.ch_Qst17.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm17 = new OleDbCommand(sql17, conn);
                comm17.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql18 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 18, " 
                               + Convert.ToString(this.ch_Qst18.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm18 = new OleDbCommand(sql18, conn);
                comm18.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql19 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 19, " 
                               + Convert.ToString(this.ch_Qst19.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm19 = new OleDbCommand(sql19, conn);
                comm19.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql20 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 20, " 
                               + Convert.ToString(this.ch_Qst20.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm20 = new OleDbCommand(sql20, conn);
                comm20.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql21 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 21, " 
                               + Convert.ToString(this.ch_Qst21.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm21 = new OleDbCommand(sql21, conn);
                comm21.ExecuteNonQuery();

                /* Queda */
                this.CarregaID(ref IdNotificacao);
                if (this.ch_Qst23.Checked || this.ch_Qst24.Checked)
                {
                    ValorResposta = "S";
                }
                else
                {
                    ValorResposta = "N";
                }
                string sql22 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " +
                               " 22, " 
                               //+ Convert.ToString(this.ch_Qst22.Checked ? "'S'" : "'N'") + ", " 
                               + "'" + ValorResposta + "', "
                               + " NULL " + " )";
                OleDbCommand comm22 = new OleDbCommand(sql22, conn);
                comm22.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql23 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 23, " 
                               + Convert.ToString(this.ch_Qst23.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm23 = new OleDbCommand(sql23, conn);
                comm23.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql24 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 24, " 
                               + Convert.ToString(this.ch_Qst24.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm24 = new OleDbCommand(sql24, conn);
                comm24.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql25 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 25, " 
                               + Convert.ToString(this.ch_Qst25.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm25 = new OleDbCommand(sql25, conn);
                comm25.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql26 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 26, " 
                               + Convert.ToString(this.ch_Qst26.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm26 = new OleDbCommand(sql26, conn);
                comm26.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql27 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 27, " 
                               + Convert.ToString(this.ch_Qst27.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm27 = new OleDbCommand(sql27, conn);
                comm27.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql28 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " +
                               IdNotificacaoNew + "," + 
                               " 28, " 
                               + Convert.ToString(this.ch_Qst28.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm28 = new OleDbCommand(sql28, conn);
                comm28.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql29 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 29, " 
                               + Convert.ToString(this.ch_Qst29.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm29 = new OleDbCommand(sql29, conn);
                comm29.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql30 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 30, " 
                               + Convert.ToString(this.ch_Qst30.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm30 = new OleDbCommand(sql30, conn);
                comm30.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql31 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 31, " 
                               + Convert.ToString(this.ch_Qst31.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm31 = new OleDbCommand(sql31, conn);
                comm31.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql32 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 32, " 
                               + Convert.ToString(this.ch_Qst32.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm32 = new OleDbCommand(sql32, conn);
                comm32.ExecuteNonQuery();

                /* Equipamento de suporte à vida */
                this.CarregaID(ref IdNotificacao);                
                if (this.ch_Qst34.Checked || this.ch_Qst35.Checked)
                {
                    ValorResposta = "S";
                }
                else {
                    ValorResposta = "N";
                }
                string sql33 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 33, " 
                               //+ Convert.ToString(this.ch_Qst33.Checked ? "'S'" : "'N'") + ", "
                               + "'" + ValorResposta + "', " 
                               + " NULL " + " )";
                OleDbCommand comm33 = new OleDbCommand(sql33, conn);
                comm33.ExecuteNonQuery();


                this.CarregaID(ref IdNotificacao);
                
                string sql34 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 34, " 
                               + Convert.ToString(this.ch_Qst34.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm34 = new OleDbCommand(sql34, conn);
                comm34.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql35 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 35, " 
                               + Convert.ToString(this.ch_Qst35.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm35 = new OleDbCommand(sql35, conn);
                comm35.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql36 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 36, " 
                               + Convert.ToString(this.ch_Qst36.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm36 = new OleDbCommand(sql36, conn);
                comm36.ExecuteNonQuery();

                //this.CarregaID(ref IdNotificacao);
                //string sql37 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + "  " + " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + "VALUES(" + IdNotificacao + ", " + "" + IdNotificacaoNew + "," + " 37, " + Convert.ToString(this.ch_Qst37.Checked ? "'S'" : "'N'") + ", " + " NULL " + " )";
                //OleDbCommand comm37 = new OleDbCommand(sql37, conn);
                //comm37.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql38 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 38, " 
                               + Convert.ToString(this.ch_Qst38.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm38 = new OleDbCommand(sql38, conn);
                comm38.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql39 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 39, " 
                               + Convert.ToString(this.ch_Qst39.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm39 = new OleDbCommand(sql39, conn);
                comm39.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql40 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                                " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                                " VALUES(" + IdNotificacao + ", " + 
                                IdNotificacaoNew + ", " +
                                " 40, " 
                                + Convert.ToString(this.ch_Qst40.Checked ? "'S'" : "'N'") + ", " 
                                + " NULL " + " )";
                OleDbCommand comm40 = new OleDbCommand(sql40, conn);
                comm40.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql41 = "INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " +
                               " VALUES(" + IdNotificacao + ", " +
                               IdNotificacaoNew + ", " +
                               " 41, "
                               + Convert.ToString(this.ch_Qst41.Checked ? "'S'" : "'N'") + ",' "
                               + this.tx_Qst41.Text.ToString() + "')";                             
                OleDbCommand comm41 = new OleDbCommand(sql41, conn);
                comm41.ExecuteNonQuery();

                /* Parto sem assistência */
                this.CarregaID(ref IdNotificacao);
                if (this.ch_Qst43.Checked || this.ch_Qst44.Checked || this.ch_Qst45.Checked)
                {
                    ValorResposta = "S";
                }
                else
                {
                    ValorResposta = "N";
                }
                string sql42 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " +
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 42, " 
                               //+ Convert.ToString(this.ch_Qst42.Checked ? "'S'" : "'N'") + ", " 
                               + "'" + ValorResposta + "', " 
                               + " NULL " + " )";
                OleDbCommand comm42 = new OleDbCommand(sql42, conn);
                comm42.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql43 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 43, " 
                               + Convert.ToString(this.ch_Qst43.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm43 = new OleDbCommand(sql43, conn);
                comm43.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql44 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " +
                               IdNotificacaoNew + ", " + 
                               " 44, " 
                               + Convert.ToString(this.ch_Qst44.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm44 = new OleDbCommand(sql44, conn);
                comm44.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql45 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 45, " 
                               + Convert.ToString(this.ch_Qst45.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm45 = new OleDbCommand(sql45, conn);
                comm45.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql46 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 46, " 
                               + Convert.ToString(this.ch_Qst46.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm46 = new OleDbCommand(sql46, conn);
                comm46.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql47 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 47, " 
                               + Convert.ToString(this.ch_Qst47.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm47 = new OleDbCommand(sql47, conn);
                comm47.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql48 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + ", " + 
                               " 48, " 
                               + Convert.ToString(this.ch_Qst48.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm48 = new OleDbCommand(sql48, conn);
                comm48.ExecuteNonQuery();

                this.CarregaID(ref IdNotificacao);
                string sql49 = " INSERT INTO PERI_NOTIFICACAO_ITENS (ID_NOTIFICACAO_ITEM,ID_NOTIFICACAO, " + 
                               " ID_ITEM_DE_NOTIFICACAO,IE_RESPOSTA,DS_ESPECIFICAR) " + 
                               " VALUES(" + IdNotificacao + ", " + 
                               IdNotificacaoNew + "," + 
                               " 49, " 
                               + Convert.ToString(this.ch_Qst49.Checked ? "'S'" : "'N'") + ", " 
                               + " NULL " + " )";
                OleDbCommand comm49 = new OleDbCommand(sql49, conn);
                comm49.ExecuteNonQuery();
     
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

        protected void cd_prontuario_TextChanged(object sender, EventArgs e)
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
                             "where ap.NR_ATENDIMENTO = " + this.cd_prontuario.Text.Trim();

                
                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {

                    if (dtdados.Rows[0]["PACIENTE"].ToString() != "")
                    {
                        this.tx_paciente.Text = dtdados.Rows[0]["PACIENTE"].ToString();
                    }

                    if (dtdados.Rows[0]["DS_SETOR"].ToString() != "")
                    {
                        this.tx_locint.Text = dtdados.Rows[0]["DS_SETOR"].ToString();
                    }
                    this.ch_Qst47.Focus();
                }
                else {
                    UtilClasse.Mensagem(this, "Sem dados para esse Atendimento!", null);
                    this.tx_paciente.Text = String.Empty;
                    this.tx_locint.Text = String.Empty;
                    this.cd_prontuario.Text = String.Empty;
                    this.cd_prontuario.Focus();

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

        private void CarregaID(ref int IdNotificacao)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            conn.Open();
            string sqlproximoTab03 = "SELECT NVL(MAX(ID_NOTIFICACAO_ITEM),0)+1 ID_PROXIMO03 FROM PERI_NOTIFICACAO_ITENS";
            OleDbCommand comm_proximo03 = new OleDbCommand(sqlproximoTab03, conn);
            OleDbDataAdapter msda03 = new OleDbDataAdapter(comm_proximo03);
            DataTable dtdados03 = new DataTable();
            msda03.Fill(dtdados03);

            IdNotificacao = Convert.ToInt32(dtdados03.Rows[0]["ID_PROXIMO03"]);

        }

        protected void dl_notificado_multiple_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*-- Limite de 4 Setores -- */
            int count = 0;
            int limit = 0;
            int lastSelectedIndex = 0;

            if (ViewState["lastSelectedIndex"] != null)
            {
                lastSelectedIndex = int.Parse(ViewState["lastSelectedIndex"].ToString());
                ViewState["lastSelectedIndex"] = lastSelectedIndex;
            }
            else
            {
                lastSelectedIndex = dl_notificado_multiple.SelectedIndex;
            }
            for (int i = 0; i < dl_notificado_multiple.Items.Count; i++)
            {
                if (dl_notificado_multiple.Items[i].Selected)
                {
                    if (ViewState["CountLimit"] != null)
                    {
                        count++;
                        ViewState["CountLimit"] = count;
                        limit = (int)ViewState["CountLimit"];
                    }
                    else
                    {
                        count++;
                        ViewState["CountLimit"] = count;
                    }
                    if (limit > 4) // Limite permitido
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(),
                            "ShowBox", "alert('Máximo permitido na seleção, 4 setores!');", true);
                        dl_notificado_multiple.Items[lastSelectedIndex].Selected = false;
                        dl_notificado_multiple.Focus();
                        dl_notificado_multiple.ClearSelection();
                    }
                }
            }    
        }

        private void EnviaEmailParaSetor()
        {
            try
            {                
                    Boolean EnviaEmailOk = false;

                    if (this.dl_notificante.SelectedValue.ToString() != "0")
                    {
                        EnviaEmail(Convert.ToInt32(this.dl_notificante.SelectedValue.ToString()));
                        EnviaEmailOk = true;
                    }
                    if (EnviaEmailOk == true)
                    {
                        UtilClasse.Mensagem(this, "Mensagem enviada com sucesso para o gestor do setor notificante!", null);
                    }              
            }
            catch
            {                
            }
        }

        private void EnviaEmail(int IdSetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            var cd_estabelecimento_p = this.dl_estabelecimento.SelectedValue.ToString();
            /* teste */
            //var IdNotificacao = 555;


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
                            " SELECT GESTAO.ID_NOTIFICACAO_SETOR, " +
                            "        GESTAO.CD_ESTABELECIMENTO, " +
                            "        GESTAO.DS_NOME_DO_GESTOR, " +
                            "        GESTAO.DS_EMAIL        " +
                            "   FROM PERI_NOTIFICACAO_SETOR X " +
                            "        ,PERI_NOTIFICACAO_GESTORES GESTAO " +
                            "        ,PERI_NOTIFICACAO A " +
                            "        ,PERI_QL_LISTMEDICO_LOGIN     LL " +
                            "  WHERE 1=1 " +
                            "  AND   GESTAO.ID_NOTIFICACAO_SETOR = X.ID_NOTIFICACAO_SETOR " +
                            "  AND   A.CD_ESTABELECIMENTO = GESTAO.CD_ESTABELECIMENTO " +
                            "  AND X.ID_NOTIFICACAO_SETOR  = " + IdSetor +
                            "  AND A.CD_ESTABELECIMENTO = " + cd_estabelecimento_p +
                            "  AND GESTAO.FK_ID_LOGIN IS NOT NULL " +
                            //"  AND A.ID_NOTIFICACAO = " + this.uid +
                            "  AND A.ID_NOTIFICACAO = " + IdNotificacao +
                            "  AND LL.ID_LOGIN = GESTAO.FK_ID_LOGIN " +
                            "  AND LL.IE_SITUACAO = 'A' " +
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
                                        " AND A.ID_NOTIFICACAO = " + IdNotificacao;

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
                                strMessage += "Data do Incidente em , " + dtdados1.Rows[0]["DT_DATA_INCIDENTE"].ToString() + "\n\n";

                                if (dtdados1.Rows[0]["CD_TURNO "].ToString() == "1")
                                {
                                    strMessage += " ,realizada a notificação no turno da manhã." + "\n\n"; 
                                }
                                else if (dtdados1.Rows[0]["CD_TURNO "].ToString() == "2")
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

                                //enviar cópia oculta para
                                oEmail.Bcc.Add(Convert.ToString(dtdados.Rows[0]["ds_email_1"]));

                                if (Email2 != string.Empty)
                                {                                    
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email2);
                                }
                                if (Email3 != string.Empty)
                                {                                
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email3);
                                }
                                if (Email4 != string.Empty)
                                {                                 
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email4);
                                }

                                oEmail.Bcc.Add("ivan.reis@exporj.com.br");                                

                                oEmail.From = sDe;
                                oEmail.Priority = System.Net.Mail.MailPriority.Normal;
                                oEmail.IsBodyHtml = false;
                                oEmail.Subject = "Perinatal Notificação de Qualidade";
                                oEmail.Body = strMessage;
                                SmtpClient oEnviar = new SmtpClient();
                                oEnviar.Host = "2k12r2-exch01.laranjeiras.com.br";
                                /* -- Enviando E-Mail */
                                oEnviar.Send(oEmail);
                                /* -- */
                                oEmail.Dispose();

                            }
                        }
                        else
                        {
                            UtilClasse.Mensagem(this, "Usuário não identificado. E-mail não foi enviado!", null);
                        }

                    }//Convert
                }//dtdados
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

        protected void ch_Qst14_CheckedChanged1(object sender, EventArgs e)
        {

        }

        protected void tx_nome_TextChanged(object sender, EventArgs e)
        {

        }

        protected void dl_Turno_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

      
       




    } //public
}//Name