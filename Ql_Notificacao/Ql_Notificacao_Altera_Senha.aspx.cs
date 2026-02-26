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
    public partial class Ql_Notificacao_Altera_Senha : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void bt_enviar_Click(object sender, EventArgs e)
        {
            if (this.ValidaForm())
            {
                this.AtualizarSenha();
            }
            else
            {
                UtilClasse.Mensagem(this, "Formulário possui campos inválidos!", null);
            }

        }


        private bool ValidaForm()
        {
            bool ResultadoValida = true;

            if (tx_senha_atual.Text.Trim() == string.Empty)
                ResultadoValida = false;

            if (tx_nova_senha.Text.Trim() == string.Empty)
                ResultadoValida = false;

            if (tx_nova_senha_confirma.Text.Trim() == string.Empty)
                ResultadoValida = false;

            if (tx_nova_senha.Text.Trim() != tx_nova_senha_confirma.Text.Trim())
                ResultadoValida = false;

            //OleDbConnection conn = new OleDbConnection(UtilClasse.StrConSqlServerSite());
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());

            try
            {
                conn.Open();
                string sql = "SELECT A.ID_LOGIN, A.DS_SENHA " +
                             "FROM   PERI_QL_LISTMEDICO_LOGIN A " +
                             "WHERE  A.ID_LOGIN = " + ((Usuario)Session["Usuario"]).Id;

                OleDbCommand comm = new OleDbCommand(sql, conn);

                OleDbDataAdapter msda = new OleDbDataAdapter(comm);
                DataTable dtdados = new DataTable();
                msda.Fill(dtdados);

                if (dtdados.Rows.Count == 1)
                {
                    if (dtdados.Rows[0]["ds_senha"].ToString() != tx_senha_atual.Text.Trim())
                    {
                        ResultadoValida = false;
                        UtilClasse.Mensagem(this, "Senha inválida!", null);
                    }
                }
                else
                {
                    ResultadoValida = false;
                    UtilClasse.Mensagem(this, "Login inválido!", null);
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

            return ResultadoValida;

        }

        private void AtualizarSenha()
        {

            //OleDbConnection conn = new OleDbConnection(UtilClasse.StrConSqlServerSite());
            OleDbConnection conn = new OleDbConnection(UtilClasse.StrConOracle());


            try
            {
                conn.Open();
                string sql1 = "UPDATE PERI_QL_LISTMEDICO_LOGIN SET DS_SENHA = '" + tx_nova_senha.Text.Trim() + "' " +
                              "WHERE ID_LOGIN = " + ((Usuario)Session["Usuario"]).Id;

                OleDbCommand comm1 = new OleDbCommand(sql1, conn);
                comm1.ExecuteNonQuery();

                UtilClasse.Mensagem(this, "Senha alterada com sucesso!", null);

                Response.Redirect("Ql_Notificacao_Blank.aspx");

            }
            catch (Exception Ex)
            {
                UtilClasse.Mensagem(this, "Erro ao atualizar senha do usuário!", Ex.ToString());
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

    } //public partial class
}