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
	public partial class Ql_Rel_Londres : System.Web.UI.Page
	{
        private int uid;
        private int usetor;
        private int uidprocedente;
        private string cd_estabelecimento_p;
        private char existeLondres;
        private int EdicaoLondres;
        private int ReturnPegaIdLondres;
        private string Tabela;

        protected void Page_Load(object sender, EventArgs e)
		{
            /* Recebendo de Ql_Notificacao_Resposta como parametro do Grid */
            this.uid = Convert.ToInt32(Request.QueryString["Id_Notificacao"]);
            this.usetor = Convert.ToInt32(Request.QueryString["setor"]);
            this.uidprocedente = Convert.ToInt32(Request.QueryString["idprocedente"]);
            this.cd_estabelecimento_p = Convert.ToString(Session["cd_estabelecimento"]);

            //this.Literal_Londres_Cab.Text = "<span style='color:black'><strong>Avaliação de Notificação de Incidente</strong></span>";
            //this.Literal_Londres.Text = "<span style='color:black'><strong>Protocolo de Londres</strong></span>";
            //this.Literal_Id.Text = "<span style='color:black'>IDENTIFICAÇÃO DA PACIENTE:</span>";
            //this.Literal_Fase1.Text = "<span style='color:black'>FASE 1 – INVESTIGAÇÃO:</span>";
            //this.Literal_Fase2.Text = "<span style='color:black'>FASE 2 - IDENTIFICAÇÃO DOS FATORES CONTRIBUINTES</span>:";
            //this.Literal_Fase22.Text = "<span style='color:black'>RECOMENDAÇÕES:</span>";
            //this.Literal_Fase3.Text = "<span style='color:black'>FASE 3 - PRINCIPAIS MUDANÇAS IMPLEMENTADAS:</span>";
            //this.Literal_Avaliadora.Text = "<span style='color:black'>EQUIPE AVALIADORA:</span>";

            if (!this.IsPostBack)
            {
                this.CarregaDadosEdicao(uid); // mostra dados ja existentes 
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_menu.aspx')", true);
            }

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
                            " ,ap.DT_ENTRADA, " +
                            " to_char(AP.DT_ENTRADA, 'dd/mm/yyyy') DT_INTERNACAO, " +
                            " to_char(AP.DT_ENTRADA, 'hh24:mi') HR_ENTRADA " +
                            "  " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            " FROM PERI_NOTIFICACAO_SETOR S " +
                            " WHERE S.ID_NOTIFICACAO_SETOR = NL.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(NVL(AP.CD_MEDICO_RESP,'0'), NULL),1,120) NM_MEDICO_RESP " +
                            " ,NL.ID_LONDRES " +
                            " ,NL.ID_NOTIFICACAO " +
                            " ,NL.CD_SETOR_NOTIFICADO " +
                            " ,NL.DS_LONDRES_HISTORIA " +
                            " ,NL.DS_LONDRES_PROTOCOLOS " +
                            " ,NL.DS_LONDRES_OBS " +
                            " ,NL.DS_LONDRES_ENTREVISTAS " +
                            " ,NL.DS_LONDRES_EVIDENCIAS " +
                            " ,NL.DS_LONDRES_ASPECTOS " +
                            " ,NL.DS_LONDRES_PACIENTE " +
                            " ,NL.DS_LONDRES_TAREFA " +
                            " ,NL.DS_LONDRES_INDIVIDUAIS " +
                            " ,NL.DS_LONDRES_EQUIPE " +
                            " ,NL.DS_LONDRES_AMBIENTE " +
                            " ,NL.DS_LONDRES_ORGANIZACIONAIS " +
                            " ,DS_LONDRES_PACIENTE_REC " +
                            " ,DS_LONDRES_TAREFA_REC " +
                            " ,DS_LONDRES_INDIVIDUAIS_REC " +
                            " ,DS_LONDRES_EQUIPE_REC " +
                            " ,DS_LONDRES_AMBIENTE_REC " +
                            " ,DS_LONDRES_ORGANIZACIONAIS_REC " +
                            " ,NL.DS_LONDRES_ANOTACOES " +
                            " ,NL.DS_LONDRES_EQUIPE_AVALIADORA " +
                            " ,NL.IE_SITUACAO " +
                            " ,NL.DT_INCLUSAO " +
                            " ,NL.ID_USU_INCLUSAO " +
                            " ,NL.DT_ALTERACAO " +
                            " ,NL.ID_USU_ALTERACAO " +
                            " ,NL.DT_EXCLUSAO " +
                            " ,NL.ID_USU_EXCLUSAO " +
                            " ,TO_CHAR(NL.DT_LONDRES_DATA, 'DD/MM/YYYY') DT_LONDRES_DATA " +
                            " FROM ATENDIMENTO_PACIENTE_V AP  " +
                            "      ,PERI_NOTIFICACAO PE " +
                            "      ,PERI_NOTIFICACAO_LONDRES NL " +
                            " WHERE 1=1 " +
                            " AND PE.NR_ATENDIMENTO = AP.NR_ATENDIMENTO(+) " +
                            " AND PE.ID_NOTIFICACAO = NL.ID_NOTIFICACAO(+) " +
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
                    this.EdicaoLondres = Convert.ToInt32(dtdados.Rows[0]["ID_LONDRES"].ToString());

                    this.InicializaTabela();
                    this.DadosBasicos(dtdados);
                    this.DadosInvestigacao(dtdados);
                    this.DadosIdentificacao(dtdados);
                    this.DadosMudancas(dtdados);
                    this.DadosEquipe(dtdados);
                    this.DadosRodape(dtdados);
                    // -------------------------------- Imprimir --------------------------------
                    Tabela += "</DIV>";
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
            Tabela = "<DIV style='width: 95%; height: 90%;margin: 0 auto;'>";
            Tabela += "<table class='tabela' style='width: 100%;'>";
            Tabela += "<tr>";
            Tabela += "<td style='width:10%;' ><img src= " + "'images/logo_1.png'" + " width= " + "'134px'" + " height= " + "'80px'" + " /></td>";
            Tabela += "<td class='Titulo' align='center'>Análise de Notificação de Incidente</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td colspan = '2' class='cabecalho fundocinza' align='center'>Protocolo de Londres</td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td colspan = '2' class='cabecalho fundocinza' align='center'>Identificação do Paciente</td>";
            Tabela += "</tr>";
            Tabela += "</table>";
        }

        // -------------------------------- Dados Paciente --------------------------------
        private void DadosBasicos(DataTable dados) {

            var IdProcedente = Convert.ToString(this.uidprocedente);
            Tabela += "<table class='tabela' border='0' width='100%'> ";
            Tabela += "<tbody> ";
            Tabela += "<tr> ";
            Tabela += "<td style='width:20%;'>Nome Completo:</td> ";
            Tabela += "<td  width='*' colspan='5'>" + dados.Rows[0]["PACIENTE"].ToString() + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Data de Nascimento:</td> ";
            Tabela += "<td>" + dados.Rows[0]["DT_NASCIMENTO"].ToString() + "</td> ";
            Tabela += "<td align= 'right'>Nº de Atendimento:</td> ";
            Tabela += "<td>" + dados.Rows[0]["NR_ATENDIMENTO"].ToString() + "</td> ";
            Tabela += "<td align= 'right'>Prontuário:</td> ";
            Tabela += "<td>&nbsp;</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Data de Internação:</td> ";
            Tabela += "<td>" + dados.Rows[0]["DT_INTERNACAO"].ToString() + "</td> ";
            Tabela += "<td align= 'right'>Hora:</td> ";
            Tabela += "<td>" + dados.Rows[0]["HR_ENTRADA"].ToString() + "</td> ";
            Tabela += "<td align= 'right'>Setor Internação:</td> ";
            Tabela += "<td>&nbsp;</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Médico Assistente:</td> ";
            Tabela += "<td colspan='5'>" + dados.Rows[0]["NM_MEDICO_RESP"].ToString() + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Local da Ocorrência:</td> ";
            Tabela += "<td colspan='3'>" + dados.Rows[0]["CD_SETOR_NOTIFICADO"].ToString() + "</td> ";
            Tabela += "<td align= 'right'>Notificação:</td> ";
            Tabela += "<td><b><u>" + IdProcedente + "</b></u></td> ";
            Tabela += "</tr> ";
            Tabela += "</tbody> ";
            Tabela += "</table> ";
        }

        private void DadosInvestigacao(DataTable dados)
        {
            string formatLinebreakA = dados.Rows[0]["DS_LONDRES_HISTORIA"].ToString().Replace("\n", "<br>");
            string formatLinebreakB = dados.Rows[0]["DS_LONDRES_PROTOCOLOS"].ToString().Replace("\n", "<br>");
            string formatLinebreakC = dados.Rows[0]["DS_LONDRES_OBS"].ToString().Replace("\n", "<br>");
            string formatLinebreakD = dados.Rows[0]["DS_LONDRES_ENTREVISTAS"].ToString().Replace("\n", "<br>");
            string formatLinebreakE = dados.Rows[0]["DS_LONDRES_EVIDENCIAS"].ToString().Replace("\n", "<br>");
            string formatLinebreakF = dados.Rows[0]["DS_LONDRES_ASPECTOS"].ToString().Replace("\n", "<br>");


            Tabela += "<table class='tabela' style='width: 100%;'  border='0'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";
            Tabela += "<td class='cabecalho fundocinza' style = 'width:100%; text-align: center;' colspan = '3'>FASE 1 – INVESTIGAÇÃO</td>";
            Tabela += "</tr>";
            Tabela += "<table class='tabela' border='1' width='100%'> ";
            Tabela += "<tbody> ";
            Tabela += "<tr> ";
            Tabela += "<td>a.</td> ";
            Tabela += "<td style='width: 30%;'>História Clínica Completa:</td> ";
            Tabela += "<td width='*'>" + formatLinebreakA + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>b.</td> ";
            Tabela += "<td>Protocolos Relacionados:</td> ";
            Tabela += "<td>" + formatLinebreakB + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>c.</td> ";
            Tabela += "<td>Observações Imediatas:</td> ";
            Tabela += "<td>" + formatLinebreakC + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>d.</td> ";
            Tabela += "<td>Entrevistas com os Envolvidos:</td> ";
            Tabela += "<td>" + formatLinebreakD + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>e.</td> ";
            Tabela += "<td>Evidências Físicas:</td> ";
            Tabela += "<td>" + formatLinebreakE + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>f.</td> ";
            Tabela += "<td>Aspectos Relevantes:</td> ";
            Tabela += "<td>" + formatLinebreakF + "</td> ";
            Tabela += "</tr> ";
            Tabela += "</tbody> ";
            Tabela += "</table> ";
        }

        private void DadosIdentificacao(DataTable dados)
        {
            string formatLinebreakPaciente = dados.Rows[0]["DS_LONDRES_PACIENTE"].ToString().Replace("\n", "<br>");
            string formatLinebreakPacienteRec = dados.Rows[0]["DS_LONDRES_PACIENTE_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakTarefa = dados.Rows[0]["DS_LONDRES_TAREFA"].ToString().Replace("\n", "<br>");
            string formatLinebreakTarefaRec = dados.Rows[0]["DS_LONDRES_TAREFA_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakIndividuais = dados.Rows[0]["DS_LONDRES_INDIVIDUAIS"].ToString().Replace("\n", "<br>");
            string formatLinebreakIndividuaisRec = dados.Rows[0]["DS_LONDRES_INDIVIDUAIS_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakEquipe = dados.Rows[0]["DS_LONDRES_EQUIPE"].ToString().Replace("\n", "<br>");
            string formatLinebreakEquipeRec = dados.Rows[0]["DS_LONDRES_EQUIPE_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakAmbiente = dados.Rows[0]["DS_LONDRES_AMBIENTE"].ToString().Replace("\n", "<br>");
            string formatLinebreakAmbienteRec = dados.Rows[0]["DS_LONDRES_AMBIENTE_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakAdministrativos = dados.Rows[0]["DS_LONDRES_ORGANIZACIONAIS"].ToString().Replace("\n", "<br>");
            string formatLinebreakAdministrativosRec = dados.Rows[0]["DS_LONDRES_ORGANIZACIONAIS_REC"].ToString().Replace("\n", "<br>");

            Tabela += " <table class='tabela' style = 'width: 100%;' border = '0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td class='cabecalho fundocinza' style = 'width: 60%;font-size: 90%;'>FASE 2 - IDENTIFICAÇÃO DOS FATORES CONTRIBUINTES</td> ";
            Tabela += " <td class='cabecalho fundocinza' style = 'width: 40%;font-size: 90%;' align= 'center'>RECOMENDAÇÕES </td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";

            Tabela += "<table class='tabela' style='width: 100%;' border='1'> ";
            Tabela += "<tbody> ";
            Tabela += "<tr> ";
            Tabela += "<td style='width: 20%;'>Fatores do Paciente</td> ";
            Tabela += "<td style='width: 40%;'>" + formatLinebreakPaciente + "</td> ";
            Tabela += "<td style='width: 40%;'>" + formatLinebreakPacienteRec + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Fatores da Tarefa</td> ";
            Tabela += "<td>" + formatLinebreakTarefa + "</td> ";
            Tabela += "<td>" + formatLinebreakTarefaRec + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Fatores Individuais (dos profissionais)</td> ";
            Tabela += "<td>" + formatLinebreakIndividuais + "</td> ";
            Tabela += "<td>" + formatLinebreakIndividuaisRec + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Fatores da Equipe</td> ";
            Tabela += "<td>" + formatLinebreakEquipe + "</td> ";
            Tabela += "<td>" + formatLinebreakEquipeRec + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Fatores do Ambiente de Trabalho</td> ";
            Tabela += "<td>" + formatLinebreakAmbiente + "</td> ";
            Tabela += "<td>" + formatLinebreakAmbienteRec + "</td> ";
            Tabela += "</tr> ";
            Tabela += "<tr> ";
            Tabela += "<td>Fatores Organizacionais e Administrativos</td> ";
            Tabela += "<td>" + formatLinebreakAdministrativos + "</td> ";
            Tabela += "<td>" + formatLinebreakAdministrativosRec + " </ td > ";
            Tabela += "</tr> ";
            Tabela += "</tbody> ";
            Tabela += "</table> ";
        }

        private void DadosMudancas(DataTable dados) {

            string formatLinebreakMudanca = dados.Rows[0]["DS_LONDRES_ANOTACOES"].ToString().Replace("\n", "<br>");

            Tabela += "<table class='tabela' style='width: 100%;'  border='0'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";
            Tabela += "<td class='cabecalho fundocinza' style = 'width:100%; text-align: center;' >FASE 3 - PRINCIPAIS MUDANÇAS IMPLEMENTADAS:</td>";
            Tabela += "</tr>";
            Tabela += " <tr>";
            Tabela += " <td>" + formatLinebreakMudanca + "</td>";
            Tabela += " </tr>";
            Tabela += "</thead></table>";
        }

        // -------------------------------- EQUIPE AVALIADORA --------------------------------
        private void DadosEquipe(DataTable dados)
        {
            string formatLinebreakEquipe = dados.Rows[0]["DS_LONDRES_EQUIPE_AVALIADORA"].ToString().Replace("\n", "<br>");

            Tabela += " <table class='tabela' style='width: 100%;'  border='0'>";
            Tabela += " <tbody>";
            Tabela += " <tr>";
            Tabela += " <td class='cabecalho fundocinza' style = 'width:100%; text-align: center;'>EQUIPE AVALIADORA</td>";
            Tabela += " </tr>";
            Tabela += " <table class='tabela' style='width: 100%;' border='0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td>" + formatLinebreakEquipe + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";
            Tabela += " <hr />";
        }

        // -------------------------------- Rodapé --------------------------------
        private void DadosRodape(DataTable dados)
        {
            Tabela += " <table class='tabela' width='100%'  border='0'>";
            Tabela += " <tbody>";
            Tabela += " <tr>";
            Tabela += " <td></td><td></td>";
            Tabela += " <td style='width: 20%;' align= 'right'>Rio de Janeiro:</td>";
            Tabela += " <td style='width: 20%;'>" + dados.Rows[0]["DT_LONDRES_DATA"].ToString() + "</td>";
            Tabela += " </tr>";
            Tabela += " </tbody>";
            Tabela += " </table>";
            Tabela += " </DIV>";


        }

    }
}