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
    public partial class Ql_Rel_Ishikawa : System.Web.UI.Page
    {
        private int uid;
        private int usetor;
        private int uidprocedente;
        private string cd_estabelecimento_p;
        private char existeIshikawa;
        private int EdicaoIshikawa;
        private int ReturnPegaIdIshikawa;
        private string Tabela;

        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo de Ql_Notificacao_Resposta como parametro do Grid */
            this.uid = Convert.ToInt32(Request.QueryString["Id_Notificacao"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uidprocedente = Convert.ToInt32(Request.QueryString["idprocedente"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            if (!this.IsPostBack)
            {
                this.CarregaDadosEdicao(uid); // mostra dados ja existentes 
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao__menu.aspx')", true);
            }
        }
        private void CarregaDadosEdicao(int uid)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                string sql = " select  PE.ID_NOTIFICACAO " +
                            "         ,ap.NR_ATENDIMENTO " +
                            "       , RTRIM(TO_CHAR( SUBSTR(PE.NR_NOTIFICACAO, 5, 9) , 'FM999999999999990.99'), '.') NR_NOTIFICACAO " +
                            "         ,ap.cd_pessoa_fisica, " +
                            " substr(obter_nome_pessoa_fisica(ap.cd_pessoa_fisica, ''), 1, 280) PACIENTE  " +
                            " ,to_char(AP.DT_NASCIMENTO, 'dd/mm/yyyy') DT_NASCIMENTO" +
                            " ,SUBSTR(OBTER_NOME_SETOR(Ap.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR,  " +
                            " ap.DT_ENTRADA, " +
                            " to_char(AP.DT_ENTRADA, 'dd/mm/yyyy') DT_INTERNACAO, " +
                            " to_char(AP.DT_ENTRADA, 'hh24:mi') HR_ENTRADA " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            " FROM PERI_NOTIFICACAO_SETOR S " +
                            " WHERE S.ID_NOTIFICACAO_SETOR = NI.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,substr(obter_nome_pessoa_fisica(nvl(ap.CD_MEDICO_RESP,'0'), null),1,120) NM_MEDICO_RESP " +
                                          ",ni.ID_ISHIKAWA " +
                            ",ni.ID_NOTIFICACAO " +

                            ",PERI_NOTIF_CAUSA_ISHIKAWA_F(ni.IE_ISHIKAWA_CAUSA_1) IE_ISHIKAWA_CAUSA_1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_1_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_1_COL2 " +
                            ",ni.DS_ISHIKAWA_CAUSA_1_COL3 " +

                            ",PERI_NOTIF_CAUSA_ISHIKAWA_F(ni.IE_ISHIKAWA_CAUSA_2) IE_ISHIKAWA_CAUSA_2 " +
                            ",ni.DS_ISHIKAWA_CAUSA_2_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_2_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_2_COL3 " +

                            ",PERI_NOTIF_CAUSA_ISHIKAWA_F(ni.IE_ISHIKAWA_CAUSA_3) IE_ISHIKAWA_CAUSA_3 " +
                            ",ni.DS_ISHIKAWA_CAUSA_3_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_3_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_3_COL3 " +

                            ",PERI_NOTIF_CAUSA_ISHIKAWA_F(ni.IE_ISHIKAWA_CAUSA_4) IE_ISHIKAWA_CAUSA_4 " +
                            ",ni.DS_ISHIKAWA_CAUSA_4_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_4_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_4_COL3 " +

                            ",PERI_NOTIF_CAUSA_ISHIKAWA_F(ni.IE_ISHIKAWA_CAUSA_5) IE_ISHIKAWA_CAUSA_5 " +
                            ",ni.DS_ISHIKAWA_CAUSA_5_COL1 " +
                            ",ni.DS_ISHIKAWA_CAUSA_5_COL2  " +
                            ",ni.DS_ISHIKAWA_CAUSA_5_COL3 " +

                            ",PERI_NOTIF_CAUSA_ISHIKAWA_F(ni.IE_ISHIKAWA_CAUSA_6) IE_ISHIKAWA_CAUSA_6 " +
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

                            " from atendimento_paciente_v ap  " +
                            " ,PERI_NOTIFICACAO pe,PERI_NOTIFICACAO_ISHIKAWA NI " +

                            " where 1=1 " +
                            " and pe.nr_atendimento = ap.NR_ATENDIMENTO(+) " +
                            " and pe.id_notificacao = ni.id_notificacao(+)" +
                            " AND pe.ID_NOTIFICACAO = " + this.uid +
                            " AND NI.CD_SETOR_NOTIFICADO = " + this.usetor +
                            " AND PE.CD_ESTABELECIMENTO    = '" + this.cd_estabelecimento_p + "' ";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    var IdNotificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    var IdProcedente = Convert.ToString(this.uidprocedente);
                    var EdicaoIshikawa = Convert.ToInt32(dtdados.Rows[0]["ID_ISHIKAWA"].ToString());

                    string nr_notificacao = dtdados.Rows[0]["ID_NOTIFICACAO"].ToString();
                    string nr_prodecente = IdProcedente;

                    this.InicializaTabela();
                    this.DadosBasicosMedico(dtdados);
                    this.Efeito(dtdados);
                    this.Causas(dtdados);
                    this.DadosPlanodeAcao(dtdados);
                    this.DadosRodape(dtdados);

                    // -------------------------------- Imprimir --------------------------------
                    // Tabela += "</tfoot>";      
                    this.li_relatorio.Text = Tabela;
                }
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
        }
        private void InicializaTabela()
        {
            Tabela = "<DIV style='width: 95%;margin: 0 auto;'>";
            Tabela += "<table class='tabela' style='width: 100%;'>";            
            Tabela += "<tr>";
            Tabela += "<td style='width:10%;' ><img src= " + "'images/logo_1.png'" + " width= " + "'134px'" + " height= " + "'80px'" + " /></td>";
            Tabela += "<td class='titulo' align='center' style='width: 453px;'><b><u>FORMULÁRIO DIAGRAMA DE ISHIKAWA</u></b></td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td colspan = '2' class='cabecalho fundocinza' align='center'>Identificação do Paciente</td>";
            Tabela += "</tr>";            
            Tabela += "</table>";
        }

        // -------------------------------- Dados Paciente --------------------------------
        private void DadosBasicosMedico(DataTable dados)
        {
            string formatLinebreakNascimento= dados.Rows[0]["DT_NASCIMENTO"].ToString().Replace("\n", "<br>");

            Tabela += " <table class='tabela' width='100%'>";
            Tabela += " <tbody>";
            Tabela += " <tr>";
            Tabela += " <td style='width: 13%;'>Nome:</td>";
            Tabela += " <td style='width: 16%;' colspan='5'>" + dados.Rows[0]["PACIENTE"].ToString() + "</td>";
            Tabela += " </tr>";
            Tabela += " <tr>";
            Tabela += " <td style='width: 13%;'>Nascimento:</td>";            
            Tabela += " <td style='width: 16%;'>" + formatLinebreakNascimento + "</td>";
            Tabela += " <td style='width: 20%;' align= 'right'>Nº Atendimento:</td>";
            Tabela += " <td style='width: 10%;'>" + dados.Rows[0]["NR_ATENDIMENTO"].ToString() + "</td>";
            Tabela += " <td style='width: 12.6462%;' align= 'right'>Prontuário:</td>";
            Tabela += " <td style='width: 16.3538%;'></td>";
            Tabela += " </tr>";
            Tabela += " <tr>";
            Tabela += " <td style='width: 13%;'>Internação:</td>";
            Tabela += " <td style='width: 16%;'>" + dados.Rows[0]["DT_INTERNACAO"].ToString() + "</td>";
            Tabela += " <td style='width: 20%;' align= 'right'>Hora:</td>";
            Tabela += " <td style='width: 10%;'>" + dados.Rows[0]["HR_ENTRADA"].ToString() + "</td>";
            Tabela += " <td style='width: 12.6462%;' align= 'right'>Setor:</td>";
            Tabela += " <td style='width: 16.3538%;'></td>";
            Tabela += " </tr>";
            Tabela += " <tr>";
            Tabela += " <td style='width: 13%;'>Médico:</td>";
            Tabela += " <td style='width: 75%;' colspan='5'>" + dados.Rows[0]["NM_MEDICO_RESP"].ToString() + "</td>";
            Tabela += " </tr>";
            Tabela += " <tr>";
            Tabela += " <td style='width: 13%;'>Local:</td>";
            Tabela += " <td style='width: 46%;' colspan='3'>" + dados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString() + "</td>";
            Tabela += " <td style='width: 12.6462%;' align= 'right'>Notificação:</td>";
            var IdProcedente = Convert.ToString(this.uidprocedente);
            Tabela += " <td style='width: 16.3538%;'><b><u>" + IdProcedente + "</b></u></td>";
            //Tabela += " <td style='width: 16.3538%;'>" + dados.Rows[0]["ID_NOTIFICACAO"].ToString() + "</td>";
            Tabela += " </tr>";
            Tabela += " </tbody>";
            Tabela += " </table>";
        }

        // -------------------------------- Efeito --------------------------------
        private void Efeito(DataTable dados)
        {                        
            Tabela += "<table class='tabela' style='width: 100%;'><thead>";            
            Tabela += "<tr><td class='cabecalho fundocinza' style = 'width:100%; text-align: center;'>EFEITO</td>";
            Tabela += " </tr>";
            Tabela += " <tr>";
            Tabela += " <td>" + dados.Rows[0]["DS_ISHIKAWA_EFEITO"].ToString() + "</td>";
            Tabela += " </tr>";
            Tabela += "</thead></table>";
        }

        private void Causas(DataTable dados) {

            Tabela += "<table class='tabela' style='width: 100%;'  border='0'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";            
            Tabela += "<td class='cabecalho fundocinza' style = 'width:100%; text-align: center;' colspan = '3'>CAUSAS</td>";
            Tabela += "</tr>";

            /*  LINNHA 01 */
            if (dados.Rows[0]["IE_ISHIKAWA_CAUSA_1"].ToString() != string.Empty) { 
                Tabela += "<tr>";            
                Tabela += "<td style='width: 17%;vertical-align: super';>" + dados.Rows[0]["IE_ISHIKAWA_CAUSA_1"].ToString() +  "</td>";
                Tabela += "<td style='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL1"].ToString() +  "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";

            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";                
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL2"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";                
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_1_COL3"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
                
            }

            /*  LINNHA 02 */
            if (dados.Rows[0]["IE_ISHIKAWA_CAUSA_2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style='width: 14%;vertical-align: super';>" + dados.Rows[0]["IE_ISHIKAWA_CAUSA_2"].ToString() + "</td>";
                Tabela += "<td style='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL1"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";

            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL2"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_2_COL3"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
               
            }

            /*  LINNHA 03 */
            if (dados.Rows[0]["IE_ISHIKAWA_CAUSA_3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style='width: 14%;vertical-align: super';>" + dados.Rows[0]["IE_ISHIKAWA_CAUSA_3"].ToString() + "</td>";
                Tabela += "<td style='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL1"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";

            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL2"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_3_COL3"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
                
            }

            /*  LINNHA 04 */
            if (dados.Rows[0]["IE_ISHIKAWA_CAUSA_4"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style='width: 14%;vertical-align: super';>" + dados.Rows[0]["IE_ISHIKAWA_CAUSA_4"].ToString() + "</td>";
                Tabela += "<td style='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL1"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";

            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL2"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_4_COL3"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
                
            }

            /*  LINNHA 05 */
            if (dados.Rows[0]["IE_ISHIKAWA_CAUSA_5"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style='width: 14%;vertical-align: super';>" + dados.Rows[0]["IE_ISHIKAWA_CAUSA_5"].ToString() + "</td>";
                Tabela += "<td style='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL1"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";

            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL2"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_5_COL3"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
               
            }

            /*  LINNHA 06 */
            if (dados.Rows[0]["IE_ISHIKAWA_CAUSA_6"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style='width: 14%'>" + dados.Rows[0]["IE_ISHIKAWA_CAUSA_6"].ToString() + "</td>";
                Tabela += "<td style='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL1"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";

            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL2"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL2"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
            }

            if (dados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL3"].ToString() != string.Empty)
            {
                Tabela += "<tr>";
                Tabela += "<td style    ='width: 14%'></td>";
                Tabela += "<td style    ='width: 90%'>";
                Tabela += "<ul>";
                Tabela += "<li>" + dados.Rows[0]["DS_ISHIKAWA_CAUSA_6_COL3"].ToString() + "</li>";
                Tabela += "</ul>";
                Tabela += "</td>";
                Tabela += "</tr>";
                Tabela += "</tbody>";
                Tabela += "</table>";
            }
        }
        // -------------------------------- Plano de Ação --------------------------------
        private void DadosPlanodeAcao(DataTable dados)
        {
            Tabela += " <table class='tabela' width='100%'>";            
            Tabela += " <tbody>";
            Tabela += "<tr><td colspan = '2' class='cabecalho fundocinza' align='center'>Plano de Ação e Melhorias</td></thead></tr>";            
            Tabela += "<tr>";
            Tabela += "<td width='30%'>Ação - O que fazer? (What)</td>";
            Tabela += "<td width='*'>" + dados.Rows[0]["DS_ISHIKAWA_ACAO_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td>Por que fazer? Justificatica (Why)</td>";
            Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_JUST_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Onde se realiza?&nbsp;Local (Where)&nbsp;</td>";
            Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_ONDE_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Responsável (Who)</td>";
            Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_RESP_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Prazo&nbsp;(When)</td>";
            Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Como fazer?&nbsp;(How)</td>";
            Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_COMO_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Haverá custo? (How much)</td>";
            Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Concluído em?</td>";
            Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CONCL_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td >Status</td>";
            Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_STATUS_LIN1"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "</tbody>";
            Tabela += "</table>";
            Tabela += "<hr />";
           
            /* LINHA 02 */
            if (dados.Rows[0]["DS_ISHIKAWA_JUST_LIN2"].ToString() != string.Empty) {

                Tabela += " <table class='tabela' width='100%'>";
                Tabela += " <tbody>";
                Tabela += "<tr>";
                Tabela += "<td width='30%'>Ação - O que fazer? (What)</td>";
                Tabela += "<td width='*'>" + dados.Rows[0]["DS_ISHIKAWA_ACAO_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td>Por que fazer? Justificatica (Why)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_JUST_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Onde se realiza?&nbsp;Local (Where)&nbsp;</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_ONDE_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Responsável (Who)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_RESP_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Prazo&nbsp;(When)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Como fazer?&nbsp;(How)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_COMO_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Haverá custo? (How much)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Concluído em?</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CONCL_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Status</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_STATUS_LIN2"].ToString() + "</td>";
                Tabela += "</tr>";                
                Tabela += "</tbody>";
                Tabela += "</table>";
                Tabela += "<hr>";
            }

            /* LINHA 03 */
            if (dados.Rows[0]["DS_ISHIKAWA_JUST_LIN3"].ToString() != string.Empty)
            {

                Tabela += " <table class='tabela' width='100%'>";
                Tabela += " <tbody>";
                Tabela += "<tr>";
                Tabela += "<td width='30%'>Ação - O que fazer? (What)</td>";
                Tabela += "<td width='*'>" + dados.Rows[0]["DS_ISHIKAWA_ACAO_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td>Por que fazer? Justificatica (Why)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_JUST_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Onde se realiza?&nbsp;Local (Where)&nbsp;</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_ONDE_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Responsável (Who)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_RESP_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Prazo&nbsp;(When)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Como fazer?&nbsp;(How)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_COMO_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Haverá custo? (How much)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Concluído em?</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CONCL_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Status</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_STATUS_LIN3"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "</tbody>";
                Tabela += "</table>";
                Tabela += "<hr>";
            }

            /* LINHA 04 */
            if (dados.Rows[0]["DS_ISHIKAWA_JUST_LIN4"].ToString() != string.Empty)
            {

                Tabela += " <table class='tabela' width='100%'>";
                Tabela += " <tbody>";
                Tabela += "<tr>";
                Tabela += "<td width='30%'>Ação - O que fazer? (What)</td>";
                Tabela += "<td width='*'>" + dados.Rows[0]["DS_ISHIKAWA_ACAO_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td>Por que fazer? Justificatica (Why)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_JUST_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Onde se realiza?&nbsp;Local (Where)&nbsp;</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_ONDE_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Responsável (Who)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_RESP_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Prazo&nbsp;(When)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Como fazer?&nbsp;(How)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_COMO_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Haverá custo? (How much)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Concluído em?</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CONCL_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Status</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_STATUS_LIN4"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "</tbody>";
                Tabela += "</table>";
                Tabela += "<hr>";
            }
            /* LINHA 05 */
            if (dados.Rows[0]["DS_ISHIKAWA_JUST_LIN5"].ToString() != string.Empty)
            {

                Tabela += " <table class='tabela' width='100%'>";
                Tabela += " <tbody>";
                Tabela += "<tr>";
                Tabela += "<td width='30%'>Ação - O que fazer? (What)</td>";
                Tabela += "<td width='*'>" + dados.Rows[0]["DS_ISHIKAWA_ACAO_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td>Por que fazer? Justificatica (Why)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_JUST_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Onde se realiza?&nbsp;Local (Where)&nbsp;</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_ONDE_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Responsável (Who)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_RESP_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Prazo&nbsp;(When)</td>";
                Tabela += "<td>" + dados.Rows[0]["DS_ISHIKAWA_PRAZO_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Como fazer?&nbsp;(How)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_COMO_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Haverá custo? (How much)</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CUSTO_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Concluído em?</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_CONCL_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "<tr>";
                Tabela += "<td >Status</td>";
                Tabela += "<td >" + dados.Rows[0]["DS_ISHIKAWA_STATUS_LIN5"].ToString() + "</td>";
                Tabela += "</tr>";
                Tabela += "</tbody>";
                Tabela += "</table>";
                Tabela += "<hr>";
            }
        }
        // -------------------------------- Radapé --------------------------------
        private void DadosRodape(DataTable dados)
        {            
            Tabela += " <table class='tabela' width='100%'  border='0'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";
            Tabela += "<td style='width: 13%;'>Elaborado por:</td>";
            Tabela += "<td style='width: 20%;'>" + dados.Rows[0]["DS_ISHIKAWA_ELABORADO"].ToString() + "</td>";
            Tabela += "<td style='width: 13%;'>Aprovado por:</td>";
            Tabela += "<td style='width: 13%;'>" + dados.Rows[0]["DS_ISHIKAWA_APROVADO"].ToString() + "</td>";
            Tabela += "<td style='width: 10%;' align='right'>Data:</td>";
            Tabela += "<td style='width: 20%;'>" + dados.Rows[0]["DT_ISHIKAWA_DATA"].ToString() + "</td>";
            Tabela += "</tr>";
            Tabela += "</tbody>";
            Tabela += "</table>";
            Tabela += "</DIV>";


        }




    }
}