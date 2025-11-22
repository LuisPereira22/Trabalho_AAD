using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Historico_Tarifa
    {
        private int idht;
        private DateTime data_tarifa;
        private int idt;

        public int Idht
        {
            get { return idht; }
            set { idht = value; }
        }

        public DateTime DataTarifa
        {
            get { return data_tarifa; }
            set { data_tarifa = value; }
        }

        public int Idt
        {
            get { return idt; }
            set { idt = value; }
        }

        public Historico_Tarifa() { }

        public Historico_Tarifa(int idht, int idt)
        {
            this.idht = idht;
            this.idt = idt;
            this.data_tarifa = DateTime.Now;

        }
    }
}
