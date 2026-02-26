using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QL_Notificacao
{
    public partial class Ql_Notificacao_Relatorio : System.Web.UI.Page
    {
        private int IdNotificacao_p;
        private string Tabela;
        private string SetorNotificado;
        private string Data;
        private string SetorNotificante;
        private string DescricaoIncidente;
        private string Turno;
        private string DescricaoCorrecao;
        private string NroAtendimento;
        private string NomePaciente;
        private string SetorPaciente;
        private string ResultadoMaterial;
        private string Material;
        private string ResultadoEquipamento;
        private string Equipamento;
        private string ResultadoMedicamento;
        private string Medicamento;
        private string NomeNotificante;
        private string EmailNotificante;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                if (Request.QueryString["Id_Notificacao"] != string.Empty)
                {
                    this.IdNotificacao_p = Convert.ToInt32(Request.QueryString["Id_Notificacao"]);                    
                    this.Carrega_Dados();
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_Menu.aspx')", true);
                }
            }            
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ql_Notificacao_GestaoQualidade.aspx')", true);
            }
        } 

        private void Carrega_Dados()
        {
            OleDbConnection connOracle = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                connOracle.Open();

                string sql = " SELECT * FROM ( " +
                            " SELECT DISTINCT A.ID_NOTIFICACAO, A.NR_ATENDIMENTO, " +
                            " DENSE_RANK() OVER (PARTITION BY PIN.ID_ITEM_DE_NOTIFICACAO ORDER BY DECODE ( IE_RESPOSTA, 'S', 1, 2 )) NR_RANK," +
                            " TO_CHAR(A.DT_INCIDENTE_EVENTO, 'DD/MM/YYYY') DT_DATA_INCIDENTE, " +
                            " (select SUBSTR(OBTER_NOME_SETOR(AP.CD_SETOR_ATENDIMENTO),1,100) " +
                            "         from ATENDIMENTO_PACIENTE_V   AP " +
                            "         where 1=1 " +
                            "         AND AP.NR_ATENDIMENTO = A.NR_ATENDIMENTO " +
                            " ) DS_SETOR, " +
                            "(select obter_nome_paciente(A.nr_atendimento)  " +  
                            "        from atendimento_paciente  " +  
                            "        where nr_atendimento = A.nr_atendimento)   DS_NOME, " +  
                            " PERI_CONCAT_CHAR_F(' - ', " +
                            "   decode(A.Cd_Gq_Setor_1 " +
                            "           ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       CD_SETOR_NOTIFICADO_1) " +
                            "           ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       CD_SETOR_NOTIFICADO_1) " +
                            "           ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       A.Cd_Gq_Setor_1)), " +
                            "   decode(A.Cd_Gq_Setor_2 " +
                            "           ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       CD_SETOR_NOTIFICADO_2) " +
                            "           ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       CD_SETOR_NOTIFICADO_2)  " +
                            "           ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       A.Cd_Gq_Setor_2)), " +
                            "   decode(A.Cd_Gq_Setor_3 " +
                            "           ,'',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       CD_SETOR_NOTIFICADO_3) " +
                            "           ,'-1',(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       CD_SETOR_NOTIFICADO_3) " +
                            "           ,(SELECT C.DS_NOTIFICACAO_SETOR " +
                            "                       FROM PERI_NOTIFICACAO_SETOR C " +
                            "                       WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "                       A.Cd_Gq_Setor_3))  " +
                            "   ) CD_SETOR_NOTIFICADO " +
                            " , (SELECT C.DS_NOTIFICACAO_SETOR " +
                            "           FROM PERI_NOTIFICACAO_SETOR C " +
                            "           WHERE C.ID_NOTIFICACAO_SETOR = " +
                            "           A.CD_SETOR_NOTIFICANTE) CD_SETOR_NOTIFICANTE, " +
                            " PNI.ID_ITEM_DE_NOTIFICACAO,PNI.IE_RESPOSTA, " +
                            " DECODE(PNI.IE_RESPOSTA, 'S', '(X)', '(   )') RESULTADO, " +
                            " PIN.ds_item_de_notificacao RESPOSTA, " +                            
                            " DECODE ( PIN.ID_ITEM_DE_NOTIFICACAO  " +
                            "             ,  9 " +
                            "             ,  PIN.ds_item_de_notificacao || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )') " +
                            "                || " +
                            "                LEAD (PIN.DS_ITEM_DE_NOTIFICACAO, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)   " +
                            "                || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)  " +                            
                            "             ,  14 " +
                            "             ,  PIN.ds_item_de_notificacao || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )') " +
                            "                || " +
                            "                LEAD (PIN.DS_ITEM_DE_NOTIFICACAO, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)    " +
                            "                || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO) 	 " +
                            "				|| ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 3) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 3) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO) " +
                            "				|| ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 4) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 4) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)  " +
                            "				|| ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 5) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 5) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO) " +                            
                            "             ,  22 " +
                            "             ,  PIN.ds_item_de_notificacao || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )') " +
                            "                || " +
                            "                LEAD (PIN.DS_ITEM_DE_NOTIFICACAO, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)    " +
                            "                || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO) 	 " +  
                            "             ,  33 " +
                            "             ,  PIN.ds_item_de_notificacao || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )') " +
                            "                || " +
                            "                LEAD (PIN.DS_ITEM_DE_NOTIFICACAO, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)   " +
                            "                || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)  " +    
                            "             ,  42 " +
                            "             ,  PIN.ds_item_de_notificacao || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )') " +
                            "                || " +
                            "                LEAD (PIN.DS_ITEM_DE_NOTIFICACAO, 1) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)  " +
                            "                || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 2) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)   " +
                            "                || ' - ' || " +
                            "                DECODE(LEAD (PNI.IE_RESPOSTA, 3) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO),'S', '(X)', '(   )')  " +
                            "                || " +
                            "                LEAD (PIN.ds_item_de_notificacao, 3) OVER (PARTITION BY A.ID_NOTIFICACAO ORDER BY A.ID_NOTIFICACAO)  " +
                            "             ,  PIN.ds_item_de_notificacao 	 " +
                            "						 ) ds_notificacao, " +
                            " PNI.DS_ESPECIFICAR, " +
                            " A.DS_DESCRICAO_EVENTO,A.DS_CORRECAO_IMEDIATA, " +
                            " DECODE(A.IE_MATERIAL_SANEANTE, 'S', '(X)', '(   )') RMATERIAL, " +
                            " DECODE(A.IE_MATERIAL_SANEANTE,'S','Material/Produto/Saneante','Material/Produto/Saneante') MATERIAL, " +
                            " DECODE(A.IE_EQUIP_MEDICO, 'S', '(X)', '(   )') REQUIPAMENTO, " +
                            " DECODE(A.IE_EQUIP_MEDICO,'S','Equipamento Médico','Equipamento Médico') EQUIPAMENTO, " +
                            " DECODE(A.IE_MEDICAMENTO, 'S', '(X)', '(   )') RMEDICAMENTO, " +
                            " DECODE(A.IE_MEDICAMENTO,'S','Medicamento','Medicamento') MEDICAMENTO, " +
                            " A.DS_NOME_NOTIFICANTE,A.DS_EMAIL_NOTIFICANTE, " +
                            " A.CD_TURNO " +
                            " FROM   PERI_NOTIFICACAO A, " + 
                            " PERI_NOTIFICACAO_ITENS PNI, " +
                            " PERI_ITEM_DE_NOTIFICACAO PIN " +                            
                            " WHERE  (1=1) " +
                            " AND    A.IE_SITUACAO = 'A' " +                            
                            " AND    A.ID_NOTIFICACAO = PNI.ID_NOTIFICACAO " +
                            " AND    PNI.ID_ITEM_DE_NOTIFICACAO = PIN.ID_ITEM_DE_NOTIFICACAO " +
                            " AND    A.ID_NOTIFICACAO = " + IdNotificacao_p + " " +                            
                            " ORDER BY  DS_NOTIFICACAO " +
                            " ) WHERE NR_RANK = 1 " + 
                            " AND ID_ITEM_DE_NOTIFICACAO NOT IN ('10','11','15','16','17','18','19','23','24','34','35','43','44','45','37','47','48','49') ";

                OleDbCommand comm = new OleDbCommand(sql, connOracle);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                string ResultadoLado1 = "" ;
                string ResultadoLado2 = "";
                string NotificacaoLado1 = "";
                string NotificacaoLado2 = "";
                
                if (dtdados.Rows.Count > 0)
                {
                    InicializaTabela(); 
                    for (int i_evento = 0; i_evento < 16; i_evento++)
                    {
                        int LadoDireito = i_evento + 16;
                                                 
                         if (LadoDireito == 31){         // Não tendo dados, coloca em branco para não dá erro.              
                             ResultadoLado2 = "";
                             NotificacaoLado2 = "";
                        }
                        else {
                             ResultadoLado2 = dtdados.Rows[i_evento + 16]["RESULTADO"].ToString();
                             NotificacaoLado2 = dtdados.Rows[i_evento + 16]["ds_notificacao"].ToString() + " " + dtdados.Rows[i_evento + 16]["DS_ESPECIFICAR"].ToString();
                             
                             string Incidente2 = dtdados.Rows[i_evento + 16]["ID_ITEM_DE_NOTIFICACAO"].ToString();
                        }
                        
                        ResultadoLado1 = dtdados.Rows[i_evento]["RESULTADO"].ToString();
                        NotificacaoLado1 = dtdados.Rows[i_evento]["ds_notificacao"].ToString() + " " + dtdados.Rows[i_evento]["DS_ESPECIFICAR"].ToString();
                        
                        string Incidente = dtdados.Rows[i_evento]["ID_ITEM_DE_NOTIFICACAO"].ToString();                        
                        
                        // Descricao do Incidente
                        Data = dtdados.Rows[i_evento]["DT_DATA_INCIDENTE"].ToString();
                        SetorNotificado = dtdados.Rows[i_evento]["CD_SETOR_NOTIFICADO"].ToString();
                        SetorNotificante = dtdados.Rows[i_evento]["CD_SETOR_NOTIFICANTE"].ToString();
                        
                        if (dtdados.Rows[0]["CD_TURNO"].ToString() == "1")
                        {
                            Turno = "Diurno";
                        }
                        else if (dtdados.Rows[0]["CD_TURNO"].ToString() == "2")
                        {
                            Turno = "Noturno";
                        }

                        DescricaoIncidente = dtdados.Rows[i_evento]["DS_DESCRICAO_EVENTO"].ToString();
                        DescricaoCorrecao = dtdados.Rows[i_evento]["DS_CORRECAO_IMEDIATA"].ToString();                        
                        NroAtendimento = dtdados.Rows[i_evento]["NR_ATENDIMENTO"].ToString();
                        NomePaciente = dtdados.Rows[i_evento]["DS_NOME"].ToString();
                        SetorPaciente = dtdados.Rows[i_evento]["DS_SETOR"].ToString();
                        ResultadoMaterial = dtdados.Rows[i_evento]["RMATERIAL"].ToString();
                        Material = dtdados.Rows[i_evento]["MATERIAL"].ToString();
                        ResultadoEquipamento = dtdados.Rows[i_evento]["REQUIPAMENTO"].ToString();
                        Equipamento = dtdados.Rows[i_evento]["EQUIPAMENTO"].ToString();
                        ResultadoMedicamento = dtdados.Rows[i_evento]["RMEDICAMENTO"].ToString();
                        Medicamento = dtdados.Rows[i_evento]["MEDICAMENTO"].ToString();
                        NomeNotificante = dtdados.Rows[i_evento]["DS_NOME_NOTIFICANTE"].ToString();
                        EmailNotificante = dtdados.Rows[i_evento]["DS_EMAIL_NOTIFICANTE"].ToString();

                        ExibeEvento(ResultadoLado1, ResultadoLado2, NotificacaoLado1, NotificacaoLado2);                        
                    }

                    Tabela += "</tbody></table>";   // Fecha ExibeEvento
                    ExibeDescricao(Data, SetorNotificante, SetorNotificado, Turno, DescricaoIncidente, DescricaoCorrecao);
                    ExibeDados(NroAtendimento, NomePaciente, SetorPaciente);
                    ExibeDesvioQualidade(ResultadoMaterial, Material, ResultadoEquipamento, Equipamento, ResultadoMedicamento, Medicamento);
                    ExibeNotificante(NomeNotificante, EmailNotificante);

                    Tabela += "</tfoot>";       //Finaliza
                    this.li_relatorio.Text = Tabela;    
                }


            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados!", Ex.ToString());
            }
            finally
            {
                if (connOracle.State != ConnectionState.Closed)
                {
                    connOracle.Close();
                }
            }
        }

        private void InicializaTabela()
        {
            Tabela = "<table class='tabela'>";
            //Tabela += "<thead><tr><td colspan = '2' class='titulo' align='center'><b><u>FORMULÁRIO PARA NOTIFICAÇÃO DE INCIDENTE OU EVENTOS</u></b></td></tr>";

            Tabela += "<tr>";
            Tabela += "<thead><td ><img src= " + "'images/logo_1.png'" + " width= " + "'134px'" + " height= " + "'80px'" + " /></td>";            
            Tabela += "<td class='titulo' align='center'><b><u>FORMULÁRIO PARA NOTIFICAÇÃO DE INCIDENTE OU EVENTOS</u></b></td>";
            Tabela += "</tr>";

            Tabela += "<tr><td> </td></tr><tr>";
            Tabela += "<td colspan = '2' class='cabecalho fundocinza' align='center'><b>Tipo de Incidente /  Evento</b></td>";
            Tabela += "</tr><tr><td></td></tr>";
            Tabela += "</thead>";
            Tabela += "</table>";
            Tabela += "<tbody><table class='tabela'>";
        }
                            
        private void ExibeEvento(String ResultadoLado1, String ResultadoLado2, String NotificacaoLado1, String NotificacaoLado2)
        {            
            Tabela += "<tr>";
            Tabela += "<td width = '50%' class='detalhe'>" + ResultadoLado1 + " " + NotificacaoLado1 + "</td>";
            Tabela += "<td width = '50%' class='detalhe'>" + ResultadoLado2 + " " + NotificacaoLado2 + "</td>";
            Tabela += "</tr>";            
        }

        private void ExibeDescricao(String Data, String SetorNotificante, String SetorNotificado, String Turno, String DescricaoIncidente, String DescricaoCorrecao)
        {
            Tabela += "</table><table class='tabela'><thead>";
            Tabela += "<tr><td colspan = '3' class='cabecalho fundocinza' align='center'><b>Local do Incidente / Evento</b></td></thead></tr>";
            Tabela += "<tr>";
            Tabela += "<td width = '13%' align= 'left' class='detalhe'>Data: " + Data + "</td>";           
            Tabela += "<td width = '38%' class='detalhe'>Setor Notificante: " + SetorNotificante + "</td>";
            Tabela += "<td width = '35%' class='detalhe'>Setor Notificado: " + SetorNotificado + "</td>";            
            Tabela += "</tr>";
            Tabela += "<tr>";
            Tabela += "<td width = '22%' align= 'left' class='detalhe'>Ocorrido em: " + Turno + "</td>";
            Tabela += "</tr>";
            Tabela += "</thead></table>";    
            // Descrição texto
            Tabela += "<table class='tabela'><thead>";
            Tabela += "<tr><td colspan = '3' class='cabecalho fundocinza' align='center'><b>Descrição</b></td></thead></tr>";            
            Tabela += "<tr>";
            Tabela += "<td class='detalhe2'>" + DescricaoIncidente + "</td>";
            Tabela += "</tr>";
            Tabela += "</thead></table>";    
            // Descrição Correção
            Tabela += "<table class='tabela'><thead>";
            Tabela += "<tr><td colspan = '3' class='cabecalho fundocinza' align='center'><b>Foi realizada uma medida de correção Imediata?</b></td></thead></tr>";
            Tabela += "<tr>";
            Tabela += "<td class='detalhe2'>" + DescricaoCorrecao + "</td>";
            Tabela += "</tr>";
            Tabela += "</thead></table>";    
            
        }

        private void ExibeDados(String NroAtendimento, String NomePaciente, String SetorPaciente)
        {            
            Tabela += "<table class='tabela'><thead>";
            Tabela += "<tr><td colspan = '3' class='cabecalho fundocinza' align='center'><b>Dados do Paciente</b></td></thead></tr>";
            Tabela += "<tr>";
            Tabela += "<td width = '23.3%' align= 'left' class='detalhe'>Nº Atendimento: " + NroAtendimento + "</td>";
            Tabela += "<td width = '43.3%' class='detalhe'>Nome: " + NomePaciente + "</td>";
            Tabela += "<td width = '33.3%' class='detalhe'>Internação: " + SetorPaciente + "</td>";
            Tabela += "</tr>";
            Tabela += "</thead></table>";    
        }

        private void ExibeDesvioQualidade(String ResultadoMaterial, String Material, String ResultadoEquipamento, String Equipamento, String ResultadoMedicamento, String Medicamento)
        {            
            Tabela += "<table class='tabela'><thead>";
            Tabela += "<tr><td colspan = '3' class='cabecalho fundocinza' align='center'><b>Notificação de Desvio de Qualidade</b></td></thead></tr>";
            Tabela += "<tr>";
            Tabela += "<td width = '33.3%' align= 'left' class='detalhe'>" + ResultadoMaterial + " " + Material + "</td>";
            Tabela += "<td width = '33.3%' class='detalhe'>" + ResultadoEquipamento + " " + Equipamento + "</td>";
            Tabela += "<td width = '33.3%' class='detalhe'>" + ResultadoMedicamento + " " + Medicamento + "</td>";
            Tabela += "</tr>";
            Tabela += "</thead></table>";    
        }

        private void ExibeNotificante(String NomeNotificante, String EmailNotificante)
        {
            Tabela += "<table class='tabela'><thead>";
            Tabela += "<tr><td colspan = '3' class='cabecalho fundocinza' align='center'><b>Nome e E-Mail do Notificante</b></td></thead></tr>";
            Tabela += "<tr>";
            Tabela += "<td width = '50%' align= 'left' class='detalhe'>Nome: " + NomeNotificante + "</td>";
            Tabela += "<td width = '50%' class='detalhe'>E-Mail: " + EmailNotificante + "</td>";            
            Tabela += "</tr>";
            Tabela += "</thead></table>";    
        }
       
    } //Fim class
} //Fim namespace