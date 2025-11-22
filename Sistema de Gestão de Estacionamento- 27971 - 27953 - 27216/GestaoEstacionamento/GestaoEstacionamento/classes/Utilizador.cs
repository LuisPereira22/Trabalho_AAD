using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Utilizador
    {
        private int idu;
        private string nome;
        private string email;
        private string senha;


        public int Idu
        {
            get { return idu; }
            set { idu = value; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Senha
        {
            get { return senha; }
            set { senha = value; }
        }

        public Utilizador() { }

        public Utilizador(int idu, string nome, string email, string senha)
        {
            this.idu = idu;
            this.nome = nome;
            this.email = email;
            this.senha = senha;
        }

    }
}
