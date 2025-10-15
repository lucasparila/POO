using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios
{
    public abstract class Funcionario
    {

        private string nome;
        private double salarioBase;


        public string getNome()
        {
            return this.nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public double getSalarioBase() {
            return this.salarioBase;
        }

        public void setSalarioBase(double salarioBase)
        {
            this.salarioBase= salarioBase;
        }

        public virtual void exibirInfo()
        {
            Console.WriteLine("Nome: " + this.nome);
            Console.WriteLine("Salário Base: " + this.salarioBase);
        }

        public abstract double calcularSalarioFinal();

    }
}
