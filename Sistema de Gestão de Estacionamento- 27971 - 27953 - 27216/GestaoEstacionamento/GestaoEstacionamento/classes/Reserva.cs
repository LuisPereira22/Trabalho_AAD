using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Reserva
    {
        private int idre;
        private DateTime data_inicio;
        private DateTime? data_fim;
        private decimal valor;
        private int idc;
        private int idv;
        private int idva;
        private int idt;
        public Cliente Cliente { get; set; }
        public Veiculo Veiculo { get; set; }
        public Vaga Vaga { get; set; }
        public Tarifa Tarifa { get; set; }

        public int Idre
        {
            get { return idre; }
            set { idre = value; }
        }

        public DateTime Data_inicio
        {
            get { return data_inicio; }
            set { data_inicio = value; }
        }

        public DateTime? Data_fim
        {
            get { return data_fim; }
            set { data_fim = value; }
        }

        public decimal Valor
        {
            get { return valor; }
            set { valor = value; }
        }

        public int Idc
        {
            get { return idc; }
            set { idc = value; }
        }

        public int Idv
        {
            get { return idv; }
            set { idv = value; }
        }

        public int Idva
        {
            get { return idva; }
            set { idva = value; }
        }

        public int Idt
        {
            get { return idt; }
            set { idt = value; }
        }

        public Reserva() { }

        public Reserva(int idre, DateTime data_inicio, DateTime? data_fim, decimal valor, int idc, int idv, int idva, int idt)
        {
            this.idre = idre;
            this.data_inicio = data_inicio;
            this.data_fim = data_fim;
            this.valor = valor;
            this.idc = idc;
            this.idv = idv;
            this.idva = idva;
            this.idt = idt;

        }

    }
}
