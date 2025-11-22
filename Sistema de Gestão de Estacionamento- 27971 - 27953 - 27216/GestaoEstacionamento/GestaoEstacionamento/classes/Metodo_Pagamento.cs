using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Metodo_Pagamento
    {
        private int idmp;
        private string descricao;

        public int Idmp
        {
            get { return idmp; }
            set { idmp = value; }
        }

        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }

        public Metodo_Pagamento() { }

        public Metodo_Pagamento(int idmp, string descricao)
        {
            this.idmp = idmp;
            this.descricao = descricao;
        }
    }
}
