using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEstacionamento.classes
{
    public class Tarifa
    {
        private int idt;
        private string tipo_veiculo;
        private decimal valor_hora;
        private decimal valor_diario;
        private bool tarifa_especial { get; set; } = true;

        public int Idt
        {
            get { return idt; }
            set { idt = value; }
        }

        public decimal Valor_hora
        {
            get { return valor_hora; }
            set { valor_hora = value; }
        }

        public decimal Valor_diario
        {
            get { return valor_diario; }
            set { valor_diario = value; }
        }

        public Tarifa() { }

        public Tarifa(int idt, string tipo_veiculo, decimal valor_hora, decimal valor_diario)
        {
            this.idt = idt;
            this.tipo_veiculo = tipo_veiculo;
            this.valor_hora = valor_hora;
            this.valor_diario = valor_diario;   
        }
    }
}
