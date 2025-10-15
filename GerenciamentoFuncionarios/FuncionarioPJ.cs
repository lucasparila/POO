using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios
{
    public class FuncionarioPJ : Funcionario
    {
        private int horasTrabalhadas;
        private double valorHora;


        public override void exibirInfo()
        {
            Console.WriteLine("Nome: " + this.getNome());   
            Console.WriteLine("Horas trabalhadas: " + this.horasTrabalhadas);
            Console.WriteLine("Valor hora: " + this.valorHora);
            Console.WriteLine("Salário final " + calcularSalarioFinal());
        }
        public override double calcularSalarioFinal()
        {
            return this.horasTrabalhadas * this.valorHora;
        }

        public int getHorasTrabalhadas()
        {
            return this.horasTrabalhadas;
        }

        public void setHorasTrabalhadas(int horasTrabalhadas)
        {
            this.horasTrabalhadas = horasTrabalhadas;
        }

        public double getValorHora()
        {
            return this.valorHora;
        }

        public void setValorHora(double valorHora)
        {
            this.valorHora=valorHora;
        }

    }
}
