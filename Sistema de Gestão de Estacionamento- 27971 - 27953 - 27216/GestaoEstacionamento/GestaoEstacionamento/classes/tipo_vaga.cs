using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class tipo_vaga
    {
        private int idtv;
        private string descricaotv;

        public int Idtv
        {
            get { return idtv; }
            set { idtv = value; }
        }

        public string Descricaotv
        {
            get { return descricaotv; }
            set { descricaotv = value; }
        }

        public tipo_vaga() { }

        public tipo_vaga(int idtv, string descricaotv)
        {
            this.idtv = idtv;
            this.descricaotv = descricaotv;
        }
    }
    
}
