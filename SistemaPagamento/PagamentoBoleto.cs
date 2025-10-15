using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPagamento
{
    public class PagamentoBoleto : Pagamento
    {

        public override void ProcessarPagamento(DateTime data, decimal valor)
        {
            base.setValor(valor);
            base.setDataDePagamento(data);
            Console.WriteLine("Pagamento efetuado com boleto: R$ " + valor);
            Console.WriteLine(data);
        }
    }
}
