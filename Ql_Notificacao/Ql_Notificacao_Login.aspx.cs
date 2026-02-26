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
    public partial class Ql_Notificacao_Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Literal_Titulo.Text = "Gestão de Qualidade" + Session["ds_estabelecimento"];
        }

        protected void bt_enviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.tx_login.Text.Trim()))
            {
                UtilClasse.Mensagem(this, "Informe o Login!", string.Empty);
                this.tx_login.Focus();
                return;
            }
            else if (string.IsNullOrEmpty(this.tx_senha.Text.Trim()))
            {
                UtilClasse.Mensagem(this, "Informe a Senha!", string.Empty);
                this.tx_senha.Focus();
                return;
            }
            else
            {
                if (UtilClasse.TesteConexaoOracle(UtilClasse.StrConOracle()))
                {
                    this.ValidaLogin();
                }
                else
                {
                    UtilClasse.Mensagem(this, "Erro ao estabelecer conexão com o Banco de Dados!", string.Empty);
                }
            }
        }

        private void ValidaLogin()
        {
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();
                string sql = "SELECT A.ID_LOGIN, A.DS_LOGIN, A.DS_NOME, A.DS_EMAIL DS_EMAIL, A.IE_NIVEL_PERMISSAO," +
                             " A.CD_SETOR_ATENDIMENTO " +
                             "FROM   PERI_QL_LISTMEDICO_LOGIN A " +
                             "WHERE  A.IE_SITUACAO = 'A' " +
                             "AND    UPPER(A.DS_LOGIN) = UPPER('" + this.tx_login.Text.Trim() + "') " +
                             "AND    A.DS_SENHA = '" + this.tx_senha.Text.Trim() + "' ";

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    Usuario usu = new Usuario(Convert.ToInt32(dtdados.Rows[0]["id_login"]),
                                              Convert.ToString(dtdados.Rows[0]["ds_login"]),
                                              Convert.ToString(dtdados.Rows[0]["ds_nome"]),
                                              Convert.ToString(dtdados.Rows[0]["ds_email"]),
                                              Convert.ToInt32(dtdados.Rows[0]["ie_nivel_permissao"]));
                                              //Convert.ToInt32(dtdados.Rows[0]["cd_setor_atendimento"]));

                    Session["Usuario"] = usu;

                    Response.Redirect("Ql_Notificacao_Menu.aspx");
                }
                else
                {
                    Session["Usuario"] = null;
                    UtilClasse.Mensagem(this, "Usuário e/ou senha inválidos ou duplicidade de casdastro. favor contactar o setor de Qualidade!", string.Empty);
                }

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro de Banco de Dados. Favor entrar em contato com o setor de TI!", Ex.ToString());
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