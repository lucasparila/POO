using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPagamento
{
    public abstract class Pagamento{
        private decimal Valor {  get; set; }
        private DateTime DataDePagamento { get; set; }

        public abstract void ProcessarPagamento(DateTime data, decimal valor);

        public void setValor(decimal valor)
        {
            this.Valor = valor;
        }

        public void setDataDePagamento(DateTime dt)
        {
            this.DataDePagamento = dt;
           
        }
    }
}
