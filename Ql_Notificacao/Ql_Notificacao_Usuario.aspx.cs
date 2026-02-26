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
    public partial class Ql_Notificacao_Usuario : System.Web.UI.Page
    {
        private int uid;
        private int cd_estabelecimento_p;        
        private string Ds_Setores;
        string Mensagem = "";


        protected void Page_Load(object sender, EventArgs e)
        {
            /* Recebendo como parametro*/            
            this.cd_estabelecimento_p = Convert.ToInt32(Session["cd_estabelecimento"]);

            if (((Usuario)Session["Usuario"]) != null)
            {
                if (Request.QueryString["id"] != string.Empty)
                {
                    // Vem do grid caso exista
                    this.uid = Convert.ToInt32(Request.QueryString["id"]);
                }
                else
                {
                    this.uid = -1;
                }

                /* Para carregar o grid somente na primeira vez que a página for carregada */
                if (!this.IsPostBack)
                {
                    this.CarregaComboSetor();                    

                    if (uid == -1)
                    {
                        CarregaComboNivelPermissao();
                        this.bt_enviar.Text = "Cadastrar";
                    }
                    else
                    {
                        CarregaComboNivelPermissao();
                        this.CarregaDadosEdicao(uid);
                        this.bt_enviar.Text = "Alterar";
                    }

                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "redirect", "window.parent.location('Ag_Visitante_Menu.aspx')", true);
            }
        }

        private void CarregaDadosEdicao(int uid)
        {

            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();
                /* Seleciona da tabela principal */
                string sql = " SELECT A.ID_LOGIN, A.DS_LOGIN, A.DS_NOME,  A.DS_EMAIL, A.IE_NIVEL_PERMISSAO " +
                             " FROM PERI_QL_LISTMEDICO_LOGIN A" +
                             " WHERE  A.ID_LOGIN = " + this.uid;

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    tx_nome.Text = dtdados.Rows[0]["ds_nome"].ToString();
                    tx_login.Text = dtdados.Rows[0]["ds_login"].ToString();
                    tx_email.Text = dtdados.Rows[0]["ds_email"].ToString();
                    dl_permissao.SelectedIndex = dl_permissao.Items.IndexOf(dl_permissao.Items.FindByValue(dtdados.Rows[0]["ie_nivel_permissao"].ToString()));
                    this.tx_nome.Focus();
                }
                else
                {
                }

                /* Inserir dentro do listbox os que existem na Unidade*/
                string sql1 = " select x.id_notificacao_setor from PERI_NOTIFICACAO_USU_SETOR X " +
                              " where 1=1 " +
                              " and x.ie_situacao = 'A' " +
                              " and x.cd_estabelecimento = " + cd_estabelecimento_p +
                              " AND x.fk_id_login = " + this.uid;
                              //" and x.ds_login = '" + dtdados.Rows[0]["ds_login"].ToString()  + "'";


                OleDbCommand comm1 = new OleDbCommand(sql1, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm1);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                if (dtdados1.Rows.Count > 0)
                {                     
                    for (int i = 0; i < dtdados1.Rows.Count; i++)
                    {
                        foreach (ListItem li in dl_setores.Items)
                        {
                            if (li.Value.Trim().ToString() == dtdados1.Rows[i]["id_notificacao_setor"].ToString())
                            {
                                li.Selected = true;
                                Ds_Setores = Ds_Setores + li.Text.Trim().ToString() + ",";
                            }
                        }
                        
                    }
                    this.tx_setores.Text = Ds_Setores.Substring(0, Ds_Setores.Length - 1);
                }

                //this.tx_setores.Text = Ds_Setores.Substring(0, Ds_Setores.Length - 1);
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

        private void CarregaComboNivelPermissao()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();
                string sql = "SELECT 1 cd_nivel_permissao, 'Gestor' ds_nivel_permissao FROM DUAL " +
                             "UNION ALL " +
                             "SELECT 2 cd_nivel_permissao, 'Operacional' ds_nivel_permissao FROM DUAL " +
                             "UNION ALL " +
                             "SELECT 3 cd_nivel_permissao, 'Assistente da Qualidade' ds_nivel_permissao FROM DUAL ";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                /* Criar nova linha com a estrutura da tabela (2 colunas) */
                DataRow dr = dtdados.NewRow();
                dr[0] = -1;
                dr[1] = "Selecione";

                /* Adiciona linha na posição 0 da tabela e desta forma o 'Selecione' fica como primeira opção */
                dtdados.Rows.InsertAt(dr, 0);

                this.dl_permissao.DataSource = dtdados;
                this.dl_permissao.DataTextField = "ds_nivel_permissao";
                this.dl_permissao.DataValueField = "cd_nivel_permissao";
                this.dl_permissao.DataBind();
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

        //protected void bt_enviar_Click(object sender, EventArgs e)
        //{

        //    /*
        //     * 1 - verificar se existe em PERI_QL_LISTMEDICO_LOGIN
        //     * 2 - se não existir , fazer o IncluirUsuario
        //     *      INSERT INTO PERI_QL_LISTMEDICO_LOGIN
        //     *      GravaSetorUsuario	
        //     *          INSERT INTO PERI_NOTIFICACAO_USU_SETOR	
        //     *          Insert into PERI_NOTIFICACAO_GESTORES
        //     *  3- se existir
        //     *  


        //    if (this.ValidaForm()) //possui ou não campo informado
        //    {

        //        var existeusuario = this.uid;

        //        /* Incluir usuario  nas tabelas auxiliares 
        //         * caso esteja cadastrado em PERI_QL_LISTMEDICO_LOGIN
        //         */
        //        //this.IncluirUsuTabAux(); 


        //        if (this.ValidaLogin())
        //        {                    
        //            if (this.uid == -1) //Novo Usuário
        //            {
        //               //this.IncluirUsuario();
        //            }
        //            else
        //            {
        //                //this.AtualizarUsuario();
        //            }
                   
        //        }
        //        else
        //        {
        //            UtilClasse.Mensagem(this, "Login já cadastrado!", null);
        //            this.tx_login.Focus();
        //        }
        //    }
        //    else
        //    {                
        //        UtilClasse.Mensagem(this, "" + Mensagem + "", string.Empty);                
        //        this.dl_permissao.Focus();
        //    }
        //}

        protected void bt_enviar_Click(object sender, EventArgs e)
        {
            if (this.ValidaForm())
            {
                if (this.ValidaLogin())
                {                    
                        if (this.uid == -1)
                        {
                            this.IncluirUsuario();
                        }
                        else
                        {
                            this.AtualizarUsuario();
                        }                    
                }
                else
                {
                    UtilClasse.Mensagem(this, "Login já cadastrado para essa unidade!", null);
                    this.tx_login.Focus();
                }
            }
            else
            {
                UtilClasse.Mensagem(this, "" + Mensagem + "", string.Empty);
                this.dl_permissao.Focus();
            }
        }

        private bool ValidaForm()
        {
            bool ResultadoValida = true;

            if (tx_nome.Text.Trim() == string.Empty)
                ResultadoValida = false;

            if (tx_login.Text.Trim() == string.Empty)
                ResultadoValida = false;

            if (dl_permissao.SelectedIndex == 0)
                ResultadoValida = false;

            Mensagem = "Formulário possui campo não informado!";

            /* Verifica Quantidade Limitada de Setores */
            SetorLimite = true;
            ValidaSetor();
            if (SetorLimite == false)
            {
                ResultadoValida = false;
                Mensagem = "Máximo permitido na seleção, 4 setores!";            
            }

            return ResultadoValida;
        }

        private bool ValidaLogin()
        {

            /* Sem verificação */
            //bool ResultadoValida = true;
            //return ResultadoValida;

            bool ResultadoValida = true;

            if (this.uid == -1)
            {
                OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
                try
                {
                    conn.Open();

                    /*---------------------- verifica se login já cadastrado quando é novo usuario -----------------*/
                    string sql0 = "SELECT DS_LOGIN FROM PERI_QL_LISTMEDICO_LOGIN WHERE DS_LOGIN = '" +
                                  Convert.ToString(this.tx_login.Text.Trim()) + "' " +
                                  " AND IE_SITUACAO = 'A'" +
                                  " and cd_estabelecimento = " + cd_estabelecimento_p + "";
                    OleDbCommand comm0 = new OleDbCommand(sql0, conn);
                    comm0.ExecuteNonQuery();
                    OleDbDataAdapter msda0 = new OleDbDataAdapter(comm0);
                    DataTable dtdados0 = new DataTable();
                    msda0.Fill(dtdados0);

                    if (dtdados0.Rows.Count > 0)
                    {
                        ResultadoValida = false;
                    }
                    else
                    {
                        ResultadoValida = true;
                    }
                }
                catch (Exception Ex)
                {
                    UtilClasse.Mensagem(this, "Erro ao validar Login já existente!", Ex.ToString());
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }
                }
            }
            return ResultadoValida;
        }

        private bool IncluirUsuTabAux()
        {

            bool ResultadoIncluirUsuTabAux = true;

            if (this.uid == -1)
            {
                OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
                try
                {
                    conn.Open();

                    /*---------------------- verifica se login já cadastrado quando é novo usuario -----------------*/
                    string sql0 = "SELECT ID_LOGIN,DS_LOGIN FROM PERI_QL_LISTMEDICO_LOGIN WHERE DS_LOGIN = '" +
                                  Convert.ToString(this.tx_login.Text.Trim()) + "' " +
                                  "AND IE_SITUACAO = 'A'";
                    OleDbCommand comm0 = new OleDbCommand(sql0, conn);
                    comm0.ExecuteNonQuery();
                    OleDbDataAdapter msda0 = new OleDbDataAdapter(comm0);
                    DataTable dtdados0 = new DataTable();
                    msda0.Fill(dtdados0);

                    if (dtdados0.Rows.Count > 0)
                    {

                        IdUsuarioExistente = Convert.ToInt32(dtdados0.Rows[0]["ID_LOGIN"]);

                        /* -- Pegar Setores Clicados --*/
                        string ListaSetor = null;
                        string ListaSetorDesc = null;

                        for (int i = dl_setores.Items.Count - 1; i >= 0; i--)
                        {
                            if (dl_setores.Items[i].Selected == true)
                            {
                                ListaSetor += "," + dl_setores.Items[i].Value.ToString();
                                ListaSetorDesc += "," + dl_setores.Items[i].Text.ToString();
                            }
                        }
                        ListaSetor = ListaSetor.Substring(1, ListaSetor.Length - 1);
                        ListaSetorDesc = ListaSetorDesc.Substring(1, ListaSetorDesc.Length - 1);
                        string[] setores = ListaSetor.Split(new Char[] { ',' });
                        string[] setoresDesc = ListaSetorDesc.Split(new Char[] { ',' });

                        string setor_1 = null;
                        string setor_2 = null;
                        string setor_3 = null;
                        string setor_4 = null;

                        var exists_1 = setores.ElementAtOrDefault(0) != null;
                        var exists_2 = setores.ElementAtOrDefault(1) != null;
                        var exists_3 = setores.ElementAtOrDefault(2) != null;
                        var exists_4 = setores.ElementAtOrDefault(2) != null;

                        if (exists_1 == true)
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
                        else
                        {
                            setor_3 = string.Empty;
                        }

                        if (exists_4 == true)
                        {
                            setor_4 = setores[3];
                        }
                        else
                        {
                            setor_4 = string.Empty;
                        }

                        /* Inserindo nos Bancos Auxiliares */
                        if (setor_1 != string.Empty)
                        {
                            GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                                   Convert.ToInt32(setor_1),
                                   cd_estabelecimento_p,
                                   Convert.ToString(this.tx_nome.Text.Trim()),
                                   Convert.ToString(this.tx_email.Text.Trim()),
                                   IdUsuarioExistente
                                   );
                        }
                        if (setor_2 != string.Empty)
                        {
                            GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                                   Convert.ToInt32(setor_2),
                                   cd_estabelecimento_p,
                                   Convert.ToString(this.tx_nome.Text.Trim()),
                                   Convert.ToString(this.tx_email.Text.Trim()),
                                   IdUsuarioExistente
                                   );
                        }
                        if (setor_3 != string.Empty)
                        {
                            GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                                   Convert.ToInt32(setor_3),
                                   cd_estabelecimento_p,
                                   Convert.ToString(this.tx_nome.Text.Trim()),
                                   Convert.ToString(this.tx_email.Text.Trim()),
                                   IdUsuarioExistente
                                   );
                        }
                        if (setor_4 != string.Empty)
                        {
                            GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                                   Convert.ToInt32(setor_4),
                                   cd_estabelecimento_p,
                                   Convert.ToString(this.tx_nome.Text.Trim()),
                                   Convert.ToString(this.tx_email.Text.Trim()),
                                   IdUsuarioExistente
                                   );
                        }
                        ResultadoIncluirUsuTabAux = true;
                    }                    
                }
                catch (Exception Ex)
                {
                    UtilClasse.Mensagem(this, "Erro ao validar Login já existente!", Ex.ToString());
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }
                }
            }
            return ResultadoIncluirUsuTabAux;
        }

        private bool ValidaLoginTasy()
        {
            /* Sem verificação do Tasy */
            bool ResultadoValida = true;

            return ResultadoValida;

            //OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            //try
            //{
            //    conn.Open();

            //    /*--------------------------------- verifica se login é válido ---------------------------*/
            //    string sql0 = "SELECT DS_USUARIO FROM USUARIO WHERE NM_USUARIO = '" +
            //                  Convert.ToString(this.tx_login.Text.Trim()) + "'";
            //    OleDbCommand comm0 = new OleDbCommand(sql0, conn);
            //    comm0.ExecuteNonQuery();
            //    OleDbDataAdapter msda0 = new OleDbDataAdapter(comm0);
            //    DataTable dtdados0 = new DataTable();
            //    msda0.Fill(dtdados0);

            //    if (dtdados0.Rows.Count == 1)
            //    {
            //        ResultadoValida = true;
            //    }
            //    else
            //    {
            //        ResultadoValida = false;
            //    }
            //}
            //catch (Exception Ex)
            //{
            //    UtilClasse.Mensagem(this, "Erro ao validar Login no TASY!", Ex.ToString());
            //}
            //finally
            //{
            //    if (conn.State != ConnectionState.Closed)
            //    {
            //        conn.Close();
            //    }
            //}
            //return ResultadoValida;
        }

        private bool ValidaSetor()
        {
            bool ResultadoValida = true;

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
                lastSelectedIndex = dl_setores.SelectedIndex;
            }
            for (int i = 0; i < dl_setores.Items.Count; i++)
            {
                if (dl_setores.Items[i].Selected)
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
                    if (limit >= 5) // Limite permitido
                    {
                        SetorLimite = false;
                    }
                }
            }  
            return ResultadoValida;        
        }

        private void IncluirUsuario()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();


                Int32 IdUsuarioNew;

                string sql1 = "SELECT NVL(MAX(ID_LOGIN),0)+1 ID_PROXIMO FROM PERI_QL_LISTMEDICO_LOGIN";

                OleDbCommand comm1 = new OleDbCommand(sql1, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm1);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdUsuarioNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                /* -- Pegar Setores Clicados --*/
                string ListaSetor = null;
                string ListaSetorDesc = null;

                for (int i = dl_setores.Items.Count - 1; i >= 0; i--)
                {
                    if (dl_setores.Items[i].Selected == true)
                    {
                        ListaSetor += "," + dl_setores.Items[i].Value.ToString();
                        ListaSetorDesc += "," + dl_setores.Items[i].Text.ToString();
                    }
                }
                ListaSetor = ListaSetor.Substring(1, ListaSetor.Length - 1);
                ListaSetorDesc = ListaSetorDesc.Substring(1, ListaSetorDesc.Length - 1);
                string[] setores = ListaSetor.Split(new Char[] { ',' });
                string[] setoresDesc = ListaSetorDesc.Split(new Char[] { ',' });

                string setor_1 = null;
                string setor_2 = null;
                string setor_3 = null;
                string setor_4 = null;

                var exists_1 = setores.ElementAtOrDefault(0) != null;
                var exists_2 = setores.ElementAtOrDefault(1) != null;
                var exists_3 = setores.ElementAtOrDefault(2) != null;
                var exists_4 = setores.ElementAtOrDefault(3) != null;

                if (exists_1 == true)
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
                else
                {
                    setor_3 = string.Empty;
                }

                if (exists_4 == true)
                {
                    setor_4 = setores[3];
                }
                else
                {
                    setor_4 = string.Empty;
                }

                /* Inserindo nos Bancos Principal */
                string sql = "INSERT INTO PERI_QL_LISTMEDICO_LOGIN (ID_LOGIN,DS_LOGIN, DS_SENHA, DS_NOME, DS_EMAIL, " +
                              "IE_NIVEL_PERMISSAO, IE_SITUACAO, DT_INCLUSAO, ID_USU_INCLUSAO) " +
                              "VALUES(" +
                              IdUsuarioNew + ", " +
                              "'" + Convert.ToString(this.tx_login.Text.Trim()) + "', " +
                              "'123', " +
                              "'" + Convert.ToString(this.tx_nome.Text.Trim()) + "', " +
                              "'" + Convert.ToString(this.tx_email.Text.Trim()) + "', " +
                              "'" + this.dl_permissao.SelectedIndex.ToString() + "', " +
                              "'A', " +
                              "SYSDATE, " +
                              ((Usuario)Session["Usuario"]).Id + ")";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                comm.ExecuteNonQuery();

                /* Inserindo nos Bancos Auxiliares */
                if (setor_1 != string.Empty)
                {
                    GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_1),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           IdUsuarioNew
                           );                 
                }
                if (setor_2 != string.Empty)
                {
                    GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_2),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           IdUsuarioNew
                           );
                }
                if (setor_3 != string.Empty)
                {
                    GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_3),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           IdUsuarioNew
                           );
                }
                if (setor_4 != string.Empty)
                {
                    GravaSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_4),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           IdUsuarioNew
                           );
                }

                Response.Redirect("Ql_Notificacao_Usuario_Lista.aspx");
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao inserir Usuário!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        private void AtualizarUsuario()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                /* Atualiza Banco Principal */
                string sql = "UPDATE PERI_QL_LISTMEDICO_LOGIN SET " +
                             "DS_LOGIN = '" + Convert.ToString(this.tx_login.Text.Trim()) + "', " +
                             "DS_NOME = '" + Convert.ToString(this.tx_nome.Text.Trim()) + "', " +
                             "DS_EMAIL = '" + Convert.ToString(this.tx_email.Text.Trim()) + "', " +                             
                             "IE_NIVEL_PERMISSAO = '" + this.dl_permissao.SelectedIndex.ToString() + "', " +
                             "DT_ALTERACAO = SYSDATE, " +
                             "ID_USU_ALTERACAO = " + ((Usuario)Session["Usuario"]).Id + " " +
                             "WHERE ID_LOGIN = " + this.uid;

                //string sql = "UPDATE PERI_QL_LISTMEDICO_LOGIN SET " +
                //             "DS_LOGIN = '" + Convert.ToString(this.tx_login.Text.Trim()) + "', " +
                //             "DS_NOME = '" + Convert.ToString(this.tx_nome.Text.Trim()) + "', " +
                //             "DS_EMAIL = '" + Convert.ToString(this.tx_email.Text.Trim()) + "', " +
                //             "DS_SENHA = '123' " + ", " +
                //             "IE_NIVEL_PERMISSAO = '" + this.dl_permissao.SelectedIndex.ToString() + "', " +
                //             "DT_ALTERACAO = SYSDATE, " +
                //             "ID_USU_ALTERACAO = " + ((Usuario)Session["Usuario"]).Id + " " +
                //             "WHERE ID_LOGIN = " + this.uid;

                OleDbCommand comm = new OleDbCommand(sql, conn);
                comm.ExecuteNonQuery();


                /* Atualiza PERI_NOTIFICACAO_USU_SETOR */
                /* Insert into PERI_NOTIFICACAO_USU_SETOR  values(1,'59502',2,11,'A');
                ID_USU_SETOR	        NUMBER(5)
                DS_LOGIN	            VARCHAR2(20)
                ID_NOTIFICACAO_SETOR	NUMBER(5)
                CD_ESTABELECIMENTO	    NUMBER(3)
                IE_SITUACAO	            VARCHAR2(1)
                */

                /*  Seleciona usuario no Banco Auxiliar */
                string sql1 = " select x.id_notificacao_setor,x.id_usu_setor from PERI_NOTIFICACAO_USU_SETOR X " +
                              " where 1=1 " +                              
                              " and x.ie_situacao = 'A'" +
                              " and x.CD_ESTABELECIMENTO = " + cd_estabelecimento_p +
                              " AND x.fk_id_login = " + this.uid;
                              //" and x.ds_login = '" + Convert.ToString(this.tx_login.Text.Trim()) + "'";

                OleDbCommand comm1 = new OleDbCommand(sql1, conn);

                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm1);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                if (dtdados1.Rows.Count > 0)
                {
                    /* INATIVA a situação do Setor na Tabela para criação de uma nova*/                    
                    string sql2 = "UPDATE PERI_NOTIFICACAO_USU_SETOR SET " +
                                " IE_SITUACAO = 'I' " +
                                " WHERE 1=1 " +
                                " AND CD_ESTABELECIMENTO = " + cd_estabelecimento_p +
                                " AND fk_id_login = " + this.uid;
                                //" and x.ds_login = '" + Convert.ToString(this.tx_login.Text.Trim()) + "'";
                    OleDbCommand comm2 = new OleDbCommand(sql2, conn);
                    comm2.ExecuteNonQuery();
                }

                /* PERI_NOTIFICACAO_GESTORES 
                    id_setor_gestores	number(5)
                    cd_estabelecimento	number(3)
                    id_notificacao_setor	number(5)
                    ds_nome_do_gestor	varchar2(200)
                    ds_email	varchar2(200)
                    ie_situacao	varchar2(1)
                    fk_id_login	number(4) 
                 */
                /*  Seleciona usuario no Banco Auxiliar */
                string sql3 = " SELECT X.ID_SETOR_GESTORES,X.FK_ID_LOGIN FROM PERI_NOTIFICACAO_GESTORES X " +
                                " WHERE 1=1 " +
                                " AND X.IE_SITUACAO = 'A'" +
                                " AND  X.CD_ESTABELECIMENTO = " + cd_estabelecimento_p +
                                " AND X.FK_ID_LOGIN =" + this.uid;

                OleDbCommand comm3 = new OleDbCommand(sql3, conn);

                OleDbDataAdapter msda3 = new OleDbDataAdapter(comm3);
                DataTable dtdados3 = new DataTable();
                msda3.Fill(dtdados3);


                /* INATIVA a situação do Setor na Tabela para criação de uma nova*/    
                if (dtdados3.Rows.Count > 0)
                {
                    
                    string sql2 = " UPDATE PERI_NOTIFICACAO_GESTORES SET " +
                                    " IE_SITUACAO = 'I' " +
                                    " WHERE 1=1 " +
                                    " AND CD_ESTABELECIMENTO = " + cd_estabelecimento_p +
                                    " AND fk_id_login = " + this.uid;
                    OleDbCommand comm2 = new OleDbCommand(sql2, conn);
                    comm2.ExecuteNonQuery();
                    
                }

                /* -- Pegar Setores Clicados --*/
                string ListaSetor = null;
                string ListaSetorDesc = null;

                for (int i = dl_setores.Items.Count - 1; i >= 0; i--)
                {
                    if (dl_setores.Items[i].Selected == true)
                    {
                        ListaSetor += "," + dl_setores.Items[i].Value.ToString();
                        ListaSetorDesc += "," + dl_setores.Items[i].Text.ToString();
                    }
                }
                ListaSetor = ListaSetor.Substring(1, ListaSetor.Length - 1);
                ListaSetorDesc = ListaSetorDesc.Substring(1, ListaSetorDesc.Length - 1);
                string[] setores = ListaSetor.Split(new Char[] { ',' });
                string[] setoresDesc = ListaSetorDesc.Split(new Char[] { ',' });

                string setor_1 = null;
                string setor_2 = null;
                string setor_3 = null;
                string setor_4 = null;

                var exists_1 = setores.ElementAtOrDefault(0) != null;
                var exists_2 = setores.ElementAtOrDefault(1) != null;
                var exists_3 = setores.ElementAtOrDefault(2) != null;
                var exists_4 = setores.ElementAtOrDefault(3) != null;

                if (exists_1 == true)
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
                else
                {
                    setor_3 = string.Empty;
                }

                if (exists_4 == true)
                {
                    setor_4 = setores[3];
                }
                else
                {
                    setor_4 = string.Empty;
                }

                /* Inserindo nos Bancos Auxiliares */
                if (setor_1 != string.Empty)
                {
                    UpdateSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_1),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           this.uid
                           );
                }
                if (setor_2 != string.Empty)
                {
                    UpdateSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_2),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           this.uid
                           );
                }
                if (setor_3 != string.Empty)
                {
                    UpdateSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_3),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           this.uid
                           );
                }
                if (setor_4 != string.Empty)
                {
                    UpdateSetorUsuario(Convert.ToString(this.tx_login.Text.Trim()),
                           Convert.ToInt32(setor_4),
                           cd_estabelecimento_p,
                           Convert.ToString(this.tx_nome.Text.Trim()),
                           Convert.ToString(this.tx_email.Text.Trim()),
                           this.uid
                           );
                }

                Response.Redirect("Ql_Notificacao_Usuario_Lista.aspx");
            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao editar Usuário!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        protected void bt_voltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Ql_Notificacao_Usuario_Lista.aspx");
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

                this.dl_setores.DataSource = dtdados;
                this.dl_setores.DataTextField = "DS_SETOR_ATENDIMENTO";
                this.dl_setores.DataValueField = "CD_SETOR_ATENDIMENTO";
                this.dl_setores.DataBind();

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

        private void GravaSetorUsuario(string DsLogin_p, int IdSetor_p, int CdEstabelecimento_p, string Nome_p, string Email_p, int IdUsuario_p)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                /* Insert into PERI_NOTIFICACAO_USU_SETOR  values(1,'59502',2,11,'A');
                ID_USU_SETOR	        NUMBER(5)
                DS_LOGIN	            VARCHAR2(20)
                ID_NOTIFICACAO_SETOR	NUMBER(5)
                CD_ESTABELECIMENTO	    NUMBER(3)
                IE_SITUACAO	            VARCHAR2(1)
                fk_id_login	            number(4)
                */

                /* Proximo ID para PERI_NOTIFICACAO_USU_SETOR */
                Int32 IdNotificacaoNew;

                string sqlproximo = " SELECT NVL(MAX(ID_USU_SETOR),0)+1 ID_PROXIMO " +
                                    " FROM PERI_NOTIFICACAO_USU_SETOR";
                                   

                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sql = "INSERT INTO PERI_NOTIFICACAO_USU_SETOR (ID_USU_SETOR,DS_LOGIN, ID_NOTIFICACAO_SETOR, CD_ESTABELECIMENTO, " +
                              "IE_SITUACAO,FK_ID_LOGIN) " +
                              "VALUES(" +
                              IdNotificacaoNew + ", " +
                              "'" + DsLogin_p + "', " +
                              IdSetor_p + ", " +
                              CdEstabelecimento_p + ", " +
                              "'A'" + ", " +
                              IdUsuario_p + 
                              ")";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                comm.ExecuteNonQuery();

                /* Insert into PERI_NOTIFICACAO_GESTORES  values(148,12,100,'Ivan Reis','ivan.reis@exporj.com.br','A')  
                ID_SETOR_GESTORES	    NUMBER(5)
                CD_ESTABELECIMENTO    NUMBER(3)
                ID_NOTIFICACAO_SETOR	NUMBER(5)
                DS_NOME_DO_GESTOR	    VARCHAR2(200)
                DS_EMAIL	            VARCHAR2(200)
                IE_SITUACAO	          VARCHAR2(1)
                fk_id_login	            number(4)
                */

                /* Proximo ID para PERI_NOTIFICACAO_GESTORES */
                Int32 IdNotificacaoNew1;

                string sqlproximo1 = "SELECT NVL(MAX(ID_SETOR_GESTORES),0)+1 ID_PROXIMO FROM PERI_NOTIFICACAO_GESTORES";
                OleDbCommand comm_proximo1 = new OleDbCommand(sqlproximo1, conn);
                OleDbDataAdapter msda11 = new OleDbDataAdapter(comm_proximo1);
                DataTable dtdados11 = new DataTable();
                msda11.Fill(dtdados11);

                IdNotificacaoNew1 = Convert.ToInt32(dtdados11.Rows[0]["ID_PROXIMO"]);

                 string sql1 = " Insert into PERI_NOTIFICACAO_GESTORES(ID_SETOR_GESTORES,CD_ESTABELECIMENTO, " +
                                " ID_NOTIFICACAO_SETOR,DS_NOME_DO_GESTOR,DS_EMAIL,IE_SITUACAO,FK_ID_LOGIN)" +
                                "VALUES(" +
                                IdNotificacaoNew1 + ", " +
                                CdEstabelecimento_p + ", " +
                                + IdSetor_p + ", " +
                                "'" + Nome_p + "', " +
                                "'" + Email_p + "', " +
                                "'A'" + ", " +
                                IdUsuario_p +
                                ")";

                 OleDbCommand comm1 = new OleDbCommand(sql1, conn);
                 comm1.ExecuteNonQuery();
            }
            catch (Exception Ex)
            {

                UtilClasse.Mensagem(this, "Erro ao salvar Cadastro de Usuário!", Ex.ToString()); ;
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        private void UpdateSetorUsuario(string DsLogin_p, int IdSetor_p, int CdEstabelecimento_p, string Nome_p, string Email_p, int IdUsuario_p)
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());
            try
            {
                conn.Open();

                /* Insert into PERI_NOTIFICACAO_USU_SETOR  values(1,'59502',2,11,'A');
                ID_USU_SETOR	        NUMBER(5)
                DS_LOGIN	            VARCHAR2(20)
                ID_NOTIFICACAO_SETOR	NUMBER(5)
                CD_ESTABELECIMENTO	    NUMBER(3)
                IE_SITUACAO	            VARCHAR2(1)
                */

                /* Proximo ID para PERI_NOTIFICACAO_USU_SETOR */
                Int32 IdNotificacaoNew;

                string sqlproximo = " SELECT NVL(MAX(ID_USU_SETOR),0)+1 ID_PROXIMO " +
                                    " FROM PERI_NOTIFICACAO_USU_SETOR";                                    

                OleDbCommand comm_proximo = new OleDbCommand(sqlproximo, conn);
                OleDbDataAdapter msda1 = new OleDbDataAdapter(comm_proximo);
                DataTable dtdados1 = new DataTable();
                msda1.Fill(dtdados1);

                IdNotificacaoNew = Convert.ToInt32(dtdados1.Rows[0]["ID_PROXIMO"]);

                string sql = "INSERT INTO PERI_NOTIFICACAO_USU_SETOR (ID_USU_SETOR,DS_LOGIN, ID_NOTIFICACAO_SETOR, CD_ESTABELECIMENTO, " +
                              "IE_SITUACAO,FK_ID_LOGIN) " +
                              "VALUES(" +
                              IdNotificacaoNew + ", " +
                              "'" + DsLogin_p + "', " +
                              IdSetor_p + ", " +
                              CdEstabelecimento_p + ", " +
                              "'A'," +
                              IdUsuario_p +
                              ")";

                OleDbCommand comm = new OleDbCommand(sql, conn);
                comm.ExecuteNonQuery();


                /* Proximo ID para PERI_NOTIFICACAO_GESTORES */
                Int32 IdNotifGestoresNew;

                string sqlproximo1 = " SELECT NVL(MAX(ID_SETOR_GESTORES),0)+1 ID_PROXIMO " +
                                    " FROM PERI_NOTIFICACAO_GESTORES";

                OleDbCommand comm_proximo1 = new OleDbCommand(sqlproximo1, conn);
                OleDbDataAdapter msda11 = new OleDbDataAdapter(comm_proximo1);
                DataTable dtdados11 = new DataTable();
                msda11.Fill(dtdados11);

                IdNotifGestoresNew = Convert.ToInt32(dtdados11.Rows[0]["ID_PROXIMO"]);

                string sql22 = " INSERT INTO PERI_NOTIFICACAO_GESTORES (ID_SETOR_GESTORES,CD_ESTABELECIMENTO,ID_NOTIFICACAO_SETOR, " +                                
                                "DS_NOME_DO_GESTOR,DS_EMAIL,IE_SITUACAO,FK_ID_LOGIN " +
                                ") " +
                              "VALUES(" +
                              IdNotifGestoresNew + ", " +
                              CdEstabelecimento_p + ", " +
                              IdSetor_p + ", " +
                              "'" + Nome_p + "', " +
                              "'" + Email_p + "', " +
                              "'A'," +
                              IdUsuario_p + ")";                
                OleDbCommand comm22 = new OleDbCommand(sql22, conn);
                comm22.ExecuteNonQuery();

            }
            catch (Exception Ex)
            {

                UtilClasse.Mensagem(this, "Erro ao fazer a Atualização do Cadastro de Usuário!", Ex.ToString()); ;
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        protected void dl_setor_multiple_SelectedIndexChanged(object sender, EventArgs e)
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
                lastSelectedIndex = dl_setores.SelectedIndex;
            }
            for (int i = 0; i < dl_setores.Items.Count; i++)
            {
                if (dl_setores.Items[i].Selected)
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
                        dl_setores.Items[lastSelectedIndex].Selected = false;
                        dl_setores.ClearSelection();
                        tx_setores.Focus();
                        
                    }
                }
            }    
        }

        protected void dl_estabelecimento_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        public bool SetorLimite { get; set; }

        public int IdUsuarioExistente { get; set; }
    } //public partial class
}