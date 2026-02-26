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
    public partial class Ql_Rel_Londres_Obito : System.Web.UI.Page
    {
        private int uid;
        private int usetor;
        private int uidprocedente;
        private char existeLondres;
        private int EdicaoLondres;
        private int ReturnPegaIdLondres;
        private string cd_estabelecimento_p;
        private string Tabela;

        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo de Ql_Notificacao_Incidente_Lista_Usu como parametro do Grid*/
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
                            " SELECT  PE.ID_NOTIFICACAO,AP.NR_ATENDIMENTO,AP.CD_PESSOA_FISICA" +
                            " ,TO_CHAR(AP.DT_NASCIMENTO , 'DD/MM/YYYY') DT_NASCIMENTO  " +
                            " ,AP.DS_SEXO,AP.DS_IDADE " +
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(AP.CD_PESSOA_FISICA, ''), 1, 280) PACIENTE  " +
                            " ,SUBSTR(OBTER_NOME_SETOR(AP.CD_SETOR_ATENDIMENTO),1,100) DS_SETOR  " +
                            " ,ap.DT_ENTRADA " +
                            " ,to_char(AP.DT_ENTRADA, 'dd/mm/yyyy') DT_INTERNACAO " +
                            " ,to_char(AP.DT_ENTRADA, 'hh24:mi') HR_ENTRADA " +
                            " ,(SELECT S.DS_NOTIFICACAO_SETOR " +
                            "       FROM PERI_NOTIFICACAO_SETOR S " +
                            "       WHERE S.ID_NOTIFICACAO_SETOR = NL.CD_SETOR_NOTIFICADO) CD_SETOR_NOTIFICADO " +                           
                            " ,SUBSTR(OBTER_NOME_PESSOA_FISICA(NVL(AP.CD_MEDICO_RESP,'0'), NULL),1,120) NM_MEDICO_RESP, " +
                            "NL.ID_LONDRES_OBITO, " +
                            "NL.ID_NOTIFICACAO, " +
                            "NL.CD_SETOR_NOTIFICADO, " +
                            //"NL.IE_INICIO_TRATAMENTO, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_INICIO_TRATAMENTO) IE_INICIO_TRATAMENTO ," +
                            //"NL.IE_CIRURGICO_ANESTESICO, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_CIRURGICO_ANESTESICO) IE_CIRURGICO_ANESTESICO ," +
                            //"NL.IE_OPERATÓRIO_IMEDIATO, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_OPERATÓRIO_IMEDIATO) IE_OPERATÓRIO_IMEDIATO ," +
                            //"NL.IE_ATENDIMENTO_EMERGENCIAL, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_ATENDIMENTO_EMERGENCIAL) IE_ATENDIMENTO_EMERGENCIAL ," +
                            "NL.DS_ATENDIMENTO_EMERGENCIAL, " +
                            //"NL.IE_EVITAR_CAUSA, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_EVITAR_CAUSA) IE_EVITAR_CAUSA ," +
                            //"NL.IE_CAUSA_FORAM_TOMADAS, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_CAUSA_FORAM_TOMADAS) IE_CAUSA_FORAM_TOMADAS ," +
                            //"NL.IE_CAUSA_FOSSEM_TOMADAS, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_CAUSA_FOSSEM_TOMADAS) IE_CAUSA_FOSSEM_TOMADAS ," +
                            //"NL.IE_ESPECIFICO_PRONTUARIO, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_ESPECIFICO_PRONTUARIO) IE_ESPECIFICO_PRONTUARIO ," +
                            //"NL.IE_RECONHECIDAS_ANTES, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_RECONHECIDAS_ANTES) IE_RECONHECIDAS_ANTES ," +
                            //"NL.IE_DESENCADEAMENTO_MORTE, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_DESENCADEAMENTO_MORTE) IE_DESENCADEAMENTO_MORTE ," +
                            //"NL.IE_DIAGNÓSTICO_TRATAVEL, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_DIAGNÓSTICO_TRATAVEL) IE_DIAGNÓSTICO_TRATAVEL ," +
                            //"NL.IE_INCONSISTENTE, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_INCONSISTENTE) IE_INCONSISTENTE ," +
                            //"NL.IE_FOI_CONSIDERADA, " +
                            "CASE " +
                            "     WHEN NL.IE_FOI_CONSIDERADA = '1' THEN 'Inconclusiva' " +
                            "     WHEN NL.IE_FOI_CONSIDERADA = '2' THEN 'Insatisfatória' " +
                            "     WHEN NL.IE_FOI_CONSIDERADA = '3' THEN 'Satisfatória' " +                            
                            "     ELSE '' " +
                            "END IE_FOI_CONSIDERADA, " +
                            //"NL.IE_CONSIDERADO, " +
                            "CASE " +
                            "     WHEN NL.IE_CONSIDERADO = '1' THEN 'Justificado' " +
                            "     WHEN NL.IE_CONSIDERADO = '2' THEN 'Inesperado' " +                            
                            "     ELSE '' " +
                            "END IE_CONSIDERADO, " +
                            //"NL.IE_NECROPSIA, " +
                            "PERI_NOTIF_LONDRES_OBITO_SN_F(NL.IE_NECROPSIA) IE_NECROPSIA ," +
                            "NL.DS_LAUDO, " +
                            "NL.DS_OBS, " +
                            "NL.DS_CRONOLOGIA, " +
                            "NL.DS_CRONOLOGIA_CONT, " +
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
                            " AND A.IE_SITUACAO = 'A' " +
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
                    this.EdicaoLondres = Convert.ToInt32(dtdados.Rows[0]["ID_LONDRES_OBITO"].ToString());

                    this.InicializaTabela();
                    this.DadosBasicosMedico(dtdados);
                    this.DadosFaseI(dtdados);
                    this.DadosLaudoObs(dtdados);
                    this.DadosInvestigacao(dtdados);
                    this.DadosFatores(dtdados);
                    this.DadosConclusao(dtdados);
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
            Tabela = "<DIV style='width: 95%;margin: 0 auto;'>";
            Tabela += "<table class='tabela' style='width: 100%;'>";
            Tabela += "<tr>";
            Tabela += "<td style='width:10%;' ><img src= " + "'images/logo_1.png'" + " width= " + "'134px'" + " height= " + "'80px'" + " /></td>";
            Tabela += "<td class='titulo' align='center' style='width: 453px;'><b><u>COMISSÃO DE ANÁLISE E REVISÃO DE ÓBITO</u></b></td>";
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td colspan = '2' class='cabecalho fundocinza' align='center'>Identificação do Paciente</td>";
            Tabela += "</tr>";
            Tabela += "</table>";
        }

        // -------------------------------- Dados Paciente --------------------------------
        private void DadosBasicosMedico(DataTable dados)
        {
            var IdProcedente = Convert.ToString(this.uidprocedente);

            Tabela += " <table class='tabela' width='100%' border='0'>";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;'>Nome:</td> ";
            Tabela += " <td style='width: 38%;' colspan='5'>" + dados.Rows[0]["PACIENTE"].ToString() + "</td> ";
            Tabela += " <td style='width: 13%;'>Prontuário:</td> ";
            Tabela += " <td style='width: 7%;'>&nbsp;</td> ";
            Tabela += " <td style='width: 15%;'>Atendimento</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["NR_ATENDIMENTO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;'>Nascimento:</td> ";
            Tabela += " <td style='width: 10%;'>" + dados.Rows[0]["DT_NASCIMENTO"].ToString() + "</td> ";
            Tabela += " <td style='width: 7%;'>Sexo:</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["DS_SEXO"].ToString() + "</td> ";
            Tabela += " <td style='width: 7%;'>Internação:</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["DT_INTERNACAO"].ToString() + "</td> ";
            Tabela += " <td style='width: 13%;'>Hora:</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["HR_ENTRADA"].ToString() + "</td> ";
            Tabela += " <td style='width: 15%;'>Idade:</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["DS_IDADE"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;'>Óbito:</td> ";
            Tabela += " <td style='width: 10%;'>" + dados.Rows[0]["DT_OBITO"].ToString() + "</td> ";
            Tabela += " <td style='width: 7%;'>Hora:</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["DT_HORA"].ToString() + "</td> ";
            Tabela += " <td style='width: 7%;'>Atestado:</td> ";
            Tabela += " <td style='width: 7%;' colspan = '5'>" + dados.Rows[0]["NR_DECLARACAO"].ToString() + "</td> ";        
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;'>Constatado por:</td> ";
            Tabela += " <td style='width: 38%;' colspan = '5' > " + dados.Rows[0]["NM_MEDICO"].ToString() + " </ td > ";
            Tabela += " <td style='width: 13%;'>CRM:</td> ";
            Tabela += " <td style='width: 7%;'>" + dados.Rows[0]["DS_CRM"].ToString() + "</td> ";
            Tabela += " <td style='width: 15%;'>&nbsp;</td> ";
            Tabela += " <td style='width: 7%;'>&nbsp;</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;' colspan = '2'>Causa básica do Óbito:</td> ";
            Tabela += " <td style='width: 10%;' colspan = '8' > " + dados.Rows[0]["DS_CID_DIR"].ToString() + " </ td > ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;' colspan = '2'>Causas secundárias descritas no atestado:</td> ";
            Tabela += " <td style='width: 10%;' colspan = '8' > " + dados.Rows[0]["CD_CAUSA_SECUNDARIA"].ToString() + " </ td > ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;' colspan='2'>Setor da ocorrência do Óbito:</td> ";
            Tabela += " <td style='width: 10%;' colspan='8'>" + dados.Rows[0]["DS_SETOR_OBITO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;' colspan = '2'>Diagnóstico de Internação:</td> ";
            Tabela += " <td style='width: 10%;' colspan = '6' > " + dados.Rows[0]["DS_DIAGNOSTICO"].ToString() + " </ td > ";
            Tabela += " <td style='width: 15%;'>CID:&nbsp;</td> ";
            Tabela += " <td style='width: 7%;'>&nbsp;</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 40.3312%;' colspan = '2'>Diagnósticos secundários:</td> ";
            Tabela += " <td style='width: 10%;' colspan = '6' > &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;</ td > ";
            Tabela += " <td style='width: 15%;'>Notificação:</td> ";
            Tabela += " <td style='width: 7%;'><b><u>" + IdProcedente + "</b></u></td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";
        }
        private void DadosFaseI(DataTable dados)
        {
            Tabela += "<table class='tabela' style='width: 100%;'  border='0'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";
            Tabela += "<td class='cabecalho fundocinza' style = 'width:100%; text-align: center;' colspan = '3'>Fase I – Relatório de verificação de óbitos</td>";
            Tabela += "</tr>";
            Tabela += " <table class='tabela' style='width: 100%;' border='0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td>O Óbito se deu antes do início do tratamento?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_INICIO_TRATAMENTO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>O Óbito ocorreu durante ato cirúrgico ou anestésico?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_CIRURGICO_ANESTESICO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>O Óbito ocorreu no pós operatório imediato?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_OPERATÓRIO_IMEDIATO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>Foi solicitada avaliação ou parecer do paciente para o atendimento emergencial?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_ATENDIMENTO_EMERGENCIAL"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";

            Tabela += " <table class='tabela' style='width: 100%;' border='0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 17%;'><span class='auto - style1'>Se sim. Qual(is):</span></td> ";
            Tabela += " <td width='*'>" + dados.Rows[0]["DS_ATENDIMENTO_EMERGENCIAL"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";

            Tabela += " <table class='tabela' style='width: 100%; ' border='0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td width='85%'>Houve dificuldade de acesso ou ausência de medidas para evitar a causa??</td> ";
            Tabela += " <td  width='*'  align= 'right'>" + dados.Rows[0]["IE_EVITAR_CAUSA"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>As medidas para evitar a causa foram tomadas?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_CAUSA_FORAM_TOMADAS"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>A família quis que medidas para evitar a causa fossem tomadas?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_CAUSA_FOSSEM_TOMADAS"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>Se não. Houve registro específico no prontuário?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_ESPECIFICO_PRONTUARIO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>Há probabilidade que manifestações da causa pudessem ter sido reconhecidas antes?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_RECONHECIDAS_ANTES"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>As manifestações da causa foram reconhecidas / comunicadas com evidência do desencadeamento da morte?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_DESENCADEAMENTO_MORTE"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>O diagnóstico era tratável?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_DIAGNÓSTICO_TRATAVEL"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>O relato no prontuário da assistência ao óbito estava inconsistente?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_INCONSISTENTE"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>A assistência ao paciente, quando ocorrido o óbito foi considerada:</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_FOI_CONSIDERADA"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>O Óbito foi considerado</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_CONSIDERADO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>Encaminhado para necropsia?</td> ";
            Tabela += " <td align= 'right'>" + dados.Rows[0]["IE_NECROPSIA"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";
        }

        private void DadosLaudoObs(DataTable dados)
        {
            Tabela += " <tr> ";
            Tabela += " </tr> ";
            Tabela += " <table class='tabela' style='width: 100%;' border='0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 15%;'>Laudo</td> ";
            Tabela += " <td width='*'>" + dados.Rows[0]["DS_LAUDO"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " <tr> ";
            Tabela += " <td>Observações</td> ";
            Tabela += " <td>" + dados.Rows[0]["DS_OBS"].ToString() + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";
        }

        private void DadosInvestigacao(DataTable dados) {

            string formatLinebreakCronologia        = dados.Rows[0]["DS_CRONOLOGIA"].ToString().Replace("\n", "<br>");
            string formatLinebreakCronologiaCont    = dados.Rows[0]["DS_CRONOLOGIA_CONT"].ToString().Replace("\n", "<br>");
            string formatLinebreakAspectos          = dados.Rows[0]["DS_ASPECTOS"].ToString().Replace("\n", "<br>");

            Tabela += "<table class='tabela' style='width: 100%;'  border='1'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";
            Tabela += "<td class='cabecalho fundocinza' style = 'width:100%; text-align: center;' colspan = '2'>Fase II - Investigação</td>";
            Tabela += "</tr>";
            Tabela += " <table class='tabela' style='width: 100%;' border='1'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td style='width: 20%;'>Cronologia do evento</td> ";
            Tabela += " <td width='*'>" + formatLinebreakCronologia + "</td> ";
            Tabela += " </tr> ";

            if (dados.Rows[0]["DS_CRONOLOGIA_CONT"].ToString() != string.Empty)
            {
                Tabela += " <tr> ";
                Tabela += " <td>Cronologia do evento Cont.</td> ";
                Tabela += " <td>" + formatLinebreakCronologiaCont + "</td> ";
                Tabela += " </tr> ";
            }

            Tabela += " <tr> ";
            Tabela += " <td>Aspectos Relevantes</td> ";
            Tabela += " <td>" + formatLinebreakAspectos + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";
        }


        // -------------------------------- Fase III - Identificação dos fatores contribuintes --------------------------------
        private void DadosFatores(DataTable dados)
        {            
            string formatLinebreakPaciente          = dados.Rows[0]["DS_FAT_PACIENTE"].ToString().Replace("\n", "<br>");
            string formatLinebreakPacienteRec       = dados.Rows[0]["DS_FAT_PACIENTE_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakTarefa            = dados.Rows[0]["DS_FAT_TAREFA"].ToString().Replace("\n", "<br>");
            string formatLinebreakTarefaRec         = dados.Rows[0]["DS_FAT_TAREFA_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakIndividuais       = dados.Rows[0]["DS_FAT_INDIVIDUAIS"].ToString().Replace("\n", "<br>");
            string formatLinebreakIndividuaisRec    = dados.Rows[0]["DS_FAT_INDIVIDUAIS_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakEquipe            = dados.Rows[0]["DS_FAT_EQUIPE"].ToString().Replace("\n", "<br>");
            string formatLinebreakEquipeRec         = dados.Rows[0]["DS_FAT_EQUIPE_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakAmbiente          = dados.Rows[0]["DS_FAT_AMBIENTE_TRAB"].ToString().Replace("\n", "<br>");
            string formatLinebreakAmbienteRec       = dados.Rows[0]["DS_FAT_AMBIENTE_TRAB_REC"].ToString().Replace("\n", "<br>");
            string formatLinebreakAdministrativos   = dados.Rows[0]["DS_FAT_ORGANIZACIONAIS"].ToString().Replace("\n", "<br>");
            string formatLinebreakAdministrativosRec = dados.Rows[0]["DS_FAT_ORGANIZACIONAIS_REC"].ToString().Replace("\n", "<br>");

            Tabela += " <table class='tabela' style = 'width: 100%;' border = '1'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";
            Tabela += " <td class='cabecalho fundocinza' style = 'width: 60%;font-size: 90%;'>FASE III - IDENTIFICAÇÃO O DOS FATORES CONTRIBUINTES</td> ";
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

        // -------------------------------- FASE IV - PRINCIPAIS MUDANÇAS IMPLEMENTADAS --------------------------------
        private void DadosConclusao(DataTable dados) {
            string formatLinebreakMudanca = dados.Rows[0]["DS_MUDANCAS"].ToString().Replace("\n", "<br>");

            Tabela += "<table class='tabela' style='width: 100%;'  border='0'>";
            Tabela += "<tbody>";
            Tabela += "<tr>";
            Tabela += "<td class='cabecalho fundocinza' style = 'width:100%; text-align: center;'>Fase III - Principais mudanças implementadas</td>";
            Tabela += "</tr>";
            Tabela += " <table class='tabela' style='width: 100%;' border='0'> ";
            Tabela += " <tbody> ";
            Tabela += " <tr> ";            
            Tabela += " <td>" + formatLinebreakMudanca + "</td> ";
            Tabela += " </tr> ";
            Tabela += " </tbody> ";
            Tabela += " </table> ";
        }

        // -------------------------------- EQUIPE AVALIADORA --------------------------------
        private void DadosEquipe(DataTable dados)
        {
            string formatLinebreakEquipe = dados.Rows[0]["DS_AVALIADORA"].ToString().Replace("\n", "<br>");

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
            Tabela += " <td style='width: 20%;'>" + dados.Rows[0]["DT_PROT_LOND_O"].ToString() + "</td>";            
            Tabela += " </tr>";
            Tabela += " </tbody>";
            Tabela += " </table>";
            Tabela += " </DIV>";


        }
    }
}