using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class zona_estacionamento
    {
        private int idz;
        private string nomez;
        private string descricaoz;
        private int capacidadez;

        public int Idz
        {
            get { return idz; }
            set { idz = value; }
        }

        public string Nomez
        {
            get { return nomez; }
            set { nomez = value; }
        }

        public string Descricaoz
        {
            get { return descricaoz; }
            set { descricaoz = value; }
        }

        public int Capacidadez
        {
            get { return capacidadez; }
            set { capacidadez = value; }
        }

        public zona_estacionamento() { }

        public zona_estacionamento(int idz, string nomez, string descricaoz, int capacidadez)
        {
            this.idz = idz;
            this.nomez = nomez;
            this.descricaoz = descricaoz;
            this.capacidadez = capacidadez;
        }
    }
}
