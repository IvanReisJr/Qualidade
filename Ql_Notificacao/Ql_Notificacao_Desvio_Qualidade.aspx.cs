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
    public partial class Ql_Notificacao_Desvio_Qualidade : System.Web.UI.Page
    {
         private int uid;
         string FocusCampo = "";
         string IeIncluirOk = "OK";
         Int32 IdNotificacaoNew;
         private string strMessageEstab;

        protected void Page_Load(object sender, EventArgs e)
        {
           

            if (!this.IsPostBack)
            {
                                           
                this.Literal_Titulo.Text    = "Desvio de Qualidade e reação Adversa";
                this.Literal1.Text          = "(Equipamentos, Materiais, Medicamentos e Produtos) ";
                this.LiteralMenu.Text       = "Bem vindo!";
                this.LiteralData.Text       = DateTime.Today.ToShortDateString();
                this.Literal_Paciente.Text  = "Caso o evento tenha envolvido um paciente, informar:";
                this.Literal_Mat.Text       = "Material / produto/Saneante/Cosmético";
                this.Literal_Equip.Text     = "Equipamento Médico";
                this.Literal_Med.Text       = "Medicamento";
                this.Literal_Desc.Text      = "Descrição detalhada:";

                this.CarregaComboSetor();
            }
        }

        protected void bt_enviar_Click(object sender, EventArgs e)
        {
            try
            {                
                if (this.ValidaForm())
                {
                    this.IncluirDesvioQualidade();

                   
                    ///UtilClasse.Mensagem(this, "Dados arquivados com sucesso!", null);
                    
                    
                    /*-- E_mail --*/
                    Boolean EnviaEmailOk = false;

                    /* Tipod de Classificação
                        "1">Medicamento
                        "2">Produto para Saúde
                        "3">Saneante
                        "4">Cosmético
                        "5">Equipamento médicos hospitalares
                        "6">Material
                    */

                    /* Tecnovigilância (Materiais, produtos, etc) – 
                       Pedro Gama (Perinatal Barra e Laranjeiras) - Almoxarifado (2)
                       quando for escolhida a opção: produto para saúde, saneante, cosmético e material 
                    */
                    if (this.Rd_Classificacao.SelectedValue.ToString() == "2" ||
                        this.Rd_Classificacao.SelectedValue.ToString() == "3" ||
                        this.Rd_Classificacao.SelectedValue.ToString() == "4" ||
                        this.Rd_Classificacao.SelectedValue.ToString() == "6")                                        
                    {                        
                        EnviaEmail(2);                        
                        EnviaEmailOk = true;                    
                    }
                    /* Tecnovigilância (equipamentos médicos hospitalares) – 
                        * Yuri Carvalho (Perinatal Barra e Laranjeiras) 
                        * Quando for escolhida a classificação equipamento médico hospitalar
                        * 
                        */
                    if (this.Rd_Classificacao.SelectedValue.ToString() == "5")
                    {                                                
                        EnviaEmail(20);                         
                        EnviaEmailOk = true;
                    }
                    /* Farmacovigilância – 
                        * Adriano Heitz (Laranjeiras) e Susana Rocha (Barra)   
                        * Quando for escolhida a classificação Medicamento
                        * */
                    if (this.Rd_Classificacao.SelectedValue.ToString() == "1")
                    {                        
                        EnviaEmail(22);                      
                        EnviaEmailOk = true;
                    }                    

                    LimparTODOSTextBox(this);
                    //UtilClasse.Mensagem(this, "Obrigado por completar o Formulário!", null);
                    //Response.Redirect("Ql_Notificacao_Desvio_Qualidade.aspx",false);                     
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
                Response.Redirect("Ql_Notificacao_Expirado.aspx",false);
            }

            if (IeIncluirOk == "S")
            {
                Response.Redirect("Ql_Notificacao_Mensagem.aspx?msg=Notificação enviada com sucesso, obrigado por completar o Formulário!");                
            }

            if (IeIncluirOk == "N")
            {
                Response.Redirect("Ql_Notificacao_Mensagem.aspx?msg=Ocorreu um erro ao enviar a Notificação! Entre em contato com a TI! ");                
            }


        }

        private void EnviaEmail(int IdSetor)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();

                string sql = "SELECT X.DS_NOME,X.DS_EMAIL,X.DS_NOME_1,X.DS_EMAIL_1" +
                             " ,X.DS_NOME_2,X.DS_EMAIL_2 " +
                             " ,X.DS_NOME_3,X.DS_EMAIL_3 " +
                             " ,X.DS_NOME_4,X.DS_EMAIL_4,X.* " +
                            " FROM " +
                            " PERI_NOTIFICACAO_SETOR X " +
                            " WHERE X.ID_NOTIFICACAO_SETOR = " + IdSetor;

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);
                if (dtdados.Rows.Count > 0)
                {
                    /* ----- verifica se email é nulo ----- */
                    if (Convert.ToString(dtdados.Rows[0]["ds_email"]) != string.Empty)
                    {
                        /*-- outros E-Mails  --*/

                        var Email = dtdados.Rows[0]["ds_email"].ToString();
                        var Email1 = dtdados.Rows[0]["ds_email_1"].ToString();
                        var Email2 = dtdados.Rows[0]["ds_email_2"].ToString();
                        var Email3 = dtdados.Rows[0]["ds_email_3"].ToString();
                        var Email4 = dtdados.Rows[0]["ds_email_4"].ToString();

                        /* ----- verifica se email é válido e possui caracter @ ----- */
                        if (Convert.ToString(dtdados.Rows[0]["ds_email"]).IndexOf("@") != -1)
                        {
                            string sql1 = " SELECT " +
                                        "  PNDQ.ID_DESVIOQ, PNDQ.CD_ESTABELECIMENTO  " +                                                                                
                                        " ,TO_CHAR(PNDQ.DT_DESVIO, 'DD/MM/YYYY') DT_DESVIO " +
                                        " , DECODE(PNDQ.CD_SETOR_NOTIFICADO   " +
                                        "        ,'',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "             FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "             WHERE C.ID_NOTIFICACAO_SETOR = PNDQ.CD_SETOR_NOTIFICADO)  " +
                                        "      ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "             FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "             WHERE C.ID_NOTIFICACAO_SETOR = PNDQ.CD_SETOR_NOTIFICADO)   " +
                                        "           ,(SELECT C.DS_NOTIFICACAO_SETOR  " +
                                        "             FROM PERI_NOTIFICACAO_SETOR C  " +
                                        "             WHERE C.ID_NOTIFICACAO_SETOR = PNDQ.CD_SETOR_NOTIFICADO )) DS_SETOR_NOTIFICADO  " +
                                        " , PNDQ.IE_TIPO  " +
                                        " , DECODE(PNDQ.IE_TIPO, 1, 'Queixa Técnica',2,'Reação Adversa') DS_TIPO   " +
                                        " , DECODE(PNDQ.IE_CLASSIFICACAO, 1, 'Medicamento',2,'Produto para Saúde', 3, 'Saneante',4,'Cosmético', 5, 'Equipamento médicos hospitalares',6,'Material') DS_CLASSIFICACAO   " +
                                        " ,RTRIM(TO_CHAR( SUBSTR(PNDQ.NR_DESVIOQ, 5, 9) , 'FM999999999999990.99'), '.') NR_DESVIOQ " +
                                        " FROM PERI_NOTIFICACAO_DESVIOQ PNDQ  " +
                                        " WHERE  PNDQ.IE_SITUACAO = 'A'  " +
                                        " AND PNDQ.ID_DESVIOQ = " + IdNotificacaoNew;

                            OleDbCommand comm1 = new OleDbCommand(sql1, conn);

                            OleDbDataAdapter msda1 = new OleDbDataAdapter(comm1);
                            DataTable dtdados1 = new DataTable();
                            msda1.Fill(dtdados1);
                            if (dtdados1.Rows.Count > 0)
                            {
                                string strMessage = "";
                                strMessage += "Prezado (a) Sr (a), " + "\n\n";                                
                                strMessage += "Segue uma notificação de Desvio da Qualidade e Reação Adversa " + "\n\n";
                                strMessage += "para sua  análise e resposta na intranet do hospital. Favor clicar no link, ";
                                if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "11")
                                {
                                     strMessageEstab = " Laranjeiras";
                                    strMessage += "http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=1&cd_estabelecimento=11";
                                }
                                else if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "12")
                                {
                                     strMessageEstab = " Barra";
                                    strMessage += "http://10.20.0.123/nova/appx/ql_notificacao/Ql_Notificacao_Index.aspx?ie_tipo_chamada=1&cd_estabelecimento=12";
                                }

                                strMessage += " e inserir seu login e senha " + "\n\n";
                                strMessage += "Notificação incidentes e Análise gestor " + strMessageEstab + "\n\n";

                                strMessage += "Notificação Nº " + dtdados1.Rows[0]["NR_DESVIOQ"].ToString() + "\n\n";
                                strMessage += "Local do Incidente " + "\n";
                                strMessage += "----------------------" + "\n\n";
                                strMessage += "Data do Incidente em, " + dtdados1.Rows[0]["DT_DESVIO"].ToString() + "\n\n";
                                strMessage += "Setores onde ocorreu: " + dtdados1.Rows[0]["DS_SETOR_NOTIFICADO"].ToString() + "\n\n";
                                strMessage += "Descrição do Incidente/Evento" + "\n";
                                strMessage += "-------------------------------------" + "\n\n";
                                strMessage += dtdados1.Rows[0]["DS_TIPO"].ToString() + "\n\n";
                                strMessage += "Classificação: " + dtdados1.Rows[0]["DS_CLASSIFICACAO"].ToString() + "\n\n";

                                strMessage += "" + "\n";
                                strMessage += "Para mais informações ou esclarecimentos, favor contatar através do email " + "\n";

                                if (dtdados1.Rows[0]["CD_ESTABELECIMENTO"].ToString() == "11")
                                {
                                    strMessage += "qualidadelaranjeiras@perinatal.com.br ou nos seguintes telefones: " + "\n\n";
                                    strMessage += "Perinatal Laranjeiras: Tel.(21) 2102-2300 Ramal 2022" + "\n";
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
                                //oEmail.To.Add(Convert.ToString(dtdados.Rows[0]["ds_email"]));
                                //enviar cópia oculta para
                                oEmail.Bcc.Add(Convert.ToString(dtdados.Rows[0]["ds_email"]));

                                if (Email != string.Empty)
                                {
                                    //oEmail.To.Add(Email);
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email);

                                }
                                if (Email1 != string.Empty)
                                {
                                    //oEmail.To.Add(Email1);
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email1);

                                }
                                if (Email2 != string.Empty)
                                {
                                    //oEmail.To.Add(Email2);
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email2);

                                }
                                if (Email3 != string.Empty)
                                {
                                    //oEmail.To.Add(Email3);
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email3);

                                }
                                if (Email4 != string.Empty)
                                {
                                    //oEmail.To.Add(Email4);
                                    //enviar cópia oculta para
                                    oEmail.Bcc.Add(Email4);

                                }

                                //oEmail.Bcc.Add("ivan.reis@exporj.com.br");                                
                                //oEmail.Bcc.Add("fchincharo@exporj.com.br");


                                if (!Constant.IS_DEBUG)
                                {
                                    oEmail.From = sDe;
                                    oEmail.Priority = System.Net.Mail.MailPriority.Normal;
                                    oEmail.IsBodyHtml = false;
                                    oEmail.Subject = "Perinatal -  Notificação de Desvio de Qualidade e Reação Adversa";
                                    oEmail.Body = strMessage;
                                    SmtpClient oEnviar = new SmtpClient();
                                    oEnviar.Host = "2k12r2-exch01.laranjeiras.com.br";
                                    oEnviar.Send(oEmail);
                                    oEmail.Dispose();
                                }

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
        }//void EnviaEmail      

        protected void bt_voltar_Click(object sender, EventArgs e)
        {

            Response.Redirect("http://intranet.laranjeiras.com.br/nova/qualidade/qualidade_menu.asp", false);

            // try
            //{
            //    if (Convert.ToString(((Usuario)Session["Usuario"]).Nome) != null)
            //    {
            //        Response.Redirect("http://intranet.laranjeiras.com.br/nova/qualidade/qualidade_menu.asp",false);
            //    }
            //}
            // catch
            // {
            //     Response.Redirect("Ql_Notificacao_Expirado.aspx",false);
            // }
        }        

        private void IncluirDesvioQualidade()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                IeIncluirOk = "S";
                conn.Open();
                //Int32 IdNotificacaoNew;

                string sqlproximo = "SELECT NVL(MAX(ID_DESVIOQ),0)+1 ID_DESVIOQ FROM PERI_NOTIFICACAO_DESVIOQ";

                /* -- Salva Setor a notificar de acordo com --*/
                string SetoraNotificar = "";
                /* Tecnovigilância (Materiais, produtos, etc) – 
                     * Pedro Gama (Perinatal Barra e Laranjeiras) - Almoxarifado (2)
                     * quando for escolhida a opção: produto para saúde, saneante, cosmético e material 
                     */

                if (this.Rd_Classificacao.SelectedValue.ToString() == "2" ||
                    this.Rd_Classificacao.SelectedValue.ToString() == "3" ||
                    this.Rd_Classificacao.SelectedValue.ToString() == "4" ||
                    this.Rd_Classificacao.SelectedValue.ToString() == "6")
                {
                    SetoraNotificar = "2";
                }
                /* Tecnovigilância (equipamentos médicos hospitalares) – 
                 * Yuri Carvalho (Perinatal Barra e Laranjeiras) 
                 * Quando for escolhida a classificação equipamento médico hospitalar
                 * 
                 */
                if (this.Rd_Classificacao.SelectedValue.ToString() == "5")
                {
                    SetoraNotificar = "20";
                }
                /* Farmacovigilância – 
                 * Adriano Heitz (Laranjeiras) e Susana Rocha (Barra)   
                 * Quando for escolhida a classificação Medicamento
                 * */
                if (this.Rd_Classificacao.SelectedValue.ToString() == "1")
                {
                    SetoraNotificar = "22";
                }

                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_DESVIOQ"]);


                /* -- Numeração separada por Desvio/Estabelecimento -- */
                Int32 IdDesvioqEstab;

                var DesvioqEstab = this.Rd_Local.SelectedValue.ToString();

                string sqlproximo1 = " SELECT NVL(MAX(NR_DESVIOQ),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_DESVIOQ " +
                                     " WHERE 1=1 " +
                                     " AND IE_SITUACAO = 'A'" +
                                     " AND CD_ESTABELECIMENTO = " + DesvioqEstab + "";

                OleDbCommand comm_proximo1 = new OleDbCommand(sqlproximo1, conn);
                OleDbDataAdapter msda2 = new OleDbDataAdapter(comm_proximo1);
                DataTable dtdados2 = new DataTable();
                msda2.Fill(dtdados2);

                IdDesvioqEstab = Convert.ToInt32(dtdados2.Rows[0]["ID_PROXIMO"]);
                /* -- */

                if (!Constant.IS_DEBUG)
                {

                    string sqltab02 = " INSERT INTO PERI_NOTIFICACAO_DESVIOQ(ID_DESVIOQ,CD_ESTABELECIMENTO,CD_SETOR_NOTIFICADO " +
                                    " ,NR_DESVIOQ " +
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
                                    " ,CD_SETOR_A_NOTIFICAR" +
                                    " ,IE_SITUACAO " +
                                    " ,DT_INCLUSAO " +
                                    " ) " +
                                    " VALUES("
                                    + IdNotificacaoNew + ", " +
                                    "'" + this.Rd_Local.SelectedValue.ToString() + "', " +
                                    " DECODE('" + this.dl_setor.SelectedValue.ToString() + "','-1',NULL,'" + this.dl_setor.SelectedValue.ToString() + "'), " +
                                    IdDesvioqEstab + ", " +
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
                                    "'" + SetoraNotificar + "', " +
                                    "'A'," +
                                    "SYSDATE" +
                                    ")";

                    OleDbCommand comm_sqltab02 = new OleDbCommand(sqltab02, conn);
                    comm_sqltab02.ExecuteNonQuery();
                }

            }
            catch (Exception Ex)
            {
                IeIncluirOk = "N";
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

            if (dl_setor.SelectedIndex == 0) 
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Setor onde ocorreu ", null);
                this.dl_setor.Focus();
            }
            
            if (this.Dt_Desvio.Text.ToString() == string.Empty)
            {
                ResultadoValida = false;
                UtilClasse.Mensagem(this, "Campo obrigatório não preenchido: Data", null);
                this.Dt_Desvio.Focus();
            }

            return ResultadoValida;
        }

        protected string ValidaRespostas()
        {
            string Mensagem = "";

            //if (this.Rd_Local.SelectedValue.ToString() == string.Empty)
            //{
            //    Mensagem += "O Estabelecimento é obrigatório!; ";
            //    FocusCampo = "EstabelecimentoFocus";
            //}
            //else if (this.dl_setor.SelectedValue.ToString() == "-1")
            //{
            //    Mensagem += "O Setor é obrigatório!; ";
            //    FocusCampo = "SetorFocus";
            //}
            //else if (this.Dt_Desvio.Text.ToString() == string.Empty)
            //{
            //    Mensagem += "Data é obrigatória!; ";
            //    FocusCampo = "DataFocus";
            //}
            //else if (this.Tx_nome.Text.ToString() == string.Empty)
            //{
            //    Mensagem += "Nome do Notificante é obrigatório!; ";
            //    FocusCampo = "NomeFocus";
            //}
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