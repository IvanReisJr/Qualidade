using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data.OleDb;
using System.Web;
using System.Web.UI;

namespace QL_Notificacao
{
    public class UtilClasse 
    {
        public static string StrConOracle()
        {
            //return ConfigurationManager.ConnectionStrings["OracleTasy"].ConnectionString;
            return ConfigurationManager.ConnectionStrings["OracleTasyDBTEste"].ConnectionString;
        }

        public static bool TesteConexaoOracle(string strcon)
        {
            OleDbConnection conn = new OleDbConnection(strcon);

            try
            {
                conn.Open();
                conn.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static string StrConSqlServerSite()
        {
            throw new NotImplementedException();
            
        }

        public static bool TesteConexaoSqlServerSite(string strcon)
        /* TesteConexao é um metodo para testar conexão (retorna boolean) */
        {
            /* Esta aqui é a forma mais utilizada. Já cria a instancia com o valor do parametro*/
            OleDbConnection conn = new OleDbConnection(strcon);

            /* instanciando a classe MySqlConnection na variavel conn
            MySqlConnection conn = new MySqlConnection();

             atribui ao atributo ConnectionString da classe MySqlConnection
             o valor tipo string strcon
            conn.ConnectionString = strcon; */

            try
            {
                conn.Open();
                conn.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }



        // GET api/<controller>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<controller>/5
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<controller>
        public void Post([FromBody]string value)
        {
        }

        // PUT api/<controller>/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }



        public static void Mensagem(Page page, string Msg, string Ex)
        /* Page é a tela de onde foi chamado o método Mensagem e onde deverá ser exibida a Mensagem */
        {
            string Mensagem = Msg;
            if (!string.IsNullOrEmpty(Ex))
            {
                Mensagem += "\\nDetalhes :\\n" + Ex.ToString().Replace('\'', '\"').Replace(System.Environment.NewLine, "\\n");
            }
            /* Registra script e executa em uma tela */
            page.ClientScript.RegisterStartupScript(page.GetType(), "dbconerror", "alert('" + Mensagem + "');", true);
        }

        /* Page é a tela de onde foi chamado o método Mensagem e onde deverá ser exibida a Mensagem */
        public static void KipipMensagem(string Msg)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            string key = ("alert" + new Random().Next(int.MaxValue)); //if already registered won't execute

            if (page != null && !page.ClientScript.IsClientScriptBlockRegistered(key))
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), key, Msg, true);
            }
        }

        public static void KipipDebugMessage(string message)
        {
            System.Diagnostics.Debug.WriteLine(message);
        }
    }
}