using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Desconto
    {
        private int idd;
        private string descricaod;
        private decimal percentuald;
        private int idc;
        public Cliente Cliente { get; set; }

        public int Idd
        {
            get { return idd; }
            set { idd = value; }
        }

        public string Descricaod
        {
            get { return descricaod; }
            set { descricaod = value; }
        }

        public decimal Percentuald
        {
            get { return percentuald; }
            set { percentuald = value; }
        }

        public int Idc
        {
            get { return idc; }
            set { idc = value; }
        }

        public Desconto() { }

        public Desconto(int idd, string descricaod, decimal percentuald, int idc)
        {
            this.idd = idd;
            this.descricaod = descricaod;
            this.percentuald = percentuald;
            this.idc = idc;
        }
    }
}
