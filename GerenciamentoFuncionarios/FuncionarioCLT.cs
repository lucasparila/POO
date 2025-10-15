using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace GerenciamentoFuncionarios
{
    public class FuncionarioCLT : Funcionario{

        private double bonus;


        public double getBonus()
        {
            return this.bonus;
        }

        public void setBonus(double bonus)
        {
            this.bonus = bonus;
        }

        public override double calcularSalarioFinal()
        {
           return this.bonus + this.getSalarioBase();
        }

        public override void exibirInfo()
        {
            base.exibirInfo();
            Console.WriteLine("Bônus: " + this.bonus);
            Console.WriteLine("Salário final (Salário base + bônus): " + calcularSalarioFinal());
        }
    }
}
