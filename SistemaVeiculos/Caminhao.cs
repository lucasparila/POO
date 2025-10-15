using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    public class Caminhao : Veiculo
    {
        private int capacidadeCarga;
        public int getCapacidadeCarga()
        {
            return capacidadeCarga;
        }

        public void setCapacidadeCarga(int capacidadeCarga){
            this.capacidadeCarga = capacidadeCarga;
        }

        public override void exibirInformacoes()
        {
            base.exibirInformacoes();
            Console.WriteLine("Capacidade de Carga: " + capacidadeCarga);
            
        }
    }

   
}
