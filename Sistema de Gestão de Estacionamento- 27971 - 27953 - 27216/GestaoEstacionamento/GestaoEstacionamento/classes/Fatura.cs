using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    internal class Fatura
    {
        private int idf;
        private DateTime data_fatura;
        private decimal valor_total;
        private int idc;
        private int idp;
        public Cliente Cliente { get; set; }
        public Pagamento Pagamento { get; set; }

        public int Idf
        {
            get { return idf; }
            set { idf = value; }
        }

        public DateTime Data_fatura
        {
            get { return data_fatura; }
            set { data_fatura = value; }
        }

        public decimal Valor_total
        {
            get { return valor_total; }
            set { valor_total = value; }
        }

        public int Idc
        {
            get { return idc; }
            set { idc = value; }
        }

        public int Idp
        {
            get { return idp; }
            set { idp = value; }
        }

        public Fatura() { }

        public Fatura(int idf, decimal valor_total, int idc, int idp)
        {
            this.idf = idf;
            this.data_fatura = DateTime.Now;
            this.valor_total = valor_total;
            this.idc = idc;
            this.idp = idp;
        }
    }
}
