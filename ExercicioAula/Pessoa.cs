using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioAula
{
    
    internal class Pessoa{
        public string nome;
        public string sobrenome;
        public string sexo;
        public int idade;
        public double altura;
        public Endereco endereco;

        public int getIdade()
        {
            return this.idade;
        }

        public void setIdade(int idade)
        {
            this.idade = idade;
        }

        public string getNome()
        {
            return this.nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public string getSobrenome()
        {
            return this.sobrenome;
        }

        public void setSobrenome(string sobrenome)
        {
            this.sobrenome = sobrenome;
        }

        public double getAltura()
        {
            return this.altura;
        }

        public void setAltura(double altura)
        {
            this.altura = altura;
        }


        public string getSexo()
        {
            return this.sexo;
        }

        public void setSexo(string sexo)
        {
            this.sexo = sexo;
        }

        public Endereco getEndereco()
        {
            return this.endereco;
        }

        public void setEndereco(Endereco endereco)
        {
            this.endereco = endereco;
        }





        public string ExibirDados(){
            return ($"Nome completo: {getNome()} {getSobrenome()}\n" +
                $"Sexo: {getSexo()}\n" +
                $"Idade: {getIdade()}\n" +
                $"Altura: {getAltura()} \n" + 
                $"Endereço: {this.endereco.ToString()}\n");
        }

    }
}
