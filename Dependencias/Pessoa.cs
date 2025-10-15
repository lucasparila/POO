using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    public class Pessoa{
        public int Idade;
        public string Nome;
        public string Cpf;
        public double Altura;

        public Pessoa(){
        }
           

        public int getIdade(){
            return this.Idade;
        }

        public void setIdade(int idade){
            this.Idade = idade;
        }


        public string getNome()
        {
            return this.Nome;
        }

        public void setNome(string nome)
        {
            this.Nome = nome;
        }

        public string getCpf()
        {
            return this.Cpf;
        }

        public void setICpf(string cpf )
        {
            this.Cpf = cpf;
        }


        public double getAltura()
        {
            return this.Altura;
        }

        public void setAltura(double altura)
        {
            this.Altura = altura;
        }

    }
}
