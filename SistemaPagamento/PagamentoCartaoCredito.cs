using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPagamento 
{
    internal class PagamentoCartaoCredito : Pagamento
    {

    public override void ProcessarPagamento(DateTime data, decimal valor){
        base.setValor(valor);
        base.setDataDePagamento(data);
        Console.WriteLine("Pagamento efetuado com cartão de crédito: R$ " + valor);
        Console.WriteLine(data);
        }
    }
}
