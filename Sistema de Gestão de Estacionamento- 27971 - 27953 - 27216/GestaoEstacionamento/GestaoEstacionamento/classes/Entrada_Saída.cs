using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Entrada_Saída
    {
        private int ides;
        private DateTime data_entrada;
        private DateTime data_saida;
        private TimeSpan tempo_total;
        public decimal custo_total;
        private int idv;
        private int idc;
        private int idva;
        private int idt;
        public Veiculo Veiculo { get; set; }
        public Cliente Cliente { get; set; }
        public Vaga Vaga { get; set; }
        public Tarifa Tarifa { get; set; }

        public int Ides
        {
            get { return ides; }
            set { ides = value; }
        }

        public DateTime Data_entrada
        {
            get { return data_entrada; }
            set { data_entrada = value; }
        }

        public DateTime Data_saida
        {
            get { return data_saida; }
            set { data_saida = value; }
        }

        public TimeSpan Tempo_total
        {
            get { return tempo_total; }
            set { tempo_total = value; }
        }

        public decimal Custo_total
        {
            get { return custo_total; }
            set { custo_total = value; }
        }

        public int Idv
        {
            get { return idv; }
            set { idv = value; }
        }

        public int Idc
        {
            get { return idc; }
            set { idc = value; }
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

        public Entrada_Saída() { }

        public Entrada_Saída(int ides, DateTime data_saida, TimeSpan tempo_total, decimal custo_total, int idv, int idc, int idva, int idt)
        {
            this.ides = ides;
            this.data_entrada = DateTime.Now;
            this.data_saida = data_saida;
            this.tempo_total = tempo_total;
            this.custo_total = custo_total;
            this.idv = idv;
            this.idc = idc;
            this.idva = idva;
            this.idt = idt;
        }
    }
}
