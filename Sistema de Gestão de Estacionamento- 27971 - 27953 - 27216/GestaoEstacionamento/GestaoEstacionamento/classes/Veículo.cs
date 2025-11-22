using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Veiculo
    {
        private int idv;
        private string tipov;
        private string matricula;
        private int idc;
        public Cliente Cliente { get; set; }

        public int Idv
        {
            get { return idv; }
            set { idv = value; }
        }

        public string Tipov
        {
            get { return tipov; }
            set { tipov = value; }
        }

        public string Matricula
        {
            get { return matricula; }
            set { matricula = value; }
        }

        public int Idc
        {
            get { return idc; }
            set { idc = value; }
        }

        public Veiculo() { }

        public Veiculo(int idv, string tipov, string matricula, int idc)
        {
            this.idv = idv;
            this.tipov = tipov;
            this.matricula = matricula;
            this.idc = idc;
        }

    }
}
