using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Historico_Desconto
    {
        private int idhd;
        private DateTime data_aplicacao;
        private int idd;
        private int idc;
        public Desconto Desconto { get; set; }
        public Cliente Cliente { get; set; }

        public int Idhd
        {
            get { return idhd; }
            set { idhd = value; }
        }

        public DateTime Data_aplicacao
        {
            get { return data_aplicacao; }
            set { data_aplicacao = value; }
        }

        public int Idd
        {
            get { return idd; }
            set { idd = value; }
        }

        public int Idc
        {
            get { return idc; }
            set { idc = value; }
        }

        public Historico_Desconto() { }

        public Historico_Desconto(int idhd, DateTime data_aplicacao, int idd, int idc)
        {
            this.idhd = idhd;
            this.data_aplicacao = DateTime.Now;
            this.idd = idd;
            this.idc = idc;
        }
    }
}
