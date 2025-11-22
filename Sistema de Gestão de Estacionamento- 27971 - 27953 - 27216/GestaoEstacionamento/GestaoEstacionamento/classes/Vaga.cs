using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Vaga
    {
        private int idva;
        private string localizacao;
        public bool disponivel { get; set; } = true;
        private int idtv;
        private int idz;
        public tipo_vaga tipo_Vaga { get; set; }
        public zona_estacionamento zona_Estacionamento { get; set; }

        public int Idva
        {
            get { return idva; }
            set { idva = value; }
        }

        public string Localizacao
        {
            get { return localizacao; }
            set { localizacao = value; }
        }

        public int Idtv
        {
            get { return idtv; }
            set { idtv = value; }
        }

        public int Idz
        {
            get { return idz; }
            set { idz = value; }
        }

        public Vaga() { }

        public Vaga(int idva, string localizacao, int idtv, int idz)
        {
            this.idva = idva;
            this.localizacao = localizacao;
            this.idtv = idtv;
            this.idz = idz;
        }
    }
}
