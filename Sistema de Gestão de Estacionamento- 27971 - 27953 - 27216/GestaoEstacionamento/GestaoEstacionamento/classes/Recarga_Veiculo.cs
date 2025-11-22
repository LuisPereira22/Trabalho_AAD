using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestaoEstacionamento.classes
{
    public class Recarga_Veiculo
    {
        private int idr;
        private DateTime data_recarga;
        private TimeSpan tempo_recarga;
        private decimal custo_recarga;
        private int idv;
        private int idva;
        public Veiculo Veiculo { get; set; }
        public Vaga Vaga { get; set; }

        public int Idr
        {
            get { return idr; }
            set { idr = value; }
        }

        public DateTime Data_recarga
        {
            get { return data_recarga; }
            set { data_recarga = value; }
        }

        public TimeSpan Tempo_recarga
        {
            get { return tempo_recarga; }
            set { tempo_recarga = value; }
        }
            
        public decimal Custo_recarga
        {
            get { return custo_recarga; }
            set { custo_recarga = value; }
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

        public Recarga_Veiculo() { }

        public Recarga_Veiculo(int idr, TimeSpan tempo_recarga, decimal custo_recarga, int idv, int idva)
        {
            this.idr = idr;
            this.data_recarga = DateTime.Now;
            this.tempo_recarga = TimeSpan.Zero;
            this.custo_recarga = custo_recarga;
            this.idv = idv;
            this.idva = idva;
        }
        
    }
}
