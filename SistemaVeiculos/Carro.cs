using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    public class Carro: Veiculo
    {
        private int quantidadePortas;
        private float motor;


        public int getQuantidadePortas()
        {
            return quantidadePortas;
        }

        public void setQuantidadePortas(int quantidadePortas)
        {
            this.quantidadePortas = quantidadePortas;
        }


        public float getMotor()
        {
            return this.motor;
        }

        public void setMotor(float motor)
        {
            this.motor = motor;
        }

        public override void exibirInformacoes()
        {
            base.exibirInformacoes();
            Console.WriteLine("Quantidade de portas: " + quantidadePortas);
            Console.WriteLine("Motor: " + motor);
        }
    }
}
