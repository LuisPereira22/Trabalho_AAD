using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Cliente
    {
        private int idc;
        private string nomec;
        private string emailc;
        private string telefone;
        private int idu;
        public Utilizador Utilizador { get; set; }


        public int Idc
        {
            get { return idc; }
            set { idc = value; }
        }

        public string Nomec
        {
            get { return nomec; }
            set { nomec = value; }
        }

        public string Emailc
        {
            get { return emailc; }
            set { emailc = value; }
        }

        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        public int Idu
        {
            get { return idu; }
            set { idu = value; }
        }


        public Cliente() { }

        public Cliente(int idc, string nomec, string emailc, string telefone, int idu)
        {
            this.idc = idc;
            this.nomec = nomec;
            this.emailc = emailc;
            this.telefone = telefone;
            this.idu = idu;
        }
    }
}
