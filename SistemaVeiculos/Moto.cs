using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    public class Moto : Veiculo{
        private int cilindrada;
        private string combustivel;

        public int getCilindrada()
        {
            return this.cilindrada;
        }

        public void setCilindrada(int cilindrada)
        {
            this.cilindrada = cilindrada;
        }

        public string getCombustivel()
        {
            return this.combustivel;
        }

        public void setCombustivel(string combustivel)
        {
            this.combustivel = combustivel;
        }

        public override void exibirInformacoes()
        {
            base.exibirInformacoes();
            Console.WriteLine("Cilindrada: " + this.cilindrada);
            Console.WriteLine("Combustível: " + this.combustivel);
        }

    }

    
}
