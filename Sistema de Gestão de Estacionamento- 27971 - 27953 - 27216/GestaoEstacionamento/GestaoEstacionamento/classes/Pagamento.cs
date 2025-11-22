using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Pagamento
    {
        private int idp;
        private DateTime data_pagamento;
        private decimal valor_pago;
        private int idc;
        private int ides;
        private int idmp;
        private int idre;
        public Cliente Cliente { get; set; }
        public Entrada_Saída Entrada_Saída { get; set; }
        public Metodo_Pagamento Metodo_Pagamento { get; set; }
        public Reserva Reserva { get; set; }

        public int Idp
        {
            get { return idp; }
            set { idp = value; }
        }

        public DateTime Data_Pagamento
        {
            get { return data_pagamento; }
            set { data_pagamento = value; }
        }

        public decimal Valor_pago
        {
            get { return valor_pago; }
            set { valor_pago = value; }
        }

        public int Idc
        {
            get { return ides; }
            set { ides = value; }
        }

        public int Ides
        {
            get { return ides; }
            set { ides = value; }
        }

        public int Idmp
        {
            get { return idmp; }
            set { idmp = value; }
        }

        public int Idre
        {
            get { return idre; }
            set { idre = value; }
        }

        public Pagamento() { }

        public Pagamento(int idp, decimal valor_pago, int idc, int ides, int idmp, int idre)
        {
            this.idp = idp;
            this.data_pagamento = DateTime.Now;
            this.valor_pago = valor_pago;
            this.idc = idc;
            this.ides = ides;
            this.idmp = idmp;
            this.idre = idre;
        }
    }
}
