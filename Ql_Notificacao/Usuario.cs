using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace QL_Notificacao
{
    public class Usuario
    {
        private int p1;
        private string p2;
        private string p3;
        private string p4;
        private int p5;
        

        public int Id
        {
            get;
            set;
        }
        public string Login
        {
            get;
            set;
        }
        public string Nome
        {
            get;
            set;
        }
        public string Email
        {
            get;
            set;
        }
        public int Nivel_Permissao
        {
            get;
            set;
        }

        

        public Usuario()
        {
        }

        /// <summary>
        ///          login é parametro do método Usuário que é um construtor da classe Usuario.
        /// Login é atributo da classe Usuario.
        /// </summary>
        /// <param name="login">Login do usuário</param>
        /// <param name="nome">Nome do usuário</param>
        /// <param name="email">Email do usuário</param>
        /// <param name="tipo_usuario">Tipo do usuário</param>
        /// 

        public Usuario(int id, string login, string nome, string email, int nivel_permissao)

        /*
         login é parametro do método Usuário que é um construtor da classe Usuario.
         Login é atributo da classe Usuario.
        */
        {
            this.Id = id;
            this.Login = login;
            this.Nome = nome;
            this.Email = email;
            this.Nivel_Permissao = nivel_permissao;
        
        }

        
    }
}